# CHƯƠNG 4: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

## 4.1 PHÂN TÍCH HỆ THỐNG

---

## 4.1.1 KHẢO SÁT & MÔ TẢ BÀI TOÁN

### 1.1. Tổng Quan Bài Toán

**Tên dự án:** Hệ thống Quản lý Cửa Hàng Bán Linh Kiện Điện Tử (QLCHBanLinhKien)

**Mục đích:** Xây dựng một hệ thống quản lý bán hàng toàn diện cho cửa hàng bán linh kiện điện tử, giúp:
- Tự động hóa quá trình bán hàng
- Quản lý kho hàng hiệu quả
- Theo dõi doanh thu và báo cáo kinh doanh
- Quản lý khách hàng và nhà cung cấp
- Quản lý nhân sự và phân quyền

### 1.2. Bối Cảnh Hiện Tại

**Vấn đề tồn tại:**
- Quán lý bán hàng thủ công, chậm chạp
- Không có hệ thống quản lý kho tập trung
- Khó kiểm soát doanh thu, lợi nhuận
- Không thể xem báo cáo nhanh chóng
- Quản lý khách hàng lỏng lẻo

**Yêu cầu cần giải quyết:**
- Cần có hệ thống bán hàng điện tử (POS) để tính tiền nhanh
- Cần quản lý tồn kho tự động, cảnh báo hàng tồn thấp
- Cần báo cáo doanh thu chi tiết theo thời gian
- Cần quản lý khách hàng phân tầng (Thường, VIP, Sỉ)
- Cần phân quyền người dùng rõ ràng (Quản trị, Quản lý, Nhân viên)

### 1.3. Dòng Quy Trình Hiện Tại (AS-IS)

```
Bán hàng thủ công
    ↓
Ghi chép vào giấy/sổ sách
    ↓
Tính toán tiền bằng tay hoặc máy tính
    ↓
Lưu trữ dữ liệu không tập trung
    ↓
Khó quản lý, dễ sai sót
```

### 1.4. Dòng Quy Trình Được Đề Xuất (TO-BE)

```
Bán hàng qua hệ thống POS
    ↓
Tự động tính tiền, áp dụng khuyến mãi
    ↓
Cập nhật kho hàng tự động
    ↓
Lưu trữ dữ liệu tập trung trong Database
    ↓
Báo cáo tự động, quản lý hiệu quả
    ↓
Cảnh báo hàng tồn tự động
```

### 1.5. Lợi Ích Dự Án

| Lợi Ích | Mô Tả |
|---------|-------|
| Tăng tốc độ giao dịch | Bán hàng nhanh hơn, khách hàng chờ ít hơn |
| Giảm sai sót | Tính toán tự động, loại bỏ lỗi tính tay |
| Quản lý kho tốt | Luôn biết lượng hàng tồn, không bị thiếu hàng |
| Báo cáo chi tiết | Xem doanh thu, lợi nhuận theo ngày/tháng/năm |
| Quản lý khách hàng | Theo dõi khách hàng thân thiết, chương trình khuyến mãi |
| Phân quyền rõ ràng | Bảo mật tốt, kiểm soát truy cập dữ liệu |

---

## 4.1.2 XÁC ĐỊNH TÁC NHÂN (ACTORS)

### 2.1. Danh Sách Tác Nhân

| STT | Tác Nhân | Mô Tả | Vai Trò |
|-----|----------|-------|---------|
| 1 | **Quản Trị Viên** | Người quản lý hệ thống | Quản lý toàn bộ hệ thống, có quyền cao nhất |
| 2 | **Quản Lý Cửa Hàng** | Người quản lý cửa hàng | Quản lý bán hàng, kho, báo cáo, nhân viên |
| 3 | **Nhân Viên Bán Hàng** | Nhân viên bán hàng | Bán hàng qua POS, tìm kiếm sản phẩm, khách hàng |
| 4 | **Nhân Viên Kho** | Nhân viên quản lý kho | Nhập hàng, quản lý tồn kho, cập nhật sản phẩm |
| 5 | **Khách Hàng** | Người mua hàng | Tìm kiếm sản phẩm, xem cảnh báo giá |

### 2.2. Đặc Điểm Cho Mỗi Tác Nhân

#### **1. Quản Trị Viên (Administrator)**
- **Quyền:** Quản lý toàn bộ hệ thống
- **Chức năng:**
  - Quản lý người dùng (thêm, sửa, xóa, cấp quyền)
  - Khóa/mở khóa tài khoản
  - Xem tất cả báo cáo
  - Cấu hình hệ thống
  - Sao lưu, khôi phục dữ liệu
- **Đặc điểm:** Một người, quyền cao nhất hệ thống

#### **2. Quản Lý Cửa Hàng (Manager)**
- **Quyền:** Quản lý bán hàng, kho, nhân viên, báo cáo
- **Chức năng:**
  - Quản lý sản phẩm
  - Quản lý nhà cung cấp
  - Quản lý danh mục
  - Xem báo cáo doanh thu chi tiết
  - Xem báo cáo tồn kho
  - Cảnh báo sản phẩm gần hết hàng
- **Đặc điểm:** 1-2 người

#### **3. Nhân Viên Bán Hàng (Sales Staff)**
- **Quyền:** Bán hàng, quản lý khách hàng cơ bản
- **Chức năng:**
  - Bán hàng qua hệ thống POS
  - Tìm kiếm sản phẩm
  - Quản lý khách hàng (thêm, tìm)
  - Xem lịch sử mua hàng
  - Tìm hóa đơn
  - Sửa đổi thông tin cá nhân
  - Đổi mật khẩu
- **Đặc điểm:** Nhiều người, quyền hạn chế

#### **4. Nhân Viên Kho (Warehouse Staff)**
- **Quyền:** Quản lý kho hàng
- **Chức năng:**
  - Nhập hàng
  - Cập nhật sản phẩm
  - Xem tồn kho
  - Cảnh báo hàng tồn
  - Xem lịch sử thay đổi kho
- **Đặc điểm:** 1-2 người

#### **5. Khách Hàng (Customer)**
- **Quyền:** Xem sản phẩm (trong tương lai phát triển)
- **Chức năng:**
  - Tìm kiếm sản phẩm
  - Xem giá, thông tin sản phẩm
  - Xem lịch sử mua hàng
  - Nhận cảnh báo khuyến mãi
- **Đặc điểm:** Nhiều người, quyền tối thiểu

### 2.3. Mối Quan Hệ Giữa Các Tác Nhân

```
┌──────────────────────────────────────────────────────────┐
│                    Quản Trị Viên                         │
│         (Quản lý toàn bộ hệ thống)                      │
└──────────────────────────────────────────────────────────┘
                        │
        ┌───────────────┼───────────────┐
        │               │               │
        ↓               ↓               ↓
    ┌─────────┐   ┌─────────┐   ┌─────────┐
    │ Quản Lý │   │Nhân Viên│   │Nhân Viên│
    │ Cửa Hàng│   │ Bán Hàng│   │   Kho   │
    └─────────┘   └─────────┘   └─────────┘
        │               │              │
        └───────────────┼──────────────┘
                        │
                        ↓
                  ┌──────────────┐
                  │ Khách Hàng   │
                  │   (Gián tiếp)│
                  └──────────────┘
```

---

## 4.1.3 XÁC ĐỊNH YÊU CẦU HỆ THỐNG

### 3.1. Yêu Cầu Chức Năng (Functional Requirements)

#### **FR-1: Quản Lý Đăng Nhập & Xác Thực**
- Đăng nhập bằng tên đăng nhập + mật khẩu
- Phân quyền theo vai trò
- Đổi mật khẩu
- Khóa tài khoản sau nhiều lần sai mật khẩu
- Ghi lại lịch sử đăng nhập

#### **FR-2: Quản Lý Người Dùng**
- Thêm người dùng mới
- Sửa thông tin người dùng
- Khóa/mở khóa tài khoản
- Gán vai trò (Quản trị, Quản lý, Nhân viên)
- Xem danh sách người dùng
- Xóa người dùng

#### **FR-3: Quản Lý Sản Phẩm**
- Thêm sản phẩm mới
- Sửa thông tin sản phẩm (tên, giá, mô tả)
- Xóa sản phẩm
- Xem danh sách sản phẩm
- Tìm kiếm sản phẩm
- Cập nhật mã sản phẩm

#### **FR-4: Quản Lý Danh Mục**
- Thêm danh mục mới
- Sửa danh mục
- Xóa danh mục
- Xem danh sách danh mục
- Phân loại sản phẩm theo danh mục

#### **FR-5: Quản Lý Khách Hàng**
- Thêm khách hàng mới
- Sửa thông tin khách hàng
- Xóa khách hàng
- Xem danh sách khách hàng
- Tìm kiếm khách hàng
- Phân tầng khách hàng (Thường, VIP, Sỉ)
- Theo dõi tổng chi tiêu khách hàng

#### **FR-6: Quản Lý Nhà Cung Cấp**
- Thêm nhà cung cấp mới
- Sửa thông tin nhà cung cấp
- Xóa nhà cung cấp
- Xem danh sách nhà cung cấp
- Tìm kiếm nhà cung cấp
- Quản lý thông tin liên hệ

#### **FR-7: Quản Lý Bán Hàng (POS)**
- Tạo hóa đơn bán hàng
- Thêm sản phẩm vào hóa đơn
- Cập nhật số lượng sản phẩm
- Xóa sản phẩm khỏi hóa đơn
- Tính tiền tự động
- Áp dụng khuyến mãi (% hoặc tiền mặt)
- Tính thuế VAT
- Chọn phương thức thanh toán
- In hoá đơn
- Lưu hóa đơn
- Hủy hóa đơn (với quyền hạn)

#### **FR-8: Quản Lý Nhập Hàng**
- Tạo phiếu nhập hàng
- Thêm sản phẩm vào phiếu nhập
- Cập nhật số lượng nhập
- Ghi chú nhà cung cấp
- Lưu phiếu nhập
- Cập nhật kho tự động

#### **FR-9: Quản Lý Kho Hàng**
- Xem tồn kho của sản phẩm
- Cập nhật tồn kho thủ công (điều chỉnh)
- Cảnh báo hàng tồn thấp (< Tồn tối thiểu)
- Cảnh báo hàng tồn cao (> Tồn tối đa)
- In báo cáo tồn kho
- Lọc theo danh mục, nhà cung cấp

#### **FR-10: Quản Lý Hóa Đơn**
- Xem danh sách hóa đơn
- Tìm kiếm hóa đơn theo số hóa đơn, ngày, khách hàng
- Xem chi tiết hóa đơn
- In lại hóa đơn
- Xem lịch sử thanh toán
- Phân loại hóa đơn (Hoàn thành, Chờ xử lý, Hủy)

#### **FR-11: Báo Cáo Doanh Thu**
- Thống kê doanh thu theo ngày
- Thống kê doanh thu theo tháng
- Thống kê doanh thu theo quý
- Thống kê doanh thu theo năm
- Biểu đồ doanh thu
- Xuất báo cáo ra Excel/PDF

#### **FR-12: Báo Cáo Nhân Viên**
- Xem doanh thu theo từng nhân viên
- So sánh hiệu suất các nhân viên
- Xem số lượng hóa đơn của nhân viên
- Xem trung bình tiêu hóa đơn

#### **FR-13: Báo Cáo Khách Hàng**
- Liệt kê khách hàng mua nhiều nhất
- Xem tổng chi tiêu theo khách hàng
- Xem khách hàng VIP
- Xem khách hàng mới

#### **FR-14: Thông Tin Cá Nhân**
- Xem thông tin cá nhân
- Sửa tên đăng nhập
- Sửa họ tên
- Sửa email
- Sửa số điện thoại
- Đổi mật khẩu (xác thực mật khẩu cũ)

#### **FR-15: Cấu Hình Hệ Thống**
- Cấu hình connection string database
- Cấu hình tham số mặc định
- Cấu hình định dạng hóa đơn
- Cấu hình quyền hạn người dùng

### 3.2. Yêu Cầu Phi Chức Năng (Non-Functional Requirements)

#### **NFR-1: Hiệu Suất**
- Thời gian tải form không quá 2 giây
- Thời gian lưu hóa đơn không quá 1 giây
- Báo cáo doanh thu tính trong 5 giây
- Hỗ trợ tối thiểu 10 người dùng đồng thời

#### **NFR-2: Bảo Mật**
- Mã hóa mật khẩu trong database (Hash)
- Kiểm tra quyền trước khi truy cập chức năng
- Ghi lại lịch sử những hành động quan trọng
- Khóa tạm thời tài khoản sau 5 lần sai mật khẩu
- Xác thực mật khẩu cũ khi đổi mật khẩu

#### **NFR-3: Tính Sẵn Sàng**
- Thời gian uptime 99% (8 tiếng/ngày)
- Hỗ trợ sao lưu dữ liệu hàng ngày
- Có hướng dẫn phục hồi dữ liệu

#### **NFR-4: Độ Tin Cậy**
- Dữ liệu không được mất trong quá trình lưu
- Kiểm soát giao dịch (Transaction)
- Giá trị tiền tế không được sai

#### **NFR-5: Khả Năng Bảo Trì**
- Mã code ghi chú rõ ràng (Comments)
- Cấu trúc folder logic, dễ tìm file
- Database được chuẩn hóa
- Có tài liệu hướng dẫn sử dụng

#### **NFR-6: Giao Diện**
- Giao diện đơn giản, dễ sử dụng
- Hỗ trợ tiếng Việt
- Hỗ trợ chuột và bàn phím
- Thiết kế nhất quán cho tất cả form

#### **NFR-7: Tương Thích**
- Chạy trên Windows 7 trở lên
- .NET Framework 4.8
- SQL Server 2012 trở lên
- Visual Studio 2019+

---

## 4.1.4 USE CASE DIAGRAM

