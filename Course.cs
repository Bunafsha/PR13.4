using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    public class Course
    {
        public string Название { get; }
        public string Описание { get; }
        public string Автор { get; }
        public decimal Цена { get; }

        public Course(string название, string описание, string автор, decimal цена)
        {
            Название = название;
            Описание = описание;
            Автор = автор;
            Цена = цена;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Курс: {Название}, Описание: {Описание}, Автор: {Автор}, Цена: {Цена} руб.");
        }
    }
}