using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QLDongHo.GUI
{
    public static class UIHelper
    {
        public static readonly Color PrimaryColor = Color.FromArgb(20, 108, 108);
        public static readonly Color PrimaryDark = Color.FromArgb(14, 78, 78);
        public static readonly Color AccentColor = Color.FromArgb(217, 119, 6);
        public static readonly Color DangerColor = Color.FromArgb(185, 28, 28);
        public static readonly Color SuccessColor = Color.FromArgb(21, 128, 61);
        public static readonly Color SoftBgColor = Color.FromArgb(245, 248, 250);
        public static readonly Color CardBgColor = Color.White;
        public static readonly Color LabelBlue = Color.FromArgb(25, 65, 165);

        public static readonly Font TitleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font RegularFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static void StyleForm(Form form, string title)
        {
            form.Text = title;
            form.Font = RegularFont;
            form.BackColor = SoftBgColor;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Image LoadMenuIcon(string fileName)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
                if (!File.Exists(path)) return null;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    return Image.FromStream(fs);
            }
            catch
            {
                return null;
            }
        }

        public static void StyleActionButton(Button btn, Color bgColor, Color foreColor)
        {
            btn.BackColor = bgColor;
            btn.ForeColor = foreColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ControlPaint.Dark(bgColor, 0.1f);
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleCrudButton(Button btn, string kind)
        {
            switch (kind)
            {
                case "add":
                    StyleActionButton(btn, Color.FromArgb(22, 163, 74), Color.White);
                    break;
                case "edit":
                    StyleActionButton(btn, Color.FromArgb(37, 99, 235), Color.White);
                    break;
                case "delete":
                    StyleActionButton(btn, Color.FromArgb(220, 38, 38), Color.White);
                    break;
                case "refresh":
                    StyleActionButton(btn, Color.FromArgb(254, 249, 195), Color.FromArgb(30, 58, 138));
                    break;
                case "exit":
                    StyleActionButton(btn, Color.FromArgb(100, 116, 139), Color.White);
                    break;
                default:
                    StyleActionButton(btn, PrimaryColor, Color.White);
                    break;
            }
        }

        public static void StyleDataGrid(DataGridView gv)
        {
            gv.BackgroundColor = Color.White;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.AllowUserToAddRows = false;
            gv.AllowUserToDeleteRows = false;
            gv.ReadOnly = true;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
            gv.RowHeadersVisible = false;
            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            gv.EnableHeadersVisualStyles = false;
            gv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            gv.ColumnHeadersHeight = 34;
            gv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gv.DefaultCellStyle.Font = RegularFont;
            gv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 235, 235);
            gv.DefaultCellStyle.SelectionForeColor = Color.Black;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            gv.RowTemplate.Height = 28;
        }

        public static void FormatMoneyColumn(DataGridView gv, string columnName)
        {
            if (gv.Columns.Contains(columnName))
            {
                gv.Columns[columnName].DefaultCellStyle.Format = "N0";
                gv.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        public static void FormatDateColumn(DataGridView gv, string columnName, string format = "dd/MM/yyyy")
        {
            if (gv.Columns.Contains(columnName))
            {
                gv.Columns[columnName].DefaultCellStyle.Format = format;
            }
        }

        public static void RenameColumn(DataGridView gv, string columnName, string headerText, bool visible = true)
        {
            if (gv.Columns.Contains(columnName))
            {
                gv.Columns[columnName].HeaderText = headerText;
                gv.Columns[columnName].Visible = visible;
            }
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ExportDataTableToCsv(DataTable dt, string defaultFileName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (Excel UTF-8)|*.csv";
                sfd.FileName = defaultFileName;
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(EscapeCsv(dt.Columns[i].ColumnName));
                }
                sb.AppendLine();

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(",");
                        object val = row[i];
                        string text = val == null || val == DBNull.Value ? "" : val.ToString();
                        sb.Append(EscapeCsv(text));
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                ShowInfo("Đã kết xuất báo cáo CSV thành công:\n" + sfd.FileName);
            }
        }

        private static string EscapeCsv(string input)
        {
            if (input.Contains(",") || input.Contains("\"") || input.Contains("\n") || input.Contains("\r"))
                return "\"" + input.Replace("\"", "\"\"") + "\"";
            return input;
        }

        public static void OpenHtmlPrintPreview(string htmlContent, string fileNamePrefix)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "QLDongHo_Reports");
            Directory.CreateDirectory(tempDir);
            string filePath = Path.Combine(tempDir, fileNamePrefix + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".html");
            File.WriteAllText(filePath, htmlContent, new UTF8Encoding(true));
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }
    }
}
