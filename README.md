Game đối kháng theo lượt: chọn 1 trong **10 loài thú**, lần lượt đánh **50 quái vật** (cấp 1 → 50, mỗi 10 cấp có BOSS), dùng **đồ ăn** để tăng chỉ số. Thắng thì đánh quái kế tiếp, thua thì kết thúc và lưu kỷ lục.
## Yêu cầu
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (để build) hoặc .NET 8 Runtime (chỉ để chạy bản đã đóng gói).
* Không cần cài thêm thư viện NuGet nào.

## Chạy nhanh
```bash
dotnet run --project src/ZooBattle.ConsoleUI
```
> Terminal Windows nên dùng Windows Terminal hoặc chạy `chcp 65001` trước để hiển thị đúng tiếng Việt và biểu tượng.

## Chạy kiểm thử (32 test case)
```bash
dotnet run --project tests/ZooBattle.Tests
# hoặc: ./build_and_test.sh
```

## (Tùy chọn) Đóng gói thư mục chạy bằng `dotnet`
* Windows: chạy `publish.bat` → thư mục `publish/`, rồi `run.bat` (hoặc `dotnet publish\ZooBattle.dll`).
* Linux/macOS: `./publish.sh` → `dotnet publish/ZooBattle.dll`.

Thư mục `publish/` gồm `ZooBattle.dll`, thư mục `Config/` (file cấu hình). Khi chơi, game tự tạo `data/highscores.json` (kỷ lục) và `logs/zoobattle.log` (nhật ký lỗi) cạnh file chạy.

## Cấu hình
Mọi thông số nằm trong `src/ZooBattle.ConsoleUI/Config/gamesettings.json` (bản chạy: `Config/gamesettings.json`): số cấp tối đa, chỉ số quái theo cấp, hiệu ứng đồ ăn, phần thưởng, công thức chiến đấu, chỉ số 10 thú. Chỉnh file rồi chạy lại, **không cần biên dịch**. Dùng file ở vị trí khác: `dotnet run --project src/ZooBattle.ConsoleUI -- --config duong/dan/cau_hinh.json` (hai lần `--`: lần đầu để truyền tham số cho game). File thiếu hoặc sai định dạng thì game dùng cấu hình mặc định và ghi log.

### Thêm một thú / kỹ năng mới
* Thú mới: thêm 1 mục vào mảng `Animals` trong JSON (chọn `SkillKey` có sẵn: `Heavy`, `Pierce`, `Double`, `Stun`, `Lifesteal`, `Heal`).
* Kỹ năng mới: tạo lớp kế thừa `SkillBase` trong `Domain/Skills`, thêm 1 dòng `Register(...)` trong `SkillFactory`, rồi dùng khóa đó trong JSON.
