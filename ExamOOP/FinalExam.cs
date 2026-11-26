using System;
using System.Diagnostics;

namespace ExamOOP
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions)
            : base(time, numberOfQuestions)
        {
        }
        public override void AddQuestion(Question question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            if (question is not (MCQQuestion or TrueOrFalseQuestion))
                throw new ArgumentException("Invalid question type for final exam.", nameof(question));

            base.AddQuestion(question);
        }

        public override void ShowExam()
        {
            if (Questions.Count == 0 || Questions.Count < NumberOfQuestions)
                throw new InvalidOperationException("Exam questions are not complete.");

            Console.Clear();
            Console.WriteLine("Final Exam");

            Stopwatch stopwatch = Stopwatch.StartNew();

            string[] userAnswers = new string[Questions.Count];
            int score = 0;
            int totalMarks = 0;

            for (int i = 0; i < Questions.Count; i++)
            {
                Question q = Questions[i];
                totalMarks += q.Mark;

                Console.WriteLine($"Question {i + 1}: {q.Body}");
                if (q is MCQQuestion)
                {
                    Console.WriteLine($"MCQ Question:   Mark {q.Mark}");
                }
                else if (q is TrueOrFalseQuestion)
                {
                    Console.WriteLine($"True | False Question:  Mark {q.Mark}");
                    Console.WriteLine($"True/False Question: {q.Body})");
                }

                for (int j = 0; j < q.AnswerList.Length; j++)
                {
                    Console.WriteLine($"{j + 1}- {q.AnswerList[j].AnswerText}");
                }

                int ansId;
                while (true)
                {
                    Console.WriteLine("Enter your answer ID:");
                    if (int.TryParse(Console.ReadLine(), out ansId) && ansId >= 1 && ansId <= q.AnswerList.Length)
                        break;
                    Console.WriteLine($"Invalid input. Enter a number from 1 to {q.AnswerList.Length}.");
                }

                string chosenText = q.AnswerList[ansId - 1].AnswerText;
                userAnswers[i] = chosenText;

                if (string.Equals(chosenText, q.RightAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    score += q.Mark;
                }
            }

            stopwatch.Stop();

            Console.Clear();
            Console.WriteLine("Final Exam Results:");
            for (int i = 0; i < Questions.Count; i++)
            {
                Question q = Questions[i];
                Console.WriteLine($"Question {i + 1}: {q.Body}");
                Console.WriteLine($"Your Answer => {userAnswers[i]}");
                Console.WriteLine($"Correct Answer => {q.RightAnswer}");
                Console.WriteLine();
            }

            Console.WriteLine($"Your Grade is {score} from {totalMarks}");
            Console.WriteLine($"Time = {stopwatch.Elapsed}");
            Console.WriteLine("Thank you");
        }
    }
}