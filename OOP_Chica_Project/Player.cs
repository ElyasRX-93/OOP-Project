using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Chica_Project
{
    public class Player : Entity
    {
        public int energy { get; private set; } = 100;

        public int energy_Max { get; private set; } = 100;

        public int diamonds { get; private set; } = 0;

        public int lives { get; private set; } = 3;

        public bool useDiamonds { get; private set; } = false;

        public Direction direction { get; private set; } = Direction.NONE;

        public IState state { get; private set; } = NormalState.Instance;

        public Player(int row, int column) : base(row, column) { }

        public void Heal(int energy, int energy_Max)
        {
           
            energy = energy_Max;
            
        }

        public void LoseLife(int lives)
        {
            lives--;
            
            if (lives <= 0)
            {
               // return GameOver();
            }
            else
            {
                Heal(100,100);
            }
        }

        public void LoseEnergy (int damage)
        {
            energy -= damage;

            if (energy <= 0)
            {
                LoseLife(lives);
            }
        }


        public void OpenDoor(Entity entity)
        {
            if(entity is Item && Item.Type == ItemType.Door)
            {
                if(diamonds > 0 && useDiamonds)
                {
                    diamonds--;
                    RemoveEntity(Item.Row, Item.Collum)
                }
            }
        }


    }
}
