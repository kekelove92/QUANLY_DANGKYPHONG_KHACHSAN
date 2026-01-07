CREATE DATABASE QLSK
USE QLSK
GO

CREATE TABLE tblNhanvien
(
	MaNV int IDENTITY(1,1) Primary key,
	ChucVu nvarchar(50) CHECK (ChucVu IN (N'Quản lý', N'Nhân viên')),
	HoTen nvarchar(100) NOT NULL,
	CCCD varchar(15),
	GioiTinh nvarchar(10) CHECK (GioiTinh IN (N'Nữ', N'Nam')),
	NgaySinh date,
	SoDT varchar(15),
	NgayVaoLam date,
	Luongcoban decimal(18, 0),
	Phucap decimal(18, 0),
	TrangThai nvarchar(20) CHECK (TrangThai IN (N'Đang làm', N'Đã nghỉ', N'Nghỉ hưu', N'Nghỉ thai sản')) Default N'Đang làm',
	created_at datetime default getdate(),
	created_by varchar(32),
	updated_at datetime default getdate(),
	updated_by varchar(32),
);

CREATE TABLE tblDichvu 
(
	MaDV int IDENTITY(1,1) Primary key,
	TenDV nvarchar(100) NOT NULL,
	DonGia decimal(18, 0) NOT NULL,
	Mota nvarchar(200) NULL,
	Thue decimal(18, 0),
	LoaiDichVu nvarchar(250) CHECK (LoaiDichVu IN (N'Thuê phòng', N'Ăn uống', N'Bể bơi', N'Giải trí')),
	created_at datetime default getdate(),
	created_by varchar(32),
	updated_at datetime default getdate(),
	updated_by varchar(32) default getdate(),
);


CREATE TABLE tblPhong
(
	MaPhong int IDENTITY(1,1) primary key,
	TenPhong nvarchar(50) ,
	LoaiPhong nvarchar(50) CHECK (LoaiPhong IN (N'Phòng đơn', N'Phòng đôi')),
	DonGia decimal(18, 0),
	Tang int,
	CSVC nvarchar(50) CHECK (CSVC IN (N'Tổng thống', N'Cao cấp', N'Trung bình')),
	TrangThai nvarchar(20) CHECK (TrangThai IN (N'Đang trống', N'Đang thuê',N'Bảo trì')),
	created_at datetime default getDate(),
	created_by varchar(32),
	updated_at datetime default getDate(),
	updated_by varchar(32),
);

CREATE TABLE tblKhach
(
	MaKH int IDENTITY(1,1) Primary key,
	HoTen nvarchar(100),
	NgaySinh date,
	GioiTinh nvarchar(5) Check (GioiTinh in (N'Nữ',N'Nam')),
	CCCD varchar(15),
	SoDT varchar(15),
	Diachi nvarchar(250),
	TrangThai nvarchar(20) CHECK (TrangThai IN (N'Đặt phòng', N'Đã nhận phòng', N'Đã trả phòng')),
	created_at datetime default getdate(),
	created_by varchar(32),
	updated_at datetime default getdate(),
	updated_by varchar(32),
)



CREATE TABLE tblDangky
(
	MaDangKy int IDENTITY(1,1) Primary key,
	MaNV int references tblNhanvien(MaNV),
	MaPhong int references tblPhong(MaPhong),
	NgayDangky datetime default getDate(),
	NgayNhan datetime,
	NgayTra datetime,
	CCCD varchar(20) NOT NULL,
	HotenKH Nvarchar(100) NOT NULL,
	SDT varchar(15),
	Trangthaidat Nvarchar(50) CHECK (TrangThaidat IN (N'Đặt phòng', N'Đã nhận phòng', N'Đã trả phòng'))
);




CREATE TABLE tblHoaDon
(
	MaHD int IDENTITY(1,1) primary key,
	MaKH int references tblKhach(MaKH),
	MaNV int references tblNhanvien(MaNV),
	MaPhong int references tblPhong(MaPhong),
	Tongtien decimal(18, 0),
	TrangThai nvarchar(50) CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán')),
	Ngaynhan datetime default getDate(),
	Ngaytra datetime,
	CCCD varchar(15),
	SDT varchar(15),
	TenKH nvarchar(100),
	created_at datetime default getDate(),
	created_by varchar(32),
	updated_at datetime default getDate(),
	updated_by varchar(32),
)




CREATE TABLE tblHoaDonChiTiet
(
	MaCTHD int IDENTITY(1,1) Primary key,
	MaHD int references tblHoaDon(MaHD),
	TongTienThanhTien decimal(18, 0),
	SoLuong int,
	MaDV int references tblDichvu(MaDV),
	NgayDK date default getDate(),
	created_at datetime default getDate(),
	created_by varchar(32),
)

