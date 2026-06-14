using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace QLHangTonKho.Helpers
{
    public static class ExcelHelper
    {
        public static void ExportToExcel(IEnumerable data, string filePath, string sheetName = "HangHoa", string title = "DANH SÁCH HÀNG HÓA")
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add(sheetName);

                    // Tiêu đề
                    worksheet.Cells[1, 1].Value = title;
                    worksheet.Cells[1, 1, 1, 9].Merge = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 16;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Ngày xuất
                    worksheet.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    worksheet.Cells[2, 1, 2, 9].Merge = true;
                    worksheet.Cells[2, 1].Style.Font.Size = 11;
                    worksheet.Cells[2, 1].Style.Font.Italic = true;
                    worksheet.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    // Lấy properties
                    var props = new List<System.Reflection.PropertyInfo>();
                    var enumerator = data.GetEnumerator();
                    if (enumerator.MoveNext() && enumerator.Current != null)
                    {
                        props = enumerator.Current.GetType().GetProperties()
                            .Where(p => p.Name != "TrangThai" && p.Name != "Error")
                            .ToList();
                    }

                    if (props.Count == 0) return;

                    // Header
                    int headerRow = 3;
                    for (int i = 0; i < props.Count; i++)
                    {
                        string headerName = props[i].Name;
                        if (headerName == "MaHang") headerName = "Mã hàng";
                        else if (headerName == "TenHang") headerName = "Tên hàng";
                        else if (headerName == "TenLoai") headerName = "Loại hàng";
                        else if (headerName == "TenDVT") headerName = "Đơn vị tính";
                        else if (headerName == "GiaNhap") headerName = "Giá nhập (₫)";
                        else if (headerName == "GiaBan") headerName = "Giá bán (₫)";
                        else if (headerName == "SoLuongTon") headerName = "Tồn kho";
                        else if (headerName == "MucToiThieu") headerName = "Mức tối thiểu";
                        else if (headerName == "TrangThaiTon") headerName = "Trạng thái";

                        worksheet.Cells[headerRow, i + 1].Value = headerName;
                        worksheet.Cells[headerRow, i + 1].Style.Font.Bold = true;
                    }

                    // Data
                    int dataRow = headerRow + 1;
                    int rowIndex = 0;

                    foreach (var item in data)
                    {
                        for (int col = 0; col < props.Count; col++)
                        {
                            var value = props[col].GetValue(item);
                            var cell = worksheet.Cells[dataRow + rowIndex, col + 1];

                            if (value is decimal dec)
                            {
                                cell.Value = dec;
                                cell.Style.Numberformat.Format = "#,##0";
                            }
                            else
                            {
                                cell.Value = value?.ToString();
                            }
                        }
                        rowIndex++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    worksheet.Column(2).Width = 35;

                    package.SaveAs(new FileInfo(filePath));

                    MessageBox.Show($"✅ Xuất Excel thành công!\n📁 {filePath}\n\n📊 Đã xuất {rowIndex} dòng.",
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}