# Thiết kế hệ thống

Kiến trúc hệ thống được thiết kế theo hướng giảm phụ thuộc chéo (coupling), tăng tính mô-đun để dễ dàng nâng cấp và bảo trì.

### 3.1 Kiến trúc phân lớp (Layered Architecture)

Hệ thống được thiết kế theo mô hình **Layered Architecture** nhằm phân tách trách nhiệm giữa các thành phần, giảm mức độ phụ thuộc và nâng cao khả năng bảo trì, mở rộng. Kiến trúc gồm bốn tầng chính: **Presentation**, **Gameplay**, **Configuration** và **Core**, trong đó mỗi tầng đảm nhiệm một vai trò riêng và chỉ giao tiếp với các tầng bên dưới theo nguyên tắc phụ thuộc một chiều.

![Layered Architecture](Picture/Open%20Layered%20Architecture%20Diagram.png)

> **Chú thích:** Mũi tên (**▼**) biểu thị chiều phụ thuộc của mã nguồn, trong đó tầng phía trên sử dụng các thành phần hoặc dịch vụ được cung cấp bởi các tầng phía dưới.

---

#### 3.1.1 Nguyên tắc phụ thuộc mã nguồn (Dependency Rule)

Hệ thống áp dụng mô hình **Relaxed Layered Architecture (Open Layered Architecture)**. Khác với kiến trúc phân lớp đóng (*Strict Layered Architecture*), mô hình này cho phép một tầng truy cập trực tiếp đến các thành phần của bất kỳ tầng nào phía dưới khi cần thiết. Cách tổ chức này giúp giảm số lượng lớp trung gian, đồng thời vẫn duy trì sự độc lập giữa các tầng.

Trong kiến trúc này, các tầng thấp hơn không phụ thuộc vào các tầng phía trên. Việc trao đổi thông tin theo chiều ngược lại được thực hiện thông qua cơ chế **Event-Driven** sử dụng **ScriptableObject Event Channel**, giúp giảm sự phụ thuộc trực tiếp giữa các thành phần và tăng khả năng mở rộng của hệ thống.

#### 3.1.2 Vai trò của các tầng kiến trúc

1. **Presentation Layer**
   - Tiếp nhận dữ liệu đầu vào từ người chơi và hiển thị trạng thái của hệ thống.
   - Quản lý giao diện người dùng (HUD/UI), hiệu ứng hình ảnh (VFX) và chuyển đổi dữ liệu từ Unity Input System thành các sự kiện phục vụ tầng Gameplay.
   - Không chứa logic nghiệp vụ.

2. **Gameplay Layer**
   - Chứa toàn bộ logic nghiệp vụ của trò chơi.
   - Xử lý các hệ thống chính như điều khiển người chơi, thời gian, mùa, thời tiết và ánh sáng.
   - Tiếp nhận dữ liệu từ Presentation Layer, sử dụng dữ liệu cấu hình từ Configuration Layer và phát các sự kiện cập nhật trạng thái.

3. **Configuration Layer**
   - Lưu trữ các dữ liệu cấu hình dưới dạng **ScriptableObject**, bao gồm tham số gameplay, dữ liệu runtime, Event Channel và cấu hình Input.
   - Tách biệt dữ liệu khỏi mã nguồn, cho phép thay đổi tham số mà không cần chỉnh sửa chương trình.

4. **Core Layer**
   - Cung cấp các thành phần nền tảng dùng chung cho toàn bộ hệ thống.
   - Bao gồm **State Framework**, **Event System**, **Generic Database** và các lớp tiện ích.
   - Độc lập với logic nghiệp vụ, hỗ trợ tái sử dụng trong các hệ thống hoặc dự án khác.

   ---

### 3.2 Tầng Hiển thị & Nhập liệu (Presentation Layer)

Presentation Layer là tầng giao tiếp trực tiếp với người chơi, chịu trách nhiệm tiếp nhận dữ liệu đầu vào và hiển thị trạng thái của hệ thống. Tầng này không chứa logic nghiệp vụ mà chỉ chuyển đổi dữ liệu đầu vào, cập nhật giao diện và điều khiển các hiệu ứng hiển thị thông qua cơ chế sự kiện.

