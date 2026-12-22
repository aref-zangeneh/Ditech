import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(__dirname, "..");

console.log("=== Projector Selector ('با توجه به نیازت انتخاب کن!') Uniform Hover Test ===");

const projectorPath = path.join(root, "components", "projectorCategory", "projector.js");
const src = fs.readFileSync(projectorPath, "utf8");

// 1. Must use unified inline <TabIcon> instead of mismatched static SVGs
assert.ok(src.includes("function TabIcon("), "Expected unified TabIcon component");
assert.ok(src.includes("<TabIcon type={item.key} isActive={isActive} />"), "Expected <TabIcon> rendered for all 4 tabs");
assert.equal(
  src.includes("projector-application.svg"),
  false,
  "Should not import static orange-baked projector-application.svg"
);
assert.ok(
  src.includes('const circleFill = isActive ? "rgba(255, 255, 255, 0.18)" : "#FFF3EB"'),
  "Expected uniform active/inactive circleFill for all 4 tabs"
);
assert.ok(
  src.includes('const strokeColor = isActive ? "#FFFFFF" : "#F57313"'),
  "Expected uniform active/inactive strokeColor for all 4 tabs"
);

console.log("[PASS] 1. All 4 selector tabs share unified dynamic TabIcon active/inactive colors");
console.log("=== ALL PROJECTOR SELECTOR CHECKS PASSED ===");
