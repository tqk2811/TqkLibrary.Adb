# Backlog

### [Cao] `ProcessCommand.WithTimeout` không gán timeout

- Vấn đề: `this.Timeout = Timeout;` tự gán chính property (đúng ra là tham số `timeout`), nên gọi `WithTimeout(5000, true)` không có tác dụng: lệnh adb/ldconsole treo thì không bao giờ bị kill, `ThrowIfTimeout` cũng không bao giờ kích hoạt.
- Vị trí: `TqkLibrary.AdbDotNet/ProcessCommand.cs:77`.
- Vì sao nên làm: người dùng tin là đã có timeout nhưng thực tế treo vô hạn khi thiết bị/emulator đơ.
- Ngày ghi: 2026-11-30.

### [Vừa] `ProcessCommand.Execute` đồng bộ có thể deadlock và bỏ qua `Timeout`

- Vấn đề: đọc hết stdout rồi mới đọc stderr (tuần tự); process ghi nhiều ra stderr làm đầy pipe thì chặn, trong khi ta đang chờ stdout đóng, nên cả hai treo. Bản đồng bộ cũng không áp `Timeout`/`ThrowIfTimeout` như bản async.
- Vị trí: `TqkLibrary.AdbDotNet/ProcessCommand.cs:151-153`.
- Vì sao nên làm: hai bản `Execute`/`ExecuteAsync` hành xử khác nhau; đọc song song hai stream và áp timeout giống bản async.
- Ngày ghi: 2026-11-30.

### [Vừa] `PlanMode` gửi lệnh `settings`/`am` thẳng cho adb thay vì `adb shell`

- Vấn đề: dùng `BuildAdbDeviceCommand("settings put ...")` và `BuildAdbDeviceCommand("am broadcast ...")`, sinh ra `adb -s <id> settings ...` là lệnh adb không tồn tại; phải qua `adb.Shell.BuildShellCommand`. Kết quả không được kiểm nên lỗi bị nuốt.
- Vị trí: `TqkLibrary.AdbDotNet/AdbExtended.cs:178-179`, `TqkLibrary.AdbDotNet/AdbExtended.cs:190-191`.
- Vì sao nên làm: API không làm gì cả mà không báo lỗi.
- Ngày ghi: 2026-11-30.

### [Vừa] `GetScreenResolution` dùng lệnh `Find` của Windows trong shell Android

- Vấn đề: lệnh `shell dumpsys display | Find "mCurrentDisplayRect"` được chạy trên thiết bị (pipe nằm trong chuỗi gửi cho `adb shell`), mà Android không có `Find` (là `grep`). Ngoài ra `Substring(IndexOf("- ") + 2)` với `IndexOf` = -1 sẽ cắt sai thay vì báo lỗi.
- Vị trí: `TqkLibrary.AdbDotNet/AdbExtended.cs:127`, `:133`, `:153`, `:159`.
- Vì sao nên làm: hàm phụ thuộc vào việc may mắn; nên đọc toàn bộ output và lọc bằng regex phía C#.
- Ngày ghi: 2026-11-30.

### [Vừa] `LdPlayer.Locatte` định dạng số theo culture hiện tại

- Vấn đề: `$"--LLI {lng},{lat}"` dùng culture của thread; máy đặt vi-VN/de-DE in `105,85` nên tham số thành `105,85,21,02`, ldconsole hiểu sai toạ độ.
- Vị trí: `TqkLibrary.AdbDotNet/LdPlayers/LdPlayer.cs:188`.
- Vì sao nên làm: dùng `CultureInfo.InvariantCulture`. Đồng thời tên hàm sai chính tả (`Locatte`).
- Ngày ghi: 2026-11-30.

### [Thấp] `ContinueWith(x => x.Result...)` bọc lỗi thành `AggregateException`

- Vấn đề: các hàm async của `LdPlayer` nối bằng `ContinueWith` và đọc `x.Result`; lệnh lỗi/huỷ thì người gọi nhận `AggregateException` thay vì exception gốc (`OperationCanceledException`...), và continuation chạy trên `TaskScheduler.Current`.
- Vị trí: `TqkLibrary.AdbDotNet/LdPlayers/LdPlayer.cs:54`, `:61`, `:67`, `:179`.
- Vì sao nên làm: đổi sang `async/await` để giữ nguyên kiểu exception.
- Ngày ghi: 2026-11-30.

### [Thấp] Project `TqkLibrary.AdbSocket` là khung rỗng

- Vấn đề: `Adb.Command` chỉ có `switch` với các nhánh trống, luôn trả `string.Empty`; `BuildPackage` trả `null`, `SendPacket` rỗng.
- Vị trí: `TqkLibrary.AdbSocket/Adb.cs:48-177`, `TqkLibrary.AdbSocket/Adb.cs:180-188`.
- Vì sao nên làm: hoặc hoàn thiện, hoặc gỡ khỏi solution để khỏi bị đóng gói/nhầm là dùng được.
- Ngày ghi: 2026-11-30.

### [Thấp] Chưa có project test

- Vấn đề: chỉ có `TestConsole` chạy tay; phần thuần C# như parse `adb devices`, `LdList2`, `AdbCharEscape`/`WindowCharEscape`, `ProcessCommand` (timeout, huỷ) chưa có unit test. Lỗi `WithTimeout` ở trên lẽ ra test đã bắt được.
- Vị trí: `TqkLibrary.AdbDotNet/ProcessCommand.cs`, `TqkLibrary.AdbDotNet/Extensions.cs`, `TqkLibrary.AdbDotNet/LdPlayers/LdList2.cs`.
- Vì sao nên làm: chặn hồi quy cho các hàm dựng/parse lệnh.
- Ngày ghi: 2026-11-30.
