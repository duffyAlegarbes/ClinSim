// Links anatomy notes (data/anatomy/manifest.json) to parts of the whole-body model.
// Writes the "structures" map of the "body" stage in data/anatomy/stages.json from the
// rules below, matched against the node names in data/anatomy/body-catalog.json.
// A rule is a list of exact node names and/or regular expressions (with an optional system).
// Clicking any mapped part in the Learn page then opens that structure's study notes.
//
// Usage: node tools/map-body-structures.mjs          (writes stages.json)
//        node tools/map-body-structures.mjs --check  (exits 1 if stages.json is out of date)
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const DATA = path.join(ROOT, 'wwwroot', 'data', 'anatomy');
const STAGES = path.join(DATA, 'stages.json');

const CEREBELLUM = /vermis|flocc|^Culmen$|^Declive$|cerebell|quadrangular lobule|biventral lobule|gracile lobule|semilunar lobule|^Central lobule$|wing of central lobule/i;

/** manifest id -> rule. Strings are exact node names; { re, system } matches by pattern. */
const RULES = {
    // Heart: the same node names as the "cardiovascular" organ stage.
    'left-ventricle': ['Left ventricle'],
    'right-ventricle': ['Right ventricle'],
    'atria-base': ['Left atrium', 'Right atrium'],
    'aorta-arch': ['Ascending aorta', 'Aortic arch'],
    'pulmonary-trunk': ['Pulmonary trunk', 'Left pulmonary artery', 'Right pulmonary artery'],
    'coronary-system': ['Left coronary artery', 'Right coronary artery', 'Coronary sinus'],

    'right-lung': ['Superior lobe of right lung', 'Middle lobe of right lung', 'Inferior lobe of right lung'],
    'left-lung': ['Superior lobe of left lung', 'Inferior lobe of left lung'],
    trachea: ['Trachea'],
    'bronchial-tree': [{ re: /bronch/i, system: 'visceral' }],
    pharynx: ['Nasopharynx', 'Oropharynx', 'Laryngopharynx'],
    diaphragm: ['Diaphragm'],

    oesophagus: ['Oesophagus'],
    stomach: ['Stomach'],
    'small-intestine': ['Duodenum', 'Jejunum'],
    'large-intestine': ['Ascending colon', 'Transverse colon', 'Descending colon', 'Sigmoid colon'],
    appendix: ['Vermiform appendix'],
    liver: ['Liver', { re: /segment of liver/i, system: 'visceral' }],
    gallbladder: ['Gallbladder'],
    pancreas: ['Pancreas', 'Pancreatic duct', 'Accessory pancreatic duct'],

    kidneys: ['Kidney.l', 'Kidney.r'],
    ureters: ['Ureter.l', 'Ureter.r'],
    'urinary-bladder': ['Urinary bladder'],

    'adrenal-glands': ['Suprarenal gland.l', 'Suprarenal gland.r'],
    'thyroid-gland': ['Thyroid gland'],
    'parathyroid-glands': [{ re: /parathyroid gland/i, system: 'visceral' }],

    spleen: ['Spleen'],
    thymus: ['Left lobe of thymus', 'Right lobe of thymus'],

    cerebrum: [{ re: /gyrus|gyri|sulcus|sulci|lobule|pole|cuneus|insula|temporal plane/i, system: 'nervous', not: CEREBELLUM }],
    cerebellum: [{ re: CEREBELLUM, system: 'nervous', not: /peduncle|tentorium|spinocerebellar/i }],
    brainstem: [{ re: /^(Midbrain|Pons|Medulla oblongata|Pyramid of medulla oblongata)\.[lr]$/, system: 'nervous' }],
    'spinal-cord': ['Anterior horn of spinal cord', 'Posterior horn of spinal cord', 'White matter of spinal cord', 'Central canal'],

    prostate: ['Prostate'],
    testes: ['Testis.l', 'Testis.r'],
};

const catalog = JSON.parse(fs.readFileSync(path.join(DATA, 'body-catalog.json'), 'utf8')).structures;
const manifestIds = new Set(JSON.parse(fs.readFileSync(path.join(DATA, 'manifest.json'), 'utf8')).map((s) => s.id));
const names = new Set(catalog.map((c) => c.n));

const map = {};
const claimed = new Map(); // node name -> structure id (a part belongs to one structure)
const problems = [];
for (const [id, rule] of Object.entries(RULES)) {
    if (!manifestIds.has(id)) problems.push(`${id}: not in manifest.json`);
    const found = [];
    for (const r of rule) {
        if (typeof r === 'string') {
            if (names.has(r)) found.push(r);
            else problems.push(`${id}: no node named "${r}"`);
        } else {
            const hits = catalog.filter((c) => (!r.system || c.s === r.system) && r.re.test(c.n) && !(r.not && r.not.test(c.n))).map((c) => c.n);
            if (hits.length === 0) problems.push(`${id}: ${r.re} matches nothing`);
            found.push(...hits);
        }
    }
    const unique = [...new Set(found)].sort((a, b) => a.localeCompare(b));
    for (const n of unique) {
        if (claimed.has(n)) problems.push(`"${n}" is claimed by both ${claimed.get(n)} and ${id}`);
        claimed.set(n, id);
    }
    map[id] = unique;
}
if (problems.length) {
    console.error(problems.join('\n'));
    process.exit(1);
}

// Replace only the body stage's "structures" value, keeping the rest of the file's formatting.
const text = fs.readFileSync(STAGES, 'utf8');
const eol = text.includes('\r\n') ? '\r\n' : '\n';
const start = text.search(/"id": "body",/);
if (start < 0) throw new Error('no "body" stage in stages.json');
const keyAt = text.indexOf('"structures": {', start);
const open = text.indexOf('{', keyAt);
let depth = 0;
let close = open;
for (; close < text.length; close++) {
    if (text[close] === '{') depth++;
    else if (text[close] === '}' && --depth === 0) break;
}
const indent = text.slice(text.lastIndexOf('\n', keyAt) + 1, keyAt);
const value = JSON.stringify(map, null, 2).split('\n').map((l, i) => (i === 0 ? l : indent + l)).join(eol);
const next = text.slice(0, open) + value + text.slice(close + 1);

const total = Object.values(map).reduce((n, v) => n + v.length, 0);
if (process.argv.includes('--check')) {
    if (next !== text) {
        console.error('stages.json body structures are out of date: run node tools/map-body-structures.mjs');
        process.exit(1);
    }
    console.log(`up to date: ${Object.keys(map).length} structures, ${total} parts`);
} else {
    fs.writeFileSync(STAGES, next);
    console.log(`wrote ${Object.keys(map).length} structures, ${total} parts`);
}
