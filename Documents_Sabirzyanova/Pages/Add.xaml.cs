using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Documents_Sabirzyanova.Classes;
using Documents_Sabirzyanova.Models;
using Microsoft.Win32;
using System.IO;

namespace Documents_Sabirzyanova.Pages
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        public Document Document;
        public string s_src = "";
        public Add(Document Document = null)
        {
            InitializeComponent();
            if (Document != null)
            {
                this.Document = Document;
                if (File.Exists(Document.Src))
                {
                    s_src = Document.Src;
                    src.Source = new BitmapImage(new Uri(s_src));
                }
                tbName.Text = this.Document.Name;
                tbUser.Text = this.Document.User;
                tbCode.Text = this.Document.IdDocument.ToString();
                tbDate.Text = this.Document.Date;
                tbStatus.SelectedIndex = this.Document.Status;
                tbDirection.Text = this.Document.Direction;
                btnAdd.Content = "Изменить";
            }
        }
        private void Back(object sender, RoutedEventArgs e) =>
            MainWindow.init.OpenPages(MainWindow.pages.main);
        private void SelectImage(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "PNG (*.png)|*.png|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.ShowDialog();
            if (openFileDialog.FileName != "")
            {
                src.Source = new BitmapImage(new Uri(openFileDialog.FileName));
                s_src = openFileDialog.FileName;
            }
        }
        private void AddDocument(object sender, RoutedEventArgs e)
        {
            if (s_src.Length == 0)
            {
                MessageBox.Show("Выберите изображение");
                return;
            }
            if (tbName.Text.Length == 0)
            {
                MessageBox.Show("Укажите наименование");
                return;
            }
            if (tbUser.Text.Length == 0)
            {
                MessageBox.Show("Укажите ответственного");
                return;
            }
            int codeDocument;
            if (!int.TryParse(tbCode.Text, out codeDocument))
            {
                MessageBox.Show("Укажите код документа числом");
                return;
            }
            if (tbDate.Text.Length == 0)
            {
                MessageBox.Show("Укажите дату поступления");
                return;
            }
            if (tbStatus.Text.Length == 0)
            {
                MessageBox.Show("Укажите статус");
                return;
            }
            if (tbDirection.Text.Length == 0)
            {
                MessageBox.Show("Укажите направление");
                return;
            }
            if (Document == null)
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.Src = s_src;
                newDocument.Name = tbName.Text;
                newDocument.User = tbUser.Text;
                newDocument.IdDocument = codeDocument;
                newDocument.Date = tbDate.Text;
                newDocument.Status = tbStatus.SelectedIndex;
                newDocument.Direction = tbDirection.Text;
                newDocument.Save();
                MessageBox.Show("Документ добавлен.");
            }
            else
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.Id = Document.Id;
                newDocument.Src = s_src;
                newDocument.Name = tbName.Text;
                newDocument.User = tbUser.Text;
                newDocument.IdDocument = codeDocument;
                newDocument.Date = tbDate.Text;
                newDocument.Status = tbStatus.SelectedIndex;
                newDocument.Direction = tbDirection.Text;
                newDocument.Save(true);
                MessageBox.Show("Документ изменён.");
            }
            MainWindow.init.AllDocuments = new DocumentContext().AllDocuments();
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }
    }
}
