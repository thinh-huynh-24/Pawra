# BÁO CÁO TIẾN ĐỘ PHÁT TRIỂN GAME PAWRA

## 2.2 Sơ đồ Use Case (Ca sử dụng)

Hệ thống game Pawra phân định rõ tương tác của người chơi (Player) và các tiến trình tự động vận hành bởi hệ thống (System).

```mermaid
flowchart LR
    Player((Người chơi))
    System((Hệ thống tự động))

    subgraph Gameplay_UseCases [Các Ca Sử Dụng]
        UC1(Di chuyển - Move)
        UC2(Chạy nhanh - Sprint)
        UC3(Ngủ - Sleep)
        UC4(Tương tác - Interact)
        UC5(Gieo hạt - Plant Crop)
        UC6(Thu hoạch - Harvest)
        UC7(Bán vật phẩm - Sell Item)
        
        UC8(Cập nhật Thời gian)
        UC9(Thay đổi Thời tiết)
        UC10(Thay đổi Mùa)
        UC11(Cập nhật Ánh sáng)
    end

    Player --> UC1
    Player --> UC2
    Player --> UC3
    Player --> UC4
    Player --> UC5
    Player --> UC6
    Player --> UC7

    System --> UC8
    System --> UC9
    System --> UC10
    System --> UC11

    UC2 -.->|yêu cầu| UC1
    UC5 -.->|mở rộng| UC4
    UC6 -.->|mở rộng| UC4
```

### Kịch bản một số Use Case tiêu biểu:

*   **Chạy nhanh (Sprint)**: Người chơi nhấn giữ phím Shift khi đang di chuyển. Nếu điểm thể lực (Stamina) còn, nhân vật chuyển sang trạng thái chạy nhanh để tăng tốc và tiêu hao stamina theo chu kỳ (mỗi 0.2 giây). Nếu hết stamina hoặc thả phím, nhân vật tự động quay lại đi bộ thường.
*   **Ngủ (Sleep)**: Người chơi tương tác với giường vào ban đêm (22:00 - 06:00). Hệ thống tua nhanh thời gian qua đêm, hồi đầy thể lực cho nhân vật và trả thời gian về 06:00 sáng hôm sau.

---

## 3. Thiết kế hệ thống

Kiến trúc hệ thống được thiết kế theo hướng giảm phụ thuộc chéo (coupling), tăng tính mô-đun để dễ dàng nâng cấp và bảo trì.

### 3.1 Kiến trúc phân lớp (Layered Architecture)

Mã nguồn và tài nguyên của dự án được tổ chức thành 4 tầng kiến trúc rõ ràng, thể hiện trực quan các lớp con đại diện cho các Manager và tài nguyên cấu hình.

```mermaid
---
config:
  layout: dagre
---
flowchart TB
 subgraph Presentation_Layer["Presentation Layer"]
        UI["Game UI / HUD"]
        VFX_Render["VFX"]
  end
 subgraph Env_Mgr["EnvironmentManager System"]
        Time["TimeManager"]
        Season["SeasonManager"]
        Weather["WeatherManager"]
  end
 subgraph Player_Mgr["PlayerManager System"]
        Move["PlayerMoveControl"]
        Stamina["PlayerStaminaController"]
  end
 subgraph Gameplay_Layer["Gameplay / Business Layer"]
        Input["Input Reader"]
        VFX_Mgr["VFXManager"]
        Env_Mgr
        Player_Mgr
  end
 subgraph SO_Data["ScriptableObjects"]
        Static["Static Presets"]
        Active["Active Models"]
        Events["Event Assets"]
        Input_Config["Input Config"]
  end
 subgraph Config_Layer["Configuration / Data Layer"]
        SO_Data
  end
 subgraph Core_Layer["Core / Infrastructure Layer"]
        FSM["FSM State Framework"]
        Event_System["Event-Driven Framework"]
        Base_Utils["Core Utilities & Base Singleton"]
  end
    Presentation_Layer --> Gameplay_Layer
    Gameplay_Layer --> Config_Layer
    Config_Layer --> Core_Layer
```

