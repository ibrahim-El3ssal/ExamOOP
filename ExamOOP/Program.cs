using System;

namespace ExamOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Subject subject = new Subject(1, "C# OOP");

                int examTypeChoice;
                while (true)
                {
                    Console.WriteLine("Enter the type of exam (1 for Practical, 2 for Final):");
                    if (int.TryParse(Console.ReadLine(), out examTypeChoice) && (examTypeChoice == 1 || examTypeChoice == 2))
                        break;
                    Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                }

                ExamType examType = examTypeChoice == 1 ? ExamType.Practical : ExamType.Final;

                Console.WriteLine("Please enter the time for the exam (30 to 180 minutes):");
                int time = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Please enter the number of questions:");
                int numQuestions = int.Parse(Console.ReadLine()!);

                subject.CreateExam(examType, time, numQuestions);

                for (int i = 0; i < numQuestions; i++)
                {
                    Console.Clear();
                    Console.WriteLine($"Enter details for question {i + 1}:");

                    int qType;
                    if (examType == ExamType.Practical)
                    {
                        qType = 1;
                    }
                    else
                    {
                        while (true)
                        {
                            Console.WriteLine("Choose question type: 1 for MCQ, 2 for True/False:");
                            if (int.TryParse(Console.ReadLine(), out qType) && (qType == 1 || qType == 2))
                                break;
                            Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                        }
                    }

                    Console.Clear();
                    Console.WriteLine("Please enter the question body:");
                    string body = Console.ReadLine()!;

                    Console.WriteLine("Please enter the question mark:");
                    int mark = int.Parse(Console.ReadLine()!);

                    if (qType == 1)
                    {
                        Console.WriteLine("Choices of Question:");
                        Answer[] choices = new Answer[4];
                        for (int c = 0; c < 4; c++)
                        {
                            Console.WriteLine($"Please enter choice number {c + 1}:");
                            string choiceText = Console.ReadLine()!;
                            choices[c] = new Answer(c + 1, choiceText);
                        }

                        Console.WriteLine("Please enter the ID of the correct answer (1 to 4):");
                        int correctId = int.Parse(Console.ReadLine()!);
                        string rightAnswer = choices[correctId - 1].AnswerText;

                        Question mcq = new MCQQuestion(
                            header: $"Question {i + 1}",
                            body: body,
                            mark: mark,
                            answerList: choices,
                            rightAnswer: rightAnswer
                        );

                        subject.SubjectExam!.AddQuestion(mcq);
                    }
                    else
                    {
                        Answer[] tfChoices =
                        {
                            new Answer(1, "True"),
                            new Answer(2, "False")
                        };

                        Console.WriteLine("Please enter the ID of the correct answer (1 for True, 2 for False):");
                        int correctId = int.Parse(Console.ReadLine()!);
                        string rightAnswer = tfChoices[correctId - 1].AnswerText;

                        Question tf = new TrueOrFalseQuestion(
                            header: $"Question {i + 1}",
                            body: body,
                            mark: mark,
                            answerList: tfChoices,
                            rightAnswer: rightAnswer
                        );

                        subject.SubjectExam!.AddQuestion(tf);
                    }
                }

                Console.Clear();
                Console.WriteLine("Do You Want To Start Exam (Y | N)");
                string? startChoice = Console.ReadLine()?.Trim();

                if (string.Equals(startChoice, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    subject.SubjectExam!.ShowExam();
                }
                else
                {
                    Console.WriteLine("Exam cancelled. Thank you.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}