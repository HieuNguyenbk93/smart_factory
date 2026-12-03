## Rule nào chỉ đảm bảo được ở database? Rule nào bắt buộc kiểm tra trong code? Vì sao?
Unique phải đặt ở database vì chỉ DB chặn được hai request cùng lúc. Code vẫn kiểm tra trước, nhưng chỉ để báo lỗi dễ hiểu, không phải để bảo vệ dữ liệu

## Yêu cầu "hệ thống phải nhanh" sai ở đâu, sửa thế nào?
Yêu cầu này là yêu cầu chung chung định tính, không định lượng được cần rõ ràng thời gian, như nhỏ hơn 5s, 10s, trong điều kiện cụ thể số người dùng, hạ tầng mạng, bao nhiêu thiết bị tham gia vào mạng

## Nếu hai người cùng lúc tạo dây chuyền trùng mã thì rule nào bảo vệ dữ liệu?
Unique index ở DB bảo vệ được dữ liệu; khi đó SQL Server ném lỗi, và code phải bắt lỗi đó để trả 409 Conflict thay vì 500.