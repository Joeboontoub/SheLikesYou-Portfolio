<p align="center">
  <img src="docs/cover.png" alt="เธอ ชอบ คุณ — She likes you." width="100%">
</p>

<h1 align="center">เธอ ชอบ คุณ <sub>(She likes you.)</sub></h1>

<p align="center">
  เกมสยองขวัญมุมมองบุคคลที่หนึ่ง พัฒนาด้วย Unity — เล่นได้ทันทีบนเบราว์เซอร์ ทั้งคอมพิวเตอร์และมือถือ<br>
  <i>A first-person horror game made in Unity — playable in the browser on desktop and mobile.</i>
</p>

<p align="center">
  <a href="https://mybuildinggame.web.app/"><b>▶ เล่นเลย / Play now</b></a>
  &nbsp;·&nbsp;
  <a href="https://youtu.be/ygsUEgjmWmQ"><b>🎬 วิดีโอเกมเพลย์ / Gameplay video</b></a>
  &nbsp;·&nbsp;
  <a href="CONTRIBUTING.md">🤝 Contributing</a>
  &nbsp;·&nbsp;
  <a href="SECURITY.md">🔒 Security</a>
  &nbsp;·&nbsp;
  <a href="#english">English ↓</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6-000000?logo=unity" alt="Unity 6">
  <img src="https://img.shields.io/badge/C%23-scripts-512BD4?logo=csharp" alt="C#">
  <img src="https://img.shields.io/badge/URP-render%20pipeline-444" alt="URP">
  <img src="https://img.shields.io/badge/WebGL-desktop%20%2B%20mobile-990000?logo=webgl" alt="WebGL">
  <img src="https://img.shields.io/badge/Firebase-Hosting-FFCA28?logo=firebase&logoColor=black" alt="Firebase Hosting">
  <a href="https://github.com/Joeboontoub/SheLikesYou-Portfolio/actions/workflows/ci.yml"><img src="https://github.com/Joeboontoub/SheLikesYou-Portfolio/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT%20(code)-blue" alt="License: MIT (code only)"></a>
</p>

---

## 🇹🇭 ภาษาไทย

### เกี่ยวกับเกม

> *เมื่อคุณถูกสั่งให้เข้ามาเก็บของ<br>
> ในที่ทำงาน ที่ทุกคนกลับหมดแล้ว<br>
> โดยคุณต้องหาของส่วนตัว 9 ชิ้น<br>
> และออกไปจากที่นี่*
>
> *แต่!!<br>
> ระวัง 'เธอ' เอาไว้ให้ดี...*

ผู้เล่นต้องสำรวจที่ทำงานหลายชั้นยามค่ำคืน ใช้ลิฟต์และบันไดเดินทาง ค้นหาของส่วนตัว 9 ชิ้นตามลำดับ แล้วหากุญแจเพื่อออกทางประตู
ระหว่างทางจะมี "เธอ" คอยตามหลอก ทั้งโผล่จากเพดาน คลานไล่ตามบนฝ้า เดินผ่านในความมืด และไล่ล่าเมื่อหยิบของบางชิ้น

### ภาพในเกม

| Intro และวิธีเล่น | แผงภารกิจ (บอกชั้นของชิ้นที่ต้องหา) |
|---|---|
| <img src="docs/screenshot-intro.jpg" alt="หน้า Intro พร้อมสรุปวิธีเล่น" width="420"> | <img src="docs/screenshot-mission.png" alt="แผงภารกิจมุมซ้ายบน บอกชิ้นที่ต้องหาและชั้น" width="420"> |

### ระบบที่พัฒนาในโปรเจกต์นี้

