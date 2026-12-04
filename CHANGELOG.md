# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.remoteconfig` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

### Sửa lỗi

- Game nhận failure khi giá trị launch sai kiểu; gate chờ retry hoặc Continue. Batch live sai giữ các giá trị trước đó và log lỗi. Dev sửa default sai kiểu thay vì nhận giá trị thay thế; game chủ động Continue mới dùng default cho remote sai.
- Dev Pull được validate toàn bộ batch trước khi ghi asset; xung đột NUMBER phân số với Int được báo trong cửa sổ. Pull hợp lệ giữ ID/Live, hỗ trợ Undo và chờ dev Apply keys trên trang settings.
- Dev import/merge settings hoặc xóa keys không làm pack tự sinh file hay cấp ID. Dev xem cảnh báo trên trang và bấm Apply; build chặn keys lệch.

### Thay đổi phá API — 5.0.0

- Dev cài `com.riseon.remoteconfig` từ repo RemoteConfig và gỡ dependency `com.riseon.firebase.remoteconfig`; đổi `using RiseOn.Firebase.RemoteConfig` thành `using RiseOn.RemoteConfig`, đổi tham chiếu assembly bằng tên tương ứng (kể cả `.Editor`); tham chiếu bằng GUID giữ nguyên. `RemoteKeys`, `RemoteKey`, `RemoteValue<T>`, `RemoteConfigInit` và tên các kiểu khác giữ nguyên.
- Dev mở **Project Settings > RiseOn > Remote Config** hoặc menu **RiseOn > Remote Config**; Firebase giữ cài đặt app, App Check và truy cập console dùng chung.
- Dev giữ asset settings cùng `.meta`: GUID script và tên resource không đổi. Dev cập nhật chuỗi kiểu có assembly/namespace cũ trong asset, prefab, scene hoặc cấu hình `SerializeReference` sang `RiseOn.RemoteConfig`; pack không cung cấp shim hay MovedFrom.
- Dev dùng Firebase Core local trong đợt phát triển này; người phát hành đổi dependency `file:` sang Core 4.0.0 đã phát hành. Người bảo trì dựng generator bằng SDK 8.0.408, lock NuGet và kiểm DLL khớp nguồn trên CI.

## [4.0.2] - 2026-12-04

### Bảo trì

- Người bảo trì đọc helper Revert, kiểm key, so sánh và parse String/Json ngay trong hàm sử dụng; Revert vẫn khôi phục bản deserialize độc lập từ snapshot.
- Người bảo trì dùng thân block cho `TopLevel`/`GroupParameters` và PascalCase cho local const `Message`/`Least`; giá trị, schema và hành vi đồng bộ giữ nguyên.
- Dev nâng dependency tối thiểu `com.riseon.utils` lên 4.0.1 để dùng cùng API công cụ Editor hiện tại; code gọi Remote Config không cần đổi.

## [4.0.1] - 2026-12-03

### Sửa lỗi

- Dev dùng **Revert** nhiều lần luôn khôi phục snapshot đã áp dụng, kể cả sau khi sửa từng field trong parameter. Revert giữ ID, kiểu, giá trị mặc định, mô tả, nhóm và Live; Undo/Redo vẫn hoạt động.

## [4.0.0] - 2026-12-03

### Đồng bộ chung

- Người dùng mở tài liệu package anh em qua liên kết GitHub đầy đủ khi đọc README trong tarball cài độc lập.

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Đổi

- Dev dùng Firebase Core và Utils từ 3.0.0; nâng dependency tối thiểu trước khi
  dùng các công cụ Editor của package.
- Dev preview caller renames rồi chọn Refactor riêng trước Apply; Apply, Pull và
  import chỉ ghi file key, không tự sửa script. Dev cần sửa caller còn lại trước compile.

### Sửa

- REST nhận và giải nén gzip/deflate; GET thiếu ETag hoặc PUT không có ETag hợp lệ
  dừng thao tác. Xung đột 409/412 yêu cầu dev Refresh, không dùng `If-Match: *`.
- Snapshot Pull/Push gắn project, hướng, revision local và cách truy cập; Refresh
  bắt đầu hoặc lỗi xóa dữ liệu cũ, thay đổi context chặn thao tác đang chờ.
- Cập nhật key trong cùng group giữ description và metadata khác; di chuyển/xóa
  key giữ metadata nhóm trong suốt batch Push, rồi dọn nhóm còn rỗng sau batch.
- Dev bấm Edit ở lỗi đầu trang để tới Key/Default; Alt+click Parameters và dòng
  tham số truyền trạng thái xuống con. Xóa key có usage cần xác nhận danh sách nơi dùng,
  kể cả scene đang sửa, scene chưa lưu và Prefab Stage; dev không cần lưu trước khi kiểm.
- Editor dùng `nameof` cho field serialize, giữ tên field và GUID. XML giữ trọn câu;
  helper một caller là static local function cuối caller.
- Source `.cs` của package giữ BOM, CRLF và không newline cuối trong Git/archive;
  `.gitattributes` ngăn Git đổi bytes khi dev add file.

## [3.0.0] - 2026-11-28

### Thêm

- WebGL và bản build desktop: `RemoteConfigInit` hoàn thành ngay, mọi giá trị giữ mặc
  định trong app, `PopResultAsync()` trả `RemoteConfigInitUnsupported`.

### Đổi

- `RemoteConfigInitFailed.Reason` (kiểu `FetchFailureReason` của SDK) thay bằng
  `RemoteConfigInitFailed.Throttled`: code game xử lý lỗi fetch không phải dùng kiểu của
  SDK, nên compile được cả trên WebGL. Lý do SDK ghi vẫn có trong log lỗi.
- Phụ thuộc `com.riseon.firebase` 2.0.0.

## [2.0.1] - 2026-11-26

### Đổi

- Mục Parameters: mỗi tham số là một dòng, key ở cột nhãn, kiểu ở cột giá trị; mũi tên đầu dòng mở ra giá trị mặc định, Live, mô tả và nhóm, mỗi
  thứ một dòng thẳng cột giá trị của trang. Dữ liệu trong asset giữ nguyên.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.firebase` 1.0.3,
  `com.riseon.utils` 2.0.0.

## [2.0.0] - 2026-11-20

### Đổi

- `RemoteKeyExt` đổi tên thành `RemoteKeyUtils`, theo luật đặt tên lớp extension của các
  pack RiseOn. Gọi kiểu extension (`key.Get<int>()`) không phải sửa; code gọi
  `RemoteKeyExt.Get<T>(key)` thì đổi tên lớp.
- Cần Unity 6000.3, bản đang dùng để phát triển, thay cho 6000.0 chưa từng được thử:
  `package.json` ghi `unity`, nên Package Manager không cài pack vào project Unity cũ
  hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.firebase` 1.0.2,
  `com.riseon.utils` 1.0.18.

## [1.0.1] - 2026-11-20

### Sửa

- Project chưa có Odin Inspector: mọi assembly của pack dùng Odin được bỏ qua, và chỉ còn một lỗi
  nói pack cần Odin; trước đó project báo thêm hàng loạt lỗi compile khó hiểu.

## [1.0.0] - 2026-11-20

Bản đầu tiên.