### 4.1. Sơ Đồ Use Case Tổng Quát

```
┌───────────────────────────────────────────────────────────────────────┐
│                          HỆ THỐNG QUẢN LÝ CỬA HÀNG                     │
│                                                                       │
│  ┌──────────────┐                                                    │
│  │  Quản Trị    │                                                    │
│  │   Viên       │────────┐                                           │
│  └──────────────┘        │                                           │
│                          ├────────────┐                             │
│  ┌──────────────┐         │            │                            │
│  │   Quản Lý    │─────────┤            │                            │
│  │ Cửa Hàng     │         │            ├─→ Quản lý Người Dùng      │
│  └──────────────┘         │            │                            │
│                           │            ├─→ Quản lý Sản Phẩm        │
│  ┌──────────────┐         │            │                            │
│  │  Nhân Viên   │─────────┤            ├─→ Quản lý Danh Mục       │
│  │  Bán Hàng    │         │            │                            │
│  └──────────────┘         │            ├─→ Quản lý Khách Hàng      │
│                           │            │                            │
│  ┌──────────────┐         │            ├─→ Quản lý NCC             │
│  │  Nhân Viên   │────────┐│            │                            │
│  │    Kho       │         ││            ├─→ Bán Hàng (POS)          │
│  └──────────────┘         │└────────────┤                            │
│                           │             ├─→ Nhập Hàng              │
│                           │             │                            │
│                           │             ├─→ Xem Tồn Kho           │
│                           │             │                            │
│                           │             ├─→ Báo Cáo Doanh Thu     │
│                           │             │                            │
│                           └─────────────┤                            │
│                                         ├─→ Báo Cáo Nhân Viên      │
│                                         │                            │
│                                         ├─→ Báo Cáo Khách Hàng     │
│                                         │                            │
│                                         ├─→ Thông Tin Cá Nhân      │
│                                         │                            │
│                                         └─→ Cấu Hình Hệ Thống      │
│                                                                       │
│                         << Database >>                               │
│                        SQL Server 2012+                             │
└───────────────────────────────────────────────────────────────────────┘
```

### 4.2. Use Case Chi Tiết Theo Vai Trò

#### **Use Case của Quản Trị Viên**

```
┌──────────────────────────────────────────────┐
│     Quản Trị Viên                            │
└──────────────────────────────────────────────┘
          │
          ├──→ (Quản lý Người Dùng)
          │    ├─ Thêm người dùng
          │    ├─ Sửa thông tin người dùng
          │    ├─ Xóa người dùng
          │    ├─ Khóa/Mở tài khoản
          │    └─ Gán vai trò
          │
          ├──→ (Cấu Hình Hệ Thống)
          │    ├─ Cấu hình connection
          │    ├─ Cấu hình tham số
          │    └─ Sao lưu/Khôi phục dữ liệu
          │
          └──→ (Xem Báo Cáo Toàn Hệ Thống)
               ├─ Xem báo cáo doanh thu
               ├─ Xem báo cáo nhân viên
               └─ Xem lịch sử hoạt động
```

#### **Use Case của Quản Lý Cửa Hàng**

```
┌──────────────────────────────────────────────┐
│     Quản Lý Cửa Hàng                         │
└──────────────────────────────────────────────┘
          │
          ├──→ (Quản lý Sản Phẩm)
          │    ├─ Thêm sản phẩm
          │    ├─ Sửa sản phẩm
          │    ├─ Xóa sản phẩm
          │    └─ Tìm kiếm sản phẩm
          │
          ├──→ (Quản lý Danh Mục)
          │    ├─ Thêm danh mục
          │    ├─ Sửa danh mục
          │    ├─ Xóa danh mục
          │    └─ Xem danh sách danh mục
          │
          ├──→ (Quản lý NCC)
          │    ├─ Thêm nhà cung cấp
          │    ├─ Sửa nhà cung cấp
          │    ├─ Xóa nhà cung cấp
          │    └─ Tìm kiếm NCC
          │
          ├──→ (Quản lý Khách Hàng)
          │    ├─ Xem danh sách KH
          │    ├─ Xem chi tiết KH
          │    └─ Xem lịch sử mua hàng
          │
          ├──→ (Xem Tồn Kho)
          │    ├─ Xem tồn kho toàn cửa hàng
          │    ├─ Cảnh báo hàng tồn
          │    └─ In báo cáo tồn
          │
          └──→ (Xem Báo Cáo)
               ├─ Báo cáo doanh thu chi tiết
               ├─ Báo cáo nhân viên
               ├─ Báo cáo khách hàng
               └─ Xuất báo cáo
```

#### **Use Case của Nhân Viên Bán Hàng**

```
┌──────────────────────────────────────────────┐
│     Nhân Viên Bán Hàng                       │
└──────────────────────────────────────────────┘
          │
          ├──→ (Bán Hàng)
          │    ├─ Tạo hóa đơn
          │    ├─ Thêm sản phẩm vào HĐ
          │    ├─ Thay đổi số lượng
          │    ├─ Xóa sản phẩm khỏi HĐ
          │    ├─ Áp dụng khuyến mãi
          │    ├─ Tính tiền tự động
          │    ├─ In hóa đơn
          │    └─ Lưu hóa đơn
          │
          ├──→ (Xem Sản Phẩm)
          │    ├─ Tìm kiếm sản phẩm
          │    ├─ Xem thông tin sản phẩm
          │    └─ Xem giá, tồn kho
          │
          ├──→ (Quản lý Khách Hàng)
          │    ├─ Thêm khách hàng mới
          │    ├─ Tìm kiếm khách hàng
          │    └─ Xem lịch sử mua hàng
          │
          ├──→ (Tìm Hóa Đơn Cũ)
          │    ├─ Tìm theo số HĐ
          │    ├─ Tìm theo khách hàng
          │    └─ In lại hóa đơn
          │
          └──→ (Thông Tin Cá Nhân)
               ├─ Xem thông tin cá nhân
               ├─ Sửa thông tin cá nhân
               └─ Đổi mật khẩu
```

#### **Use Case của Nhân Viên Kho**

```
┌──────────────────────────────────────────────┐
│     Nhân Viên Kho                            │
└──────────────────────────────────────────────┘
          │
          ├──→ (Nhập Hàng)
          │    ├─ Tạo phiếu nhập
          │    ├─ Thêm sản phẩm nhập
          │    ├─ Thay đổi số lượng nhập
          │    └─ Lưu phiếu nhập
          │
          ├──→ (Quản lý Sản Phẩm)
          │    ├─ Cập nhật sản phẩm
          │    ├─ Cập nhật giá nhập
          │    └─ Cập nhật tồn tối thiểu/tối đa
          │
          ├──→ (Xem Tồn Kho)
          │    ├─ Xem tồn kho
          │    ├─ Cảnh báo hàng tồn
          │    ├─ Xem lịch sử thay đổi
          │    └─ In báo cáo tồn
          │
          └──→ (Thông Tin Cá Nhân)
               └─ Đổi mật khẩu
```

---

## 4.1.5 ĐẶC TẢ USE CASE CHÍNH

### 5.1. Use Case: Bán Hàng (POS)

**Mã Use Case:** UC-001  
**Tên:** Bán Hàng Qua Hệ Thống POS  
**Tác nhân chính:** Nhân Viên Bán Hàng  
**Tác nhân phụ trợ:** Hệ Thống (Database)  

#### **Mô Tả Ngắn:**
Nhân viên bán hàng tạo một hóa đơn bán hàng, thêm các sản phẩm, áp dụng khuyến mãi (nếu có), tính tiền, chọn phương thức thanh toán, in và lưu hóa đơn.

#### **Các Điều Kiện Tiên Quyết:**
- Nhân viên đã đăng nhập thành công
- Database chứa thông tin sản phẩm, khách hàng
- Sản phẩm có tồn kho lớn hơn 0

#### **Dòng Sự Kiện Chính (Main Flow):**

| Bước | Tác Nhân | Hành Động |
|------|----------|----------|
| 1 | NV Bán Hàng | Chọn "Bán Hàng" từ menu chính |
| 2 | Hệ Thống | Mở form bán hàng POS |
| 3 | NV Bán Hàng | Tạo hóa đơn mới (hoặc chọn khách hàng) |
| 4 | Hệ Thống | Tạo mã hóa đơn tự động, hiển thị thông tin hóa đơn |
| 5 | NV Bán Hàng | Tìm sản phẩm cần bán |
| 6 | Hệ Thống | Hiển thị danh sách sản phẩm phù hợp |
| 7 | NV Bán Hàng | Chọn sản phẩm, nhập số lượng |
| 8 | Hệ Thống | Thêm sản phẩm vào hóa đơn, cập nhật tổng tiền |
| 9 | NV Bán Hàng | Lặp lại bước 5-8 cho các sản phẩm khác |
| 10 | NV Bán Hàng | Nhập mã khuyến mãi hoặc % giảm |
| 11 | Hệ Thống | Tính lại tổng tiền sau giảm giá |
| 12 | NV Bán Hàng | Xác nhận thanh toán |
| 13 | Hệ Thống | Tính thuế VAT (nếu có) |
| 14 | NV Bán Hàng | Chọn phương thức thanh toán (tiền mặt/chuyển khoản/thẻ) |
| 15 | Hệ Thống | Hiển thị tổng tiền cuối cùng |
| 16 | NV Bán Hàng | Bấm nút "Thanh Toán" |
| 17 | Hệ Thống | Lưu hóa đơn vào database, cập nhật tồn kho |
| 18 | NV Bán Hàng | In hóa đơn (tuỳ chọn) |
| 19 | Hệ Thống | In hóa đơn ra máy in |

#### **Dòng Sự Kiện Phụ (Alternative Flow):**

**Flow 2A: Thay đổi sản phẩm trong hóa đơn**  
- Tại bước 9, NV có thể chọn sản phẩm đã thêm để:
  - Thay đổi số lượng
  - Xóa sản phẩm
  - Hệ Thống cập nhật tổng tiền tự động

**Flow 2B: Hủy hóa đơn (nếu có quyền)**  
- Tại bước 16, NV có thể bấm "Hủy"
- Hệ Thống xóa hóa đơn, không cập nhật tồn kho
- Quay lại form bán hàng trống

**Flow 2C: Sản phẩm hết hàng**  
- Tại bước 8, nếu sản phẩm hết, Hệ Thống cảnh báo
- NV chọn sản phẩm khác hoặc bỏ qua

#### **Điều Kiện Kết Thúc (Post Condition):**
- ✓ Hóa đơn được lưu vào database
- ✓ Tồn kho được cập nhật (trừ đi sản phẩm bán)
- ✓ Doanh thu của nhân viên được cập nhật
- ✓ Hóa đơn được in (nếu chọn)

---

### 5.2. Use Case: Quản Lý Sản Phẩm

**Mã Use Case:** UC-002  
**Tên:** Quản Lý Sản Phẩm  
**Tác nhân chính:** Quản Lý Cửa Hàng  
**Tác nhân phụ trợ:** Hệ Thống (Database)  

#### **Mô Tả Ngắn:**
Quản lý cửa hàng quản lý sản phẩm: thêm sản phẩm mới, sửa thông tin sản phẩm, xóa sản phẩm, tìm kiếm sản phẩm.

#### **Các Điều Kiện Tiên Quyết:**
- Người dùng có vai trò "Quản Lý Cửa Hàng" hoặc "Quản Trị Viên"
- Database chứa thông tin danh mục, nhà cung cấp

#### **Dòng Sự Kiện Chính (Main Flow):**

| Bước | Tác Nhân | Hành Động |
|------|----------|----------|
| 1 | QL Cửa Hàng | Chọn "Quản Lý Danh Mục" → "Sản Phẩm" |
| 2 | Hệ Thống | Hiển thị danh sách sản phẩm |
| 3 | QL Cửa Hàng | Bấm nút "Thêm Mới" |
| 4 | Hệ Thống | Mở form nhập thông tin sản phẩm |
| 5 | QL Cửa Hàng | Nhập mã sản phẩm, tên, chọn danh mục, chọn NCC |
| 6 | QL Cửa Hàng | Nhập giá bán, giá nhập, mô tả, ảnh |
| 7 | QL Cửa Hàng | Nhập tồn tối thiểu, tồn tối đa |
| 8 | QL Cửa Hàng | Bấm "Lưu" |
| 9 | Hệ Thống | Kiểm tra dữ liệu, lưu sản phẩm vào database |
| 10 | Hệ Thống | Hiển thị thông báo "Thêm thành công" |
| 11 | QL Cửa Hàng | Quay lại danh sách sản phẩm |

#### **Dòng Sự Kiện Phụ (Alternative Flow):**

**Flow 2A: Sửa sản phẩm**  
- Tại danh sách, QL chọn sản phẩm, bấm "Sửa"
- Form mở với thông tin sản phẩm đã tồn tại
- QL thay đổi thông tin cần sửa
- Bấm "Lưu"

**Flow 2B: Xóa sản phẩm**  
- Tại danh sách, QL chọn sản phẩm, bấm "Xóa"
- Hệ Thống hỏi xác nhận
- Nếu xác nhận, xóa sản phẩm

**Flow 2C: Tìm kiếm sản phẩm**  
- Tại danh sách, QL nhập tên/mã sản phẩm vào ô tìm kiếm
- Hệ Thống hiển thị sản phẩm phù hợp

---

### 5.3. Use Case: Báo Cáo Doanh Thu

**Mã Use Case:** UC-003  
**Tên:** Xem Báo Cáo Doanh Thu  
**Tác nhân chính:** Quản Lý Cửa Hàng, Quản Trị Viên  
**Tác nhân phụ trợ:** Hệ Thống (Database)  

#### **Mô Tả Ngắn:**
Xem báo cáo doanh thu theo khoảng thời gian, biểu đồ doanh thu, xuất báo cáo ra file.