**เกมเพลย์**
- **ระบบภารกิจ** — เก็บของ 9 ชิ้นตามลำดับ แผงมุมซ้ายบนบอกชิ้นที่ต้องหา อยู่ชั้นไหน และความคืบหน้า (x/9) เก็บครบชั้นแล้วมีข้อความบอกให้ขึ้นลิฟต์ไปชั้นถัดไป เก็บครบทุกชิ้นแล้วปลดล็อกทางออกและเข้าสู่ฉากจบ
- **Intro สำหรับผู้เล่นใหม่** — เล่าเรื่องพร้อมสรุปวิธีเล่น (ตามปุ่มของคอมพิวเตอร์หรือมือถือ) กดครั้งแรกแสดงข้อความทั้งหมด กดครั้งที่สองเริ่มเกม ข้อความขยายตามขนาดจอ
- **ระบบโต้ตอบ** — ยิง Raycast จากกลางจอ คลิกเพื่อเปิดประตู/กดปุ่ม กดค้างเพื่อถือของ กด E เพื่อเก็บหรือกิน
- **ลิฟต์ที่ทำงานได้จริง** — กดเรียกจากหน้าชั้นหรือกดในห้องลิฟต์ จอแสดงชั้นเปลี่ยนตามความสูงจริง ประตูปิดอัตโนมัติและรอถ้ามีผู้เล่นยืนขวาง
- **ไฟฉาย** ที่หันตามมุมกล้อง
- **เกิดใหม่หลังโดนจับ** — ไม่ต้องเริ่มเกมใหม่ทั้งหมด ฉากโหลดใหม่โดยเก็บของที่ได้ไว้ ผู้เล่นเกิดหน้าลิฟต์ของชั้นที่กำลังหา (คำนวณจากกรอบของบานประตูลิฟต์) และของชิ้นที่ทำให้ผีไล่จะกลับมาที่เดิม

**AI ผีและการหลอก**
- **ผีไล่ล่า** — เริ่มไล่เมื่อหยิบกุญแจ มีจุดเริ่ม จุดหนีถึงเส้นชัย และฉากโดนจับ (กล้องสั่น, เปลี่ยนแอนิเมชัน, ผีพุ่งเข้าหน้ากล้อง)
- **ผีคลานบนเพดาน** — ล็อกความสูงติดฝ้าและหันหน้าแบบห้อยหัว (ใช้ `Quaternion.LookRotation` โดยกำหนดทิศ up เป็น `Vector3.down`) หายไปเมื่อคลานมาถึงตัวผู้เล่น ผู้เล่นออกจากชั้น หรือครบ 30 วินาที
- **ผีห้อยหัวจากเพดาน** — พุ่งทะลุฝ้าลงมาจ้องหน้าผู้เล่นแล้วกระชากกลับ
- **"เธอ" โผล่ข้างหลังแบบสุ่ม** — เช็กว่าตำแหน่งที่จะโผล่มองเห็นได้ (ไม่มีผนังบัง) อยู่ชั้นเดียวกันและมีพื้นที่ว่าง เธอจะหายไปไม่นานหลังผู้เล่นหันมาเห็น
- **ผีรอที่โถงลิฟต์** — หลังเก็บของแต่ละชิ้น ผีจะไปยืนรอที่โถงลิฟต์ของชั้นนั้น โผล่เฉพาะตอนที่ผู้เล่นมองไม่เห็นจุดนั้นและไม่มีการหลอกอื่นกำลังเล่นอยู่ แล้วหายไปเมื่อผู้เล่นจ้องค้างหรือเดินเข้าใกล้
- **ScareFX** — ระบบเอฟเฟกต์กลางที่ผีทุกตัวใช้ร่วมกัน ได้แก่ จอสั่น ขอบจอแดง ไฟกะพริบ และ "ความเงียบก่อนผีโผล่"

**เสียงและบรรยากาศ**
- **AmbienceManager** — เสียงหลอนวนตลอดเกม และสุ่มเสียงเล็กๆ จากด้านหลังผู้เล่น (เสียง 3D) ความถี่และความดังเพิ่มขึ้นตามความคืบหน้าของภารกิจ