/*PHẦN LIÊN QUAN ĐẾN FORM TRANG CHỦ-------------------------------------------------------------*/
--Tạo view danh sách nhận phòng hôm nay
CREATE VIEW vwDangkyhomnay 
as
select	MaDangKy as [Mã đăng ký],
		Hoten as [Người đặt],
		TenPhong as [Tên phòng],
		NgayDangky as [Ngay đặt],
		NgayNhan as [Ngày nhận],
		NgayTra as [Ngày trả],
		Trangthaidat as [Trạng thái đặt]
from tblDangKy inner join tblKhach on tblDangKy.CCCD = tblKhach.CCCD
inner join tblPhong on tblDangKy.MaPhong = tblPhong.MaPhong
where cast(tblDangky.NgayNhan as Date) = CAST(GETDATE() AS DATE)

--Sửa view màn trang chủ
Create view vwDangky_homnay
as
	select * from vwDangky where cast([Ngày nhận] as Date) = CAST(GETDATE() AS DATE)


/*PHẦN LIÊN QUAN ĐẾN FORM NHÂN SỰ------------------------------------------------------------*/
--Tạo view xem danh sách nhân sự
create view vwNhansu
as
select MaNV as [Mã nhân sự],
		HoTen as [Họ và tên],
		CCCD as [CCCD],
		SoDT as [SĐT],
		Luongcoban as [Lương cơ bản],
		ChucVu as [Chức vụ],
		GioiTinh as [Giới tính],
		NgaySinh as [Ngày sinh],
		NgayVaoLam as [Ngày vào làm],
		Phucap as [Phụ cấp],
		TrangThai as [Trạng thái làm việc]
from tblNhanvien
GO
Select * from vwNhansu

--Tạo proc thêm mới nhân sự
create proc Nhansu_insert
	@Hoten Nvarchar(100),
	@Chucvu nvarchar(50),
	@CCCD varchar(12),
	@Gioitinh Nvarchar(10),
	@Ngaysinh date,
	@SDT varchar(11),
	@Ngayvaolam date,
	@luongcb decimal,
	@Phucap decimal,
	@Trangthai Nvarchar(50),
	@Created_by varchar(32),
	@Update_by varchar(32)
as
Begin
	Insert into tblNhanvien(HoTen,ChucVu,CCCD,GioiTinh,SoDT,NgaySinh,NgayVaoLam,Luongcoban,Phucap,TrangThai,created_by,updated_by)
	values 
		(@Hoten,@Chucvu,@CCCD,@Gioitinh,@SDT,@Ngaysinh,@Ngayvaolam,@luongcb,@Phucap,@Trangthai,@Created_by,@Update_by)
End
GO

--Tạo proc update nhân sự
create proc Nhansu_update
	@MaNV int,
	@Hoten Nvarchar(100),
	@Chucvu nvarchar(50),
	@CCCD varchar(12),
	@Gioitinh Nvarchar(10),
	@Ngaysinh date,
	@SDT varchar(11),
	@Ngayvaolam date,
	@luongcb decimal,
	@Phucap decimal,
	@Trangthai Nvarchar(50),
	@Update_by varchar(32)
as
Begin
	update tblNhanvien
	SET	HoTen = @Hoten,
		ChucVu = @Chucvu,
		CCCD = @CCCD,
		GioiTinh = @Gioitinh,
		NgaySinh = @Ngaysinh,
		SoDT = @SDT,
		NgayVaoLam = @Ngayvaolam,
		Luongcoban = @luongcb,
		Phucap = @Phucap,
		TrangThai = @Trangthai,
		updated_by = @Update_by
	Where MaNV = @MaNV
End
GO


--Tạo proc xóa nhân viên
create proc Nhansu_Delete
	@MaNV int
as
Begin
	Delete from tblNhanvien where MaNV = @MaNV
End
GO


/*PHẦN LIÊN QUAN ĐẾN FORM THÔNG TIN PHÒNG------------------------------------------------------------*/
--Tạo view tính tổng
create view vwPhong_Tongdoanhthu
as
	Select MaPhong, 
		SUM(Tongtien) as [Tổng doanh thu],
		COUNT(MaHD) as [Số lần thuê]
	from tblHoaDon group by MaPhong
GO

select * from vwPhong_Tongdoanhthu

