## Rule nào chỉ đảm bảo được ở database? Rule nào bắt buộc kiểm tra trong code? Vì sao?
Rule rằng buộc về dữ liệu duy nhất, rule không được xóa cha khi có con chỉ đảm bảo được ở database. Các rule liên quan đến thao tác người dùng nhập liệu, Code vẫn kiểm tra trước, nhưng chỉ để báo lỗi dễ hiểu, không phải để bảo vệ dữ liệu. Rule không sửa dữ liệu cha và nhân viên chỉ làm việc trong xưởng buộc kiểm tra trong code, vì đây là rule liên quan đến nghiệp vụ

## Yêu cầu "hệ thống phải nhanh" sai ở đâu, sửa thế nào?
Yêu cầu này là yêu cầu chung chung định tính, không định lượng được cần rõ ràng thời gian, như nhỏ hơn 5s, 10s, trong điều kiện cụ thể số người dùng, hạ tầng mạng, bao nhiêu thiết bị tham gia vào mạng

## Nếu hai người cùng lúc tạo dây chuyền trùng mã thì rule nào bảo vệ dữ liệu?
Rule bảo vệ sẽ là unique index ở DB. Khi 2 người thao tác cùng lúc nhưng thời điểm db thêm dữ liệu sẽ khác nhau. Code ở cả 2 người đều đã pass qua điều kiện kiểm tra trùng. Sau khi thời điểm 1 thêm thành công, thời điểm 2 lúc này db đã có bản ghi trùng nên sẽ không thêm được, code phải bắt lỗi đó để trả 409 Conflict thay vì 500.