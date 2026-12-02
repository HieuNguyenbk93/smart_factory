# Tổng quan về nhà máy rạng đông tìm hiểu được

## Cấp xưởng
- Xưởng LED, Điện tử & Thiết bị chiếu sáng: Chuyên gia công bo mạch điện tử (bảng mạch gắn chip LED và mạch nguồn Driver) và lắp ráp các dòng đèn LED dân dụng/công nghiệp (LED Bulb, Tube, Downlight, đèn pha...).
- Xưởng Sản xuất Thiết bị thông minh (Smart Home/IoT): Chuyên làm các sản phẩm tích hợp vi điều khiển, module kết nối không dây (BLE, Wi-Fi) như công tắc cảm ứng, cảm biến, ổ cắm thông minh và đèn điều khiển qua app. Xưởng này đòi hỏi thêm các công đoạn nạp firmware và kiểm tra kết nối sóng.
- Xưởng Phụ trợ (Cơ khí – Nhựa – Thủy tinh): Ép nhựa làm vỏ đèn/chao đèn, dập nhôm làm đế tản nhiệt, đúc vỏ đèn pha để cung cấp bán thành phẩm cho hai xưởng trên.

## Dây chuyền
1. Dây chuyền sản xuất mạch điện tử (SMT & DIP Line): Biến bảng mạch trống (PCB) và linh kiện rời thành 2 bán thành phẩm quan trọng nhất của đèn là LED Module (bảng mạch chứa các hạt chip LED phát sáng) và LED Driver (bộ nguồn chuyển đổi điện áp)
2. Dây chuyền lắp ráp hoàn thiện (Final Assembly Line): Lấy LED Module + LED Driver + Vỏ đèn/Tản nhiệt từ kho bán thành phẩm để lắp thành chiếc đèn hoàn chỉnh, thử nghiệm độ bền và đóng gói. Mỗi dòng đèn có sản lượng lớn sẽ có dây chuyền riêng (ví dụ: Line lắp ráp LED Bulb tự động, Line lắp ráp đèn Downlight)

## Cấp trạm

**Nhóm A**: Các trạm trên Dây chuyền làm mạch (SMT & DIP)

1. Trạm 1 – In kem thiếc (Solder Paste Printing): Máy tự động quét một lớp thiếc hàn mỏng lên các vị trí chân linh kiện trên bảng mạch PCB trống.
2. Trạm 2 – Gắn chip bề mặt (SMT Pick & Place): Cánh tay robot tốc độ cao gắp các linh kiện dán siêu nhỏ (hạt chip LED, điện trở dán, IC...) đặt chính xác lên lớp kem thiếc.
3. Trạm 3 – Hàn lò đối lưu (Reflow Soldering): Bảng mạch chạy qua lò nhiệt độ cao làm chảy kem thiếc, cố định chặt chip LED và linh kiện dán lên mạch.
4. Trạm 4 – Kiểm tra quang học tự động (AOI - Automated Optical Inspection): Camera độ phân giải cao chụp ảnh mạch để phát hiện lỗi lệch chip, thiếu thiếc, chập mạch.
5. Trạm 5 – Cắm linh kiện xuyên lỗ (DIP / THT Insertion): Công nhân hoặc máy cắm tự động gắn các linh kiện có chân dài, kích thước lớn (tụ điện hóa, cuộn cảm, biến áp của bộ nguồn Driver) xuyên qua lỗ trên bảng mạch.
6. Trạm 6 – Hàn nhúng / Hàn sóng (Wave Soldering): Bảng mạch đi qua bể thiếc nóng chảy để hàn toàn bộ chân linh kiện cắm ở mặt dưới, sau đó công nhân cắt chân thừa và kiểm tra mạch nguồn (ICT/FCT)


**Nhóm B**: Các trạm trên Dây chuyền lắp ráp đèn hoàn chỉnh (Ví dụ: Đèn LED Bulb)

1. Trạm 1 – Bôi keo tản nhiệt & Gắn LED Module: Bôi keo tản nhiệt lên đế nhôm của thân đèn rồi ép chặt bảng mạch LED Module vào để đảm bảo đèn thoát nhiệt tốt khi sáng.
2. Trạm 2 – Lắp bộ nguồn (Driver) & Hàn dây: Đưa mạch nguồn Driver vào bên trong thân đèn, hàn nối dây điện từ Driver lên LED Module và xuống phần đui đèn.
3. Trạm 3 – Ép đui đèn & Tán tán sáng (Chụp đèn): Máy ép chặt đui xoáy (E27) vào thân đèn, sau đó bôi keo silicon và chụp phần nắp nhựa tán sáng lên trên.
4. Trạm 4 – Thử sáng & Kiểm tra thông số điện (Electrical & Lighting Test): Cấp điện cho đèn sáng thử; thiết bị đo tự động kiểm tra công suất (W), hệ số công suất, dòng điện, độ nhấp nháy và kiểm tra cách điện cao áp để đảm bảo an toàn.
5. Trạm 5 – Luyện đèn (Aging Test): Đây là công đoạn cực kỳ đặc trưng của ngành đèn. Đèn được cắm lên các giàn chạy thử liên tục (thường từ 2 đến 24 giờ tùy dòng đèn) trong điều kiện bật/tắt luân phiên hoặc điện áp cao. Mục đích là để loại bỏ sớm các sản phẩm bị "chết yểu" do lỗi linh kiện hoặc mối hàn yếu trước khi xuất xưởng.
6. Trạm 6 – In laser & Đóng gói (Laser Marking & Packing): Máy khắc laser in thông số kỹ thuật, ngày sản xuất/mã lô lên thân đèn; công nhân kiểm tra ngoại quan lần cuối (vết xước, bẩn), bỏ đèn vào hộp giấy và đóng thùng carton