--Tạo view hiển thị trên form
create view vwPhong
as
	Select tblPhong.MaPhong as [Mã phòng],
			TenPhong as [Tên phòng],
			Tang as [Tầng],
			LoaiPhong as [Loại phòng],
			DonGia as [Đơn giá],
			TrangThai as [Trạng thái],
			CSVC as [Cơ sở vật chất],
			[Tổng doanh thu], /*Cần phải sửa thêm, có thể sửa sau*/
			[Số lần thuê]
	from tblPhong left join vwPhong_Tongdoanhthu on tblPhong.MaPhong = vwPhong_Tongdoanhthu.MaPhong

GO

select * from vwPhong

--Tạo proc insert phòng
create proc Phong_insert
	@LoaiPhong Nvarchar(50),
	@Tang int,
	@Tenphong Nvarchar(50),
	@Dongia decimal,
	@Trangthai Nvarchar(50),
	@Created_by varchar(32),
	@Updated_by varchar(32),
	@CSVC Nvarchar(50)
as
Begin
	insert into tblPhong(TenPhong,LoaiPhong,Tang,DonGia,TrangThai,created_by,updated_by,CSVC)
	values
		(@Tenphong,@LoaiPhong,@Tang,@Dongia,@Trangthai,@Created_by,@Updated_by,@CSVC)
End



--Tạo proc sửa thông tin phòng
create proc Phong_update
	@Maphong int,
	@LoaiPhong Nvarchar(50),
	@Tang int,
	@Tenphong Nvarchar(50),
	@Dongia decimal,
	@Trangthai Nvarchar(50),
	@Updated_by varchar(32),
	@CSVC Nvarchar(50)
as
Begin
	update tblPhong
	SET TenPhong = @Tenphong,
		LoaiPhong = @LoaiPhong,
		Tang = @Tang,
		DonGia = @Dongia,
		TrangThai = @Trangthai,
		updated_by = @Updated_by,
		CSVC = @CSVC
	WHERE MaPhong = @Maphong
End
GO

--Tạo proc delete Phòng
Create proc Phong_Delete
	@Maphong int
as
Begin
	Delete from tblPhong where MaPhong = @Maphong
End

/*PHẦN LIÊN QUAN ĐẾN FORM THÔNG TIN DỊCH VỤ----------------------------------------------------------------------------------------------*/
--Tạo view tính tổng doanh thu của từng dịch vụ
create view vwDichvu_TongDT
as
	Select MaDV, 
		SUM(TongTienThanhTien) as [Tổng doanh thu],
		SUM(SoLuong) as [Số lần thuê]
	from tblHoaDonChiTiet  group by MaDV
GO

--Tạo view hiển thị trên form
create view vwDichvu
as
	Select tblDichvu.MaDV as [Mã dịch vụ],
			TenDV as [Tên dịch vụ],
			LoaiDichVu as [Loại dịch vụ],
			DonGia as [Giá thành],
			[Số lần thuê],
			[Tổng doanh thu]
	from tblDichvu left join vwDichvu_TongDT on tblDichvu.MaDV = vwDichvu_TongDT.MaDV
GO

--Tạo view hỗ trợ hiển thị trên form dịch vụ
create view Baocao_DV
as
select tblHoaDonChiTiet.MaDV as [Mã dịch vụ], 
		SUM(SoLuong) as [Số lượt sử dụng],
		SUM (TongTienThanhTien) as [Doanh thu Dịch vụ]
from tblHoaDonChiTiet group by tblHoaDonChiTiet.MaDV



--Tạo proc insert Dịch vụ
create proc Dichvu_insert 
	@TenDV nvarchar(100),
	@Dongia decimal,
	@LoaiDV nvarchar(250),
	@created_by varchar(32),
	@updated_by varchar(32)
as
Begin
	insert into tblDichvu(TenDV,LoaiDichVu,DonGia,created_by,updated_by)
	values
		(@TenDV,@LoaiDV,@Dongia,@created_by,@updated_by)
End


--Tạo proc update Dịch vụ
create proc Dichvu_update
	@MaDV int,
	@TenDV nvarchar(100),
	@Dongia decimal,
	@LoaiDV nvarchar(250),
	@updated_by varchar(32)
as
Begin
	update tblDichvu
	SET TenDV = @TenDV,
		LoaiDichVu = @LoaiDV,
		DonGia = @Dongia,
		updated_by = @updated_by
	WHERE MaDV = @MaDV
End

--Tạo proc xóa dịch vụ
create proc Dichvu_delete
	@MaDV int
as
Begin
	Delete from tblDichvu where MaDV = @MaDV
End


