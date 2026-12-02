# Đặt vấn đề với bài toán nhà máy thông minh

## 1. Bối cảnh
Nhà máy hiện sản xuất bóng đèn LED và thiết bị điện tử đang quản lý thông tin nhà máy, các xưởng, các dây chuyền, nhân viên bằng sổ tay và file excel. Kế hoạch sản xuất, vật tư, hiện trạng của line sản xuất, nhân viên phụ trách trong ca đều được ghi chép trong sổ, việc sắp xếp sản xuất loại đèn, loại mạch nào phụ thuộc vào kinh nghiệm và sắp xếp của người quản lý chưa có cách sắp xếp để tối ưu hiệu suất. Việc nâng cao năng suất cũng do đánh giá của con người khi có tác động cải tiến chứ chưa có số liệu cụ thể (trên đây là giả định của tôi về 1 nhà máy sản xuất bóng đèn thiết bị điện kiểu như rạng động)

## 2. Vấn đề
- Sản lượng, vật tư tồn kho phải quản lý bằng excel, cuối ngày, cuối tuần phải có người xem và nhập lại mất nhiều thời gian và có thể xảy ra sai sót
- Chưa có số liệu hoặc chưa tổng hợp so sánh được về thời gian, năng suất cụ thể theo ca làm việc, từ đó chưa đánh giá và đưa ra các cải tiến để nâng cao năng suất
- Quản lý sản xuất không nắm được hiện trạng sản xuất của đồng thời các dây chuyền, xưởng mà phải xem file excel, nghe báo cáo trực tiếp của người chịu trách nhiệm dây chuyền mới biết được

## 3. Người dùng
- Nhân viên vận hành dây chuyền: biết được ca làm việc của mình, điểm danh khi vào trạm biết được công việc và sản lượng trước khi vào làm việc tại trạm
- Quản lý dây chuyền: quản lý các ca làm việc của nhân viên vận hành, trạng thái của từng trạm trên dây chuyền, nhật ký sản xuất của từng trạm, vật tư đầu vào, thành phẩm đầu ra của dây chuyền
- Quản lý xưởng: quản lý toàn bộ dây chuyền của xưởng, đặt lịch sản xuất
- Quản lý nhà máy: quản lý được toàn bộ hoạt động của các xưởng

## 4. Đối tượng
- Nhà máy(Site): là 1 cơ sở sản xuất được đặt ở 1 vị trí địa lý cụ thể bao gồm kho vật tư, kho thành phẩm, các xưởng sản xuất. Ví dụ Site01 nhà máy hà nội, Site02 nhà máy bắc ninh
- Xưởng (Area): phân khu chức năng sản xuất trong nhà máy (Ví dụ nhà máy rạng động có xưởng LED mã AREA01, xưởng thiết bị smart AREA02, xưởng phích nước AREA03 ...)
- Dây chuyền (Line): biến vật phẩm đầu vào thành vật phẩm đầu ra (bán thành phẩm hoặc thành phẩm), 1 xưởng có nhiều dây chuyền, 1 dây chuyền được tạo ra từ nhiều trạm sản xuất. Ví dụ trong xưởng LED sẽ có
  - LINE01: hàn linh kiện
  - LINE02: lắp ráp mạch led và vỏ test sáng
  - LINE03: luyện đèn. Luyện đèn là một **dây chuyền**, không phải trạm, vì tùy loại đèn có thể có 1 hoặc 2 công đoạn luyện; mỗi công đoạn là một trạm của LINE03.
- Trạm sản xuất (Workstation): điểm làm 1 công việc nhỏ nhất trên dây chuyền. Ví dụ dây chuyền làm mạch có các trạm: bôi kem thiếc CELL01, gắn linh kiện dán CELL02, hàn lò đối lưu CELL03, kiểm tra quang học CELL04, cắm linh kiện CELL05, hàn sóng CELL06.
  - Mã trạm là **duy nhất trong một xưởng**: trong AREA01 chỉ có một CELL01, dù xưởng có nhiều dây chuyền. Xưởng khác (AREA02) được phép có CELL01 riêng. Muốn xác định một trạm trong cả nhà máy thì cần cặp (mã xưởng, mã trạm).
- Vật phẩm (Item): mọi thứ có mã, được nhập, sản xuất, lưu kho hoặc xuất ra trong nhà máy. Mỗi vật phẩm thuộc đúng **một loại**:
  - Vật tư (Material): mua từ bên ngoài, không do nhà máy sản xuất. Ví dụ chip LED, tụ điện, điện trở, PCB trắng.
  - Bán thành phẩm (Semi-finished): do một dây chuyền làm ra, rồi làm đầu vào cho dây chuyền khác, không bán trực tiếp. Ví dụ mạch LED, mạch driver, vỏ đèn đã lắp.
  - Thành phẩm (Finished good): sản phẩm cuối cùng nhập kho thành phẩm và bán cho khách. Ví dụ đèn bulb, đèn tube LED, đèn đường công suất cao.
  - Từ "sản phẩm" trong tài liệu này chỉ dùng cho **thành phẩm**. Khi nói chung cả ba loại thì dùng "vật phẩm".
- Nhân viên vận hành: người làm việc trong các trạm sản xuất, 1 người chỉ thuộc 1 xưởng và có thể được phân công làm ở nhiều line khác nhau. Mã HRM11 đứng ở CELL01 và CELL02 để chuẩn bị mạch pcb, linh kiện đưa vào để máy hàn, HRM12 ở CELL03 để xếp mạch vào khay chuyển sang bước tiếp theo.

## 5. Phạm vi tháng 1
- Cần làm rõ các khái niệm dữ liệu gốc của 1 nhà máy: đó là xưởng, dây chuyền, trạm, vật phẩm, nhân viên. Có danh sách xưởng, dây chuyền, trạm, vật phẩm, nhân viên
- Việc chưa làm: 
  - chi tiết nghiệp vụ của từng trạm, điều kiện đạt lỗi của trạm cũng như sản phẩm của xưởng và nhà máy
  - nghiệp vụ kho vật tư tồn, bán thành phẩm và thành phẩm nhập kho
  - nghiệp vụ lên kế hoạch sản xuất 
  - điểm danh, chấm công

## 6. Câu hỏi mở
- 1 người có thể làm việc ở nhiều trạm tùy theo đặc thù của dây chuyền. Ví dụ  liệu line hàn linh kiện có nhân viên HRM11 sẽ ở trạm CELL01, CELL02, CELL 03 do việc bôi thiếc, gắn linh kiện, hàn lò đều làm trên dây chuyền và do máy robot thực hiện, HRM11 sau khi setup hết xong sẽ là người xếp mạch chuyển sang khâu tiếp theo
- 1 LINE có thể thay đổi các trạm khác nhau không. Ví dụ thực thế LINE lắp ráp có thể lắp đèn bàn học, đèn công suất cao, mỗi loại đèn này có 1 quy trình lắp ráp khác nhau
