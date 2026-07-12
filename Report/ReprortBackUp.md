# Thiết kế hệ thống

Kiến trúc hệ thống được thiết kế theo hướng giảm phụ thuộc chéo (coupling), tăng tính mô-đun để dễ dàng nâng cấp và bảo trì.

### 3.1 Kiến trúc phân lớp (Layered Architecture)

Mã nguồn và tài nguyên của dự án được tổ chức thành 4 tầng kiến trúc rõ ràng, thể hiện trực quan các lớp con đại diện cho các Manager và tài nguyên cấu hình.

![Layered Architecture](Picture/Open%20Layered%20Architecture%20Diagram.png)

*   **Mũi tên ($\blacktriangledown$)** biểu diễn chiều phụ thuộc mã nguồn: Lớp phía trên phụ thuộc và gọi tài nguyên của lớp trực tiếp phía dưới.

---

## 3.1.1 Nguyên tắc phụ thuộc mã nguồn (Dependency Rule)
Kiến trúc phân lớp của dự án tuân thủ nghiêm ngặt nguyên tắc **phụ thuộc một chiều (Downwards Dependency)** theo mô hình **Kiến trúc phân lớp mở (Relaxed / Open Layered Architecture)**:

*   **Định nghĩa**: Khác với kiến trúc phân lớp đóng (Strict Layered - nơi tầng $N$ chỉ được phép giao tiếp duy nhất với tầng $N-1$ trực tiếp dưới nó), mô hình **Relaxed Layered** cho phép các tầng phía trên được phép gọi và truy xuất trực tiếp tài nguyên của **bất kỳ tầng nào nằm bên dưới nó** (ví dụ: tầng Gameplay có thể gọi trực tiếp xuống tầng Cấu hình lẫn tầng Core).
*   **Lý do lựa chọn & Ưu điểm**:
    *   *Tránh code trung gian thừa (Boilerplate)*: Loại bỏ việc phải viết các lớp trung gian (wrapper) ở tầng Cấu hình chỉ để chuyển tiếp cuộc gọi từ tầng Gameplay xuống tầng Core. Điều này giúp mã nguồn cô đọng, dễ đọc và giảm độ phức tạp khi bảo trì.
    *   *Tận dụng tối đa tính kế thừa*: Cho phép các lớp logic ở tầng Gameplay (như `PlayerMoveControl`, `WeatherManager`) kế thừa trực tiếp các khung lớp cơ sở ở tầng Core (như `BaseStateManager`, `BaseState`) mà không vi phạm tính bao đóng.
    *   *Độc lập hoàn toàn với tầng trên*: Các tầng phía dưới (Core, Cấu hình) vẫn đảm bảo tính độc lập tuyệt đối, không chứa bất kỳ tham chiếu ngược nào tới tầng Gameplay hay Presentation. Điều này cho phép tái sử dụng tầng Core và Configuration cho các dự án game khác một cách dễ dàng.
*   **Cơ chế giao tiếp ngược**: Giao tiếp ngược từ dưới lên trên (ví dụ: tầng Gameplay báo cho UI cập nhật) được thực hiện gián tiếp thông qua cơ chế **Lập trình hướng sự kiện (Event-Driven)** dùng các ScriptableObject Event Channel làm trung gian, đảm bảo tính giải ghép cặp (Decoupling) tối đa.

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

![Gameplay Layer](Picture/Gameplay%20Layer%20Diagram.png)