/*PHẦN LIÊN QUAN ĐẾN FORM THÔNG TIN KHÁCH HÀNG----------------------------------------------------------------------------------------------*/
--Tạo view tính tổng hóa đơn và số lần của khách hàng
create view vwKH_TongHD
as
	Select MaKH,
		COUNT(MaHD) as [Số lần thuê],
		SUM(Tongtien) as [Tổng hóa đơn]
	from tblHoadon 
	Group by MaKH

--Tạo view tính tổng số dịch vụ đã dùng
create view vwKH_SoDV
as
	Select MaKH,
		COUNT(MaDV) as [Số dịch vụ đã dùng]
	From tblHoaDonChiTiet left join tblHoaDon on tblHoaDonChiTiet.MaHD = tblHoaDon.MaHD
	Group by MaKH

--Tạo view KH hiển thị trên form
create view vwKhachhang
as
	Select tblKhach.MaKH as [Mã khách hàng],
			CCCD as [CCCD],
			HoTen as [Họ và tên],
			SoDT as [SĐT],
			GioiTinh as [Giới tính],
			TrangThai as [Trạng thái thuê],
			Diachi as [Địa chỉ],
			[Số lần thuê],
			[Số dịch vụ đã dùng],
			[Tổng hóa đơn]
	from tblKhach left join vwKH_SoDV on tblKhach.MaKH = vwKH_SoDV.MaKH
	left join vwKH_TongHD on tblKhach.MaKH = vwKH_TongHD.MaKH

--Tạo proc insert Khách hàng
Create proc Khachhang_insert
	@CCCD varchar(12),
	@Ten Nvarchar(100),
	@SDT varchar(11),
	@Gioitinh nvarchar(5),
	@Trangthai nvarchar(20),
	@Diachi nvarchar(250),
	@Created_by varchar(32),
	@Update_by varchar(32)
as
Begin
	insert into tblKhach(CCCD,HoTen,SoDT,GioiTinh,TrangThai,Diachi,created_by,updated_by)
	values
		(@CCCD,@Ten,@SDT,@Gioitinh,@Trangthai,@Diachi,@Created_by,@Update_by)
End

--Tạo proc update khách hàng
create proc Khachhang_sua
	@MaKH int,
	@CCCD varchar(12),
	@Ten Nvarchar(100),
	@SDT varchar(11),
	@Gioitinh nvarchar(5),
	@Trangthai nvarchar(20),
	@Diachi nvarchar(250),
	@Update_by varchar(32)
as
Begin
	UPDATE tblKhach
	SET CCCD = @CCCD,
		HoTen = @Ten, 
		SoDT = @SDT,
		GioiTinh = @Gioitinh,
		TrangThai = @Trangthai,
		Diachi = @Diachi,
		updated_by = @Update_by
	where MaKH = @MaKH
End

--Tạo proc xóa khách hàng
create proc Khachhang_delete
	@MaKH int
As
Begin
	Delete from tblKhach where MaKH = @MaKH
End

/*PHẦN LIÊN QUAN ĐẾN FORM THÔNG TIN ĐĂNG KÝ----------------------------------------------------------------------------------------------*/
--Tạo view hiển thị
create view vwDangky
as
	Select MaDangKy as [Mã đăng ký],
			tblDangKy.HotenKH as [Họ tên khách hàng],
			tblDangKy.MaPhong as [Mã phòng],
			tblPhong.TenPhong as [Tên phòng],
			LoaiPhong as [Loại phòng],
			tblDangKy.CCCD as [CCCD],
			tblDangKy.SDT as [SĐT],
			DonGia as [Giá thuê],
			NgayNhan as [Ngày nhận],
			NgayTra as [Ngày trả],
			Trangthaidat as [Trạng thái đặt],
			HoTen as [Nhân viên tạo]
	from tblDangKy left join tblPhong on tblDangKy.MaPhong = tblPhong.MaPhong
	left join tblNhanvien on tblDangKy.MaNV = tblNhanvien.MaNV


--Tạo view lấy danh sách phòng trống
create view vwPhong_trong
as
	select MaPhong,TrangThai
	from tblPhong where TrangThai = N'Đang trống'

create view vwPhong_trong_don
as
	Select MaPhong,TrangThai
	from tblPhong where TrangThai = N'Đang trống' and LoaiPhong = N'Phòng đơn';

create view vwPhong_trong_doi
as
	Select MaPhong,TrangThai
	from tblPhong where TrangThai = N'Đang trống' and LoaiPhong = N'Phòng đôi';

--Tạo proc insert đăng ký
create proc Dangky_insert
	@Maphong varchar(10),
	@Ngaynhan date,
	@Ngaytra date,
	@CCCD varchar(12),
	@Hoten nvarchar(100),
	@Trangthaidat nvarchar(50),
	@Username varchar(12),
	@SDT varchar(50)
