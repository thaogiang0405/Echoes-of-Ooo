# Vẽ nền và bệ nổi Màn 3

Bộ sàn dùng viền tím sáng ở mặt đi, thân đá tối và đáy mảnh. Mỗi PNG là
64 × 64 px, 64 PPU, pivot giữa.

**Castle_TileSheet_64px.png** chứa 51 sprite đã cắt sẵn. Nếu muốn ghép từng ô,
kéo cả ảnh vào Tile Palette và chọn sprite theo **Tile-Guide.png**.
Ba hàng trên–thân–đáy dùng cho khối nhiều ô. Nhóm sàn một hàng dùng cho sàn
đặc cao một ô Grid, còn nhóm bệ mỏng có phần trong suốt bên dưới.

## Unity

1. Chạy **Tools → Level 03 → Create Castle Tile Palette**. Mở **Window → 2D → Tile Palette**
   rồi chọn **Guardian Castle Terrain**.
2. Dùng **Castle Ground** để tô mọi ô đặc. Bạn có thể tô nền liền, địa hình nhiều hàng,
   tường, khối treo hoặc đảo nổi. Tile tự chọn mặt trên, thân, đáy, mép và góc theo ô lân cận.
3. Dùng **Castle One-Way Platform** trên một Tilemap riêng. Kéo một hàng ngang, tile tự đặt
   đầu trái, thân, đầu phải. Một ô đơn sẽ dùng sprite Solo.
4. Đặt Grid Cell Size (1, 1, 0), Tile Anchor (0.5, 0.5, 0). Với nhân vật hiện có, đặt
   cả hai Tilemap ở layer Ground. Tilemap nền dùng Tilemap Collider 2D.
   Tilemap bệ mỏng dùng Tilemap Collider 2D + Platform Effector 2D, bật Used By Effector
   trên collider và Use One Way trên effector. Nếu muốn bệ nổi đặc, dùng Castle Ground.
5. Đặt tường nền trang trí trên Tilemap khác để hình nền và địa hình không trộn quy tắc ghép.

Bản ZIP spritesheet có ảnh và file .meta để Unity giữ nguyên vùng cắt.
**Preview.png** minh họa sàn dài và khối nổi; **TerrainModules** dùng để đặt
trang trí nguyên mảng.
