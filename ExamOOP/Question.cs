using ExamOOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExamOOP
{
    internal class Question
    {
        private string _header;
        public string Header 
        { 
            get
            {
                return _header;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("header cannot be null or empty");
                }
                _header = value;
            }
        }
        private string _body;
        public string Body { 
            get
            {
                    return _body;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("body cannot be null or empty");
                }
                _body = value;
            }
        }
        private int _mark;
        public int Mark 
        { 
            get { return _mark; }
            set
            {
               if (value > 0 )
                {
                    _mark = value; 
                }
               else
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        "Question mark must be greater than zero");
                }
            }
        }
        private Answer[] _answerList;
        public Answer[] AnswerList 
        { 
            get { return _answerList; }
            set
            {
                if (value == null )
                {
                    throw new ArgumentNullException(nameof(value));
                }
                if(value.Length == 0)
                {
                    throw new ArgumentException("Answer list cannot be empty");
                }
                foreach (var answer in value)
                {
                    if (answer is null)
                    {
                        throw new ArgumentException("Answer list cannot contain null elements.", nameof(value));
                    }
                }
                _answerList = value;    
            }

        }

        private string _rightAnswer;

        public Question(string header, string body, int mark, Answer[] answerList, string rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answerList;
            RightAnswer = rightAnswer;
        }

        public string RightAnswer
        {
            get { return _rightAnswer; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Right answer cannot be null or empty", nameof(value));
                }
                if (AnswerList == null || Array.Find(AnswerList, a => string.Equals(a.AnswerText, value, StringComparison.OrdinalIgnoreCase)) == null)
                {
                    throw new ArgumentException("Right answer must be one of the answers in AnswerList.", nameof(value));
                }
                _rightAnswer = value;
            }
        }

     


    }
}