as
Begin 
	DECLARE @MaNV int
	select @MaNV = MaNV from tblNhanvien where CCCD = @Username
	insert into tblDangKy(MaNV,MaPhong,NgayNhan,NgayTra,CCCD,Trangthaidat,HotenKH,SDT)
	values
		(@MaNV,@Maphong,@Ngaynhan,@Ngaytra,@CCCD,@Trangthaidat,@Hoten,@SDT)
End


--Tạo proc Sửa Dangky
create proc Dangky_update
	@MaDangKy int,
	@Maphong varchar(10),
	@Ngaynhan date,
	@Ngaytra date,
	@CCCD varchar(12),
	@Hoten nvarchar(100),
	@Trangthaidat nvarchar(50),
	@SDT varchar(50)
as
Begin 
	
	update tblDangKy
	SET	MaPhong = @Maphong,
		NgayNhan = @Ngaynhan,
		NgayTra = @Ngaytra,
		CCCD = @CCCD,
		Trangthaidat = @Trangthaidat,
		HotenKH = @Hoten,
		SDT = @SDT
	Where MaDangKy = @MaDangKy
End

--Tạo proc Xóa Dang ký
create proc Dangky_delete
	@MaDangky int
as
Begin
	Delete from tblDangKy where MaDangKy = @MaDangky
End

--Tạo proc trả phòng
create proc Traphong
		@MaDK int
as
Begin
	UPDATE tblDangKy
	SET Trangthaidat = N'Đã trả phòng'
	where MaDangKy = @MaDK
End


/*PHẦN LIÊN QUAN ĐẾN FORM Hóa đơn----------------------------------------------------------------------------------------------*/
--Tạo view hiển thị
create view vwHoadon
as
	Select MaHD as [Mã hóa đơn],
			LoaiPhong as[Loại phòng],
			tblHoaDon.MaPhong as [Mã phòng],
			Ngaynhan as [Ngày nhận],
			Ngaytra as [Ngày trả],
			tblPhong.DonGia as[ Giá thuê],
			tblHoaDon.CCCD as [CCCD],
			tblHoaDon.TenKH as [Họ tên],
			tblHoaDon.SDT as [SĐT],
			tblNhanvien.HoTen as [Nhân viên tạo],
			tblHoaDon.TrangThai as [Trạng thái thanh toán],
			Tongtien as [Tổng tiền]
	from tblHoaDon left join tblPhong on tblHoaDon.MaPhong = tblPhong.MaPhong 
	left join tblKhach on tblHoaDon.CCCD = tblKhach.CCCD
	left join tblNhanvien on tblHoaDon.MaNV = tblNhanvien.MaNV

--Tạo proc insert cho Hóa đơn
create proc Hoadon_insert
	@Maphong int,
	@Ngaynhan date,
	@Ngaytra date,
	@Username varchar(12),
	@MaNV int,
	@TrangThai nvarchar(50),
	@CCCD varchar(12),
	@SDT varchar(12),
	@Ten nvarchar(50)
as
Begin
	insert into tblHoaDon(MaPhong,CCCD,MaNV,Ngaynhan,Ngaytra,created_by,updated_by,TrangThai,SDT,TenKH)
	values
		(@Maphong,@CCCD,@MaNV,@Ngaynhan,@Ngaytra,@Username,@Username,@TrangThai,@SDT,@Ten)
End

--Tạo proc sửa hóa đơn
create proc Hoadon_update
	@MaHD int,
	@Maphong int,
	@Ngaynhan date,
	@Ngaytra date,
	@Username varchar(12),
	@MaNV int,
	@TrangThai nvarchar(50),
	@CCCD varchar(12),
	@SDT varchar(12),
	@Ten nvarchar(50)
as
Begin
	UPDATE tblHoaDon
	SET MaPhong = @Maphong,
		CCCD = @CCCD,
		MaNV = @MaNV,
		Ngaynhan = @Ngaynhan,
		Ngaytra = @Ngaytra,
		updated_by = @Username,
		TrangThai = @TrangThai,
		SDT = @SDT,
		TenKH = @Ten
	WHERE
		MaHD = @MaHD
End


--Tạo proc xóa hóa đơn
create proc Hoadon_delete
	@MaHD int
as
Begin
	Delete from tblHoaDon where MaHD = @MaHD
End

