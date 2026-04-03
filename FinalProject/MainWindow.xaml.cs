using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        GamesViewModel _gameViewModel;
        GameDBContext _gameDBContext;


        public MainWindow()
        {
            InitializeComponent();
            _gameDBContext = new GameDBContext();
            _gameViewModel = new GamesViewModel(_gameDBContext);

            _gameDBContext.Games.Load();
            _gameDBContext.Consoles.Load();
            _gameDBContext.Owners.Load();

            _gameViewModel.Games = _gameDBContext.Games.ToList();
            _gameViewModel.Consoles = _gameDBContext.Consoles.ToList();
            _gameViewModel.Owners = _gameDBContext.Owners.ToList();
            _gameViewModel.GameList = _gameDBContext.Games.Local.ToBindingList();
            _gameViewModel.ConsoleList = _gameDBContext.Consoles.Local.ToBindingList();
            _gameViewModel.OwnerList = _gameDBContext.Owners.Local.ToBindingList();

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            //Prevent issue where going to edit -> close -> add -> close -> back to edit but still acts as add
            _gameViewModel.CurrentGame = dgGamesList.SelectedItem as Game;
            if (_gameViewModel.CurrentGame != null)
            {
                _gameViewModel.EditGame();
                OpenEditWindow();
                _gameViewModel.SaveData();
            } else
            {
                MessageBox.Show("Select a Game to Edit");
            }
        }

        private void btnInsert_Click(object sender, RoutedEventArgs e)
        {

            _gameViewModel.InsertGame();
            OpenEditWindow();
            _gameViewModel.SaveData();
            dgGamesList.Items.Refresh();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_gameViewModel.CurrentGame != null)
            {
                if (MessageBox.Show("Delete Current Game?", "Delete?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _gameViewModel.DeleteGame(_gameViewModel.CurrentGame);
                    _gameViewModel.SaveData();
                    dgGamesList.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a Game to Delete");
            }
            
        }

        private void btnAddOwner_Click(object sender, RoutedEventArgs e)
        {
            _gameViewModel.InsertOwner();
            OpenOwnerWindow();
            _gameViewModel.SaveData();
            dgGamesList.Items.Refresh();
        }

        private void btnAddConsole_Click(object sender, RoutedEventArgs e)
        {
            _gameViewModel.InsertConsole();
            OpenConsoleWindow();
            
            _gameViewModel.SaveData();
            dgGamesList.Items.Refresh();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.DataContext = _gameViewModel;
        }

        private void OpenEditWindow()
        {
            EditGame mainEdit = new EditGame();
            mainEdit.Owner = this;
            mainEdit.DataContext = _gameViewModel;
            if (mainEdit.ShowDialog() == false)
            {
                _gameViewModel.CancelChanges();
                dgGamesList.Items.Refresh();
            }
        }

        private void OpenOwnerWindow()
        {
            AddOwner ownerEdit = new AddOwner();
            ownerEdit.Owner = this;
            ownerEdit.DataContext = _gameViewModel;
            
            if (ownerEdit.ShowDialog() == false)
            {
                _gameViewModel.CancelChanges();
                dgGamesList.Items.Refresh();
            }

        }

        private void OpenConsoleWindow()
        {
            AddConsole consoleEdit = new AddConsole();
            consoleEdit.Owner = this;
            consoleEdit.DataContext = _gameViewModel;

            if (consoleEdit.ShowDialog() == false)
            {
                _gameViewModel.CancelChanges();
                dgGamesList.Items.Refresh();
            }

        }


    }
}
    
