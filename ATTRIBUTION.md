# Attribution

Generated from `wwwroot/data/assets.json` by `tools/generate-attribution.mjs`. Edit the JSON, then re-run the script.

ClinSim is an educational, non-commercial project. Some bundled models are licensed CC BY-NC-SA 4.0 (see below), so the app as distributed must not be used commercially.

## 3D model

### Z-Anatomy body systems (web GLB export)

- Author: nqwrc (web export); Z-Anatomy; BodyParts3D, The Database Center for Life Science
- Source: [nqwrc/3d-anatomy (GitHub), public/models at commit 8ca3b74](https://github.com/nqwrc/3d-anatomy)
- License: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)
- Retrieved: 2026-12-08
- Changes: Not modified. Files copied as distributed (Draco-compressed).
- Files: `wwwroot/models/zanatomy/cardiovascular.glb`, `wwwroot/models/zanatomy/joints.glb`, `wwwroot/models/zanatomy/lymphatic.glb`, `wwwroot/models/zanatomy/muscular.glb`, `wwwroot/models/zanatomy/nervous.glb`, `wwwroot/models/zanatomy/skeletal.glb`, `wwwroot/models/zanatomy/visceral.glb`, `wwwroot/models/zanatomy/LICENSE.txt`, `wwwroot/models/zanatomy/NOTICE.txt`, `wwwroot/models/zanatomy/UPSTREAM-License.txt`
- Notes: Non-commercial because the inner ear (nervous.glb) and kidney (visceral.glb) meshes are NC-licensed. Educational, non-commercial use only. LICENSE, NOTICE and the upstream License.txt are shipped next to the models.
- Required attribution:
  - BodyParts3D - The Database Center for Life Science - CC-BY-SA 2.1 Japan
  - Z-Anatomy - The open source atlas of anatomy - CC-BY-SA 4.0
  - "Brainder" and "White matter" from the University of Washington
  - Cranial Nerves and Foramina - by University of Dundee, CAHID - CC-BY 4.0
  - Anatomy of the Inner Ear - by University of Dundee School of Medicine - CC-BY-NC-SA 4.0
  - Kidney - by lissiecowley - CC-BY-NC 4.0

### Z-Anatomy organ extracts (heart, lungs, kidneys, digestive tract)

- Author: nqwrc (web export); Z-Anatomy; BodyParts3D, The Database Center for Life Science
- Source: [Derived from nqwrc/3d-anatomy cardiovascular.glb and visceral.glb (commit 8ca3b74)](https://github.com/nqwrc/3d-anatomy)
- License: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)
- Retrieved: 2026-12-08
- Changes: Selected named structures extracted with tools/extract-zanatomy.mjs (node names kept), simplified to about 35-50% of triangles, ambient occlusion baked per vertex, re-compressed with meshopt instead of Draco.
- Files: `wwwroot/models/zanatomy/heart.glb`, `wwwroot/models/zanatomy/lungs.glb`, `wwwroot/models/zanatomy/kidneys.glb`, `wwwroot/models/zanatomy/digestive.glb`, `wwwroot/images/organs/cardiovascular.webp`, `wwwroot/images/organs/thorax.webp`, `wwwroot/images/organs/renal.webp`, `wwwroot/images/organs/gastrointestinal.webp`
- Notes: Shared alike under the same license as the source. kidneys.glb contains the CC BY-NC kidney mesh.
- Required attribution:
  - BodyParts3D - The Database Center for Life Science - CC-BY-SA 2.1 Japan
  - Z-Anatomy - The open source atlas of anatomy - CC-BY-SA 4.0
  - Kidney - by lissiecowley - CC-BY-NC 4.0

### Z-Anatomy whole body (simplified body systems)