#### 3.1.1 Nguyên tắc phụ thuộc mã nguồn (Dependency Rule)
Kiến trúc phân lớp của dự án tuân thủ nghiêm ngặt nguyên tắc **phụ thuộc một chiều (Downwards Dependency)**:
*   Mũi tên ($\blacktriangledown$) chỉ ra rằng một tầng chỉ có quyền biết và gọi tài nguyên của tầng trực tiếp nằm bên dưới nó.
*   Các tầng bên dưới (như tầng Core hay tầng Cấu hình) hoàn toàn độc lập, không phụ thuộc và không chứa bất kỳ tham chiếu trực tiếp nào tới các hệ thống ở tầng trên (như Gameplay hay UI).
*   Giao tiếp ngược từ dưới lên trên (ví dụ: tầng Gameplay báo cho UI cập nhật) được thực hiện gián tiếp thông qua cơ chế **Lập trình hướng sự kiện (Event-Driven)** để đảm bảo tính giải ghép cặp (Decoupling).

#### 3.1.2 Chi tiết vai trò của 4 tầng kiến trúc:

1.  **Presentation Layer (Tầng Hiển thị - Ngoài cùng)**:
    *   *Nhiệm vụ*: Là giao diện trực quan tương tác với người dùng. Tầng này chịu trách nhiệm hiển thị giao diện UI HUD (như thanh thể lực, đồng hồ thời gian) và kết xuất các hiệu ứng đồ họa VFX (mưa rơi, tuyết bay).
    *   *Đặc điểm*: Không chứa logic tính toán chỉ số. Khi có nút bấm, nó chỉ nhận từ Input Reader và chuyển tiếp xuống tầng dưới. Mọi cập nhật hiển thị đều dựa trên việc đăng ký lắng nghe sự kiện từ tầng Gameplay.
2.  **Gameplay / Business Layer (Tầng Logic Nghiệp vụ)**:
    *   *Nhiệm vụ*: Chứa toàn bộ các luật chơi (Business Rules) và các bộ máy tính toán chính của game. Được tổ chức thành hai hệ thống quản lý lớn là `PlayerManager System` (quản lý thể lực, di chuyển) và `EnvironmentManager System` (quản lý chu kỳ thời gian, mùa, thời tiết).
    *   *Đặc điểm*: Nhận đầu vào từ Input Reader ở tầng trên, truy vấn dữ liệu tham số từ tầng Cấu hình bên dưới, thực hiện tính toán chuyển đổi trạng thái và phát sự kiện cập nhật hiển thị.
3.  **Configuration / Data Layer (Tầng Cấu hình & Dữ liệu)**:
    *   *Nhiệm vụ*: Lưu trữ toàn bộ các tham số thiết kế và dữ liệu trạng thái chạy của game dưới dạng các file thực thể ScriptableObject (.asset) và cấu hình phím.
    *   *Đặc điểm*: Tầng này chia nhỏ dữ liệu thành cấu hình tĩnh (Static Presets), dữ liệu biến động ở runtime (Active Models), file liên kết sự kiện (Event Assets), và cấu hình nút bấm (Input Config). Nó hoạt động như một "kho dữ liệu" phục vụ cho tầng logic Gameplay.
4.  **Core / Infrastructure Layer (Tầng Nền tảng - Trong cùng)**:
    *   *Nhiệm vụ*: Chứa các bộ khung framework trừu tượng (Abstract Frameworks) độc lập hoàn toàn với nội dung game.
    *   *Đặc điểm*: Cung cấp khung máy trạng thái (FSM State Framework), hệ thống truyền tin qua kênh sự kiện (Event-Driven Framework), các lớp tiện ích (Generic Database, Base Singleton). Đây là bộ khung xương cốt lõi để xây dựng nên toàn bộ hệ thống code của game.

---

### 3.2 Tầng Hiển thị & Nhập liệu (Presentation Layer)

Presentation Layer đóng vai trò là ranh giới tiếp xúc trực tiếp với người dùng và công cụ hiển thị đồ họa của Unity. Tầng này được thiết kế để không can thiệp vào logic chạy game, chỉ làm nhiệm vụ hiển thị trực quan và chuyển dịch dữ liệu đầu vào.