#### Phối hợp hoạt động giữa các phân hệ:
*   **Environment System (Hệ thống thế giới)**: Quản lý chu kỳ tự nhiên của thế giới game dưới sự điều phối tổng quát của `EnvironmentManager`. Lớp `TimeManager` tính toán thời gian trôi theo nhịp tick; `SeasonManager` theo dõi số ngày để chuyển mùa; `WeatherManager` tính toán xác suất để chuyển đổi thời tiết; và `LightingManager` điều khiển hướng chiếu sáng của mặt trời tương ứng với giờ giấc trong ngày.
*   **Player System (Hệ thống nhân vật)**: Quản lý toàn bộ chuyển động vật lý và thể trạng của nhân vật dưới sự gom nhóm của `PlayerControlManager`. Lớp `PlayerMoveControl` xử lý di chuyển và hướng quay nhân vật dựa trên Rigidbody; `PlayerStaminaController` quản lý việc tiêu hao và hồi phục thể lực theo trạng thái di chuyển của nhân vật.
*   **VFX System (Hệ thống quản lý hiệu ứng)**: Lớp `VFXManager` đóng vai trò là một Singleton tập trung giúp khởi tạo và tự động thu hồi các hiệu ứng đồ họa ngắn hạn hoặc dài hạn trong thế giới game.

---

### 3.4 Tầng Cấu hình & Tài nguyên (Configuration Layer)

Tách biệt hoàn toàn phần dữ liệu thiết kế ra khỏi mã nguồn logic chạy thực tế, cho phép chỉnh sửa thông số game trực quan trên Inspector thông qua các file cấu hình phím bấm và asset thực thể của ScriptableObject.

#### 3.4.1 Phân chia thư mục ScriptableObjects trong dự án:
*   `Controller/`: Chứa file `PlayerInput.asset` định cấu hình đầu vào.
*   `Event/`: Chứa các asset kênh sự kiện (như `DayChanged.asset`, `StaminaChanged.asset`, `TimeChanged.asset`) đóng vai trò cầu nối thông tin.
*   `Lighting/`: Chứa cấu hình dải màu chu kỳ ánh sáng bầu trời (`NormalLighting.asset`).
*   `Player/`: Cấu hình thể lực (`PlayerStamina.asset`), tốc độ di chuyển (`PlayerMoveData.asset`) và cơ sở dữ liệu các trạng thái nhân vật.
*   `Season/` & `Time/` & `Weather/`: Chứa các preset cấu hình tĩnh, trạng thái FSM tương ứng và thực thể dữ liệu runtime đồng bộ (như `DateAndTimeSO.asset`, `WeatherSO.asset`, `SeasonSO.asset`).
*   `VFX/`: Chứa cơ sở dữ liệu liên kết VFX prefab.

#### 3.4.2 Sơ đồ tương tác tài nguyên (Asset Interaction Diagram)
Sơ đồ dưới đây minh họa cách 4 nhóm tài nguyên ScriptableObject tương tác và phân phối dữ liệu cho các hệ thống Runtime ở Gameplay Layer và hiển thị ở Presentation Layer:

![Asset Interaction Diagram](Picture/Asset%20Interaction%20Diagram.png)

*   **Static Presets (Cấu hình tĩnh)**: Cung cấp tham số cố định không đổi (như tốc độ chạy tối đa, dải màu ánh sáng, databases FSM) cho các `Managers` tính toán.
*   **Active Models (Dữ liệu chạy)**: Là kho lưu trữ dữ liệu runtime động, được các `Managers` liên tục đọc và ghi đè trạng thái (như lượng stamina hiện hành, đồng hồ thời gian).
*   **Event Assets (Kênh truyền sự kiện)**: Đóng vai trò là đường dẫn truyền thông tin đa hướng. Nó vừa giúp `Managers` gửi tín hiệu cập nhật lên `HUD UI` ở tầng hiển thị, vừa giúp truyền tin chéo giữa các `Managers` ở cùng tầng Gameplay (ví dụ: `SeasonManager` phát sự kiện mùa thay đổi để `TimeManager` và `WeatherManager` cùng lắng nghe và đồng bộ).
*   **Input Config (Cấu hình phím bấm)**: Định nghĩa bản đồ phím của Unity Input System truyền cho `Input Reader`.


### 3.5 Tầng Nền tảng (Core Layer)

Tầng chứa các thư viện dùng chung hoàn toàn độc lập với logic nghiệp vụ của game Pawra. Hai khung hệ thống cốt lõi nằm ở tầng này bao gồm:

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

