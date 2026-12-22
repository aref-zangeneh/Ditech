import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(__dirname, "..");

console.log("=== Navbar Hover Chevron & Storefront Sliders Mousewheel Test ===");

// 1. Verify Navbar uses <NavArrowDownSvg /> for all dropdown triggers (دسته‌بندی، برندها، سایر)
const navbarPath = path.join(root, "layout", "Navbar.js");
const navbarSrc = fs.readFileSync(navbarPath, "utf8");
const navArrowMatches = navbarSrc.match(/<NavArrowDownSvg\s*\/>/g) || [];
assert.ok(
  navArrowMatches.length >= 3,
  `Expected >= 3 <NavArrowDownSvg /> usages (دسته‌بندی، برندها، سایر), found ${navArrowMatches.length}`
);
assert.equal(
  navbarSrc.includes("<Image src={arrowDown}"),
  false,
  "Navbar.js should no longer use static <Image src={arrowDown}> which ignores hover orange color"
);
console.log(`[PASS] 1. Navbar uses <NavArrowDownSvg /> (${navArrowMatches.length}x) so all dropdown chevrons turn orange on hover`);

// 2. Verify all 9 Swiper components enable Mousewheel (trackpad/mouse horizontal scroll) + grabCursor
const sliderFiles = [
  "components/categorySlider/categorySlider.js",
  "components/discountSlider/discountSlider.js",
  "components/productSlider/productSlider.js",
  "components/brands/Brands.js",
  "components/blogs/blogs.js",
  "components/mainBanner/MainBanner.js",
  "components/productDetail/RelatedProductsSlider.js",
  "components/productDetail/QuickAccessoriesSection.js",
  "components/checkout/cart/RecommendedProductsSlider.js",
];

for (const rel of sliderFiles) {
  const src = fs.readFileSync(path.join(root, rel), "utf8");
  assert.ok(src.includes("Mousewheel"), `${rel} missing Mousewheel import/module`);
  assert.ok(src.includes("forceToAxis: true"), `${rel} missing mousewheel forceToAxis: true`);
  assert.ok(src.includes("releaseOnEdges: true"), `${rel} missing mousewheel releaseOnEdges: true`);
  assert.ok(src.includes("grabCursor={true}"), `${rel} missing grabCursor={true}`);
  console.log(`[PASS] 2. ${rel} -> Mousewheel (trackpad/mouse) + grabCursor enabled`);
}

console.log("=== ALL NAVBAR & SLIDER CHECKS PASSED ===");
