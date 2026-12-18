# Quyết định

## Quyết định 1
- Bối cảnh: Dùng Id tự tăng hay Mã làm PK (int, bigint hay GUID)
- Lựa chọn: Id tự tăng kiểu int, bigint
- Phương án bị loại: Mã làm PK hoặc GUID
- Lý do: số lượng các trạm, dây chuyền, xưởng, nhà máy trong 1 công ty thường không lớn kiểu int và bigint là đủ để lưu trữ không cần đến kiểu GUID. Mã thường là do người dùng đặt để dẽ gợi nhớ và gọi tên, trong thực tế cũng sẽ xảy ra trường hợp đổi mã, nên hệ thống cần có mã định danh riêng để làm PK, không thể sửa PK khi mã thay đổi. Items sử dụng bigint để dự phòng mã sản phẩm, bán thành phẩm, linh kiện lớn hơn so với các bảng khác.

## Quyết định 2
- Bối cảnh: Xóa mềm hay xóa cứng
- Lựa chọn: xóa mềm
- Phương án bị loại: xóa cứng
- Lý do: có thể tra cứu lại được sản phẩm lỗi đã tạo theo quy trình nào, trạm nào dù đã xóa quy trình, trạm đi. Với mã trùng nhưng bản ghi đã xóa, cũng không cho tạo bản ghi trùng mã nên chỉ cần dùng unique index là đủ. Dùng filter index với yêu cầu 1 Line chỉ có 1 Workflows đang sử dụng, tạo filter index trên LineId trong bảng Workflows, với IsDelete = 0 và Status = 1

## Quyết định 3
- Bối cảnh: Chuyển dây chuyền/trạm sang cha khác thì tạo mới thay vì sửa.
- Lựa chọn: tạo mới
- Phương án bị loại: sửa
- Lý do: giữ nguyên log hoạt động cũ

## Quyết định 4
- Bối cảnh: Bảng phân công công việc trong các trạm
- Lựa chọn: chưa làm giai đoạn này
- Phương án bị loại: làm luôn giai đoạn này
- Lý do việc này liên quan đến phân ca, công làm việc nên sẽ thực hiện khi làm đến giai đoạn này

## Quyết định 5
- Bối cảnh: bắt lỗi khi trùng tên
- Lựa chọn: BE cần bắt được lỗi trùng tên trả về từ Db
- Phướng án bị loại: cho vào thrown lỗi chung chung
- Lý do gây khó hiểu cho người dùng, không tạo mới được nhưng không biết tại sao lý do đơn giản là trùng mã đã có. Lỗi sql server là 2601 khi trùng unique index, 2627 khi trùng PK hoặc unique constraint. Nên bắt cả 2 trường hợp này để trả lỗi rõ ràng đến người dùng. Không trả lỗi http status 400, trả lỗi 409

## Quyết định 6
- Bối cảnh: đầu vào đầu ra trạm có quy định bắt buộc là vật phẩm không
- Lựa chọn: không bắt buộc
- Phương án bị loại: bắt buộc
- Lý do trên dây chuyền có thể phải sau nhiều trạm mới ra 1 vật phẩm cần quản lý, sau 1 trạm cũng có thể cho ra nhiều item, nên không quản lý Item in, item out ở trong bảng WorkflowDetails. Đây thuộc phạm vi ở phần lệnh sản xuất chưa làm ở hiện tại

## Quyết định 7
- Bối cảnh: đưa quy trình vào luôn trong tháng này
- Lựa chọn: đưa luôn
- Phương án bị loại: không đưa
- Lý do: Quy trình cần đi cùng với dây chuyền thì mới rõ ý nghĩa của các trạm. Chưa đi vào sâu thiết lập đầu vào đầu ra của từng chi tiết quy trình vì nó ở bước sau

## Quyết định 8
- Bối cảnh: bảng User ban đầu thiết kế chỉ có trường AreaId
- Lựa chọn: thêm SiteId
- Phương án bị loại: giữ nguyên thiết kế chỉ có trường AreaId
- Lý do: user có cả quản lý nhà máy, đưa thêm SiteId vào để đảm bảo quản lý nhà máy có thông tin để lưu. Code cần chặn việc AreaId không nằm trong SiteId. Không có admin quản lý nhiều nhà máy, đó là Admin hệ thống.

## Quyết định 9
- Bối cảnh: Thứ tự của chi tiết trong quy trình có trùng nhau được không
- Lựa chọn: không có chi tiết quy trình trùng thứ tự
- Phương án bị loại: cho phép quy trình chi tiết cùng thứ tự trong 1 quy trình
- Lý do: trên dây chuyền mọi trạm đều phải đặt theo thứ tự. Việc cùng thứ tự sẽ không phân biệt được công việc làm trước làm sau. Chặn không được trùng bằng cách dùng unique index của WorkflowId và OrderInLine ở db. BE cũng cần bắt được lỗi này để không báo lỗi chung chung giống với lỗi trùng mã khi có race condition

