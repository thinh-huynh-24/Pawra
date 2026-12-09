# Pawra

## Thông tin dự án

- **Tên dự án:** Pawra
- **Tác giả:** Huỳnh Quang Thịnh (MSSV: 2213273)
- **Nền tảng:** PC (Windows)
- **Game Engine:** Unity `6000.4.10f1` (Universal Render Pipeline - URP)
- **Ngôn ngữ lập trình:** C#

---

## Báo cáo Đồ án

Bản báo cáo đồ án:

- [Báo cáo Đồ án Tốt nghiệp — DATN_Pawra Của Tôi_2.pdf](Report/DATN_Pawra%20C%E1%BB%A7a%20T%C3%B4i_2.pdf)

---

## Cấu trúc thư mục

```text
Pawra/
├── Assets/
│   ├── _Pawra/
│   │   ├── Art/               # Animations, Avatar Masks, 2D UI Sprites
│   │   ├── Materials/         # Vật liệu môi trường, nhân vật, hiệu ứng
│   │   ├── Prefabs/           # Prefabs nhân vật và đối tượng game
│   │   ├── ScriptableObjects/ # Dữ liệu cấu hình (Camera, Farming, Player...)
│   │   └── Scripts/           # Mã nguồn C# chia theo phân hệ
│   ├── Scenes/                # Scene chính (GamePlay.unity) và dữ liệu Lighting
│   └── Settings/              # Cấu hình URP, Lighting Settings
├── Packages/                  # Danh sách gói Unity (manifest.json)
├── ProjectSettings/           # Cấu hình dự án Unity
├── Report/                    # Báo cáo đồ án tốt nghiệp và sơ đồ kiến trúc
└── README.md
```

---

## Hướng dẫn cài đặt & chạy dự án

### Yêu cầu
- **Unity Hub** và **Unity `6000.4.10f1`**
- **Git** và **Git LFS**

### Các bước thực hiện

```bash
# 1. Cài đặt Git LFS (nếu chưa cài)
git lfs install

# 2. Clone repository
git clone https://github.com/thinh-huynh-24/Pawra.git

# 3. Kéo toàn bộ file LFS (nếu cần)
cd Pawra
git lfs pull
```

4. Mở **Unity Hub** → chọn **Add project from disk** → trỏ tới thư mục `Pawra`.
5. Mở scene `Assets/Scenes/GamePlay.unity` và nhấn **Play**.
