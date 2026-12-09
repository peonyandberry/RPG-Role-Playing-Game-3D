# RPG (Role-Playing Game) 3D - Godot Engine (C#)

Projek permainan 3D Action/Role-Playing Game (RPG) yang dibangunkan menggunakan Godot Engine 4 (.NET / C#).

## Ciri-Ciri Utama (Dirancang)

- **Kawalan Pemain 3D & Kamera:** Pergerakan lancar berasaskan fizik (`CharacterBody3D`) dan kamera orang ketiga (`SpringArm3D`).
- **Sistem Pertarungan (Combat):** Sistem Hitbox/Hurtbox modular dan AI musuh berasaskan State Machine.
- **Sistem Naik Tahap (Leveling & Stats):** Pengurusan HP, Stamina, EXP, dan peningkatan atribut watak.
- **Sistem Inventori:** Pengurusan item, peralatan (equipment), dan bahan guna habis (consumables) menggunakan Godot Resource.
- **Dialog NPC & Pencarian (Quests):** Sistem interaksi NPC bercabang dan penjejakan misi (Quest Log).

## Keperluan Sistem (Pembangunan)

- Godot Engine 4.x (.NET Version)
- .NET SDK 8.0 (atau versi yang disokong oleh Godot 4 anda)
- IDE: Visual Studio Code (dengan sambungan C# Dev Kit) atau JetBrains Rider

## Kawalan Asas

| Kekunci / Tetikus | Tindakan |
| --- | --- |
| W, A, S, D | Bergerak |
| Shift | Lari Pecut (Sprint) |
| Space | Lompat |
| Tetikus | Kawal Kamera |
| Klik Kiri | Serang |
| E | Berinteraksi (NPC / Peti / Item) |
| I / Tab | Buka / Tutup Inventori |
| J | Buka Jurnal Misi (Quest Log) |

## Lesen

Projek ini dilesenkan di bawah [MIT License](LICENSE).
