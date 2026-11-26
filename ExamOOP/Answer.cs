using System;
using System.Text;

namespace ExamOOP
{
    internal class Answer 
    {
        private int _answerId;
        public int AnswerId
        {
            get { return _answerId; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("AnswerId must be a positive integer.");
                }
                _answerId = value;
            }
        }

        private string _answerText;

        public string AnswerText
        {
            get { return _answerText; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("AnswerText cannot be null or empty.");
                }
                _answerText = value;
            }
        }

        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }

    }
}