**UI และรองรับหลายแพลตฟอร์ม**
- **เมนูทั้งหมดสร้างด้วยโค้ด** — เมนูหลัก (START / MOVE / EXIT), เมนูหยุดเกม, ป้ายปุ่มควบคุม และไอคอนคีย์บอร์ด/เมาส์ที่วาดเองด้วยโค้ด (`UIIconFactory`) ไม่ใช้ไฟล์รูป
- **รองรับมือถือ** — จอยสติ๊กลอยฝั่งซ้าย ลากนิ้วฝั่งขวาเพื่อมอง และปุ่มต่างๆ บนจอ ความไวคำนวณตามความสูงจอเพื่อให้เท่ากันทุกขนาดหน้าจอ
- **แสดงภาษาไทยถูกต้อง** — แก้ปัญหาสระบน/ล่างและวรรณยุกต์ซ้อนกัน พร้อมข้อความ Intro แบบพิมพ์ดีดทีละตัว

**เครื่องมือใน Unity Editor (Editor Tools)**
- `Tools > Optimize Textures for Web` — ลดขนาด texture เฉพาะตอน build WebGL (ไม่แก้ไฟล์ต้นฉบับ ย้อนกลับได้)
- `Tools > Setup Ambience` / `Setup She Appears` — สร้างระบบในฉากพร้อมใส่ไฟล์เสียงและโมเดลให้อัตโนมัติ
- `Tools > Replace Audio Clip` / `Spatial Blend Fixer` — แก้ AudioSource หลายตัวพร้อมกัน (รองรับ Undo)

### การปรับให้เล่นบนเว็บได้ลื่น
- ลดขนาด build จาก **~440 MB เหลือ ~160 MB** ด้วยการเปิดบีบอัด Gzip และจำกัดขนาด texture สำหรับ WebGL (198 ไฟล์)
- ทำหน้าเว็บ (WebGL Template) เอง พร้อมหน้าแจ้งเตือนสำหรับผู้เล่นบนมือถือก่อนโหลดเกม
- Deploy ขึ้น Firebase Hosting

### วิธีเล่น

| การกระทำ | คอมพิวเตอร์ | มือถือ |
|---|---|---|
| เดิน / วิ่ง | `W A S D` / `Shift` | จอยซ้าย (ดันสุด = วิ่ง) |
| มองรอบตัว | เมาส์ | ลากนิ้วฝั่งขวา |
| กระโดด | `Space` | ปุ่มกระโดด |
| เปิดประตู / กดปุ่ม | คลิกซ้าย | แตะ |
| ถือของ | กดคลิกซ้ายค้าง | กดค้าง |
| เก็บของ / กิน | `E` | ปุ่มเก็บ |
| ไฟฉาย | `L` | ปุ่มไฟฉาย |
| ป้ายปุ่มควบคุม / หยุดเกม | `H` / `ESC` | ปุ่ม II |

### เทคโนโลยีที่ใช้
Unity 6 · C# · Universal Render Pipeline (URP) · Cinemachine · Input System · WebGL · Firebase Hosting · Git + Git LFS

### โครงสร้างโค้ด
สคริปต์ที่เขียนสำหรับเกมนี้อยู่ใน [`Scripts/`](Scripts/) (ส่วน Editor Tools อยู่ใน [`Scripts/Editor/`](Scripts/Editor/))

> repo นี้มีเฉพาะโค้ด C# ที่เขียนสำหรับเกม ส่วนโปรเจกต์ Unity ฉบับเต็มใช้ asset ที่มีลิขสิทธิ์ จึงเก็บไว้เป็น private

