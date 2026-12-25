using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace cinema
{
    public partial class MainForm : Form
    {
        private string userRole;

        private string currentMovie = "Интерстеллар";
        private decimal currentPrice = 450m;

        private List<SeatInfo> seats = new List<SeatInfo>();
        private List<SeatInfo> selectedSeats = new List<SeatInfo>();

        private List<SessionInfo> sessions = new List<SessionInfo>();
        private List<PaidTicket> paidTickets = new List<PaidTicket>();

        private HashSet<string> occupiedSeats = new HashSet<string>();

        private string lastReceipt = "";

        private int totalSoldCount = 0;
        private int returnedTicketsCount = 0;

        private decimal totalRevenue = 0;
        private decimal totalRefundAmount = 0;

        private bool changingSession = false;

        // Вспомогательные модули этапов 5–7.
        private AnimationManager animationManager;
        private DocumentViewer documentViewer;
        private AudioNotifier audioNotifier;

        // Информация о месте
        private class SeatInfo
        {
            public int Row;
            public int Number;

            public bool IsOccupied;
            public bool IsSelected;

            public Button SeatButton;

            public string Movie;
            public string Session;
            public decimal Price;
        }

        // Информация о сеансе
        private class SessionInfo
        {
            public string Movie;
            public string Time;
            public decimal Price;
        }

        // Информация о проданном билете
        private class PaidTicket
        {
            public string Movie;
            public string Session;

            public int Row;
            public int Number;

            public decimal Price;
            public DateTime PurchaseDate;
        }

        public MainForm() : this("Зритель")
        {
        }

        public MainForm(string role)
        {
            InitializeComponent();

            userRole = role;
            audioNotifier = new AudioNotifier();

            ConfigureTables();
            LoadSchedule();
            LoadInitialOccupiedSeats();

            ConnectEvents();
            ConfigureAccess();
            ConfigureSeatAnimation();
            ConfigureDocumentViewer();

            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            Shown += MainForm_Shown;

            SelectMovie(0, false);

            lblStatus.Text = "Вход выполнен. Роль: " + userRole;
        }

        // ==========================================
        // НАСТРОЙКА ТАБЛИЦ
        // ==========================================

        private void ConfigureTables()
        {
            dgvTickets.Columns.Clear();

            dgvTickets.Columns.Add("Movie", "Фильм");
            dgvTickets.Columns.Add("Seat", "Место");
            dgvTickets.Columns.Add("Session", "Сеанс");
            dgvTickets.Columns.Add("Price", "Цена");

            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AllowUserToDeleteRows = false;
            dgvTickets.ReadOnly = true;
            dgvTickets.MultiSelect = false;
            dgvTickets.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.RowHeadersVisible = false;

            dgvSchedule.Columns.Clear();

            dgvSchedule.Columns.Add("Film", "Фильм");
            dgvSchedule.Columns.Add("Time", "Время");
            dgvSchedule.Columns.Add("Price", "Цена");

            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        // ==========================================
        // РАСПИСАНИЕ
        // ==========================================

        private void LoadSchedule()
        {
            sessions.Clear();

            sessions.Add(new SessionInfo
            {
                Movie = "Интерстеллар",
                Time = "12:00",
                Price = 450m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Интерстеллар",
                Time = "18:30",
                Price = 450m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Дюна: Часть вторая",
                Time = "15:30",
                Price = 500m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Дюна: Часть вторая",
                Time = "20:00",
                Price = 500m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Начало",
                Time = "12:00",
                Price = 400m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Начало",
                Time = "18:30",
                Price = 400m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Гарри Поттер",
                Time = "15:30",
                Price = 400m
            });

            sessions.Add(new SessionInfo
            {
                Movie = "Гарри Поттер",
                Time = "20:00",
                Price = 400m
            });

            UpdateScheduleTable();
        }

        private void UpdateScheduleTable()
        {
            dgvSchedule.Rows.Clear();

            foreach (SessionInfo session in sessions)
            {
                dgvSchedule.Rows.Add(
                    session.Movie,
                    session.Time,
                    session.Price.ToString("0") + " ₽");
            }
        }

        // ==========================================
        // ИСХОДНО ЗАНЯТЫЕ МЕСТА
        // ==========================================

        private string GetSeatKey(
            string movie, string session, int row, int number)
        {
            return movie + "|" + session + "|" + row + "|" + number;
        }

        private void LoadInitialOccupiedSeats()
        {
            occupiedSeats.Add(GetSeatKey(
                "Интерстеллар", "12:00", 1, 3));

            occupiedSeats.Add(GetSeatKey(
                "Интерстеллар", "12:00", 1, 4));

            occupiedSeats.Add(GetSeatKey(
                "Интерстеллар", "12:00", 2, 6));

            occupiedSeats.Add(GetSeatKey(
                "Интерстеллар", "12:00", 4, 2));

            occupiedSeats.Add(GetSeatKey(
                "Интерстеллар", "12:00", 4, 7));
        }

        // ==========================================
        // ПОДКЛЮЧЕНИЕ СОБЫТИЙ
        // ==========================================
        private void ConnectEvents()
        {
            // Выбор фильма кнопками
            btnMovie1.Click += btnMovie1_Click;
            btnMovie2.Click += btnMovie2_Click;
            btnMovie3.Click += btnMovie3_Click;
            btnMovie4.Click += btnMovie4_Click;

            // Выбор фильма нажатием на изображение
            picMovie1.Click += btnMovie1_Click;
            picMovie2.Click += btnMovie2_Click;
            picMovie3.Click += btnMovie3_Click;
            picMovie4.Click += btnMovie4_Click;

            // Работа с заказом
            btnRemove.Click += btnRemove_Click;
            btnPay.Click += btnPay_Click;
            btnCancel.Click += btnCancel_Click;
            btnReturn.Click += btnReturn_Click;
            btnPrint.Click += btnPrint_Click;

            // Поиск и выбор сеанса
            txtSearchMovie.TextChanged += txtSearchMovie_TextChanged;
            cmbSession.SelectedIndexChanged += cmbSession_SelectedIndexChanged;

            // Управление расписанием
            btnAddSession.Click += btnAddSession_Click;
            btnSwitchUser.Click += btnSwitchUser_Click;
            btnReport.Click += btnReport_Click;
            dgvSchedule.CellDoubleClick += dgvSchedule_CellDoubleClick;

            // Управление с клавиатуры
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        // ==========================================
        // ПРАВА ПОЛЬЗОВАТЕЛЕЙ
        // =========================================
        private void ConfigureAccess()
        {
            bool isViewer = userRole == "Зритель";
            bool isCashier = userRole == "Кассир";
            bool isAdmin = userRole == "Администратор";

            // Объединённая вкладка «Управление и справка» доступна всем ролям.
            tabManagement.Enabled = true;

            // Кнопки управления доступны только администратору.
            btnAddSession.Visible = isAdmin;
            btnReport.Visible = isAdmin;

            // Сменить пользователя может любая роль.
            btnSwitchUser.Visible = true;

            // Возврат и печать доступны кассиру.
            btnReturn.Visible = isCashier;
            btnPrint.Visible = isCashier;

            if (isViewer)
                this.Text = "Синема-Холл — Зритель";
            else if (isCashier)
                this.Text = "Синема-Холл — Кассир";
            else
                this.Text = "Синема-Холл — Администратор";
        }


        // Возврат к форме авторизации без закрытия и пересоздания MainForm.
        // Заказ, расписание и список продаж остаются в текущем экземпляре.
        private void btnSwitchUser_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (LoginForm loginForm = new LoginForm(this))
            {
                loginForm.StartPosition = FormStartPosition.CenterScreen;
                loginForm.ShowDialog();
            }

            // Если пользователь закрыл окно авторизации крестиком,
            // возвращаем прежнюю главную форму с прежними данными.
            if (!this.IsDisposed)
            {
                this.Show();
                this.Activate();
            }
        }

        // ==========================================
        // ЭТАП 5. МОДУЛЬ АНИМАЦИИ
        // ==========================================

        private void ConfigureSeatAnimation()
        {
            // Размещаем PictureBox с анимацией в нижней части схемы кинозала.
            pnlHall.Controls.Add(picHint);

            picHint.Location = new Point(20, 505);
            picHint.Size = new Size(385, 54);
            picHint.SizeMode = PictureBoxSizeMode.StretchImage;
            picHint.BorderStyle = BorderStyle.FixedSingle;
            picHint.Visible = false;
            picHint.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            animationManager = new AnimationManager(
                tmrAnimation,
                picHint,
                AnimateSeatRow,
                FinishSeatAnimation);

            FormClosed += MainForm_FormClosed;
        }

        // ==========================================
        // ЭТАП 6. МОДУЛЬ ТЕКСТОВЫХ ДОКУМЕНТОВ
        // ==========================================

        private void ConfigureDocumentViewer()
        {
            documentViewer = new DocumentViewer(rtbDoc);

            rtbDoc.Location = new Point(20, 140);
            rtbDoc.Size = new Size(1100, 490);
            rtbDoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;
            rtbDoc.ReadOnly = true;
            rtbDoc.Visible = true;
            rtbDoc.BorderStyle = BorderStyle.FixedSingle;
            rtbDoc.ScrollBars = RichTextBoxScrollBars.Vertical;

            Button btnInstruction = CreateDocumentButton(
                "btnOpenInstruction", "Инструкция", 20, 185);
            btnInstruction.Click += delegate
            {
                documentViewer.OpenInstruction();
            };

            Button btnDescriptions = CreateDocumentButton(
                "btnOpenMovieDescriptions", "Описания фильмов", 215, 205);
            btnDescriptions.Click += delegate
            {
                documentViewer.OpenMovieDescriptions();
            };

            Button btnRules = CreateDocumentButton(
                "btnOpenReturnRules", "Правила возврата", 430, 190);
            btnRules.Click += delegate
            {
                documentViewer.OpenRules();
            };

            Button btnClose = CreateDocumentButton(
                "btnCloseHelp", "Закрыть справку", 630, 180);
            btnClose.Click += delegate
            {
                CloseDocumentPanel();
            };

            documentViewer.OpenInstruction();
        }

        private Button CreateDocumentButton(
            string name, string caption, int left, int width)
        {
            Button button = new Button();
            button.Name = name;
            button.Text = caption;
            button.Location = new Point(left, 20);
            button.Size = new Size(width, 38);
            button.Font = new Font("Monotype Corsiva", 14F, FontStyle.Italic);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(239, 211, 224);
            button.ForeColor = Color.FromArgb(0, 0, 0);
            button.Cursor = Cursors.Hand;
            tabManagement.Controls.Add(button);
            button.BringToFront();
            return button;
        }

        private void CloseDocumentPanel()
        {
            if (documentViewer != null)
                documentViewer.Close();

            tabMain.SelectedTab = tabSale;
        }

        // Приветственный сигнал при первом отображении главной формы.
        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (audioNotifier != null)
                audioNotifier.PlayWelcome();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если пользователь открыл вкладку справки вручную после её закрытия,
            // снова показываем инструкцию.
            if (tabMain.SelectedTab == tabManagement &&
                documentViewer != null && !rtbDoc.Visible)
            {
                documentViewer.OpenInstruction();
            }
        }

        // Запуск короткой анимации после создания схемы зала.
        private void StartSeatAnimation()
        {
            if (animationManager == null || seats.Count == 0)
                return;

            foreach (SeatInfo seat in seats)
                UpdateSeatAppearance(seat);

            animationManager.Start();
        }

        // Покадрово подсвечиваем свободные места одного ряда.
        private void AnimateSeatRow(int frameIndex)
        {
            int animatedRow = frameIndex + 1;

            foreach (SeatInfo seat in seats)
            {
                UpdateSeatAppearance(seat);

                if (seat.Row == animatedRow &&
                    !seat.IsOccupied &&
                    !seat.IsSelected)
                {
                    seat.SeatButton.BackColor = Color.FromArgb(214, 94, 146);
                    seat.SeatButton.ForeColor = Color.White;
                }
            }
        }

        // Возвращаем местам обычные цвета после завершения анимации.
        private void FinishSeatAnimation()
        {
            foreach (SeatInfo seat in seats)
                UpdateSeatAppearance(seat);

            picHint.BackColor = Color.White;
        }

        // Останавливаем анимацию, если пользователь начинает выбирать место.
        private void StopSeatAnimation()
        {
            if (animationManager == null)
                return;

            if (animationManager.IsRunning)
                animationManager.Stop();

            foreach (SeatInfo seat in seats)
                UpdateSeatAppearance(seat);

            picHint.BackColor = Color.White;
            picHint.Visible = false;
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (animationManager != null)
            {
                animationManager.Dispose();
                animationManager = null;
            }

            if (audioNotifier != null)
            {
                audioNotifier.Dispose();
                audioNotifier = null;
            }

            if (documentViewer != null)
                documentViewer.Close();
        }

        // ==========================================
        // ВЫБОР ФИЛЬМА
        // ==========================================

        private void SelectMovie(int index, bool askBeforeChange)
        {
            if (askBeforeChange && selectedSeats.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "При смене фильма выбранные билеты будут удалены из заказа. Продолжить?",
                    "Смена фильма",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                ClearOrder();
            }

            switch (index)
            {
                case 0:
                    currentMovie = "Интерстеллар";
                    currentPrice = 450m;
                    break;

                case 1:
                    currentMovie = "Дюна: Часть вторая";
                    currentPrice = 500m;
                    break;

                case 2:
                    currentMovie = "Начало";
                    currentPrice = 400m;
                    break;

                case 3:
                    currentMovie = "Гарри Поттер";
                    currentPrice = 400m;
                    break;

                default:
                    return;
            }

            Button[] movieButtons =
            {
                btnMovie1,
                btnMovie2,
                btnMovie3,
                btnMovie4
            };

            for (int i = 0; i < movieButtons.Length; i++)
            {
                movieButtons[i].BackColor =
                    Color.FromArgb(239, 211, 224);

                movieButtons[i].ForeColor =
                    Color.FromArgb(116, 55, 82);
            }

            movieButtons[index].BackColor =
                Color.FromArgb(174, 91, 128);

            movieButtons[index].ForeColor = Color.White;

            lblStatus.Text = "Выбран фильм: " + currentMovie;

            UpdateSessionList();
        }

        private void btnMovie1_Click(object sender, EventArgs e)
        {
            SelectMovie(0, true);
        }

        private void btnMovie2_Click(object sender, EventArgs e)
        {
            SelectMovie(1, true);
        }

        private void btnMovie3_Click(object sender, EventArgs e)
        {
            SelectMovie(2, true);
        }

        private void btnMovie4_Click(object sender, EventArgs e)
        {
            SelectMovie(3, true);
        }

        // ==========================================
        // СПИСОК СЕАНСОВ ДЛЯ ВЫБРАННОГО ФИЛЬМА
        // ==========================================

        private void UpdateSessionList()
        {
            changingSession = true;

            cmbSession.Items.Clear();

            foreach (SessionInfo session in sessions)
            {
                if (session.Movie == currentMovie)
                    cmbSession.Items.Add(session.Time);
            }

            if (cmbSession.Items.Count > 0)
            {
                cmbSession.SelectedIndex = 0;
            }

            changingSession = false;

            if (cmbSession.SelectedIndex >= 0)
            {
                UpdateCurrentPrice();
                CreateSeats();
            }
            else
            {
                flpSeats.Controls.Clear();
                seats.Clear();

                lblStatus.Text =
                    "Для выбранного фильма пока нет сеансов.";
            }
        }

        private void UpdateCurrentPrice()
        {
            foreach (SessionInfo session in sessions)
            {
                if (session.Movie == currentMovie &&
                    session.Time == cmbSession.Text)
                {
                    currentPrice = session.Price;
                    return;
                }
            }
        }

        // ==========================================
        // СОЗДАНИЕ МЕСТ В КИНОЗАЛЕ
        // ==========================================

        private void CreateSeats()
        {
            flpSeats.Controls.Clear();
            seats.Clear();

            if (cmbSession.SelectedIndex < 0)
                return;

            int rows = 5;
            int seatsInRow = 8;

            for (int row = 1; row <= rows; row++)
            {
                for (int number = 1; number <= seatsInRow; number++)
                {
                    SeatInfo info = new SeatInfo();

                    info.Row = row;
                    info.Number = number;

                    info.Movie = currentMovie;
                    info.Session = cmbSession.Text;
                    info.Price = currentPrice;

                    string key = GetSeatKey(
                        currentMovie,
                        cmbSession.Text,
                        row,
                        number);

                    info.IsOccupied = occupiedSeats.Contains(key);

                    Button seatButton = new Button();

                    seatButton.Size = new Size(35, 35);
                    seatButton.Margin = new Padding(4);
                    seatButton.Text = number.ToString();
                    seatButton.Font = new Font(
                        "Segoe UI", 9F, FontStyle.Bold);

                    seatButton.FlatStyle = FlatStyle.Flat;
                    seatButton.FlatAppearance.BorderSize = 0;
                    seatButton.Cursor = Cursors.Hand;

                    info.SeatButton = seatButton;

                    seatButton.Tag = info;
                    seatButton.Click += Seat_Click;

                    UpdateSeatAppearance(info);

                    seats.Add(info);
                    flpSeats.Controls.Add(seatButton);
                }
            }

            StartSeatAnimation();
        }

        // ==========================================
        // ЦВЕТА МЕСТ
        // ==========================================

        private void UpdateSeatAppearance(SeatInfo seat)
        {
            if (seat.IsOccupied)
            {
                seat.SeatButton.BackColor =
                    Color.FromArgb(190, 190, 190);

                seat.SeatButton.ForeColor =
                    Color.FromArgb(90, 90, 90);

                seat.SeatButton.Enabled = false;
            }
            else if (seat.IsSelected)
            {
                seat.SeatButton.BackColor =
                    Color.FromArgb(137, 61, 96);

                seat.SeatButton.ForeColor = Color.White;
                seat.SeatButton.Enabled = true;
            }
            else
            {
                seat.SeatButton.BackColor =
                    Color.FromArgb(226, 164, 190);

                seat.SeatButton.ForeColor =
                    Color.FromArgb(90, 45, 65);

                seat.SeatButton.Enabled = true;
            }
        }

        // ==========================================
        // ВЫБОР МЕСТА
        // ==========================================

        private void Seat_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            SeatInfo seat = button.Tag as SeatInfo;

            if (seat == null || seat.IsOccupied)
                return;

            StopSeatAnimation();

            if (seat.IsSelected)
            {
                seat.IsSelected = false;
                selectedSeats.Remove(seat);

                lblStatus.Text =
                    "Выбор места отменён: ряд " + seat.Row +
                    ", место " + seat.Number;
            }
            else
            {
                seat.IsSelected = true;

                selectedSeats.Add(seat);

                lblStatus.Text =
                    "Выбрано место: ряд " + seat.Row +
                    ", место " + seat.Number;
            }

            UpdateSeatAppearance(seat);
            UpdateOrder();
        }

        // ==========================================
        // ОБНОВЛЕНИЕ ЗАКАЗА
        // ==========================================

        private void UpdateOrder()
        {
            dgvTickets.Rows.Clear();

            decimal total = 0;

            foreach (SeatInfo seat in selectedSeats)
            {
                int rowIndex = dgvTickets.Rows.Add(
                    seat.Movie,
                    "Ряд " + seat.Row + ", место " + seat.Number,
                    seat.Session,
                    seat.Price.ToString("0") + " ₽");

                dgvTickets.Rows[rowIndex].Tag = seat;

                total += seat.Price;
            }

            lblTotal.Text =
                "Итого: " + total.ToString("0") + " ₽";
        }

        // ==========================================
        // УДАЛЕНИЕ БИЛЕТА ИЗ ЗАКАЗА
        // ==========================================

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Выберите билет, который нужно удалить.");

                return;
            }

            SeatInfo seat =
                dgvTickets.SelectedRows[0].Tag as SeatInfo;

            if (seat != null)
            {
                seat.IsSelected = false;

                selectedSeats.Remove(seat);

                UpdateSeatAppearance(seat);
                UpdateOrder();

                lblStatus.Text = "Билет удалён из заказа.";
            }
        }

        // ==========================================
        // ОЧИСТКА ЗАКАЗА
        // ==========================================

        private void ClearOrder()
        {
            foreach (SeatInfo seat in selectedSeats)
            {
                seat.IsSelected = false;

                UpdateSeatAppearance(seat);
            }

            selectedSeats.Clear();

            UpdateOrder();
        }

        // ==========================================
        // ОТМЕНА ЗАКАЗА
        // ==========================================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Заказ уже пуст.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите отменить весь заказ?",
                "Отмена заказа",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ClearOrder();

                lblStatus.Text = "Заказ отменён.";
            }
        }

        // ==========================================
        // ОПЛАТА БИЛЕТОВ
        // ==========================================

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                if (audioNotifier != null)
                    audioNotifier.PlayError();

                MessageBox.Show(
                    "Сначала выберите места в кинозале.",
                    "Пустой заказ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal total = 0;

            foreach (SeatInfo seat in selectedSeats)
                total += seat.Price;

            DialogResult result = MessageBox.Show(
                "Количество билетов: " + selectedSeats.Count +
                "\nСумма к оплате: " + total.ToString("0") + " ₽" +
                "\n\nПодтвердить оплату?",
                "Оплата билетов",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            lastReceipt = "СИНЕМА-ХОЛЛ\n";
            lastReceipt += "КАССОВЫЙ ЧЕК\n";
            lastReceipt += "Дата: " +
                DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\n";

            lastReceipt += "------------------------------\n";

            foreach (SeatInfo seat in selectedSeats)
            {
                lastReceipt += seat.Movie + "\n";
                lastReceipt += "Сеанс: " + seat.Session + "\n";

                lastReceipt +=
                    "Ряд: " + seat.Row +
                    ", место: " + seat.Number + "\n";

                lastReceipt +=
                    "Цена: " + seat.Price.ToString("0") + " ₽\n";

                lastReceipt += "------------------------------\n";

                PaidTicket ticket = new PaidTicket();

                ticket.Movie = seat.Movie;
                ticket.Session = seat.Session;

                ticket.Row = seat.Row;
                ticket.Number = seat.Number;

                ticket.Price = seat.Price;
                ticket.PurchaseDate = DateTime.Now;

                paidTickets.Add(ticket);

                string key = GetSeatKey(
                    seat.Movie,
                    seat.Session,
                    seat.Row,
                    seat.Number);

                occupiedSeats.Add(key);

                seat.IsOccupied = true;
                seat.IsSelected = false;

                UpdateSeatAppearance(seat);
            }

            totalSoldCount += selectedSeats.Count;
            totalRevenue += total;

            lastReceipt +=
                "ИТОГО: " + total.ToString("0") + " ₽\n";

            lastReceipt += "Спасибо за покупку!";

            selectedSeats.Clear();

            UpdateOrder();

            audioNotifier.PlaySuccess();

            MessageBox.Show(
                "Оплата успешно выполнена!\nПриятного просмотра!",
                "Синема-Холл",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            lblStatus.Text =
                "Оплата выполнена. Билеты оформлены.";
        }

        // ==========================================
        // СМЕНА СЕАНСА
        // ==========================================

        private void cmbSession_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (changingSession)
                return;

            if (selectedSeats.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "При смене сеанса выбранные билеты будут удалены из заказа. Продолжить?",
                    "Смена сеанса",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                ClearOrder();
            }

            UpdateCurrentPrice();
            CreateSeats();

            lblStatus.Text =
                "Выбран сеанс: " + cmbSession.Text;
        }

        // ==========================================
        // ПОИСК ФИЛЬМОВ
        // ==========================================

        private void txtSearchMovie_TextChanged(
            object sender, EventArgs e)
        {
            string search =
                txtSearchMovie.Text.Trim().ToLower();

            FilterMovie(
                picMovie1, lblMovie1, btnMovie1, search);

            FilterMovie(
                picMovie2, lblMovie2, btnMovie2, search);

            FilterMovie(
                picMovie3, lblMovie3, btnMovie3, search);

            FilterMovie(
                picMovie4, lblMovie4, btnMovie4, search);
        }

        private void FilterMovie(
            PictureBox picture,
            Label label,
            Button button,
            string search)
        {
            bool visible =
                label.Text.ToLower().Contains(search);

            picture.Visible = visible;
            label.Visible = visible;
            button.Visible = visible;
        }

        // ==========================================
        // ВОЗВРАТ БИЛЕТА
        // ==========================================

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (paidTickets.Count == 0)
            {
                if (audioNotifier != null)
                    audioNotifier.PlayError();

                MessageBox.Show(
                    "Проданных билетов пока нет.");

                return;
            }

            Form returnForm = new Form();

            returnForm.Text = "Возврат билета";
            returnForm.Size = new Size(500, 370);
            returnForm.StartPosition =
                FormStartPosition.CenterParent;

            ListBox list = new ListBox();

            list.Location = new Point(15, 15);
            list.Size = new Size(455, 245);

            foreach (PaidTicket ticket in paidTickets)
            {
                list.Items.Add(
                    ticket.Movie + " | " +
                    ticket.Session + " | Ряд " +
                    ticket.Row + ", место " +
                    ticket.Number + " | " +
                    ticket.Price.ToString("0") + " ₽");
            }

            Button returnButton = new Button();

            returnButton.Text = "Оформить возврат";
            returnButton.Location = new Point(15, 275);
            returnButton.Size = new Size(200, 35);

            returnButton.Click += (s, args) =>
            {
                if (list.SelectedIndex < 0)
                {
                    if (audioNotifier != null)
                        audioNotifier.PlayError();

                    MessageBox.Show("Выберите билет.");
                    return;
                }

                PaidTicket ticket =
                    paidTickets[list.SelectedIndex];

                DialogResult confirmation = MessageBox.Show(
                    "Оформить возврат выбранного билета?",
                    "Подтверждение возврата",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                    return;

                paidTickets.Remove(ticket);

                returnedTicketsCount++;
                totalRefundAmount += ticket.Price;

                string key = GetSeatKey(
                    ticket.Movie,
                    ticket.Session,
                    ticket.Row,
                    ticket.Number);

                occupiedSeats.Remove(key);

                // Обновление мест, если открыт соответствующий сеанс
                if (currentMovie == ticket.Movie &&
                    cmbSession.Text == ticket.Session)
                {
                    foreach (SeatInfo seat in seats)
                    {
                        if (seat.Row == ticket.Row &&
                            seat.Number == ticket.Number)
                        {
                            seat.IsOccupied = false;
                            UpdateSeatAppearance(seat);
                        }
                    }
                }

                audioNotifier.PlaySuccess();

                MessageBox.Show(
                    "Возврат билета успешно оформлен.");

                returnForm.Close();

                lblStatus.Text = "Оформлен возврат билета.";
            };

            returnForm.Controls.Add(list);
            returnForm.Controls.Add(returnButton);

            returnForm.ShowDialog(this);
        }

        // ==========================================
        // ПЕЧАТЬ ЧЕКА
        // ==========================================

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastReceipt))
            {
                MessageBox.Show(
                    "Сначала необходимо оформить покупку.");

                return;
            }

            PrintDocument document = new PrintDocument();

            document.PrintPage += (s, args) =>
            {
                using (Font font = new Font("Arial", 11))
                {
                    args.Graphics.DrawString(
                        lastReceipt,
                        font,
                        Brushes.Black,
                        new RectangleF(50, 50, 500, 700));
                }
            };

            PrintDialog dialog = new PrintDialog();

            dialog.Document = document;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    document.Print();

                    lblStatus.Text = "Чек отправлен на печать.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка печати: " + ex.Message);
                }
            }

            document.Dispose();
            dialog.Dispose();
        }

        // ==========================================
        // ДОБАВЛЕНИЕ СЕАНСА
        // ==========================================

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            if (userRole != "Администратор")
            {
                MessageBox.Show("Добавлять сеансы может только администратор.",
                    "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form addForm = new Form();

            addForm.Text = "Добавление сеанса";
            addForm.Size = new Size(380, 300);
            addForm.StartPosition =
                FormStartPosition.CenterParent;

            Label lblMovie = new Label();
            lblMovie.Text = "Название фильма:";
            lblMovie.Location = new Point(15, 20);
            lblMovie.Size = new Size(140, 25);

            TextBox txtMovie = new TextBox();
            txtMovie.Location = new Point(160, 20);
            txtMovie.Size = new Size(180, 25);

            Label lblTime = new Label();
            lblTime.Text = "Время сеанса:";
            lblTime.Location = new Point(15, 65);
            lblTime.Size = new Size(140, 25);

            TextBox txtTime = new TextBox();
            txtTime.Location = new Point(160, 65);
            txtTime.Size = new Size(180, 25);
            txtTime.Text = "12:00";

            Label lblPrice = new Label();
            lblPrice.Text = "Цена билета:";
            lblPrice.Location = new Point(15, 110);
            lblPrice.Size = new Size(140, 25);

            TextBox txtPrice = new TextBox();
            txtPrice.Location = new Point(160, 110);
            txtPrice.Size = new Size(180, 25);
            txtPrice.Text = "450";

            Button btnSave = new Button();
            btnSave.Text = "Добавить";
            btnSave.Location = new Point(160, 165);
            btnSave.Size = new Size(180, 35);

            btnSave.Click += (s, args) =>
            {
                string movie = txtMovie.Text.Trim();
                string time = txtTime.Text.Trim();

                decimal price;

                if (movie == "" || time == "")
                {
                    MessageBox.Show(
                        "Заполните все поля.");

                    return;
                }

                if (!TimeIsValid(time))
                {
                    MessageBox.Show(
                        "Введите время в формате ЧЧ:ММ, например 16:30.");

                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out price) ||
                    price <= 0)
                {
                    MessageBox.Show(
                        "Введите правильную стоимость билета.");

                    return;
                }

                foreach (SessionInfo session in sessions)
                {
                    if (session.Movie == movie &&
                        session.Time == time)
                    {
                        MessageBox.Show(
                            "Такой сеанс уже существует.");

                        return;
                    }
                }

                sessions.Add(new SessionInfo
                {
                    Movie = movie,
                    Time = time,
                    Price = price
                });

                UpdateScheduleTable();

                if (currentMovie == movie)
                    UpdateSessionList();

                MessageBox.Show(
                    "Сеанс успешно добавлен.");

                addForm.Close();
            };

            addForm.Controls.Add(lblMovie);
            addForm.Controls.Add(txtMovie);
            addForm.Controls.Add(lblTime);
            addForm.Controls.Add(txtTime);
            addForm.Controls.Add(lblPrice);
            addForm.Controls.Add(txtPrice);
            addForm.Controls.Add(btnSave);

            addForm.ShowDialog(this);
        }

        private bool TimeIsValid(string time)
        {
            DateTime result;

            return DateTime.TryParseExact(
                time,
                "HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out result);
        }

        // ==========================================
        // УДАЛЕНИЕ СЕАНСА
        // ==========================================

        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            if (userRole != "Администратор")
                return;

            if (dgvSchedule.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Выберите сеанс для удаления.");

                return;
            }

            DataGridViewRow row =
                dgvSchedule.SelectedRows[0];

            string movie =
                Convert.ToString(row.Cells[0].Value);

            string time =
                Convert.ToString(row.Cells[1].Value);

            foreach (PaidTicket ticket in paidTickets)
            {
                if (ticket.Movie == movie &&
                    ticket.Session == time)
                {
                    MessageBox.Show(
                        "Нельзя удалить сеанс, на который уже проданы билеты.");

                    return;
                }
            }

            foreach (SeatInfo seat in selectedSeats)
            {
                if (seat.Movie == movie && seat.Session == time)
                {
                    MessageBox.Show(
                        "Сначала отмените выбранные места для этого сеанса.");
                    return;
                }
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранный сеанс?",
                "Удаление сеанса",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            for (int i = sessions.Count - 1; i >= 0; i--)
            {
                if (sessions[i].Movie == movie &&
                    sessions[i].Time == time)
                {
                    sessions.RemoveAt(i);
                    break;
                }
            }

            UpdateScheduleTable();

            if (currentMovie == movie)
                UpdateSessionList();

            lblStatus.Text = "Сеанс удалён.";
        }

        // ==========================================
        // ФОРМИРОВАНИЕ ОТЧЁТА
        // ==========================================

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (userRole != "Администратор")
            {
                MessageBox.Show("Формировать отчёты может только администратор.",
                    "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal activeAmount = 0;

            foreach (PaidTicket ticket in paidTickets)
                activeAmount += ticket.Price;

            string report = "ОТЧЁТ КИНОТЕАТРА «СИНЕМА-ХОЛЛ»\n\n";

            report +=
                "Дата формирования: " +
                DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\n\n";

            report +=
                "Всего продано билетов: " +
                totalSoldCount + "\n";

            report +=
                "Количество возвратов: " +
                returnedTicketsCount + "\n";

            report +=
                "Выручка от продаж: " +
                totalRevenue.ToString("0") + " ₽\n";

            report +=
                "Сумма возвратов: " +
                totalRefundAmount.ToString("0") + " ₽\n";

            report +=
                "Текущая сумма продаж: " +
                activeAmount.ToString("0") + " ₽\n";

            report +=
                "Количество действующих билетов: " +
                paidTickets.Count + "\n\n";

            report += "ТЕКУЩИЕ ПРОДАЖИ:\n";

            if (paidTickets.Count == 0)
            {
                report += "Проданных билетов нет.\n";
            }
            else
            {
                foreach (PaidTicket ticket in paidTickets)
                {
                    report +=
                        ticket.Movie + " | " +
                        ticket.Session + " | Ряд " +
                        ticket.Row + ", место " +
                        ticket.Number + " | " +
                        ticket.Price.ToString("0") + " ₽\n";
                }
            }

            Form reportForm = new Form();

            reportForm.Text = "Отчёт о продажах";
            reportForm.Size = new Size(650, 500);
            reportForm.StartPosition =
                FormStartPosition.CenterParent;

            RichTextBox reportText = new RichTextBox();

            reportText.Dock = DockStyle.Fill;
            reportText.ReadOnly = true;
            reportText.Font = new Font("Consolas", 10);
            reportText.Text = report;

            reportForm.Controls.Add(reportText);

            reportForm.ShowDialog(this);
        }

        // ==========================================
        // ГОРЯЧИЕ КЛАВИШИ
        // ==========================================


        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                // Подтверждение оплаты
                case Keys.Enter:

                    if (tabMain.SelectedTab == tabSale &&
                        !txtSearchMovie.Focused)
                    {
                        btnPay.PerformClick();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                    }

                    break;

                // Удаление билета или сеанса
                case Keys.Delete:

                    if (tabMain.SelectedTab == tabSale)
                    {
                        if (dgvTickets.SelectedRows.Count > 0)
                        {
                            btnRemove.PerformClick();
                            e.Handled = true;
                        }
                    }
                    else if (tabMain.SelectedTab == tabSessions &&
                             userRole == "Администратор")
                    {
                        btnDeleteSession_Click(this, EventArgs.Empty);
                        e.Handled = true;
                    }

                    e.SuppressKeyPress = true;
                    break;

                // F1 открывает справку, повторное нажатие закрывает её.
                case Keys.F1:

                    if (tabMain.SelectedTab == tabManagement)
                    {
                        CloseDocumentPanel();
                    }
                    else
                    {
                        documentViewer.OpenInstruction();
                        tabMain.SelectedTab = tabManagement;
                    }

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                // Esc закрывает справку, отменяет заказ или возвращает к продаже.
                case Keys.Escape:

                    if (tabMain.SelectedTab == tabManagement)
                    {
                        CloseDocumentPanel();
                    }
                    else if (tabMain.SelectedTab == tabSale &&
                             selectedSeats.Count > 0)
                    {
                        btnCancel.PerformClick();
                    }
                    else
                    {
                        tabMain.SelectedTab = tabSale;
                    }

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void tabSale_Click(object sender, EventArgs e)
        {

        }

        private void dgvSchedule_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSchedule.Rows.Count)
                return;

            string movie = Convert.ToString(
                dgvSchedule.Rows[e.RowIndex].Cells[0].Value);
            string time = Convert.ToString(
                dgvSchedule.Rows[e.RowIndex].Cells[1].Value);

            if (string.IsNullOrWhiteSpace(movie) || string.IsNullOrWhiteSpace(time))
                return;

            if (selectedSeats.Count > 0)
            {
                DialogResult answer = MessageBox.Show(
                    "При выборе другого сеанса текущий заказ будет очищен. Продолжить?",
                    "Смена сеанса",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                    return;

                ClearOrder();
            }

            currentMovie = movie;
            changingSession = true;
            cmbSession.Items.Clear();

            foreach (SessionInfo session in sessions)
            {
                if (session.Movie == currentMovie)
                    cmbSession.Items.Add(session.Time);
            }

            int selectedIndex = cmbSession.Items.IndexOf(time);
            if (selectedIndex >= 0)
                cmbSession.SelectedIndex = selectedIndex;

            changingSession = false;
            UpdateCurrentPrice();
            CreateSeats();

            // Подсветка карточки, если фильм входит в основной список.
            Button[] movieButtons = { btnMovie1, btnMovie2, btnMovie3, btnMovie4 };
            string[] movieNames = { "Интерстеллар", "Дюна: Часть вторая", "Начало", "Гарри Поттер" };
            for (int i = 0; i < movieButtons.Length; i++)
            {
                bool selected = movieNames[i] == currentMovie;
                movieButtons[i].BackColor = selected
                    ? Color.FromArgb(174, 91, 128)
                    : Color.FromArgb(239, 211, 224);
                movieButtons[i].ForeColor = selected
                    ? Color.White
                    : Color.FromArgb(116, 55, 82);
            }

            tabMain.SelectedTab = tabSale;
            lblStatus.Text = "Выбран фильм: " + currentMovie + ", сеанс: " + time;
        }

        private void dgvSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvTickets_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        internal void ChangeUserRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return;

            userRole = role.Trim();
            ConfigureAccess();

            // После повторного входа открываем основную рабочую вкладку.
            tabMain.SelectedTab = tabSale;
            lblStatus.Text = "Пользователь сменён. Текущая роль: " + userRole;
        }

        private void lblDeleteHint_Click(object sender, EventArgs e)
        {

        }

        private void tmrAnimation_Tick(object sender, EventArgs e)
        {

        }
    }
}