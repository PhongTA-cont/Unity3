# Unity Traffic Vehicle Pool

Project Unity mô phỏng luồng xe chạy theo spline với cơ chế object pooling để tái sử dụng xe thay vì tạo mới liên tục.

## Mô tả

Hệ thống hiện tại quản lý nhiều loại xe bằng `type` và `subType`. Mỗi cấu hình xe có prefab, số lượng khởi tạo trong pool, tốc độ di chuyển và trọng số spawn riêng.

`TrafficManager` chịu trách nhiệm chọn xe để spawn theo khoảng random `type/subType`. Nếu random ra cặp xe không tồn tại hoặc pool của xe đó đã hết, hệ thống sẽ fallback theo thứ tự:

1. Spawn xe khác cùng `type`.
2. Nếu cùng `type` cũng không còn xe, spawn bất kỳ xe nào còn rảnh trong pool.
3. Nếu toàn bộ pool đều hết xe, lượt spawn đó sẽ được bỏ qua và ghi warning.

## Thành phần chính

- `VehiclePool`: tạo và quản lý pool xe theo key `type_subType`.
- `TrafficManager`: random xe, xử lý fallback và khởi chạy xe trên spline.
- `PooledSplineCar`: điều khiển xe di chuyển theo spline và tự trả về pool khi tới điểm despawn.
- `PoolStatusUI`: hiển thị số xe đang rảnh và đang chạy trong từng pool.

## Mục tiêu

Project tập trung vào việc tạo một hệ thống traffic đơn giản, dễ mở rộng, có thể thêm nhiều loại xe mới bằng cách cấu hình prefab, `type`, `subType`, speed và weight trong Inspector.