![FSM State Hierarchy](Picture/FSM%20State%20Hierarchy%20Diagram.png)

---

#### 3.5.2 Event System (Hệ thống sự kiện phi tập trung)
Hệ thống sự kiện ở Core được xây dựng hoàn chỉnh dưới dạng các kênh truyền ScriptableObject (`Event Channels`) để giải quyết hoàn toàn sự phụ thuộc chéo giữa các Module.

##### 1. Phân loại các kênh sự kiện (`Core/Event`):
*   **`VoidEventChannelSO`**: Kênh sự kiện trống không mang tham số (ví dụ: `onSaveRequested`). Lớp này nắm giữ một `event Action OnEventRaised`. Các đối tượng đăng ký nhận tin thông qua `RegisterListener(Action)` và hủy đăng ký qua `UnregisterListener(Action)`.
*   **`BaseSingleParameterEventChannelSO<T>` (Abstract)**: Kênh sự kiện mang một tham số kiểu `T` (đóng vai trò là lớp cha). Nó nắm giữ `event Action<T> OnEventRaised`.
    *   *Kiểu nguyên thủy*: `IntParameterEventChannelSO` (stamina thay đổi), `StringParameterEventChannelSO` (thời tiết đổi), `BoolParameterEventChannelSO`...
    *   *Kiểu Struct tùy chỉnh*: `TimeInfoParameterEventChannelSO` (truyền struct `TimeInfo` chứa giờ/phút), `SeasonDataParameterEventChannelSO`, `WeatherChanceDataParameterEventChannelSO`...

##### 2. Cơ chế truyền phát và phòng tránh rò rỉ bộ nhớ (Memory Leak Prevention):
*   **Truyền phát**: Đối tượng phát gọi `RaiseEvent()` gửi dữ liệu. Đối tượng thu nhận thực hiện đăng ký callback trong hàm `OnEnable()` và hủy đăng ký ở `OnDisable()` để giải phóng tham chiếu.
*   **Chống rò rỉ RAM**: Trong tất cả các Event Channel của Core, hàm `OnDisable()` của ScriptableObject đều thực hiện reset gán sự kiện về `null` (`OnEventRaised = null;`). Điều này đảm bảo khi Unity kết thúc Play Mode hoặc khi asset bị dọn dẹp, tất cả các liên kết tham chiếu tĩnh đến các hàm callback của các object trong cảnh (scene) đều bị xóa sạch, ngăn ngừa triệt để lỗi rò rỉ bộ nhớ và lỗi stale references trong Unity Editor.

![Event Flow Diagram](Picture/Event%20Flow%20Diagram.png)

#### 3.5.3 Thiết kế Cơ sở dữ liệu và Luồng dữ liệu (Generic Database & Flow)
Để tổ chức lưu trữ và truy xuất nhanh các ScriptableObject cấu hình tĩnh theo Key, dự án triển khai một **Generic Database Pattern** độc lập nằm dưới Core Layer:

##### 1. Cấu trúc các lớp cơ sở dữ liệu (`Core/Database`):
*   **`IKeyedData<K>`**: Interface giao kèo ép buộc tất cả các phần tử dữ liệu phải triển khai phương thức `GetKey()`, trả về khóa định danh kiểu `K` (ví dụ: chuỗi `string` định danh tên trạng thái hoặc tên hiệu ứng).
*   **`BaseDataSO`**: Lớp ScriptableObject cơ sở kế thừa `IKeyedData<string>`. Lớp này chứa một trường dữ liệu `dataKey` cấu hình trên Inspector và triển khai phương thức `GetKey()` trả về khóa này. Đây là lớp cha của mọi asset cấu hình như trạng thái (`BaseState`) hay thông tin hiệu ứng (`BaseVFXData`).
*   **`IDatabase<T, K>`**: Interface quy định phương thức tra cứu dữ liệu `TryGet(K key, out T result)`.
*   **`BaseDatabaseSO<T, K>`**: Lớp ScriptableObject cơ sở dữ liệu trừu tượng triển khai interface `IDatabase<T, K>`. Lớp này lưu giữ một danh sách thô `List<T> dataList` được nhà thiết kế kéo thả trực quan trên Unity Editor.