#### **Dòng Sự Kiện Chính:**

| Bước | Tác Nhân | Hành Động |
|------|----------|----------|
| 1 | QL/QT | Chọn "Báo Cáo" → "Doanh Thu" |
| 2 | Hệ Thống | Mở form báo cáo doanh thu |
| 3 | QL/QT | Chọn khoảng thời gian (từ ngày - đến ngày) |
| 4 | Hệ Thống | Tính doanh thu trong khoảng, hiển thị bảng chi tiết |
| 5 | QL/QT | Xem doanh thu theo nhân viên (tuỳ chọn) |
| 6 | Hệ Thống | Tính và hiển thị doanh thu từng nhân viên |
| 7 | QL/QT | Xem biểu đồ doanh thu (tuỳ chọn) |
| 8 | Hệ Thống | Vẽ biểu đồ (cột, đường, tròn) |
| 9 | QL/QT | Bấm "Xuất" để lưu báo cáo |
| 10 | Hệ Thống | Xuất báo cáo ra Excel/PDF |

---

### 5.4. Use Case: Đăng Nhập

**Mã Use Case:** UC-004  
**Tên:** Đăng Nhập Hệ Thống  
**Tác nhân chính:** Người Dùng (tất cả vai trò)  
**Tác nhân phụ trợ:** Hệ Thống  

#### **Mô Tả Ngắn:**
Người dùng nhập tên đăng nhập và mật khẩu để truy cập hệ thống.

#### **Dòng Sự Kiện Chính:**

| Bước | Tác Nhân | Hành Động |
|------|----------|----------|
| 1 | Người Dùng | Mở ứng dụng |
| 2 | Hệ Thống | Hiển thị form đăng nhập |
| 3 | Người Dùng | Nhập tên đăng nhập |
| 4 | Người Dùng | Nhập mật khẩu |
| 5 | Người Dùng | Bấm nút "Đăng Nhập" |
| 6 | Hệ Thống | Kiểm tra thông tin trong database |
| 7 | Hệ Thống | Nếu đúng: Tải menu theo vai trò, mở form chính |
| 8 | Hệ Thống | Nếu sai: Hiển thị thông báo lỗi |
| 9 | Người Dùng | Nếu sai, nhập lại hoặc bấm "Thoát" |

#### **Dòng Sự Kiện Phụ:**

**Flow 2A: Sai mật khẩu nhiều lần**  
- Sau 5 lần sai, tài khoản bị khóa 30 phút
- Hiển thị thông báo "Tài khoản đã bị khóa"

---

### 5.5. Use Case: Nhập Hàng

**Mã Use Case:** UC-005  
**Tên:** Nhập Hàng Từ Nhà Cung Cấp  
**Tác nhân chính:** Nhân Viên Kho  
**Tác nhân phụ trợ:** Hệ Thống  

#### **Mô Tả Ngắn:**
Nhân viên kho tạo phiếu nhập hàng, thêm sản phẩm, nhập số lượng, lưu phiếu. Tồn kho tự động cập nhật.

#### **Dòng Sự Kiện Chính:**

| Bước | Tác Nhân | Hành Động |
|------|----------|----------|
| 1 | NV Kho | Chọn "Nhập Hàng" |
| 2 | Hệ Thống | Mở form nhập hàng |
| 3 | NV Kho | Chọn nhà cung cấp |
| 4 | Hệ Thống | Tạo mã phiếu nhập tự động |
| 5 | NV Kho | Tìm sản phẩm cần nhập |
| 6 | Hệ Thống | Hiển thị danh sách sản phẩm |
| 7 | NV Kho | Chọn sản phẩm, nhập số lượng, giá nhập |
| 8 | Hệ Thống | Thêm sản phẩm vào phiếu, tính thành tiền |
| 9 | NV Kho | Lặp lại bước 5-8 cho các sản phẩm khác |
| 10 | NV Kho | Nhập ghi chú (nếu có) |
| 11 | NV Kho | Bấm "Lưu Phiếu Nhập" |
| 12 | Hệ Thống | Lưu phiếu, cập nhật tồn kho sản phẩm |
| 13 | NV Kho | In phiếu nhập (tuỳ chọn) |

---

## 4.1.6 ACTIVITY DIAGRAM

### 6.1. Activity Diagram: Bán Hàng (POS)

```
START

  │
  ↓
┌──────────────────────────┐
│ Mở Form Bán Hàng (POS)   │
└────────────┬─────────────┘
             │
             ↓
    ┌────────────────────┐
    │ Chọn Khách Hàng    │
    │ (hoặc thêm mới)    │
    └─────────┬──────────┘
              │
              ↓
    ┌────────────────────────────┐
    │ Tạo Hóa Đơn Mới            │
    │ (Tự động sinh mã HĐ)       │
    └─────────┬──────────────────┘
              │
              ├──────────────────────────────────┐
              │                                  │
              ↓                                  ↓
    ┌────────────────────┐        ┌─────────────────────┐
    │ Tìm Sản Phẩm       │        │ Kiểm Tra: Có Còn    │
    │ (Theo Tên/Mã SSP)  │        │ Sản Phẩm Khác?      │
    └─────────┬──────────┘        └──────┬──────────────┘
              │                         │
              ↓                         │ Không
    ┌────────────────────┐             │
    │ Chọn Sản Phẩm      │             │
    │ từ Danh Sách       │             │
    └─────────┬──────────┘             │
              │                        │
              ↓                        │
    ┌────────────────────┐            │
    │ Kiểm Tra Tồn Kho   │            │
    │ Hợp Lệ?            │            │
    └────┬───────────┬───┘            │
         │           │                │
       Có │           │ Không          │
         │           │                │
         │           ↓                │
         │     ┌─────────────────┐   │
         │     │ Cảnh Báo: Hết   │   │
         │     │ Hàng hoặc Thiếu │   │
         │     └────────┬────────┘   │
         │              │            │
         │              └────────────┘
         │
         ↓
    ┌────────────────────┐
    │ Nhập Số Lượng      │
    │ Bán                │
    └─────────┬──────────┘
              │
              ↓
    ┌────────────────────┐
    │ Thêm Sản Phẩm      │
    │ Vào Hóa Đơn        │
    │ Cập Nhật Tổng Tiền │
    └─────────┬──────────┘
              │
              ↓
    ┌─────────────────────────┐
    │ Có Sản Phẩm Khác?       │
    │ (Hỏi Người Dùng)        │
    └─────┬──────────────┬────┘
          │              │
        Có │              │ Không
          │              │
          │              ↓
          │        ┌──────────────────────┐
          │        │ Kiểm Tra: Cần Khuyến  │
          │        │ Mãi Hoặc Giảm Giá?    │
          │        └────┬──────────────────┘
          │             │
          │             ├─── Có
          │             │      │
          │             │      ↓
          │             │   ┌──────────────────┐
          │             │   │ Nhập Mã Khuyến   │
          │             │   │ Mãi hoặc % Giảm  │
          │             │   └────┬─────────────┘
          │             │        │
          │             │        ↓
          │             │   ┌─────────────────┐
          │             │   │ Kiểm Tra Mã KM  │
          │             │   │ Hợp Lệ?         │
          │             │   └────┬──────┬─────┘
          │             │        │      │
          │             │      Có│      │Không
          │             │        │      │
          │             │        ↓      ↓
          │             │   ┌────┐ ┌──────────┐
          │             │   │Tính│ │ Cảnh Báo │
          │             │   │Lại │ │ Lỗi KM   │
          │             │   └────┘ └──────────┘
          │             │        │      │
          │             │        └──────┘
          │             │
          │             └─── Không
          │
          └──────────────┐
                         │
                         ↓
    ┌────────────────────────────┐
    │ Hiển Thị Tổng Tiền         │
    │ (Sau Khuyến Mãi, Trước VAT)│
    └──────────┬─────────────────┘
               │
               ↓
    ┌────────────────────────────┐
    │ Chọn Phương Thức Thanh Toán│
    │ (Tiền Mặt/Chuyển Khoản/Thẻ)│
    └──────────┬─────────────────┘
               │
               ↓
    ┌────────────────────────────┐
    │ Tính Thuế VAT (nếu có)     │
    │ Hiển Thị Tổng Tiền Cuối    │
    └──────────┬─────────────────┘
               │
               ├─────────────────────┐
               │                     │
               ↓                     ↓
    ┌────────────────┐     ┌──────────────┐
    │ Bấm "Thanh    │       │ Bấm "Hủy"    │
    │ Toán"         │       │ Hóa Đơn      │
    └────────┬──────┘       └────────┬─────┘
             │                       │
             ↓                       ↓
    ┌────────────────────┐   ┌──────────────┐
    │ Lưu Hóa Đơn        │   │ Xóa Hóa Đơn  │
    │ Cập Nhật Tồn Kho   │   │ Quay Lại Form│
    │ Cập Nhật Doanh Thu │   │ Trống        │
    └────────┬───────────┘   └──────────────┘
             │                       │
             ↓                       ↓
    ┌────────────────────┐   ┌──────────────┐
    │ Hộp Thoại: In HĐ?  │   │ END (Hủy)    │
    └────┬───────┬───────┘   └──────────────┘
         │       │
       Có │       │ Không
         │       │
         ↓       │
    ┌────────┐   │
    │ In HĐ  │   │
    └───┬────┘   │
        │        │
        └────┬───┘
             │
             ↓
    ┌──────────────────┐
    │ Reset Form       │
    │ Quay Lại Bước 2  │
    │ (Bán Hàng Mới)   │
    └────────┬─────────┘
             │
             ↓
    ┌──────────────────┐
    │ Hỏi: Tiếp Tục?   │
    └─────┬─────┬──────┘
          │     │
        Có │     │ Không
          │     │
          │     ↓
          │   END
          │
          └─────────────────┘
                  │
                  ↓
              (Quay Lại Bước 2)
```

### 6.2. Activity Diagram: Quản Lý Sản Phẩm

```
START

  │
  ↓
┌──────────────────────────┐
│ Chọn "Quản Lý Sản Phẩm"  │
└────────────┬─────────────┘
             │
             ↓
    ┌───────────────────────────┐
    │ Hiển Thị Danh Sách SP     │
    │ (Tất cả hoặc Tìm Kiếm)    │
    └──────────┬────────────────┘
               │
               ├───────────────────────────────────┐
               │                                   │
               ↓                                   ↓
    ┌─────────────────┐                ┌──────────────────┐
    │ Bấm "Thêm Mới"  │                │ Chọn SP Cũ       │
    └────────┬────────┘                │ Để Sửa/Xóa      │
             │                         └────┬─────────────┘
             │                              │
             ↓                              |-→ Sửa: Chỉnh Sửa Thông Tin
    ┌─────────────────────┐                │                     │
    │ Mở Form Thêm SP     │                │    ↓ Bấm "Lưu"    │
    │ Trống               │                │    Cập Nhật DB     │
    └────────┬────────────┘                │                     │
             │                              │
             ↓                              |-→ Xóa: Xác Nhận
    ┌─────────────────────────────────┐    │                     │
    │ Nhập Thông Tin Sản Phẩm:        │    │    ↓ Xóa Khỏi DB  │
    │ - Mã SP                         │    │                     │
    │ - Tên SP                        │    │
    │ - Danh Mục                      │    │
    │ - Nhà Cung Cấp                  │    │
    │ - Giá Bán, Giá Nhập            │    │
    │ - Mô Tả, Ảnh                   │    │
    │ - Tồn Tối Thiểu/Tối Đa         │    │
    └────────┬─────────────────────────────┘
             │
             ↓
    ┌──────────────────────────┐
    │ Bấm "Lưu"                │
    └────────┬─────────────────┘
             │
             ↓
    ┌──────────────────────────┐
    │ Kiểm Tra Dữ Liệu         │
    │ (Bắt Buộc, Định Dạng)    │
    └────┬──────────────┬───────┘
         │              │
       Hợp│ Lệ          │ Không Hợp Lệ
         │              │
         ↓              ↓
    ┌────────────┐  ┌──────────────┐
    │ Lưu Vào DB │  │ Hiển Thị Lỗi │
    │ Thông Báo  │  │ Yêu Cầu Sửa  │
    │ Thành Công │  └────────┬─────┘
    └───┬────────┘           │
        │                    │
        ↓                    ↓
    ┌──────────────────┐ ┌──────────────┐
    │ Quay Lại Danh    │ │ Quay Lại Để  │
    │ Sách SP (Cập NL) │ │ Chỉnh Sửa    │
    └────────┬─────────┘ └──────┬───────┘
             │                  │
             ├──────────────────┘
             │
             ↓
    ┌──────────────────────┐
    │ Hỏi: Tiếp Tục QL SP? │
    └─────┬──────────┬──────┘
          │          │
        Có │          │ Không
          │          │
          │          ↓
          │        END
          │
          └──────────────────┘
                   │
                   ↓
              (Quay Lại Bước 1)
```

### 6.3. Activity Diagram: Đăng Nhập

