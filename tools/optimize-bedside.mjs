#!/usr/bin/env node
// Optimise a bedside patient built by tools/blender/build-patient.py and write the
// swappable skin textures.
//
//   node optimize-bedside.mjs [woman58|woman66|boy7|man30|man62|woman28]      (default woman58)
//     CLINSIM_WORK   folder holding the raw file, see PATIENTS (default C:/DUFFY/clinsim-work)
//     MPFB_DATA      MPFB user data folder (default: Blender 5.3 extension data under %APPDATA%)
//
// Output (all CC0 MakeHuman content, registered in wwwroot/data/assets.json):
//   wwwroot/models/bedside/<patient>.glb               meshopt + WebP
//   wwwroot/models/bedside/skins/[<patient>/]<tone>.webp  one diffuse per skin tone, same UV layout
//
// Tone ids match wwwroot/data/bedside/presentation.json. The GLB embeds the "medium" skin (small for the patients
// added later, because the viewer always loads the tone's own file). For those patients the parts of the skin
// texture that the clothed model doesn't show are painted over with a plain skin colour.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { dedup, prune, textureCompress, meshopt } from '@gltf-transform/functions';
import { MeshoptDecoder, MeshoptEncoder } from 'meshoptimizer';
import sharp from 'sharp';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { writeBedsideManifest } from './bedside-manifest.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const WORK = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work';
const MPFB = process.env.MPFB_DATA
  ?? path.join(process.env.APPDATA ?? '', 'Blender Foundation/Blender/5.3/extensions/.user/blender_org/mpfb/data');
const OUT = path.resolve(here, '../wwwroot/models/bedside');

const SKIN_SIZE = 2048;
const OTHER_SIZE = 1024;

// tone id -> MPFB skin folder / diffuse file (all CC0: MakeHuman system assets and Skins 01). Two pairs = an even mix
// of both, for tones without a skin of their own.
const YOUNG_LIGHT = ['young_caucasian_male', 'young_lightskinned_male_diffuse.png'];
const YOUNG_MEDIUM = ['young_asian_male', 'young_lightskinned_male_diffuse3.png'];
const YOUNG_DARK = ['young_african_male', 'young_darkskinned_male_diffuse.png'];
const OLD_MEDIUM = ['old_asian_female', 'old_lightskinned_female_diffuse2.png'];
// This skin is strongly red under the viewer's light, so it takes the average colour of the middle-aged one.
const OLD_DARK = ['old_african_female', 'old_darkskinned_female_diffuse.png', ['middleage_african_female', 'middleage_darkskinned_female_diffuse.png']];

const WOMAN58_SKINS = {
  light: ['middleage_caucasian_female', 'middleage_lightskinned_female_diffuse.png'],
  'light-medium': ['onlytheghosts_middle_aged_eurasian_female', 'middleage_eurasian_female_diffuse.png'],
  medium: ['middleage_asian_female', 'middleage_lightskinned_female_diffuse2.png'],
  'medium-dark': ['cutoff3d_indian_female_skin', 'indian_skin2e.png'],
  dark: ['middleage_african_female', 'middleage_darkskinned_female_diffuse.png'],
};

