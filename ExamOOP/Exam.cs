using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ExamOOP
{
    internal abstract class Exam
    {
        private int _time;
        public int Time
        {
            get
            {
                return _time;
            }
            set
            {
                if (value >= 30 && value <= 180)
                {
                    _time = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        "Exam time must be between 30 and 180 minutes");
                }
            }
        }
        private int _numberOfQuestions;
        public int NumberOfQuestions
        {
            get
            {
                return _numberOfQuestions;
            }
            set
            {
                if (value > 0)
                {
                    _numberOfQuestions = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        "Number of questions must be greater than zero");
                }
            }
        }
        protected List<Question> Questions { get; } = new List<Question>();

        protected Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
        }

        public virtual void AddQuestion(Question question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));
            else if (Questions.Count >= NumberOfQuestions)
                throw new InvalidOperationException("Cannot add more questions than the specified number of questions for the exam.");
            Questions.Add(question);
        }

        public abstract void ShowExam();
    }
}