```
START

  │
  ↓
┌──────────────────────────┐
│ Mở Form Đăng Nhập        │
└────────────┬─────────────┘
             │
             ↓
    ┌──────────────────────┐
    │ Hiển Thị Form Login  │
    │ - Tên Đăng Nhập      │
    │ - Mật Khẩu           │
    │ - Nút Đăng Nhập      │
    │ - Nút Quên Mật Khẩu  │
    └──────────┬───────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Người Dùng Nhập          │
    │ Tên Đăng Nhập            │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Người Dùng Nhập Mật Khẩu │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Bấm Nút "Đăng Nhập"      │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Kiểm Tra Dữ Liệu         │
    │ (Không Trống, Format OK) │
    └────┬──────────────┬───────┘
         │              │
       OK│              │ Không OK
         │              │
         │              ↓
         │        ┌──────────────────┐
         │        │ Cảnh Báo: Nhập    │
         │        │ Không Đúng Format │
         │        └────────┬─────────┘
         │                 │
         │                 └─→ (Quay Lại Bước 3)
         │
         ↓
    ┌────────────────────────────┐
    │ Truyền Dữ Liệu Tới DB      │
    │ Tìm Kiếm Tài Khoản         │
    └────┬──────────────┬────────┘
         │              │
      Tìm│ Thấy         │ Không Tìm Thấy
         │              │
         ↓              ↓
    ┌────────────┐  ┌──────────────────┐
    │ So Sánh    │  │ Tăng Bộ Đếm Lần  │
    │ Mật Khẩu   │  │ Sai Mật Khẩu     │
    └────┬────────┘  │                   │
         │           │                   │
         ↓           ↓                   ↓
    ┌────────────┐  ┌──────────────┐   ┌────────────┐
    │ Đúng Mật   │  │ Kiểm Tra:    │   │ Kiểm Tra:  │
    │ Khẩu       │  │ Sai <= 5 Lần?│   │ Sai > 5 Lần│
    └────┬───────┘  │              │   │            │
         │          └──┬───────┬──┘   └────────────┘
         │             │       │             │
         │            Có       Không         │
         │             │       │             │
         │          ┌──┴───┐   │             │
         │          │      │   │             │
         │          ↓      ↓   ↓             ↓
         │      ┌──────┐   │  ┌────────────┐
         │      │Cảnh  │   │  │ Khóa TK    │
         │      │Báo:  │   │  │ 30 Phút    │
         │      │Sai MK│   │  │ Cảnh Báo   │
         │      └──┬───┘   │  │            │
         │         │       │  └────────────┘
         │         └───┬───┘         │
         │             │             │
         │             └─────────────┘
         │                     │
         │                     ↓
         │            (Quay Lại Bước 3)
         │
         ↓
    ┌──────────────────────────┐
    │ Lấy Thông Tin Vai Trò    │
    │ Tài Khoản                │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Kiểm Tra Tài Khoản       │
    │ Có Bị Khóa Không?        │
    └────┬──────────────┬───────┘
         │              │
       Không             │ Có
         │              │
         │              ↓
         │        ┌──────────────────┐
         │        │ Cảnh Báo:        │
         │        │ TK Bị Khóa       │
         │        └────────┬─────────┘
         │                 │
         │                 └─→ END (Khóa)
         │
         ↓
    ┌──────────────────────────┐
    │ Ghi Lại Lịch Sử Đăng Nhập│
    │ Trong Database           │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Tạo Session / Token      │
    │ Lưu Thông Tin Người Dùng │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Load Menu Theo Vai Trò   │
    └──────────┬───────────────┘
               │
               ↓
    ┌──────────────────────────┐
    │ Mở Form Chính (MDI)      │
    │ Hiển Thị Menu & Dashboard│
    └──────────┬───────────────┘
               │
               ↓
             END
             (Đăng Nhập Thành Công)
```

---

## TÓM TẮT

| Mục Tiêu | Nội Dung |
|----------|---------|
| **4.1.1** | ✓ Khảo sát bài toán quản lý cửa hàng bán linh kiện |
| **4.1.2** | ✓ Xác định 5 tác nhân chính (Admin, Manager, Sales, Warehouse, Customer) |
| **4.1.3** | ✓ Liệt kê 15+ yêu cầu chức năng và 7 yêu cầu phi chức năng |
| **4.1.4** | ✓ Use Case Diagram tổng quát + chi tiết theo vai trò |
| **4.1.5** | ✓ Đặc tả chi tiết 5 Use Case chính (Bán Hàng, QL SP, Báo Cáo, Đăng Nhập, Nhập Hàng) |
| **4.1.6** | ✓ Activity Diagram cho 3 quy trình quan trọng |

---

# 4.2 THIẾT KẾ HỆ THỐNG

---

## 4.2.1 THIẾT KẾ TỔNG THỂ

### 1.1. Mô Hình Kiến Trúc 3-Tier/MVC

Dự án sử dụng **mô hình 3-Tier (Ba tầng)** kết hợp với **MVC (Model-View-Controller)**:

```
┌──────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER (Giao Diện)            │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  Windows Forms (WinForms)                              │  │
│  │  - frmLogin: Form đăng nhập                            │  │
│  │  - frmMains: Form chính (MDI Container)                │  │
│  │  - frmPOS: Form bán hàng POS                           │  │
│  │  - frmQuanLyXXX: Form quản lý (Sản phẩm, KH, v.v.)    │  │
│  │  - frmBaoCao: Form báo cáo                             │  │
│  │  - User Interface & Business Logic Validation          │  │
│  └────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────┘
                           ↕ (Gọi)
┌──────────────────────────────────────────────────────────────┐
│              BUSINESS/LOGIC LAYER (Xử Lý Nghiệp Vụ)          │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  Class Xử Lý Nghiệp Vụ                                 │  │
│  │  - SanPhamBL: Quản lý sản phẩm                         │  │
│  │  - HoaDonBL: Quản lý hóa đơn                           │  │
│  │  - KhachHangBL: Quản lý khách hàng                     │  │
│  │  - NguoiDungBL: Quản lý người dùng                     │  │
│  │  - BaoCaoBL: Tạo báo cáo                              │  │
│  │  - ValidationBL: Kiểm tra dữ liệu                      │  │
│  │  - AuthenticationBL: Xác thực người dùng               │  │
│  │  - Công thức tính toán, logic xử lý                    │  │
│  └────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────┘
                           ↕ (Gọi)
┌──────────────────────────────────────────────────────────────┐
│                   DATA ACCESS LAYER (Truy Cập Dữ Liệu)       │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  Class DAO (Data Access Object)                        │  │
│  │  - SanPhamDAO: Select, Insert, Update, Delete SP       │  │
│  │  - HoaDonDAO: Select, Insert, Update, Delete HĐ        │  │
│  │  - KhachHangDAO: Select, Insert, Update, Delete KH     │  │
│  │  - NguoiDungDAO: Select, Insert, Update, Delete ND     │  │
│  │  - ChiTietHoaDonDAO: Select, Insert, Delete CTHĐ       │  │
│  │  - NhaCungCapDAO: Select, Insert, Update, Delete NCC   │  │
│  │  - DanhMucDAO: Select, Insert, Update, Delete DM       │  │
│  │  - Kết nối & thực hiện câu lệnh SQL                    │  │
│  └────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────┘
                           ↕ (Truy vấn)
┌──────────────────────────────────────────────────────────────┐
│               DATABASE LAYER (Cơ Sở Dữ Liệu)                │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  SQL Server 2012+                                      │  │
│  │  Database: QLCHLinhKienDienTu                          │  │
│  │  - Bảng: NguoiDung, SanPham, HoaDon, KhachHang, ...    │  │
│  │  - Stored Procedures (nếu có)                         │  │
│  │  - Views, Triggers (nếu cần)                          │  │
│  └────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────┘
```

### 1.2. Sơ Đồ Kiến Trúc Tổng Thể

```
┌─────────────────────────────────────────────────────────────────────┐
│                         NGƯỜI DÙNG                                  │
│                  (5 Vai Trò: Admin, QL, NV, Kho, KH)               │
└────────────────────────────┬────────────────────────────────────────┘
                             │
                             ↓
┌─────────────────────────────────────────────────────────────────────┐
│                     WINDOWS FORMS (Giao Diện)                       │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │ frmLogin - Đăng Nhập                                      │    │
│  │ frmMains - Form Chính (MDI)                               │    │
│  │   ├─ Menu Bar (Hệ Thống, Danh Mục, Bán Hàng, Báo Cáo)   │    │
│  │   ├─ Toolbar (Nút tắt)                                    │    │
│  │   └─ Status Bar (Trạng thái)                              │    │
│  │                                                            │    │
│  │ Child Forms (MDI Child):                                 │    │
│  │   ├─ frmPOS - Bán Hàng                                   │    │
│  │   ├─ frmQuanLySanPham - QL Sản Phẩm                     │    │
│  │   ├─ frmQuanLyKhachHang - QL Khách Hàng                │    │
│  │   ├─ frmQuanLyDanhMuc - QL Danh Mục                    │    │
│  │   ├─ frmQuanLyNguoiDung - QL Người Dùng               │    │
│  │   ├─ frmThongKeDoanhThu - Báo Cáo Doanh Thu           │    │
│  │   ├─ frmNhapHang - Nhập Hàng                           │    │
│  │   ├─ ... (Các form khác)                                │    │
│  └────────────────────────────────────────────────────────────┘    │
│                                                                      │
│              Các Control Chính: DataGridView, TextBox, Button,     │
│              ComboBox, DateTimePicker, etc.                        │
└─────────────────────────────────────────────────────────────────────┘
                             │
                    ↓ (Gọi phương thức)
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                             │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Class Folder: /Class                                      │    │
│  │                                                             │    │
│  │  - Functions.cs: Hàm chung (GetDataTable, RunSQL, etc.)    │    │
│  │  - SanPhamBL.cs: Xử lý sản phẩm                           │    │
│  │  - HoaDonBL.cs: Xử lý hóa đơn                             │    │
│  │  - KhachHangBL.cs: Xử lý khách hàng                       │    │
│  │  - NguoiDungBL.cs: Xử lý người dùng                       │    │
│  │  - BaoCaoBL.cs: Xử lý báo cáo                            │    │
│  │  - MD5_SHA1.cs: Mã hóa mật khẩu                           │    │
│  │  - ValidationBL.cs: Kiểm tra dữ liệu đầu vào             │    │
│  │  - Các phương thức tính toán, xác thực, v.v.              │    │
│  │                                                             │    │
│  │  Xử lý:                                                    │    │
│  │   - Kiểm tra quyền người dùng                             │    │
│  │   - Xác thực dữ liệu đầu vào                              │    │
│  │   - Tính toán (tiền, chiết khấu, thuế, v.v.)            │    │
│  │   - Chuẩn bị dữ liệu trước khi gọi DAO                   │    │
│  │   - Xử lý ngoại lệ (Exception Handling)                   │    │
│  └────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                             │
                    ↓ (Gọi phương thức)
┌─────────────────────────────────────────────────────────────────────┐
│                  DATA ACCESS LAYER (DAO)                            │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Class Folder: /DAO (nếu tổ chức riêng)                   │    │
│  │                                                             │    │
│  │  - Functions.cs: GetDataTable(SQL, params) → DataTable    │    │
│  │               RunSQL(SQL, params) → bool                  │    │
│  │                                                             │    │
│  │  - Thực hiện các câu lệnh SQL:                            │    │
│  │    - Microsoft.Data.SqlClient (SQL Server)                │    │
│  │    - Connection String từ App.config                      │    │
│  │    - SqlCommand, SqlParameter cho an toàn (SQL Injection) │    │
│  │    - SqlDataAdapter, DataTable, DataSet                   │    │
│  │                                                             │    │
│  │  - Các phương thức:                                        │    │
│  │    - GetNguoiDungByLogin(username)                        │    │
│  │    - GetAllSanPham()                                       │    │
│  │    - InsertHoaDon(hoaDon)                                  │    │
│  │    - GetTonKho(maSP)                                       │    │
│  │    - v.v.                                                  │    │
│  └────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                             │
                    ↓ (Truy vấn)
┌─────────────────────────────────────────────────────────────────────┐
│                    DATABASE (SQL Server)                            │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Database: QLCHLinhKienDienTu                             │    │
│  │                                                             │    │
│  │  Bảng (Tables):                                           │    │
│  │   - NguoiDung (MaNguoiDung, TenDangNhap, MatKhau, ...)   │    │
│  │   - SanPham (MaSanPham, TenSanPham, Giá, Tồn, ...)       │    │
│  │   - HoaDon (MaHoaDon, NgayBan, TongTien, ...)            │    │
│  │   - ChiTietHoaDon (MaChiTiet, MaHoaDon, MaSanPham, ...)  │    │
│  │   - KhachHang (MaKhachHang, HoTen, SoDienThoai, ...)     │    │
│  │   - DanhMuc (MaDanhMuc, TenDanhMuc, ...)                 │    │
│  │   - NhaCungCap (MaNCC, TenNCC, ...)                       │    │
│  │   - v.v. (Tất cả bảng?)                                   │    │
│  │                                                             │    │
│  │  Connection: DESKTOP-EBPD2D3\SQLEXPRESS (từ App.config)  │    │
│  └────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.3. Component Diagram

```
┌──────────────────────────────────┐
│     QLCH Ban Linh Kien System     │
└──────────────────────────────────┘
          │
      ┌───┴────┬──────────────┬────────────┐
      │        │              │            │
      ↓        ↓              ↓            ↓
 ┌─────────┐┌──────────┐┌──────────┐┌─────────────┐
 │ WinForms││ Business ││   Data   ││  Database   │
 │   UI    ││  Logic   ││ Access   ││  (SQL)      │
 ├─────────┤├──────────┤├──────────┤├─────────────┤
 │ Forms   ││Xử Lý NV  ││DAO       ││ Tables      │
 │Controls ││ Validate ││ Query    ││ Views       │
 │ Events  ││ Calc.    ││ Execute  ││ StoredProc  │
 └─────────┘└──────────┘└──────────┘└─────────────┘
      ↓            ↓            ↓            ↓
    Export       Export       Export      Data
    (Events)   (Methods)   (Methods)   (CRUD Ops)
```

### 1.4. Deployment Diagram

```
┌─────────────────────────────────────────────────────┐
│                    Máy Tính Client                  │
│  ┌──────────────────────────────────────────────┐  │
│  │  QLCHBanLinhKien.exe                         │  │
│  │  - .NET Framework 4.8                        │  │
│  │  - Windows Forms Application                 │  │
│  │  - localhost hoặc IP Server SQL              │  │
│  │  - App.config (Connection String)            │  │
│  └──────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────┘
                      │
                      │ Network
                      │ (TCP/IP)
                      ↓