##### 2. Luồng tối ưu hóa dữ liệu ở Runtime (Database Flow):
Khi game chạy hoặc khi cần truy vấn dữ liệu đầu tiên, `BaseDatabaseSO` sẽ kích hoạt luồng tự động chuyển đổi danh sách thành bảng tra cứu nhanh:
```mermaid
flowchart TD
    subgraph Editor [1. Cấu hình ở Editor]
        SO[ScriptableObject Preset / T] -->|Kéo thả vào dataList| DB[BaseDatabaseSO]
    end

    subgraph Init [2. Khởi tạo - Initialize]
        DB -->|Duyệt GetKey| Dict[Dictionary Key, T - Runtime Cache]
    end

    subgraph Query [3. Tra cứu - Runtime]
        Manager[Gameplay Manager] -->|TryGet key| Dict
        Dict -->|Trả về cấu hình O1| Manager
    end

    style Editor fill:#fff2e6,stroke:#ffb366,stroke-width:2px
    style Init fill:#f9f2ec,stroke:#d9b38c,stroke-width:2px
    style Query fill:#e6ffe6,stroke:#80ff80,stroke-width:2px
```

1.  **Nạp dữ liệu tĩnh**: Toàn bộ các asset dữ liệu (`T : IKeyedData<K>`) được liên kết vào list cấu hình của Database SO.
2.  **Khởi tạo Dictionary (`Initialize()`)**: Hệ thống duyệt qua danh sách `dataList`, gọi `item.GetKey()` để lấy khóa và đẩy toàn bộ các phần tử vào một bảng tra cứu `Dictionary<K, T> dataDictionary`. Cơ chế này được gọi một lần duy nhất khi khởi chạy hoặc khi lần đầu truy vấn (`TryGet()`).
3.  **Truy xuất cực nhanh ($O(1)$)**: Khi các Gameplay Managers (như `WeatherManager`, `VFXManager`) hoặc FSM Managers cần cấu hình của trạng thái hay hiệu ứng, chúng gọi `TryGet(key, out result)`. Cơ sở dữ liệu sẽ tra cứu trực tiếp trên Dictionary nội bộ, đảm bảo tốc độ phản hồi tối đa $O(1)$ bất kể kích thước danh sách dữ liệu có tăng lên bao nhiêu đi chăng nữa.

---


## 4. Các hệ thống đã hoàn thành

### 4.1 Time System (Hệ thống thời gian)
*   **Mô tả**: Quản lý chu kỳ thời gian (Phút $\rightarrow$ Giờ $\rightarrow$ Ngày $\rightarrow$ Năm). Dữ liệu thời gian được lưu trữ tập trung tại ScriptableObject `DateAndTimeSO` giúp đồng bộ dữ liệu toàn dự án. Tốc độ trôi của thời gian được cấu hình linh hoạt thông qua asset `TickLogicSO`.
*   **Sơ đồ Tuần tự Tăng thời gian và Phản hồi Chuyển mùa (Time Progression & Season Transition Sequence Diagram)**:
    Mô tả chi tiết cách nhịp đếm phút kích hoạt chuỗi sự kiện đổi giờ, đổi ngày, kéo theo sự thay đổi mùa và quay ngược lại đặt ngày về 1 của `TimeManager`:

![Time Progression & Season Transition Sequence Diagram](Picture/Time%20Progression%20%26%20Season%20Transition%20Sequence%20Diagram.png)

