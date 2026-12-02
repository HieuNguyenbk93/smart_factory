# Đặt vấn đề với bài toàn nhà máy thông minh

## 1. Bối cảnh
Nhà máy hiện sản xuất bóng đèn LED và thiết bị điện tử đang quản lý thông tin nhà máy, các xưởng, các dây chuyền, nhân viên bằng sổ tay và file excel. Kế hoạch sản xuất, vật tự, hiện trạng của line sản xuất, nhân viên phụ trách trong ca đều được ghi chép trong sổ, việc sắp xếp sản xuất loại đèn, loại mạch nào phụ thuộc vào kinh nghiệm và sắp xếp của người quản lý chưa có cách sắp xếp để tối ưu hiệu suất. Việc nâng cao năng suất cũng do đánh giá của con người khi có tác động cải tiến chứ chưa có số liệu cụ thể (trên đây là giả định của tôi về 1 nhà máy sản xuất bóng đèn thiết bị điện kiểu như rạng động)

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
- Nhà máy(Site): là 1 cơ sở sản xuất được đặt ở 1 vị trí địa lý cụ thể bao gồm kho vật tư, kho thành phẩm, các xưởng sản xuất.
- Xưởng (Area): phân khu chức năng sản xuất trong nhà máy (Ví dụ nhà máy rạng động có xưởng LED, xưởng thiết bị smart, xưởng phích nước ...)
- Dây chuyền (Line): tạo ra sản phẩm hoặc bán thành phầm khi sản xuất, 1 xưởng có nhiều dây chuyền, 1 dây chuyền được tạo ra từ nhiều trạm sản xuất. Ví dụ trong xưởng LED sẽ có line smt để làm công đoạn hàn linh kiện dán, line hàn link kiện cắm, bán thành phẩm mạch led, mạch driver sẽ tập trung ở trạm lắp ráp, lắp ráp xong sẽ sang thử sáng, và sang line luyện đèn trước khi đóng gói sản phẩm.
- Trạm sản xuất (Workstation): điểm làm 1 công việc nhở nhất trên dây chuyền. Ví dụ dây chuyền làm mạch có các trạm: bôi kem thiếc, gắn linh kiện dán, hàn lò đối lưu, kiểm tra quang học, cắm linh kiện, hàn sóng. 
- Sản phẩm: là đầu ra của dây chuyền có thể là sản phẩm thật hoặc bán thành phẩm
- Nhân viên vận hành: người làm việc trong các trạm sản xuất

## 5. Phạm vi tháng 1
- Cần làm rõ các khái niệm dữ liệu gốc của 1 nhà máy: đó là xưởng, dây truyền, trạm, sản phẩm. Thêm sửa xóa dữ liệu gốc độc lập này ở các bảng
- 3 việc chưa làm: 
  - chi tiết nghiệp vụ của từng trạm, điều kiện đạt lỗi của trạm cũng như sản phẩm của xưởng và nhà máy
  - nghiệp vụ kho vật tư tồn, bán thành phẩm và thành phẩm nhập kho
  - nghiệp vụ lên kế hoạch sản xuất 

## 6. Câu hỏi mở
> phần này tôi giữ nguyên so với lần làm bài trước
- Về việc nhập kho các thành phẩm, ví dụ dây chuyền sản xuất mạch nguồn riêng, mạch led riêng, 2 thành phầm này đưa vào làm nguyên liệu cho dây chuyền lắp hoàn thiện bóng đèn. Việc này trong quản lý làm thế nào để tiếp nối các dây chuyền
- Trong thực thế có khi nào thay đổi các bước trong dây chuyền không. Về mặt nghiệp vụ nên để cập nhật quy trình hay tạo mới quy trình
- Trạm sản xuất trong quy trình thực tế là gì
