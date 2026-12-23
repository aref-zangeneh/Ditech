import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';

const root = path.resolve(import.meta.dirname, '..');
const pdpPath = path.join(root, 'src/app/store/[id]/page.js');
const tabsPath = path.join(root, 'components/productDetail/ProductDetailsTabsSection.js');

const pdp = fs.readFileSync(pdpPath, 'utf8');
const tabs = fs.readFileSync(tabsPath, 'utf8');

// 1. No hardcoded hero spec cards or fake optical defaults in PDP page.js
assert.ok(!pdp.includes('defaultHeroCards'), 'PDP must not define defaultHeroCards');
assert.ok(!pdp.includes('fallbackOpticalSpecs'), 'PDP must not define fallbackOpticalSpecs');
assert.ok(!pdp.includes('با منبع نور لیزری 3LCD'), 'PDP must not hardcode fake 3LCD technology');
assert.ok(!pdp.includes('3840 × 2160'), 'PDP must not hardcode fake 4K resolution');
assert.ok(!pdp.includes('۴۵۰۰ لومن'), 'PDP must not hardcode fake 4500 lumens');
assert.ok(!pdp.includes('بیش از 1:2,500,000'), 'PDP must not hardcode fake dynamic contrast');
assert.ok(!pdp.includes('پروژکتور لیزری مینی هوشمند'), 'PDP must not hardcode fake highlights');
assert.ok(!pdp.includes('Google TV و اسپیکر بلوتوث'), 'PDP must not hardcode fake Google TV highlight');
assert.ok(!pdp.includes('product.brand || "دای‌تک"'), 'PDP must not fake brand name when empty');
assert.ok(!pdp.includes('product.category || "ویدئو پروژکتور"'), 'PDP must not fake category name when empty');
assert.ok(!pdp.includes('product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک"'), 'PDP must not fake warranty when empty');

// 2. Hero cards and highlights must be conditionally rendered
assert.match(pdp, /heroSpecCards\.length\s*>\s*0\s*\?/, 'heroSpecCards grid must render only when real specs exist');
assert.match(pdp, /productHighlights\.length\s*>\s*0\s*&&/, 'productHighlights grid must render only when real highlights exist');

// 3. No fake bundle fallback specs or fake description in ProductDetailsTabsSection.js
assert.ok(!tabs.includes('fallbackPerItem'), 'Tabs must not define fallbackPerItem');
assert.ok(!tabs.includes('fallbackDescription'), 'Tabs must not define fallbackDescription');
assert.ok(!tabs.includes('بیش از 1:2,500,000'), 'Tabs must not hardcode fake dynamic contrast');
assert.ok(!tabs.includes('selectedBundleItem.brand || "دای‌تک"'), 'Tabs must not fake bundle item brand');
assert.ok(!tabs.includes('selectedBundleItem.category || "ویدئو پروژکتور"'), 'Tabs must not fake bundle item category');
assert.ok(!tabs.includes('selectedBundleItem.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک"'), 'Tabs must not fake bundle item warranty');

// 4. Empty description state shown cleanly
assert.ok(tabs.includes('توضیحاتی برای این محصول ثبت نشده است.'), 'Tabs must show clean empty description message');

// 5. No fake SKU fallback in PDP page.js
assert.ok(!pdp.includes('`DT-${product.id}`'), 'PDP must not invent a fake DT-{id} SKU when SKU is empty');

// 6. Backend DaitechCatalogSeeder must NOT inject fake specs/highlights into unknown admin-created products
const seederPath = path.resolve(root, '../../Back-End/SiteGeek/src/6.API/API/Data/DaitechCatalogSeeder.cs');
const seeder = fs.readFileSync(seederPath, 'utf8');
assert.match(seeder, /if\s*\(!skuProfiles\.TryGetValue\(p\.Sku\s*\?\?\s*string\.Empty,\s*out var prof\)\)\s*continue;/, 'DaitechCatalogSeeder must skip non-demo products');
assert.ok(!seeder.includes('3LCD / DLP حرفه‌ای'), 'DaitechCatalogSeeder must not hardcode fake generic optical specs');

console.log('✅ pdp_no_fake_fallbacks.test passed (all assertions green)');
