using System;

namespace Battle_System
{
    internal class Unit
    {
        private int currentHp;
        private int maxHp;
        private int attackPower;
        private int healPower;
        private string unitName;

        public int Hp { get { return currentHp; } }
        public string UnitName { get { return unitName; } }            
        public bool IsDead { get { return currentHp <= 0; } }            

        public Unit(int maxHp, int attackPower, int healPower, string unitName)
        {
            this.maxHp = maxHp;
            this.currentHp = maxHp;
            this.attackPower = attackPower;
            this.healPower = healPower;
            this.unitName = unitName;
        }

        public void Attack(Unit unitToAttack)
        {
            // use Random.Shared to avoid null and seed-collision issues
            double rng = Random.Shared.NextDouble();
            rng = rng / 2.0 + 0.75;
            int randDamage = (int)(attackPower * rng);
            unitToAttack.TakeDamage(randDamage);
            Console.WriteLine(unitName + " attacks " + unitToAttack.unitName + " and deals " + randDamage + " damage!");
        }

        public void TakeDamage(int damage)
        {
            currentHp -= damage;
            if (currentHp < 0) currentHp = 0;

            if(IsDead)
                Console.WriteLine(UnitName + " has been defeated!");
        }

        public void Heal()
        {
            double rng = Random.Shared.NextDouble();
            rng = rng / 2 + 0.75f;
            int heal = (int)(rng * healPower);
            currentHp = heal + currentHp > maxHp? maxHp : currentHp + heal;
            Console.WriteLine(UnitName + " heals " + heal);
        }




    }
}
