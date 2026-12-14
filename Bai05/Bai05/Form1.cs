using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MimeKit;

namespace Bai05
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = "Data Source=HomNayAnGi.db;Version=3;";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoDatabase();
            TaiDanhSachMonAn();
        }
        private void KhoiTaoDatabase()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS MonAn (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                TenMon TEXT NOT NULL,
                                HinhAnh TEXT NOT NULL,
                                NguoiDongGop TEXT NOT NULL
                               );";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void TaiDanhSachMonAn()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Id AS [ID], TenMon AS [Tên món ăn], HinhAnh AS [Hình ảnh], NguoiDongGop AS [Người đóng góp] FROM MonAn";
                using (var adapter = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMonAn.DataSource = dt;
                }
            }
        }

        private HashSet<string> LayDanhSachTenMonDaCo(SQLiteConnection conn)
        {
            var danhSach = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT TenMon FROM MonAn";
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    danhSach.Add(reader.GetString(0).Trim().Normalize(NormalizationForm.FormC));
                }
            }
            return danhSach;
        }

        private List<Tuple<string, string>> TrichXuatMonAnTuEmail(MimeMessage message)
        {
            var ketQua = new List<Tuple<string, string>>();
            var danhSachNoiDung = new List<string>();

            if (!string.IsNullOrWhiteSpace(message.TextBody))
            {
                danhSachNoiDung.Add(message.TextBody);
            }

            if (!string.IsNullOrWhiteSpace(message.HtmlBody))
            {
                string html = Regex.Replace(message.HtmlBody, @"<(br|p|div|li|tr|h[1-6])\b[^>]*>", "\n", RegexOptions.IgnoreCase);
                html = Regex.Replace(html, @"</(p|div|li|tr|h[1-6])>", "\n", RegexOptions.IgnoreCase);
                html = Regex.Replace(html, "<.*?>", string.Empty);
                html = WebUtility.HtmlDecode(html).Replace('\u00A0', ' ');
                if (!string.IsNullOrWhiteSpace(html))
                {
                    danhSachNoiDung.Add(html);
                }
            }

            foreach (string noiDung in danhSachNoiDung)
            {
                string[] lines = noiDung.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < lines.Length; i++)
                {
                    string cleanLine = lines[i].Replace("\u200B", string.Empty).Replace("\uFEFF", string.Empty).Trim();
                    int sepIndex = cleanLine.IndexOfAny(new[] { ';', '；' });
                    if (sepIndex > 0)
                    {
                        string tenMon = cleanLine.Substring(0, sepIndex).Trim().Normalize(NormalizationForm.FormC);
                        string hinhAnh = cleanLine.Substring(sepIndex + 1).Trim();

                        if (string.IsNullOrEmpty(hinhAnh) && i + 1 < lines.Length)
                        {
                            string nextLine = lines[i + 1].Replace("\u200B", string.Empty).Replace("\uFEFF", string.Empty).Trim();
                            if (nextLine.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                                nextLine.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                            {
                                hinhAnh = nextLine;
                                i++;
                            }
                        }

                        if (!string.IsNullOrEmpty(tenMon) && !string.IsNullOrEmpty(hinhAnh))
                        {
                            ketQua.Add(Tuple.Create(tenMon, hinhAnh));
                        }
                    }
                }

                if (ketQua.Count > 0)
                {
                    break;
                }
            }

            return ketQua;
        }

        private async void btnTaiDongGop_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và App Password!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTaiDongGop.Enabled = false;
            int soMonMoi = 0;
            int soMonTrung = 0;
            string noiDungThuMau = string.Empty;

            try
            {
                using (var client = new ImapClient())
                {
                    await client.ConnectAsync("imap.gmail.com", 993, true);
                    await client.AuthenticateAsync(email, password);

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadWrite);

                    if (inbox.Count > 0)
                    {
                        int startIndex = Math.Max(0, inbox.Count - 50);
                        var summaries = await inbox.FetchAsync(startIndex, -1, MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope | MessageSummaryItems.Flags);

                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var monDaCo = LayDanhSachTenMonDaCo(conn);

                            foreach (var summary in summaries)
                            {
                                string subject = (summary.Envelope?.Subject ?? string.Empty).Trim().Normalize(NormalizationForm.FormC);
                                if (!subject.Equals("Đóng góp món ăn", StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }

                                var message = await inbox.GetMessageAsync(summary.UniqueId);
                                if (string.IsNullOrEmpty(noiDungThuMau))
                                {
                                    noiDungThuMau = message.TextBody ?? message.HtmlBody ?? "(Rỗng)";
                                }

                                string nguoiDongGop = "Người ẩn danh";
                                var senderMailbox = message.From.Mailboxes.FirstOrDefault();
                                if (senderMailbox != null && !string.IsNullOrWhiteSpace(senderMailbox.Name))
                                {
                                    nguoiDongGop = senderMailbox.Name.Trim();
                                }

                                var danhSachMon = TrichXuatMonAnTuEmail(message);

                                foreach (var mon in danhSachMon)
                                {
                                    if (monDaCo.Contains(mon.Item1))
                                    {
                                        soMonTrung++;
                                        continue;
                                    }

                                    string insertSql = "INSERT INTO MonAn (TenMon, HinhAnh, NguoiDongGop) VALUES (@TenMon, @HinhAnh, @NguoiDongGop)";
                                    using (var cmd = new SQLiteCommand(insertSql, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@TenMon", mon.Item1);
                                        cmd.Parameters.AddWithValue("@HinhAnh", mon.Item2);
                                        cmd.Parameters.AddWithValue("@NguoiDongGop", nguoiDongGop);
                                        cmd.ExecuteNonQuery();
                                    }

                                    monDaCo.Add(mon.Item1);
                                    soMonMoi++;
                                }

                                if (summary.Flags.HasValue && !summary.Flags.Value.HasFlag(MessageFlags.Seen))
                                {
                                    await inbox.AddFlagsAsync(summary.UniqueId, MessageFlags.Seen, true);
                                }
                            }
                        }
                    }

                    await client.DisconnectAsync(true);
                }

                TaiDanhSachMonAn();

                if (soMonMoi > 0)
                {
                    MessageBox.Show("Đã tải xong! Thêm mới " + soMonMoi + " món ăn vào cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (soMonTrung > 0)
                {
                    MessageBox.Show("Tất cả món ăn trong email (" + soMonTrung + " món) đã tồn tại trong cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy món ăn hợp lệ. Nội dung email đọc được:\n" + noiDungThuMau, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải đóng góp từ email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTaiDongGop.Enabled = true;
            }
        }

        private async void btnRandom_Click(object sender, EventArgs e)
        {
            var danhSachMon = new List<Tuple<string, string, string>>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT TenMon, HinhAnh, NguoiDongGop FROM MonAn";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSachMon.Add(Tuple.Create(
                            reader.GetString(0),
                            reader.GetString(1),
                            reader.GetString(2)
                        ));
                    }
                }
            }

            if (danhSachMon.Count == 0)
            {
                MessageBox.Show("Chưa có món ăn nào trong cơ sở dữ liệu. Hãy tải đóng góp từ Email trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Random rnd = new Random();
            var monDuocChon = danhSachMon[rnd.Next(danhSachMon.Count)];

            lblTenMon.Text = "Tên món ăn: " + monDuocChon.Item1;
            lblNguoiDongGop.Text = "Người đóng góp: " + monDuocChon.Item3;

            await HienThiHinhAnhAsync(monDuocChon.Item2);
        }

        private async Task HienThiHinhAnhAsync(string duongDanHoacUrl)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                if (picMonAn.Image != null)
                {
                    picMonAn.Image.Dispose();
                    picMonAn.Image = null;
                }

                if (File.Exists(duongDanHoacUrl))
                {
                    using (var tempImg = Image.FromFile(duongDanHoacUrl))
                    {
                        picMonAn.Image = new Bitmap(tempImg);
                    }
                }
                else
                {
                    using (var webClient = new WebClient())
                    {
                        webClient.Headers.Add("User-Agent", "Mozilla/5.0");
                        byte[] imageBytes = await webClient.DownloadDataTaskAsync(new Uri(duongDanHoacUrl));
                        using (var ms = new MemoryStream(imageBytes))
                        using (var tempImg = Image.FromStream(ms))
                        {
                            picMonAn.Image = new Bitmap(tempImg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                picMonAn.Image = null;
                MessageBox.Show("Không tải được hình ảnh món ăn: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
