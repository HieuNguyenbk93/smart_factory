# Kết quả làm bài buổi 1

## Còn tồn tại
1. Sản phẩm đang bao luôn nguyên vật liệu. Gọi con chip LED là "sản phẩm" sẽ gây nhầm cho người dùng. Hệ thống thật thường dùng một khái niệm chung (vật phẩm, tiếng Anh là item hoặc material) rồi chia 3 loại: vật tư, bán thành phẩm, thành phẩm. Ý phân loại của bạn đã đúng, chỉ là chọn sai từ để làm khái niệm chung.
2. Mã trạm có bị trùng không? Dây chuyền LINE01 có trạm bôi kem thiếc là CELL01. Nếu xưởng có thêm một dây chuyền SMT thứ hai thì trạm bôi kem thiếc ở đó mã gì? Đây sẽ là câu hỏi đầu tiên khi bạn thiết kế ở buổi sau.
3. Luyện đèn: trong bài bạn coi là dây chuyền (LINE03), còn trong ghi chú là trạm. Thực tế cả hai cách đều có, nhưng tài liệu cần một cách thống nhất.
4. SQL Server: dùng SQL Server cài sẵn là hợp lý. Hãy ghi 2 dòng vào notes/ (bản nào, vì sao chọn) để sau này cài lại máy vẫn biết. SSMS 18 đã cũ, khi rảnh nên cập nhật bản mới.

## Nhận xét 3 câu trả lời

1. Câu 1, tốt. Ý "dây chuyền ra thứ người ta muốn đếm số lượng, trạm chỉ làm biến đổi đặc tính" là cách phân biệt rất sắc, tự bạn nghĩ ra. Còn thiếu ví dụ dễ nhầm, chính là chuyện luyện đèn ở trên.
2. Câu 2, chưa đủ. Câu trả lời đang lặp lại yêu cầu, chưa nói được vì sao. Có hai lý do. Một là người đọc tài liệu này là quản lý xưởng, họ phải đọc hiểu và xác nhận được. Hai là chữ "bảng" đã là một quyết định thiết kế; viết nó vào lúc chưa hiểu nghiệp vụ là khóa cứng giải pháp quá sớm.
3. Câu 3, đúng hướng. Lưu lại quy trình cũ là đúng. Lý do sâu hơn: sản phẩm làm hôm qua theo thứ tự cũ, nếu có lỗi thì phải truy ngược được nó đã đi qua trạm nào. Từ khóa đọc thêm: routing version và traceability (truy xuất nguồn gốc).

## Chấm điểm buổi 1 (thang 0–4)

- Phân tích và mô tả nghiệp vụ: 3, tự làm được sau 2 lần review.
- Hiểu phân cấp nhà máy, xưởng, dây chuyền, trạm: 3.
- Hiểu vì sao tách nghiệp vụ khỏi thiết kế: 2.
> Môi trường và Git (nhánh theo buổi, commit đều đặn): 3. Gợi ý nhỏ: commit sửa tài liệu nên đặt tiền tố docs: thay vì chore:.

>> Điểm mạnh của bạn là tự đi tìm thực tế để làm rõ nghiệp vụ. Điểm cần luyện là giải thích được vì sao, không chỉ cái gì. Buổi 2 sẽ mở trong một thread mới như bạn muốn.