// hair: { saturation, gain, lift } applied to the hair texture (grey for the older woman, darker for the boy).
const PATIENTS = {
  woman58: { raw: 'patient.raw.glb', out: 'patient.glb', skinDir: 'skins', embed: SKIN_SIZE, skins: WOMAN58_SKINS },
  woman66: {
    raw: 'woman66.raw.glb', out: 'older-woman.glb', skinDir: 'skins/older-woman', embed: 512, paintHidden: true,
    hair: { saturation: 0.08, gain: 0.9, lift: 70 },
    skins: {
      light: ['old_caucasian_female', 'old_lightskinned_female_diffuse.png'],
      'light-medium': ['onlytheghosts_old_eurasian_female', 'old_eurasian_female_diffuse.png'],
      medium: OLD_MEDIUM,
      'medium-dark': [OLD_MEDIUM, OLD_DARK],
      dark: OLD_DARK,
    },
  },
  boy7: {
    raw: 'boy7.raw.glb', out: 'boy.glb', skinDir: 'skins/boy', embed: 512, paintHidden: true,
    hair: { saturation: 0.5, gain: 0.42, lift: 0 },
    skins: {
      light: YOUNG_LIGHT,
      'light-medium': [YOUNG_LIGHT, YOUNG_MEDIUM],
      medium: YOUNG_MEDIUM,
      'medium-dark': [YOUNG_MEDIUM, YOUNG_DARK],
      dark: YOUNG_DARK,
    },
  },
};
const MID_MALE = {
  light: ['middleage_caucasian_male', 'middleage_lightskinned_male_diffuse.png'],
  medium: ['middleage_asian_male', 'middleage_lightskinned_male_diffuse2.png'],
  dark: ['middleage_african_male', 'middleage_darkskinned_male_diffuse.png'],
};
const OLD_MALE = {
  light: ['old_caucasian_male', 'old_lightskinned_male_diffuse.png'],
  medium: ['old_asian_male', 'old_lightskinned_male_diffuse2.png'],
  dark: ['old_african_male', 'old_darkskinned_male_diffuse.png'],
};
const YOUNG_FEMALE = {
  light: ['young_caucasian_female', 'young_lightskinned_female_diffuse.png'],
  medium: ['young_asian_female', 'young_lightskinned_female_diffuse3.png'],
  dark: ['young_african_female', 'young_darkskinned_female_diffuse.png'],
};
/** Five tones from a light, medium and dark skin; the in-between tones are even mixes. */
const fiveTones = (t) => ({ light: t.light, 'light-medium': [t.light, t.medium], medium: t.medium, 'medium-dark': [t.medium, t.dark], dark: t.dark });
PATIENTS.man30 = { raw: 'man30.raw.glb', out: 'man.glb', skinDir: 'skins/man', embed: 512, paintHidden: true, skins: fiveTones(MID_MALE) };
PATIENTS.man62 = {
  raw: 'man62.raw.glb', out: 'older-man.glb', skinDir: 'skins/older-man', embed: 512, paintHidden: true,
  hair: { saturation: 0.08, gain: 0.9, lift: 70 }, skins: fiveTones(OLD_MALE),
};
PATIENTS.woman28 = { raw: 'woman28.raw.glb', out: 'young-woman.glb', skinDir: 'skins/young-woman', embed: 512, paintHidden: true, skins: fiveTones(YOUNG_FEMALE) };

const who = process.argv[2] ?? 'woman58';
const patient = PATIENTS[who];
if (!patient) {
  console.error(`unknown patient "${who}": use ${Object.keys(PATIENTS).join(', ')}`);
  process.exit(1);
}

const mb = (b) => (b / 1024 / 1024).toFixed(2) + ' MB';

await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready]);
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({ 'meshopt.decoder': MeshoptDecoder, 'meshopt.encoder': MeshoptEncoder });

const src = path.join(WORK, patient.raw);
if (!fs.existsSync(src)) {
  console.error(`missing ${src}: run tools/blender/build-patient.py first`);
  process.exit(1);
}
const doc = await io.read(src);
// Name the skin texture so it can be sized separately and found by the viewer.
for (const m of doc.getRoot().listMaterials()) if (m.getName() === 'skin') m.getBaseColorTexture()?.setName('skin').setURI('skin.png');

/** White where the model shows the skin texture (with a small margin), black elsewhere. */
async function visibleSkin() {
  const shapes = [];
  for (const mesh of doc.getRoot().listMeshes()) {
    for (const prim of mesh.listPrimitives()) {
      if (prim.getMaterial()?.getName() !== 'skin') continue;
      const uv = prim.getAttribute('TEXCOORD_0').getArray();
      const idx = prim.getIndices().getArray();
      for (let i = 0; i < idx.length; i += 3) {
        const at = (k) => `${(uv[2 * idx[i + k]] * SKIN_SIZE).toFixed(1)} ${(uv[2 * idx[i + k] + 1] * SKIN_SIZE).toFixed(1)}`;
        shapes.push(`M${at(0)}L${at(1)}L${at(2)}Z`);
      }
    }
  }
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${SKIN_SIZE}" height="${SKIN_SIZE}"><rect width="100%" height="100%" fill="#000"/><path d="${shapes.join('')}" fill="#fff" stroke="#fff" stroke-width="12" stroke-linejoin="round"/></svg>`;
  return sharp(Buffer.from(svg), { unlimited: true }).removeAlpha().extractChannel(0).raw().toBuffer();
}

