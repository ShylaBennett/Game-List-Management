using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FinalProject
{
    public enum EditMode
    {
        Edit,
        Insert
    }
    public class GamesViewModel
    {
        GameDBContext _dbContext;

        public List<Game> Games { get; set; }
        public List<Console> Consoles { get; set; }
        public List<Owner> Owners { get; set; }

        public BindingList<Game> GameList { get; set; }
        public BindingList<Console> ConsoleList { get; set; }
        public BindingList<Owner> OwnerList { get; set; }

        public Game CurrentGame { get; set; }
        public Owner CurrentOwner { get; set; }
        public Console CurrentConsole { get; set; }

        public EditMode Mode;

        public GamesViewModel(GameDBContext context)
        {
            _dbContext = context;
        }
        public void EditGame()
        {
            //possible issue
            Mode = EditMode.Edit;
        }

        public void InsertGame()
        {
            Mode = EditMode.Insert;
            CurrentGame = new Game();
            _dbContext.Games.Add(CurrentGame);

        }

        public void InsertOwner()
        {
            //loadData();
            Mode = EditMode.Insert;
            CurrentOwner = new Owner();
            _dbContext.Owners.Add(CurrentOwner);

        }

        public void InsertConsole()
        {
            //loadData();
            Mode = EditMode.Insert;
            CurrentConsole = new Console();
            _dbContext.Consoles.Add(CurrentConsole);

        }

        public void SaveData()
        {
            if (_dbContext.ChangeTracker.HasChanges())
            {
                _dbContext.SaveChanges();
            }
        }

        public void CancelChanges()
        {
            if (Mode == EditMode.Edit)
            {
                _dbContext.Entry(CurrentGame).Reload();

            }
            else if (Mode == EditMode.Insert)
            {
                _dbContext.Remove(CurrentGame);

            }
        }

        public void DeleteGame(Game game)
        {
            _dbContext.Remove(game);
        }
    }
}

