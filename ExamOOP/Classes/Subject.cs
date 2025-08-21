using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ExamOOP.Classes
{
    internal class Subject : Exam
    {
        public int SubId { get; set; }
        public string SubName { get; set; }

        public int examType;

        List<int> answers = new List<int>();
        public int[]? Answers { get; set; }

        public Exam? Exam;

        public Subject(int subID,string subName)
        {
            this.SubId = subID;
            this.SubName = subName;

        }
        public void CreateExam()
        {
           
            do
            {
                Console.WriteLine("Please Enter The Type Of exam You Want 1- For Fianl Exam 2- For Practical Exam");
            }
            while (!int.TryParse(Console.ReadLine(), out examType) || (examType != 1 && examType != 2));
            if (examType == 1)
            {
                Console.WriteLine("Please Enter The Number Of Questions You Want In The Exam");
                int numberOfQuestions = Convert.ToInt32(Console.ReadLine());
                Questions[] questions = new Questions[numberOfQuestions];
                for (int i = 0; i < numberOfQuestions; i++)
                {
                    questions[i] = new MCQExam();
                    Console.WriteLine($"Enter Question {i + 1}:");
                    questions[i].Body = Console.ReadLine();
                    int mark;
                    do
                    {
                        Console.WriteLine("Please Enter The Marks of Question");

                    } while (!int.TryParse(Console.ReadLine(), out mark));
                    questions[i].Mark = mark;
                    for (int j = 0; j < 3; j++)
                    {
                        Console.WriteLine($"Enter Answer {j + 1} for Question {i + 1}:");
                        questions[i].Answer[j].AnswerText = Console.ReadLine();
                    }
                    Console.WriteLine($"Enter Correct Answer (1, 2, or 3) for Question {i + 1}:");
                    questions[i].CorrectAnswer = int.Parse(Console.ReadLine());
                }
              
                this.Questions = questions;
                this.NumberOfQuestions = numberOfQuestions;
                GetExamTime();

            }
            else if (examType == 2)
            {
                Console.WriteLine("Please Enter The Number Of Questions You Want In The Exam");
                int numberOfQuestions = Convert.ToInt32(Console.ReadLine());

                Questions[] questions = new Questions[numberOfQuestions];
                for (int i = 0; i < numberOfQuestions; i++)
                {
                    questions[i] = new TrueFalseExam();
                    Console.WriteLine($"Enter Question {i + 1}:");
                    questions[i].Body = Console.ReadLine();
                    int mark;
                    do
                    {
                        Console.WriteLine("Please Enter The Marks of Question");

                    } while (!int.TryParse(Console.ReadLine(), out mark));
                    questions[i].Mark = mark;
                    Console.WriteLine($"Enter Correct Answer (1) For True (2) For False for Question {i + 1}:");
                        questions[i].CorrectAnswer = int.Parse(Console.ReadLine());
                    
                }
                this.Questions = questions;
                this.NumberOfQuestions = numberOfQuestions;
        



            }
            else
            {
                Console.WriteLine("Invalid exam type selected.");
            }

        }

        public override void ShowExam()
        {

            Console.Clear();
            DateTime start = DateTime.Now;
            foreach (var question in Questions)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Question: {question.Body}");
                if (question is MCQExam mcqExam)
                {
                    for (int i = 0; i < mcqExam.Answer.Length; i++)
                    {
                        Console.WriteLine($"Answer {i + 1} : {question.Answer[i].AnswerText}");
                       
                    }
                    Console.WriteLine("--------------------------------------------");
                    int answer = int.Parse(Console.ReadLine());
                        answers.Add(answer);


                    Console.WriteLine("============================================");


                }

               


                //if (mcqExam.CorrectAnswer >= 1 && mcqExam.CorrectAnswer <= mcqExam.Answer.Length)
                //{
                //    Console.WriteLine($"Correct Answer: {mcqExam.Answer[mcqExam.CorrectAnswer - 1].AnswerText}");
                //}
                //else
                //{
                //    Console.WriteLine("Invalid Correct Answer for MCQ Question.");
                //}








                else if (question is TrueFalseExam trueFalseExam)
                {
                    Console.WriteLine("Answer 1: True");
                    Console.WriteLine("Answer 2: False");
                    foreach (var answer in trueFalseExam.Answer)
                    {
                        Console.WriteLine($"Answer: {answer.AnswerText}");
                    }
                    if (trueFalseExam.CorrectAnswer == 1)
                    {
                        Console.WriteLine("Correct Answer: True");
                    }
                    else if (trueFalseExam.CorrectAnswer == 2)
                    {
                        Console.WriteLine("Correct Answer: False");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Correct Answer for True/False Question.");
                    }

                }

                for(int i = 0; i < NumberOfQuestions; i++)
                {
                    int grade = 0;
                    int totalgrade = 0;
                    if(answers[i] == Questions[i].CorrectAnswer)
                    {
                        grade = Questions[i].Mark;
                        totalgrade += grade;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Your Answer is Correct, You got {grade} Marks");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Your Answer is Incorrect, You got 0 Marks");
                    }
                }
               
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Question Header: {question.Header}");
                Console.WriteLine($"Question Body: {question.Body}");
                Console.WriteLine($"Mark: {question.Mark}");
                Console.WriteLine($"Correct Answer: {question.CorrectAnswer}");
                Console.ResetColor();
                DateTime end = DateTime.Now;
                TimeSpan duration = end - start;
                Console.WriteLine($"Time taken for this question: {duration.TotalSeconds} seconds");
           
            }

        }

  
    }
}
