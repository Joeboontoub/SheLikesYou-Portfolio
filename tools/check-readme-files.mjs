// Fails if README.md names a C# file that is not in Scripts/.
// Why: Scripts/ is a manual copy from the private Unity project, so a renamed or removed
// script can leave the README pointing at a file that recruiters will not find.
import { readFileSync, readdirSync } from "node:fs";
import { join } from "node:path";

function listCs(dir) {
  return readdirSync(dir, { withFileTypes: true }).flatMap((entry) =>
    entry.isDirectory() ? listCs(join(dir, entry.name)) : entry.name.endsWith(".cs") ? [entry.name] : [],
  );
}

const existing = new Set(listCs("Scripts"));
const named = new Set([...readFileSync("README.md", "utf8").matchAll(/`([A-Za-z0-9_]+\.cs)`/g)].map((m) => m[1]));
const missing = [...named].filter((name) => !existing.has(name));

if (missing.length > 0) {
  console.error(`README.md names scripts that are not in Scripts/: ${missing.join(", ")}`);
  process.exit(1);
}
console.log(`README scripts OK: ${named.size} named, all present in Scripts/ (${existing.size} files).`);
