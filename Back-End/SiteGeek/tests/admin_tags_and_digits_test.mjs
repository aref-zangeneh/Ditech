import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';

const root = path.resolve(import.meta.dirname, '..');
const cssPath = path.join(root, 'src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css');
const infoViewPath = path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Product/_CreateOrUpdate.Info.cshtml');
const scriptsPath = path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml');

const css = fs.readFileSync(cssPath, 'utf8');
const infoView = fs.readFileSync(infoViewPath, 'utf8');
const scripts = fs.readFileSync(scriptsPath, 'utf8');

// 1. Product Tags modern RTL styling
assert.match(css, /\.tag-editor\s*\{[^}]*display:\s*flex\s*!important/s, 'tag-editor must use flex layout');
assert.match(css, /\.tag-editor li:has\(\.tag-editor-tag\)\s*\{[^}]*border-radius:\s*999px\s*!important/s, 'tag chips must be styled as rounded pills');
assert.match(css, /\.tag-editor \.tag-editor-delete:hover i\s*\{/, 'tag delete icon must have hover style');
assert.match(css, /\.dt-tags-hint\s*\{/, 'tags helper hint class must be styled');
assert.match(css, /\.ui-autocomplete\s*\{[^}]*border-radius:\s*10px\s*!important/s, 'autocomplete dropdown must have modern rounded styling');

// 2. Product Tags view configuration
assert.match(infoView, /delimiter:\s*',،;'/, 'tagEditor must accept English comma, Persian comma, and semicolon');
assert.match(infoView, /forceLowercase:\s*false/, 'tagEditor must preserve English uppercase characters like 4K/HDMI');
assert.match(infoView, /class="dt-tags-hint"/, 'ProductTags field must render helper hint');

// 3. Cache buster & global Persian/English digit support
assert.match(css, /\.tag-editor \.tag-editor-spacer\s*\{[^}]*font-size:\s*0\s*!important/s, 'tag-editor-spacer must hide stray delimiter commas');
assert.match(scripts, /daitech-rtl\.css\?v=daitech12/, '_AdminScripts must load daitech-rtl.css?v=daitech12');
assert.match(scripts, /window\.toEnglishDigits\s*=/, '_AdminScripts must define window.toEnglishDigits');
assert.match(scripts, /addEventListener\('keydown',\s*function[\s\S]*?,\s*true\)/, 'keydown capture listener required for Kendo numeric inputs');
assert.match(scripts, /addEventListener\('paste',\s*function[\s\S]*?,\s*true\)/, 'paste capture listener required for numeric inputs');
assert.match(scripts, /addEventListener\('input',\s*function[\s\S]*?,\s*true\)/, 'input capture listener required for numeric inputs');
assert.match(scripts, /addEventListener\('submit',\s*function[\s\S]*?,\s*true\)/, 'submit capture listener required for numeric inputs');
assert.match(scripts, /\['number',\s*'digits',\s*'min',\s*'max',\s*'range'\]/, 'jQuery validator numeric methods must normalize Persian/Arabic digits');

// 4. Functional unit test of toEnglishDigits extracted logic
const fnMatch = scripts.match(/window\.toEnglishDigits\s*=\s*(function\s*\(str\)\s*\{[\s\S]*?\});/);
assert.ok(fnMatch, 'Could not extract window.toEnglishDigits function');
// eslint-disable-next-line no-new-func
const toEnglishDigits = new Function(`return (${fnMatch[1]});`)();

assert.equal(toEnglishDigits('۰۱۲۳۴۵۶۷۸۹'), '0123456789');
assert.equal(toEnglishDigits('٠١٢٣٤٥٦٧٨٩'), '0123456789');
assert.equal(toEnglishDigits('۳۲٬۹۰۰٬۰۰۰'), '32,900,000');
assert.equal(toEnglishDigits('۱۲٫۵'), '12.5');
assert.equal(toEnglishDigits('Mix ۴۲ and 99'), 'Mix 42 and 99');
assert.equal(toEnglishDigits(''), '');
assert.equal(toEnglishDigits(null), '');

console.log('✅ admin_tags_and_digits_test passed (all assertions green)');
