# Pawra

> **Đồ án Tốt nghiệp** — Trò chơi 3D thể loại **Nhập vai Mô phỏng Đời sống kết hợp Hành động (Life Sim Action-RPG)** lấy cảm hứng từ văn hóa làng quê Việt Nam, phát triển trên **Unity 6 (URP)**.

---

## Thông tin dự án

- **Tên dự án:** Pawra
- **Tác giả:** Huỳnh Quang Thịnh (MSSV: 2213273)
- **Nền tảng mục tiêu:** PC (Windows)
- **Game Engine:** Unity `6000.4.10f1` (Universal Render Pipeline - URP)
- **Ngôn ngữ lập trình:** C#
- **Công cụ đồ họa 3D & vật liệu:** Blender, ZBrush, Adobe Substance 3D Painter & Designer

---

## Báo cáo Đồ án

Bản báo cáo đồ án tốt nghiệp được lưu trực tiếp trong repository (qua Git LFS):

- [Báo cáo Đồ án Tốt nghiệp — DATN_Pawra Của Tôi_2.pdf](Report/DATN_Pawra%20C%E1%BB%A7a%20T%C3%B4i_2.pdf)

---

## Giới thiệu

**Pawra** kiến tạo một thế giới giả tưởng mang đậm bản sắc làng quê Việt Nam, nơi con người và cộng đồng bán nhân thú (Demi-humans) cùng chung sống. Người chơi hóa thân thành nhân vật mang đặc điểm loài mèo trở về quê hương để khôi phục nông trại gia đình, kết hợp giữa lối chơi thư giãn (trồng trọt, thu hoạch, chế tạo) và thám hiểm/hành động.

Dự án theo đuổi phong cách nghệ thuật **Vibrant Stylized PBR (Hybrid PBR + NPR)** — kết hợp tô bóng cách điệu cho nhân vật cùng quy trình vật lý PBR cho môi trường và trang phục.

---

## Kiến trúc hệ thống

Mã nguồn được thiết kế theo mô hình **Relaxed Layered Architecture** kết hợp **Event-Driven (ScriptableObject Event Channel)** nhằm giảm phụ thuộc chéo (coupling) và tăng khả năng mở rộng:

1. **Presentation Layer:** Tiếp nhận Input (Unity Input System), hiển thị giao diện HUD/UI và điều khiển hiệu ứng VFX.
2. **Gameplay Layer:** Xử lý logic nghiệp vụ (nhân vật, nông trại, kho đồ, môi trường, lưu/tải game).
3. **Configuration Layer:** Tách biệt dữ liệu cấu hình và tham số runtime bằng `ScriptableObject`.
4. **Core Layer:** Các thành phần nền tảng dùng chung như State Machine Framework, Event System và Utility.

---

## Các phân hệ chính

| Phân hệ | Thư mục mã nguồn | Mô tả |
| :--- | :--- | :--- |
| **Player & State Machine** | `Assets/_Pawra/Scripts/Player` | Di chuyển (`Idle`, `Walking`, `Jogging`, `Sprinting`, `Interact`, `UseTool`), quản lý trạng thái và animation |
| **Input & Control** | `Assets/_Pawra/Scripts/Control` | Xử lý đầu vào qua Unity New Input System (`InputReader`, `PlayerInputActions`) |
| **Farming System** | `Assets/_Pawra/Scripts/Farming` | Canh tác nông trại, ô đất trồng (`CropPlot`) và dữ liệu cây trồng |
| **Inventory & Hotbar** | `Assets/_Pawra/Scripts/Inventory`, `HotBar` | Quản lý vật phẩm, kho đồ và thanh công cụ nhanh |
| **Environment System** | `TimeSystem`, `SeasonSystem`, `WeatherSystem`, `LightingSystem` | Hệ thống thời gian, mùa, thời tiết và ánh sáng động theo chu kỳ ngày/đêm |
| **Save / Load** | `Assets/_Pawra/Scripts/SaveSystem` | Lưu và khôi phục trạng thái trò chơi (`SaveLoadManager`) |
| **UI, Audio & VFX** | `UI`, `Audio`, `VFX` | Quản lý giao diện người dùng, âm thanh và hiệu ứng môi trường (mưa, mây volumetric...) |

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
- **Git** và **Git LFS** (bắt buộc để tải đầy đủ asset 3D, texture, audio và file PDF báo cáo)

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
