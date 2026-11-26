using System;
using System.Diagnostics;

namespace ExamOOP
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions)
            : base(time, numberOfQuestions)
        {
        }

        public override void AddQuestion(Question question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            if (question is not MCQQuestion)
                throw new ArgumentException("Only MCQ questions are allowed in a practical exam.", nameof(question));

            base.AddQuestion(question);
        }

        public override void ShowExam()
        {
            if (Questions.Count == 0 || Questions.Count < NumberOfQuestions)
                throw new InvalidOperationException("Exam questions are not complete.");

            Stopwatch stopwatch = Stopwatch.StartNew();

            string[] userAnswers = new string[Questions.Count];
            int score = 0;
            int totalMarks = 0;

            for (int i = 0; i < Questions.Count; i++)
            {
                Question q = Questions[i];
                totalMarks += q.Mark;

                Console.Clear();
                Console.WriteLine("Practical Exam");
                Console.WriteLine($"Question {i + 1}: {q.Body}");
                Console.WriteLine($"MCQ Question:   Mark {q.Mark}");

                for (int j = 0; j < q.AnswerList.Length; j++)
                {
                    Console.WriteLine($"{j + 1}- {q.AnswerList[j].AnswerText}");
                }

                Console.WriteLine("Enter your answer ID:");
                int ansId = int.Parse(Console.ReadLine()!);
                string chosenText = q.AnswerList[ansId - 1].AnswerText;
                userAnswers[i] = chosenText;

                if (string.Equals(chosenText, q.RightAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    score += q.Mark;
                }
            }

            stopwatch.Stop();

            Console.Clear();
            Console.WriteLine("Practical Exam Results:");
            for (int i = 0; i < Questions.Count; i++)
            {
                Question q = Questions[i];
                Console.WriteLine($"Question {i + 1}: {q.Body}");
                Console.WriteLine($"Your Answer => {userAnswers[i]}");
                Console.WriteLine($"Correct Answer => {q.RightAnswer}");
            }

            Console.WriteLine($"\nYour Grade is {score} from {totalMarks}");
            Console.WriteLine($"Time = {stopwatch.Elapsed}");
            Console.WriteLine("Thank you");
        }
    }
}