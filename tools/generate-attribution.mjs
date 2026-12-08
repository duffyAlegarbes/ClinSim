#!/usr/bin/env node
// Generate ATTRIBUTION.md at the repo root from wwwroot/data/assets.json.
// Usage: node tools/generate-attribution.mjs

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const registry = JSON.parse(fs.readFileSync(path.join(root, 'wwwroot/data/assets.json'), 'utf8'));

const out = [];
out.push('# Attribution', '');
out.push('Generated from `wwwroot/data/assets.json` by `tools/generate-attribution.mjs`. Edit the JSON, then re-run the script.', '');
out.push('ClinSim is an educational, non-commercial project. Some bundled models are licensed CC BY-NC-SA 4.0 (see below), so the app as distributed must not be used commercially.', '');

const byCategory = new Map();
for (const a of registry.assets) {
  if (!byCategory.has(a.category)) byCategory.set(a.category, []);
  byCategory.get(a.category).push(a);
}

for (const [category, assets] of byCategory) {
  out.push(`## ${category}`, '');
  for (const a of assets) {
    out.push(`### ${a.title}`, '');
    out.push(`- Author: ${a.author}`);
    out.push(`- Source: ${a.url ? `[${a.source}](${a.url})` : a.source}`);
    out.push(`- License: ${a.licenseUrl ? `[${a.license}](${a.licenseUrl})` : a.license}`);
    if (a.retrievedOn) out.push(`- Retrieved: ${a.retrievedOn}`);
    if (a.modified) out.push(`- Changes: ${a.modified}`);
    if (a.files?.length) out.push(`- Files: ${a.files.map((f) => `\`wwwroot/${f}\``).join(', ')}`);
    if (a.notes) out.push(`- Notes: ${a.notes}`);
    if (a.attribution?.length) {
      out.push('- Required attribution:');
      for (const line of a.attribution) out.push(`  - ${line}`);
    }
    out.push('');
  }
}

fs.writeFileSync(path.join(root, 'ATTRIBUTION.md'), out.join('\n'));
console.log('Wrote ATTRIBUTION.md');