- Author: nqwrc (web export); Z-Anatomy; BodyParts3D, The Database Center for Life Science
- Source: [Derived from nqwrc/3d-anatomy body system files (commit 8ca3b74)](https://github.com/nqwrc/3d-anatomy)
- License: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)
- Retrieved: 2026-12-08
- Changes: Simplified for whole-body viewing with tools/build-body.mjs (meshoptimizer, 10-70% of triangles per system, node names kept), ambient occlusion baked per vertex and re-compressed with Draco.
- Files: `wwwroot/models/zanatomy/body/skeletal.glb`, `wwwroot/models/zanatomy/body/muscular.glb`, `wwwroot/models/zanatomy/body/nervous.glb`, `wwwroot/models/zanatomy/body/cardiovascular.glb`, `wwwroot/models/zanatomy/body/visceral.glb`, `wwwroot/models/zanatomy/body/lymphatic.glb`, `wwwroot/models/zanatomy/body/joints.glb`, `wwwroot/images/organs/body.webp`
- Notes: Shared alike under the same license as the source. Non-commercial because the inner ear (nervous) and kidney (visceral) meshes are NC-licensed.
- Required attribution:
  - BodyParts3D - The Database Center for Life Science - CC-BY-SA 2.1 Japan
  - Z-Anatomy - The open source atlas of anatomy - CC-BY-SA 4.0
  - "Brainder" and "White matter" from the University of Washington
  - Cranial Nerves and Foramina - by University of Dundee, CAHID - CC-BY 4.0
  - Anatomy of the Inner Ear - by University of Dundee School of Medicine - CC-BY-NC-SA 4.0
  - Kidney - by lissiecowley - CC-BY-NC 4.0

### Heart, male (Human Reference Atlas, VH_M)

