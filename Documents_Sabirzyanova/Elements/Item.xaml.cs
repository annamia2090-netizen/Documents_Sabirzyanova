using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace Documents_Sabirzyanova.Elements
{
    /// <summary>
    /// Логика взаимодействия для Item.xaml
    /// </summary>
    public partial class Item : UserControl
    {
        DocumentContext Document;
        public Item(DocumentContext Document)
        {
            InitializeComponent();
            img.Source = new BitmapImage(new Uri(Document.Src));
            lName.Content = Document.Name;
            lUser.Content = $"Ответственный: {Document.User}";
            lCode.Content = $"Код документа: {Document.IdDocument}";
            lDate.Content = $"Дата поступления {Document.Date}";
            lStatus.Content = Document.Status == 0 ? "Статус: входящий" : "Статус: исходящий";
            lDirection.Content = "Направление: " + Document.Direction;
            this.Document = Document;
        }
        private void EditDocument(object sender, RoutedEventArgs e)
        {
            MainWindow.init.frame.Navigate(new Pages.Add(Document));
        }
        private void DeleteDocument(object sender, RoutedEventArgs e)
        {
            Document.Delete();
            MainWindow.init.AllDocuments = new DocumentContext().AllDocuments();
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }
    }
}
