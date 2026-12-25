import { readdir, readFile } from 'node:fs/promises';
import path from 'node:path';

const root = path.resolve('UnityProject');
const errors = [];
const files = [];

async function walk(directory) {
  let entries;
  try { entries = await readdir(directory, { withFileTypes: true }); }
  catch { return; }
  for (const entry of entries) {
    const fullPath = path.join(directory, entry.name);
    if (entry.isDirectory()) await walk(fullPath);
    else if (entry.isFile() && entry.name.endsWith('.cs')) files.push(fullPath);
  }
}

function checkDelimiters(source, file) {
  const expected = { ')': '(', ']': '[', '}': '{' };
  const stack = [];
  let state = 'code';
  let escaped = false;

  for (let i = 0; i < source.length; i++) {
    const c = source[i];
    const next = source[i + 1];

    if (state === 'line') { if (c === '\n') state = 'code'; continue; }
    if (state === 'block') {
      if (c === '*' && next === '/') { state = 'code'; i++; }
      continue;
    }
    if (state === 'string' || state === 'char') {
      if (escaped) { escaped = false; continue; }
      if (c === '\\') { escaped = true; continue; }
      if ((state === 'string' && c === '"') || (state === 'char' && c === "'")) state = 'code';
      continue;
    }

    if (c === '/' && next === '/') { state = 'line'; i++; continue; }
    if (c === '/' && next === '*') { state = 'block'; i++; continue; }
    if (c === '"') { state = 'string'; continue; }
    if (c === "'") { state = 'char'; continue; }
    if ('([{'.includes(c)) stack.push({ value: c, index: i });
    else if (')]}'.includes(c)) {
      const top = stack.pop();
      if (!top || top.value !== expected[c]) {
        errors.push(path.relative(process.cwd(), file) + ': unexpected ' + c + ' at ' + i);
        return;
      }
    }
  }

  if (state === 'block' || state === 'string' || state === 'char')
    errors.push(path.relative(process.cwd(), file) + ': unterminated comment or literal');
  if (stack.length)
    errors.push(path.relative(process.cwd(), file) + ': unclosed delimiter ' + stack[stack.length - 1].value);
}

try {
  const manifest = JSON.parse(await readFile(path.join(root, 'Packages/manifest.json'), 'utf8'));
  const deps = manifest.dependencies || {};
  for (const name of ['com.unity.inputsystem', 'com.unity.render-pipelines.universal', 'com.unity.ugui'])
    if (!deps[name]) errors.push('Missing Unity package dependency: ' + name);
  if (deps['com.unity.inputsystem'] !== '1.20.2')
    errors.push('Input System package must be pinned to 1.20.2.');
  if (deps['com.unity.render-pipelines.universal'] !== '17.7.0')
    errors.push('URP package must be pinned to 17.7.0.');
} catch (error) {
  errors.push('Invalid Unity package manifest: ' + error.message);
}

try {
  const version = await readFile(path.join(root, 'ProjectSettings/ProjectVersion.txt'), 'utf8');
  if (!/^m_EditorVersion:\\s*6000\\.7\\.0f1\\s*$/m.test(version))
    errors.push('Unity Editor must be pinned to 6000.7.0f1.');
} catch {
  errors.push('Unity ProjectVersion.txt is missing.');
}

await walk(path.join(root, 'Assets'));
for (const file of files) {
  const source = await readFile(file, 'utf8');
  checkDelimiters(source, file);
  const relative = path.relative(root, file).split(path.sep).join('/');
  if (!relative.startsWith('Assets/THE_SHADE/Editor/') && /\\busing\\s+UnityEditor\\b/.test(source))
    errors.push(relative + ': UnityEditor namespace is referenced by runtime code.');
  if (/\\bNotImplementedException\\b/.test(source))
    errors.push(relative + ': NotImplementedException remains in source.');
}

if (files.length === 0) errors.push('No Unity C# files were found.');
if (errors.length) {
  console.error('Unity source structural audit failed:');
  for (const error of errors) console.error('- ' + error);
  process.exit(1);
}

console.log('Unity source structural audit passed for ' + files.length + ' C# files. This check does not replace Unity Editor compilation or device testing.');
