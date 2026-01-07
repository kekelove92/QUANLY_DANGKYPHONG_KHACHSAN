# PHẦN MỀM QUẢN LÝ ĐĂNG KÝ PHÒNG KHÁCH SẠN

## 📋 TỔNG QUAN DỰ ÁN

Đây là phần mềm quản lý khách sạn được phát triển bằng **C# Windows Forms** với **SQL Server** làm cơ sở dữ liệu. Phần mềm hỗ trợ quản lý toàn diện các hoạt động của khách sạn bao gồm: đặt phòng, quản lý khách hàng, hóa đơn, dịch vụ, phòng và nhân sự.

### Thông tin kỹ thuật
- **Ngôn ngữ lập trình**: C# (.NET Framework 4.7.2)
- **IDE**: Visual Studio 2022 (Version 17.14)
- **Cơ sở dữ liệu**: SQL Server (SQLEXPRESS01)
- **Tên Database**: QLKS
- **Framework UI**: Windows Forms
- **Công cụ báo cáo**: Crystal Reports 13.0

---

## 🏗️ CẤU TRÚC DỰ ÁN

```
Phan mem_IT09_N15_De05/
│
├── QUANLY_DANGKYPHONG_KHACHSAN/          # Thư mục chính của ứng dụng
│   ├── bin/                              # File thực thi sau khi build
│   ├── obj/                              # File object tạm thời
│   ├── Properties/                       # Cấu hình project
│   ├── Reports/                          # Báo cáo Crystal Reports
│   │   ├── rptBaocaodichvu.rpt          # Báo cáo dịch vụ
│   │   └── rptXuathoadon.rpt            # Báo cáo xuất hóa đơn
│   │
│   ├── Program.cs                        # Entry point của ứng dụng
│   ├── GlobalFunction.cs                 # Class chứa các hàm toàn cục
│   ├── App.config                        # File cấu hình ứng dụng
│   │
│   ├── frmDangnhap.cs                   # Form đăng nhập
│   ├── frmBack.cs                       # Form chính (MDI Container)
│   ├── frmTrangchu.cs                   # Form trang chủ
│   ├── frmKhoitao.cs                    # Form khởi tạo nhân viên đầu tiên
│   │
│   ├── frmDatphong.cs                   # Form đặt phòng
│   ├── frmKhachhang.cs                  # Form quản lý khách hàng
│   ├── frmPhong.cs                      # Form quản lý phòng
│   ├── frmHoadon.cs                     # Form quản lý hóa đơn
│   ├── frmChitietHD.cs                  # Form chi tiết hóa đơn
│   ├── frmDichvu.cs                     # Form quản lý dịch vụ
│   ├── frmNhansu.cs                     # Form quản lý nhân sự
│   │
│   ├── frmBaocaoDichvu.cs               # Form báo cáo dịch vụ
│   ├── frmXuathoadon.cs                 # Form xuất hóa đơn
│   └── frmXuhuongdungDV.cs              # Form xu hướng sử dụng dịch vụ
│
├── Picture/                              # Thư mục chứa hình ảnh
│   └── Picture_1.jpg
│
└── QUANLY_DANGKYPHONG_KHACHSAN.sln      # Solution file
```

---

## 🎯 CHỨC NĂNG CHÍNH

### 1. **Quản lý Đăng nhập & Bảo mật**
- **Form**: `frmDangnhap.cs`
- Xác thực nhân viên qua CCCD
- Mật khẩu mặc định = CCCD
- Tự động hiển thị nút đăng ký nếu chưa có nhân viên nào trong hệ thống
- Form khởi tạo nhân viên đầu tiên (`frmKhoitao.cs`)

### 2. **Trang chủ Dashboard**
- **Form**: `frmTrangchu.cs`
- Hiển thị danh sách đặt phòng trong ngày
- Sử dụng View: `vwDangky_homnay`

### 3. **Quản lý Đặt phòng**
- **Form**: `frmDatphong.cs`
- **Chức năng**:
  - Đặt phòng mới
  - Sửa thông tin đặt phòng
  - Xóa đặt phòng
  - Tìm kiếm đặt phòng
  - Tạo hóa đơn từ đặt phòng
  - Trả phòng
  - Tự động tính tiền dựa trên số ngày ở
  - Lọc phòng theo loại phòng
  - Hiển thị đơn giá tự động khi chọn phòng

