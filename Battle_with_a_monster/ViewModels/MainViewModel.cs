using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Battle_with_a_monster.Models;

namespace Battle_with_a_monster.ViewModels
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        private Player player;
        private Monster monster;
        private string course_of_the_game;


        //Объявление конструктора класса
        public MainViewModel() 
        {
            player = new Player(100, 100, "Василий", 8, 12, 15, 2);
            monster = new Monster(80, 80, "Злой Монстр", 9, 15);

            //Команда: Новая игра
            NewGameCommand = new Command(() => NewGame(), () => CanAct());

            //Команда: Атака игроком
            AttackCommand = new Command(() => Attack(), () => CanAct());

            //Команда: Вылечить здоровье
            HealingCommand = new Command(() => Heal(), () => CanAct());

            //Команда: Супер-атака игрока
            SuperAttackCommand = new Command(() => SuperAttack(), () => CanAct());
        }


        //Свойства
        //Свойсто для записи и чтения хода игры
        public string Course_of_the_game 
        {
            get => course_of_the_game;
            set 
            {
                if (course_of_the_game != value) 
                {
                    course_of_the_game = value;
                    OnPropertyChanged();
                }
            }
        }

        
        public bool IsAlivePlayer 
        {
            get => player.IsAlive;
        }
        public bool IsAliveMonster
        {
            get => monster.IsAlive;
        }


        public string HealthPlayer
        {
            get => $"HP: {player.Health} / {player.MaxHealth}";
        }
        public string HealthMonster
        {
            get => $"HP: {monster.Health} / {monster.MaxHealth}"; 
        }


        //public double MaxHealthPlayer
        //{
        //    get => player.MaxHealth;
        //}
        //public double MaxHealthMonster
        //{
        //    get => monster.MaxHealth;
        //}


        public string NamePlayer 
        {
            get => player.Name;
        }
        public string NameMonster
        {
            get => monster.Name;
        }

        public string StrengthPlayer 
        {
            get => $"Сила: {player.MinStrength} - {player.MaxStrength}";
        }
        public string StrengthMonster
        {
            get => $"Сила: {monster.MinStrength} - {monster.MaxStrength}";   
        }


        //public string MinStreangthPlayer
        //{
        //    get => player.MinStrength;
        //}
        //public string MinStreangthMonster
        //{
        //    get => monster.MinStrength;
        //}


        //public string MaxStreangthPlayer
        //{
        //    get => player.MaxStrength;
        //}
        //public string MaxStreangthMonster
        //{
        //    get => monster.MaxStrength;
        //}


        public int AmountOfHealthBeingRestored
        {
            get => player.AmountOfHealthBeingRestored;
        }

        public string UsingSpecialAttack 
        {
            get => player.UsingSpecialAttack;
        }


        //Свойство для прогресс бара 
        public double ProgressPlayer 
        {
            get => player.Health / player.MaxHealth;
        }
        public double ProgressMonster 
        {
            get => monster.Health / monster.MaxHealth;
        }

        //свойства только для чтения с типом данных ICommand
        public ICommand AttackCommand { get; }
        public ICommand HealingCommand { get; }
        public ICommand SuperAttackCommand { get; }
        public ICommand NewGameCommand { get; }


        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "") 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        //Метод CanAct возвращающий булево значение
        public bool CanAct() 
        {
            if (IsAlivePlayer && IsAliveMonster)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }

        private void RefreshCanExecutes() 
        {
            (AttackCommand as Command)?.ChangeCanExecute();
            (HealingCommand as Command)?.ChangeCanExecute();
            (SuperAttackCommand as Command)?.ChangeCanExecute();
        }

        public void NewGame() 
        {
            
            Course_of_the_game += "Новая битва началась!\nГерой делает ход";

            //double progressPlayer = HealthPlayer / MaxHealthPlayer;
            //double progressMonster = HealthMonster / MaxHealthMonster;
            
            RefreshCanExecutes();
            OnPropertyChanged();
        }

        public void Attack() 
        {
            int damage = player.GetAttackDamage();
            monster.TakeDamage(damage);
            Course_of_the_game += $"\nГерой {NamePlayer} атакует и наносит {damage} урона\nЗлой монстрик думает над ходом";
            //double progressPlayer = HealthPlayer / MaxHealthPlayer;
            StepMonster();
            //double progressMonster = HealthMonster / MaxHealthMonster;
            if (IsAliveMonster == false)
            {
                Course_of_the_game += $"\nПоздравляем Герой - {NamePlayer} победил! Монстр - {NameMonster} проиграл";
                OnPropertyChanged(nameof(Course_of_the_game));
            }
            else if (IsAlivePlayer == false && IsAliveMonster == false)
            {
                Course_of_the_game += $"\nНичья \nГерой - {NamePlayer} погиб! Монстр - {NameMonster} погиб!";
                OnPropertyChanged(nameof(Course_of_the_game));
            }
            else if (IsAlivePlayer == false) 
            {
                Course_of_the_game += $"\nГерой - {NamePlayer} погиб! Монстр - {NameMonster} победил";
                OnPropertyChanged(nameof(Course_of_the_game));
            }
            RefreshCanExecutes();
            OnPropertyChanged(nameof(Course_of_the_game));
        }

        public void Heal() 
        {
            if (player.Health < player.MaxHealth)
            {
                if (AmountOfHealthBeingRestored + player.Health < 100)
                {
                    player.Heal(AmountOfHealthBeingRestored);
                    Course_of_the_game += $"\nГерой {NamePlayer} восстановил {AmountOfHealthBeingRestored} здоровья";
                    OnPropertyChanged(nameof(Course_of_the_game));
                }
                else if (AmountOfHealthBeingRestored + player.Health > 100) 
                {
                    player.Heal(player.MaxHealth - player.Health);
                    Course_of_the_game += $"\nГерой {NamePlayer} восстановил {player.MaxHealth - player.Health} здоровья";
                    OnPropertyChanged(nameof(Course_of_the_game));
                }
                //StepMonster();
            }
            else 
            {
                Course_of_the_game += $"\nРано ещё лечиться, надо сначало урон получить :)";
                OnPropertyChanged(nameof(Course_of_the_game));
            }
            StepMonster();
            RefreshCanExecutes();
        }

        public void SuperAttack() 
        {
            int specialDamage = player.GetSpecialAttackDamage();
            monster.TakeDamage(specialDamage);

            Course_of_the_game += $"\nГерой {NamePlayer} использует специальную атаку и наносит {specialDamage} урона";

            //Возможно надо здесь сдлеать деактивацию кнопки "Супер-атака"


            if (IsAliveMonster == true)
            {
                StepMonster();
            }
            else if (IsAliveMonster == false) 
            {
                Course_of_the_game += $"\nПоздравляем Герой - {NamePlayer} победил! Монстр - {NameMonster} проиграл";
            }

            OnPropertyChanged();
            RefreshCanExecutes();
        }

        public void StepMonster() 
        {
            int damage = monster.GetAttackDamage();
            player.TakeDamage(damage);
            Course_of_the_game += $"\nЗлой монстр {NameMonster} атакует и наносит {damage} урона";
            RefreshCanExecutes();
            OnPropertyChanged(nameof(course_of_the_game));
        }

        
    }
}
