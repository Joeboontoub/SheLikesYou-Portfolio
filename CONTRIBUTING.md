<h1 align="center">🤝 วิธีร่วมพัฒนา <sub>(Contributing)</sub></h1>

<p align="center">
  คู่มือนี้อธิบายว่า repo นี้ทำงานอย่างไร และส่ง pull request ได้อย่างไร<br>
  <i>This guide explains how this repository works and how to send a pull request.</i>
</p>

<p align="center">
  <a href="README.md"><b>← README</b></a>
  &nbsp;·&nbsp;
  <a href="SECURITY.md"><b>🔒 SECURITY.md</b></a>
  &nbsp;·&nbsp;
  <a href="AGENTS.md"><b>🤖 AGENTS.md</b></a>
  &nbsp;·&nbsp;
  <a href="#english">English ↓</a>
</p>

> ⚠️ ไฟล์นี้มีสองภาษาในไฟล์เดียว **แก้ส่วนภาษาไทยต้องแก้ส่วนภาษาอังกฤษใน commit เดียวกันเสมอ** (และกลับกัน)
> This file is bilingual. **Change the Thai and English sections together, in the same commit.**

---

## 🇹🇭 ภาษาไทย

### 1. repo นี้คืออะไร

repo นี้เป็น**ฉบับสาธารณะสำหรับแสดงผลงาน** มีเฉพาะโค้ด C# ของเกม README และรูปประกอบ
โปรเจกต์ Unity ฉบับเต็มเป็น repo แบบ private เพราะใช้ asset ที่มีลิขสิทธิ์ (โมเดล texture เสียง ฟอนต์) ซึ่งห้ามเผยแพร่ต่อ
จึง compile หรือเปิดเกมจาก repo นี้โดยตรงไม่ได้ ถ้าอยากลองเล่น ให้เข้า https://mybuildinggame.web.app

### 2. โครงสร้างโปรเจกต์

```
Scripts/          สคริปต์เกมเพลย์ (คัดลอกจาก Assets/Scripts/ ของโปรเจกต์ private)
Scripts/Editor/   เครื่องมือใน Unity Editor
docs/             ภาพปกและภาพหน้าจอที่ใช้ใน README
tools/            สคริปต์ที่ CI ใช้ตรวจเอกสาร
```

### 3. การตัดสินใจด้านดีไซน์ (กรุณาคงไว้ หรือคุยกันก่อนเปลี่ยน)

| การตัดสินใจ | เหตุผล |
| --- | --- |
| แก้โค้ดในโปรเจกต์ private ก่อน แล้วค่อยคัดลอกมาที่นี่โดยไม่แก้ | โค้ดที่แสดงต้องเป็นโค้ดที่ compile และเล่นได้จริง และสองที่ต้องตรงกัน |
| ไม่ใส่ asset ฉาก หรือ prefab | asset มีลิขสิทธิ์ของผู้สร้างภายนอก |
| สคริปต์ตรวจอยู่ใน `tools/` ไม่ใช่ `scripts/` | บน Windows ชื่อ `scripts/` จะรวมกับ `Scripts/` เป็นโฟลเดอร์เดียวกัน |
| ทุกอย่างบน GitHub มีสองภาษา (ไทยก่อน แล้วอังกฤษ) | ให้คนที่ไม่เก่งภาษาอังกฤษตามงานได้ทุกขั้น และถ้าแยกไฟล์ ฉบับแปลจะค่อย ๆ ไม่ตรงกัน |

### 4. ขั้นตอนการแก้ไข

1. **แจ้งปัญหาหรือเสนอไอเดีย** ด้วย template ของ issue
2. **สร้าง branch** จาก `main` ล่าสุด: `git switch main && git pull && git switch -c docs/short-description`
3. **แก้งาน** ให้มีเรื่องเดียวต่อ PR ถ้าเป็นโค้ด ให้คัดลอกจากโปรเจกต์ที่ทดสอบใน Unity แล้ว
4. **ตรวจในเครื่อง** ด้วยคำสั่งเดียวกับที่ CI รัน (ต้องมี Node.js 24):
   ```bash
   node tools/check-bilingual.mjs
   node tools/check-readme-files.mjs
   ```
5. **Commit** บรรทัดแรกใช้รูปแบบ `English / ไทย` ขึ้นต้นด้วยคำกริยา รวมไม่เกิน ~72 ตัวอักษร เช่น
   `Sync ghost scripts / อัปเดตสคริปต์ผี` ถ้ายาวเกิน ให้บรรทัดแรกเป็นอังกฤษ แล้วใส่ภาษาไทยเป็นบรรทัดแรกของเนื้อหา
   เนื้อหาอธิบายว่า*ทำไม* เป็นภาษาไทยก่อนแล้วตามด้วยอังกฤษ
