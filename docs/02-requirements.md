# Phân tích nghiệp vụ

## Actor
1. Admin: quản trị hệ thống
2. Quản lý nhà máy: Xem trạng thái sản xuất, năng suất, các xưởng và từng dây truyền, từng trạm. Xem điểm danh, công của công nhân vận hành
3. Quản lý xưởng: xem trạng thái sản xuất, năng xuất, vật phẩm của từng dây truyền, từng trạm. Xem điểm danh của công nhân vận hành. Tạo lệnh sản xuất
4. Quản lý dây chuyền: tiếp nhận lệnh sản xuất. Xem trạng thái và năng suất của dây truyền mình, các trạm trong dây chuyền. Thiếp lập dây chuyền sản xuất mới như thêm trạm, thay đổi thứ tự trạm. Chấm công cho công nhân
5. Nhân viên vận hành: Xem trạng thái điểm danh, chấm công của mình. Tạo điểm danh, chấm công để quản lý duyệt. Xem sản lượng của mình đã làm.

## Yêu cầu chức năng
- **FR1**: Hệ thống thêm, sửa, xóa được nhà máy
- **FR2**: Hệ thống thêm, sửa, xóa được các xưởng thuộc nhà máy
- **FR3**: Hệ thống thêm, sửa, xóa được các dây chuyền thuộc xưởng
- **FR4**: Hệ thống thêm, sửa, xóa được các trạm
- **FR5**: Hệ thống thêm, sửa, xóa được nhân viên
- **FR6**: Hệ thống thêm, sửa, xóa được vật phẩm, phân loại được vật tư, bán thành phẩm, thành phẩm
- **FR7**: Hệ thống thêm, sửa, xóa được các mã lỗi theo bán thành phẩm và thành phẩm
- **FR8**: Hệ thống cần cho phép nhập và lưu lại nhật ký từng trạm. Nhân viên phụ trách, thời gian làm việc, sản lượng, vật phẩm đi qua, mã lỗi nếu có.
- **FR9**: Hệ thống cần tự tổng hợp được sản lượng, năng suất, nhật ký của dây chuyền theo nhật ký từng trạm
- **FR10**: Hệ thống cần tự tổng hợp được sản lượng, năng suất, nhật ký của xưởng theo các dây chuyền
- **FR11**: Hệ thống cần thiết lập được thứ tự của các trạm thuộc dây chuyền gọi là 1 quy trình.

## Yêu cầu phi chức năng
- Hệ thống phải đảm bảo cập nhật trạng thái số lượng ngay khi trạm hoàn thành công việc, thời gian cho phép dưới 10s
- Hệ thống không cho phép nhân viên nhập thông số ngoài trạm và ca làm việc của mình
- Giao diện thao tác ở nhân viên trạm cần đơn giản, thao tác nhanh, 2 nút bấm thành công hoặc lỗi sau khi đã làm xong công việc

## Quy tắc nghiệp vụ
- **BR1**: Mã xưởng là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR2**: Mã dây chuyền là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR3**: Mã quy trình là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR4**: Mã trạm là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR5**: Mã vật phẩm là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR6**: Không được sửa xưởng từ nhà máy này sang nhà máy khác, kiểm tra ở code
- **BR7**: Không sửa dây chuyền từ xưởng này sang xưởng khác, kiểm tra ở code
- **BR8**: Khi cần sửa quy trình từ quy trình cũ thì tạo mới không được sửa quy trình cũ đã có nhật ký, kiểm tra ở code
- **BR9**: Không sửa trạm từ line này sang line khác, kiểm tra ở code
- **BR10**: Mã lỗi là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR11**: số lượng tổng hợp của dây chuyền từ trạm và lỗi phải đồng nhất, tự tổng hợp không được sửa thông tin này