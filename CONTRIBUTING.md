# Đóng góp

Tác giả và reviewer đọc [luật RiseOn](https://github.com/riseongamestudio/upm/blob/488ba4893c491155872b2a3ee2f4405733b910fa/CONTRIBUTING.md), kiểm sandbox và ghi thay đổi trong CHANGELOG trước khi phát hành.


Người bảo trì đọc [quy trình generator](Generator~/README.md), giữ DLL khớp nguồn, và chạy các test dưới `Tests/` trong sandbox có Odin với package này trong `testables` của manifest. Reviewer kiểm Editor, Android, iOS bằng `sandbox check`, rồi kiểm profile không Odin chỉ báo lỗi Requirements.

Người bảo trì dùng Core local theo `package.json`. Người phát hành thay dependency local bằng version Core đã phát hành, cập nhật liên kết tài liệu theo tag thật và kiểm lại `python tools/riseon.py check --root . --worktree --all --network` trước khi tạo tag.