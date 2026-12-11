# Khóa chính nên là cột Mã (ví dụ XUONG01), hay là một cột Id tự tăng riêng? Hãy so sánh, rồi chọn một.
Khóa chính lên là một cột Id tự tăng. Mã là định danh của người dùng, Id là định danh của hệ thống. Khi muốn đổi mã sẽ phải cập nhật lại hết các bản ghi lưu khóa ngoại đang đã đổi, sử dụng Id thì khi đổi mã không ảnh hưởng. Các mã sản phẩm có thể thay đổi quy tắc khi có yêu cầu, mã không phải bất biến

# Mọi lệnh xóa là xóa mềm. Vậy khi xóa mềm xưởng X01 rồi tạo một xưởng mới cũng tên X01, chuyện gì xảy ra với ràng buộc mã duy nhất? Bạn muốn hệ thống xử lý thế nào?
Khi xóa mềm xưởng X01 mà tạo mới cùng tên thì sẽ không tạo được do rằng buộc unique. Tôi muốn hệ thống đưa ra cảnh báo đã có mã này và không cho tạo, người dùng phải tạo mã mới hoặc khôi phục

# Khóa ngoại có còn ngăn được "xóa cha khi con đang hoạt động" nữa không, khi việc xóa chỉ là đổi một cột thành IsDeleted = 1?
Lúc này khóa ngoại không ngăn được xóa cha khi con đang hoạt động. Lúc này cần kiểm tra trong code để không xóa và cảnh báo đến người dùng

# Một sản phẩm có chạy được trên nhiều dây chuyền không? Một nhân viên có đứng được nhiều trạm trong một ca không? Mỗi câu trả lời làm ERD thay đổi thế nào?
Một sản phẩm có thể chạy được trên nhiều dây chuyền. Một nhân viên có thể đứng ở nhiều trạm trong một ca. Nếu 1 sản phẩm chỉ chạy được trên 1 dây chuyền thì bảng dây chuyền phải thêm trường ItemId. Một nhần viên đứng nhiều trạm nằm ngoài phạm vi tháng 1 nên tôi chưa trả lời

# Câu hỏi suy nghĩ (trả lời trong note): Hai quản lý cùng lúc tạo xưởng mã X02. Code kiểm tra "chưa có" ở cả hai request. Chuyện gì xảy ra tiếp theo, và lớp nào cứu bạn?
Lúc này db sẽ đảm bảo mã X02 đến trước được tạo trước và sẽ trả lỗi trùng cho mã X02 được tạo sau