### 4. **Quản lý Khách hàng**
- **Form**: `frmKhachhang.cs`
- **Chức năng**:
  - Thêm khách hàng mới
  - Sửa thông tin khách hàng
  - Xóa khách hàng
  - Tìm kiếm khách hàng
  - Reload danh sách

### 5. **Quản lý Phòng**
- **Form**: `frmPhong.cs`
- **Chức năng**:
  - Thêm phòng mới
  - Sửa thông tin phòng
  - Xóa phòng
  - Tìm kiếm phòng
  - Quản lý loại phòng, đơn giá, trạng thái

### 6. **Quản lý Hóa đơn**
- **Form**: `frmHoadon.cs`, `frmChitietHD.cs`
- **Chức năng**:
  - Tạo hóa đơn mới
  - Sửa hóa đơn
  - Xóa hóa đơn
  - Tìm kiếm hóa đơn
  - Xem chi tiết hóa đơn
  - Lọc theo loại phòng

### 7. **Quản lý Dịch vụ**
- **Form**: `frmDichvu.cs`
- **Chức năng**:
  - Thêm dịch vụ mới
  - Sửa thông tin dịch vụ
  - Xóa dịch vụ
  - Tìm kiếm dịch vụ

### 8. **Quản lý Nhân sự**
- **Form**: `frmNhansu.cs`
- **Chức năng**:
  - Thêm nhân viên mới
  - Sửa thông tin nhân viên
  - Xóa nhân viên
  - Tìm kiếm nhân viên

### 9. **Báo cáo & Thống kê**
- **Form**: `frmBaocaoDichvu.cs`, `frmXuathoadon.cs`, `frmXuhuongdungDV.cs`
- **Chức năng**:
  - Báo cáo dịch vụ (Crystal Reports)
  - Xuất hóa đơn (Crystal Reports)
  - Thống kê xu hướng sử dụng dịch vụ

---

## 🔧 CLASS GLOBALFUNCTION - CÁC HÀM TOÀN CỤC

File `GlobalFunction.cs` chứa các hàm tiện ích được sử dụng xuyên suốt ứng dụng:

### Kết nối Database
```csharp
public string strcnn = @"Data Source=.\SQLEXPRESS01;Initial Catalog=QLKS;Integrated Security=True";
public bool KetnoiCSDL()
```

### Hiển thị dữ liệu
- `HienthiDLtrenDTGV()` - Hiển thị dữ liệu lên DataGridView với auto-resize thông minh
- `HienthiDulieutrenComboBox()` - Load dữ liệu vào ComboBox

### Kiểm tra dữ liệu
- `KiemtraDl_Sothuc()` - Kiểm tra số thực
- `KiemtraDL_Decimal()` - Kiểm tra decimal
- `KiemtraDL_SoNguyen()` - Kiểm tra số nguyên
- `KiemtrDL_Ngaythang()` - Kiểm tra ngày tháng
- `KiemtrDL_Trunglap()` - Kiểm tra trùng lặp (text)
- `KiemtrDL_Trunglapint()` - Kiểm tra trùng lặp (int)
- `KiemtraDL_Tontai()` - Kiểm tra dữ liệu tồn tại

### Thao tác dữ liệu
- `XoaDL()` - Xóa dữ liệu qua Stored Procedure
- `DemSoDong()` - Đếm số dòng trong bảng
- `Tong_groupby()` - Tính tổng theo group

### Singleton Pattern
```csharp
private static Global_Function _instance;
public static Global_Function Instance
```

---

## 🗄️ CẤU TRÚC CƠ SỞ DỮ LIỆU (DỰ ĐOÁN)

Dựa trên code, database `QLKS` có các bảng sau:

### Bảng chính:
1. **tblNhanvien** - Nhân viên
   - CCCD (Primary Key, dùng làm username & password)
   - Các thông tin nhân viên khác

2. **tblKhachhang** - Khách hàng
   - Thông tin khách hàng

3. **tblPhong** - Phòng
   - MaPhong
   - LoaiPhong
   - DonGia
   - TrangThai

4. **tblDangky** - Đăng ký phòng
   - Thông tin đặt phòng
   - Ngày bắt đầu, ngày kết thúc
   - Số ngày ở
   - Thành tiền

5. **tblHoadon** - Hóa đơn
   - MaHD
   - Thông tin hóa đơn

