using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_with_a_monster.Models
{
    internal class Player : Character
    {
        private int _amountOfHealthBeingRestored; //количество восстанавливаемого здоровья
        private int _specialAttackCoefficient; //коэффициент специальной атаки
        private bool _usingSpecialAttack; //использования специальной атаки
        
        public Player() 
        {
            _amountOfHealthBeingRestored = 0;
            _specialAttackCoefficient = 0;
            _usingSpecialAttack = false;
        }

        public Player(double newHealth, double newMaxHealth, string newName, int newMinStrength, int newMaxStrength, int amountOfHealthBeingRestored, int specialAttackCoefficient) 
            :base (newHealth, newMaxHealth, newName, newMinStrength, newMaxStrength)
        {
            _amountOfHealthBeingRestored = amountOfHealthBeingRestored;
            _specialAttackCoefficient = specialAttackCoefficient;
            _usingSpecialAttack = false;
        }

        public int AmountOfHealthBeingRestored
        {
            get
            {
                return _amountOfHealthBeingRestored;
            }
        }

        public string UsingSpecialAttack
        {
            get
            {
                if (_usingSpecialAttack == false)
                {
                    return "Есть";
                }
                else
                {
                    return "Нет";
                }

            }
        }

        public int GetSpecialAttackDamage()
        {
            if (_usingSpecialAttack == true)
            {
                return 0;
            }

            _usingSpecialAttack = true;
            return GetAttackDamage() * _specialAttackCoefficient;

        }
    }
}
