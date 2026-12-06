# AGENTS.md

Instructions for AI coding agents (Claude Code, Codex, Cursor, Copilot…) working in this repository.
Humans: start with [CONTRIBUTING.md](CONTRIBUTING.md), which covers the same ground in more detail.

## What this is

The public portfolio copy of "เธอ ชอบ คุณ / She likes you.", a first-person horror game made in Unity 6 (C#, URP),
played in the browser at https://mybuildinggame.web.app. It holds **only** the game's C# scripts, the README and
its images. The full Unity project is a separate **private** repository because it uses licensed third-party assets.

## Commands

| Task                                 | Command                              |
| ------------------------------------ | ------------------------------------ |
| Bilingual docs check                 | `node tools/check-bilingual.mjs`     |
| README names only existing scripts   | `node tools/check-readme-files.mjs`  |

Requirements: Node.js 24. CI runs both on every pull request. The scripts cannot be compiled here (they need
UnityEngine and the private project's assets); they are compiled and play-tested in the private project.

## Where things live

- `Scripts/`: gameplay scripts. `Scripts/Editor/`: Unity Editor tools.
- `docs/`: README images (cover and screenshots), each kept small.
- `tools/`: CI check scripts. (Not `scripts/`: on Windows it would merge with `Scripts/`.)

## Rules (and why)

1. **`Scripts/` is a copy of the private project's `Assets/Scripts/`.** Change gameplay code in the private project,
   test it in Unity, then copy the files here unchanged. Do not reformat or edit them only here. Why: the two copies
   must match, and code that was never compiled must not be shown to recruiters.
2. **Never add licensed assets** (models, textures, sounds, fonts, scenes, `.unity`/`.prefab` files) or anything
   from `Library/`. Why: their licences do not allow redistribution; that is why the full project is private.
3. **Never commit secrets** (Firebase config, tokens, `.env*`). Why: this repository is public.
4. **Keep the README's script table in step with `Scripts/`.** `tools/check-readme-files.mjs` fails CI when the
   README names a file that is not there.
5. **Everything on GitHub is bilingual: Thai first, then English.**
   - README.md, CONTRIBUTING.md, SECURITY.md: one file each, English under `<a id="english"></a>`, same headings in
     both languages (`tools/check-bilingual.mjs` enforces this in CI).
   - PR and issue bodies: Thai, `---`, English. PR/issue templates and label descriptions are bilingual.
   - PR titles and commit subjects: `English / ไทย`, imperative, under ~72 characters. If both do not fit, English
     subject and Thai as the first body line. Commit bodies: Thai, then English. PRs are squash-merged.
   - English only: branch names, label names, CI job names, code comments and this file.
   Why: teammates who are not strong in English must be able to follow every change; separate translations drift.
6. **Do not weaken the repository protection.** Keep CI least-privilege (`permissions: contents: read`), without
   secrets or deploy steps, keep actions pinned to full commit SHAs, and do not remove the `check-build` job,
   which the `main` ruleset requires. Why: the repository is public.
7. **Ask the maintainer before anything hard to undo or visible to others**: pushing, force-pushing, deleting files
   or branches, merging pull requests, and anything in the private Unity project or the deployed game.
   Explain what will happen and wait for a yes; approval for one action does not cover the next.
   Why: this public copy is what recruiters read, and a force push or a deleted branch can lose work that no new
   commit brings back.

## Workflow

- Never commit to `main` (a ruleset enforces it). Branch as `feature/…`, `fix/…`, `docs/…` or `chore/…`, then open
  a pull request. PRs are squash-merged; branches are deleted after merge.
- One topic per PR. Fill in the PR template (Thai, then English).
- The game is built and deployed from the private project, never from here.