┌─────────────────────────────────────────────────────┐
│                   SQL Server                        │
│  ┌──────────────────────────────────────────────┐  │
│  │  DESKTOP-EBPD2D3\SQLEXPRESS (Instance)       │  │
│  │  - SQL Server 2012 trở lên                   │  │
│  │  - Port: 1433 (mặc định)                     │  │
│  │  - Database: QLCHLinhKienDienTu              │  │
│  │  - Authentication: SQL Server / Windows      │  │
│  └──────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────┘
```

### 1.5. Công Nghệ Sử Dụng

| Thành Phần | Công Nghệ | Phiên Bản |
|-----------|-----------|----------|
| **Ngôn Ngữ** | C# | .NET Framework 4.8 |
| **Giao Diện** | Windows Forms (WinForms) | .NET 4.8 |
| **Database** | Microsoft SQL Server | 2012+ |
| **ConnString** | ADO.NET | SqlClient |
| **IDE** | Visual Studio | 2019/2022 |
| **Mã Hóa** | MD5/SHA1 | .NET Framework |
| **Report** | Reporting Services | SQL Server (tuỳ chọn) |
| **In Hóa Đơn** | PrintPreviewDialog | .NET Framework |

### 1.6. Không Phân Tích Sâu Như Luận Văn Thạc Sĩ

Tài liệu này tập trung vào **thiết kế ứng dụng quản lý thực tế**, không đi sâu vào:
- Chi tiết UML chuẩn ISO/IEC
- Mô hình toán học phức tạp
- Lý thuyết kiến trúc tiên tiến (CQRS, Event Sourcing)
- Microservices, Cloud Architecture
- Design Patterns nâng cao (Strategy, Factory, Prototype, v.v.)

Thay vào đó, tài liệu hướng đến:
- Cấu trúc rõ ràng, dễ bảo trì
- Phân tách nghiệp vụ - dữ liệu - giao diện
- Bảo mật cơ bản (Hash password, SQL Injection)
- Hiệu năng thực tế

---

## 4.2.2 THIẾT KẾ XỬ LÝ

### 2.1. Class Diagram Đầy Đủ

```
┌─────────────────────────────────────────────────────────────────────┐
│                      CLASS DIAGRAM                                  │
└─────────────────────────────────────────────────────────────────────┘

   ┌─────────────────────────┐
   │      NguoiDung          │
   ├─────────────────────────┤
   │ - MaNguoiDung: int      │
   │ - TenDangNhap: string   │
   │ - MatKhau: string       │ (Mã hóa MD5)
   │ - HoTen: string         │
   │ - Email: string         │
   │ - SoDienThoai: string   │
   │ - VaiTro: string        │ (Quản tri/Quản lý/Nhân viên)
   │ - TrangThai: bool       │ (1: Hoạt động, 0: Khóa)
   │ - NgayTao: DateTime     │
   ├─────────────────────────┤
   │ + GetNguoiDung()        │
   │ + AddNguoiDung()        │
   │ + UpdateNguoiDung()     │
   │ + DeleteNguoiDung()     │
   │ + CheckPassword()       │
   │ + ChangePassword()      │
   └─────────────────────────┘
              △
              │
              │ Sử dụng
              │
   ┌─────────────────────────┐
   │   NguoiDungBL           │
   ├─────────────────────────┤
   │ + Login()               │
   │ + GetAllNguoiDung()     │
   │ + ValidateUser()        │
   │ + AuthorizeUser()       │
   │ + EncryptPassword()     │
   └─────────────────────────┘


   ┌─────────────────────────┐
   │     SanPham             │
   ├─────────────────────────┤
   │ - MaSanPham: int        │
   │ - MaSoSanPham: string   │ (Mã sản phẩm)
   │ - TenSanPham: string    │
   │ - MaDanhMuc: int        │ (FK)
   │ - MaNCC: int            │ (FK)
   │ - GiaBan: decimal       │
   │ - GiaNhap: decimal      │
   │ - SoLuongTon: int       │
   │ - TonToiThieu: int      │
   │ - TonToiDa: int         │
   │ - MoTa: string          │
   │ - DuongDanAnh: string   │
   │ - TrangThai: bool       │
   │ - NgayTao: DateTime     │
   ├─────────────────────────┤
   │ + GetSanPham()          │
   │ + AddSanPham()          │
   │ + UpdateSanPham()       │
   │ + DeleteSanPham()       │
   │ + GetTonKho()           │
   │ + CanhBaoHangTon()      │
   └─────────────────────────┘
              △
              │
          ┌───┴────┐
          │        │
          │        │ Sử dụng
          │   ┌────────────────┐
          │   │  SanPhamBL     │
          │   ├────────────────┤
          │   │ + Add()        │
          │   │ + Update()     │
          │   │ + Delete()     │
          │   │ + Search()     │
          │   │ + GetAll()     │
          │   └────────────────┘
          │
      ┌───┴───────────────────────┐
      │                           │


   ┌─────────────────────────┐   ┌─────────────────────────┐
   │      HoaDon             │   │   ChiTietHoaDon         │
   ├─────────────────────────┤   ├─────────────────────────┤
   │ - MaHoaDon: int         │   │ - MaChiTiet: int        │
   │ - SoHoaDon: string      │   │ - MaHoaDon: int (FK)    │
   │ - MaKhachHang: int(FK)  │   │ - MaSanPham: int (FK)   │
   │ - MaNhanVien: int       │   │ - SoLuong: int          │
   │ - NgayBan: DateTime     │   │ - DonGia: decimal       │
   │ - TongTien: decimal     │   │ - GiamGia: decimal      │
   │ - GiamGia: decimal      │   │ - ThanhTien: decimal    │
   │ - ThueVAT: decimal      │   └─────────────────────────┘
   │ - ThanhTien: decimal    │           △
   │ - PhuongThucThanhToan   │           │
   │ - TrangThai: string     │           │ 1:N
   ├─────────────────────────┤           │
   │ + GetHoaDon()           │   ┌───────┴────────────┐
   │ + AddHoaDon()           │   │                    │
   │ + UpdateHoaDon()        │   │                    │
   │ + DeleteHoaDon()        │   │                    │
   │ + CalculateTongTien()   │   │                    │
   │ + ApplyDiscount()       │   │
   │ + CalculateVAT()        │   │
   └─────────────────────────┘   └────────────────────┘


   ┌─────────────────────────┐           ┌─────────────────────────┐
   │    KhachHang            │           │    DanhMuc              │
   ├─────────────────────────┤           ├─────────────────────────┤
   │ - MaKhachHang: int      │           │ - MaDanhMuc: int        │
   │ - MaSoKhachHang: str    │           │ - TenDanhMuc: string    │
   │ - HoTen: string         │           │ - MoTa: string          │
   │ - SoDienThoai: string   │           │ - NgayTao: DateTime     │
   │ - Email: string         │           ├─────────────────────────┤
   │ - DiaChi: string        │           │ + Get()                 │
   │ - LoaiKhachHang: str    │           │ + Add()                 │
   │ - TongChiTieu: decimal  │           │ + Update()              │
   │ - NgayTao: DateTime     │           │ + Delete()              │
   ├─────────────────────────┤           └─────────────────────────┘
   │ + GetKhachHang()        │
   │ + AddKhachHang()        │           ┌─────────────────────────┐
   │ + UpdateKhachHang()     │           │   NhaCungCap            │
   │ + DeleteKhachHang()     │           ├─────────────────────────┤
   │ + GetLichSuMua()        │           │ - MaNCC: int            │
   └─────────────────────────┘           │ - TenNCC: string        │
                                         │ - SoDienThoai: string   │
   ┌─────────────────────────┐           │ - Email: string         │
   │    HoaDonBL             │           │ - DiaChi: string        │
   ├─────────────────────────┤           │ - MaSoThue: string      │
   │ + CreateHoaDon()        │           ├─────────────────────────┤
   │ + AddLineItem()         │           │ + Get()                 │
   │ + RemoveLineItem()      │           │ + Add()                 │
   │ + UpdateQty()           │           │ + Update()              │
   │ + ApplyDiscount()       │           │ + Delete()              │
   │ + PaymentProcess()      │           └─────────────────────────┘
   │ + PrintInvoice()        │
   │ + SaveInvoice()         │
   │ + CancelInvoice()       │
   └─────────────────────────┘
```

### 2.2. Sequence Diagram - Quy Trình Bán Hàng

```
Actor (Nhân   │  frmPOS Form  │  HoaDonBL  │  Functions (DAO)  │  Database
Viên Bán)     │               │            │                    │
     │        │               │            │                    │
     │ Chọn "Bán Hàng"        │            │                    │
     ├──────→│               │            │                    │
     │        │               │            │                    │
     │        │ LoadForm()    │            │                    │
     │        │ (Load sản phẩm)           │                    │
     │        ├────────────────────────────→  GetAllSanPham()  │
     │        │               │            │                    │
     │        │               │            │  SELECT * FROM    │
     │        │               │            │  SanPham           │
     │        │               │            ├──────────────────→ │
     │        │               │            │ (DataTable)        │
     │        │               │            │←──────────────────┤
     │        │ (DataTable)   │            │                    │
     │        │←────────────────────────────                    │
     │        │ Hiển thị danh sách         │                    │
     │ Tìm sản phẩm, nhập số lượng        │                    │
     ├──────→│                           │                    │
     │        │ Thêm sản phẩm vào giỏ    │                    │
     │        │ (Cập nhật list line item) │                    │
     │        │ Kiểm tra tồn kho         │                    │
     │        ├─────────────→│ CheckTonKho(MaSP)              │
     │        │               │            │ GetTonKho()       │
     │        │               │            ├──────────────────→│
     │        │               │            │ SELECT SoLuongTon │
     │        │               │            │ FROM SanPham      │
     │        │               │(int)       │←──────────────────┤
     │        │←───────────────            │                    │
     │        │ Tính tiền                 │                    │
     │        │ (Update TongTien)         │                    │
     │        │                           │                    │
     │ Nhập khuyến mãi, chọn thanh toán   │                    │
     ├──────→│                           │                    │
     │        │ Bấm nút "Thanh Toán"     │                    │
     │        ├─────────────→│ SaveHoaDon(HoaDon obj)         │
     │        │               │            │ RunSQL(INSERT)    │
     │        │               │            │                    │
     │        │               │            │ INSERT INTO       │
     │        │               │            │ HoaDon VALUES()   │
     │        │               │            ├──────────────────→│
     │        │               │            │ (bool: true/false)│
     │        │               │            │←──────────────────┤
     │        │               │(bool)      │                    │
     │        │←────────────────            │                    │
     │        │ Cập nhật tồn kho          │                    │
     │        ├─────────────→│ UpdateTonKho(chi tiết HĐ)      │
     │        │               │            │ RunSQL(UPDATE)    │
     │        │               │            │                    │
     │        │               │            │ UPDATE SanPham    │
     │        │               │            │ SET SoLuongTon    │
     │        │               │            ├──────────────────→│
     │        │               │            │ (bool)            │
     │        │               │            │←──────────────────┤
     │        │               │(bool)      │                    │
     │        │←────────────────            │                    │
     │        │ In hóa đơn (PrintDialog)  │                    │
     │        │ (tuỳ chọn)                │                    │
     │ Hộp thoại "In Thành Công"         │                    │
     │←───────│                           │                    │
     │        │ Reset form (form trống)   │                    │
     │        │                           │                    │
```

### 2.3. Sequence Diagram - Quy Trình Đăng Nhập

```
Actor (Người  │ frmLogin  │ NguoiDungBL  │ Functions  │ Database
Dùng)         │           │              │ (DAO)      │
     │        │           │              │            │
     │ Mở ứng dụng        │              │            │
     │        │ __Load()  │              │            │
     │        │ Hiển thị form            │            │
     │ Nhập tên, mật khẩu             │            │
     ├──────→│           │              │            │
     │        │ Bấm "Đăng Nhập"         │            │
     │        │           │              │            │
     │        ├─────────────────────────→│            │
     │        │  Login(username, pwd)    │            │
     │        │                          ├───────────→│
     │        │                          │ Kiểm tra   │
     │        │                          │ SELECT *   │
     │        │                          │ FROM       │
     │        │                          │ NguoiDung  │
     │        │                          │ WHERE      │
     │        │                          │ TenDangNhap│
     │        │                          │            │
     │        │                          │ (DataTable)│
     │        │                          │←──────────┤
     │        │  NguoiDung obj           │            │
     │        │←────────────────────────┤            │
     │        │                          │            │
     │        │ CheckPassword(pwd)      │            │
     │        │ (So sánh MD5)           │            │
     │        │                          │            │
     │ Hộp thoại "Đăng Nhập Thành Công"            │
     │←──────│                           │            │
     │        │ Load Menu theo Vai Trò   │            │
     │        │ Mở frmMains (MDI)       │            │
     │        │                          │            │
