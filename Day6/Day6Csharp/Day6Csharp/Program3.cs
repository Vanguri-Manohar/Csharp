using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class Player
    {
        public int Score { get; set; }
    }
    class Program3
    {
        static void Main()
        {
            Player score1 = new Player();
            Player score2 = new Player();

            //Console.WriteLine($"The score is equal{score1==score2}");
            //Console.WriteLine($"The score is equal  {score1.Equals(score2)}");

            //Console.WriteLine($"The score is equal {Object.ReferenceEquals(score1,score2)}");

            Console.WriteLine("--------------------------------");

            Console.WriteLine("Enter the Score1");
            score1.Score = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Score2");
            score2.Score = int.Parse(Console.ReadLine());

            Console.WriteLine($"score1==score2 :{score1.Score == score2.Score}"); //true
            Console.WriteLine($"score1.Equals(score2) :{score1.Score.Equals(score2.Score)}");
            Console.WriteLine(Object.ReferenceEquals(score1.Score, score2.Score));
            Console.WriteLine(score1.Score.CompareTo(score2.Score));

            Console.ReadLine();


        }
    }
}
