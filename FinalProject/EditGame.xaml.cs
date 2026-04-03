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
using System.Windows.Shapes;

namespace FinalProject
{
    /// <summary>
    /// Interaction logic for EditGame.xaml
    /// </summary>
    public partial class EditGame : Window
    {
        GamesViewModel _gameViewModel;

        public EditGame()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this game?", "Delete Game", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                if (_gameViewModel != null && _gameViewModel.CurrentGame != null)
                {
                    _gameViewModel.DeleteGame(_gameViewModel.CurrentGame);
                    _gameViewModel.SaveData();
                }
                DialogResult = true;
            }
            else
            {
                btnDelete.IsEnabled = false;
            }
            }
        

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult= false;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _gameViewModel = DataContext as GamesViewModel;
            if (_gameViewModel != null && _gameViewModel.Mode == EditMode.Insert)
            {
                btnDelete.IsEnabled = false;
            }
        }
    }
}