```

### 2.4. Sequence Diagram - Quy Trình Quản Lý Sản Phẩm

```
Actor (Quản   │ frmQLSanPham  │ SanPhamBL  │ Functions  │ Database
Lý)           │               │            │ (DAO)      │
     │        │               │            │            │
     │ Chọn "QL Sản Phẩm"     │            │            │
     ├──────→│               │            │            │
     │        │ LoadForm()    │            │            │
     │        ├────────────────────────────→ GetAll()   │
     │        │               │            │            │
     │        │               │            │ SELECT *   │
     │        │               │            │ FROM       │
     │        │               │            │ SanPham    │
     │        │               │            │            │
     │        │               │            │ (DGV Fill) │
     │        │               │            │←──────────┤
     │        │ (Danh sách)   │            │            │
     │        │ Hiển thị DataGridView      │            │
     │        │                           │            │
     │ Bấm "Thêm Mới"                     │            │
     ├──────→│ frmAddSanPham()            │            │
     │        │ (Form input dialog)       │            │
     │ Nhập thông tin (tên, giá, v.v.)  │            │
     ├──────→│                           │            │
     │        │ Bấm "Lưu"                 │            │
     │        │ ├─ Validate()             │            │
     │        │ ├─ CheckDuplicate()       │            │
     │        │ ├────────────→│ Add() ──→ INSERT INTO  │
     │        │               │ RunSQL   SanPham       │
     │        │               │            │← ────────┤
     │        │               │ (bool)     │          │
     │        │←────────────────            │          │
     │        │ Thông báo "Thêm Thành Công"           │
     │        │ Refresh DataGridView      │            │
     │        ├────────────────────────────→ GetAll()  │
     │        │               │            │           │
     │        │               │            │ SELECT   │
     │        │               │            │←────────┤
     │        │ (Danh sách mới)           │          │
     │ Đóng form, quay lại                           │
     ├──────→│                           │            │
     │        │                           │            │
```

### 2.5. State Machine Diagram (Hóa Đơn)

```
                          START
                            │
                            ↓
                  ┌──────────────────┐
                  │   DRAFT (Nháp)   │
                  │─────────────────│
                  │ - Đang nhập dữ  │
                  │ - Chưa thanh toán│
                  │ - Có thể sửa đổi │
                  └──────────────────┘
                            │
                 ┌──────────┴──────────┐
                 │                    │
          Chỉnh sửa                Hoàn tất
                 │                    │
                 ↓                    ↓
        ┌──────────────────┐  ┌──────────────────┐
        │ DRAFT (Nháp)     │  │ COMPLETED (Hoàn) │
        │─────────────────│  │─────────────────│
        │ (Chỉnh sửa tiếp) │  │ - Đã thanh toán  │
        │ (Vòng lặp)      │  │ - Không sửa được │
        │                 │  │ - Chờ ghi nhận   │
        └──────────────────┘  └──────────────────┘
                 △                    │
                 │                    │
                 └────────────────────┘
                    (Hủy & Sửa kiếp)
                            │
                            ↓
                  ┌──────────────────┐
                  │  CANCELLED (Hủy) │
                  │─────────────────│
                  │ - Đã hủy         │
                  │ - Khôi phục tồn  │
                  │ - Cuối cùng      │
                  └──────────────────┘
                            │
                            ↓
                           END


  Giải Thích Trạng Thái:
  ──────────────────
  1. DRAFT (Nháp)
     - Form POS mở, nhập dữ liệu
     - Người dùng có thể chỉnh sửa, thêm/xóa sản phẩm
     - Chưa lưu vào database
     - Transition: COMPLETED hoặc (Dữ liệu lưu & Bấm Thanh Toán)
     - Transition: CANCELLED (Hủy hóa đơn)

  2. COMPLETED (Hoàn Thành)
     - Đã bấm "Thanh Toán"
     - Đã lưu vào database
     - Tồn kho đã cật nhật
     - Doanh thu đã ghi nhận
     - Không thể chỉnh sửa trực tiếp
     - Transition: CANCELLED (Hủy - với quyền quản lý)
     - Transition: END (Kết thúc - in lại, xem chi tiết)

  3. CANCELLED (Hủy)
     - Hóa đơn bị hủy
     - Tồn kho được khôi phục
     - Doanh thu được bỏ
     - Trạng thái cuối cùng
     - Transition: END
```

---

## TÓM TẮT THIẾT KẾ

| Thành Phần | Mô Tả |
|-----------|-------|
| **4.2.1** | ✓ Mô hình 3-Tier, Kiến trúc tổng thể, Component Diagram, Deployment |
| **4.2.2** | ✓ Class Diagram, 3 Sequence Diagram (Bán Hàng, Đăng Nhập, QL SP) |
| **Công Nghệ** | ✓ C# 4.8, WinForms, SQL Server, ADO.NET |

---

# 4.3 PHÂN TÍCH & THIẾT KẾ CƠ SỞ DỮ LIỆU (CSDL)

---

## 4.3.1 PHÂN TÍCH YÊU CẦU DỮ LIỆU

### 1.1. Nhóm Dữ Liệu Chính

| STT | Nhóm | Thực Thể | Mô Tả |
|-----|------|---------|-------|
| 1 | **Quản Lý Người Dùng** | NguoiDung | Thông tin người dùng, tài khoản đăng nhập |
| 2 | **Quản Lý Sản Phẩm** | SanPham | Thông tin sản phẩm bán |
| - | - | DanhMuc | Danh mục phân loại sản phẩm |
| - | - | NhaCungCap | Nhà cung cấp sản phẩm |
| 3 | **Quản Lý Bán Hàng** | HoaDon | Thông tin hóa đơn bán hàng |
| - | - | ChiTietHoaDon | Chi tiết từng sản phẩm trong hóa đơn |
| 4 | **Quản Lý Khách Hàng** | KhachHang | Thông tin khách hàng |
| 5 | **Quản Lý Kho** | PhieuNhapHang | Phiếu nhập hàng từ NCC |
| - | - | ChiTietPhieuNhap | Chi tiết sản phẩm trong phiếu nhập |
| 6 | **Quản Lý Báo Cáo** | LichSuThaoTac | Ghi lại hành động quan trọng |

### 1.2. Thực Thể & Thuộc Tính Chính

#### **Thực Thể: NguoiDung**
- Chứa thông tin tài khoản người dùng
- Thuộc tính: MaNguoiDung, TenDangNhap, MatKhau, HoTen, Email, SoDienThoai, VaiTro, TrangThai, NgayTao
- Khóa chính: MaNguoiDung
- Ràng buộc: TenDangNhap UNIQUE, MatKhau (mã hóa MD5)

#### **Thực Thể: SanPham**
- Chứa thông tin sản phẩm bán
- Thuộc tính: MaSanPham, MaSoSanPham, TenSanPham, MaDanhMuc, MaNCC, GiaBan, GiaNhap, SoLuongTon, TonToiThieu, TonToiDa, MoTa, DuongDanAnh, NgayTao, TrangThai
- Khóa chính: MaSanPham
- Khóa ngoài: MaDanhMuc, MaNCC
- Ràng buộc: MaSoSanPham UNIQUE, GiaBan > 0, SoLuongTon >= 0

#### **Thực Thể: HoaDon**
- Chứa thông tin hóa đơn bán hàng
- Thuộc tính: MaHoaDon, SoHoaDon, MaKhachHang, MaNhanVien, NgayBan, TongTien, GiamGia, ThueVAT, ThanhTien, PhuongThucThanhToan, TrangThai
- Khóa chính: MaHoaDon
- Khóa ngoài: MaKhachHang, MaNhanVien
- Ràng buộc: SoHoaDon UNIQUE, ThanhTien = TongTien - GiamGia + ThueVAT

#### **Thực Thể: ChiTietHoaDon**
- Chứa chi tiết từng sản phẩm trong hóa đơn
- Thuộc tính: MaChiTiet, MaHoaDon, MaSanPham, SoLuong, DonGia, GiamGia, ThanhTien
- Khóa chính: MaChiTiet
- Khóa ngoài: MaHoaDon, MaSanPham
- Ràng buộc: SoLuong > 0, DonGia > 0, ThanhTien = SoLuong * DonGia - GiamGia

#### **Thực Thể: KhachHang**
- Chứa thông tin khách hàng
- Thuộc tính: MaKhachHang, MaSoKhachHang, HoTen, SoDienThoai, Email, DiaChi, LoaiKhachHang, TongChiTieu, NgayTao
- Khóa chính: MaKhachHang
- Ràng buộc: MaSoKhachHang UNIQUE

#### **Thực Thể: DanhMuc**
- Chứa danh mục phân loại sản phẩm
- Thuộc tính: MaDanhMuc, TenDanhMuc, MoTa, NgayTao
- Khóa chính: MaDanhMuc

#### **Thực Thể: NhaCungCap**
- Chứa thông tin nhà cung cấp
- Thuộc tính: MaNCC, TenNCC, SoDienThoai, Email, DiaChi, MaSoThue
- Khóa chính: MaNCC

### 1.3. Quan Hệ Dữ Liệu

- **SanPham** → **DanhMuc**: N:1 (Nhiều sản phẩm thuộc 1 danh mục)
- **SanPham** → **NhaCungCap**: N:1 (Nhiều sản phẩm từ 1 NCC)
- **HoaDon** → **KhachHang**: N:1 (Nhiều hóa đơn của 1 khách)
- **HoaDon** → **NguoiDung**: N:1 (Nhiều hóa đơn do 1 nhân viên lập)
- **ChiTietHoaDon** → **HoaDon**: N:1 (Nhiều chi tiết trong 1 hóa đơn)
- **ChiTietHoaDon** → **SanPham**: N:1 (1 sản phẩm có thể ở nhiều chi tiết)

### 1.4. Không Đưa Cấu Trúc Bằng Ổ Đĩa

Tài liệu này tập trung vào **logic dữ liệu** (Entity-Relationship) và **thiết kế bảng**, không phân tích:
- Cấu trúc vật lý từng file
- Cách lưu trữ trên ổ cứng
- Indexing strategy chi tiết
- Partitioning, Replication

---

## 4.3.2 THIẾT KẾ CDM (CONCEPTUAL DATA MODEL)

### 2.1. Entity-Relationship Diagram (ERD) - Mức Khái Niệm

```
┌─────────────────────┐
│     NguoiDung       │
├─────────────────────┤
│ PK: MaNguoiDung     │
│    TenDangNhap      │
│    MatKhau          │
│    HoTen            │
│    Email            │
│    SoDienThoai      │
│    VaiTro           │
│    TrangThai        │
│    NgayTao          │
└────────┬────────────┘
         │
         │ 1:N (Lập)
         │
         ↓
    ┌─────────────────────────┐
    │     HoaDon              │
    ├─────────────────────────┤
    │ PK: MaHoaDon            │
    │ FK: MaKhachHang         │
    │ FK: MaNhanVien          │
    │     SoHoaDon            │
    │     NgayBan             │
    │     TongTien            │
    │     GiamGia             │
    │     ThueVAT             │
    │     ThanhTien           │
    │     PhuongThucThanhToan │
    │     TrangThai           │
    └──┬──────────────────┬───┘
       │                  │
       │ 1:N              │ 1:N
       │                  │
       ↓                  ↓
  ┌─────────────┐   ┌──────────────────────┐
  │ KhachHang   │   │   ChiTietHoaDon      │
  ├─────────────┤   ├──────────────────────┤
  │ PK:MaKH     │   │ PK: MaChiTiet        │
  │    MaSoKH   │   │ FK: MaHoaDon         │
  │    HoTen    │   │ FK: MaSanPham        │
  │    SoDT     │   │     SoLuong          │
  │    Email    │   │     DonGia           │
  │    DiaChi   │   │     GiamGia          │
  │    LoaiKH   │   │     ThanhTien        │
  │    TongCT   │   └──────────┬───────────┘
  └─────────────┘              │
                               │ 1:N
                               │
                               ↓
            ┌──────────────────────────────┐
            │    SanPham                   │
            ├──────────────────────────────┤
            │ PK: MaSanPham                │
            │ FK: MaDanhMuc                │
            │ FK: MaNCC                    │
            │     MaSoSanPham              │
            │     TenSanPham               │
            │     GiaBan                   │
            │     GiaNhap                  │
            │     SoLuongTon               │
            │     TonToiThieu              │
            │     TonToiDa                 │
            │     MoTa                     │
            │     DuongDanAnh              │
            │     TrangThai                │
            └──┬──────────────┬────────────┘
               │              │
       ┌───────┘              └────────┐
       │ 1:N                          1:N
       │                              │
       ↓                              ↓
  ┌─────────────┐             ┌──────────────┐
  │  DanhMuc    │             │ NhaCungCap   │
  ├─────────────┤             ├──────────────┤
  │ PK: MaDM    │             │ PK: MaNCC    │
  │    TenDM    │             │    TenNCC    │
  │    MoTa     │             │    SoDienThoai│
  │    NgayTao  │             │    Email     │
  └─────────────┘             │    DiaChi    │
                              │    MaSoThue  │
                              └──────────────┘


Legend:
  PK = Primary Key (Khóa Chính)
  FK = Foreign Key (Khóa Ngoài)
  1:N = Một san nhiều (1 Danh Mục có N Sản Phẩm)
  M:N = Nhiều sang nhiều (nếu cần)
```

### 2.2. Xác Định Thực Thể (Entity)

| Thực Thể | Loại | Mô Tả|
|---------|------|------|
| NguoiDung | Strong | Độc lập |
| SanPham | Strong | Độc lập |
| HoaDon | Strong | Độc lập |
| ChiTietHoaDon | **Weak** | **Phụ thuộc HoaDon** |
| KhachHang | Strong | Độc lập |
| DanhMuc | Strong | Độc lập |
| NhaCungCap | Strong | Độc lập |

### 2.3. Xác Định Quan Hệ (Relationship)

| Quan Hệ | Thực Thể 1 | Thực Thể 2 | Cardinality | Mô Tả |
|---------|-----------|-----------|-------------|-------|
| Chứa | DanhMuc | SanPham | 1:N | 1 danh mục chứa N sản phẩm |
| Cung Cấp | NhaCungCap | SanPham | 1:N | 1 NCC cung cấp N sản phẩm |
| Lập | NguoiDung (NV) | HoaDon | 1:N | 1 NV lập N hóa đơn |
| Mua | KhachHang | HoaDon | 1:N | 1 KH mua N hóa đơn |
| Có | HoaDon | ChiTietHoaDon | 1:N | 1 HĐ có N chi tiết |
| Gồm | ChiTietHoaDon | SanPham | N:1 | N chi tiết với 1 SP |

### 2.4. ERD Mức Khái Niệm Chi Tiết

```
Chi tiết Cardinality:
─────────────────

