using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05._13
{
    public class Aligatorok
    {
        public string name {  get; set; }
        public int age { get; set; }
        public double length { get; set; }
        public string color { get; set; }
        public string species { get; set; }
        public double weight { get; set; }
        public int foodLevel { get; set; }

        public override string ToString()
        {
            return $"{name}, {age}, {length}m, {color}, {species}, {weight}kg, {foodLevel}.";
        }

        public void Adopt(string newName = null)
        {
            if (newName != null)
            {
                name = newName;
            }
        }

        public double FightingPower()
        {
            if (age < 9)
            {
                return length * age / 0.5 * foodLevel;
            }
            else if (age < 19)
            {
                return length * age * foodLevel;
            }
            return length * age * 0.33 * foodLevel;
        }

        public int Fight(Aligatorok opponent)
        {
            foodLevel --;
            opponent.foodLevel--;
            if (this.FightingPower() == opponent.FightingPower())
            {
                return 0;
            }
            if (this.FightingPower() > opponent.FightingPower())
            {
                return 1;
            }
            return -1;
        }

        public void Feed()
        {
            if (foodLevel > 8)
            {
                foodLevel = 10;
            }
            else
            {
                foodLevel += 2;
            }
        }

        public Aligatorok(string[] data)
        {   
            this.name = data[0];
            this.age = int.Parse(data[1]);
            this.length = double.Parse(data[2].Replace('.',','));
            this.color = data[3];
            this.species = data[4];
            this.weight = double.Parse(data[5].Replace('.', ','));
            this.foodLevel = int.Parse(data[6]);

        }

        public Aligatorok(string name, int age, double length, string color, string species,double weight, int foodLevel)
        {
            this.name=name;
            this.age = age;
            this.length = length;
            this.color = color;
            this.species = species;
            this.weight = weight;
            this.foodLevel = foodLevel;
        }

        public Aligatorok()
        {
            
        }
    }
}