6. **tblDichvu** - Dịch vụ
   - MaDV
   - Thông tin dịch vụ

### View:
- **vwDangky_homnay** - View hiển thị đặt phòng hôm nay

---

## ⚙️ HƯỚNG DẪN CÀI ĐẶT

### Yêu cầu hệ thống:
- Windows 7 trở lên
- .NET Framework 4.7.2 hoặc cao hơn
- SQL Server 2012 trở lên
- Crystal Reports Runtime 13.0
- Visual Studio 2017 trở lên (để phát triển)

### Các bước cài đặt:

#### 1. Cài đặt SQL Server
```
- Cài đặt SQL Server (SQLEXPRESS hoặc phiên bản khác)
- Tạo instance tên: SQLEXPRESS01 (hoặc sửa connection string trong GlobalFunction.cs)
```

#### 2. Tạo Database
```sql
-- Tạo database QLKS
-- Import schema và dữ liệu mẫu (nếu có file .sql)
-- Hoặc chạy ứng dụng lần đầu để tự động tạo cấu trúc
```

#### 3. Cấu hình Connection String
Mở file `GlobalFunction.cs` và sửa connection string nếu cần:
```csharp
public string strcnn = @"Data Source=.\SQLEXPRESS01;Initial Catalog=QLKS;Integrated Security=True";
```

#### 4. Cài đặt Crystal Reports
- Download và cài đặt Crystal Reports for Visual Studio
- Version: 13.0.4000.0

#### 5. Build và chạy ứng dụng
```
- Mở file QUANLY_DANGKYPHONG_KHACHSAN.sln bằng Visual Studio
- Build Solution (Ctrl + Shift + B)
- Chạy ứng dụng (F5)
```

---

## 🚨 LƯU Ý QUAN TRỌNG

### 1. **Bảo mật**
> [!WARNING]
> - Mật khẩu mặc định = CCCD của nhân viên (không an toàn cho production)
> - Nên thêm mã hóa mật khẩu (hash) trước khi triển khai thực tế
> - Connection string đang dùng Integrated Security (Windows Authentication)

### 2. **Database Connection**
> [!IMPORTANT]
> - Kiểm tra tên SQL Server instance: `.\SQLEXPRESS01`
> - Nếu SQL Server của bạn có tên khác, sửa trong `GlobalFunction.cs`
> - Đảm bảo SQL Server Service đang chạy
> - Kiểm tra firewall nếu kết nối từ xa

### 3. **Crystal Reports**
> [!CAUTION]
> - Phải cài đặt Crystal Reports Runtime đúng version (13.0.4000.0)
> - File .rpt trong thư mục Reports cần được copy vào thư mục output
> - Kiểm tra thuộc tính "Copy to Output Directory" = "PreserveNewest"

### 4. **Khởi tạo lần đầu**
> [!NOTE]
> - Lần chạy đầu tiên, nếu chưa có nhân viên nào, nút "Đăng ký" sẽ hiện ra
> - Phải tạo ít nhất 1 nhân viên để có thể đăng nhập
> - Form `frmKhoitao.cs` chỉ hiện khi bảng tblNhanvien rỗng

### 5. **Platform Target**
> [!IMPORTANT]
> - Debug mode: Platform target = x64
> - Release mode: Platform target = AnyCPU
> - Nếu gặp lỗi BadImageFormatException, kiểm tra platform target

### 6. **Stored Procedures**
> [!NOTE]
> - Hàm `XoaDL()` sử dụng Stored Procedures
> - Cần tạo các stored procedures tương ứng trong database
> - Tên stored procedure phải khớp với tham số truyền vào

### 7. **SQL Injection**
> [!CAUTION]
> - Code hiện tại có nguy cơ SQL Injection (dùng string concatenation)
> - Ví dụ: `"Select * from " + strSQL + " where " + Thuoctinh + " = " + " '" + Text + "' "`
> - Nên sử dụng Parameterized Queries hoặc ORM (Entity Framework)

### 8. **Error Handling**
> [!WARNING]
> - Nhiều catch block chỉ hiển thị message chung chung
> - Nên log lỗi chi tiết để debug
> - Cân nhắc thêm logging framework (NLog, Serilog)

### 9. **UI/UX**
> [!TIP]
> - Form `frmBack.cs` là MDI Container chứa các form con
> - Các form con được load vào Panel `pnBack`
> - Form con có `TopLevel = false` và `FormBorderStyle = None`

