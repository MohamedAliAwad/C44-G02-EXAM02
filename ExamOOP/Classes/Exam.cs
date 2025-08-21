using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ExamOOP.Classes
{
    internal abstract class Exam
    {
        public int timer { get; set; }
        public int NumberOfQuestions { get; set; }
        public Questions[]? Questions { get; set; }
     

        public static int secondscount = 0;
        public abstract void ShowExam();

        public  void GetExamTime()
        {
            int second = 1000;
            System.Timers.Timer timer = new System.Timers.Timer(second);

            timer.Start();
            timer.Enabled = true;

            timer.Elapsed += Timercount;
            timer.Interval = second;
            Console.WriteLine($"Timer stopped after {secondscount * 60} Mintus : {secondscount} Scound");

        }

        protected  void Timercount(object? sender, ElapsedEventArgs e)
        {
            secondscount++; 
        }
    }
}