/*PHẦN LIÊN QUAN ĐẾN FORM Chi tiết Hóa đơn----------------------------------------------------------------------------------------------*/
--View hiển thị chi tiết hóa đơn
create view vwChitietHD
as
	Select	MaCTHD as [Mã CTHD],
			tblDichvu.TenDV  as [Dịch vụ],
			tblDichvu.DonGia as [Đơn giá],
			SoLuong as [Số lượng],
			TongTienThanhTien as [Thành tiền],
			MaHD as [Mã HD],
			NgayDK as [Ngày dùng]
	from tblHoaDonChiTiet left join tblDichvu on tblHoaDonChiTiet.MaDV = tblDichvu.MaDV

/*View hiển thị Tên dịch vụ tương ứng với loại dịch vụ*/
create view Dichvu_Thuephong
as
	select MaDV, TenDV
	from tblDichvu inner join tblPhong on tblDichvu.TenDV = tblPhong.TenPhong
	where LoaiDichVu = N'Thuê phòng' and tblPhong.TrangThai = N'Đang trống'

create view Dichvu_Anuong
as
	select MaDV, TenDV
	from tblDichvu where LoaiDichVu = N'Ăn uống'

create view Dichvu_Beboi
as
	select MaDV, TenDV
	from tblDichvu where LoaiDichVu = N'Bể bơi'

create view Dichvu_Giaitri
as
	select MaDV, TenDV
	from tblDichvu where LoaiDichVu = N'Giải trí'


--Tạo insert bảng chi tiết hóa đơn và hóa đơn chi tiết dịch vụ
create proc ChitietHD_insert
	@MaHD int,
	@MaDV nvarchar(50),
	@Soluong int,
	@Ngaysd date,
	@created_by varchar(32)
as
begin 
	insert into tblHoaDonChiTiet(MaHD,SoLuong,created_by,MaDV,NgayDK)
	values
		(@MaHD,@Soluong,@created_by,@MaDV,@Ngaysd)
end

--Tạo proc update chi tiết hóa đơn
create proc ChitietHD_update
	@MaCHTH int,
	@MaDV nvarchar(50),
	@Soluong int,
	@Ngaysd date
as
begin 
	update tblHoaDonChiTiet
	SET SoLuong = @Soluong,
		MaDV = @MaDV,
		NgayDK = @Ngaysd
	WHERE MaCTHD = @MaCHTH
end

--Tạo proc xóa hóa đơn chi tiết
create proc ChitietHD_delete
	@MaCTHD int
as
begin
	Delete from tblHoaDonChiTiet where MaCTHD = @MaCTHD
end


/*PHẦN LIÊN QUAN ĐẾN CÁC TRIGGER----------------------------------------------------------------------------------------------*/

--Thêm phòng thì thêm dịch vụ thuê phòng vào
Create Trigger Them_DV_Thuephong ON tblPhong
For INSERT 
AS
Begin
	Declare @TenPhong nvarchar(50)
	Declare @Dongia decimal 
	Declare @created_by varchar(50)
	Declare @updated_by varchar(50)

	Select @TenPhong = TenPhong from INSERTED
	select @Dongia = DonGia from INSERTED
	Select @created_by = created_by from INSERTED
	Select @updated_by = updated_by from INSERTED
	
	insert into tblDichvu(TenDV,LoaiDichVu,DonGia,created_by,updated_by)
	values
		(@TenPhong,N'Thuê phòng',@Dongia,@created_by,@updated_by)
End

--Trigger thêm vào chi tiết hóa đơn dịch vụ thuê phòng khi được insert hóa đơn
Create Trigger Them_ChitietHD on tblHoaDon 
AFTER INSERT 
AS
Begin
	
	Declare @MaPhong int
	Declare @Tenphong varchar(50)
	Declare @MaHD int 
	Declare @created_by varchar(50)
	Declare @Ngaynhan date
	Declare @Ngaytra date
	Declare @songay int
	Declare @DonGia decimal
	Declare @Thanhtien decimal
	Declare @MaDV int

	Select @MaHD = MaHD from INSERTED
	Select @MaPhong = MaPhong from INSERTED 
	Select @Tenphong = TenPhong from tblPhong where MaPhong = @MaPhong
	Select @MaDV = MaDV from tblDichvu where TenDV = @Tenphong
	Select @Ngaynhan = Ngaynhan from INSERTED 
	Select @Ngaytra = Ngaytra from INSERTED 
	select @DonGia = DonGia from tblPhong where MaPhong = @MaPhong
	if (@Ngaynhan = @Ngaytra)
		Begin 
			SET @songay = 1
			SET @Thanhtien = @DonGia
		End
	Else
		Begin
			Select @songay = DATEDIFF(day,@Ngaynhan, @Ngaytra)
			Select @Thanhtien = (@songay+1)*@DonGia
		End
			Select @created_by = created_by from INSERTED
			insert into tblHoaDonChiTiet(MaHD,MaDV,SoLuong,created_by,NgayDK,TongTienThanhTien)
			values
				(@MaHD,@MaDV,@songay,@created_by,@Ngaynhan,@Thanhtien)