*   **Vận hành chi tiết**:
    1.  Mỗi khung hình, hệ thống kiểm tra điều kiện tick thông qua hàm `Update()`. Nếu đủ điều kiện trôi thời gian, hệ thống cộng thêm 1 phút vào `DateAndTimeSO` và phát đi sự kiện `onTimeChanged` để các UI HUD cập nhật màn hình hiển thị.
    2.  Khi số phút đạt 60, hệ thống tự động reset phút về 0, tăng số giờ lên 1 và phát đi sự kiện `onHourChanged` (kích hoạt hệ thống thời tiết cập nhật thời lượng và hệ thống chiếu sáng xoay mặt mặt trời).
    3.  Khi số giờ đạt 24, hệ thống reset giờ về 0, tăng ngày lên 1 và phát đi sự kiện `onDayChanged`.
    4.  Hệ thống cũng lắng nghe sự kiện `onSeasonChangedEvent`. Khi mùa thay đổi, nếu ngày hiện tại vượt quá số ngày quy định của mùa, hệ thống đặt ngày về 1. Nếu đó là mùa cuối cùng trong năm, hệ thống tăng số năm thêm 1 và phát sự kiện `onDateChanged`.

---

### 4.2 Weather System (Hệ thống thời tiết)
*   **Mô tả**: Quản lý việc chuyển đổi tự động và ngẫu nhiên giữa các kiểu thời tiết (Nắng thường, Mưa, Tuyết, Bão, Nắng nóng) dựa trên xác suất cấu hình của từng mùa.
*   **Sơ đồ trạng thái thời tiết**:

![Weather State Diagram](Picture/Weather%20State%20Diagram.png)

*   **Sơ đồ Tuần tự Chuyển đổi Thời tiết (Weather Transition Sequence Diagram)**:
    Mô tả chi tiết luồng kích hoạt và kiểm soát FSM của hệ thống khi thời tiết hết hạn và tiến hành đổi thời tiết:

![Weather Transition Sequence Diagram](Picture/Weather%20Transition%20Sequence%20Diagram.png)

*   **Vận hành chi tiết**:
    *   `WeatherManager` lắng nghe sự kiện `onHourChanged` từ hệ thống thời gian. Mỗi giờ game trôi qua, thời lượng tồn tại của kiểu thời tiết hiện tại (`currentWeather.Duration`) sẽ bị trừ đi 1 giờ.
    *   **Cơ chế cuộn ngẫu nhiên (Weighted Random Roll)**: Để chọn thời tiết mới, hệ thống tính tổng trọng số ($W_{\text{Total}}$) của 5 kiểu thời tiết trong cấu hình của mùa hiện tại:
        $$W_{\text{Total}} = W_{\text{Normal}} + W_{\text{Rainy}} + W_{\text{Snowy}} + W_{\text{Stormy}} + W_{\text{Hot}}$$
        Sau đó, sinh một giá trị ngẫu nhiên $r \in [0, W_{\text{Total}}]$. Duyệt qua các kiểu thời tiết để tìm đoạn tích lũy ($[W_i, W_{i+1}]$) chứa $r$, từ đó trả về kiểu thời tiết tương ứng.
    *   Khi thời lượng giảm xuống còn `<= 1` giờ, hệ thống kích hoạt hàm `RollWeather()`. Sau khi quay ra kiểu thời tiết mới, hệ thống quay ngẫu nhiên thời lượng tồn tại mới (từ 1 đến 5 giờ game) thông qua `RollWeatherDuration()`, chuyển đổi máy trạng thái thời tiết sang trạng thái mới (đặt cờ `IsSwitchState = true`) và phát đi sự kiện `onWeatherChangedEvent` thông qua trạng thái FSM để đồng bộ hiển thị hạt hiệu ứng đồ họa (VFX).

---

