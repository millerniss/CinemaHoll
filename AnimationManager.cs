using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace cinema
{
    /// <summary>
    /// Управляет покадровой подсветкой свободных мест.
    /// Использует Timer и PictureBox, созданные на главной форме.
    /// </summary>
    public sealed class AnimationManager : IDisposable
    {
        private readonly Timer timer;
        private readonly PictureBox pictureBox;
        private readonly Action<int> frameChanged;
        private readonly Action animationCompleted;
        private readonly Image[] frames;

        private int currentFrame;
        private bool disposed;

        public bool IsRunning
        {
            get { return timer.Enabled; }
        }

        public AnimationManager(
            Timer timer,
            PictureBox pictureBox,
            Action<int> frameChanged,
            Action animationCompleted)
        {
            if (timer == null)
                throw new ArgumentNullException("timer");
            if (pictureBox == null)
                throw new ArgumentNullException("pictureBox");
            if (frameChanged == null)
                throw new ArgumentNullException("frameChanged");
            if (animationCompleted == null)
                throw new ArgumentNullException("animationCompleted");

            this.timer = timer;
            this.pictureBox = pictureBox;
            this.frameChanged = frameChanged;
            this.animationCompleted = animationCompleted;

            // Интервал больше минимальных 100 мс из методички.
            this.timer.Interval = 350;
            this.timer.Tick += Timer_Tick;

            frames = CreateFrames();
        }

        /// <summary>
        /// Запускает анимацию с первого ряда.
        /// </summary>
        public void Start()
        {
            ThrowIfDisposed();

            timer.Stop();
            currentFrame = 0;
            pictureBox.Visible = true;

            ShowFrame(currentFrame);
            currentFrame++;

            timer.Start();
        }

        /// <summary>
        /// Останавливает таймер по запросу пользователя.
        /// </summary>
        public void Stop()
        {
            if (disposed)
                return;

            timer.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (currentFrame >= frames.Length)
            {
                timer.Stop();
                pictureBox.BackColor = Color.White;
                animationCompleted();
                return;
            }

            ShowFrame(currentFrame);
            currentFrame++;
        }

        private void ShowFrame(int index)
        {
            pictureBox.Image = frames[index];

            // Фон самого кадра также чередуется, поэтому мигание видно
            // даже при PictureBoxSizeMode.StretchImage.
            pictureBox.BackColor = Color.White;

            // Одновременно форма подсвечивает соответствующий ряд мест.
            frameChanged(index);
        }

        private Image[] CreateFrames()
        {
            const int frameCount = 5;
            const int width = 385;
            const int height = 54;

            Image[] result = new Image[frameCount];

            for (int row = 1; row <= frameCount; row++)
            {
                Bitmap bitmap = new Bitmap(width, height);

                using (Graphics graphics = Graphics.FromImage(bitmap))
                using (Font titleFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (Font subtitleFont = new Font("Segoe UI", 8F, FontStyle.Regular))
                using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(116, 55, 82)))
                using (SolidBrush subtitleBrush = new SolidBrush(Color.FromArgb(105, 75, 88)))
                using (SolidBrush activeBrush = new SolidBrush(Color.FromArgb(214, 94, 146)))
                using (SolidBrush inactiveBrush = new SolidBrush(Color.FromArgb(236, 218, 227)))
                using (Pen borderPen = new Pen(Color.FromArgb(230, 205, 217)))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    // Чередование фона кадров делает мигание видимым даже тогда,
                    // когда PictureBox полностью заполнен изображением.
                    graphics.Clear(row % 2 == 1
                        ? Color.FromArgb(255, 226, 238)
                        : Color.White);

                    graphics.DrawString(
                        "ПОДСВЕТКА СВОБОДНЫХ МЕСТ",
                        titleFont,
                        titleBrush,
                        10,
                        5);

                    graphics.DrawString(
                        "Проверка зала: ряд " + row + " из 5",
                        subtitleFont,
                        subtitleBrush,
                        10,
                        27);

                    // Пять индикаторов соответствуют пяти рядам кинозала.
                    for (int i = 1; i <= frameCount; i++)
                    {
                        Rectangle indicator = new Rectangle(
                            225 + (i - 1) * 29,
                            22,
                            22,
                            12);

                        graphics.FillRectangle(
                            i == row ? activeBrush : inactiveBrush,
                            indicator);

                        graphics.DrawRectangle(borderPen, indicator);
                    }
                }

                result[row - 1] = bitmap;
            }

            return result;
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException("AnimationManager");
        }

        public void Dispose()
        {
            if (disposed)
                return;

            timer.Stop();
            timer.Tick -= Timer_Tick;

            pictureBox.Image = null;

            for (int i = 0; i < frames.Length; i++)
            {
                if (frames[i] != null)
                    frames[i].Dispose();
            }

            disposed = true;
        }
    }
}
