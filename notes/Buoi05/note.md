1. Trùng mã trả 400 hay 409? Chuyển trạng thái bị cấm thì trả gì? Hai trường hợp này có cùng bản chất không?
Trùng mã trả 409. Chuyển trạng thái bị cấm tôi cũng quyết định trả 409, có thể trả 422 (sử dụng khi muốn chuyển sang số type nào đó mà hiện đang chưa quy định). Hai trường hợp là cùng bản chất, request hợp lệ nhưng xung đột về dữ liệu, khi trạng thái dữ liệu thay đổi thì request sẽ thực hiện được.

2. Response có nên trả nguyên entity DB không, ví dụ có lộ IsDelete hay CreatedBy? Hậu quả nếu trả nguyên entity là gì?
Response không nên trả nguyên entity DB. Hậu quả là có thể để lộ thông tin nhạy cảm và cấu trúc nội bộ; ảnh hưởng hiệu năng do tải thừa dữ liệu; khi có thay đổi tên cột, api, tách bảng chuẩn hóa DB có thể làm ảnh hưởng đến client. IsDelete không nên để lộ vì đây là nghiệp vụ của backend, để lộ dễ gây nhầm lẫn cho UI. CreatedBy có thể lộ tùy nghiệp vụ, ở các màn cần thông tin thời gian tạo.

3. Quản lý xưởng A gọi GET dây chuyền của xưởng B thì trả 403 hay 404? Mỗi cách lộ thông tin gì?
Mỗi cách lộ thông tin:
- Trả 403: người dùng biết Id dây chuyền đó có tồn tại nhưng mình không đủ quyền truy cập. Vì Id tự tăng nên có thể dò dải Id để biết số lượng dây chuyền của các xưởng khác.
- Trả 404: không lộ sự tồn tại của dữ liệu, nhưng có thể gây hiểu lầm cho người dùng là dây chuyền không tồn tại (hoặc đã bị xóa).

Tôi chọn trả 403 (`..._FORBIDDEN`). Lý do:
- Hệ thống dùng nội bộ trong công ty, mọi người gọi API đều là nhân viên đã đăng nhập và đã được phân quyền theo nhà máy, xưởng. Việc biết một Id dây chuyền có tồn tại không lộ nội dung dữ liệu (tên, mã, quy trình), chỉ lộ thông tin rất ít giá trị.
- 403 cho người dùng và FE thông báo đúng bản chất: dữ liệu có nhưng nằm ngoài phạm vi quản lý, cần liên hệ người quản lý cấp trên hoặc Admin, thay vì nghĩ dữ liệu đã bị xóa.
- Tách riêng 403 và 404 giúp log, giám sát phân biệt được lỗi phân quyền với lỗi dữ liệu không tồn tại, dễ phát hiện khi có người cố truy cập ngoài phạm vi (số lượng `..._FORBIDDEN` tăng bất thường).
- Đánh đổi chấp nhận: lộ sự tồn tại của Id. Nếu sau này mở API ra ngoài công ty (đối tác, khách hàng) thì cần xem lại và chuyển sang 404.

4. Hai quản lý cùng mở dây chuyền L1. Người thứ nhất chuyển sang Bảo trì, người thứ hai sửa tên rồi bấm lưu sau đó. Chuyện gì xảy ra với dữ liệu? API cần thêm gì để phát hiện tình huống này?
Dữ liệu dây chuyền L1 bị thay đổi theo cả 2 cập nhật của 2 người. API cần có cơ chế so sánh dữ liệu ở thời điểm trước cập nhật và dữ liệu chuẩn bị cập nhật, để đưa cảnh báo cho người thứ hai biết là dữ liệu người này đang sửa đã có thay đổi cần làm mới để lấy dữ liệu mới. Server cần trả mã 412 Precondition Failed cho người thứ 2.
> Cơ chế phát hiện: dùng optimistic concurrency.
> 1. Thêm cột RowVersion NOT NULL vào Lines
> 2. Request GET để kiểm tra trước khi update thì trả về "<rowversion>" tương ứng
> 3. Request PATCH để cập nhật thì gửi lại giá trị thay đổi kèm cả "<rowversion>".
> 4. Server chạy UPDATE với điều kiện Id=@id AND RowVersion=@v. Nếu không có dòng tương ứng với điều kiện để update, nghĩa là đã có người sửa trước, BE throw `BusinessException` với mã `LINE_PRECONDITION_FAILED`, exception handler trả HTTP 412 kèm envelope `success = false`.
>
> FE phát hiện qua `success = false` và `code = LINE_PRECONDITION_FAILED` trong envelope (interceptor không throw theo status), thông báo cho người dùng và tải lại dữ liệu mới nhất

5. Hai người cùng thêm chi tiết quy trình với OrderInLine = 3 vào cùng một quy trình, gần như cùng lúc. Bên nào nhận lỗi, mã HTTP gì, cơ chế nào bắt được lỗi? RowVersion có giúp gì trong trường hợp này không, và vì sao?
Bên nhận lỗi sẽ là bên có request đến sau. Sau khi db đã thực hiện thêm chi tiết quy trình với OrderInLine = 3 vào db trước. Mã nhận là HTTP 409 với mã nghiệp vụ `WORKFLOWDETAILS_ORDER_EXISTS`. Unique index (WorkflowId, OrderInLine) của db bảo vệ việc này, BE bắt lỗi trùng unique index (SQL Server 2601/2627) để trả đúng mã thay vì lỗi 500 chung chung. Trong trường hợp này RowVersion không giúp gì cả vì đây là request POST, rowversion có tác dụng trong request PATCH.