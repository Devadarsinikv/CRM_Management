using CRM_Management.Models.ViewModels;
using CRM_Management.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CRM_Management.Services
{
    public class ReportPdfService
    {
        public byte[] GenerateLeadSummaryPdf(
    int totalLeads,
    int newLeads,
    int interestedLeads,
    int convertedLeads,
    int rejectedLeads)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("CRM MANAGEMENT SYSTEM")
                        .FontSize(22)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    page.Content()
                        .Column(column =>
                        {
                            column.Item().Text("Lead Summary Report")
                                .FontSize(18)
                                .Bold();

                            column.Item().PaddingVertical(20);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                void AddRow(string title, string value)
                                {
                                    table.Cell().Border(1).Padding(8).Text(title).Bold();
                                    table.Cell().Border(1).Padding(8).Text(value);
                                }

                                AddRow("Total Leads", totalLeads.ToString());
                                AddRow("New Leads", newLeads.ToString());
                                AddRow("Interested Leads", interestedLeads.ToString());
                                AddRow("Converted Leads", convertedLeads.ToString());
                                AddRow("Rejected Leads", rejectedLeads.ToString());
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generated On : {DateTime.Now:dd-MM-yyyy hh:mm tt}");
                });

            }).GeneratePdf();
        }
            public byte[] GenerateCallHistoryPdf(List<CallHistoryReportViewModel> history)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header()
                        .Text("CRM MANAGEMENT SYSTEM")
                        .FontSize(20)
                        .Bold();

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Call History Report")
                            .FontSize(16)
                            .Bold();

                        column.Item().PaddingVertical(15);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5).Text("Date");
                                header.Cell().Border(1).Padding(5).Text("Customer");
                                header.Cell().Border(1).Padding(5).Text("Employee");
                                header.Cell().Border(1).Padding(5).Text("Call Status");
                                header.Cell().Border(1).Padding(5).Text("Lead Status");
                                header.Cell().Border(1).Padding(5).Text("Conversation");
                            });

                            foreach (var item in history)
                            {
                                table.Cell().Border(1).Padding(5)
                                    .Text(item.CallDate.ToString("dd-MM-yyyy"));

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.CustomerName);

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.EmployeeName);

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.CallStatus);

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.LeadStatus);

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.Conversation ?? "");
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generated On : {DateTime.Now:dd-MM-yyyy hh:mm tt}");
                });

            }).GeneratePdf();
        }
        public byte[] GenerateEmployeePerformancePdf(List<EmployeePerformanceViewModel> employees)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().Text("CRM MANAGEMENT SYSTEM")
                        .FontSize(20).Bold();

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Employee Performance Report")
                            .FontSize(16).Bold();

                        column.Item().PaddingVertical(15);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5).Text("Employee");
                                header.Cell().Border(1).Padding(5).Text("Calls");
                                header.Cell().Border(1).Padding(5).Text("Connected");
                                header.Cell().Border(1).Padding(5).Text("Callback");
                                header.Cell().Border(1).Padding(5).Text("Converted");
                                header.Cell().Border(1).Padding(5).Text("Rate");
                            });

                            foreach (var item in employees)
                            {
                                table.Cell().Border(1).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(1).Padding(5).Text(item.TotalCalls.ToString());
                                table.Cell().Border(1).Padding(5).Text(item.ConnectedCalls.ToString());
                                table.Cell().Border(1).Padding(5).Text(item.CallbackCalls.ToString());
                                table.Cell().Border(1).Padding(5).Text(item.ConvertedCustomers.ToString());
                                table.Cell().Border(1).Padding(5).Text($"{item.ConversionRate}%");
                            }
                        });
                    });

                    page.Footer().AlignCenter()
                        .Text($"Generated : {DateTime.Now:dd-MM-yyyy hh:mm tt}");
                });

            }).GeneratePdf();
        }
        public byte[] GenerateProductSummaryPdf(List<ProductSummaryViewModel> products)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().Text("CRM MANAGEMENT SYSTEM")
                        .FontSize(20).Bold();

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Product Summary Report")
                            .FontSize(16).Bold();

                        column.Item().PaddingVertical(15);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5).Text("Product");
                                header.Cell().Border(1).Padding(5).Text("Total");
                                header.Cell().Border(1).Padding(5).Text("Interested");
                                header.Cell().Border(1).Padding(5).Text("Converted");
                            });

                            foreach (var item in products)
                            {
                                table.Cell().Border(1).Padding(5).Text(item.ProductName);
                                table.Cell().Border(1).Padding(5).Text(item.TotalLeads.ToString());
                                table.Cell().Border(1).Padding(5).Text(item.InterestedLeads.ToString());
                                table.Cell().Border(1).Padding(5).Text(item.ConvertedLeads.ToString());
                            }
                        });
                    });

                    page.Footer().AlignCenter()
                        .Text($"Generated : {DateTime.Now:dd-MM-yyyy hh:mm tt}");
                });

            }).GeneratePdf();
        }
        public byte[] GeneratePendingFollowUpPdf(List<PendingFollowUpViewModel> followUps)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().Text("CRM MANAGEMENT SYSTEM")
                        .FontSize(20).Bold();

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Pending Follow-Up Report")
                            .FontSize(16).Bold();

                        column.Item().PaddingVertical(15);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5).Text("Date");
                                header.Cell().Border(1).Padding(5).Text("Customer");
                                header.Cell().Border(1).Padding(5).Text("Employee");
                                header.Cell().Border(1).Padding(5).Text("Product");
                                header.Cell().Border(1).Padding(5).Text("Status");
                            });

                            foreach (var item in followUps)
                            {
                                table.Cell().Border(1).Padding(5).Text(item.FollowUpDate.ToString("dd-MM-yyyy"));
                                table.Cell().Border(1).Padding(5).Text(item.CustomerName);
                                table.Cell().Border(1).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(1).Padding(5).Text(item.ProductName);
                                table.Cell().Border(1).Padding(5).Text(item.LeadStatus);
                            }
                        });
                    });

                    page.Footer().AlignCenter()
                        .Text($"Generated : {DateTime.Now:dd-MM-yyyy hh:mm tt}");
                });

            }).GeneratePdf();
        }

    }
    }

