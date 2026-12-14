using Bai04.Models;
using Bai04.Services;

namespace Bai04.Forms
{
    public partial class TicketBookingForm : Form
    {
        private static readonly HttpClient PosterHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        private readonly MovieRepository _movieRepository = new();
        private readonly TicketEmailService _ticketEmailService = new();
        private readonly HashSet<string> _bookedSeatKeys = new(StringComparer.OrdinalIgnoreCase);
        private List<Movie> _movies = new();

        public TicketBookingForm()
        {
            InitializeComponent();
        }

        private void TicketBookingForm_Load(object sender, EventArgs e)
        {
            LoadMoviesIntoUi();
        }

        private void btnReloadMovies_Click(object sender, EventArgs e)
        {
            _bookedSeatKeys.Clear();
            LoadMoviesIntoUi();
            rtbStatistics.Clear();
            prgExport.Value = 0;
        }

        private async void cmbMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedItem is not Movie selectedMovie)
            {
                return;
            }

            lblBasePriceValue.Text = $"{selectedMovie.BasePrice:N0} VNĐ";
            txtPosterPath.Text = selectedMovie.PosterPath;

            cmbRoom.DataSource = null;
            cmbRoom.DataSource = selectedMovie.Rooms.ToList();

            await LoadPosterPreviewAsync(selectedMovie.PosterPath);
        }

        private void cmbRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAvailableSeats();
            UpdateSelectionSummary();
        }

        private void clbSeats_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(UpdateSelectionSummary));
        }

        private async void btnChoosePoster_Click(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedItem is not Movie selectedMovie)
            {
                MessageBox.Show("Vui lòng chọn phim trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Chọn ảnh Poster phim",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            selectedMovie.PosterPath = dialog.FileName;
            txtPosterPath.Text = dialog.FileName;
            _movieRepository.SaveMovies(_movies);
            await LoadPosterPreviewAsync(selectedMovie.PosterPath);
        }

        private async void txtPosterPath_Leave(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedItem is not Movie selectedMovie)
            {
                return;
            }

            string newPath = txtPosterPath.Text.Trim();
            if (string.Equals(selectedMovie.PosterPath, newPath, StringComparison.Ordinal))
            {
                return;
            }

            selectedMovie.PosterPath = newPath;
            _movieRepository.SaveMovies(_movies);
            await LoadPosterPreviewAsync(selectedMovie.PosterPath);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtAppPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnBookAndSend_Click(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedItem is not Movie movie || cmbRoom.SelectedItem is not int room)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> selectedSeats = GetSelectedSeats();
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế ngồi.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }

            string customerEmail = txtCustomerEmail.Text.Trim();
            if (!SmtpSettings.IsValidEmail(customerEmail))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Email khách hàng hợp lệ.", "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerEmail.Focus();
                return;
            }

            SmtpSettings smtpSettings = ReadSmtpSettings();
            string? smtpError = smtpSettings.Validate();
            if (smtpError != null)
            {
                MessageBox.Show(smtpError, "Thiếu cấu hình SMTP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalPrice = TicketPricingService.CalculateTotal(movie, selectedSeats);
            var receipt = new BookingReceipt
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                MovieTitle = movie.Title,
                PosterPath = movie.PosterPath,
                RoomNumber = room,
                Seats = selectedSeats,
                TotalPrice = totalPrice,
                CinemaSlogan = smtpSettings.CinemaSlogan,
                BookedAt = DateTime.Now
            };

            SetBookingState(true);
            try
            {
                // Send exactly ONE confirmation email covering all booked seats.
                await _ticketEmailService.SendBookingConfirmationAsync(smtpSettings, receipt);

                CommitBooking(movie, room, selectedSeats, totalPrice);
                RefreshAvailableSeats();
                UpdateSelectionSummary();

                MessageBox.Show(
                    $"Đặt vé thành công và đã gửi 1 email xác nhận tới {receipt.CustomerEmail}!\n\n" +
                    $"Khách hàng: {receipt.CustomerName}\n" +
                    $"Phim: {receipt.MovieTitle} (Phòng {receipt.RoomNumber})\n" +
                    $"Ghế: {string.Join(", ", receipt.Seats)}\n" +
                    $"Tổng tiền: {receipt.TotalPrice:N0} VNĐ",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể gửi email xác nhận vé nên giao dịch chưa được xác nhận.\n\nChi tiết lỗi: {ex.Message}",
                    "Lỗi gửi Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBookingState(false);
            }
        }

        private async void btnExportStats_Click(object sender, EventArgs e)
        {
            if (_movies.Count == 0)
            {
                return;
            }

            List<Movie> rankedMovies = _movies.OrderByDescending(m => m.Revenue).ToList();
            prgExport.Minimum = 0;
            prgExport.Maximum = rankedMovies.Count;
            prgExport.Value = 0;
            rtbStatistics.Clear();

            string outputPath = Path.Combine(AppContext.BaseDirectory, "output5.txt");
            using (var writer = new StreamWriter(outputPath))
            {
                for (int i = 0; i < rankedMovies.Count; i++)
                {
                    Movie movie = rankedMovies[i];
                    string record =
                        $"Hạng {i + 1}: {movie.Title}{Environment.NewLine}" +
                        $"- Số lượng vé bán ra: {movie.SoldTickets}{Environment.NewLine}" +
                        $"- Số lượng vé tồn: {movie.RemainingTickets}{Environment.NewLine}" +
                        $"- Tỉ lệ vé bán ra: {movie.SellRate:F2}%{Environment.NewLine}" +
                        $"- Doanh thu: {movie.Revenue:N0} VNĐ{Environment.NewLine}" +
                        $"----------------------------------------";

                    await writer.WriteLineAsync(record);
                    rtbStatistics.AppendText(record + Environment.NewLine);

                    prgExport.Value = i + 1;
                    await Task.Delay(200);
                }
            }

            MessageBox.Show(
                $"Đã xuất báo cáo thống kê ra tệp:\n{outputPath}",
                "Xuất thống kê thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoadMoviesIntoUi()
        {
            _movies = _movieRepository.LoadMovies();
            cmbMovie.DataSource = null;
            cmbMovie.DataSource = _movies;
            cmbMovie.DisplayMember = nameof(Movie.Title);
        }

        private void RefreshAvailableSeats()
        {
            clbSeats.Items.Clear();

            if (cmbMovie.SelectedItem is not Movie movie || cmbRoom.SelectedItem is not int room)
            {
                return;
            }

            foreach (string seat in TicketPricingService.AllSeats)
            {
                string key = BuildSeatKey(movie.Title, room, seat);
                if (!_bookedSeatKeys.Contains(key))
                {
                    clbSeats.Items.Add(seat);
                }
            }
        }

        private void UpdateSelectionSummary()
        {
            List<string> seats = GetSelectedSeats();
            if (seats.Count == 0 || cmbMovie.SelectedItem is not Movie movie)
            {
                lblSelectedSeatsValue.Text = "(Chưa chọn ghế)";
                lblEstimatedTotalValue.Text = "0 VNĐ";
                return;
            }

            decimal total = TicketPricingService.CalculateTotal(movie, seats);
            lblSelectedSeatsValue.Text = string.Join(", ", seats);
            lblEstimatedTotalValue.Text = $"{total:N0} VNĐ";
        }

        private List<string> GetSelectedSeats()
        {
            var seats = new List<string>();
            foreach (object item in clbSeats.CheckedItems)
            {
                string? seat = item.ToString();
                if (!string.IsNullOrWhiteSpace(seat))
                {
                    seats.Add(seat);
                }
            }

            return seats;
        }

        private void CommitBooking(Movie movie, int room, List<string> selectedSeats, decimal totalPrice)
        {
            foreach (string seat in selectedSeats)
            {
                _bookedSeatKeys.Add(BuildSeatKey(movie.Title, room, seat));
            }

            movie.SoldTickets += selectedSeats.Count;
            movie.Revenue += totalPrice;
            _movieRepository.SaveMovies(_movies);
        }

        private SmtpSettings ReadSmtpSettings()
        {
            return new SmtpSettings
            {
                Host = txtSmtpHost.Text.Trim(),
                Port = (int)nudSmtpPort.Value,
                UseSsl = chkSmtpSsl.Checked,
                SenderEmail = txtSenderEmail.Text.Trim(),
                SenderName = "UIT Cinema",
                AppPassword = txtAppPassword.Text,
                CinemaSlogan = txtSlogan.Text.Trim()
            };
        }

        private async Task LoadPosterPreviewAsync(string posterPath)
        {
            Image? oldImage = picPoster.Image;
            picPoster.Image = null;
            oldImage?.Dispose();

            if (string.IsNullOrWhiteSpace(posterPath))
            {
                return;
            }

            try
            {
                byte[]? bytes = null;
                if (File.Exists(posterPath))
                {
                    bytes = await File.ReadAllBytesAsync(posterPath);
                }
                else if (Uri.TryCreate(posterPath, UriKind.Absolute, out Uri? uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    bytes = await PosterHttpClient.GetByteArrayAsync(uri);
                }

                if (bytes != null)
                {
                    using var stream = new MemoryStream(bytes);
                    using var tempImage = Image.FromStream(stream);
                    picPoster.Image = new Bitmap(tempImage);
                }
            }
            catch
            {
                // Ignore invalid or unreachable preview image without crashing UI.
            }
        }

        private void SetBookingState(bool isBusy)
        {
            btnBookAndSend.Enabled = !isBusy;
            btnBookAndSend.Text = isBusy ? "Đang gửi email xác nhận..." : "ĐẶT VÉ && GỬI EMAIL XÁC NHẬN";
            cmbMovie.Enabled = !isBusy;
            cmbRoom.Enabled = !isBusy;
            clbSeats.Enabled = !isBusy;
            txtCustomerName.Enabled = !isBusy;
            txtCustomerEmail.Enabled = !isBusy;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
        }

        private static string BuildSeatKey(string movieTitle, int room, string seat)
        {
            return $"{movieTitle}|{room}|{seat}";
        }
    }
}
