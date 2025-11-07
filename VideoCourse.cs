using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    public class VideoCourse : Course
    {
        public int КоличествоВидео { get; }
        public double ОбщаяДлительность { get; }

        public VideoCourse(string название, string описание, string автор, decimal цена, int количествоВидео, double общаяДлительность)
            : base(название, описание, автор, цена)
        {
            КоличествоВидео = количествоВидео;
            ОбщаяДлительность = общаяДлительность;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Видео: {КоличествоВидео} штук, Общая длительность: {ОбщаяДлительность} ч");
        }
    }
}