Thành phần của Presentation Layer bao gồm:

- **Input Reader**: Tiếp nhận tín hiệu từ **Unity Input System** và chuyển đổi thành các sự kiện hoặc dữ liệu chuẩn hóa để Gameplay Layer xử lý. Cách tiếp cận này giúp tách biệt hệ thống nhập liệu khỏi logic nghiệp vụ, đồng thời hỗ trợ mở rộng hoặc thay đổi thiết bị điều khiển mà không ảnh hưởng đến các thành phần khác.

- **Game UI / HUD**: Hiển thị thông tin trạng thái của trò chơi như thời gian, thể lực và các thông tin khác. Giao diện được cập nhật thông qua việc lắng nghe các **Event Channel**, không truy cập trực tiếp vào dữ liệu của Gameplay Layer, qua đó giảm sự phụ thuộc giữa giao diện và logic hệ thống.

- **Visual Effects (VFX)**: Quản lý việc hiển thị các hiệu ứng đồ họa như mưa, tuyết và các hiệu ứng môi trường khác. Việc kích hoạt hoặc thay đổi hiệu ứng được thực hiện thông qua các sự kiện phát ra từ Gameplay Layer, giúp đồng bộ trạng thái hiển thị với trạng thái của trò chơi.

---

### 3.3 Tầng Nghiệp vụ (Gameplay Layer)

Gameplay Layer là tầng xử lý toàn bộ logic nghiệp vụ của trò chơi. Tầng này tiếp nhận dữ liệu đầu vào từ Presentation Layer, sử dụng các tham số cấu hình từ Configuration Layer để xử lý và cập nhật trạng thái của hệ thống. Các thành phần trong tầng giao tiếp với nhau chủ yếu thông qua **Event Channel**, giúp giảm sự phụ thuộc trực tiếp và tăng khả năng mở rộng.

![Gameplay Layer](Picture/Gameplay%20Layer%20Diagram.png)

Gameplay Layer được tổ chức thành ba phân hệ chính:

- **Environment System**: Quản lý các yếu tố môi trường của trò chơi, bao gồm thời gian, mùa, thời tiết và ánh sáng. Các thành phần như `TimeManager`, `SeasonManager`, `WeatherManager` và `LightingManager` phối hợp để duy trì sự đồng bộ của môi trường theo thời gian thực.

- **Player System**: Quản lý các chức năng liên quan đến người chơi, bao gồm điều khiển di chuyển, quản lý trạng thái và thể lực. Các thành phần chính gồm `PlayerMoveControl` và `PlayerStaminaController`, được điều phối bởi `PlayerControlManager`.

- **VFX System**: Quản lý việc khởi tạo, cập nhật và giải phóng các hiệu ứng hình ảnh trong trò chơi. `VFXManager` chịu trách nhiệm quản lý tập trung các hiệu ứng, đảm bảo việc hiển thị được đồng bộ với trạng thái của Gameplay Layer và tối ưu tài nguyên trong quá trình thực thi.
---

### 3.4 Tầng Cấu hình & Dữ liệu (Configuration Layer)

Configuration Layer chịu trách nhiệm quản lý các dữ liệu cấu hình và tài nguyên của hệ thống dưới dạng **ScriptableObject**. Việc tách biệt dữ liệu khỏi mã nguồn giúp các tham số của trò chơi có thể được chỉnh sửa trực tiếp trên Unity Editor mà không cần thay đổi mã chương trình, đồng thời tăng khả năng tái sử dụng và bảo trì.

#### 3.4.1 Tổ chức tài nguyên ScriptableObject

Các tài nguyên ScriptableObject được phân chia theo chức năng nhằm thuận tiện cho việc quản lý và mở rộng hệ thống:

