using ExamOOP.Classes;
using System;
using System.Timers;

class Program
{


    static void Main(string[] args)
    {
        Subject subject = new Subject(1, "OOP");
        subject.CreateExam();
        Console.WriteLine("Do you Want Start The Exam? Y/N");
        string? answer = Console.ReadLine();
        if (answer?.ToUpper() == "Y")
        {
            subject.ShowExam();
        }
        else
        {
            Console.WriteLine("Exam Cancelled");
            return;
        }
    }



}