*   **Input Reader**: Nhận các tín hiệu phím bấm và di chuột vật lý từ Unity Input System mới. Thông qua lớp trung gian này, các phím bấm được chuyển dịch thành các C# Event thuần túy. Điều này giúp loại bỏ việc code di chuyển phải gọi trực tiếp thư viện Input của Unity, tạo điều kiện thuận lợi nếu sau này cần đổi phím hoặc hỗ trợ tay cầm (Gamepad).
*   **Game UI / HUD**: Hiển thị trạng thái runtime của game lên màn hình (như thanh trượt thể lực của người chơi, đồng hồ cát chỉ thời gian). HUD UI hoạt động bằng cách đăng ký lắng nghe sự kiện từ các kênh Event Channel. Lớp UI hoàn toàn không lưu trữ chỉ số stamina hay thời gian thực tế, tránh được lỗi đồng bộ dữ liệu.
*   **VFX (Visual Effects)**: Phụ trách kết xuất các hiệu ứng hạt trực quan (Particle Systems) trên màn hình (như mưa rơi, bão tuyết). Lớp hiển thị này được điều khiển gián tiếp thông qua các tín hiệu kích hoạt từ các Manager thuộc tầng logic bên dưới.

---

### 3.3 Tầng Nghiệp vụ Gameplay (Gameplay Layer)

Gameplay Layer chứa các quy tắc nghiệp vụ (Business Logic) điều hành toàn bộ thế giới game. Nó tiếp nhận các tín hiệu đầu vào đã được chuẩn hóa từ Presentation Layer, kết hợp với các dữ liệu cấu hình tĩnh để tính toán và cập nhật trạng thái runtime.

```mermaid
flowchart TB
    subgraph Gameplay[Gameplay Layer]
        direction TB

        subgraph Env[Environment System]
            EnvMgr[EnviromentManager]
            TimeMgr[TimeManager]
            SeasonMgr[SeasonManager]
            WeatherMgr[WeatherManager]
            LightMgr[LightingManager]
        end

        subgraph Player[Player System]
            PlayerMgr[PlayerControlManager]
            MoveCtrl[PlayerMoveControl]
            StaminaCtrl[PlayerStaminaController]
            CameraCtrl[PlayerCameraControl]
        end

        subgraph VFX[VFX System]
            VFXMgr[VFXManager]
            WeatherVFX[WeatherVFXManager]
        end
    end

    Input[InputReader] --> MoveCtrl
    Input --> CameraCtrl

    EnvMgr --> TimeMgr
    EnvMgr --> SeasonMgr
    EnvMgr --> WeatherMgr
    EnvMgr --> LightMgr

    PlayerMgr --> MoveCtrl
    PlayerMgr --> StaminaCtrl
    PlayerMgr --> CameraCtrl

    WeatherMgr --> WeatherVFX
    WeatherMgr --> VFXMgr
    TimeMgr --> LightMgr
```

#### Phối hợp hoạt động giữa các phân hệ:
*   **Environment System (Hệ thống thế giới)**: Quản lý chu kỳ tự nhiên của thế giới game dưới sự điều phối tổng quát của `EnvironmentManager`. Lớp `TimeManager` tính toán thời gian trôi theo nhịp tick; `SeasonManager` theo dõi số ngày để chuyển mùa; `WeatherManager` tính toán xác suất để chuyển đổi thời tiết; và `LightingManager` điều khiển hướng chiếu sáng của mặt trời tương ứng với giờ giấc trong ngày.
*   **Player System (Hệ thống nhân vật)**: Quản lý toàn bộ chuyển động vật lý và thể trạng của nhân vật dưới sự gom nhóm của `PlayerControlManager`. Lớp `PlayerMoveControl` xử lý di chuyển và hướng quay nhân vật dựa trên Rigidbody; `PlayerStaminaController` quản lý việc tiêu hao và hồi phục thể lực theo trạng thái di chuyển của nhân vật.
*   **VFX System (Hệ thống quản lý hiệu ứng)**: Lớp `VFXManager` đóng vai trò là một Singleton tập trung giúp khởi tạo và tự động thu hồi các hiệu ứng đồ họa ngắn hạn hoặc dài hạn trong thế giới game.

---

### 3.4 Tầng Cấu hình & Tài nguyên (Configuration Layer)

