// Checks that the bilingual docs stay bilingual (AGENTS.md rule 9).
// Each file must have a Thai section, then `<a id="english"></a>`, then an English section
// with the same number of ## / ### headings, so a section added in one language only fails CI.
import { readFileSync } from "node:fs";

const files = ["README.md", "CONTRIBUTING.md", "SECURITY.md"];
const ANCHOR = '<a id="english"></a>';
const THAI = /[฀-๿]/;

function headings(markdown) {
  let inFence = false;
  return markdown.split("\n").filter((line) => {
    if (line.trimStart().startsWith("```")) inFence = !inFence;
    return !inFence && /^#{2,3} /.test(line);
  });
}

const errors = [];
for (const file of files) {
  const text = readFileSync(file, "utf8").replace(/\r\n/g, "\n");
  const parts = text.split(ANCHOR);
  if (parts.length !== 2) {
    errors.push(`${file}: needs exactly one ${ANCHOR} between the Thai and English sections`);
    continue;
  }
  const [thai, english] = parts;
  if (!THAI.test(thai)) errors.push(`${file}: no Thai text before ${ANCHOR}`);
  const th = headings(thai).length;
  const en = headings(english).length;
  if (th === 0 || th !== en) {
    errors.push(`${file}: ${th} Thai headings vs ${en} English headings; both languages need the same sections`);
  }
}

if (errors.length) {
  console.error("Bilingual docs check failed / เอกสารสองภาษาไม่ครบ:\n- " + errors.join("\n- "));
  process.exit(1);
}
console.log(`Bilingual docs OK: ${files.join(", ")}`);
