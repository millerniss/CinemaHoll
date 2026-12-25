namespace cinema
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSale;
        private System.Windows.Forms.TabPage tabSessions;
        private System.Windows.Forms.TabPage tabManagement;

        private System.Windows.Forms.Panel pnlMovies;
        private System.Windows.Forms.Panel pnlHall;
        private System.Windows.Forms.Panel pnlOrder;

        private System.Windows.Forms.Label lblDeleteHint;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblMovies;
        private System.Windows.Forms.Label lblHallTitle;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblScreen;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSession;
        private System.Windows.Forms.Label lblFree;
        private System.Windows.Forms.Label lblOccupied;
        private System.Windows.Forms.Label lblSelected;

        private System.Windows.Forms.TextBox txtSearchMovie;
        private System.Windows.Forms.ComboBox cmbSession;

        private System.Windows.Forms.PictureBox picMovie1;
        private System.Windows.Forms.PictureBox picMovie2;
        private System.Windows.Forms.PictureBox picMovie3;
        private System.Windows.Forms.PictureBox picMovie4;

        private System.Windows.Forms.Label lblMovie1;
        private System.Windows.Forms.Label lblMovie2;
        private System.Windows.Forms.Label lblMovie3;
        private System.Windows.Forms.Label lblMovie4;

        private System.Windows.Forms.Button btnMovie1;
        private System.Windows.Forms.Button btnMovie2;
        private System.Windows.Forms.Button btnMovie3;
        private System.Windows.Forms.Button btnMovie4;

        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.DataGridView dgvSchedule;

        private System.Windows.Forms.FlowLayoutPanel flpSeats;

        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnPrint;

        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnSwitchUser;

        private System.Windows.Forms.RichTextBox rtbDoc;
        private System.Windows.Forms.PictureBox picHint;
        private System.Windows.Forms.Timer tmrAnimation;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tmrAnimation = new System.Windows.Forms.Timer(this.components);
            this.tabSale = new System.Windows.Forms.TabPage();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnSwitchUser = new System.Windows.Forms.Button();
            this.pnlMovies = new System.Windows.Forms.Panel();
            this.lblMovies = new System.Windows.Forms.Label();
            this.txtSearchMovie = new System.Windows.Forms.TextBox();
            this.picMovie1 = new System.Windows.Forms.PictureBox();
            this.picMovie2 = new System.Windows.Forms.PictureBox();
            this.picMovie3 = new System.Windows.Forms.PictureBox();
            this.picMovie4 = new System.Windows.Forms.PictureBox();
            this.lblMovie1 = new System.Windows.Forms.Label();
            this.lblMovie2 = new System.Windows.Forms.Label();
            this.lblMovie3 = new System.Windows.Forms.Label();
            this.lblMovie4 = new System.Windows.Forms.Label();
            this.btnMovie1 = new System.Windows.Forms.Button();
            this.btnMovie2 = new System.Windows.Forms.Button();
            this.btnMovie3 = new System.Windows.Forms.Button();
            this.btnMovie4 = new System.Windows.Forms.Button();
            this.pnlHall = new System.Windows.Forms.Panel();
            this.lblHallTitle = new System.Windows.Forms.Label();
            this.lblSession = new System.Windows.Forms.Label();
            this.cmbSession = new System.Windows.Forms.ComboBox();
            this.lblScreen = new System.Windows.Forms.Label();
            this.flpSeats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFree = new System.Windows.Forms.Label();
            this.lblOccupied = new System.Windows.Forms.Label();
            this.lblSelected = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tabSessions = new System.Windows.Forms.TabPage();
            this.lblDeleteHint = new System.Windows.Forms.Label();
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.tabManagement = new System.Windows.Forms.TabPage();
            this.rtbDoc = new System.Windows.Forms.RichTextBox();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.picHint = new System.Windows.Forms.PictureBox();
            this.tabMain.SuspendLayout();
            this.tabSale.SuspendLayout();
            this.pnlMovies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie4)).BeginInit();
            this.pnlHall.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.tabManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHint)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabSale);
            this.tabMain.Controls.Add(this.tabSessions);
            this.tabMain.Controls.Add(this.tabManagement);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1173, 699);
            this.tabMain.TabIndex = 0;
            // 
            // tmrAnimation
            // 
            this.tmrAnimation.Tick += new System.EventHandler(this.tmrAnimation_Tick);
            // 
            // tabSale
            // 
            this.tabSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.tabSale.BackgroundImage = global::cinema.Properties.Resources.красные_кружева;
            this.tabSale.Controls.Add(this.lblHeader);
            this.tabSale.Controls.Add(this.btnSwitchUser);
            this.tabSale.Controls.Add(this.pnlMovies);
            this.tabSale.Controls.Add(this.pnlHall);
            this.tabSale.Controls.Add(this.pnlOrder);
            this.tabSale.Controls.Add(this.lblStatus);
            this.tabSale.Location = new System.Drawing.Point(4, 26);
            this.tabSale.Name = "tabSale";
            this.tabSale.Size = new System.Drawing.Size(1165, 669);
            this.tabSale.TabIndex = 0;
            this.tabSale.Text = "Продажа билетов";
            this.tabSale.Click += new System.EventHandler(this.tabSale_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Monotype Corsiva", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeader.ForeColor = System.Drawing.Color.Black;
            this.lblHeader.Location = new System.Drawing.Point(15, 5);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(275, 35);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "СИНЕМА-ХОЛЛ";
            // 
            // btnSwitchUser
            // 
            this.btnSwitchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnSwitchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwitchUser.FlatAppearance.BorderSize = 0;
            this.btnSwitchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwitchUser.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSwitchUser.ForeColor = System.Drawing.Color.Black;
            this.btnSwitchUser.Location = new System.Drawing.Point(955, 7);
            this.btnSwitchUser.Name = "btnSwitchUser";
            this.btnSwitchUser.Size = new System.Drawing.Size(190, 32);
            this.btnSwitchUser.TabIndex = 5;
            this.btnSwitchUser.Text = "Сменить пользователя";
            this.btnSwitchUser.UseVisualStyleBackColor = false;
            // 
            // pnlMovies
            // 
            this.pnlMovies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.pnlMovies.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMovies.Controls.Add(this.lblMovies);
            this.pnlMovies.Controls.Add(this.txtSearchMovie);
            this.pnlMovies.Controls.Add(this.picMovie1);
            this.pnlMovies.Controls.Add(this.picMovie2);
            this.pnlMovies.Controls.Add(this.picMovie3);
            this.pnlMovies.Controls.Add(this.picMovie4);
            this.pnlMovies.Controls.Add(this.lblMovie1);
            this.pnlMovies.Controls.Add(this.lblMovie2);
            this.pnlMovies.Controls.Add(this.lblMovie3);
            this.pnlMovies.Controls.Add(this.lblMovie4);
            this.pnlMovies.Controls.Add(this.btnMovie1);
            this.pnlMovies.Controls.Add(this.btnMovie2);
            this.pnlMovies.Controls.Add(this.btnMovie3);
            this.pnlMovies.Controls.Add(this.btnMovie4);
            this.pnlMovies.Location = new System.Drawing.Point(15, 45);
            this.pnlMovies.Name = "pnlMovies";
            this.pnlMovies.Size = new System.Drawing.Size(275, 570);
            this.pnlMovies.TabIndex = 1;
            // 
            // lblMovies
            // 
            this.lblMovies.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovies.ForeColor = System.Drawing.Color.Black;
            this.lblMovies.Location = new System.Drawing.Point(12, 10);
            this.lblMovies.Name = "lblMovies";
            this.lblMovies.Size = new System.Drawing.Size(245, 28);
            this.lblMovies.TabIndex = 0;
            this.lblMovies.Text = "Выберите фильм";
            // 
            // txtSearchMovie
            // 
            this.txtSearchMovie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchMovie.Location = new System.Drawing.Point(12, 43);
            this.txtSearchMovie.Name = "txtSearchMovie";
            this.txtSearchMovie.Size = new System.Drawing.Size(245, 23);
            this.txtSearchMovie.TabIndex = 1;
            // 
            // picMovie1
            // 
            this.picMovie1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(232)))), ((int)(((byte)(238)))));
            this.picMovie1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMovie1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMovie1.Image = global::cinema.Properties.Resources.интерстеллар;
            this.picMovie1.Location = new System.Drawing.Point(12, 82);
            this.picMovie1.Name = "picMovie1";
            this.picMovie1.Size = new System.Drawing.Size(68, 96);
            this.picMovie1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMovie1.TabIndex = 2;
            this.picMovie1.TabStop = false;
            // 
            // picMovie2
            // 
            this.picMovie2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(232)))), ((int)(((byte)(238)))));
            this.picMovie2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMovie2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMovie2.Image = global::cinema.Properties.Resources.дюна_2;
            this.picMovie2.Location = new System.Drawing.Point(12, 202);
            this.picMovie2.Name = "picMovie2";
            this.picMovie2.Size = new System.Drawing.Size(68, 96);
            this.picMovie2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMovie2.TabIndex = 3;
            this.picMovie2.TabStop = false;
            // 
            // picMovie3
            // 
            this.picMovie3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(232)))), ((int)(((byte)(238)))));
            this.picMovie3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMovie3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMovie3.Image = global::cinema.Properties.Resources.начало;
            this.picMovie3.Location = new System.Drawing.Point(12, 322);
            this.picMovie3.Name = "picMovie3";
            this.picMovie3.Size = new System.Drawing.Size(68, 96);
            this.picMovie3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMovie3.TabIndex = 4;
            this.picMovie3.TabStop = false;
            // 
            // picMovie4
            // 
            this.picMovie4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(232)))), ((int)(((byte)(238)))));
            this.picMovie4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMovie4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMovie4.Image = global::cinema.Properties.Resources.гарри_поттер;
            this.picMovie4.Location = new System.Drawing.Point(12, 442);
            this.picMovie4.Name = "picMovie4";
            this.picMovie4.Size = new System.Drawing.Size(68, 96);
            this.picMovie4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMovie4.TabIndex = 5;
            this.picMovie4.TabStop = false;
            // 
            // lblMovie1
            // 
            this.lblMovie1.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovie1.ForeColor = System.Drawing.Color.Black;
            this.lblMovie1.Location = new System.Drawing.Point(92, 88);
            this.lblMovie1.Name = "lblMovie1";
            this.lblMovie1.Size = new System.Drawing.Size(155, 35);
            this.lblMovie1.TabIndex = 6;
            this.lblMovie1.Text = "Интерстеллар";
            // 
            // lblMovie2
            // 
            this.lblMovie2.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovie2.ForeColor = System.Drawing.Color.Black;
            this.lblMovie2.Location = new System.Drawing.Point(92, 208);
            this.lblMovie2.Name = "lblMovie2";
            this.lblMovie2.Size = new System.Drawing.Size(155, 35);
            this.lblMovie2.TabIndex = 7;
            this.lblMovie2.Text = "Дюна: Часть вторая";
            // 
            // lblMovie3
            // 
            this.lblMovie3.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovie3.ForeColor = System.Drawing.Color.Black;
            this.lblMovie3.Location = new System.Drawing.Point(92, 328);
            this.lblMovie3.Name = "lblMovie3";
            this.lblMovie3.Size = new System.Drawing.Size(155, 35);
            this.lblMovie3.TabIndex = 8;
            this.lblMovie3.Text = "Начало";
            // 
            // lblMovie4
            // 
            this.lblMovie4.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovie4.ForeColor = System.Drawing.Color.Black;
            this.lblMovie4.Location = new System.Drawing.Point(92, 448);
            this.lblMovie4.Name = "lblMovie4";
            this.lblMovie4.Size = new System.Drawing.Size(155, 35);
            this.lblMovie4.TabIndex = 9;
            this.lblMovie4.Text = "Гарри Поттер";
            // 
            // btnMovie1
            // 
            this.btnMovie1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnMovie1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovie1.FlatAppearance.BorderSize = 0;
            this.btnMovie1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovie1.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMovie1.ForeColor = System.Drawing.Color.Black;
            this.btnMovie1.Location = new System.Drawing.Point(92, 128);
            this.btnMovie1.Name = "btnMovie1";
            this.btnMovie1.Size = new System.Drawing.Size(120, 32);
            this.btnMovie1.TabIndex = 10;
            this.btnMovie1.Text = "Выбрать";
            this.btnMovie1.UseVisualStyleBackColor = false;
            // 
            // btnMovie2
            // 
            this.btnMovie2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnMovie2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovie2.FlatAppearance.BorderSize = 0;
            this.btnMovie2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovie2.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMovie2.ForeColor = System.Drawing.Color.Black;
            this.btnMovie2.Location = new System.Drawing.Point(92, 248);
            this.btnMovie2.Name = "btnMovie2";
            this.btnMovie2.Size = new System.Drawing.Size(120, 32);
            this.btnMovie2.TabIndex = 11;
            this.btnMovie2.Text = "Выбрать";
            this.btnMovie2.UseVisualStyleBackColor = false;
            // 
            // btnMovie3
            // 
            this.btnMovie3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnMovie3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovie3.FlatAppearance.BorderSize = 0;
            this.btnMovie3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovie3.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMovie3.ForeColor = System.Drawing.Color.Black;
            this.btnMovie3.Location = new System.Drawing.Point(92, 368);
            this.btnMovie3.Name = "btnMovie3";
            this.btnMovie3.Size = new System.Drawing.Size(120, 32);
            this.btnMovie3.TabIndex = 12;
            this.btnMovie3.Text = "Выбрать";
            this.btnMovie3.UseVisualStyleBackColor = false;
            // 
            // btnMovie4
            // 
            this.btnMovie4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnMovie4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovie4.FlatAppearance.BorderSize = 0;
            this.btnMovie4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovie4.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMovie4.ForeColor = System.Drawing.Color.Black;
            this.btnMovie4.Location = new System.Drawing.Point(92, 488);
            this.btnMovie4.Name = "btnMovie4";
            this.btnMovie4.Size = new System.Drawing.Size(120, 32);
            this.btnMovie4.TabIndex = 13;
            this.btnMovie4.Text = "Выбрать";
            this.btnMovie4.UseVisualStyleBackColor = false;
            // 
            // pnlHall
            // 
            this.pnlHall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.pnlHall.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHall.Controls.Add(this.lblHallTitle);
            this.pnlHall.Controls.Add(this.lblSession);
            this.pnlHall.Controls.Add(this.cmbSession);
            this.pnlHall.Controls.Add(this.lblScreen);
            this.pnlHall.Controls.Add(this.flpSeats);
            this.pnlHall.Controls.Add(this.lblFree);
            this.pnlHall.Controls.Add(this.lblOccupied);
            this.pnlHall.Controls.Add(this.lblSelected);
            this.pnlHall.Location = new System.Drawing.Point(307, 46);
            this.pnlHall.Name = "pnlHall";
            this.pnlHall.Size = new System.Drawing.Size(429, 570);
            this.pnlHall.TabIndex = 2;
            // 
            // lblHallTitle
            // 
            this.lblHallTitle.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHallTitle.ForeColor = System.Drawing.Color.Black;
            this.lblHallTitle.Location = new System.Drawing.Point(12, 10);
            this.lblHallTitle.Name = "lblHallTitle";
            this.lblHallTitle.Size = new System.Drawing.Size(400, 28);
            this.lblHallTitle.TabIndex = 0;
            this.lblHallTitle.Text = "Выбор мест";
            // 
            // lblSession
            // 
            this.lblSession.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSession.Location = new System.Drawing.Point(12, 48);
            this.lblSession.Name = "lblSession";
            this.lblSession.Size = new System.Drawing.Size(117, 25);
            this.lblSession.TabIndex = 1;
            this.lblSession.Text = "Время сеанса:";
            // 
            // cmbSession
            // 
            this.cmbSession.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSession.Location = new System.Drawing.Point(135, 45);
            this.cmbSession.Name = "cmbSession";
            this.cmbSession.Size = new System.Drawing.Size(280, 25);
            this.cmbSession.TabIndex = 2;
            // 
            // lblScreen
            // 
            this.lblScreen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(222)))), ((int)(((byte)(228)))));
            this.lblScreen.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblScreen.ForeColor = System.Drawing.Color.Black;
            this.lblScreen.Location = new System.Drawing.Point(33, 91);
            this.lblScreen.Name = "lblScreen";
            this.lblScreen.Size = new System.Drawing.Size(370, 32);
            this.lblScreen.TabIndex = 3;
            this.lblScreen.Text = "Э К Р А Н";
            this.lblScreen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpSeats
            // 
            this.flpSeats.AutoScroll = true;
            this.flpSeats.BackColor = System.Drawing.Color.White;
            this.flpSeats.Location = new System.Drawing.Point(37, 147);
            this.flpSeats.Name = "flpSeats";
            this.flpSeats.Padding = new System.Windows.Forms.Padding(5);
            this.flpSeats.Size = new System.Drawing.Size(375, 320);
            this.flpSeats.TabIndex = 4;
            // 
            // lblFree
            // 
            this.lblFree.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(164)))), ((int)(((byte)(190)))));
            this.lblFree.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFree.Location = new System.Drawing.Point(28, 470);
            this.lblFree.Name = "lblFree";
            this.lblFree.Size = new System.Drawing.Size(125, 30);
            this.lblFree.TabIndex = 5;
            this.lblFree.Text = "Свободно";
            // 
            // lblOccupied
            // 
            this.lblOccupied.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(190)))), ((int)(((byte)(190)))));
            this.lblOccupied.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOccupied.Location = new System.Drawing.Point(158, 470);
            this.lblOccupied.Name = "lblOccupied";
            this.lblOccupied.Size = new System.Drawing.Size(125, 30);
            this.lblOccupied.TabIndex = 6;
            this.lblOccupied.Text = "Занято";
            // 
            // lblSelected
            // 
            this.lblSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(61)))), ((int)(((byte)(96)))));
            this.lblSelected.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSelected.Location = new System.Drawing.Point(288, 470);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(125, 30);
            this.lblSelected.TabIndex = 7;
            this.lblSelected.Text = "Выбрано";
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.pnlOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrder.Controls.Add(this.lblOrderTitle);
            this.pnlOrder.Controls.Add(this.dgvTickets);
            this.pnlOrder.Controls.Add(this.lblTotal);
            this.pnlOrder.Controls.Add(this.btnRemove);
            this.pnlOrder.Controls.Add(this.btnCancel);
            this.pnlOrder.Controls.Add(this.btnReturn);
            this.pnlOrder.Controls.Add(this.btnPrint);
            this.pnlOrder.Controls.Add(this.btnPay);
            this.pnlOrder.Location = new System.Drawing.Point(755, 45);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(402, 570);
            this.pnlOrder.TabIndex = 3;
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOrderTitle.ForeColor = System.Drawing.Color.Black;
            this.lblOrderTitle.Location = new System.Drawing.Point(12, 10);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(370, 28);
            this.lblOrderTitle.TabIndex = 0;
            this.lblOrderTitle.Text = "Ваш заказ";
            // 
            // dgvTickets
            // 
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.BackgroundColor = System.Drawing.Color.White;
            this.dgvTickets.Location = new System.Drawing.Point(18, 48);
            this.dgvTickets.MultiSelect = false;
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.RowHeadersVisible = false;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Size = new System.Drawing.Size(364, 320);
            this.dgvTickets.TabIndex = 1;
            this.dgvTickets.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTickets_CellContentClick);
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotal.ForeColor = System.Drawing.Color.Black;
            this.lblTotal.Location = new System.Drawing.Point(12, 375);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(370, 38);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Итого: 0 ₽";
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRemove.ForeColor = System.Drawing.Color.Black;
            this.btnRemove.Location = new System.Drawing.Point(12, 420);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(180, 38);
            this.btnRemove.TabIndex = 3;
            this.btnRemove.Text = "Удалить билет";
            this.btnRemove.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(202, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(180, 38);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Отменить заказ";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReturn.ForeColor = System.Drawing.Color.Black;
            this.btnReturn.Location = new System.Drawing.Point(12, 465);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(180, 38);
            this.btnReturn.TabIndex = 5;
            this.btnReturn.Text = "Возврат билета";
            this.btnReturn.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(202, 465);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(180, 38);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Печать чека";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(91)))), ((int)(((byte)(128)))));
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPay.ForeColor = System.Drawing.Color.Black;
            this.btnPay.Location = new System.Drawing.Point(12, 515);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(380, 42);
            this.btnPay.TabIndex = 7;
            this.btnPay.Text = "ОПЛАТИТЬ";
            this.btnPay.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatus.ForeColor = System.Drawing.Color.Black;
            this.lblStatus.Location = new System.Drawing.Point(8, 630);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1100, 25);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Статус: выберите фильм и сеанс";
            // 
            // tabSessions
            // 
            this.tabSessions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.tabSessions.BackgroundImage = global::cinema.Properties.Resources.красные_кружева;
            this.tabSessions.Controls.Add(this.lblDeleteHint);
            this.tabSessions.Controls.Add(this.dgvSchedule);
            this.tabSessions.Location = new System.Drawing.Point(4, 26);
            this.tabSessions.Name = "tabSessions";
            this.tabSessions.Size = new System.Drawing.Size(1165, 669);
            this.tabSessions.TabIndex = 1;
            this.tabSessions.Text = "Фильмы и сеансы";
            // 
            // lblDeleteHint
            // 
            this.lblDeleteHint.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDeleteHint.ForeColor = System.Drawing.Color.Black;
            this.lblDeleteHint.Location = new System.Drawing.Point(17, 407);
            this.lblDeleteHint.Name = "lblDeleteHint";
            this.lblDeleteHint.Size = new System.Drawing.Size(1127, 30);
            this.lblDeleteHint.TabIndex = 0;
            this.lblDeleteHint.Text = "Для выбора сеанса дважды щёлкните по строке. Для удаления выберите строку и нажми" +
    "те Delete (только администратор)";
            this.lblDeleteHint.Click += new System.EventHandler(this.lblDeleteHint_Click);
            // 
            // dgvSchedule
            // 
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedule.Location = new System.Drawing.Point(17, 16);
            this.dgvSchedule.MultiSelect = false;
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersVisible = false;
            this.dgvSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedule.Size = new System.Drawing.Size(1127, 368);
            this.dgvSchedule.TabIndex = 1;
            this.dgvSchedule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSchedule_CellContentClick);
            // 
            // tabManagement
            // 
            this.tabManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.tabManagement.BackgroundImage = global::cinema.Properties.Resources.красные_кружева;
            this.tabManagement.Controls.Add(this.rtbDoc);
            this.tabManagement.Controls.Add(this.btnAddSession);
            this.tabManagement.Controls.Add(this.btnReport);
            this.tabManagement.Location = new System.Drawing.Point(4, 26);
            this.tabManagement.Name = "tabManagement";
            this.tabManagement.Size = new System.Drawing.Size(1165, 669);
            this.tabManagement.TabIndex = 2;
            this.tabManagement.Text = "Управление и справка";
            // 
            // rtbDoc
            // 
            this.rtbDoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbDoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.rtbDoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbDoc.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtbDoc.ForeColor = System.Drawing.Color.Black;
            this.rtbDoc.Location = new System.Drawing.Point(20, 140);
            this.rtbDoc.Name = "rtbDoc";
            this.rtbDoc.ReadOnly = true;
            this.rtbDoc.Size = new System.Drawing.Size(1100, 490);
            this.rtbDoc.TabIndex = 1;
            this.rtbDoc.Text = "";
            // 
            // btnAddSession
            // 
            this.btnAddSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnAddSession.FlatAppearance.BorderSize = 0;
            this.btnAddSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSession.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddSession.ForeColor = System.Drawing.Color.Black;
            this.btnAddSession.Location = new System.Drawing.Point(25, 78);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(200, 48);
            this.btnAddSession.TabIndex = 0;
            this.btnAddSession.Text = "Добавить сеанс";
            this.btnAddSession.UseVisualStyleBackColor = false;
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.btnReport.FlatAppearance.BorderSize = 0;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReport.ForeColor = System.Drawing.Color.Black;
            this.btnReport.Location = new System.Drawing.Point(245, 78);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(200, 48);
            this.btnReport.TabIndex = 1;
            this.btnReport.Text = "Сформировать отчёт";
            this.btnReport.UseVisualStyleBackColor = false;
            // 
            // picHint
            // 
            this.picHint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHint.Location = new System.Drawing.Point(20, 505);
            this.picHint.Name = "picHint";
            this.picHint.Size = new System.Drawing.Size(385, 54);
            this.picHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHint.TabIndex = 0;
            this.picHint.TabStop = false;
            this.picHint.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1173, 699);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1050, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Синема-Холл — Кассовый терминал";
            this.tabMain.ResumeLayout(false);
            this.tabSale.ResumeLayout(false);
            this.pnlMovies.ResumeLayout(false);
            this.pnlMovies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMovie4)).EndInit();
            this.pnlHall.ResumeLayout(false);
            this.pnlOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.tabSessions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.tabManagement.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHint)).EndInit();
            this.ResumeLayout(false);

        }

        private void SetupPictureBox(
            System.Windows.Forms.PictureBox picture, int x, int y)
        {
            picture.Location = new System.Drawing.Point(x, y);
            picture.Size = new System.Drawing.Size(68, 96);
            picture.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picture.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            picture.BackColor =
                System.Drawing.Color.FromArgb(246, 232, 238);
            picture.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        private void SetupMovieLabel(
            System.Windows.Forms.Label label, string text, int x, int y)
        {
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(155, 35);
            label.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label.ForeColor =
                System.Drawing.Color.FromArgb(116, 55, 82);
        }

        private void SetupMovieButton(
            System.Windows.Forms.Button button, string text, int x, int y)
        {
            button.Text = text;
            button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(120, 32);
            button.BackColor =
                System.Drawing.Color.FromArgb(239, 211, 224);
            button.ForeColor =
                System.Drawing.Color.FromArgb(116, 55, 82);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        private void SetupLegend(
            System.Windows.Forms.Label label, string text,
            System.Drawing.Color color, int x)
        {
            label.Text = text;
            label.Location = new System.Drawing.Point(x, 500);
            label.Size = new System.Drawing.Size(125, 30);
            label.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            label.BackColor = color;
            label.ForeColor =
                System.Drawing.Color.FromArgb(80, 55, 65);
            label.Padding =
                new System.Windows.Forms.Padding(5, 0, 0, 0);
        }

        private void SetupOrderButton(
            System.Windows.Forms.Button button, string text, int x, int y)
        {
            button.Text = text;
            button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(180, 38);
            button.BackColor =
                System.Drawing.Color.FromArgb(239, 211, 224);
            button.ForeColor =
                System.Drawing.Color.FromArgb(116, 55, 82);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }

        private void SetupActionButton(
            System.Windows.Forms.Button button, string text, int x, int y)
        {
            button.Text = text;
            button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(200, 55);
            button.BackColor =
                System.Drawing.Color.FromArgb(239, 211, 224);
            button.ForeColor =
                System.Drawing.Color.FromArgb(116, 55, 82);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }
    }
}