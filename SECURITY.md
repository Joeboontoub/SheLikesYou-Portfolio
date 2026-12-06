<h1 align="center">🔒 ความปลอดภัย <sub>(Security policy)</sub></h1>

<p align="center">
  <a href="README.md"><b>← README</b></a>
  &nbsp;·&nbsp;
  <a href="#english">English ↓</a>
</p>

> ⚠️ ไฟล์นี้มีสองภาษาในไฟล์เดียว **แก้ภาษาหนึ่งต้องแก้อีกภาษาใน commit เดียวกัน**
> This file is bilingual. **Change the Thai and English sections together, in the same commit.**

---

## 🇹🇭 ภาษาไทย

### แจ้งช่องโหว่

**อย่าเปิด issue สาธารณะ** ให้แจ้งแบบส่วนตัวที่
[Security → Report a vulnerability](https://github.com/Joeboontoub/SheLikesYou-Portfolio/security/advisories/new)
ผู้ดูแลจะตอบกลับภายใน 7 วัน และจะเปิดเผยรายละเอียดหลังจากแก้ไขแล้วเท่านั้น

### ขอบเขต

- โค้ด C# ใน `Scripts/` และเกมบนเว็บ https://mybuildinggame.web.app (ดูแลเฉพาะ `main` ล่าสุด)
- เกมไม่มีระบบบัญชีผู้เล่น ไม่ส่งข้อมูลไปที่ server และไม่เก็บข้อมูลส่วนตัว
- repo นี้ไม่มีความลับ (token, key, รหัสผ่าน) และไม่ควรมีเลย

### สิ่งที่ repo นี้ทำไว้แล้ว

| มาตรการ | ป้องกันอะไร |
| --- | --- |
| Secret scanning + push protection | GitHub บล็อกการ push ที่มี token หรือ key |
| Dependabot (GitHub Actions) | action ใน CI ได้รับการอัปเดตเมื่อมีช่องโหว่ |
| Ruleset ของ `main` | ต้องผ่าน pull request และ CI ห้าม force push และห้ามลบ branch |
| CI ใช้สิทธิ์แค่อ่าน ไม่มี secret ไม่ deploy และล็อก action ด้วย commit SHA | action ที่ถูกแก้ไขหรือถูกยึด tag จะไม่ถูกนำมารัน |
| โปรเจกต์ Unity ฉบับเต็มเก็บเป็น private | asset ที่มีลิขสิทธิ์ไม่ถูกเผยแพร่ |

---

<a id="english"></a>

## 🇬🇧 English

### Reporting a vulnerability

**Do not open a public issue.** Report it privately at
[Security → Report a vulnerability](https://github.com/Joeboontoub/SheLikesYou-Portfolio/security/advisories/new).
The maintainer replies within 7 days and discloses details only after a fix is released.

### Scope

- The C# code in `Scripts/` and the web game at https://mybuildinggame.web.app (latest `main` only).
- The game has no player accounts, sends nothing to a server and stores no personal data.
- This repository holds no secrets (tokens, keys, passwords) and never should.

### What this repository already does

| Measure | Protects against |
| --- | --- |
| Secret scanning + push protection | GitHub blocks pushes that contain tokens or keys |
| Dependabot (GitHub Actions) | Actions used in CI are updated when they have a vulnerability |
| Ruleset on `main` | Changes need a pull request and passing CI; no force pushes or deletion |
| CI with read-only permissions, no secrets, no deploys, actions pinned to commit SHAs | A modified or hijacked action tag cannot run |
| The full Unity project is kept private | Licensed assets are not redistributed |