- Author: Human Reference Atlas (HuBMAP / HRA) via NIH 3D
- Source: [NIH 3D, Human Reference Atlas collection (file vh_m_heart-nih3d.glb)](https://3d.nih.gov/entries/3DPX-021000)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-08
- Changes: Optimized with gltf-transform: dedupe, prune, weld, simplify to about 90% of triangles, meshopt compression.
- Files: `wwwroot/models/nih/heart-male.glb`
- Notes: verify: entry ID and author string were taken from the asset plan, not read from the download page. Confirm on the NIH 3D entry page.

### Lungs, female (Human Reference Atlas, VH_F)

- Author: Human Reference Atlas (HuBMAP / HRA) via NIH 3D
- Source: [NIH 3D, Human Reference Atlas collection (file 3d-vh-f-lung-nih3d.glb)](https://3d.nih.gov/entries/3DPX-020974)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-08
- Changes: Optimized with gltf-transform: dedupe, prune, weld, simplify (error 0.01), meshopt compression.
- Files: `wwwroot/models/nih/lungs-female.glb`
- Notes: verify: entry ID and author string were taken from the asset plan, not read from the download page. Confirm on the NIH 3D entry page.

### Brain, male (Human Reference Atlas, Allen brain)

- Author: Human Reference Atlas (HuBMAP / HRA) and Allen Institute via NIH 3D
- Source: [NIH 3D, Human Reference Atlas collection (file 3d-vh-m-allen-brain-nih3d.glb)](https://3d.nih.gov/entries/3DPX-020960)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-08
- Changes: Optimized with gltf-transform: dedupe, prune, weld, simplify to about 25-30% of triangles (error 0.01), ambient occlusion baked per vertex, meshopt compression.
- Files: `wwwroot/models/nih/brain-male.glb`, `wwwroot/images/organs/neurological.webp`
- Notes: verify: entry ID and author string were taken from the asset plan, not read from the download page. Confirm on the NIH 3D entry page.

### Realistic Human Lungs

- Author: neshallads (https://sketchfab.com/neshallads)
- Source: [Sketchfab](https://sketchfab.com/3d-models/realistic-human-lungs-ce09f4099a68467880f46e61eb9a3531)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-08
- Changes: Converted glTF to GLB; dedupe, prune; textures converted to WebP (base color and normal 2048 px, metallic-roughness and specular 1024 px); meshopt compression.
- Files: `wwwroot/models/sketchfab/lungs-hero.glb`, `wwwroot/images/organs/respiratory.webp`
- Notes: Hero model for the Simulation stage (overview mode).
- Required attribution:
  - This work is based on "Realistic Human Lungs" (https://sketchfab.com/3d-models/realistic-human-lungs-ce09f4099a68467880f46e61eb9a3531) by neshallads (https://sketchfab.com/neshallads) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)

### Human Heart 3D Model | Anatomy | Medical Project

- Author: Mesh-Magnet (https://sketchfab.com/Mesh-Magnet)
- Source: [Sketchfab](https://sketchfab.com/3d-models/human-heart-3d-model-anatomy-medical-project-5da08bb137014f0392c69f9997f777cd)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-08
- Changes: Converted glTF to GLB; dedupe, prune (removed empty camera and area nodes); texture converted to WebP 1024 px; meshopt compression.
- Files: `wwwroot/models/sketchfab/heart.glb`, `wwwroot/images/organs/respiratory.webp`
- Notes: Textured overview heart.
- Required attribution:
  - This work is based on "Human Heart 3D Model | Anatomy | Medical Project" (https://sketchfab.com/3d-models/human-heart-3d-model-anatomy-medical-project-5da08bb137014f0392c69f9997f777cd) by Mesh-Magnet (https://sketchfab.com/Mesh-Magnet) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)

### Bedside patient (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, middle-aged skins, eyes, eyebrow001, eyelashes01, ponytail01, teeth, tongue); OnlyTheGhosts (middle-aged Eurasian female skin); CutOff3D (Indian female skin); Margaret Toigo (shift dress); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs (system assets, Skins 01, Hair 01, Dress 01, Faceunits 01) via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-09
- Changes: Character assembled headless by tools/blender/build-patient.py (female, about 58, mostly Asian macro mix), posed in High-Fowler's, 11 face morph targets, cyanosis mask as a vertex colour from the lips and fingernails groups, gown given a plain pale-blue material. Optimised by tools/optimize-bedside.mjs (meshopt, WebP).
- Files: `wwwroot/models/bedside/patient.glb`, `wwwroot/models/bedside/skins/light.webp`, `wwwroot/models/bedside/skins/light-medium.webp`, `wwwroot/models/bedside/skins/medium.webp`, `wwwroot/models/bedside/skins/medium-dark.webp`, `wwwroot/models/bedside/skins/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Skin textures for the five tones share the MakeHuman UV layout and are swapped at runtime.
- Required attribution:
  - MakeHuman system assets - CC0
  - Skins 01: "Middle aged Eurasian female" by OnlyTheGhosts, "Indian female skin" by CutOff3D - CC0
  - Dress 01: "Shift dress" by Margaret Toigo - CC0 (recoloured as a hospital gown)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

### Bedside patient, older woman (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, old skins, eyes, eyebrow001, eyelashes01, teeth, tongue); OnlyTheGhosts (old Eurasian female skin); RehmanPolanski (hair bun); Margaret Toigo (shift dress); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-15
- Changes: Character assembled headless by tools/blender/build-patient.py (female, about 66, mostly Asian macro mix), posed in High-Fowler's, 11 face morph targets, cyanosis mask as a vertex colour. tools/optimize-bedside.mjs: hair made grey, dark tone matched to the average colour of the middle-aged African female skin, medium-dark tone mixed from the old Asian and old African female skins, skin texture painted over where the gown hides it, meshopt and WebP.
- Files: `wwwroot/models/bedside/older-woman.glb`, `wwwroot/models/bedside/skins/older-woman/light.webp`, `wwwroot/models/bedside/skins/older-woman/light-medium.webp`, `wwwroot/models/bedside/skins/older-woman/medium.webp`, `wwwroot/models/bedside/skins/older-woman/medium-dark.webp`, `wwwroot/models/bedside/skins/older-woman/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Not a real person.
- Required attribution:
  - MakeHuman system assets - CC0
  - Skins 01: "Old Eurasian female" by OnlyTheGhosts - CC0
  - Hair 01: "Hair bun brown" by RehmanPolanski - CC0 (recoloured grey)
  - Dress 01: "Shift dress" by Margaret Toigo - CC0 (recoloured as a hospital gown)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

### Bedside patient, boy of about 7 (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, young male skins, short02 hair, eyes, eyebrow001, eyelashes01, teeth, tongue); Elvaerwyn (T-shirt, edited from MakeHuman); Margaret Toigo (wool pants); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-15
- Changes: Character assembled headless by tools/blender/build-patient.py (male, about 7, mostly Asian macro mix), posed in High-Fowler's, body mesh cut away under the clothes, 11 face morph targets, cyanosis mask as a vertex colour. tools/optimize-bedside.mjs: hair darkened, two tones mixed from neighbouring young male skins, skin texture painted over where the clothes hide it, meshopt and WebP.
- Files: `wwwroot/models/bedside/boy.glb`, `wwwroot/models/bedside/skins/boy/light.webp`, `wwwroot/models/bedside/skins/boy/light-medium.webp`, `wwwroot/models/bedside/skins/boy/medium.webp`, `wwwroot/models/bedside/skins/boy/medium-dark.webp`, `wwwroot/models/bedside/skins/boy/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Not a real person.
- Required attribution:
  - MakeHuman system assets - CC0
  - Shirts 01: "Crude T-shirt male" by Elvaerwyn - CC0 (recoloured)
  - Pants 01: "Wool pants" by Margaret Toigo - CC0 (recoloured)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

### Ward room and bedside equipment (made for ClinSim)

- Author: ClinSim project
- Source: [Original work, built by tools/blender/build-equipment.py in Blender](https://github.com/duffyAlegarbes/ClinSim)
- License: [Original work of the ClinSim project](https://github.com/duffyAlegarbes/ClinSim)
- Retrieved: 2026-12-14
- Changes: Joined by material and compressed by tools/build-equipment.mjs (meshopt).
- Files: `wwwroot/models/bedside/ward-room.glb`, `wwwroot/models/bedside/ward-bed.glb`, `wwwroot/models/bedside/iv-pole.glb`, `wwwroot/models/bedside/iv-line.glb`, `wwwroot/models/bedside/glucometer.glb`, `wwwroot/images/bedside/glucometer.webp`, `wwwroot/models/bedside/venturi-mask.glb`, `wwwroot/images/bedside/venturi-mask.webp`, `wwwroot/models/bedside/urine-bag.glb`, `wwwroot/images/bedside/urine-bag.webp`, `wwwroot/models/bedside/urine-bag-hung.glb`
- Notes: Generic equipment without brands or scale numbers. No organs or people.
- Required attribution:
  - Ward room and bedside equipment by the ClinSim project

### RESERVER MASK (bedside nrb-mask)

- Author: 星医療酸器 / Hoshi Iryo-Sanki (7634hosi)
- Source: [Sketchfab](https://sketchfab.com/3d-models/5e5abaf999f04b47bbb493f1e2e383f1)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/nrb-mask.glb`, `wwwroot/images/bedside/nrb-mask.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "RESERVER MASK" by 星医療酸器 / Hoshi Iryo-Sanki (7634hosi) on Sketchfab - CC BY 4.0

### Nasal Cannula (bedside nasal-cannula)

- Author: 星医療酸器 / Hoshi Iryo-Sanki (7634hosi)
- Source: [Sketchfab](https://sketchfab.com/3d-models/aff737bc2ee54a10b5352f5de30a1c68)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/nasal-cannula.glb`, `wwwroot/images/bedside/nasal-cannula.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Nasal Cannula" by 星医療酸器 / Hoshi Iryo-Sanki (7634hosi) on Sketchfab - CC BY 4.0

### Pulse Oximeter | Free Model (bedside pulse-oximeter)

- Author: Nofil.Khan
- Source: [Sketchfab](https://sketchfab.com/3d-models/e3ad5ac95aed4546bb869fcd984a7a99)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/pulse-oximeter.glb`, `wwwroot/images/bedside/pulse-oximeter.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Pulse Oximeter | Free Model" by Nofil.Khan on Sketchfab - CC BY 4.0

### Sphygmomanometer Low Poly (bedside bp-cuff)

- Author: TheGiwi
- Source: [Sketchfab](https://sketchfab.com/3d-models/58f303b71fd047b0960785141485f8f0)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/bp-cuff.glb`, `wwwroot/images/bedside/bp-cuff.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Sphygmomanometer Low Poly" by TheGiwi on Sketchfab - CC BY 4.0

### Digital thermometer (bedside thermometer)

- Author: 星医療酸器 / Hoshi Iryo-Sanki (7634hosi)
- Source: [Sketchfab](https://sketchfab.com/3d-models/5b8642731d324582ab75251f01cddf10)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/thermometer.glb`, `wwwroot/images/bedside/thermometer.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Digital thermometer" by 星医療酸器 / Hoshi Iryo-Sanki (7634hosi) on Sketchfab - CC BY 4.0

### Stethoscope low poly (bedside stethoscope)

- Author: zack424
- Source: [Sketchfab](https://sketchfab.com/3d-models/1971543980c8432686c80fd41b5e7f12)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/stethoscope.glb`, `wwwroot/images/bedside/stethoscope.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Stethoscope low poly" by zack424 on Sketchfab - CC BY 4.0

### IV Supplies (bedside iv-cannula)

- Author: Ethan Cragun (EDIIIC)
- Source: [Sketchfab](https://sketchfab.com/3d-models/577ee63d736a44cca98497ed60f8a3c1)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/iv-cannula.glb`, `wwwroot/images/bedside/iv-set.webp`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "IV Supplies" by Ethan Cragun (EDIIIC) on Sketchfab - CC BY 4.0

### Over Bed-table (bedside overbed-table)

- Author: Dwayne.Barnett
- Source: [Sketchfab](https://sketchfab.com/3d-models/c93acd5558564d4ab2c2c8b5a3cbc73e)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-09
- Changes: Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.
- Files: `wwwroot/models/bedside/overbed-table.glb`
- Notes: Brand check: no logos or brand text (confirm on the model page).
- Required attribution:
  - "Over Bed-table" by Dwayne.Barnett on Sketchfab - CC BY 4.0

### Bedside patient, man of about 33 (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, middle-aged male skins, short01 hair, eyes, eyebrow001, eyelashes01, teeth, tongue); Elvaerwyn (T-shirt, edited from MakeHuman); Margaret Toigo (wool pants); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-15
- Changes: Character assembled headless by tools/blender/build-patient.py (male, about 33, mostly Asian macro mix), posed in High-Fowler's, body mesh cut away under the clothes, 11 face morph targets, cyanosis mask as a vertex colour. tools/optimize-bedside.mjs: two tones mixed from neighbouring middle-aged male skins, skin texture painted over where the clothes hide it, meshopt and WebP.
- Files: `wwwroot/models/bedside/man.glb`, `wwwroot/models/bedside/skins/man/light.webp`, `wwwroot/models/bedside/skins/man/light-medium.webp`, `wwwroot/models/bedside/skins/man/medium.webp`, `wwwroot/models/bedside/skins/man/medium-dark.webp`, `wwwroot/models/bedside/skins/man/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Not a real person.
- Required attribution:
  - MakeHuman system assets - CC0
  - Shirts 01: "Crude T-shirt male" by Elvaerwyn - CC0 (recoloured)
  - Pants 01: "Wool pants" by Margaret Toigo - CC0 (recoloured)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

### Bedside patient, older man of about 62 (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, old male skins, short04 hair, eyes, eyebrow001, eyelashes01, teeth, tongue); Elvaerwyn (T-shirt, edited from MakeHuman); Margaret Toigo (wool pants); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-15
- Changes: Character assembled headless by tools/blender/build-patient.py (male, about 62, mostly Asian macro mix), posed in High-Fowler's, body mesh cut away under the clothes, 11 face morph targets, cyanosis mask as a vertex colour. tools/optimize-bedside.mjs: hair made grey, two tones mixed from neighbouring old male skins, skin texture painted over where the clothes hide it, meshopt and WebP.
- Files: `wwwroot/models/bedside/older-man.glb`, `wwwroot/models/bedside/skins/older-man/light.webp`, `wwwroot/models/bedside/skins/older-man/light-medium.webp`, `wwwroot/models/bedside/skins/older-man/medium.webp`, `wwwroot/models/bedside/skins/older-man/medium-dark.webp`, `wwwroot/models/bedside/skins/older-man/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Not a real person.
- Required attribution:
  - MakeHuman system assets - CC0 (short04 hair recoloured grey)
  - Shirts 01: "Crude T-shirt male" by Elvaerwyn - CC0 (recoloured)
  - Pants 01: "Wool pants" by Margaret Toigo - CC0 (recoloured)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

### Bedside patient, young woman of about 28 (built with MakeHuman / MPFB)

- Author: MakeHuman team (base mesh, rig, young female skins, ponytail01 hair, eyes, eyebrow001, eyelashes01, teeth, tongue); Margaret Toigo (shift dress); Mika Suominen (ARKit faceunits)
- Source: [MakeHuman Community asset packs via MPFB 2 for Blender](https://static.makehumancommunity.org/assets/assetpacks.html)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-15
- Changes: Character assembled headless by tools/blender/build-patient.py (female, about 28, mostly Asian macro mix), posed in High-Fowler's, 11 face morph targets, cyanosis mask as a vertex colour. tools/optimize-bedside.mjs: two tones mixed from neighbouring young female skins, skin texture painted over where the gown hides it, meshopt and WebP.
- Files: `wwwroot/models/bedside/young-woman.glb`, `wwwroot/models/bedside/skins/young-woman/light.webp`, `wwwroot/models/bedside/skins/young-woman/light-medium.webp`, `wwwroot/models/bedside/skins/young-woman/medium.webp`, `wwwroot/models/bedside/skins/young-woman/medium-dark.webp`, `wwwroot/models/bedside/skins/young-woman/dark.webp`
- Notes: CC0: no attribution required; credited anyway. Not a real person.
- Required attribution:
  - MakeHuman system assets - CC0
  - Dress 01: "Shift dress" by Margaret Toigo - CC0 (recoloured as a hospital gown)
  - Faceunits 01 (ARKit-style face targets) by Mika Suominen - CC0

## Lighting (HDRI)

### Studio Small 09 (1K HDR)

- Author: Sergej Majboroda
- Source: [Poly Haven](https://polyhaven.com/a/studio_small_09)
- License: [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- Retrieved: 2026-12-08
- Changes: Not modified.
- Files: `wwwroot/hdri/studio_small_09_1k.hdr`
- Notes: Image-based lighting for the 3D viewer. Attribution not required under CC0; credited anyway.

## Software

### three.js r187 (0.187.0) with GLTFLoader, DRACOLoader, HDRLoader, OrbitControls, RoomEnvironment, CSS2DRenderer

- Author: three.js authors
- Source: [npm package three@0.187.0, vendored by tools/vendor-three.mjs](https://threejs.org/)
- License: [MIT](https://github.com/mrdoob/three.js/blob/dev/LICENSE)
- Retrieved: 2026-12-08
- Changes: Not modified.
- Files: `wwwroot/js/lib/three/LICENSE`, `wwwroot/js/lib/three/VERSION`, `wwwroot/js/lib/three/build/three.module.js`, `wwwroot/js/lib/three/build/three.core.js`, `wwwroot/js/lib/three/addons/controls/OrbitControls.js`, `wwwroot/js/lib/three/addons/environments/RoomEnvironment.js`, `wwwroot/js/lib/three/addons/loaders/DRACOLoader.js`, `wwwroot/js/lib/three/addons/loaders/GLTFLoader.js`, `wwwroot/js/lib/three/addons/loaders/HDRLoader.js`, `wwwroot/js/lib/three/addons/renderers/CSS2DRenderer.js`, `wwwroot/js/lib/three/addons/utils/BufferGeometryUtils.js`, `wwwroot/js/lib/three/addons/utils/SkeletonUtils.js`
- Notes: 3D rendering for the anatomy viewer. Served locally so the viewer works offline.

### Draco 3D geometry decoder (WebAssembly)

- Author: Google
- Source: [Bundled with three@0.187.0 (examples/jsm/libs/draco/gltf)](https://github.com/google/draco)
- License: [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0)
- Retrieved: 2026-12-08
- Changes: Not modified.
- Files: `wwwroot/js/lib/three/addons/libs/draco/gltf/draco_decoder.js`, `wwwroot/js/lib/three/addons/libs/draco/gltf/draco_decoder.wasm`, `wwwroot/js/lib/three/addons/libs/draco/gltf/draco_wasm_wrapper.js`
- Notes: Decodes the Draco-compressed Z-Anatomy system files.

### meshoptimizer decoder

- Author: Arseny Kapoulkine
- Source: [Bundled with three@0.187.0 (examples/jsm/libs)](https://github.com/zeux/meshoptimizer)
- License: [MIT](https://github.com/zeux/meshoptimizer/blob/master/LICENSE.md)
- Retrieved: 2026-12-08
- Changes: Not modified.
- Files: `wwwroot/js/lib/three/addons/libs/meshopt_decoder.module.js`
- Notes: Decodes meshopt-compressed models (NIH, Sketchfab and Z-Anatomy extracts).

### Lucide icons (inlined SVG paths)

- Author: Lucide contributors
- Source: [Lucide icon set; paths inlined in Components/LucideIcon.razor](https://lucide.dev/)
- License: [ISC](https://github.com/lucide-icons/lucide/blob/main/LICENSE)
- Retrieved: 2026-12-09
- Changes: Not modified.
- Notes: UI icons across the app (Phase 16 replaced all emoji icons with Lucide).

### Tailwind CSS v3.4.19 (built stylesheet)

- Author: Tailwind Labs
- Source: [Tailwind CSS CLI; built from Styles/tailwind.css with tailwind.config.js](https://tailwindcss.com/)
- License: [MIT](https://github.com/tailwindlabs/tailwindcss/blob/v3.4.19/LICENSE)
- Retrieved: 2026-12-10
- Changes: Generated: only the utility classes the app uses, minified.
- Files: `wwwroot/css/tailwind.css`
- Notes: Replaces the Tailwind CDN script (Phase 18). The file keeps Tailwind's MIT licence header.

### Procedural waveform synthesis

- Author: ClinSim project
- Source: ClinSim original
- License: [MIT](https://opensource.org/license/mit)
- Notes: Real-time ECG, respiration, SpO2 pleth and arterial pressure traces synthesized in code (wwwroot/js/waveforms.js) from the physiology engine's vitals.

## Font

### Plus Jakarta Sans and JetBrains Mono

- Author: Tokotype (Plus Jakarta Sans); JetBrains (JetBrains Mono)
- Source: [Google Fonts (loaded from fonts.googleapis.com; cached by the service worker)](https://fonts.google.com/specimen/Plus+Jakarta+Sans)
- License: [SIL Open Font License 1.1](https://openfontlicense.org/open-font-license-official-text/)
- Retrieved: 2026-12-10
- Changes: Not modified.
- Notes: UI font and the monospace font for data and labels.

## Artwork

### Bedside illustrations: gloved hands, equipment and auscultation map

- Author: ClinSim project
- Source: ClinSim original (inline SVG in HandsHud.razor, EquipmentArt.razor, AuscultationMap.razor)
- License: [MIT](https://opensource.org/license/mit)
- Notes: Unbranded equipment drawings, used in the tray until a 3D render of the item is installed. The patient is now the 3D MakeHuman model (makehuman-bedside-patient). No auscultation recordings are shipped yet; add only sounds with a confirmed license.

## Reference content

### Clinical practice guidelines and curriculum

- Author: Department of Health (Philippines) and others
- Source: Department of Health (Philippines); Philippine College of Chest Physicians; CHED
- License: Public domain / cited reference
- Notes: Cited as references for scenario content.
- Required attribution:
  - DOH Dengue AO 2012-0006
  - NTP Manual of Procedures, 6th Edition
  - Philippine Practice Guidelines for COPD 2021
  - CHED CMO No. 15, Series of 2017

## Audio

### Normal heart sounds (aortic and mitral areas)

- Author: Oliveira J, Renna F, Costa P, Nogueira M, Oliveira AC, Elola A, Ferreira C, Jorge A, Bahrami Rad A, Reyna M, Sameni R, Clifford G, Coimbra M
- Source: [The CirCor DigiScope Phonocardiogram Dataset, version 1.0.3 (PhysioNet)](https://physionet.org/content/circor-heart-sound/1.0.3/)
- License: [Open Data Commons Attribution License v1.0](https://physionet.org/content/circor-heart-sound/view-license/1.0.3/)
- Retrieved: 2026-12-11
- Changes: Cut to 8 whole cardiac cycles on the dataset's S1 annotations so they loop; loudness normalised; kept as 4 kHz WAV.
- Files: `wwwroot/audio/heart/heart-base-slow.wav`, `wwwroot/audio/heart/heart-apex-slow.wav`, `wwwroot/audio/heart/heart-base-fast.wav`, `wwwroot/audio/heart/heart-apex-fast.wav`, `wwwroot/audio/heart/heart-sounds.json`
- Notes: Normal recordings only (murmur absent, normal outcome). Played at the patient heart rate by small speed changes.
- Required attribution:
  - Oliveira J, et al. The CirCor DigiScope Dataset: From Murmur Detection to Murmur Classification. IEEE Journal of Biomedical and Health Informatics. 2022;26(6):2524-2535.
  - Goldberger A, et al. PhysioBank, PhysioToolkit, and PhysioNet. Circulation. 2000;101(23):e215-e220.
  - Recordings 50017 and 50231 (aortic and mitral areas).

### Lung sounds (vesicular, wheeze, crackles, bronchial)

- Author: Mohammad Fraiwan, Luay Fraiwan, Basheer Khassawneh, Ali Ibnian
- Source: [A dataset of lung sounds recorded from the chest wall using an electronic stethoscope, version 3 (Mendeley Data), doi:10.17632/jwyy9np4gv.3](https://data.mendeley.com/datasets/jwyy9np4gv/3)
- License: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Retrieved: 2026-12-15
- Changes: Cut to 12 s loops (end crossfaded into the start), loudness matched; kept as 4 kHz WAV.
- Files: `wwwroot/audio/lung/lung-vesicular.wav`, `wwwroot/audio/lung/lung-wheeze.wav`, `wwwroot/audio/lung/lung-crackles.wav`, `wwwroot/audio/lung/lung-bronchial.wav`, `wwwroot/audio/lung/lung-sounds.json`
- Notes: Real recordings from patients, labelled by the dataset authors. Played at the recorded breathing rate, not the patient's.
- Required attribution:
  - Fraiwan M, Fraiwan L, Khassawneh B, Ibnian A. A dataset of lung sounds recorded from the chest wall using an electronic stethoscope. Mendeley Data, V3, 2021. doi:10.17632/jwyy9np4gv.3
  - Fraiwan M, Fraiwan L, Khassawneh B, Ibnian A. A dataset of lung sounds recorded from the chest wall using an electronic stethoscope. Data in Brief. 2021;35:106913.
  - Recordings P99, P58, P36, P69 (diaphragm mode).
