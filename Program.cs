using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    class Program
    {
        static void Main()
        {
            Course video = new VideoCourse("Видео курс C#", "Программирование на C#", "Иван Иванов", 2500, 20, 15.5);
            Course text = new TextCourse("Текстовый курс Python", "Изучение Python", "Мария Петрова", 1800, 10, 50);
            Course interactive = new InteractiveCourse("Интерактивный курс JavaScript", "Практика JavaScript", "Анна Смирнова", 3000, 25, "Автоматическая проверка");

            video.Display();
            Console.WriteLine();
            text.Display();

            Console.WriteLine();
            interactive.Display();
        }
    }
}