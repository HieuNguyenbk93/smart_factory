# 1. Bảng ánh xạ SQL, C#

| Kiểu SQL | Kiểu C# | Bắt buộc gán bằng gì | Lý do |
| --- | --- | --- | --- |
| varchar(50) NOT NULL (Code) | string | required | NOT NULL nên phải ép người tạo gán nó khi tạo. Việc kiểm tra có truyền Code = null là do validation hoặc EF lo |
| int NOT NULL PK (Id) | int | không cần | PK là Id tự tăng db sẽ tự gán giá trị cho nó mà không lo bị null, nên không cần phải thêm required để bắt người dùng tạo |
| int NOT NULL FK (AreaId, SiteId, LineId) | int | required | NOT NULL nên phải ép người tạo gán nó khi tạo. Việc kiểm tra có truyền FK = 0 là do validation nếu không FK của db cũng sẽ thrown lỗi khi lưu |
| int NULL (UpdatedBy, SiteId của User) | int? | không cần | trường cho phép null, lúc tạo cũng có thể bỏ qua |
| bigint NOT NULL PK (Items.Id, WorkflowDetails.Id) | long | không cần | PK là Id tự tăng db sẽ tự gán giá trị cho nó mà không lo bị null, nên không cần phải thêm required để bắt người dùng tạo |
| tinyint dùng làm trạng thái/loại | enum : byte | không cần | mặc định lúc tạo giá trị khởi tạo luôn là 1 trạng thái cố định đúng với nghiệp vụ đã quy định |
| tinyint dùng làm số (OrderInLine) | byte | required | NOT NULL nên phải ép người tạo gán nó khi tạo |
| bit (IsDelete) | bool | không cần | class đặt mặc định gán giá trị = false |
| datetime2 NOT NULL | datetime | không cần | class đặt mặc định gán now utc |
| datetime2 NULL | datetime? | không cần | trường cho phép null, lúc tạo cũng có thể bỏ qua |
| rowversion | byte[] | không cần | db có cơ chế tự gán rowversion khi khai báo property đó là rowverson |
| nvarchar(500) NOT NULL (Description) | string | required | NOT NULL nên phải ép người tạo gán nó khi tạo. Việc kiểm tra có truyền Description = null là do validation hoặc EF lo |

datetime của C# có thuộc tính Kind có thể phần biệt được nhưng datetime2 thì không có, cần ép Kind - Utc khi đọc thì mới nhân được time UTC

# 2. Warning đã gặp
- CS8618: Non-nullable property 'Code' must contain a non-null value   
Khi code trong class: public string Code { get; set; }   
Cần sửa thành: public required string Name { get; set; }

# 3. Kiểm tra chuyển trạng thái dây chuyền
Khi chuyển trạng thái dây chuyền thành đang hoạt động, cần kiểm tra xem đã có quy trình hoạt động chưa. Việc kiểm tra này nằm ở tầng service không nằm ở entity. CanTransitionTo chỉ kiểm tra được muốn chuyển từ trạng thái này sang trạng thái khác có đúng quy định không, khi đúng quy định cần có thêm điều kiện quy trình đã active thì mới chuyển được dây chuyền. Khi muốn chuyển sang Active, service gọi CanTransitionTo trước, sau đó truy vấn DB xem có Workflow với LineId đó và Status = Active không. Có cả hai điều kiện thì mới được lưu.

# 4. Trả lời câu hỏi

## 1. Entity là class còn DTO là record (hoặc ngược lại), vì sao? Hai LineResponse cùng giá trị so == ra gì? Hai đối tượng Line cùng Id so == ra gì? Điều đó ảnh hưởng gì?
Entity là class vì class so sánh bằng tham chiếu, 2 đối tượng lưu ở 2 địa chỉ riêng biệt, việc kiểm tra và check thay đổi là tường minh ở 2 vị trí nhớ riêng biệt. Với record khi so sánh là so giá trị, không đúng với cơ chế theo dõi entity bằng tham chiếu của EF core. 2 LineResponse cùng giá trị (kiểu record so từng property bằng nhau theo Equals mặc định của kiểu đó), tuy nhiên trong LineResponse lại có RowVersion kiểu mảng dạng tham chiếu, giá trị so sánh là địa chỉ lưu trữ, nếu 2 mảng này được tạo riêng thì ra False, nếu tạo chung thì ra True. 2 đối tượng Line cùng Id so == ra False, vì class so theo tham chiếu, trỏ đến 2 vùng nhớ khác nhau

## 2. Nullable reference type có chặn được client gửi "name": null không? Hãy kiểm chứng: deserialize JSON đó vào DTO của bạn bằng System.Text.Json rồi dán output thật vào note. Nếu không chặn được thì chặn ở đâu?
Nullable reference type không chặn được vì nó là kiểm tra lúc biên dịch, required thì chặn khi thiếu trường không chặn null gửi tường minh. Cần chặn ở cấu hình JsonSerializerOptions thêm RespectNullableAnnotations = true. Muốn chặn giá trị "" thì gắn attribute vào DTO hoặc viết validator   
Kết quả   
=== RespectNullableAnnotations = False   
{"code":"LINE01","name":null} -> OK: Code=LINE01, Name=[<null>]   
{"code":"LINE01","name":""}   -> OK: Code=LINE01, Name=[]   
{"code":"LINE01"}             -> JsonException: ... was missing required properties including: 'name'.

=== RespectNullableAnnotations = True   
{"code":"LINE01","name":null} -> JsonException: The property or field 'name' ... doesn't allow setting null values. Path: $.name   
{"code":"LINE01","name":""}   -> OK: Code=LINE01, Name=[]   
{"code":"LINE01"}             -> JsonException: ... was missing required properties including: 'name'.

## 3. required khác constructor có tham số ở điểm nào? Bạn dùng cách nào cho entity, cách nào cho DTO?
required bắt chỗ gọi gán property trong object initializer, gán theo tên thứ tự nào cũng được. Constructor bắt truyền đối số khi khởi tạo và có thể kiểm tra ngay trong đó. Tôi dùng required cho cả entity (Code, Name) và DTO, vì gọn và đọc rõ tên field.

## 4. L1 đang ở trạng thái Sử dụng. Hai request đến gần như cùng lúc: A chuyển sang Khóa, B chuyển sang Bảo trì. Cả hai đều đọc L1 lúc còn Sử dụng nên method ở B4 đều trả "hợp lệ". Nếu không có cơ chế nào khác thì L1 kết thúc ở trạng thái nào, có đi qua bước chuyển bị cấm không? Cái gì trong thiết kế của bạn chặn được.
L1 sẽ chuyển sang trạng thái Khóa hoặc Bảo trì tùy theo request nào đến sau. Nếu không có cơ chế chặn sử dụng thêm RowVersion thì vẫn sẽ đi qua bước chuyển bị cấm khi A (Khóa) rồi B (bảo trì). A và B cùng đọc dòng ở version v1. A lưu trước: UPDATE ... WHERE Id=5 AND RowVersion=v1 ảnh hưởng 1 dòng, version thành v2. B lưu sau với v1: cùng câu lệnh ấy giờ ảnh hưởng 0 dòng vì DB đã là v2. EF ném DbUpdateConcurrencyException, API trả 412 LINE_PRECONDITION_FAILED cho B. B phải tải lại dữ liệu mới. Nhờ vậy thay đổi của A không bị ghi đè âm thầm.
