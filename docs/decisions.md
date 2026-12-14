# Quyết định

## Quyết định 1
- Bối cảnh: Dùng Id tự tăng hay Mã làm PK (int, bigint hay GUID)
- Lựa chọn: Id tự tăng kiểu int, bigint
- Phương án bị loại: Mã làm PK hoặc GUID
- Lý do: số lượng các trạm, dây chuyền, xưởng, nhà máy trong 1 công ty thường không lớn kiểu int và bigint là đủ để lưu trữ không cần đến kiểu GUID. Mã thường là do người dùng đặt để dẽ gợi nhớ và gọi tên, trong thực tế cũng sẽ xảy ra trường hợp đổi mã, nên hệ thống cần có mã định danh riêng để làm PK, không thể sửa PK khi mã thay đổi.

## Quyết định 2
- Bối cảnh: Xóa mềm hay xóa cứng
- Lựa chọn: xóa mềm
- Phương án bị loại: xóa cứng
- Lý do: có thể tra cứu lại được sản phẩm lỗi đã tạo theo quy trình nào, trạm nào dù đã xóa quy trình, trạm đi. Với mã trùng nhưng bản ghi đã xóa, cũng không cho tạo bản ghi trùng mã. Chỉ cần dùng đến unique index để tránh trùng ở db, không cần đến filtered unique index do các bảng danh mục cũng không lớn nên lợi ích không nhiều.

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
- Lý do gây khó hiểu cho người dùng, không tạo mới được nhưng không biết tại sao, lý do đơn giản là trùng mã đã có

## Quyết định 6
- Bối cảnh: đầu vào đầu ra trạm có quy định bắt buộc là vật phẩm không
- Lựa chọn: không bắt buộc
- Phương án bị loại: bắt buộc
- Lý do trên dây chuyền có thể phải sau nhiều trạm mới ra 1 vật phẩm cần quản lý
