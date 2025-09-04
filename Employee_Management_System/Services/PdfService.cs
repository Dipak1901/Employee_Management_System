using Employee_Management_System.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using System.Globalization;

namespace Employee_Management_System.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateAttendanceReportPdf(IEnumerable<AttendanceSummaryDto> data, DateTime? startDate, DateTime? endDate)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // ---------------- HEADER ----------------
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeColumn().Text("Attendance Summary Report")
                                .FontSize(16).SemiBold().AlignCenter();
                        });

                        col.Item().Height(5);

                        col.Item().Row(r =>
                        {
                            var range = (startDate.HasValue || endDate.HasValue)
                                ? $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}"
                                : "All dates";
                            r.RelativeColumn().Text($"Date Range: {range}")
                                .FontSize(10).AlignCenter();
                        });

                        col.Item().Height(10);
                    });

                    // ---------------- CONTENT ----------------
                    page.Content().Element(content =>
                    {
                        if (!data.Any())
                        {
                            content.AlignCenter().Text("No records found for the selected date range.");
                            return;
                        }

                        content.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);  // ID
                                columns.RelativeColumn(3);   // Name
                                columns.ConstantColumn(60);  // Total
                                columns.ConstantColumn(60);  // Present
                                columns.ConstantColumn(60);  // Absent
                                columns.ConstantColumn(60);  // Leave
                                columns.ConstantColumn(80);  // %
                            });

                            table.Header(headerRow =>
                            {
                                headerRow.Cell().Text("ID").SemiBold();
                                headerRow.Cell().Text("Employee").SemiBold();
                                headerRow.Cell().Text("Total").SemiBold();
                                headerRow.Cell().Text("Present").SemiBold();
                                headerRow.Cell().Text("Absent").SemiBold();
                                headerRow.Cell().Text("Leave").SemiBold();
                                headerRow.Cell().Text("Attendance %").SemiBold();
                            });

                            foreach (var r in data)
                            {
                                table.Cell().Text(r.EmployeeId.ToString());
                                table.Cell().Text(r.EmployeeName);
                                table.Cell().Text(r.TotalDays.ToString());
                                table.Cell().Text(r.DaysPresent.ToString());
                                table.Cell().Text(r.DaysAbsent.ToString());
                                table.Cell().Text(r.DaysOnLeave.ToString());
                                table.Cell().Text($"{r.AttendancePercentage:F2}%");
                            }
                        });
                    });

                    // ---------------- FOOTER ----------------
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated: ");
                        x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).SemiBold();
                    });
                });
            });

            return doc.GeneratePdf();
        }

        public byte[] GenerateSalaryReportPdf(IEnumerable<SalaryReportDto> data)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // ---------------- HEADER ----------------
                    page.Header().Column(col =>
                    {
                        col.Item().Row(r =>
                        {
                            r.RelativeColumn().Text("Salary Report")
                                .FontSize(16).SemiBold().AlignCenter();
                        });

                        col.Item().Height(10);
                    });

                    // ---------------- CONTENT ----------------
                    page.Content().Element(content =>
                    {
                        if (!data.Any())
                        {
                            content.AlignCenter().Text("No salary data available.");
                            return;
                        }

                        content.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);   // DeptId
                                columns.RelativeColumn(3);    // Dept name
                                columns.ConstantColumn(60);   // Emp count
                                columns.ConstantColumn(100);  // Total salary
                                columns.ConstantColumn(100);  // Avg salary
                            });

                            table.Header(h =>
                            {
                                h.Cell().Text("ID").SemiBold();
                                h.Cell().Text("Department").SemiBold();
                                h.Cell().Text("Employees").SemiBold();
                                h.Cell().Text("Total Salary").SemiBold();
                                h.Cell().Text("Average").SemiBold();
                            });

                            foreach (var r in data)
                            {
                                table.Cell().Text(r.DepartmentId.ToString());
                                table.Cell().Text(r.DepartmentName);
                                table.Cell().Text(r.EmployeeCount.ToString());
                                table.Cell().Text(r.TotalSalary.ToString("C", CultureInfo.InvariantCulture));
                                table.Cell().Text(r.AverageSalary.ToString("C", CultureInfo.InvariantCulture));
                            }
                        });
                    });

                    // ---------------- FOOTER ----------------
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated: ");
                        x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).SemiBold();
                    });
                });
            });

            return doc.GeneratePdf();
        }
    }
}
