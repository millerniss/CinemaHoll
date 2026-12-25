using System;
using System.IO;
using System.Media;

namespace cinema
{
    /// <summary>
    /// Воспроизводит приветственный звук, сигнал успешной операции
    /// и сигнал ошибки. WAV-файлы находятся в папке media.
    /// </summary>
    public sealed class AudioNotifier : IDisposable
    {
        private readonly SoundPlayer welcomePlayer;
        private readonly SoundPlayer successPlayer;
        private readonly SoundPlayer errorPlayer;
        private bool disposed;

        public AudioNotifier()
        {
            string mediaDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "media");

            welcomePlayer = LoadPlayer(
                Path.Combine(mediaDirectory, "welcome.wav"));
            successPlayer = LoadPlayer(
                Path.Combine(mediaDirectory, "success.wav"));
            errorPlayer = LoadPlayer(
                Path.Combine(mediaDirectory, "error.wav"));
        }

        public void PlayWelcome()
        {
            Play(welcomePlayer, SystemSounds.Asterisk);
        }

        public void PlaySuccess()
        {
            Play(successPlayer, SystemSounds.Asterisk);
        }

        public void PlayError()
        {
            Play(errorPlayer, SystemSounds.Hand);
        }

        private SoundPlayer LoadPlayer(string path)
        {
            if (!File.Exists(path))
                return null;

            SoundPlayer player = null;

            try
            {
                player = new SoundPlayer(path);
                player.Load();
                return player;
            }
            catch
            {
                if (player != null)
                    player.Dispose();

                return null;
            }
        }

        private void Play(SoundPlayer player, SystemSound fallback)
        {
            if (disposed)
                return;

            try
            {
                if (player != null)
                    player.Play();
                else
                    fallback.Play();
            }
            catch
            {
                try
                {
                    fallback.Play();
                }
                catch
                {
                    // Звуковая ошибка не должна останавливать работу кассы.
                }
            }
        }

        public void Dispose()
        {
            if (disposed)
                return;

            StopAndDispose(welcomePlayer);
            StopAndDispose(successPlayer);
            StopAndDispose(errorPlayer);
            disposed = true;
        }

        private static void StopAndDispose(SoundPlayer player)
        {
            if (player == null)
                return;

            try
            {
                player.Stop();
                player.Dispose();
            }
            catch
            {
                // Освобождение аудиоресурсов не должно мешать закрытию формы.
            }
        }
    }
}
