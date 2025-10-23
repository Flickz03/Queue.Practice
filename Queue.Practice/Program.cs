using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queue.Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> score = new Queue<int>();
            score.Enqueue(4);
            score.Enqueue(8);
            score.Enqueue(0);
            score.Enqueue(2);
            score.Enqueue(5);
            score.Enqueue(1);
            score.Enqueue(7);
            printItems(score);
            Console.WriteLine($"\nDequeue: {score.Dequeue()}");
            Console.WriteLine($"Peek at the next item to dequeue {score.Peek()}");
            Console.WriteLine($"Dequeue: {score.Dequeue()}\n");
            Console.WriteLine("Result: ");
            printItems(score);

            Console.ReadLine();

        }
        private static void printItems(Queue<int> score)
        {
            foreach (int item in score)
            {
                Console.WriteLine($"[{item}]");

            }
        }
    }
}