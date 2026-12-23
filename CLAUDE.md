# Element

Game đối kháng 2D làm bằng Unity và C#, lối chơi lấy cảm hứng từ BlazBlue. Đây cũng là dự án để Trân luyện AI coding.

- Trả lời Trân bằng tiếng Việt. Giữ nguyên tiếng Anh cho tên class, hàm, biến và thuật ngữ Unity.
- Unity `6000.4.2f1`, URP 2D. Không tự nâng phiên bản Unity hoặc package.
- Scene chính: `Assets/Scenes/SampleScene.unity`. Người chơi là `Monk`, kẻ địch là `Water`.
- Chưa có test tự động. Cách kiểm tra là mở scene trong Unity Editor, bấm Play và xem Console.

## Cấu trúc code

| Đường dẫn | Nội dung |
|---|---|
| `Assets/Script/PlayerController.cs` | Input, di chuyển, giữ và đổi state của Monk |
| `Assets/Script/EnemyController.cs` | Giữ và đổi state của Water |
| `Assets/PlayerStatePattern/` | State của Monk: Idle, Run, Jump, Attack, TakeHit |
| `Assets/EnemyStatePattern/` | State của Water: Idle, Attack, TakeHit |
| `Assets/Script/HitBox.cs` | Vùng đánh của Monk, chuyển kẻ địch sang TakeHit |
| `Assets/Script/Attack.cs` | Vùng tầm đánh của Water: bật/tắt `attackPlayer` khi Monk vào/ra. Không phải hitbox gây sát thương |
| `Assets/EnemyAI/EnemySensor.cs` | Quét vật thể quanh Water bằng `OverlapCircle`. Hình quạt chỉ là Gizmo, `angle` chưa giới hạn vùng quét |

`Assets/Monk/` và `Assets/Water/` là gói sprite có sẵn, kèm các file `.anim` và `.controller` của dự án.

## State Pattern

- State là class C# thường (không phải `MonoBehaviour`), implement `IPlayerStatePattern` hoặc `IEnemyStatePattern` với `Enter()`, `Update()`, `Exit()`.
- Controller tạo tất cả state trong `Awake()`. Chỉ đổi state qua `ChangeState()`; hàm này bỏ qua nếu state mới trùng state hiện tại.
- `Enter()` chọn animation bằng `_animator.SetInteger("Status", n)`. Giá trị phải khớp với điều kiện trong Animator Controller:

| Status | Monk | Water |
|---|---|---|
| 0 | Idle | Idle |
| 1 | Run | Attack |
| 2 | Jump | TakeHit |
| 3, 4, 5 | Attack1, 2, 3 | |
| 6 | AirAttack | |
| 7 | TakeHit | |

Thêm state mới: tạo class, khai báo và khởi tạo trong controller, chọn số `Status` chưa dùng, thêm transition trong Animator, rồi cập nhật bảng trên.

## Đòn đánh và Animation Event

Animation gọi hàm trên controller **theo tên**, nên đổi tên các hàm này sẽ làm hỏng animation mà compiler không báo lỗi:

- `EnableHitBox()` / `DisableHitBox()`: bật/tắt vùng đánh trong lúc ra đòn.
- `Recover()`: kết thúc đòn, về Idle. State Attack của Monk không tự thoát, nên clip thiếu event này sẽ làm Monk bị kẹt.

## Input

Dùng `Input` cũ với `KeyCode`: A/D di chuyển, W nhảy, J/K/L đánh, O đòn trên không. Package Input System đã cài nhưng code chưa dùng; không chuyển sang nếu Trân chưa yêu cầu.

## Vấn đề đã biết

Tìm thấy khi đọc code và scene, chưa xác nhận bằng cách chạy game. Sửa xong mục nào thì xóa mục đó.

- `Water` đang `Untagged`, nhưng `HitBox.cs` tìm tag `Enemy`, nên đòn của Monk không trúng.
- `Monk` ở layer `Default`, nhưng `EnemySensor` quét layer `Player`, nên không thấy Monk.
- Clip `Water_takeHit` không có event `Recover`, nên Water có thể kẹt ở TakeHit khi Monk ngoài tầm đánh.
- `PlayerJump` không kiểm tra đòn đánh, nên bấm O khi đang nhảy thì đòn chỉ ra sau khi chạm đất.
- `Monk_AirAttack` chưa bật hitbox.

Chưa có: máu, sát thương, thắng thua, đòn của Water tác động lên Monk (`PlayerTakeHit` có nhưng chưa được gọi), combo, đỡ đòn, kẻ địch di chuyển.

## Khi sửa code

- Giữ thay đổi nhỏ, đúng phần được yêu cầu, và theo cách viết sẵn có. Không tự refactor phần khác.
- Mỗi class `MonoBehaviour` nằm trong file cùng tên.
- Đổi tên field `public` hoặc `[SerializeField]` sẽ làm mất giá trị đã đặt trong Inspector; dùng `[FormerlySerializedAs]` nếu cần đổi. Giá trị trong scene ghi đè mặc định trong code (ví dụ `jumpForce` là 17 trong scene, 10 trong code).
- Đọc input trong `Update()`, xử lý vật lý trong `FixedUpdate()`, dùng `linearVelocity` cho `Rigidbody2D`.
- Hạn chế sửa tay `.unity`, `.anim`, `.controller`. Nếu việc cần làm trong Editor (tag, layer, Animator, Inspector), ghi rõ từng bước cho Trân.
- Không nói tính năng đã chạy được nếu chưa chạy trong Unity; nói rõ Trân cần thử gì.

## Git

- Làm tính năng trên nhánh `feature/<tên>`. Kiểm tra nhánh mới nhất trước khi bắt đầu vì `main` có thể cũ hơn nhiều.
- Commit theo mẫu `feat(phạm vi): mô tả`, ví dụ `feat(water): add enemy hit reaction`.
- Luôn commit file `.meta` cùng asset, và di chuyển hoặc xóa chúng cùng nhau. Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`.
