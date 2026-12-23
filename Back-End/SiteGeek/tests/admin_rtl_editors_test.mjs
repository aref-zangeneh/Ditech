import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const richEditorSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/EditorTemplates/RichEditor.cshtml"),
  "utf8"
);
const tinymceCssSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/tinymce-fa-content.css"),
  "utf8"
);
const adminCssSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css"),
  "utf8"
);
const adminScriptsSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml"),
  "utf8"
);

console.log("=== Global Admin RTL RichEditor & Persian Textarea Normalization Test ===");

// 1. RichEditor detects RTL working language, sets directionality, Persian content_css, and Persian normalizer
assert.match(richEditorSrc, /directionality:\s*"@\(isRtl \? "rtl" : "ltr"\)"/, "RichEditor must set TinyMCE directionality dynamically");
assert.match(richEditorSrc, /tinymce-fa-content\.css/, "RichEditor must load tinymce-fa-content.css in RTL mode");
assert.match(richEditorSrc, /normalizePersianNodes/, "RichEditor must normalize Arabic yeh/kaf to Persian characters on paste/blur");
assert.match(richEditorSrc, /language = "fa_IR";/, "RichEditor must default to fa_IR language pack when RTL");

// 2. tinymce-fa-content.css sets RTL direction, right alignment, and yekanbakh Persian font
assert.match(tinymceCssSrc, /font-family:\s*yekanbakh/, "tinymce-fa-content.css must declare yekanbakh font");
assert.match(tinymceCssSrc, /direction:\s*rtl;\s*text-align:\s*right;/, "tinymce-fa-content.css must enforce RTL right-aligned body");

// 3. Global Admin CSS styles .tox.tox-tinymce and RTL textarea.form-control cleanly
assert.match(adminCssSrc, /\.tox\.tox-tinymce/, "daitech-rtl.css must style TinyMCE frames");
assert.match(adminCssSrc, /html\[dir="rtl"\] textarea\.form-control:not\(\[dir="ltr"\]\)/, "daitech-rtl.css must enforce RTL & Persian typography on all textareas");

// 4. Global Admin scripts bump cache tag and normalize plain textareas in RTL
assert.match(adminScriptsSrc, /daitech-rtl\.css\?v=daitech10/, "_AdminScripts.cshtml must bust CSS cache to daitech10");
assert.match(adminScriptsSrc, /normalizePersianString/, "_AdminScripts.cshtml must normalize Arabic yeh/kaf in plain RTL textareas");

console.log("[PASS] 1. RichEditor (TinyMCE) enforces RTL direction, fa_IR UI, yekanbakh font, and Persian normalization");
console.log("[PASS] 2. All Admin textareas and TinyMCE frames use clean RTL styling & Persian normalization");
console.log("=== ALL ADMIN RTL EDITOR & TEXTAREA CHECKS PASSED ===");