6. **Push แล้วเปิด pull request** ตั้งชื่อ PR แบบเดียวกับ commit (PR จะถูก squash และชื่อ PR จะกลายเป็น commit บน `main`)
   เขียนภาษาไทยก่อน แล้วตามด้วยอังกฤษใต้เส้น `---`
7. **เอกสารสองภาษา** ถ้าแก้ README, CONTRIBUTING หรือ SECURITY ต้องแก้ทั้งสองภาษาใน commit เดียวกัน

### 5. รีวิวและ merge

| ตั้งค่า | ทำไม |
| --- | --- |
| `main`: ต้องผ่าน PR และ CI (`check-build`) ห้าม force push ห้ามลบ ใช้กับผู้ดูแลด้วย | เอกสารที่ไม่ครบสองภาษาหรืออ้างไฟล์ที่ไม่มีจะเข้า `main` ไม่ได้ |
| จำนวนคน approve ที่ต้องมี: **0** | ตอนนี้มีผู้ดูแลคนเดียว และ GitHub ไม่ให้ approve PR ของตัวเอง **เมื่อมีคนเข้าทีมเพิ่ม ให้เปลี่ยนเป็น 1** และเปิด "Require review from Code Owners" |
| merge ได้แบบ squash อย่างเดียว และลบ branch อัตโนมัติหลัง merge | `main` มีหนึ่ง commit ต่อหนึ่งเรื่อง |
| Dependabot, secret scanning และ push protection | ดู [SECURITY.md](SECURITY.md) |

การ build และ deploy เกมทำจากโปรเจกต์ private โดยผู้ดูแลเท่านั้น

---

<a id="english"></a>

## 🇬🇧 English

### 1. What this repository is

This is the **public portfolio copy**: only the game's C# code, the README and its images.
The full Unity project is a private repository because it uses licensed assets (models, textures, sounds, fonts)
that may not be redistributed, so the game cannot be compiled or opened from here. To play it, go to
https://mybuildinggame.web.app.

### 2. How the project is organised

```
Scripts/          gameplay scripts (copied from the private project's Assets/Scripts/)
Scripts/Editor/   Unity Editor tools
docs/             cover and screenshots used in the README
tools/            scripts CI uses to check the docs
```

### 3. Design decisions (please keep them, or discuss first)

| Decision | Why |
| --- | --- |
| Change code in the private project first, then copy it here unchanged | The code shown must be code that compiles and plays, and both copies must match. |
| No assets, scenes or prefabs | The assets are licensed from third-party creators. |
| Check scripts live in `tools/`, not `scripts/` | On Windows, `scripts/` and `Scripts/` would be the same folder. |
| Everything on GitHub is bilingual (Thai first, then English) | Teammates who are not strong in English can follow every step; separate translations drift. |

### 4. Making a change

1. **Report a bug or suggest an idea** with an issue template.
2. **Create a branch** from an up-to-date `main`: `git switch main && git pull && git switch -c docs/short-description`
3. **Make the change.** One topic per PR. Code must be copied from the project where it was tested in Unity.
4. **Check locally**, the same checks CI runs (needs Node.js 24):
   ```bash
   node tools/check-bilingual.mjs
   node tools/check-readme-files.mjs
   ```
5. **Commit** with an `English / ไทย` subject, imperative, under ~72 characters, e.g.
   `Sync ghost scripts / อัปเดตสคริปต์ผี`. If both do not fit, English subject and Thai as the first body line.
   Explain _why_ in the body, in Thai and then English.
6. **Push and open a pull request.** Title it like a commit (PRs are squash-merged, so the title becomes the commit on
   `main`). Write Thai first, then English below the `---` line.
7. **Bilingual docs.** When you change README, CONTRIBUTING or SECURITY, change both languages in the same commit.

### 5. Review and merge

| Setting | Why |
| --- | --- |
| `main`: pull request and passing CI (`check-build`) required; no force push or deletion; applies to the maintainer too | Docs that are not bilingual or that name missing files cannot reach `main`. |
| Required approvals: **0** | There is one maintainer, and GitHub does not let you approve your own PR. **When a teammate joins, raise it to 1** and turn on "Require review from Code Owners". |
| Squash merge only; branches deleted after merge | One commit per topic on `main`. |
| Dependabot, secret scanning and push protection | See [SECURITY.md](SECURITY.md). |

The game is built and deployed from the private project, by the maintainer only.
