# Backlog

### [Thấp] `LdPlayer.Locatte` sai chính tả tên hàm

- Vấn đề: tên hàm sai chính tả (`Locatte`). Phần culture đã sửa (dùng `FormattableString.Invariant`). Đổi tên là đổi API công khai: nên thêm `Locate` và đánh `[Obsolete]` cho `Locatte`.
- Vị trí: `TqkLibrary.AdbDotNet/LdPlayers/LdPlayer.cs:188`.
- Vì sao nên làm: tên đúng dễ tìm; cần user quyết vì đụng API công khai.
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

### [Vừa] `Adb.Devices` ném lỗi khi có thiết bị ở trạng thái lạ

- Vấn đề: `AdbDevice` dùng `Enum.Parse` với `DeviceState` (chỉ có Device/Offline/Recovery/Authorizing/Unauthorized); adb còn trả `no permissions`, `sideload`, `bootloader`, `host`, `connecting`, `unknown`... nên một thiết bị lạ làm cả `Devices()`/`DevicesAsync()` ném exception. Ngoài ra tách dòng chỉ theo `"
"`, dòng không có tab sẽ `IndexOutOfRange`.
- Vị trí: `TqkLibrary.AdbDotNet/Classes/AdbDevice.cs:22-27`, `TqkLibrary.AdbDotNet/Adb.cs:74-89`.
- Vì sao nên làm: cần quyết định API (thêm `DeviceState.Unknown` hay bỏ qua dòng lạ); đề xuất thêm `Unknown` và giữ chuỗi gốc.
- Ngày ghi: 2026-12-06.

### [Thấp] `LdList2.GetAdbDeviceIdAsync` so khớp cổng bằng `EndsWith`

- Vấn đề: `DeviceId.EndsWith("5554")` cũng khớp `127.0.0.1:15554`, có thể trả nhầm thiết bị của instance khác.
- Vị trí: `TqkLibrary.AdbDotNet/LdPlayers/LdList2.cs:81-90`.
- Vì sao nên làm: so khớp đúng `emulator-<port>` hoặc `:<port>`.
- Ngày ghi: 2026-12-06.