### 10. **Backup Database**
> [!IMPORTANT]
> - Thường xuyên backup database QLKS
> - Tạo script backup tự động
> - Test restore procedure

---

## 🔍 KIỂM TRA VÀ DEBUG

### Checklist trước khi chạy:
- [ ] SQL Server đang chạy
- [ ] Database QLKS đã được tạo
- [ ] Connection string đúng
- [ ] Crystal Reports Runtime đã cài
- [ ] .NET Framework 4.7.2 đã cài
- [ ] Build solution thành công (0 errors)

### Các lỗi thường gặp:

#### Lỗi kết nối database:
```
"Lỗi kết nối CSDL" hoặc "Cannot open database QLKS"
→ Kiểm tra SQL Server service
→ Kiểm tra tên instance
→ Kiểm tra quyền truy cập
```

#### Lỗi Crystal Reports:
```
"Could not load file or assembly CrystalDecisions..."
→ Cài đặt Crystal Reports Runtime
→ Kiểm tra version (13.0.4000.0)
```

#### Lỗi Platform:
```
"BadImageFormatException"
→ Đổi platform target về x86 hoặc x64 phù hợp
```

---

## 📊 LUỒNG HOẠT ĐỘNG

### Luồng đăng nhập:
```
1. frmDangnhap.cs (Entry point)
   ↓
2. Kiểm tra tblNhanvien có dữ liệu?
   ├─ Không → Hiện nút Đăng ký → frmKhoitao.cs
   └─ Có → Nhập CCCD & Password
      ↓
3. Xác thực (Password = CCCD)
   ↓
4. frmBack.cs (Main MDI Container)
   ↓
5. Load frmTrangchu.cs vào Panel
```

### Luồng đặt phòng:
```
1. frmDatphong.cs
   ↓
2. Chọn loại phòng → Load danh sách phòng
   ↓
3. Chọn phòng → Hiển thị đơn giá
   ↓
4. Nhập ngày bắt đầu, ngày kết thúc
   ↓
5. Tự động tính số ngày & thành tiền
   ↓
6. Lưu vào tblDangky
   ↓
7. Có thể tạo hóa đơn hoặc trả phòng
```

---

## 🛠️ HƯỚNG DẪN BẢO TRÌ VÀ MỞ RỘNG

### Thêm form mới:
1. Tạo form trong Visual Studio
2. Thêm menu item trong `frmBack.Designer.cs`
3. Thêm event handler trong `frmBack.cs`:
```csharp
private void menuMoi_Click(object sender, EventArgs e)
{
    pnBack.Controls.Clear();
    frmMoi frm = new frmMoi();
    frm.TopLevel = false;
    frm.FormBorderStyle = FormBorderStyle.None;
    frm.Dock = DockStyle.Fill;
    pnBack.Controls.Add(frm);
    frm.Show();
}
```

### Thêm báo cáo mới:
1. Tạo file .rpt trong thư mục Reports
2. Set "Copy to Output Directory" = "PreserveNewest"
3. Tạo form hiển thị báo cáo
4. Load báo cáo vào CrystalReportViewer

### Thêm validation:
- Sử dụng các hàm trong `GlobalFunction.cs`
- Thêm hàm validation mới nếu cần
- Luôn validate trước khi lưu database

---

## 📝 TÀI LIỆU THAM KHẢO

### Công nghệ sử dụng:
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [Windows Forms](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
- [SQL Server](https://docs.microsoft.com/en-us/sql/)
- [Crystal Reports](https://help.sap.com/docs/SAP_CRYSTAL_REPORTS)

### Design Patterns:
- Singleton Pattern (GlobalFunction)
- MDI Pattern (frmBack)

---

## 👥 THÔNG TIN LIÊN HỆ

**Dự án**: BTL_IT09_N15_De05  
**Môn học**: IT09  
**Nhóm**: N15  
**Đề**: 05

---

## 📄 LICENSE

Dự án này được phát triển cho mục đích học tập.

---

## 🔄 LỊCH SỬ PHIÊN BẢN

### Version 1.0
- Phiên bản đầu tiên
- Đầy đủ các chức năng cơ bản quản lý khách sạn

---

**Ngày tạo README**: 2026-01-06  
**Người tạo**: AI Assistant  
**Mục đích**: Hướng dẫn chi tiết cho việc hiểu và sử dụng phần mềm
