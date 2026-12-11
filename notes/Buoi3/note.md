# Khóa chính nên là cột Mã (ví dụ XUONG01), hay là một cột Id tự tăng riêng? Hãy so sánh, rồi chọn một.
Khóa chính lên là một cột Id tự tăng. Mã là định danh của người dùng, Id là định danh của hệ thống

# Mọi lệnh xóa là xóa mềm. Vậy khi xóa mềm xưởng X01 rồi tạo một xưởng mới cũng tên X01, chuyện gì xảy ra với ràng buộc mã duy nhất? Bạn muốn hệ thống xử lý thế nào?
Khi xóa mềm xưởng X01 mà tạo mới cùng tên thì sẽ không tạo được do rằng buộc unique. Tôi muốn hệ thống đưa ra cảnh báo đã có mã này và không cho tạo, người dùng phải tạo mã mới hoặc khôi phục

# Khóa ngoại có còn ngăn được "xóa cha khi con đang hoạt động" nữa không, khi việc xóa chỉ là đổi một cột thành IsDeleted = 1?
Lúc này khóa ngoại không ngăn được xóa cha khi con đang hoạt động

# Một sản phẩm có chạy được trên nhiều dây chuyền không? Một nhân viên có đứng được nhiều trạm trong một ca không? Mỗi câu trả lời làm ERD thay đổi thế nào?
Một sản phẩm có thể chạy được trên nhiều dây chuyền. Một nhân viên có thể đứng ở nhiều trạm trong một ca. Nếu 1 sản phẩm chỉ chạy được trên 1 dây chuyền thì bảng dây chuyền phải thêm trường ItemId