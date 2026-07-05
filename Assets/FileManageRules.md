Assets/
├── \_Pawra/
│ ├── Art/ <-- Toàn bộ tài sản thị giác
│ │ ├── 2D_Sprites/ <-- Icon UI, Icon vật phẩm trong Balo
│ │ ├── 3D_Models/ <-- Mô hình nhân vật, cây cối, nhà cửa
│ │ ├── Materials/
│ │ └── Animations/
│ │
│ ├── Audio/
│ │ ├── Music/ <-- Nhạc nền theo Mùa (Xuân, Hạ, Thu, Đông)
│ │ └── SFX/ <-- Tiếng chặt cây, tiếng bước chân, tiếng UI
│ │
│ ├── Prefabs/ <-- Các mảnh ghép đã lắp ráp sẵn
│ │ ├── Characters/ <-- Player, NPC, Quái vật
│ │ ├── Structures/ <-- Hàng rào, Lò rèn, Chuồng thú (Grid objects)
│ │ ├── Items/ <-- Cục gỗ, Hạt giống rớt trên đất
│ │ └── UI/
│ │
│ ├── ScriptableObjects/ <-- Thư viện Dữ liệu (Data-Driven)
│ │ ├── InventoryItems/ <-- File SO cấu hình hình dáng chữ L, tên, mô tả
│ │ ├── SeasonData/ <-- File SO tỉ lệ thời tiết của từng mùa
│ │ └── Events/ <-- Các file Event Channel (OnPassOut, OnHarvest)
│ │
│ ├── Scripts/ <-- "Trái tim" của hệ thống (Chia theo Domain)
│ │ ├── Core/ <-- GameManager, InputManager, TimeManager (Singleton)
│ │ ├── Player/ <-- Nơi chứa The Hub: PlayerController, Builder, Movement
│ │ │ └── States/ <-- Thư mục con chứa các file State của Player
│ │ ├── Systems/ <-- Các hệ thống vận hành thế giới
│ │ │ ├── GridSystem/ <-- SpatialGrid, GridManager, GridUtility
│ │ │ ├── Inventory/ <-- InventoryManager, BagUI
│ │ │ └── Weather/ <-- WeatherManager, SeasonState
│ │ └── UI/ <-- Code điều khiển Nút bấm, Thanh Máu, Menu
│ │
│ └── Scenes/ <-- MainMenu, FarmLevel, DungeonLevel
│
└── Plugins/ <-- Chứa code của bên thứ 3 (DoNotTouch)
├── DOTween/
├── TextMesh Pro/
└── New Input System/
