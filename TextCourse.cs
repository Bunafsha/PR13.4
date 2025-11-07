using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    public class TextCourse : Course
    {
        public int КоличествоГлав { get; }
        public int ОбъемТекста { get; }

        public TextCourse(string название, string описание, string автор, decimal цена, int количествоГлав, int объемТекста)
            : base(название, описание, автор, цена)
        {
            КоличествоГлав = количествоГлав;
            ОбъемТекста = объемТекста;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Глав: {КоличествоГлав}, Объем текста: {ОбъемТекста} тыс. слов");
        }
    }
}
