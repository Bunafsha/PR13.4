using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    public class InteractiveCourse : Course
    {
        public int КоличествоУпражнений { get; }
        public string СистемаПроверки { get; }

        public InteractiveCourse(string название, string описание, string автор, decimal цена, int количествоУпражнений, string системаПроверки)
            : base(название, описание, автор, цена)
        {
            КоличествоУпражнений = количествоУпражнений;
            СистемаПроверки = системаПроверки;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Упражнений: {КоличествоУпражнений}, Система проверки: {СистемаПроверки}");
        }
    }
}
