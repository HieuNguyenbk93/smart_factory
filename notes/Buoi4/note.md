# Xóa mềm một nhà máy đang còn dây chuyền hoạt động thì chuyện gì xảy ra? Code kiểm tra ở bước nào, trả gì về cho người dùng?
Không được phép xóa mềm nhà máy khi còn dây chuyền hoạt động, phải đảm bảo con bị xóa trước khi xóa tra. Code kiểm tra trước khi xóa, trả về thông báo còn con đang hoạt động trong cha

# Một nhân viên chuyển từ xưởng A sang xưởng B. Lịch sử phân công cũ của nhân viên đó còn đúng không? Nếu sai thì ERD phải sửa thế nào?
Phần này đã quyết định là làm sang phần sau. Tuy nhiên tôi đã dự tính có 1 bảng phân công làm việc có Id nhân viên và Id của trạm, do sẽ không được sửa từ trạm này sang dây chuyền khác nên chỉ cần lưu trạm là đủ

# Kiểm tra "còn con hoạt động" ở code, rồi mới xóa cha. Giữa hai bước đó, một request khác thêm con mới vào. Chuyện gì xảy ra
Nếu đã xóa hết các con hoạt động, mà ở giữa bước xóa và bước kiểm tra thì sẽ xảy ra tình trạng cha đã xóa nhưng con vẫn hoạt động. Có thể khắc phục bằng cách, sử dụng cơ chế SERIALIZABLE của sql khi xóa và thêm, để các Transaction tuần tự, thì đảm bảo sẽ không thêm con khi đã xóa cha. Nhược điểm của cách này có khả năng xảy ra deadlock, 1 transaction có thể bị sql server chọn làm deadlock victim nên không được thực hiện. Việc thêm sửa xóa dữ liệu danh mục chưa cần dùng đến serializable vì dữ liệu này khi khởi tạo sẽ chỉ 1 vài người dùng được tác động, khả năng tác động đồng thời ít, khi đã đi vào hoạt động dây chuyền thì ít khi thay đổi. Quy định là có thay đổi gì thì thường phải tạo mới chứ ít khi sửa từ dữ liệu đã tạo để đảm bảo log

# Câu hỏi cho thiết kế quy trình
## WorkflowDetails.WorkstationId có thể trỏ tới trạm của dây chuyền khác với Workflows.LineId không? Ai chặn chuyện đó?
WorkflowDetails.WorkstationId không thể trỏ tới trạm của dây chuyền khác với Workflows.LineId. Code cần chặn logic này

## Hai dòng chi tiết có trùng OrderInLine trong cùng một quy trình được không?
2 dòng chi tiết không được trùng OrderInLine trong cùng 1 quy trình

# Các vấn đề phát sinh trong thiết kế
## Users có cả SiteId lẫn AreaId
Code cần chặn việc AreaId không nằm trong SiteId. Không có admin quản lý nhiều nhà máy, đó là Admin hệ thống.

## OrderInLine
Chặn không được trùng bằng cách dùng unique index của WorkflowId và OrderInLine ở db. BE cũng cần bắt được lỗi này để không báo lỗi chung chung giống với lỗi trùng mã khi có race condition
