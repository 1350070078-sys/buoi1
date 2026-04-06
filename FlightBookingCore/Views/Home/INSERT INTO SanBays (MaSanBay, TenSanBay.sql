INSERT INTO SanBays (MaSanBay, TenSanBay, ThanhPho) VALUES ('HAN', N'Nội Bài', N'Hà Nội');
INSERT INTO SanBays (MaSanBay, TenSanBay, ThanhPho) VALUES ('SGN', N'Tân Sơn Nhất', N'Hồ Chí Minh');
INSERT INTO SanBays (MaSanBay, TenSanBay, ThanhPho) VALUES ('DAD', N'Đà Nẵng', N'Đà Nẵng');

INSERT INTO ChuyenBays (MaSanBayDi, MaSanBayDen, NgayGioKhoiHanh, GiaVe, SoGheTrong)
VALUES ('HAN', 'SGN', '2026-06-01 08:00:00', 1500000, 50);

INSERT INTO ChuyenBays (MaSanBayDi, MaSanBayDen, NgayGioKhoiHanh, GiaVe, SoGheTrong)
VALUES ('SGN', 'HAN', '2026-06-01 20:00:00', 1200000, 30);