### 4.3 Season System (Hệ thống mùa)
*   **Mô tả**: Điều phối chu kỳ chuyển giao giữa 4 mùa (Xuân, Hạ, Thu, Đông) dựa theo số ngày trôi qua, tích hợp cùng dữ liệu cấu hình thời gian chuyển mùa và tỷ lệ phân bổ thời tiết của mùa trong `SeasonPresetSO`.
*   **Sơ đồ trạng thái chu kỳ Mùa (Season Cycle State Diagram)**:
    Hệ thống mùa hoạt động như một FSM chuyển đổi tuần hoàn khép kín giữa 4 mùa dựa trên cờ báo trạng thái chuyển mùa (`IsNextSeasonReady`):

![Season Cycle State Diagram](Picture/Season%20Cycle%20State%20Diagram.png)

*   **Vận hành chi tiết**:
    *   `SeasonManager` lắng nghe sự kiện `onDayChangedEvent` từ hệ thống thời gian.
    *   Mỗi khi qua ngày mới, nó kiểm tra xem ngày hiện hành có phải ngày cuối cùng của mùa đó hay không thông qua dữ liệu cấu hình trong `SeasonPresetSO`. Nếu đúng, nó kích hoạt cờ chuẩn bị chuyển mùa `isNextSeasonReady = true`.
    *   Khi máy trạng thái FSM của `SeasonManager` kiểm tra và chuyển giao sang mùa tiếp theo, mùa mới bắt đầu và hàm `EnterSeasonState()` của trạng thái mùa mới sẽ tự động phát đi sự kiện `onSeasonWeatherChanged` chứa thông tin xác suất thời tiết mới sang cho `WeatherManager` cập nhật bảng tỷ lệ cuộn ngẫu nhiên, và `onSeasonDataChanged` để cập nhật thông tin mùa thế giới. Đồng thời, nó reset lại cờ `isNextSeasonReady = false`.

---

### 4.4 Lighting System (Hệ thống chiếu sáng)
*   **Mô tả**: Quản lý chu kỳ ánh sáng bầu trời và sương mù (Ambient Light, Directional Light, Fog) tự động theo giờ giấc thực tế của ngày game.
*   **Sơ đồ luồng nội suy tham số ánh sáng (Lighting Parameter Interpolation Flow)**:
    Mô tả chi tiết cách thức dòng dữ liệu thời gian biến chuyển thành các góc quay của mặt trời và nội suy trực quan ra các cấu hình màu sắc môi trường:

![Lighting Parameter Interpolation Flow](Picture/Lighting%20Parameter%20Interpolation%20Flow%20Diagram.png)

*   **Vận hành chi tiết**:
    1.  `LightingManager` lắng nghe sự kiện thay đổi thời gian (`onTimeChanged`) để cập nhật góc xoay mặt trời. Góc quay X của mặt trời được tính toán trực quan theo công thức:
        $$\theta = \left(\text{Hour} + \frac{\text{Minute}}{60}\right) \times \frac{360^{\circ}}{24} - 90^{\circ}$$
    2.  Trong chế độ chơi (`Application.isPlaying`), góc quay này được nội suy mượt mà qua hàm `Quaternion.Slerp` để xoay `directionalLight` (mặt trời).
    3.  Cường độ và màu sắc của mặt trời, bầu trời (`ambientLight`), cùng màu sắc và mật độ sương mù (`fogColor`, `fogDensity`) được tự động nội suy từ cấu hình `LightingSO` thông qua một biến chuẩn hóa $t \in [0, 1]$ tính bằng hàm lượng giác có chuyển đổi radian (`Mathf.Deg2Rad` tương đương $\frac{\pi}{180}$):
        $$t = \text{Clamp01}\left(\sin\left(\theta_{\text{EulerX}} \times \frac{\pi}{180}\right)\right)$$

---

### 4.5 Player Controller (Hệ thống điều khiển nhân vật)
*   **Mô tả**: Tiếp nhận phím bấm của người chơi, thực hiện di chuyển vật lý bằng Rigidbody, điều khiển camera xoay bám theo nhân vật và quản lý chỉ số thể lực (Stamina) thời gian thực.
*   **Sơ đồ Trạng thái Di chuyển của Người chơi (Player Movement State Diagram)**:
    Hệ thống di chuyển hoạt động như một FSM chuyển đổi giữa 3 trạng thái cụ thể dựa trên dữ liệu di chuyển (`MoveInput`) và thể lực (`Stamina`):

