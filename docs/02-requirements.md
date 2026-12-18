# Phân tích nghiệp vụ

## Actor
1. Admin: quản trị hệ thống
2. Quản lý nhà máy: Xem trạng thái sản xuất, năng suất, các xưởng và từng dây truyền, từng trạm. 
3. Quản lý xưởng: xem trạng thái sản xuất, năng xuất, vật phẩm của từng dây truyền, từng trạm. 
4. Quản lý dây chuyền: Xem trạng thái và năng suất của dây truyền mình, các trạm trong dây chuyền. Thiếp lập dây chuyền sản xuất mới như thêm trạm, thay đổi thứ tự trạm.
5. Nhân viên vận hành: Xem sản lượng của mình đã làm.

## Trạng thái dây chuyền

| Từ trạng thái | Sang trạng thái | Người được chuyển | Điều kiện |
| --- | --- | --- | --- |
| Khởi tạo | Sử dụng | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Có quy trình làm việc trong dây chuyền |
| Sử dụng | Bảo trì | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Không có |
| Bảo trì | Sử dụng | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Có quy trình làm việc trong dây chuyền |
| Sử dụng | Khóa | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Không có |
| Bảo trì | Khóa | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Không có |
| Khóa | Sử dụng | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Có quy trình làm việc trong dây chuyền |

Ngoài bảng trên thì đều bị cấm chuyển

## Trạng thái quy trình

| Từ trạng thái | Sang trạng thái | Người được chuyển | Điều kiện |
| --- | --- | --- | --- |
| Soạn thảo | Sử dụng | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Chỉ được 1 quy trình sử dụng trong 1 dây chuyền, trong quy trình có ít nhất 1 chi tiết |
| Sử dụng | Khóa | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Dây chuyên đang sử dụng quy trình này phải không ở trạng thái đang sử dụng |
| Khóa | Sử dụng | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | Chỉ được 1 quy trình sử dụng trong 1 dây chuyền |

Ngoài bảng trên thì đều bị cấm chuyển

## Yêu cầu chức năng
- **FR1**: Admin thêm, sửa, xóa được nhà máy
- **FR2**: Admin, Quản lý nhà máy thêm, sửa, xóa được các xưởng thuộc nhà máy
- **FR3**: Admin, Quản lý nhà máy thêm, Quản lý xưởng sửa, xóa được các dây chuyền thuộc xưởng
- **FR4**: Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền thêm, sửa, xóa được các trạm
- **FR5**: Admin, Quản lý nhà máy thêm, sửa, xóa được nhân viên
- **FR6**: Admin, Quản lý nhà máy thêm, sửa, xóa được vật phẩm, phân loại được vật tư, bán thành phẩm, thành phẩm
- **FR7**: Mọi actor xem được danh sách vật phẩm
- **FR8**: Quản lý dây chuyền trở lên xem được danh sách, tìm kiếm trạm trong dây chuyền của mình
- **FR9**: Quản lý xưởng trở lên xem được danh sách, tìm kiếm dây chuyền trong xưởng của mình 
- **FR10**: Quản lý nhà máy trở lên xem được danh sách, tìm kiếm xưởng trong nhà máy của mình
- **FR11**: Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền thiết lập được thứ tự của các trạm thuộc dây chuyền gọi là 1 quy trình

## Yêu cầu phi chức năng
- Hệ thống phải đảm bảo thao tác thêm mới, cập nhật, xóa dữ liệu thời gian cho phép dưới 10s
- Giao diện thao tác ở nhân viên trạm cần đơn giản, thao tác nhanh, 2 nút bấm thành công hoặc lỗi sau khi đã làm xong công việc
- Hệ thống cần đảm bảo hoạt động ổn định, gửi request và nhận phản hồi dưới 10s khi lượng người dùng trong nhà máy khoảng dưới 300 người

## Quy tắc nghiệp vụ
- **BR1**: Mã xưởng là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR2**: Mã dây chuyền là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR3**: Mã quy trình là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR4**: Mã trạm là duy nhất trong 1 hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR5**: Mã vật phẩm là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR6**: Không được sửa xưởng từ nhà máy này sang nhà máy khác, kiểm tra ở code
- **BR7**: Không sửa dây chuyền từ xưởng này sang xưởng khác, kiểm tra ở code
- **BR8**: Không sửa trạm từ line này sang line khác, kiểm tra ở code
- **BR9**: Không được xóa cha khi có con đang hoạt động. Mọi hành động xóa là xóa mềm để vẫn xem lại được lịch sử. Kiểm tra ở code
- **BR10**: Khi cần sửa quy trình từ quy trình cũ thì tạo mới không được sửa quy trình cũ đã có nhật ký, kiểm tra ở code

## Ngoài phạm vi tháng 1

### Yêu cầu chức năng
- **FR12**: Admin, Quản lý nhà máy thêm, sửa, xóa được các mã lỗi theo bán thành phẩm và thành phẩm
- **FR13**: Hệ thống cần cho phép nhập và lưu lại nhật ký từng trạm. Nhân viên phụ trách, thời gian làm việc, sản lượng, vật phẩm đi qua, mã lỗi nếu có
- **FR14**: Hệ thống cần tự tổng hợp được sản lượng, năng suất, nhật ký của dây chuyền theo nhật ký từng trạm
- **FR15**: Hệ thống cần tự tổng hợp được sản lượng, năng suất, nhật ký của xưởng theo các dây chuyền

### Quy tắc nghiệp vụ
- **BR11**: Nhân viên chỉ được giao làm việc ở xưởng mình. Kiểm tra ở code
- **BR12**: Dây chuyền tạm dừng bảo trì, nhân viên có thể phân làm việc khác trong xưởng. Kiểm tra ở code
- **BR13**: Mã lỗi là duy nhất trong hệ thống, kiểm tra ở code và rằng buộc cả ở database
- **BR14**: Không được xóa vật phẩm khi còn số lượng
- **BR15**: số lượng tổng hợp của dây chuyền từ trạm và lỗi phải đồng nhất, tự tổng hợp không được sửa thông tin này