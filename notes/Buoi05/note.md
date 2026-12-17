1. Trùng mã trả 400 hay 409? Chuyển trạng thái bị cấm thì trả gì? Hai trường hợp này có cùng bản chất không?
Trùng mã trả 409. Chuyển trạng thái bị cấm tôi cũng quyết định trả 409, có thể trả 422. Hai trường hợp này không cùng bản chất vì trùng mã đã có rằng buộc unique ở trường mã. Việc chuyển trạng thái bắt lỗi là do code.

2. Response có nên trả nguyên entity DB không, ví dụ có lộ IsDelete hay CreatedBy? Hậu quả nếu trả nguyên entity là gì?
Response không nên trả nguyên entity DB. Hậu quả là có thể để lộ thông tin nhạy cảm và cấu trúc nội bộ; ảnh hưởng hiệu năng do tải thừa dữ liệu; khi có thay đổi tên cột, api, tách bảng chuẩn hóa DB có thể làm ảnh hưởng đến client. IsDelete không nên để lộ vì đây là nghiệp vụ của backend, để lộ dễ gây nhầm lẫn cho UI. CreatedBy có thể lộ tùy nghiệp vụ, ở các màn cần thông tin thời gian tạo.

3. Quản lý xưởng A gọi GET dây chuyền của xưởng B thì trả 403 hay 404? Mỗi cách lộ thông tin gì?
Trả 404. Trong trường hợp trả 403 người dùng biết là Id dây chuyền đó có tồn tại, nhưng mình không đủ quyền để vào, lộ ID dây chuyền. Trả 404 thì có thể gây hiểu lầm với người dùng là không tồn tại dây chuyền này.

4. Hai quản lý cùng mở dây chuyền L1. Người thứ nhất chuyển sang Bảo trì, người thứ hai sửa tên rồi bấm lưu sau đó. Chuyện gì xảy ra với dữ liệu? API cần thêm gì để phát hiện tình huống này?
Dữ liệu dây chuyền L1 có thể sẽ ở trạng thái hoạt động với tên mới, dù người thứ nhất đã chuyển sang bảo trì. Cần có cơ chế cập nhất đúng những thay đổi từ API, như xác định thông tin nào của entity thay đổi thì chỉ update thông tin đó.