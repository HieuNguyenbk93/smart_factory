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
- Lý do: việc cập nhật phải chắc chắn trạng thái của dữ liệu hiện tại, nếu dữ liệu đã thay đổi cần cảnh báo đến người dùng để người dùng ra quyết định và chịu trách nhiệm với hành động của mình. Cơ chế bảo vệ là sử dụng optimistic concurrency thêm cột RowVersion vào các bảng dây chuyền do dây chuyền có nhiều actor được sửa, và việc sửa dây chuyền ảnh hưởng lớn đến hoạt động. Các resource xưởng, nhà máy sẽ ít có biến đổi, ít người sửa nên không cần sử dụng RowVersion. Việc sửa quy trình thì chỉ làm khi dây chuyền đang khởi tạo và bảo trì nên không cần bắt ngặt ở nhiều người cùng cập nhật. Bản thân nghiệp vụ nhà máy cũng ít khi có cập nhật đồng thời, thường là phải chuẩn bị đầy đủ quy trình rồi mới bắt đầu sản xuất, khi sửa thì dừng sản xuất. Trả lời 3 hệ quả khi sử dụng envelope:
  - (a) hệ thống log hoặc giám sát đếm tỷ lệ lỗi theo status code sẽ thấy gì ? hệ thống đếm sẽ thấy ít lỗi hơn lúc này sẽ không có lỗi liên quan đến nghiệp vụ rằng buộc dữ liệu nữa, chỉ có lỗi hệ thống
  - (b) thư viện retry, cache, proxy dựa vào status code sẽ hành xử ra sao ? chỉ bắt các trường hợp lỗi hệ thống
  - (c) khi model binding lỗi, [ApiController] tự trả 400 trước khi chạy vào code của bạn. Bạn có biến lỗi đó thành 200 được không, và tốn công gì ? Có cần 1 middleware validate model để thrown lỗi