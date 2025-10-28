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

namespace Inlammning3
{
    /// <summary>
    /// Interaction logic for PlayQuizzView.xaml
    /// </summary>
    public partial class PlayQuizzView : UserControl
    {
        public PlayQuizzViewModel ViewModel { get; set; }
        public PlayQuizzView()
        {
            InitializeComponent();
            ViewModel = new PlayQuizzViewModel();
            DataContext = ViewModel;
        }

        public void AnswerButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int selectedIndex = int.Parse(button.Tag.ToString());
            ViewModel.NextQuestion (selectedIndex);
        }

        
    }
}