End


--Trigger tự động tính tổng hóa đơn khi thêm từng chi tiết hóa đơn
Create Trigger TongHD_HD ON tblHoaDonChiTiet
For INSERT 
AS
Begin
	Declare @MaHD int
	Declare @TongHD decimal
	Declare @MaDV int
	Declare @Soluong int
	Declare @Dongia decimal
	Declare @LoaiDV nvarchar(50)
	Declare @MaCTHD int

	Select @MaHD = MaHD from INSERTED
	Select @MaDV = MaDV from INSERTED
	Select @Soluong = Soluong from INSERTED
	Select @LoaiDV = LoaiDichVu from tblDichvu where MaDv = @MaDV
	Select @Dongia = DonGia from tblDichvu where MaDv = @MaDV
	Select @MaCTHD = MaCTHD from INSERTED
	Update tblHoaDonChiTiet SET TongTienThanhTien = @Soluong*@Dongia
			where MaCTHD = @MaCTHD
	If Exists(Select * from tblHoaDon Where MaHD = @MaHD) 
		Begin
			Select @TongHD = Tongtien from tblHoaDon Where MaHD = @MaHD
			If @TongHD IS NULL
				Begin 
					Set @TongHD = 0
				End
			Update tblHoaDon SET Tongtien = @TongHD +  @Soluong*@Dongia
				Where MaHD = @MaHD
		End
	Else
		Begin
			RAISERROR (N'Mã hóa đơn không tồn tại', 16, 10)
			RollBack Tran
		End
End

--Trigger thêm vào bảng khách hàng thông tin khách hàng khi tạo đặt phòng
Create Trigger ThemKH_DP ON tblDangKy
After INSERT 
AS
Begin
	Declare @MaDK int
	Declare @CCCD varchar(12)
	Declare @TenKH nvarchar(50)
	Declare @SDT varchar(12)
	Declare @created_by varchar(32)
	Declare @updated_by varchar(32)

	Select @MaDK = MaDangKy from INSERTED
	Select @CCCD = CCCD from INSERTED
	Select @TenKH = HotenKH from INSERTED
	Select @SDT = SDT from INSERTED
	Select @created_by = MaNV from INSERTED
	Select @updated_by = MaNV from INSERTED

	If Exists(Select * from tblKhach Where CCCD = @CCCD)
		Begin
			/*RAISERROR (N'Khách hàng đã tồn tại', 16, 10)*/
			Return
		End
	Else
		Begin
			insert into tblKhach(CCCD,HoTen,SoDT,TrangThai,created_by,updated_by)
			values
					(@CCCD,@TenKH,@SDT,N'Đặt phòng',@Created_by,@updated_by)
		End
End


--Trigger đổi trạng thái phòng khi thêm đặt phòng
create trigger TTPhong_DP ON tblDangKy
For INSERT 
AS
Begin
	Declare @MaPhong int
	Select @MaPhong = MaPhong from INSERTED
	

	If Exists(Select * from tblPhong Where MaPhong = @MaPhong)
		Begin
			update tblPhong
			SET TrangThai = N'Đang thuê'
			where MaPhong = @MaPhong		
		End
	Else
		Begin
			RAISERROR (N'Mã phòng không tồn tại', 16, 10)
		End	
End


--Thêm trigger cập nhật trạng thái đăng ký phòng khi insert hóa đơn
create trigger TTDangky_KH_insert_HD on tblHoadon
After INSERT 
AS
Begin
	Declare @MaPhong int
	Declare @CCCD varchar(12)
	Select @MaPhong = MaPhong from INSERTED
	Select @CCCD = CCCD from INSERTED
	

	If Exists(Select * from tblDangKy Where MaPhong = @MaPhong and CCCD = @CCCD and Trangthaidat = N'Đặt phòng')
		Begin
			update tblDangKy
			SET TrangThaidat = N'Ðã nhận phòng'
			where MaPhong = @MaPhong and CCCD = @CCCD and Trangthaidat = N'Đặt phòng'	
		End
	If Exists (Select * from tblKhach where CCCD = @CCCD)
		Begin
			update tblKhach
			SET TrangThai = N'Đã nhận phòng'
			where CCCD = @CCCD	
		End
	Else
		Begin
			Return
		End	
End



