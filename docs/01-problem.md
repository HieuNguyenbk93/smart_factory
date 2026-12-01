# Đặt vấn đề với bài toàn nhà máy thông minh

## 1. Bối cảnh
Nhà máy hiện sản xuất bóng đèn LED và thiết bị điện tử đang quản lý thông tin nhà máy, các xưởng, các dây chuyền, nhân viên bằng sổ tay và file excel. Kế hoạch sản xuất, vật tự, hiện trạng của line sản xuất, nhân viên phụ trách trong ca đều được ghi chép trong sổ, việc sắp xếp sản xuất loại đèn, loại mạch nào phụ thuộc vào kinh nghiệm và sắp xếp của người quản lý chưa có cách sắp xếp để tối ưu hiệu suất. Việc nâng cao năng suất cũng do đánh giá của con người khi có tác động cải tiến chứ chưa có số liệu cụ thể (trên đây là giả định của tôi về 1 nhà máy sản xuất bóng đèn thiết bị điện kiểu như rạng động)

## 2. Vấn đề
Hệ thống này sẽ giải quyết được các vấn đề sau:
- Thống kê được sản lượng, vật tư tồn kho trên hệ thống để người dùng không còn phải quản lý bằng excel đơn lẻ
- Quản lý được quy trình sản xuất, từ đó có thể đưa số liệu so sánh khi cải tiến quy trình, từ đó có thể giúp đưa quyết định tối ưu hơn năng lực sản xuất
- Nhân viên vận hành quy trình nắm được hiện trạng công việc của mình khi tiếp nhận ca làm việc, kịp thời báo hoặc xử lý khi có vấn đề như lỗi máy, lỗi công đoạn hoặc thiếu vật tư

## 3. Người dùng
- Quản lý dây chuyền: quản lý dây chuyền, các ca làm việc trong dây chuyền của mình
- Nhân viên vận hành dây chuyền: nắm được trạng thái dây chuyền mình làm việc
- Quản lý bộ phận kho: biết được vật tư tồn kho, sản phẩm nhập kho
- Quản lý nhà máy: quản lý được toàn bộ hoạt động của nhà máy

## 4. Đối tượng
- Nhà máy: bao gồm kho vật tư, kho thành phẩm, các dây chuyền sản xuất
- Dây chuyền: bao gồm các công đoạn để sản xuất. Đầu vào sẽ là 1 hoặc nhiều vật tư, đầu ra sẽ là 1 thành phẩm nào đó, thành phẩm này có thể dùng cho dây chuyền tiếp hoặc là sản phẩm đóng gói nhập kho
- Trạm sản xuất: tôi chưa có khái niệm hay giả định nào về trạm sản xuất
- Sản phẩm: là đầu ra của dây chuyền sẽ được nhập kho sau khi test đạt chất lượng
- Nhân viên vận hành: người quản lý dây chuyền sản xuất, cần nắm được trạng thái, thông tin của từng công đoạn trong dây chuyền

## 5. Phạm vi tháng 1
- Cần làm rõ nghiệp vụ quản lý của phần mềm, có tài liệu và luồng xử lý dữ liệu, thiết kế có khả năng mở rộng, tích hợp được các nghiệp vụ liên quan đến vision sau này
- 3 việc chưa làm: 
  - áp dụng các pattern code để tối ưu code, dễ bảo trì mở rộng
  - phân quyền hệ thống
  - các xử lý ngầm của hệ thống và thiết kế độ tin cậy của hệ thống

## 6. Câu hỏi mở
- Về việc nhập kho các thành phẩm, ví dụ dây chuyền sản xuất mạch nguồn riêng, mạch led riêng, 2 thành phầm này đưa vào làm nguyên liệu cho dây chuyền lắp hoàn thiện bóng đèn. Việc này trong quản lý làm thế nào để tiếp nối các dây chuyền
- Trong thực thế có khi nào thay đổi các bước trong dây chuyền không. Về mặt nghiệp vụ nên để cập nhật quy trình hay tạo mới quy trình
- Trạm sản xuất trong quy trình thực tế là gì