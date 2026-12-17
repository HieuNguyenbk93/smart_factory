1. Trùng mã trả 400 hay 409? Chuyển trạng thái bị cấm thì trả gì? Hai trường hợp này có cùng bản chất không?
Trùng mã trả 409. Chuyển trạng thái bị cấm tôi cũng quyết định trả 409, có thể trả 422. Hai trường hợp này không cùng bản chất vì trùng mã là do dữ liệu người dùng gửi lên bị sai, request sai bảo vệ bằng cách đã có rằng buộc unique ở trường mã. Việc chuyển trạng thái là 1 request đúng nhưng bị bắt lỗi là do nghiệp, bảo vệ bằng code.

2. Response có nên trả nguyên entity DB không, ví dụ có lộ IsDelete hay CreatedBy? Hậu quả nếu trả nguyên entity là gì?
Response không nên trả nguyên entity DB. Hậu quả là có thể để lộ thông tin nhạy cảm và cấu trúc nội bộ; ảnh hưởng hiệu năng do tải thừa dữ liệu; khi có thay đổi tên cột, api, tách bảng chuẩn hóa DB có thể làm ảnh hưởng đến client. IsDelete không nên để lộ vì đây là nghiệp vụ của backend, để lộ dễ gây nhầm lẫn cho UI. CreatedBy có thể lộ tùy nghiệp vụ, ở các màn cần thông tin thời gian tạo.

3. Quản lý xưởng A gọi GET dây chuyền của xưởng B thì trả 403 hay 404? Mỗi cách lộ thông tin gì?
Trả 404. Trong trường hợp trả 403 người dùng biết là Id dây chuyền đó có tồn tại, nhưng mình không đủ quyền để vào, vì là Id tự tăng nên dễ lộ Id dây chuyền. Trả 404 thì có thể gây hiểu lầm với người dùng là không tồn tại dây chuyền này.

4. Hai quản lý cùng mở dây chuyền L1. Người thứ nhất chuyển sang Bảo trì, người thứ hai sửa tên rồi bấm lưu sau đó. Chuyện gì xảy ra với dữ liệu? API cần thêm gì để phát hiện tình huống này?
Dữ liệu dây chuyền L1 bị thay đổi theo cả 2 cập nhật của 2 người. API cần có cơ chế so sánh dữ liệu ở thời điểm trước cập nhật và dữ liệu chuẩn bị cập nhật, để đưa cảnh báo cho người thứ hai biết là dữ liệu người này đang sửa đã có thay đổi cần làm mới để lấy dữ liệu mới. Server cần trả mã 412 Precondition Failed hoặc 409 cho người thứ 2