Tầng Cấu hình tách biệt hoàn toàn phần dữ liệu và các thông số cân bằng game ra khỏi các file code logic xử lý. Việc thay đổi dữ liệu được thực hiện trực quan trên Unity Editor dưới dạng các file thực thể ScriptableObject (`.asset`).

*   **Static Presets (Cấu hình tĩnh)**: Lưu trữ các tham số thiết kế cố định không thay đổi trong phiên chơi (như tốc độ chạy tối đa của người chơi, dải màu ánh sáng bầu trời của từng mùa, số ngày tối đa của một mùa, và các cơ sở dữ liệu tra cứu databases).
*   **Active Models (Dữ liệu hoạt động)**: Lưu trữ các biến số runtime của game cần được chia sẻ đồng bộ giữa nhiều hệ thống khác nhau (như ngày/giờ hiện tại của thế giới, trạng thái thời tiết hiện tại, lượng stamina còn lại của nhân vật).
*   **Event Assets (Kênh truyền sự kiện)**: Các thực thể ScriptableObject đóng vai trò là đường dẫn truyền thông tin phi tập trung giữa các Manager (như sự kiện thay đổi giờ, sự kiện thể lực thay đổi).
*   **Input Config (Cấu hình điều khiển)**: Chứa file định nghĩa nút bấm vật lý của hệ thống Input mới cùng thực thể của Input Reader.

---

### 3.5 Tầng Nền tảng (Core Layer)

Core Layer cung cấp các bộ khung kiến trúc trừu tượng (FSM, Event Channels, Utilities) dùng chung cho toàn bộ dự án, hoàn toàn độc lập với nội dung cụ thể của game Pawra.

#### 3.5.1 State Framework (Khung máy trạng thái FSM)
FSM Framework là hệ thống máy trạng thái hướng đối tượng được định cấu hình bằng ScriptableObject. Hệ thống được tổ chức thông qua một cây phân cấp lớp kế thừa chặt chẽ và cơ chế điều phối trạng thái an toàn:

##### 1. Cấu trúc cây kế thừa trạng thái (State Hierarchy):
*   **`BaseState` (Abstract)**: Lớp cơ sở kế thừa từ `BaseDataSO`. Nó nắm giữ danh sách các chuyển đổi cấu hình (`List<StateTransition> transition`) và định nghĩa các hàm ảo vòng đời `EnterState()`, `ExitState()`, cùng hàm chuyển đổi trạng thái `CheckTransitions()`.
    *   **`StaticStateSO` (Abstract)**: Kế thừa từ `BaseState`, đại diện cho các trạng thái tĩnh, không cần chạy logic tính toán định kỳ theo từng khung hình (như trạng thái đứng yên của mùa).
        *   **`ActiveStateSO` (Abstract)**: Kế thừa từ `StaticStateSO`. Lớp này ép buộc các trạng thái con phải thực thi logic cập nhật theo frame thông qua hàm trừu tượng `UpdateState()` và hàm ảo `FixedUpdateState()`.
    *   **`BaseEventStateSO` (Abstract)**: Kế thừa từ `BaseState`. Tích hợp sẵn cơ chế lắng nghe sự kiện (`List<VoidEventTransition>`). Khi bước vào trạng thái (`EnterState`), nó tự động đăng ký callback chuyển trạng thái vào Event Channel và tự động hủy đăng ký khi thoát trạng thái (`ExitState`) để chống rò rỉ bộ nhớ.
        *   **`StaticEventStateSO` (Abstract)**: Phiên bản Event State dạng tĩnh.
            *   **`ActiveEventStateSO` (Abstract)**: Kế thừa từ `StaticEventStateSO`, kết hợp cả tính năng lắng nghe sự kiện tự động lẫn khả năng chạy logic cập nhật mỗi frame qua `UpdateState()` / `FixedUpdateState()`.

