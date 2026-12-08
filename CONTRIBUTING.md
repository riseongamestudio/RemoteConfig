# Đóng góp

Tác giả và reviewer đọc [luật RiseOn](https://github.com/riseongamestudio/upm/blob/ef3d591f077bd551245b05a5280f68e181bde0c5/CONTRIBUTING.md), kiểm sandbox và ghi thay đổi trong CHANGELOG trước khi phát hành.


Người bảo trì đọc [quy trình generator](Generator~/README.md), giữ DLL khớp nguồn, và chạy các test dưới `Tests/` trong sandbox có Odin với package này trong `testables` của manifest. Reviewer kiểm Editor, Android, iOS bằng `sandbox check`, rồi kiểm profile không Odin chỉ báo lỗi Requirements.

Người bảo trì kiểm cùng Firebase Core 5.0.0 theo `package.json`; trong sandbox của đợt này, trỏ `com.riseon.firebase` bằng `file:` tới bản Core cùng đợt. Người phát hành chờ Firebase 5.0.0 được served trên registry trước khi phát hành RemoteConfig, rồi kiểm `python tools/riseon.py check --root . --worktree --all --network` trước khi tạo tag.