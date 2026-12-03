## Rule nào chỉ đảm bảo được ở database? Rule nào bắt buộc kiểm tra trong code? Vì sao?
Rule liên quan đến tính nhất quán của dữ liệu cần đảm bảo ở database, ví dụ mã xưởng là duy nhất, database cần đảm bảo không có cùng 1 mã xưởng trong 2 bản ghi khác nhau. Rule bắt buộc kiểm tra trong code liên quan đến thao tác người dùng, ví dụ sửa dây chuyền sang xưởng khác, sửa trạm sang dây chuyền khác

## Yêu cầu "hệ thống phải nhanh" sai ở đâu, sửa thế nào?
Yêu cầu này là yêu cầu chung chung định tính, không định lượng được cần rõ ràng thời gian, như nhỏ hơn 5s, 10s

## Nếu hai người cùng lúc tạo dây chuyền trùng mã thì rule nào bảo vệ dữ liệu?
Rule code phải đảm bảo thao tác người dùng là đồng thời, nhưng đưa vào request thì xử lý lần lượt để người nào đến trước thì được thêm. Sau đó rule ở database sẽ đảm bảo người sau không thêm được, và trả lỗi cho người thêm sau