| ไฟล์ | หน้าที่ |
|---|---|
| `GameManager.cs` | สถานะเกม, ภารกิจ, Intro, ฉากจบ |
| `GameMenuUI.cs`, `UIIconFactory.cs` | เมนูและ UI ที่สร้างด้วยโค้ด |
| `PlayerInteractor.cs`, `InteractableProp.cs` | การโต้ตอบกับวัตถุ |
| `ElevatorController.cs`, `ElevatorButton.cs`, `ElevatorDisplay.cs` | ระบบลิฟต์ |
| `ChaseStartTrigger.cs`, `GhostCeilingChase.cs`, `GhostHangTrigger.cs`, `GhostWalkBy.cs`, `SheAppears.cs`, `GhostVanishWhenSeen.cs` | ผีและเหตุการณ์หลอก |
| `ScareFX.cs`, `AmbienceManager.cs` | เอฟเฟกต์และเสียงบรรยากาศ |
| `MobileControls.cs`, `MobileInput.cs` | ปุ่มควบคุมบนมือถือ |

### เครดิต
โมเดล 3D, texture, เสียง และฟอนต์ ใช้ asset จากผู้สร้างภายนอก (เช่น Unity Asset Store) ลิขสิทธิ์เป็นของเจ้าของแต่ละราย
ส่วนการออกแบบเกม ฉาก ระบบเกมเพลย์ และโค้ด C# ใน `Scripts/` เป็นงานของโปรเจกต์นี้

### สัญญาอนุญาต
โค้ดใน `Scripts/` ใช้สัญญาอนุญาต [MIT](LICENSE) ส่วนชื่อเกม เนื้อเรื่อง ภาพใน `docs/` และ asset จากผู้สร้างภายนอกไม่อยู่ภายใต้สัญญานี้
ถ้าอยากร่วมพัฒนา อ่าน [CONTRIBUTING.md](CONTRIBUTING.md) และแจ้งช่องโหว่ตาม [SECURITY.md](SECURITY.md)

---

<a id="english"></a>

## 🇬🇧 English

### About the game

> *You've been told to come back and collect your things<br>
> from the workplace, after everyone else has gone home.<br>
> You must find your 9 personal belongings<br>
> and get out of here.*
>
> *But!!<br>
> Watch out for "her"...*

Explore your multi-floor workplace at night, using a working elevator and the stairs. Find your 9 belongings in order, grab the key and get out through the exit.
Along the way, "she" haunts you: dropping from the ceiling, crawling after you across it, walking past in the dark, and chasing you down when you pick up certain items.

### Screenshots

