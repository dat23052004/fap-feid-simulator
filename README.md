# FAP + FEID Simulator

Hai ứng dụng .NET 9 chạy local để giả lập hai hệ thống độc lập trong cùng repository:

- **FEID Simulator** (`src/FeidSimulator.Api`, cổng `5002`) xác thực Google và dùng `feid-simulator.db`.
- **FAP Simulator** (`src/FapSimulator.Api`, cổng `5003`) cung cấp dữ liệu đào tạo/nhân sự và dùng `fap-simulator.db`.

FEID không đọc database FAP trong quá trình đăng nhập. Việc một tài khoản FEID đăng nhập thành công không phụ
thuộc người đó có hồ sơ FAP hay không.

## Chạy local

Mở terminal thứ nhất để chạy FEID:

```powershell
cd E:\LearnFPT\Do_An\fap-feid-simulator
dotnet run --project src/FeidSimulator.Api --launch-profile http
```

Mở terminal thứ hai để chạy FAP:

```powershell
cd E:\LearnFPT\Do_An\fap-feid-simulator
$env:Fap__ApiKey = 'local-development-key'
dotnet run --project src/FapSimulator.Api --launch-profile http
```

- FEID: `http://localhost:5002/feid/login`
- FEID Swagger: `http://localhost:5002/swagger`
- FAP: `http://localhost:5003/fap`
- FAP Swagger: `http://localhost:5003/swagger`

Mỗi server tự tạo database trong thư mục `App_Data` của chính project. Mỗi lần khởi động, dữ liệu seed hiện có được
đồng bộ và bản ghi còn thiếu được bổ sung; không cần xóa database khi chỉ thêm tài khoản mẫu. Hai project không tham
chiếu source code hoặc truy cập database của nhau.

## Dữ liệu mẫu

- FEID có tài khoản sinh viên và cán bộ, liên kết Google email với `FEID ID` và mã trường.
- FAP có 151 sinh viên, dữ liệu học kỳ/điểm/GPA/khen thưởng/kỷ luật và ba hồ sơ cán bộ mẫu.
- `dat2305204@gmail.com` liên kết với sinh viên `SE180001`.
- Cán bộ mẫu: `CB0001`, `CB0002`, `CB0003`.
- Bốn tài khoản kiểm thử dùng chung `FeidId` tương ứng giữa FEID và FAP:
  `datdthe181500@fpt.edu.vn`, `quynvhe182531@fpt.edu.vn`, `longnhhe181326@fpt.edu.vn`,
  `tunglddhe181851@fpt.edu.vn` (Student `HE181851`).

Các database là độc lập. `FEID ID` chỉ là khóa liên kết mô phỏng giữa hai hệ thống.

## Google FEID

Trang FEID dùng Google Identity Services và backend xác minh Google ID token bằng issuer, audience, lifetime và
`email_verified`. Web Client ID công khai nằm ở `Feid:GoogleClientId` và có thể ghi đè bằng biến môi trường:

```powershell
$env:Feid__GoogleClientId = '<google-web-client-id>'
```

Trong Google Cloud Console, thêm `http://localhost:5002` vào **Authorized JavaScript origins** của Web Client ID.
Không cần và không được đặt Google Client Secret trong frontend.

Sau khi xác thực thành công, FEID chuyển về RLAMS theo `Feid:RlamsReturnUrl` (mặc định
`http://localhost:5173/auth/feid/callback`) và đặt Google credential trong URL fragment để không gửi nó qua query/server log.
RLAMS đổi credential lấy phiên của chính nó rồi xóa fragment. Có thể ghi đè callback local bằng:

```powershell
$env:Feid__RlamsReturnUrl = 'http://localhost:5173/auth/feid/callback'
```

## FAP API

Các API backend-to-backend yêu cầu header `X-Api-Key`:

- `GET /api/v1/students/{rollNumber}`
- `GET /api/v1/students/{rollNumber}/academic-record`
- `GET /api/v1/staff/{staffCode}`

Ví dụ:

```powershell
$headers = @{ 'X-Api-Key' = $env:Fap__ApiKey }
Invoke-RestMethod 'http://localhost:5003/api/v1/students/SE180001' -Headers $headers
Invoke-RestMethod 'http://localhost:5003/api/v1/students/SE180001/academic-record' -Headers $headers
Invoke-RestMethod 'http://localhost:5003/api/v1/staff/CB0001' -Headers $headers
```

Trang `/fap` dùng các endpoint hiển thị local riêng để không đưa API key vào trình duyệt.

## Build

```powershell
dotnet build FapSimulator.sln -c Release
```
