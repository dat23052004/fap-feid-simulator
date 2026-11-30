using FapSimulator.Api.Models;

namespace FapSimulator.Api.Data;

public static class MockAchievementData
{
    public static readonly IReadOnlyDictionary<string, IReadOnlyList<RewardDto>>
        RewardsByRollNumber =
            new Dictionary<string, IReadOnlyList<RewardDto>>(StringComparer.OrdinalIgnoreCase)
            {
                ["HE181326"] =
                [
                    new("AWD001", "Sinh viên Giỏi học kỳ Spring 2026", "Academic", "Spring2026",
                        new DateOnly(2026, 5, 15), "Đạt thành tích học tập và đồ án xuất sắc học kỳ Spring 2026."),
                ],
                ["HE170101"] =
                [
                    new("AWD002", "Khen thưởng Nghiên cứu khoa học sinh viên IA Lab", "Research", "Spring2026",
                        new DateOnly(2026, 5, 20), "Đóng góp nổi bật trong nhóm nghiên cứu An toàn thông tin."),
                ],
                ["HE170301"] =
                [
                    new("AWD003", "Giải thưởng Đồ án Thiết kế mỹ thuật số tiêu biểu", "Academic", "Spring2026",
                        new DateOnly(2026, 5, 20), "Sản phẩm tương tác AR văn hóa đạt đánh giá cao từ hội đồng."),
                ],
                ["SE170501"] =
                [
                    new("AWD004", "Khen thưởng Công bố khoa học sinh viên AIC Lab", "Research", "Summer2026",
                        new DateOnly(2026, 8, 18), "Đồng tác giả bài báo khoa học về thị giác máy tính công nghiệp."),
                ],
                ["SE170601"] =
                [
                    new("AWD005", "Sinh viên Xuất sắc học kỳ Summer 2026", "Academic", "Summer2026",
                        new DateOnly(2026, 9, 5), "Điểm trung bình học kỳ nằm trong nhóm dẫn đầu chuyên ngành."),
                ],
                ["SE171101"] =
                [
                    new("AWD006", "Khen thưởng Nghiên cứu quốc tế AiTA Lab", "Research", "Summer2026",
                        new DateOnly(2026, 9, 10), "Tham gia nhóm nghiên cứu có bài báo được chấp nhận tại hội nghị IEEE."),
                ],
                ["DE171301"] =
                [
                    new("AWD007", "Sinh viên Giỏi chuyên ngành An toàn thông tin", "Academic", "Spring2026",
                        new DateOnly(2026, 5, 15), "Hoàn thành xuất sắc các học phần mạng và bảo mật hệ thống."),
                ],
                ["CE171701"] =
                [
                    new("AWD008", "Giải thưởng Khởi nghiệp công nghệ sinh viên Cần Thơ", "Innovation", "Summer2026",
                        new DateOnly(2026, 8, 25), "Phát triển giải pháp AI ứng dụng thực tiễn tại khu vực ĐBSCL."),
                ],
                ["HE180104"] =
                [
                    new("AWD009", "Sinh viên Giỏi học kỳ Spring 2026", "Academic", "Spring2026",
                        new DateOnly(2026, 5, 15), "Thành tích học tập tốt trước khi trúng tuyển vào IA Lab."),
                ],
                ["SE180504"] =
                [
                    new("AWD010", "Sinh viên Giỏi học kỳ Summer 2026", "Academic", "Summer2026",
                        new DateOnly(2026, 9, 5), "Thành tích thực hành tốt ở các học phần xử lý ảnh và học sâu."),
                ],
                ["HE190001"] =
                [
                    new("AWD011", "Học bổng Khuyến khích học tập Fall 2026", "Academic", "Summer2026",
                        new DateOnly(2026, 9, 5), "Ứng viên tiềm năng có điểm GPA tích lũy loại Giỏi."),
                ],
                ["DE190003"] =
                [
                    new("AWD012", "Giải Khuyến khích Cuộc thi Lập trình Sinh viên", "Competition", "Summer2026",
                        new DateOnly(2026, 8, 12), "Đạt giải khuyến khích cuộc thi thuật toán cấp cơ sở Đà Nẵng."),
                ],
                ["HE190005"] =
                [
                    new("AWD013", "Sinh viên Giỏi học kỳ Summer 2026", "Academic", "Summer2026",
                        new DateOnly(2026, 9, 5), "Đạt điểm xuất sắc các môn nền tảng Trí tuệ nhân tạo."),
                ],
                ["HE190021"] =
                [
                    new("AWD014", "Sinh viên Giỏi học kỳ Summer 2026", "Academic", "Summer2026",
                        new DateOnly(2026, 9, 5), "Hoàn thành tốt học phần dự án phần mềm và cơ sở dữ liệu."),
                ],
            };

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<DisciplineDto>>
        DisciplinesByRollNumber =
            new Dictionary<string, IReadOnlyList<DisciplineDto>>(StringComparer.OrdinalIgnoreCase)
            {
                ["HE190009"] =
                [
                    new("DIS001", "Nhắc nhở chuyên cần học kỳ Summer 2026", "Warning", "Summer2026",
                        new DateOnly(2026, 7, 10), "Resolved", "Nghỉ quá số buổi thực hành quy định của 1 học phần; đã học cải thiện."),
                ],
                ["DE190019"] =
                [
                    new("DIS002", "Nhắc nhở tiến độ nộp bài tập lớn", "Warning", "Summer2026",
                        new DateOnly(2026, 7, 22), "Resolved", "Nộp trễ báo cáo giữa kỳ môn Thống kê; đã khắc phục đầy đủ."),
                ],
                ["HE190029"] =
                [
                    new("DIS003", "Nhắc nhở chuyên cần học kỳ Summer 2026", "Warning", "Summer2026",
                        new DateOnly(2026, 7, 15), "Resolved", "Đã cam kết đảm bảo lịch học tập và thực hành đúng quy định."),
                ],
            };
}
