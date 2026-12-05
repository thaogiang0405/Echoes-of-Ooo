# Màn 3 – Lâu đài của kẻ canh giữ

Bộ PNG dùng bảng màu đá tím, ánh cyan của lời nguyền và vàng ấm ở đoạn kết.
Kích thước nền lấy từ ảnh Sky_Moon và hai ảnh Church trong nhóm BACKGROUND
của Level01_Graveyard. Các ảnh đó có canvas 768 × 416 px và import ở 100 PPU.

| Thư mục | Nội dung và thông số |
| --- | --- |
| 01_Backgrounds | Cổng lâu đài, hành lang, phòng Boss và phòng Boss sau giải nguyền. Mỗi nền là 768 × 416 px, 100 PPU, pivot giữa. |
| 02_Castle_Tileset | Một spritesheet đã cắt sẵn gồm 47 tile nền và 4 tile bệ mỏng, kèm 8 mảng kiến trúc nguyên khối. Tile 64 × 64 px, 64 PPU, 1 ô Grid. Tile-Guide.png giải thích công dụng từng nhóm. |
| 03_Obstacles_And_Mechanisms | Gai, cưa, thang máy, xích, công tắc, pháo, đạn, điểm lưu, phong ấn và đạo cụ đoạn kết. Gai 128 × 64, cưa 128 × 128, nút 64 × 32, sàn thang máy 256 × 64 và frame pháo 192 × 128 px, 64 PPU. |
| 04_Environment_Props | Cột nguyên/gãy, kính màu, cổng, cửa Boss, cờ, tượng, ngai, đuốc, đèn chùm và nội thất. Cửa 256 × 384; cột và cửa kính lớn 128 × 256 px, 64 PPU. |
| 05_Guardian_Boss | 24 frame 512 × 512 px, 64 PPU, gồm Idle, Walk, Attack và Defeat (6 frame mỗi động tác), kèm hiệu ứng chém, đạn, báo đòn và giải nguyền. |

Asset-Manifest.json ghi chính xác kích thước và pivot cho từng PNG.
Boss đặt pivot (0.5, 0.125). Idle 6 FPS và Walk 8 FPS có lặp; Attack 8 FPS
và Defeat 6 FPS chạy một lần. Bốn frame pháo giữ cùng canvas và chân đế;
dùng Fire_01 làm tư thế nghỉ, sau đó phát các frame bắn, rồi trở lại Fire_01.

Trong dự án Unity, ảnh nằm dưới Assets/Import/Level03/Art. Trình import chọn
Multiple cho spritesheet và Point cho pixel art. Để tạo hai cọ,
chạy Tools → Level 03 → Create Castle Tile Palette. Hướng dẫn thiết lập collider
nền và Platform Effector nằm trong thư mục tileset.

Phông nền mới dùng ImageGen tích hợp, dựa trên phong cách của bộ lâu đài đã gửi.
Pháo và đạn lấy từ bộ hình Scene 1, đóng canvas lại ở 64 PPU. Tile, nội thất và
Boss giữ kiểu dáng gốc của bộ lâu đài. Các ảnh nền dùng theo khu vực, chưa được
thiết kế để lặp mép. Khi bố trí, chỉnh scale camera hoặc SpriteRenderer theo
chiều cao màn, vì PPU của nền và của tile khác nhau.

Bộ trang trí bổ sung cho sân ngoài, hành lang và phòng Boss nằm trong
`Art/DecorationObjects`. Xem [hướng dẫn đặt vật](Castle-Decoration-Objects.md).