## Quyết định 10
- Bối cảnh: có cho xóa hoặc khóa quy trình khi dây chuyền đang hoạt động không
- Lựa chọn: không cho
- Phương án bị loại: có cho phép xóa
- Lý do: không cho phép xóa để để bảo dây chuyền đang hoạt động luôn phải có quy trình. Code cần đảm bảo việc này. Đảm bảo khi dây chuyền hoạt động thì chỉ có 1 quy trình đang hoạt động. Vậy khi muốn thay đổi quy trình cho dây chuyền, cần chuyển dây truyền về trạng thái bảo dưỡng rồi mới thiết lập quy trình.

## Quyết định 11
- Bối cảnh: 2 người cùng cập nhật thông tin dây chuyền, 1 người chuyển trạng thái, 1 người đổi tên
- Lựa chọn: chặn không cho cập nhật sau được thực hiện
- Phương án bị loại: cho cập nhật đồng thời cả 2
- Lý do: việc cập nhật phải chắc chắn trạng thái của dữ liệu hiện tại, nếu dữ liệu đã thay đổi cần cảnh báo đến người dùng để người dùng ra quyết định và chịu trách nhiệm với hành động của mình. Cơ chế bảo vệ là sử dụng optimistic concurrency thêm cột RowVersion vào các bảng dây chuyền do dây chuyền có nhiều actor được sửa, và việc sửa dây chuyền ảnh hưởng lớn đến hoạt động. Các resource xưởng, nhà máy sẽ ít có biến đổi, ít người sửa nên không cần sử dụng RowVersion. Việc sửa quy trình thì chỉ làm khi dây chuyền đang khởi tạo và bảo trì nên không cần bắt ngặt ở nhiều người cùng cập nhật. Bản thân nghiệp vụ nhà máy cũng ít khi có cập nhật đồng thời, thường là phải chuẩn bị đầy đủ quy trình rồi mới bắt đầu sản xuất, khi sửa thì dừng sản xuất.

## Quyết định 12
- Bối cảnh: lỗi nghiệp vụ (trùng mã, không tìm thấy, ngoài phạm vi, chuyển trạng thái không hợp lệ, dữ liệu đã bị sửa) trả về FE như thế nào. Bản đầu trả 400/403/404/409/412, sau đó có giai đoạn đổi mọi lỗi nghiệp vụ sang HTTP 200 với `success = false`.
- Lựa chọn: dùng envelope chung cho mọi response và HTTP status đúng ngữ nghĩa (400/403/404/409/412 cho lỗi nghiệp vụ, 500/503 cho lỗi hệ thống). BE throw `BusinessException(code, status, message)`, exception handler toàn cục chuyển thành envelope kèm status. FE dùng một interceptor không throw theo status, chuẩn hóa mọi kết quả về envelope và chỉ kiểm tra `success`, `code`.
- Phương án bị loại:
  - Mọi lỗi nghiệp vụ trả HTTP 200 với `success = false`.
  - Problem Details (RFC 9457): các trường `type`, `instance` không cần thiết trong bài toán này, và cấu trúc response thành công khác cấu trúc lỗi.
- Lý do: mục tiêu ban đầu khi trả 200 là FE không phải xử lý lỗi nghiệp vụ trong try catch. Mục tiêu này đạt được bằng interceptor ở FE mà không phải hy sinh ngữ nghĩa HTTP. Phương án trả 200 bị loại vì các hệ quả:
  - (a) Log, giám sát đếm tỷ lệ lỗi theo status code sẽ chỉ thấy lỗi hệ thống. Dashboard báo bình thường trong khi người dùng liên tục gặp lỗi; một người dò Id hàng loạt nhận `..._FORBIDDEN`, `..._NOT_FOUND` cũng không kích hoạt cảnh báo. Muốn giám sát phải đọc thêm trường `code` trong body.
  - (b) Thư viện retry vốn không retry 4xx nên ít thay đổi, nhưng cache, proxy, CDN coi response 200 là thành công và có thể cache lại response lỗi của GET (ví dụ `LINE_NOT_FOUND`). HTTP client như axios, fetch cũng coi mọi response là thành công. Ý nghĩa của 412 với cơ chế kiểm soát đồng thời cũng mất.
  - (c) Khi model binding lỗi, `[ApiController]` tự trả 400 trước khi vào code. Muốn đổi thành 200 phải tùy biến `InvalidModelStateResponseFactory` (hoặc tắt filter mặc định và tự kiểm tra `ModelState`), xử lý cả JSON sai cú pháp, và các response 401/403 từ middleware xác thực cũng không đi qua code nên phải xử lý riêng. Với phương án đã chọn, vẫn cần `InvalidModelStateResponseFactory` nhưng chỉ để đổi định dạng sang envelope, giữ nguyên 400.
  - Lý do "tránh trình duyệt báo lỗi ở console" không đủ cơ sở: dòng đỏ đó chỉ là DevTools ghi lại request có status 4xx/5xx, không phải exception của app, không làm hỏng luồng xử lý, và người dùng cuối không mở DevTools nên không bị ảnh hưởng.
