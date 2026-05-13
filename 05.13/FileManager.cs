using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05._13
{
    public class FileManager
    {
        public static List<Aligatorok> ReadFile(string filename)
        {
			try
			{
                List<Aligatorok> all = new List<Aligatorok>();
                foreach (string line in File.ReadAllLines(filename,Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(';');
                    if (temp.Length == 7) {
                        all.Add(new Aligatorok(temp));
                    }
                }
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