##### 2. Cơ chế chuyển trạng thái & Vòng đời (Transitions & Life Cycle):
*   **`StateTransition` & `VoidEventTransition`**: Các struct định nghĩa cặp điều kiện chuyển đổi gồm mã khóa điều kiện (`conditionKey` hoặc `eventChannel`) và khóa trạng thái đích (`targetStateKey`).
*   **`IStateDatabase`**: Interface cung cấp phương thức `TryGet(string key, out BaseState state)` để truy xuất thực thể trạng thái đã được cấu hình sẵn trong Inspector thông qua mã khóa.
*   **`BaseStateManager` (MonoBehaviour)**: Lớp điều khiển chính. Trong các hàm `Update()` và `FixedUpdate()`, manager sẽ kiểm tra nếu trạng thái hiện tại là `ActiveStateSO` hoặc `ActiveEventStateSO` để chuyển tiếp cuộc gọi thực thi logic tương ứng, đồng thời gọi `currentState.CheckTransitions(this)` để kiểm tra chuyển trạng thái. Khi chuyển đổi (`SwitchState`), nó gọi `currentState.ExitState()`, cập nhật trạng thái mới và kích hoạt `currentState.EnterState()`.

```mermaid
classDiagram
   class BaseDataSO
   class BaseState {
      +List~StateTransition~ transitions
      +EnterState(BaseStateManager)
      +ExitState(BaseStateManager)
      +CheckTransitions(BaseStateManager)
      #EvaluateCondition(BaseStateManager, string)
   }

   class ActiveStateSO {
      +UpdateState(BaseStateManager)
      +FixedUpdateState(BaseStateManager)
   }

   class StaticStateSO

   class BaseEventStateSO {
      +List~VoidEventTransition~ voidEventTransitions
   }

   class ActiveEventStateSO {
      +UpdateState(BaseStateManager)
      +FixedUpdateState(BaseStateManager)
   }

   class StaticEventStateSO

   class BaseStateManager {
      -BaseState currentState
      +SwitchState(string)
      +GetCurrentState() BaseState
      #GetDatabase() IStateDatabase
   }

   class BaseDatabaseSO~T,K~ {
      +Initialize()
      +TryGet(K, out T) bool
   }

   class StateTransition {
      +string conditionKey
      +string targetStateKey
   }

   class VoidEventTransition {
      +VoidEventChannelSO eventChannel
      +string targetStateKey
   }

   BaseDataSO <|-- BaseState
   BaseState <|-- StaticStateSO
   BaseState <|-- BaseEventStateSO
   StaticStateSO <|-- ActiveStateSO
   BaseEventStateSO <|-- StaticEventStateSO
   StaticEventStateSO <|-- ActiveEventStateSO
   BaseStateManager --> BaseState
   BaseStateManager --> BaseDatabaseSO
   BaseState o-- StateTransition
   BaseEventStateSO o-- VoidEventTransition
   BaseDatabaseSO --> BaseDataSO
```

---

#### 3.5.2 Event System (Hệ thống sự kiện phi tập trung)
Triển khai mẫu thiết kế **Observer Pattern** dưới dạng các file ScriptableObject (`Event Channels`) nhằm triệt tiêu sự phụ thuộc trực tiếp giữa các hệ thống.

```mermaid
flowchart TB
    TimeManager[TimeManager] --> TimeEvent[TimeInfoParameterEventChannelSO]
    TimeManager --> DayEvent[IntParameterEventChannelSO]

    TimeEvent --> LightingManager[LightingManager]
    TimeEvent --> UI[UI / HUD]

    DayEvent --> SeasonManager[SeasonManager]
    SeasonManager --> SeasonEvent[SeasonDataParameterEventChannelSO]
    SeasonManager --> WeatherChanceEvent[WeatherChanceDataParameterEventChannelSO]

    SeasonEvent --> TimeManager
    WeatherChanceEvent --> WeatherManager[WeatherManager]

    WeatherManager --> WeatherEvent[StringParameterEventChannelSO]
    WeatherEvent --> WeatherVFX[WeatherVFXManager]
    WeatherEvent --> UI

    PlayerMoveControl[PlayerMoveControl] --> StaminaEvent[IntParameterEventChannelSO]
    StaminaEvent --> PlayerStaminaController[PlayerStaminaController]
    PlayerStaminaController --> StaminaChanged[IntParameterEventChannelSO]
    StaminaChanged --> UI
```

*   **Cơ chế truyền tin**: Đối tượng phát gọi `RaiseEvent()` gửi dữ liệu lên kênh sự kiện. Đối tượng nhận đăng ký lắng nghe sự kiện thông qua hàm `RegisterListener()` ở `OnEnable` để nhận callback dữ liệu, và hủy đăng ký qua `UnregisterListener()` ở `OnDisable` khi không còn hoạt động để tránh lỗi rò rỉ bộ nhớ (memory leak) của Unity.