- **Controller/**: Lưu trữ cấu hình đầu vào của Unity Input System.
- **Event/**: Chứa các **Event Channel** phục vụ giao tiếp giữa các thành phần của hệ thống.
- **Lighting/**: Lưu trữ cấu hình ánh sáng và môi trường.
- **Player/**: Chứa dữ liệu cấu hình người chơi như di chuyển, thể lực và các trạng thái liên quan.
- **Season/**, **Time/**, **Weather/**: Lưu trữ dữ liệu cấu hình và trạng thái của các hệ thống môi trường.
- **VFX/**: Chứa cơ sở dữ liệu các hiệu ứng hình ảnh và Prefab tương ứng.

#### 3.4.2 Tương tác giữa các tài nguyên

Sơ đồ dưới đây mô tả mối quan hệ giữa các nhóm ScriptableObject và cách chúng cung cấp dữ liệu cho Gameplay Layer.

![Asset Interaction Diagram](Picture/Asset%20Interaction%20Diagram.png)

Các nhóm tài nguyên được phân chia như sau:

- **Static Presets**: Lưu trữ các tham số cấu hình cố định như tốc độ di chuyển, cấu hình ánh sáng và dữ liệu FSM. Các dữ liệu này chỉ được đọc trong quá trình thực thi.

- **Active Models**: Lưu trữ dữ liệu thay đổi trong thời gian chạy, chẳng hạn như thời gian, mùa, thời tiết và thể lực của người chơi.

- **Event Assets**: Cung cấp các **Event Channel** để truyền thông tin giữa các thành phần của Gameplay Layer và Presentation Layer, đồng thời hỗ trợ giao tiếp giữa các hệ thống mà không tạo phụ thuộc trực tiếp.

- **Input Config**: Lưu trữ cấu hình của Unity Input System và được Input Reader sử dụng để chuẩn hóa dữ liệu đầu vào.


### 3.5 Tầng Nền tảng (Core Layer)

Core Layer cung cấp các thành phần nền tảng được sử dụng chung trong toàn bộ hệ thống. Các thành phần ở tầng này độc lập với logic nghiệp vụ, giúp tăng khả năng tái sử dụng, giảm sự phụ thuộc giữa các module và hỗ trợ mở rộng hệ thống. Trong dự án, Core Layer gồm ba thành phần chính: **State Framework**, **Event System** và **Generic Database**.

---

#### 3.5.1 State Framework

State Framework được xây dựng theo mô hình **Finite State Machine (FSM)** kết hợp với **ScriptableObject**. Mỗi trạng thái được đóng gói thành một ScriptableObject độc lập, trong khi quá trình chuyển đổi và cập nhật trạng thái được quản lý bởi các State Manager.

![FSM State Hierarchy](Picture/FSM%20State%20Hierarchy%20Diagram.png)

Framework được tổ chức theo cấu trúc kế thừa, trong đó:

- **BaseState** là lớp cơ sở định nghĩa vòng đời của một trạng thái thông qua các phương thức `EnterState()`, `ExitState()` và `CheckTransitions()`.
- **StaticStateSO** và **ActiveStateSO** hỗ trợ xây dựng các trạng thái có hoặc không cần cập nhật theo từng khung hình.
- **BaseEventStateSO**, **StaticEventStateSO** và **ActiveEventStateSO** mở rộng khả năng chuyển trạng thái dựa trên các sự kiện từ Event Channel.
- **BaseStateManager** chịu trách nhiệm quản lý trạng thái hiện tại, thực hiện cập nhật và chuyển đổi trạng thái trong quá trình thực thi.

Việc tách biệt trạng thái thành các ScriptableObject giúp đơn giản hóa quá trình phát triển, tái sử dụng trạng thái giữa nhiều hệ thống và giảm sự phụ thuộc giữa dữ liệu với logic xử lý.

---

#### 3.5.2 Event System

Event System được xây dựng dựa trên mô hình **Event Channel** sử dụng **ScriptableObject**, cho phép các thành phần trao đổi dữ liệu thông qua cơ chế phát và lắng nghe sự kiện mà không cần tham chiếu trực tiếp đến nhau.

![Event Flow Diagram](Picture/Event%20Flow%20Diagram.png)

Hệ thống gồm hai nhóm Event Channel chính:

- **VoidEventChannelSO**: Phát sự kiện không kèm dữ liệu.
- **BaseSingleParameterEventChannelSO<T>**: Phát sự kiện kèm một tham số kiểu `T`, được mở rộng thành nhiều Event Channel cho các kiểu dữ liệu khác nhau.

Các đối tượng đăng ký sự kiện trong `OnEnable()` và hủy đăng ký trong `OnDisable()`. Cơ chế này giúp quản lý vòng đời của Listener, hạn chế tham chiếu không hợp lệ và giảm mức độ phụ thuộc giữa các module.

---

#### 3.5.3 Generic Database

Generic Database là thành phần quản lý và tra cứu các ScriptableObject theo 
khóa định danh. Hệ thống sử dụng Generic và Interface để xây dựng cơ chế lưu trữ thống nhất cho nhiều loại dữ liệu khác nhau.

Cấu trúc chính gồm:

- **IKeyedData<K>**: Định nghĩa khóa định danh của dữ liệu.
- **BaseDataSO**: Lớp cơ sở của các ScriptableObject có khóa định danh.
- **IDatabase<T, K>**: Định nghĩa giao diện tra cứu dữ liệu.
- **BaseDatabaseSO<T, K>**: Quản lý tập dữ liệu và cung cấp chức năng truy xuất theo khóa.

Trong quá trình khởi tạo, danh sách dữ liệu được chuyển thành `Dictionary<K, T>` để tối ưu việc tra cứu trong thời gian chạy.

![Database Flow Diagram](Picture/Database%20Flow%20Diagram.png)

Việc sử dụng `Dictionary` giúp giảm độ phức tạp của thao tác tra cứu, đồng thời cung cấp một cơ chế quản lý dữ liệu thống nhất cho các hệ thống trong Gameplay Layer.

---


## 4. Các hệ thống đã hoàn thành

### 4.1 Time System (Hệ thống thời gian)

**Time System** chịu trách nhiệm quản lý chu kỳ thời gian trong trò chơi theo trình tự **phút → giờ → ngày → năm**. Dữ liệu thời gian được lưu trữ tập trung trong `DateAndTimeSO`, giúp các hệ thống truy cập và đồng bộ trạng thái thông qua một nguồn dữ liệu duy nhất. Tốc độ thời gian được cấu hình bằng `TickLogicSO`, cho phép điều chỉnh linh hoạt nhịp thời gian của trò chơi.

#### Sơ đồ tuần tự cập nhật thời gian và chuyển mùa

Sơ đồ dưới đây mô tả quá trình cập nhật thời gian, phát sinh các sự kiện thay đổi giờ, ngày và xử lý chuyển mùa.

![Time Progression & Season Transition Sequence Diagram](Picture/Time%20Progression%20%26%20Season%20Transition%20Sequence%20Diagram.png)

#### Nguyên lý hoạt động

- `TimeManager` cập nhật thời gian theo chu kỳ được cấu hình trong `TickLogicSO`. Khi đủ điều kiện, hệ thống tăng một đơn vị phút trong `DateAndTimeSO` và phát sự kiện `onTimeChanged`.

- Khi số phút đạt **60**, hệ thống đặt lại giá trị phút về **0**, tăng giờ lên **1** và phát sự kiện `onHourChanged` để các hệ thống phụ thuộc, như **Lighting System** và **Weather System**, cập nhật trạng thái.

- Khi số giờ đạt **24**, hệ thống đặt lại giờ về **0**, tăng ngày lên **1** và phát sự kiện `onDayChanged` để đồng bộ với **Season System**.

- Khi nhận sự kiện chuyển mùa (`onSeasonChangedEvent`), hệ thống kiểm tra số ngày hiện tại. Nếu vượt quá số ngày của mùa mới, ngày được đặt lại về **1**. Trường hợp chuyển từ mùa cuối cùng sang mùa đầu tiên, hệ thống đồng thời tăng năm lên **1** và phát sự kiện `onDateChanged`.

---

### 4.2 Weather System (Hệ thống thời tiết)

**Weather System** chịu trách nhiệm quản lý quá trình chuyển đổi giữa các trạng thái thời tiết trong trò chơi, bao gồm **Nắng**, **Mưa**, **Tuyết**, **Bão** và **Nắng nóng**. Việc chuyển đổi được thực hiện dựa trên mô hình **Finite State Machine (FSM)** kết hợp với cơ chế lựa chọn ngẫu nhiên theo trọng số (**Weighted Random**), trong đó xác suất xuất hiện của từng trạng thái được cấu hình riêng cho từng mùa.

#### Sơ đồ trạng thái thời tiết

![Weather State Diagram](Picture/Weather%20State%20Diagram.png)

#### Sơ đồ tuần tự chuyển đổi thời tiết

Sơ đồ dưới đây mô tả quá trình cập nhật thời lượng của thời tiết hiện tại và chuyển sang trạng thái mới khi hết thời gian hiệu lực.

![Weather Transition Sequence Diagram](Picture/Weather%20Transition%20Sequence%20Diagram.png)

#### Nguyên lý hoạt động

- `WeatherManager` lắng nghe sự kiện `onHourChanged` từ **Time System**. Mỗi khi một giờ trong trò chơi trôi qua, thời lượng của trạng thái thời tiết hiện tại được giảm một đơn vị.

- Khi thời lượng kết thúc, hệ thống thực hiện lựa chọn trạng thái thời tiết mới bằng thuật toán **Weighted Random**. Xác suất xuất hiện của mỗi trạng thái được xác định từ dữ liệu cấu hình của mùa hiện tại.

- Sau khi xác định thời tiết mới, hệ thống sinh ngẫu nhiên thời lượng tồn tại của trạng thái, cập nhật FSM và chuyển sang trạng thái tương ứng.

- Khi quá trình chuyển trạng thái hoàn tất, `WeatherManager` phát sự kiện `onWeatherChangedEvent` để đồng bộ dữ liệu với các hệ thống liên quan, bao gồm **VFX System**, **Lighting System** và giao diện người dùng (HUD).

---

### 4.3 Season System (Hệ thống mùa)

**Season System** chịu trách nhiệm quản lý chu kỳ chuyển đổi giữa bốn mùa **Xuân**, **Hạ**, **Thu** và **Đông**. Hệ thống được xây dựng theo mô hình **Finite State Machine (FSM)**, trong đó việc chuyển mùa được xác định dựa trên số ngày đã trôi qua và dữ liệu cấu hình trong `SeasonPresetSO`.

#### Sơ đồ trạng thái chu kỳ mùa

![Season Cycle State Diagram](Picture/Season%20Cycle%20State%20Diagram.png)

#### Nguyên lý hoạt động

- `SeasonManager` lắng nghe sự kiện `onDayChanged` từ **Time System** để cập nhật trạng thái mùa theo từng ngày trong trò chơi.

- Khi số ngày hiện tại đạt giới hạn được cấu hình trong `SeasonPresetSO`, hệ thống kích hoạt điều kiện chuyển sang mùa tiếp theo thông qua FSM.

- Sau khi chuyển trạng thái, `SeasonManager` cập nhật dữ liệu mùa hiện tại và phát các sự kiện `onSeasonWeatherChanged` và `onSeasonDataChanged` để đồng bộ với **Weather System** và các hệ thống liên quan.

- Việc sử dụng FSM giúp chu kỳ mùa được quản lý rõ ràng, đồng thời cho phép thay đổi số ngày của từng mùa và các tham số môi trường thông qua ScriptableObject mà không cần sửa đổi mã nguồn.

---

### 4.4 Lighting System (Hệ thống chiếu sáng)

**Lighting System** chịu trách nhiệm mô phỏng chu kỳ ánh sáng theo thời gian trong trò chơi. Hệ thống cập nhật hướng chiếu sáng, cường độ ánh sáng môi trường và các tham số sương mù dựa trên dữ liệu thời gian, góp phần tạo sự thay đổi tự nhiên của môi trường giữa các thời điểm trong ngày.

#### Sơ đồ luồng cập nhật tham số ánh sáng

![Lighting Parameter Interpolation Flow](Picture/Lighting%20Parameter%20Interpolation%20Flow%20Diagram.png)

#### Nguyên lý hoạt động

- `LightingManager` lắng nghe sự kiện `onTimeChanged` từ **Time System** để cập nhật trạng thái chiếu sáng theo thời gian.

- Góc quay của **Directional Light** được tính toán từ thời gian hiện tại, sau đó được nội suy bằng `Quaternion.Slerp` nhằm tạo chuyển động liên tục của mặt trời.

- Các tham số như màu sắc và cường độ của ánh sáng môi trường (**Ambient Light**), màu sắc bầu trời và sương mù được nội suy từ dữ liệu cấu hình trong `LightingSO`.

- Việc sử dụng nội suy giúp các thông số môi trường thay đổi mượt mà theo chu kỳ ngày – đêm, đồng thời cho phép điều chỉnh các giá trị ánh sáng thông qua ScriptableObject mà không cần thay đổi mã nguồn.
---

### 4.5 Player Controller (Hệ thống điều khiển người chơi)

**Player Controller** chịu trách nhiệm tiếp nhận dữ liệu đầu vào từ người chơi, xử lý di chuyển của nhân vật và quản lý trạng thái thể lực (**Stamina**). Hệ thống được xây dựng theo mô hình **Finite State Machine (FSM)**, trong đó mỗi trạng thái di chuyển được quản lý độc lập và chuyển đổi dựa trên dữ liệu đầu vào cũng như lượng thể lực hiện tại.

#### Sơ đồ trạng thái di chuyển của người chơi

![Player Movement State Diagram](Picture/Player%20Movement%20State%20Diagram.png)

#### Sơ đồ tuần tự tiêu hao thể lực khi chạy

![Sprint & Stamina Sequence Diagram](Picture/Sprint%20%26%20Stamina%20Sequence%20Diagram.png)

#### Nguyên lý hoạt động

- `PlayerMoveControl` tiếp nhận dữ liệu từ **Input Reader**, xử lý hướng di chuyển theo góc nhìn của camera và điều khiển nhân vật thông qua `Rigidbody`. Đồng thời, hướng của nhân vật được nội suy để tạo chuyển động mượt mà.

- Trạng thái di chuyển được quản lý bằng **FSM**, bao gồm các trạng thái như đứng yên, đi bộ và chạy. Việc chuyển đổi trạng thái phụ thuộc vào dữ liệu đầu vào và lượng thể lực hiện tại.

- Khi người chơi thực hiện chạy, `PlayerStaminaController` giảm thể lực theo chu kỳ được cấu hình trong `PlayerStaminaSO`. Ngược lại, thể lực sẽ được hồi phục khi người chơi không ở trạng thái chạy.

- Mọi thay đổi về thể lực được phát thông qua **Event Channel** để đồng bộ với giao diện người dùng và các hệ thống liên quan, đảm bảo dữ liệu được cập nhật nhất quán trong toàn bộ hệ thống.

---

### 4.6 VFX System (Hệ thống hiệu ứng hình ảnh)

**VFX System** chịu trách nhiệm quản lý việc khởi tạo, cập nhật và giải phóng các hiệu ứng hình ảnh trong trò chơi. Hệ thống được thiết kế theo hướng quản lý tập trung nhằm đảm bảo hiệu ứng được đồng bộ với trạng thái của trò chơi, đồng thời tối ưu việc sử dụng tài nguyên trong quá trình thực thi.

#### Nguyên lý hoạt động

- `VFXManager` quản lý tập trung việc khởi tạo và giải phóng các hiệu ứng hình ảnh. Đối với các hiệu ứng có thời lượng xác định, hệ thống sử dụng **Coroutine** để tự động hủy đối tượng sau khi kết thúc, góp phần giảm lượng tài nguyên được sử dụng.

- `WeatherVFXManager` quản lý các hiệu ứng môi trường như mưa, tuyết và các trạng thái thời tiết khác. Các hiệu ứng được tổ chức và tra cứu thông qua `Dictionary`, giúp tăng tốc độ truy cập trong quá trình thực thi.

- Khi nhận sự kiện thay đổi thời tiết từ **Weather System**, `WeatherVFXManager` sẽ kích hoạt hiệu ứng tương ứng và vô hiệu hóa các hiệu ứng không còn sử dụng, đảm bảo chỉ có hiệu ứng phù hợp với trạng thái thời tiết hiện tại được hiển thị.

- Việc sử dụng **Event Channel** giúp đồng bộ trạng thái giữa **Weather System** và **VFX System** mà không tạo sự phụ thuộc trực tiếp giữa các thành phần, góp phần nâng cao tính mô-đun và khả năng mở rộng của hệ thống.
