using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace cinema
{
    /// <summary>
    /// Модуль загрузки и отображения справочных документов кинотеатра.
    /// Документы хранятся отдельно от программного кода в папке help.
    /// </summary>
    public sealed class DocumentViewer
    {
        private readonly RichTextBox viewer;
        private readonly string helpDirectory;

        public DocumentViewer(RichTextBox viewer)
        {
            if (viewer == null)
                throw new ArgumentNullException("viewer");

            this.viewer = viewer;
            helpDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "help");
        }

        public void OpenInstruction()
        {
            LoadDocument("instruction.txt");
        }

        public void OpenMovieDescriptions()
        {
            LoadDocument("movie_descriptions.txt");
        }

        public void OpenRules()
        {
            LoadDocument("return_rules.txt");
        }

        public void Close()
        {
            viewer.Visible = false;
        }

        private void LoadDocument(string fileName)
        {
            string path = Path.Combine(helpDirectory, fileName);

            try
            {
                if (!File.Exists(path))
                {
                    viewer.Text = "Документ не найден:\r\n" + path +
                        "\r\n\r\nПроверьте наличие папки help рядом с программой.";
                }
                else
                {
                    viewer.Text = File.ReadAllText(path, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                viewer.Text = "Не удалось открыть документ.\r\n\r\n" +
                    ex.Message;
            }

            viewer.Visible = true;
            viewer.SelectionStart = 0;
            viewer.SelectionLength = 0;
            viewer.ScrollToCaret();
            viewer.BringToFront();
        }
    }
}