---

## 4. Các hệ thống đã hoàn thành

### 4.1 Time System (Hệ thống thời gian)
*   **Mô tả**: Quản lý chu kỳ thời gian (Phút $\rightarrow$ Giờ $\rightarrow$ Ngày $\rightarrow$ Năm). Dữ liệu thời gian được lưu trữ tập trung tại ScriptableObject `DateAndTimeSO` giúp đồng bộ dữ liệu toàn dự án. Tốc độ trôi của thời gian được cấu hình linh hoạt thông qua asset `TickLogicSO`.
*   **Vận hành chi tiết**:
    1.  Mỗi khung hình, hệ thống kiểm tra điều kiện tick thông qua hàm `Update()`. Nếu đủ điều kiện trôi thời gian, hệ thống cộng thêm 1 phút vào `DateAndTimeSO` và phát đi sự kiện `onTimeChanged` để các UI HUD cập nhật màn hình hiển thị.
    2.  Khi số phút đạt 60, hệ thống tự động reset phút về 0, tăng số giờ lên 1 và phát đi sự kiện `onHourChanged` (kích hoạt hệ thống thời tiết cập nhật thời lượng và hệ thống chiếu sáng xoay mặt mặt trời).
    3.  Khi số giờ đạt 24, hệ thống reset giờ về 0, tăng ngày lên 1 và phát đi sự kiện `onDayChanged`.
    4.  Hệ thống cũng lắng nghe sự kiện `onSeasonChangedEvent`. Khi mùa thay đổi, nếu ngày hiện tại vượt quá số ngày quy định của mùa, hệ thống đặt ngày về 1. Nếu đó là mùa cuối cùng trong năm, hệ thống tăng số năm thêm 1 và phát sự kiện `onDateChanged`.

---

### 4.2 Weather System (Hệ thống thời tiết)
*   **Mô tả**: Quản lý việc chuyển đổi tự động và ngẫu nhiên giữa các kiểu thời tiết (Nắng thường, Mưa, Tuyết, Bão, Nắng nóng) dựa trên xác suất cấu hình của từng mùa.
*   **Sơ đồ trạng thái thời tiết**:

```mermaid
stateDiagram-v2
   [*] --> NormalWeather
   NormalWeather --> Rolling: Duration <= 1
   RainyWeather --> Rolling: Duration <= 1
   SnowyWeather --> Rolling: Duration <= 1
   StormyWeather --> Rolling: Duration <= 1
   HotWeather --> Rolling: Duration <= 1
   
   state Rolling <<choice>>
   Rolling --> NormalWeather: Random Roll (Normal Chance)
   Rolling --> RainyWeather: Random Roll (Rainy Chance)
   Rolling --> SnowyWeather: Random Roll (Snowy Chance)
   Rolling --> StormyWeather: Random Roll (Stormy Chance)
   Rolling --> HotWeather: Random Roll (Hot Chance)
```

*   **Vận hành chi tiết**:
    *   `WeatherManager` lắng nghe sự kiện `onHourChanged` từ hệ thống thời gian. Mỗi giờ game trôi qua, thời lượng tồn tại của kiểu thời tiết hiện tại (`currentWeather.Duration`) sẽ bị trừ đi 1 giờ.
    *   Khi thời lượng giảm xuống còn `<= 1` giờ, hệ thống kích hoạt hàm `RollWeather()`. Hàm này cộng dồn toàn bộ trọng số xác suất thời tiết của mùa hiện tại và dùng hàm `Random.Range` để quay ngẫu nhiên kiểu thời tiết mới.
    *   Đồng thời, hệ thống quay ngẫu nhiên thời lượng tồn tại mới (từ 1 đến 5 giờ game) thông qua `RollWeatherDuration()`, chuyển đổi máy trạng thái thời tiết sang trạng thái mới và phát đi sự kiện `onWeatherChangedEvent` để đồng bộ hiển thị hạt hiệu ứng đồ họa (VFX).

---