Quan Hệ: DanhMuc (1) ─── (N) SanPham
  - Một danh mục PHẢI có ít nhất 1 sản phẩm
  - Một sản phẩm PHẢI thuộc đúng 1 danh mục
  - Cardinality: (1,1) - (1,N)

Quan Hệ: SanPham (1) ─── (N) ChiTietHoaDon
  - Một sản phẩm CÓ THỂ có 0 hoặc nhiều chi tiết HĐ
  - Một chi tiết HĐ PHẢI gồm 1 sản phẩm
  - Cardinality: (0,N) - (1,1)

Quan Hệ: HoaDon (1) ─── (N) ChiTietHoaDon
  - Một hóa đơn PHẢI có ít nhất 1 chi tiết
  - Một chi tiết PHẢI thuộc 1 hóa đơn
  - Cardinality: (1,N) - (1,1)
  - ChiTietHoaDon là thực thể YẾU (Weak Entity)
```

---

## 4.3.3 CHUẨN HÓA 1NF - 3NF

### 3.1. Nguyên Tắc Chuẩn Hóa

**Dạng Chuẩn 1 (1NF):**
- Mỗi thuộc tính chỉ chứa giá trị nguyên tử (atomic)
- Không có nhóm lặp
- VD: Sản phẩm không được chứa "Giá bán, Giá nhập, Tồn kho" trong 1 campo

**Dạng Chuẩn 2 (2NF):**
- Thỏa 1NF
- Tất cả thuộc tính không chính khóa phụ thuộc HOÀN TOÀN vào khóa chính
- Không được phụ thuộc vào một phần khóa kép
- VD: ChiTietHoaDon (MaHoaDon, MaSanPham) + SoLuong - SoLuong phụ thuộc cả hai

**Dạng Chuẩn 3 (3NF):**
- Thỏa 2NF
- Không có phụ thuộc bắc cầu giữa các thuộc tính không chính khóa
- VD: SanPham không được chứa "MaDanhMuc + TenDanhMuc", chỉ chứa MaDanhMuc

### 3.2. Ví Dụ Chuẩn Hóa: Bảng HoaDon

**Bước 1: Dữ liệu Ban Đầu (UnNormalized)**
```
HoaDon: (SoHoaDon, MaKhachHang, TenKhachHang, SoDienThoai, 
         SanPham1, SoLuong1, Gia1, 
         SanPham2, SoLuong2, Gia2, ...)  ← Lặp lại cột
```

**Bước 2: Chuẩn Hóa 1NF → Loại Bỏ Nhóm Lặp**
```
HoaDon: (MaHoaDon, SoHoaDon, MaKhachHang, TenKhachHang, SoDienThoai, NgayBan)
ChiTietHoaDon: (MaHoaDon, MaSanPham, SoLuong, DonGia, ThanhTien)
```

**Bước 3: Chuẩn Hóa 2NF → Phụ Thuộc Hoàn Toàn Vào Khóa Chính**
```
HoaDon: (MaHoaDon, SoHoaDon, MaKhachHang, NgayBan, TongTien, TrangThai)
KhachHang: (MaKhachHang, TenKhachHang, SoDienThoai, Email)  ← Tách riêng
ChiTietHoaDon: (MaChiTiet, MaHoaDon, MaSanPham, SoLuong, DonGia, ThanhTien)
```

**Bước 4: Chuẩn Hóa 3NF → Loại Bỏ Phụ Thuộc Bắc Cầu**
```
✓ Không còn phụ thuộc bắc cầu
✓ Cùng cấp độ dữ liệu trong các bảng
```

### 3.3. Kết Luận Chuẩn Hóa

✅ **Tất cả bảng trong hệ thống đều đạt chuẩn 3NF**
- Không có dữ liệu lặp lại
- Không có phụ thuộc bắc cầu
- Cấu trúc rõ ràng, bảo trì dễ dàng
- Tránh anomaly: Insert, Update, Delete

---

## 4.3.4 THIẾT KẾ LDM (LOGICAL DATA MODEL)

### 4.1. Danh Sách Tất Cả Bảng

| STT | Tên Bảng | Viết Tắt | Mô Tả |
|-----|----------|----------|-------|
| 1 | NguoiDung | ND | Tài khoản người dùng |
| 2 | SanPham | SP | Sản phẩm bán |
| 3 | DanhMuc | DM | Danh mục sản phẩm |
| 4 | NhaCungCap | NCC | Nhà cung cấp |
| 5 | HoaDon | HD | Hóa đơn bán hàng |
| 6 | ChiTietHoaDon | CTHD | Chi tiết hóa đơn |
| 7 | KhachHang | KH | Khách hàng |
| 8 | PhieuNhapHang | PNH | Phiếu nhập hàng |
| 9 | ChiTietPhieuNhap | CTPNH | Chi tiết phiếu nhập |
| 10 | LichSuThaoTac | LST | Lịch sử hoạt động |

Tổng: **10 bảng** (< 20 bảng, không cần nhóm module)

### 4.2. Lược Đồ Quan Hệ (Relational Schema)

```
NguoiDung (MaNguoiDung, TenDangNhap, MatKhau, HoTen, Email, 
           SoDienThoai, VaiTro, TrangThai, NgayTao)
           PK: MaNguoiDung
           UNIQUE: TenDangNhap

DanhMuc (MaDanhMuc, TenDanhMuc, MoTa, NgayTao)
         PK: MaDanhMuc

NhaCungCap (MaNCC, TenNCC, SoDienThoai, Email, DiaChi, MaSoThue)
           PK: MaNCC

SanPham (MaSanPham, MaSoSanPham, TenSanPham, MaDanhMuc, MaNCC, 
         GiaBan, GiaNhap, SoLuongTon, TonToiThieu, TonToiDa, 
         MoTa, DuongDanAnh, NgayTao, TrangThai)
         PK: MaSanPham
         FK: MaDanhMuc → DanhMuc.MaDanhMuc
         FK: MaNCC → NhaCungCap.MaNCC
         UNIQUE: MaSoSanPham

KhachHang (MaKhachHang, MaSoKhachHang, HoTen, SoDienThoai, Email, 
           DiaChi, LoaiKhachHang, TongChiTieu, NgayTao)
           PK: MaKhachHang
           UNIQUE: MaSoKhachHang

HoaDon (MaHoaDon, SoHoaDon, MaKhachHang, MaNhanVien, NgayBan, 
        TongTien, GiamGia, ThueVAT, ThanhTien, PhuongThucThanhToan, 
        TrangThai)
        PK: MaHoaDon
        FK: MaKhachHang → KhachHang.MaKhachHang
        FK: MaNhanVien → NguoiDung.MaNguoiDung
        UNIQUE: SoHoaDon

ChiTietHoaDon (MaChiTiet, MaHoaDon, MaSanPham, SoLuong, DonGia, 
               GiamGia, ThanhTien)
               PK: MaChiTiet
               FK: MaHoaDon → HoaDon.MaHoaDon
               FK: MaSanPham → SanPham.MaSanPham

PhieuNhapHang (MaPhieuNhap, SoPhieuNhap, MaNCC, NgayNhap, 
               TongTien, GhiChu)
               PK: MaPhieuNhap
               FK: MaNCC → NhaCungCap.MaNCC
               UNIQUE: SoPhieuNhap

ChiTietPhieuNhap (MaChiTietNhap, MaPhieuNhap, MaSanPham, SoLuong, 
                  DonGia, ThanhTien)
                  PK: MaChiTietNhap
                  FK: MaPhieuNhap → PhieuNhapHang.MaPhieuNhap
                  FK: MaSanPham → SanPham.MaSanPham

LichSuThaoTac (MaLichSu, MaNguoiDung, TenThaoTac, DoiTuongBiThaoTac, 
               GiaTriMoi, GiaTriCu, NgayThaoTac)
               PK: MaLichSu
               FK: MaNguoiDung → NguoiDung.MaNguoiDung
```

---

## 4.3.5 THIẾT KẾ PDM (PHYSICAL DATA MODEL)

### 5.1. Chi Tiết 3-5 Bảng Tiêu Biểu

#### **Bảng 1: NguoiDung**
```sql
CREATE TABLE NguoiDung (
    MaNguoiDung INT PRIMARY KEY IDENTITY(1,1),
    TenDangNhap VARCHAR(100) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,  -- Mã hóa MD5/SHA1
    HoTen NVARCHAR(200) NOT NULL,
    Email VARCHAR(100),
    SoDienThoai VARCHAR(20),
    VaiTro NVARCHAR(50) DEFAULT N'Nhân viên',  -- Quản tri, Quản lý, Nhân viên
    TrangThai BIT DEFAULT 1,  -- 1: Hoạt động, 0: Khóa
    NgayTao DATETIME DEFAULT GETDATE(),
    CONSTRAINT CHK_TrangThai CHECK (TrangThai IN (0, 1)),
    CONSTRAINT CHK_VaiTro CHECK (VaiTro IN (N'Quản tri', N'Quản lý', N'Nhân viên'))
);
```

#### **Bảng 2: SanPham**
```sql
CREATE TABLE SanPham (
    MaSanPham INT PRIMARY KEY IDENTITY(1,1),
    MaSoSanPham VARCHAR(50) NOT NULL UNIQUE,
    TenSanPham NVARCHAR(200) NOT NULL,
    MaDanhMuc INT NOT NULL,
    MaNCC INT NOT NULL,
    GiaBan DECIMAL(18,2) NOT NULL,
    GiaNhap DECIMAL(18,2),
    SoLuongTon INT DEFAULT 0,
    TonToiThieu INT DEFAULT 10,
    TonToiDa INT DEFAULT 100,
    MoTa NVARCHAR(1000),
    DuongDanAnh VARCHAR(500),
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1,  -- 1: Đang kinh doanh, 0: Ngưng
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc),
    CONSTRAINT FK_SanPham_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT CHK_GiaBan CHECK (GiaBan > 0),
    CONSTRAINT CHK_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT CHK_TrangThaiSP CHECK (TrangThai IN (0, 1))
);
```

#### **Bảng 3: HoaDon**
```sql
CREATE TABLE HoaDon (
    MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
    SoHoaDon VARCHAR(50) NOT NULL UNIQUE,
    MaKhachHang INT,
    MaNhanVien INT NOT NULL,
    NgayBan DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) NOT NULL,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThueVAT DECIMAL(18,2) DEFAULT 0,
    ThanhTien DECIMAL(18,2) NOT NULL,
    PhuongThucThanhToan NVARCHAR(50),  -- Tiền mặt, Chuyển khoản, Thẻ
    TrangThai NVARCHAR(50) DEFAULT N'Hoàn thành',  -- Hoàn thành, Chờ xử lý, Hủy
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CHK_TongTien CHECK (TongTien > 0),
    CONSTRAINT CHK_TrangThaiHD CHECK (TrangThai IN (N'Hoàn thành', N'Chờ xử lý', N'Hủy'))
);
```

#### **Bảng 4: ChiTietHoaDon**
```sql
CREATE TABLE ChiTietHoaDon (
    MaChiTiet INT PRIMARY KEY IDENTITY(1,1),
    MaHoaDon INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThanhTien AS (SoLuong * DonGia - GiamGia) PERSISTED,  -- Tính tự động
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT CHK_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CHK_DonGia CHECK (DonGia > 0)
);
```

#### **Bảng 5: KhachHang**
```sql
CREATE TABLE KhachHang (
    MaKhachHang INT PRIMARY KEY IDENTITY(1,1),
    MaSoKhachHang VARCHAR(50) UNIQUE,
    HoTen NVARCHAR(200) NOT NULL,
    SoDienThoai VARCHAR(20),
    Email VARCHAR(100),
    DiaChi NVARCHAR(500),
    LoaiKhachHang NVARCHAR(50) DEFAULT N'Thường',  -- Thường, VIP, Sỉ
    TongChiTieu DECIMAL(18,2) DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE(),
    CONSTRAINT CHK_LoaiKH CHECK (LoaiKhachHang IN (N'Thường', N'VIP', N'Sỉ'))
);
```

### 5.2. Các Ràng Buộc Toàn Bộ Bảng

**Bảng còn lại → Phụ lục A (Tài liệu đầy đủ)**

---

## 4.3.6 RÀNG BUỘC & INDEX

### 6.1. Ràng Buộc Bắt Buộc (Mandatory Constraints)

**Primary Key (PK):**
- NguoiDung.MaNguoiDung
- SanPham.MaSanPham
- HoaDon.MaHoaDon
- ChiTietHoaDon.MaChiTiet
- KhachHang.MaKhachHang
- DanhMuc.MaDanhMuc
- NhaCungCap.MaNCC
- PhieuNhapHang.MaPhieuNhap
- ChiTietPhieuNhap.MaChiTietNhap
- LichSuThaoTac.MaLichSu

**Foreign Key (FK):**
- SanPham.MaDanhMuc → DanhMuc.MaDanhMuc
- SanPham.MaNCC → NhaCungCap.MaNCC
- HoaDon.MaKhachHang → KhachHang.MaKhachHang
- HoaDon.MaNhanVien → NguoiDung.MaNguoiDung
- ChiTietHoaDon.MaHoaDon → HoaDon.MaHoaDon (Cascade Delete)
- ChiTietHoaDon.MaSanPham → SanPham.MaSanPham
- PhieuNhapHang.MaNCC → NhaCungCap.MaNCC
- ChiTietPhieuNhap.MaPhieuNhap → PhieuNhapHang.MaPhieuNhap
- ChiTietPhieuNhap.MaSanPham → SanPham.MaSanPham

### 6.2. Ràng Buộc CHECK & UNIQUE

**UNIQUE:**
- NguoiDung.TenDangNhap (Tên đăng nhập duy nhất)
- SanPham.MaSoSanPham (Mã sản phẩm duy nhất)
- HoaDon.SoHoaDon (Số hóa đơn duy nhất)
- KhachHang.MaSoKhachHang (Mã khách hàng duy nhất)
- PhieuNhapHang.SoPhieuNhap (Số phiếu nhập duy nhất)

**CHECK:**
- SanPham.GiaBan > 0
- SanPham.SoLuongTon >= 0
- SanPham.TrangThai IN (0, 1)
- HoaDon.TongTien > 0
- HoaDon.TrangThai IN (...)
- ChiTietHoaDon.SoLuong > 0
- ChiTietHoaDon.DonGia > 0

### 6.3. Index Tối Ưu

**Clustered Index (Mặc định - PK):**
- Mỗi bảng có 1 Clustered Index (Primary Key)

**Non-Clustered Index (Tìm kiếm nhanh):**
```sql
-- Tìm kiếm người dùng theo tên đăng nhập
CREATE NONCLUSTERED INDEX IX_NguoiDung_TenDangNhap 
ON NguoiDung(TenDangNhap);

