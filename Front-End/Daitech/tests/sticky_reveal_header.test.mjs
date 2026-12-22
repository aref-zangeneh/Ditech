import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const navbarSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/layout/Navbar.js"),
  "utf8"
);

console.log("=== Smart Sticky Reveal-on-Scroll-Up Header Test ===");

// 1. Passive scroll listener tracks scroll direction and toggles headerVisible
assert.match(
  navbarSrc,
  /window\.addEventListener\("scroll",\s*handleScroll,\s*\{\s*passive:\s*true\s*\}\)/,
  "Navbar must attach a passive scroll listener"
);
assert.match(
  navbarSrc,
  /if\s*\(delta\s*>\s*6\)\s*\{\s*setHeaderVisible\(false\)/,
  "Navbar must hide header when scrolling down past threshold"
);
assert.match(
  navbarSrc,
  /else\s+if\s*\(delta\s*<\s*-4\)\s*\{\s*setHeaderVisible\(true\)/,
  "Navbar must reveal header immediately when scrolling up from anywhere"
);

// 2. Both Desktop and Mobile headers use sticky top-0 and translate-y-0 / -translate-y-full
assert.match(
  navbarSrc,
  /data-testid="desktop-site-header"[\s\S]{0,200}sticky top-0[\s\S]{0,200}transition-transform/,
  "Desktop header must be sticky top-0 with smooth transform transition"
);
assert.match(
  navbarSrc,
  /data-testid="mobile-site-header"[\s\S]{0,200}sticky top-0[\s\S]{0,200}transition-transform/,
  "Mobile header must be sticky top-0 with smooth transform transition"
);

// 3. Keeps header visible while search/menus/drawer are open
assert.match(
  navbarSrc,
  /const\s+shouldShowHeader\s*=\s*headerVisible\s*\|\|\s*focused\s*\|\|\s*Boolean\(activeMenu\)\s*\|\|\s*sideBarMenu\s*\|\|\s*mobileSearchOpen;/,
  "Header must stay visible whenever search, dropdowns, or drawer are active"
);

console.log("[PASS] 1. Scroll-down hides and scroll-up reveals header smoothly on desktop & mobile");
console.log("[PASS] 2. Header stays pinned while dropdowns/search/drawer are active");
console.log("=== ALL STICKY REVEAL HEADER CHECKS PASSED ===");