### 4.3 Season System (Hệ thống mùa)
*   **Mô tả**: Điều phối chu kỳ chuyển giao giữa 4 mùa (Xuân, Hạ, Thu, Đông) dựa theo số ngày trôi qua, tích hợp cùng dữ liệu cấu hình thời gian chuyển mùa và tỷ lệ phân bổ thời tiết của mùa trong `SeasonPresetSO`.
*   **Vận hành chi tiết**:
    *   `SeasonManager` lắng nghe sự kiện `onDayChangedEvent` từ hệ thống thời gian.
    *   Mỗi khi qua ngày mới, nó kiểm tra xem ngày hiện hành có phải ngày cuối cùng của mùa đó hay không. Nếu đúng, nó kích hoạt cờ chuẩn bị chuyển mùa `isNextSeasonReady = true`.
    *   Khi trạng thái FSM chuyển sang mùa tiếp theo, mùa mới bắt đầu và phát đi sự kiện `onSeasonWeatherChanged` chứa thông tin xác suất thời tiết mới sang cho `WeatherManager` cập nhật bảng tỷ lệ cuộn ngẫu nhiên.

---

### 4.5 Player Controller (Hệ thống điều khiển nhân vật)
*   **Mô tả**: Tiếp nhận phím bấm của người chơi, thực hiện di chuyển vật lý bằng Rigidbody, điều khiển camera xoay bám theo nhân vật và quản lý chỉ số thể lực (Stamina) thời gian thực.
*   **Vận hành chi tiết**:
    *   **Di chuyển vật lý**: `PlayerMoveControl` nhận hướng di chuyển 2D (WASD) từ bộ đọc phím, chiếu nó lên hướng nhìn 3D của camera hiện tại và khóa trục Y để nhân vật bám mặt đất. Lực di chuyển được áp vào Rigidbody bằng hàm `MovePosition` với tốc độ tương ứng với trạng thái (Đi bộ hoặc Chạy nhanh). Nhân vật cũng tự xoay hướng mượt mà về hướng đi bằng `Quaternion.Slerp`.
    *   **Chạy nhanh (Sprint)**: Khi nhấn giữ phím chạy nhanh và nhân vật đang di chuyển, hệ thống kiểm tra stamina hiện tại. Nếu đủ điều kiện, nhân vật chuyển sang trạng thái chạy nhanh (`SprintingPlayerStateSO`), đẩy tốc độ lên mức chạy nhanh và kích hoạt cơ chế trừ thể lực liên tục.
    *   **Quản lý thể lực (Stamina)**: `PlayerStaminaController` quản lý dữ liệu trong `PlayerStaminaSO`. Khi nhân vật chạy nhanh, nó kích hoạt đồng hồ tick định kỳ (mỗi 0.2s) để giảm dần điểm thể lực và phát sự kiện `onStaminaChanged` để cập nhật thanh HUD UI. Khi thể lực cạn kiệt, hệ thống bắt buộc nhân vật dừng chạy nhanh và chuyển về đi bộ thường.

---

### 4.6 VFX System (Hệ thống hiệu ứng hình ảnh)
*   **Mô tả**: Đảm nhận việc khởi tạo, bật/tắt và tự động giải phóng các hiệu ứng đồ họa của game để tối ưu hóa hiệu năng phần cứng.
*   **Vận hành chi tiết**:
    *   `VFXManager` cung cấp các phương thức toàn cục để sinh ra các hiệu ứng hình ảnh. Với hiệu ứng có thời hạn (`PlayDurationVFX`), sau khi được khởi tạo, hệ thống chạy một Coroutine để tự động hủy đối tượng game hiệu ứng đó sau khi hết thời lượng cấu hình nhằm giải phóng bộ nhớ.
    *   `WeatherVFXManager` quản lý hiệu ứng thời tiết môi trường. Khi khởi chạy, nó quét toàn bộ các đối tượng con dưới cây thư mục của mình (như hiệu ứng mưa rơi, tuyết bay) để đưa vào Dictionary lưu trữ. Khi có sự kiện đổi thời tiết từ `WeatherManager`, nó sẽ bật GameObject hạt tương ứng và tắt toàn bộ các GameObject hạt của thời tiết khác, tránh việc chạy nhiều hạt hiệu ứng gây giật lag game.
