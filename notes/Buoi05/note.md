1. Trùng mã trả 400 hay 409? Chuyển trạng thái bị cấm thì trả gì? Hai trường hợp này có cùng bản chất không?
Trùng mã trả 409. Chuyển trạng thái bị cấm tôi cũng quyết định trả 409, có thể trả 422 (sử dụng khi muốn chuyển sang số type nào đó mà hiện đang chưa quy định). Hai trường hợp là cùng bản chất, request hợp lệ nhưng xung đột về dữ liệu, khi trạng thái dữ liệu thay đổi thì request sẽ thực hiện được. Đấy là đúng kịch bản và bản chất nếu BE thrown lỗi luôn ở response. Nhưng tôi đã sử dụng envelope để làm chuẩn chung. Thì request mà FE nhận được sẽ là 200 với success = false cùng với mã lỗi

2. Response có nên trả nguyên entity DB không, ví dụ có lộ IsDelete hay CreatedBy? Hậu quả nếu trả nguyên entity là gì?
Response không nên trả nguyên entity DB. Hậu quả là có thể để lộ thông tin nhạy cảm và cấu trúc nội bộ; ảnh hưởng hiệu năng do tải thừa dữ liệu; khi có thay đổi tên cột, api, tách bảng chuẩn hóa DB có thể làm ảnh hưởng đến client. IsDelete không nên để lộ vì đây là nghiệp vụ của backend, để lộ dễ gây nhầm lẫn cho UI. CreatedBy có thể lộ tùy nghiệp vụ, ở các màn cần thông tin thời gian tạo.

3. Quản lý xưởng A gọi GET dây chuyền của xưởng B thì trả 403 hay 404? Mỗi cách lộ thông tin gì?
Trả 404. Trong trường hợp trả 403 người dùng biết là Id dây chuyền đó có tồn tại, nhưng mình không đủ quyền để vào, vì là Id tự tăng nên dễ lộ Id dây chuyền. Trả 404 thì có thể gây hiểu lầm với người dùng là không tồn tại dây chuyền này. Đấy là đúng kịch bản và bản chất nếu BE thrown lỗi luôn ở response. Nhưng tôi đã sử dụng envelope để làm chuẩn chung. Thì request mà FE nhận được sẽ là 200 với success = false cùng với mã lỗi

4. Hai quản lý cùng mở dây chuyền L1. Người thứ nhất chuyển sang Bảo trì, người thứ hai sửa tên rồi bấm lưu sau đó. Chuyện gì xảy ra với dữ liệu? API cần thêm gì để phát hiện tình huống này?
Dữ liệu dây chuyền L1 bị thay đổi theo cả 2 cập nhật của 2 người. API cần có cơ chế so sánh dữ liệu ở thời điểm trước cập nhật và dữ liệu chuẩn bị cập nhật, để đưa cảnh báo cho người thứ hai biết là dữ liệu người này đang sửa đã có thay đổi cần làm mới để lấy dữ liệu mới. Server cần trả mã 412 Precondition Failed hoặc 409 cho người thứ 2.
> Cơ chế phát hiện: dùng optimistic concurrency.
> 1. Thêm cột RowVersion NOT NULL vào Lines
> 2. Request GET để kiểm tra trước khi update thì trả về "<rowversion>" tương ứng
> 3. Request PATCH để cập nhật thì gửi lại giá trị thay đổi kèm cả "<rowversion>".
> 4. Server chạy UPDATE với điều kiện Id=@id AND RowVersion=@v. Nếu không có dòng tương ứng với điều kiện để update, nghĩa là đã có người sửa trước, cần xử lý trong try catch luôn không được để thrown lỗi 412 cho FE. BE xử lý trả ra mã lỗi tương ứng và HTTP code 200
>
> FE phát hiện qua mã code trong response, success = false 

5. Hai người cùng thêm chi tiết quy trình với OrderInLine = 3 vào cùng một quy trình, gần như cùng lúc. Bên nào nhận lỗi, mã HTTP gì, cơ chế nào bắt được lỗi? RowVersion có giúp gì trong trường hợp này không, và vì sao?
Bên nhận lỗi sẽ là bên có request đến sau. Sau khi db đã thực hiện thêm chi tiết quy trình với OrderInLine = 3 vào db trước. Mã nhận là 409, filter unique của db bảo vệ việc này. Trong trường hợp này RowVersion không giúp gì cả vì đây là request POST, rowversion có tác dụng trong request PATCH. Đấy là đúng kịch bản và bản chất nếu BE thrown lỗi luôn ở response. Nhưng tôi đã sử dụng envelope để làm chuẩn chung. Thì request mà FE nhận được sẽ là 200 với success = false cùng với mã lỗi.