-- Tìm kiếm sản phẩm theo danh mục
CREATE NONCLUSTERED INDEX IX_SanPham_MaDanhMuc 
ON SanPham(MaDanhMuc);

-- Tìm kiếm hóa đơn theo khách hàng
CREATE NONCLUSTERED INDEX IX_HoaDon_MaKhachHang 
ON HoaDon(MaKhachHang);

-- Tìm kiếm hóa đơn theo ngày
CREATE NONCLUSTERED INDEX IX_HoaDon_NgayBan 
ON HoaDon(NgayBan);

-- Tìm kiếm chi tiết hóa đơn
CREATE NONCLUSTERED INDEX IX_CTHD_MaHoaDon 
ON ChiTietHoaDon(MaHoaDon);

-- Tìm kiếm lịch sử theo người dùng
CREATE NONCLUSTERED INDEX IX_LichSu_MaNguoiDung 
ON LichSuThaoTac(MaNguoiDung);
```

### 6.4. Tổng Bộ Constraint & Index → Phụ Lục B

**Danh sách đầy đủ tất cả:**
- PK (10)
- FK (12)
- UNIQUE (5)
- CHECK (15+)
- Non-Clustered Index (10+)

Không phân tích chi tiết Execution Plan

---

## 4.3.7 DATABASE DIAGRAM

### 7.1. Sơ Đồ ER Model Hoàn Chỉnh

```
┌─────────────────────────────────────────────────────────────────────┐
│                                                                      │
│    ┌─────────────────┐        ┌─────────────────┐                  │
│    │   DanhMuc       │        │  NhaCungCap     │                  │
│    ├─────────────────┤        ├─────────────────┤                  │
│    │ MaDanhMuc  (PK) │        │ MaNCC  (PK)     │                  │
│    │ TenDanhMuc      │        │ TenNCC          │                  │
│    │ MoTa            │        │ SoDienThoai     │                  │
│    │ NgayTao         │        │ Email           │                  │
│    └────────┬────────┘        └────────┬────────┘                  │
│             │ 1:N                     │ 1:N                        │
│             │                         │                            │
│             └─────────────┬───────────┘                            │
│                           │                                        │
│                           ↓                                        │
│             ┌─────────────────────────────┐                       │
│             │      SanPham                │                       │
│             ├─────────────────────────────┤                       │
│             │ MaSanPham (PK)              │                       │
│             │ MaSoSanPham (UNIQUE)        │                       │
│             │ TenSanPham                  │                       │
│             │ MaDanhMuc (FK) ─────┐       │                       │
│             │ MaNCC (FK) ─────┐   │       │                       │
│             │ GiaBan          │   │       │                       │
│             │ GiaNhap         │   │       │                       │
│             │ SoLuongTon      │   │       │                       │
│             │ TonToiThieu     │   │       │                       │
│             │ TonToiDa        │   │       │                       │
│             │ MoTa            │   │       │                       │
│             │ TrangThai       │   │       │                       │
│             │ NgayTao         │   │       │                       │
│             └────────┬────────┘   │       │                       │
│                      │            │       │                       │
│              ┌───────┴(1:N)────┐  │       │                       │
│              │                 │  │       │                       │
│              ↓                 ↓  │       │                       │
│     ┌─────────────────┐   ┌────────────────────┐                 │
│     │ ChiTietPhieuNhap│   │ ChiTietHoaDon      │                 │
│     ├─────────────────┤   ├────────────────────┤                 │
│     │ MaChiTietNhap(PK) (←FK) MaSanPham (FK) →)                 │
│     │ MaPhieuNhap(FK) │   │ MaHoaDon(FK)       │                 │
│     │ SoLuong         │   │ SoLuong            │                 │
│     │ DonGia          │   │ DonGia             │                 │
│     └─────────────────┘   │ GiamGia            │                 │
│              ↑            │ ThanhTien (CALC)   │                 │
│              │ 1:N  N:1   └────────┬───────────┘                 │
│              │            Cascade   │                             │
│              │            Delete    │ 1:N                        │
│      ┌───────┴──────┐              ↓                             │
│      │              │    ┌──────────────────┐                    │
│      ↓              │    │   HoaDon         │                    │
│ ┌─────────────────┐ │    ├──────────────────┤                    │
│ │PhieuNhapHang    │ │    │ MaHoaDon (PK)    │                    │
│ ├─────────────────┤ ├────│ MaKhachHang (FK) │─┐                  │
│ │ MaPhieuNhap(PK)─┘ │    │ MaNhanVien(FK) ──┼─┐ 1:N              │
│ │ SoPhieuNhap      │    │ SoHoaDon (UNIQUE)│ │                  │
│ │ MaNCC (FK) ──┐   │    │ NgayBan          │ │                  │
│ │ NgayNhap     │   │    │ TongTien         │ │                  │
│ │ TongTien     │   │    │ GiamGia          │ │                  │
│ │ GhiChu       │   │    │ ThueVAT          │ │                  │
│ └──────────────┘   │    │ ThanhTien        │ │                  │
│        │N:1        │    │ PhuongThucTT     │ │                  │
│        │           │    │ TrangThai        │ │                  │
│        │           │    └──────────────────┘ │                  │
│        └───────────┴────────────┬─────────────┘                  │
│                                 │                                │
│                           ┌─────┴──────┐                        │
│                           │            │                        │
│                 ┌─────────┴─────◄──────┴─────────┐              │
│                 │ N:1      N:1                    │              │
│                 ↓                                 ↓              │
│        ┌──────────────────┐          ┌──────────────────┐      │
│        │  KhachHang       │          │   NguoiDung      │      │
│        ├──────────────────┤          ├──────────────────┤      │
│        │ MaKhachHang(PK)  │          │ MaNguoiDung(PK)  │      │
│        │ MaSoKhachHang    │          │ TenDangNhap      │      │
│        │ HoTen            │          │ MatKhau          │      │
│        │ SoDienThoai      │          │ HoTen            │      │
│        │ Email            │          │ Email            │      │
│        │ DiaChi           │          │ SoDienThoai      │      │
│        │ LoaiKhachHang    │          │ VaiTro           │      │
│        │ TongChiTieu      │          │ TrangThai        │      │
│        │ NgayTao          │          │ NgayTao          │      │
│        └──────────────────┘          └────────┬─────────┘      │
│                                               │ 1:N             │
│                                               │                 │
│                                      ┌────────↓────────┐       │
│                                      │  LichSuThaoTac  │       │
│                                      ├─────────────────┤       │
│                                      │ MaLichSu (PK)   │       │
│                                      │ MaNguoiDung(FK) │       │
│                                      │ TenThaoTac      │       │
│                                      │ DoiTuongBiTT    │       │
│                                      │ GiaTriMoi       │       │
│                                      │ GiaTriCu        │       │
│                                      │ NgayThaoTac     │       │
│                                      └─────────────────┘       │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

Chú Thích:
 PK = Primary Key (Khóa Chính)
 FK = Foreign Key (Khóa Ngoài)
 UNIQUE = Không trùng lặp
 CALC = Cột tính toán (Computed Column)
 1:N = Quan hệ một-nhiều
 N:1 = Quan hệ nhiều-một
 →| = Mũi tên chỉ FK
```

---

## 4.3.8 TRÍCH ĐOẠN SCRIPT SQL

### 8.1. Ví Dụ CREATE TABLE (Chọn 2 Bảng)

```sql
-- ============================================================
-- SCRIPT 1: Tạo Bảng DanhMuc
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DanhMuc')
BEGIN
    CREATE TABLE DanhMuc (
        MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
        TenDanhMuc NVARCHAR(100) NOT NULL,
        MoTa NVARCHAR(500),
        NgayTao DATETIME DEFAULT GETDATE()
    );
    PRINT 'Bảng DanhMuc được tạo thành công';
END
GO


-- ============================================================
-- SCRIPT 2: Tạo Bảng SanPham (Có FK)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SanPham')
BEGIN
    CREATE TABLE SanPham (
        MaSanPham INT PRIMARY KEY IDENTITY(1,1),
        MaSoSanPham VARCHAR(50) NOT NULL UNIQUE,
        TenSanPham NVARCHAR(200) NOT NULL,
        MaDanhMuc INT NOT NULL,
        MaNCC INT NOT NULL,
        GiaBan DECIMAL(18,2) NOT NULL,
        GiaNhap DECIMAL(18,2),
        SoLuongTon INT DEFAULT 0,
        TonToiThieu INT DEFAULT 10,
        TonToiDa INT DEFAULT 100,
        MoTa NVARCHAR(1000),
        DuongDanAnh VARCHAR(500),
        NgayTao DATETIME DEFAULT GETDATE(),
        TrangThai BIT DEFAULT 1,
        
        -- Constraints
        CONSTRAINT FK_SanPham_DanhMuc 
            FOREIGN KEY (MaDanhMuc) 
            REFERENCES DanhMuc(MaDanhMuc),
            
        CONSTRAINT FK_SanPham_NhaCungCap 
            FOREIGN KEY (MaNCC) 
            REFERENCES NhaCungCap(MaNCC),
            
        CONSTRAINT CHK_GiaBan_Positive 
            CHECK (GiaBan > 0),
            
        CONSTRAINT CHK_SoLuongTon_NonNegative 
            CHECK (SoLuongTon >= 0),
            
        CONSTRAINT CHK_TrangThaiSP 
            CHECK (TrangThai IN (0, 1))
    );
    
    -- Tạo Index cho tìm kiếm nhanh
    CREATE NONCLUSTERED INDEX IX_SanPham_MaDanhMuc 
    ON SanPham(MaDanhMuc);
    
    CREATE NONCLUSTERED INDEX IX_SanPham_MaSoSanPham 
    ON SanPham(MaSoSanPham);
    
    PRINT 'Bảng SanPham được tạo thành công';
END
GO


-- ============================================================
-- SCRIPT 3: Thêm Dữ Liệu Mẫu
-- ============================================================
-- Thêm danh mục
INSERT INTO DanhMuc (TenDanhMuc, MoTa) VALUES
(N'Linh kiện điện tử', N'Cac loai linh kien dien tu co ban'),
(N'IC - Vi mach', N'Cac loai IC, vi mach tich hop'),
(N'Cam bien', N'Cac loai cam bien'),
(N'Module', N'Cac module chuc nang');
GO

-- Thêm nhà cung cấp
INSERT INTO NhaCungCap (TenNCC, SoDienThoai, Email, DiaChi) VALUES
(N'Nhà cung cấp A', '0968888888', 'a@example.com', N'Hà Nội'),
(N'Nhà cung cấp B', '0987777777', 'b@example.com', N'TP.HCM');
GO

-- Thêm sản phẩm
INSERT INTO SanPham (MaSoSanPham, TenSanPham, MaDanhMuc, MaNCC, GiaBan, GiaNhap, SoLuongTon, TonToiThieu)
VALUES
('IC001', N'Chip Arduino', 1, 1, 150000, 80000, 50, 10),
('CAM001', N'Cảm biến ánh sáng', 3, 2, 25000, 12000, 30, 5);
GO
```

### 8.2. Toàn Bộ Script SQL → Phụ Lục C

**Bao gồm:**
- CREATE DATABASE
- CREATE 10 TABLE
- CREATE INDEX
- INSERT dữ liệu mẫu
- ALTER TABLE (nếu cần)
- Triggers (nếu có)

---

## KẾT LUẬN CHƯƠNG 4

| Phần | Nội Dung | Hoàn Thành |
|------|---------|-----------|
| **4.1** | Phân tích hệ thống (6 mục) | ✓ |
| **4.2** | Thiết kế hệ thống (2 mục) | ✓ |
| **4.3** | Phân tích & thiết kế CSDL (8 mục) | ✓ |

### Tóm Tắt Kết Quả

✅ **Phân Tích Yêu Cầu Hệ Thống**
- 5 tác nhân chính
- 15+ yêu cầu chức năng
- 7 yêu cầu phi chức năng

✅ **Thiết Kế Hệ Thống**
- Mô hình 3-Tier/MVC
- Class Diagram đầy đủ
- 3+ Sequence Diagram

✅ **Thiết Kế CSDL**
- 10 bảng (Chuẩn 3NF)
- ERD hoàn chỉnh
- Toàn bộ ràng buộc & Index
- Script SQL minh họa

### Liên Kết Sang Chương Tiếp Theo

**Chương 5: Cài Đặt & Kiểm Thử**
- Triển khai thiết kế vào code
- Unit Test & Integration Test
- User Acceptance Test (UAT)
- Deployment

---

**Tài liệu được tạo bởi:** GitHub Copilot  
**Ngày tạo:** 14/03/2026  
**Dự án:** QLCHBanLinhKien (Quản Lý Cửa Hàng Bán Linh Kiện Điện Tử)