![Player Movement State Diagram](Picture/Player%20Movement%20State%20Diagram.png)

*   **Sơ đồ Tuần tự Tiêu hao Thể lực khi Chạy (Sprint & Stamina Sequence Diagram)**:
    Mô tả chi tiết luồng xử lý và thứ tự truyền tin khi người chơi kích hoạt chạy nhanh cho đến khi thanh HUD UI cập nhật hiển thị:

![Sprint & Stamina Sequence Diagram](Picture/Sprint%20%26%20Stamina%20Sequence%20Diagram.png)

*   **Vận hành chi tiết**:
    *   **Di chuyển vật lý**: `PlayerMoveControl` nhận hướng di chuyển 2D (WASD) từ bộ đọc phím, chiếu nó lên hướng nhìn 3D của camera hiện tại và khóa trục Y để nhân vật bám mặt đất. Lực di chuyển được áp vào Rigidbody bằng hàm `MovePosition` với tốc độ tương ứng với trạng thái (Đi bộ hoặc Chạy nhanh). Nhân vật cũng tự xoay hướng mượt mà về hướng đi bằng `Quaternion.Slerp`.
    *   **Chạy nhanh (Sprint)**: Khi nhấn giữ phím chạy nhanh và nhân vật đang di chuyển, hệ thống kiểm tra stamina hiện tại. Nếu đủ điều kiện, nhân vật chuyển sang trạng thái chạy nhanh (`SprintingPlayerStateSO`), đẩy tốc độ lên mức chạy nhanh và kích hoạt cơ chế trừ thể lực liên tục.
    *   **Quản lý thể lực (Stamina)**: `PlayerStaminaController` quản lý dữ liệu trong `PlayerStaminaSO`. Khi nhân vật ở trạng thái chạy nhanh, FSM State (`SprintingPlayerStateSO`) tự chạy bộ đếm tick định kỳ (theo `staminaTickInterval` cấu hình) và phát đi sự kiện trừ thể lực (`onDecreaseStamina`). `PlayerStaminaController` lắng nghe sự kiện này, ghi đè lượng stamina thực tế trong Model `PlayerStaminaSO`, rồi phát sự kiện `onStaminaChanged` để đồng bộ hiển thị lên thanh HUD UI cũng như thông báo về cho `PlayerMoveControl` để FSM tự động rơi về trạng thái đi bộ thường (`WalkingPlayerStateSO`) khi thể lực cạn kiệt.

---

### 4.6 VFX System (Hệ thống hiệu ứng hình ảnh)
*   **Mô tả**: Đảm nhận việc khởi tạo, bật/tắt và tự động giải phóng các hiệu ứng đồ họa của game để tối ưu hóa hiệu năng phần cứng.
*   **Vận hành chi tiết**:
    *   `VFXManager` cung cấp các phương thức toàn cục để sinh ra các hiệu ứng hình ảnh. Với hiệu ứng có thời hạn (`PlayDurationVFX`), sau khi được khởi tạo, hệ thống chạy một Coroutine để tự động hủy đối tượng game hiệu ứng đó sau khi hết thời lượng cấu hình nhằm giải phóng bộ nhớ.
    *   `WeatherVFXManager` quản lý hiệu ứng thời tiết môi trường. Khi khởi chạy, nó quét toàn bộ các đối tượng con dưới cây thư mục của mình (như hiệu ứng mưa rơi, tuyết bay) để đưa vào Dictionary lưu trữ. Khi có sự kiện đổi thời tiết từ `WeatherManager`, nó sẽ bật GameObject hạt tương ứng và tắt toàn bộ các GameObject hạt của thời tiết khác, tránh việc chạy nhiều hạt hiệu ứng gây giật lag game.
