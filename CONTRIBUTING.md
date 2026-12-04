# Đóng góp

Tác giả và reviewer đọc [luật RiseOn](https://github.com/riseongamestudio/upm/blob/23331a25c3b0c53d18e77dc08681434698627a0d/CONTRIBUTING.md), kiểm sandbox và ghi thay đổi trong CHANGELOG trước khi phát hành.


Người bảo trì đọc [quy trình generator](Generator~/README.md), giữ DLL khớp nguồn, và chạy các test dưới `Tests/` trong sandbox có Odin với package này trong `testables` của manifest. Reviewer kiểm Editor, Android, iOS bằng `sandbox check`, rồi kiểm profile không Odin chỉ báo lỗi Requirements.

Người bảo trì dùng Core 4.0.1 từ registry theo `package.json` và kiểm `python tools/riseon.py check --root . --worktree --all --network` trước khi tạo tag.