# FAP + FEID Simulator

Hai ứng dụng .NET 9 chạy local để giả lập hai hệ thống độc lập trong cùng repository:

- **FEID Simulator** (`src/FeidSimulator.Api`, cổng `5002`) xác thực Google và dùng `feid-simulator.db`.
- **FAP Simulator** (`src/FapSimulator.Api`, cổng `5003`) cung cấp dữ liệu học vụ sinh viên và dùng `fap-simulator.db`.

FEID không đọc database FAP trong quá trình đăng nhập. Việc một tài khoản FEID đăng nhập thành công không phụ
thuộc người đó có hồ sơ FAP hay không.

## Chạy local

Mở terminal thứ nhất để chạy FEID:

```powershell
cd d:\Project_Home\fap-feid-simulator
dotnet run --project src/FeidSimulator.Api --launch-profile http
```

Mở terminal thứ hai để chạy FAP (đặt `Fap__ApiKey` khớp với `Fap:ApiKey` trong `LabX/be/src/Api/appsettings.json`):

```powershell
cd d:\Project_Home\fap-feid-simulator
$env:Fap__ApiKey = 'rlams-fap-local-8e5cf74a1b926d30'
dotnet run --project src/FapSimulator.Api --launch-profile http
```

- FEID: `http://localhost:5002/feid/login`
- FEID Swagger: `http://localhost:5002/swagger`
- FAP: `http://localhost:5003/fap`
- FAP Swagger: `http://localhost:5003/swagger`

Mỗi server tự tạo và đồng bộ database trong thư mục `App_Data` của chính project khi khởi động (tự động dọn bản ghi cũ không còn trong seed và bổ sung bản ghi mới). Hai project không tham chiếu source code hoặc truy cập database của nhau.

## Dữ liệu mẫu (đồng bộ với `seed-data3` của RLAMS)

- **FEID (`202` tài khoản = `26 Staff` + `176 Student`)**:
  - `25` tài khoản **Staff** đã có trong RLAMS (không phải `CANDIDATE`: `1` System Admin `CB0001`, `4` Campus Admin `CB0002`..`CB0005`, `20` Lab Manager `CB0006`..`CB0025`).
  - `175` tài khoản **Student** đã có trong RLAMS (tất cả tài khoản `CANDIDATE`: Project Manager, Lab Member, Candidate bên ngoài với mã sinh viên `HE`/`SE`/`DE`/`CE`).
  - **`2` tài khoản Google thật dùng để demo luồng đăng nhập FEID lần đầu vào RLAMS** (chưa tồn tại trong database `rlams`):
    - **Staff đăng nhập lần đầu**: `long110604@gmail.com` (`Staff`, `CB0026` — không có trong RLAMS, không có trong FAP).
    - **Student đăng nhập lần đầu**: `longnhhe181326@fpt.edu.vn` (`Student`, `HE181326` — không có trong RLAMS, có đầy đủ hồ sơ & bảng điểm trong FAP).
- **FAP (`176` sinh viên, `0` Staff)**:
  - FAP chỉ lưu thông tin hồ sơ học vụ, bảng điểm học kỳ, GPA, khen thưởng và kỷ luật của **176 sinh viên** (`175` sinh viên RLAMS + `HE181326`), hoàn toàn không chứa hồ sơ cán bộ (`Staff`).

Các database là độc lập. `FEID ID` và `RollNumber` là khóa liên kết mô phỏng giữa các hệ thống.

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
RLAMS đổi credential lấy phiên của chính nó rồi xóa fragment.

## FAP API

Các API backend-to-backend của sinh viên yêu cầu header `X-Api-Key`:

- `GET /api/v1/students/{rollNumber}`
- `GET /api/v1/students/{rollNumber}/academic-record`

Ví dụ:

```powershell
$headers = @{ 'X-Api-Key' = $env:Fap__ApiKey }
Invoke-RestMethod 'http://localhost:5003/api/v1/students/HE181326' -Headers $headers
Invoke-RestMethod 'http://localhost:5003/api/v1/students/HE181326/academic-record' -Headers $headers
```

Trang `/fap` dùng các endpoint hiển thị local riêng để không đưa API key vào trình duyệt.

## Build & Test

```powershell
dotnet build FapSimulator.sln -c Release
dotnet test FapSimulator.sln -c Release --no-build
```
