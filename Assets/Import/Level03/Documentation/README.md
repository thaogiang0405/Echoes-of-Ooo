# Bộ asset 2D Màn 3 – Lâu đài của kẻ canh giữ

Bản này chuẩn hóa năm PNG được cung cấp. File trong Sprites là ảnh rời.
File trong Atlases là năm atlas đã đóng gói lại. Có thể chọn một cách import.

| Nhóm | Kích thước |
| --- | --- |
| Ô địa hình | 64 × 64 px, 64 PPU tương đương 1 ô Grid |
| Mảng địa hình | Theo bảng Atlas-Manifest.json, giữ nguyên tỉ lệ hình |
| Cột lớn / cửa kính lớn | 128 × 256 px |
| Cổng sắt / cửa Boss | 256 × 384 px, trạng thái mở và đóng chung điểm đặt |
| Dây xích / nút đạp / sàn thang máy riêng | 32 × 64 / 64 × 32 / 256 × 64 px |
| Cụm thang máy có xích | 256 × 256 px |
| Mảnh cuối / bàn thờ | 64 × 64 / 192 × 128 px |
| Nền theo khung 2:1 | 2048 × 1024 px, cắt giữa dải nguồn |
| Nền toàn cảnh | 3072 × 512 px, giữ trọn chiều ngang dải nguồn |
| Boss | 512 × 512 px mỗi frame, 6 frame cho mỗi động tác |

Trong dự án, Unity tự cấu hình sprite trong Assets/Import/Level03/Art ở 64 PPU,
Point Filter cho pixel art, Full Rect, tắt mipmap và nén. Nếu import PNG rời
vào dự án khác, dùng Sprite (2D and UI), Single và các thiết lập trên. Cột,
cửa và bẫy đặt pivot Bottom Center. Tile, nền, vật phẩm và cưa đặt pivot Center.
Boss dùng pivot chuẩn hóa (0.5, 0.125), tương ứng đường đặt chân cách mép dưới 64 px.
Idle dùng 6 FPS, Walk và Attack dùng 8 FPS, Defeat dùng 6 FPS. Chỉ Idle và Walk lặp.

Để dùng atlas, lấy rect trong Atlas-Manifest.json. Trường y đếm từ trên,
unityY đếm từ dưới để cắt bằng Unity. Tám mảng TerrainModules giữ nguyên kiến
trúc trải qua nhiều ô như tường, cầu và dốc. Các ô 64 × 64 là lát cắt nguồn,
cần chọn mép ghép phù hợp khi vẽ Tilemap. Các nền toàn cảnh giữ viền gốc,
vì vậy cần kiểm tra đường nối nếu dùng chế độ cuộn lặp.

File nguồn vẫn ở Resources/GuardianCastle. Bộ hình chuẩn hóa được chuẩn bị
riêng trong Art để dùng khi dựng màn.

Để vẽ nền có va chạm, khối nổi hoặc bệ mỏng bằng Tile Palette, dùng
Castle_TileSheet_64px.png và xem [hướng dẫn vẽ nền và bệ nổi](Castle-Tile-Palette.md).