/** One tone's diffuse as raw RGB: a file, or an even mix of two; hidden parts painted over. */
async function skinPixels(source, mask) {
  const read = ([folder, file]) => {
    const from = path.join(MPFB, 'skins', folder, file);
    if (!fs.existsSync(from)) throw new Error(`missing ${from}`);
    return sharp(from).removeAlpha().toColourspace('srgb').resize(SKIN_SIZE, SKIN_SIZE, { fit: 'fill' }).raw().toBuffer();
  };
  const mean = (pixels) => {
    const sum = [0, 0, 0];
    let n = 0;
    for (let i = 0; i < pixels.length / 3; i++) if (!mask || mask[i] > 127) { n++; for (let c = 0; c < 3; c++) sum[c] += pixels[3 * i + c]; }
    return sum.map((s) => s / n);
  };
  const images = await Promise.all((Array.isArray(source[0]) ? source : [source]).map(async (s) => {
    const pixels = await read(s);
    if (s[2]) {
      const want = mean(await read(s[2])), have = mean(pixels);
      for (let i = 0; i < pixels.length; i++) pixels[i] = Math.min(255, pixels[i] * want[i % 3] / have[i % 3]);
    }
    return pixels;
  }));
  const out = Buffer.from(images[0]);
  if (images[1]) for (let i = 0; i < out.length; i++) out[i] = (images[0][i] + images[1][i] + 1) >> 1;
  if (mask) {
    const plain = mean(out);
    for (let i = 0; i < mask.length; i++) if (mask[i] <= 127) for (let c = 0; c < 3; c++) out[3 * i + c] = plain[c];
  }
  return out;
}
const rawSkin = (pixels) => sharp(pixels, { raw: { width: SKIN_SIZE, height: SKIN_SIZE, channels: 3 } });

const mask = patient.paintHidden ? await visibleSkin() : null;
if (mask) {
  const tex = doc.getRoot().listMaterials().find((m) => m.getName() === 'skin').getBaseColorTexture();
  tex.setImage(await rawSkin(await skinPixels(patient.skins.medium, mask)).png().toBuffer()).setMimeType('image/png');
}
if (patient.hair) {
  const { saturation, gain, lift } = patient.hair;
  const tex = doc.getRoot().listMaterials().find((m) => m.getName() === 'hair').getBaseColorTexture();
  tex.setImage(await sharp(tex.getImage()).ensureAlpha().modulate({ saturation })
    .linear([gain, gain, gain, 1], [lift, lift, lift, 0]).png().toBuffer()).setMimeType('image/png');
  tex.setName('hair');
}
await doc.transform(
  dedup(),
  prune({ keepAttributes: true }),
  textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [patient.embed, patient.embed], quality: 88, pattern: /^skin/ }),
  textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [OTHER_SIZE, OTHER_SIZE], quality: 85, pattern: /^(?!skin)/ }),
  meshopt({ encoder: MeshoptEncoder, level: 'medium' }),
);

fs.mkdirSync(path.join(OUT, patient.skinDir), { recursive: true });
const outGlb = path.join(OUT, patient.out);
await io.write(outGlb, doc);
console.log(`${patient.out}: ${mb(fs.statSync(src).size)} -> ${mb(fs.statSync(outGlb).size)}`);

let total = fs.statSync(outGlb).size;
for (const [tone, source] of Object.entries(patient.skins)) {
  const to = path.join(OUT, patient.skinDir, `${tone}.webp`);
  await rawSkin(await skinPixels(source, mask)).webp({ quality: 88 }).toFile(to);
  total += fs.statSync(to).size;
  console.log(`${patient.skinDir}/${tone}.webp: ${mb(fs.statSync(to).size)} (${(Array.isArray(source[0]) ? source : [source]).map((s) => s[0]).join(' + ')})`);
}
console.log(`bedside patient total: ${mb(total)}`);
writeBedsideManifest();
