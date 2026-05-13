using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05._13
{
    public class Model
    {
        List<Aligatorok> all = new List<Aligatorok>();
        public Model(string filename)
        {
            all = Import(filename);
        }

        public int Count()
        {
            return all.Count;
        }

        public int CountEvenAge()
        { 
            return all.Where(aligator => aligator.age % 2 == 0).Count();
        }

        public int CountThree()
        {
            return all.Where(aligator => aligator.age % 3 == 0).Count();

        }

        public List<string> OldALigators()
        {
            return all.Where(x => x.age > 19).Select(x => x.name).ToList();
        }

        public Aligatorok StrongestAligator()
        {
            return all.OrderBy(x => x.FightingPower()).Last();
        }

        public double AvgAge()
        { 
            return all.Average(x => x.age);
        }

        public void WriteAligators()
        {
            all.OrderBy(x => x.name).ToList().ForEach(x => Console.WriteLine(x));
        }

        List<Aligatorok> Import(string filename)
        {
            List<Aligatorok> all = new List<Aligatorok>();
            try
            {
                all = File.ReadAllLines("aligators.txt").Skip(1).Select(line => line.Split(';')).Where(x => x.Length == 7).DefaultIfEmpty().Select(x => new Aligatorok(x)).ToList();
                return all;

            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
                return null;
            }

        }
    }
}