| Intro with how-to-play | Objective panel (shows the item's floor) |
|---|---|
| <img src="docs/screenshot-intro.jpg" alt="Intro screen with the how-to-play summary" width="420"> | <img src="docs/screenshot-mission.png" alt="Top-left objective panel showing the item and its floor" width="420"> |

### Features built in this project

**Gameplay**
- **Mission system** — collect 9 items in sequence. A top-left panel shows the current item, which floor it is on and an x/9 progress counter; finishing a floor tells the player to take the elevator to the next one. Collecting everything unlocks the exit and triggers the ending.
- **New-player intro** — the story is followed by a short how-to-play summary (desktop or mobile wording). The first press reveals the whole text, the second starts the game, and the text scales with the screen size.
- **Interaction system** — raycast from the screen center: click to open doors or press buttons, hold to carry objects, press E to pick up or eat.
- **Working elevator** — call it from any floor or use the cabin panel. The floor display follows the cabin's real height, and the doors close automatically but wait while the player stands in the way.
- **Flashlight** that follows the camera direction.
- **Respawn after being caught** — no full restart. The scene reloads with the collected items kept, the player respawns in front of the elevator on the floor they are searching (placed from the elevator door panels' bounds), and the item that triggered the chase is put back.

**Ghost AI & scares**
- **Chase sequence** — triggered by picking up the key, with a start point, a finish line to escape to, and a caught sequence (camera shake, animation switch, ghost lunging at the camera).
- **Ceiling crawler** — locked to the ceiling height and rotated upside-down toward the player (`Quaternion.LookRotation` with `Vector3.down` as the up vector). It vanishes when it reaches the player, when the player leaves the floor, or after 30 seconds.
- **Ceiling drop** — bursts through the ceiling, hangs face-to-face with the player, then snaps back up.
- **"She appears" behind you** — picks a random spawn behind the player that is in line of sight (no walls), on the same floor and has free space. She vanishes shortly after the player turns to look.
- **Ghost in the elevator lobby** — after each item, a ghost waits in that floor's elevator lobby. It only appears while the player cannot see the spot and no other scare is playing, and vanishes when the player stares at it or walks up to it.
- **ScareFX** — one shared effects system used by every ghost: screen shake, red vignette, light flicker and a "silence before the scare".

**Audio & atmosphere**
- **AmbienceManager** — a looping ambient track plus random 3D sounds from behind the player. Volume and frequency rise as the mission progresses.

**UI & multi-platform support**
- **All menus built from code** — main menu (START / MOVE / EXIT), pause menu, controls panel and keyboard/mouse icons drawn procedurally (`UIIconFactory`), with no image files.
- **Mobile support** — floating joystick on the left, drag-to-look on the right and on-screen action buttons. Look sensitivity is scaled by screen height so it feels the same on every device.
- **Correct Thai text rendering** — fixes stacked Thai vowels and tone marks, plus a typewriter-style intro.

**Unity Editor tools**
- `Tools > Optimize Textures for Web` — caps texture sizes for WebGL builds only (source files untouched, fully reversible).
- `Tools > Setup Ambience` / `Setup She Appears` — one-click scene setup that assigns sounds and models automatically.
- `Tools > Replace Audio Clip` / `Spatial Blend Fixer` — batch-edit AudioSources in the open scene (with Undo).

### Web optimization
- Cut the build from **~440 MB to ~160 MB** with Gzip compression and WebGL-specific texture limits (198 textures).
- Custom WebGL template with a notice screen for mobile players before loading.
- Deployed on Firebase Hosting.

### Controls

| Action | Desktop | Mobile |
|---|---|---|
| Move / Run | `W A S D` / `Shift` | Left joystick (push fully = run) |
| Look | Mouse | Drag on the right side |
| Jump | `Space` | Jump button |
| Open door / Press button | Left click | Tap |
| Carry object | Hold left click | Hold |
| Pick up / Eat | `E` | Pick-up button |
| Flashlight | `L` | Flashlight button |
| Controls panel / Pause | `H` / `ESC` | II button |

### Tech stack
Unity 6 · C# · Universal Render Pipeline (URP) · Cinemachine · Input System · WebGL · Firebase Hosting · Git + Git LFS

### Code overview
The gameplay scripts are in [`Scripts/`](Scripts/), and the Editor tools are in [`Scripts/Editor/`](Scripts/Editor/).

> This repository contains only the C# code written for the game. The full Unity project uses licensed third-party assets, so it is kept private.

| File | Purpose |
|---|---|
| `GameManager.cs` | Game state, mission, intro, ending |
| `GameMenuUI.cs`, `UIIconFactory.cs` | Code-built menus and UI |
| `PlayerInteractor.cs`, `InteractableProp.cs` | Object interaction |
| `ElevatorController.cs`, `ElevatorButton.cs`, `ElevatorDisplay.cs` | Elevator system |
| `ChaseStartTrigger.cs`, `GhostCeilingChase.cs`, `GhostHangTrigger.cs`, `GhostWalkBy.cs`, `SheAppears.cs`, `GhostVanishWhenSeen.cs` | Ghosts and scare events |
| `ScareFX.cs`, `AmbienceManager.cs` | Effects and ambient audio |
| `MobileControls.cs`, `MobileInput.cs` | Mobile on-screen controls |

### Credits
3D models, textures, sounds and fonts come from third-party creators (e.g. the Unity Asset Store) and remain the property of their respective owners.
The game design, level design, gameplay systems and C# code in `Scripts/` are original work for this project.

### License
The code in `Scripts/` is under the [MIT License](LICENSE). The game's title, story, the images in `docs/` and third-party assets are not.
To contribute, read [CONTRIBUTING.md](CONTRIBUTING.md); to report a vulnerability, see [SECURITY.md](SECURITY.md).
