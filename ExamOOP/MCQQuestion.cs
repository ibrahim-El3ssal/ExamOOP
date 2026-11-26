using System;
using System.Collections.Generic;
using System.Text;

namespace ExamOOP
{
    internal class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answerList, string rightAnswer) : base(header, body, mark, answerList, rightAnswer)
        {
        }
    }
}