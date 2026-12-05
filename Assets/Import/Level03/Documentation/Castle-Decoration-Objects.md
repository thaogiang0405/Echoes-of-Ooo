# Vật trang trí Màn 3

Các PNG rời nằm trong `Assets/Import/Level03/Art/DecorationObjects`. Mỗi ảnh có
nền alpha và nhập ở 64 PPU. Một ô Grid tương đương 64 px ở Scale (1, 1, 1).
`Decoration-Manifest.json` trong ZIP ghi cả kích thước canvas lẫn phần hình nhìn
thấy, vì hình có thể hẹp hơn canvas để giữ tỉ lệ.

| Thư mục | Vị trí đề xuất | Ví dụ kích thước |
| --- | --- | --- |
| Courtyard | Đặt bụi gai và đá vụn sát chân tường, chậu và thùng ở cạnh cổng, dây leo phía dưới mép đá. | Bụi gai 64 × 32 px, hàng rào 128 × 96 px. |
| GreatHall | Gắn đèn, cờ và khiên giữa các nhịp cột. Đặt bàn, sách và bộ giáp ở mép phòng. | Thảm 192 × 32 px, bộ giáp 96 × 160 px. |
| BossArena | Dồn đài đá, nến và bia rune về hai bên. Chừa khoảng trống giữa phòng cho đường né và dấu báo đòn. | Bệ đá 128 × 64 px, trụ rune 96 × 160 px. |

Kéo PNG từ Project vào Scene, sau đó gom GameObject vào `DecorationObjects`
trong Hierarchy. Đặt **Sprite Renderer → Sorting Layer** là `Decoration` hoặc
`Props_Back` tùy vật nằm trước hay sau nhân vật. Giữ Scale nhóm cha bằng 1
để mỗi vật có thể chỉnh riêng.

- Vật đặt đất lấy điểm đặt giữa đáy, đặt lên mặt sàn.
- Tên `Wall_` có điểm đặt giữa hình, dùng để căn trên tường.
- Tên `Hang_` có điểm đặt giữa cạnh trên, dùng để móc dưới trần hoặc mép bệ.

Nền và đồ trang trí dùng bảng màu tím đá, vàng ấm và cyan của lâu đài hiện có.
Ảnh nguồn được tạo bằng ImageGen. Bản sprite bàn giao dùng để đặt trang trí,
vì vậy không có collider tự sinh.