--Thêm trigger xóa hóa đơn thì xóa tất cả các chi tiết hóa đơn có MaHD tương ứng
CREATE TRIGGER trg_XoaHoaDonVaChiTiet ON tblHoadon
INSTEAD OF DELETE
AS
BEGIN
    Declare @MaHD int
	Select @MaHD = MaHD from deleted
	If Exists (Select * from tblHoaDonChiTiet where MaHD = @MaHD)
		Begin
			DELETE FROM tblHoaDonChiTiet WHERE MaHD = @MaHD;
		End
	DELETE FROM tblHoaDon WHERE MaHD = @MaHD;
END;


--Thêm trigger khi ấn trả phòng thì hóa đơn tự tính là đã thanh toán và phòng khôi phục về trạng thái trống
create trigger TrangthaiHD_Phong ON tblDangKy
After UPDATE
AS
Begin
	Declare @MaPhong int
	Declare @CCCD varchar(12)
	Declare @Trangthaidat nvarchar(50)

	Select @MaPhong = MaPhong from INSERTED
	Select @CCCD = CCCD from INSERTED
	Select @Trangthaidat = Trangthaidat from INSERTED
	
	If (@Trangthaidat != N'Đã trả phòng') 
		Begin
			Return
		End

	If Exists(Select * from tblHoaDon Where MaPhong = @MaPhong and CCCD = @CCCD)
		Begin
			update tblHoaDon
			SET TrangThai = N'Đã thanh toán'
			where MaPhong = @MaPhong and CCCD = @CCCD	
		End
	If Exists(Select * from  tblPhong where  MaPhong = @MaPhong)
		Begin
			update tblPhong
			SET TrangThai = N'Đang trống'
			where MaPhong = @MaPhong
		End
	If  Exists(Select * from  tblKhach where  CCCD = @CCCD)
		Begin
			update tblKhach
			SET TrangThai = N'Đã trả phòng'
			where CCCD = @CCCD
		End
End


--Trigger thêm vào bảng khách hàng thông tin khách hàng khi tạo hóa đơn
Create Trigger ThemKH_HD ON tblHoaDon
After INSERT 
AS
Begin
	Declare @MaHD int
	Declare @CCCD varchar(12)
	Declare @TenKH nvarchar(50)
	Declare @SDT varchar(12)
	Declare @created_by varchar(32)
	Declare @updated_by varchar(32)

	Select @MAHD = MaHD from INSERTED
	Select @CCCD = CCCD from INSERTED
	Select @TenKH = TenKH from INSERTED
	Select @SDT = SDT from INSERTED
	Select @created_by = MaNV from INSERTED
	Select @updated_by = MaNV from INSERTED

	If Exists(Select * from tblKhach Where CCCD = @CCCD)
		Begin
			/*RAISERROR (N'Khách hàng đã tồn tại', 16, 10)*/
			Return
		End
	Else
		Begin
			insert into tblKhach(CCCD,HoTen,SoDT,TrangThai,created_by,updated_by)
			values
					(@CCCD,@TenKH,@SDT,N'Đặt phòng',@Created_by,@updated_by)
		End
End



/*PHẦN LIÊN QUAN ĐẾN VIEW CHO BÁO CÁO CRYSTAL REPORT----------------------------------------------------------------------------------------------*/
--Báo cáo dịch vụ
create view baocao_dichvu
as
	Select TenDV as [Dịch vụ],
			LoaiDichVu as [Loại dịch vụ],
			SoLuong as [Số lượng],
			DonGia as[Đơn giá],
			TongTienThanhTien as [Thành tiền],
			MaHD as [Mã hóa đơn],
			NgayDK as [Ngày sử dụng]
	from tblHoaDonChiTiet left join tblDichvu on tblHoaDonChiTiet.MaDV = tblDichvu.MaDV


--Xuất hóa đơn
create view vwXuathoadon
as
	Select TenKH as [Tên khách hàng],
			TenDV as [Dịch vụ],
			DonGia as [Đơn giá],
			SoLuong as [Số lượng],
			TongTienThanhTien as [Thành tiền],
			Tongtien as [Tổng tiền],
			NgayDK as [Ngày sử dụng],
			MaNV as [Mã nhân viên],
			tblHoaDonChiTiet.MaHD as [Mã hóa đơn],
			Ngaynhan as [Ngày nhận phòng],
			Ngaytra as [Ngày trả]
	from tblHoaDonChiTiet left join tblDichvu on tblHoaDonChiTiet.MaDV = tblDichvu.MaDV
	left join tblHoaDon on tblHoaDonChiTiet.MaHD = tblHoaDon.MaHD
	left join tblKhach on tblHoaDon.CCCD = tblKhach.CCCD 

