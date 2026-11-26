using System;
using System.Collections.Generic;
using System.Text;

namespace ExamOOP
{
    internal class Subject
    {
        private int _subjectId;
        public int SubjectId 
        { 
            get { return _subjectId; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("SubjectId must be greater than 0.");
                }
                _subjectId = value;
            }
        }

        private string _subjectName;
        public string SubjectName
        {
            get { return _subjectName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("SubjectName cannot be null or empty." , nameof(value));
                }
                _subjectName = value;
            }
        }
        
        public Exam SubjectExam { get; private set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }
        public void CreateExam(ExamType examType, int time, int numberOfQuestions)
        {
            if (!Enum.IsDefined(typeof(ExamType), examType))
            {
                throw new ArgumentOutOfRangeException(nameof(examType), "Invalid exam type.");
            }

            SubjectExam = examType switch
            {
                ExamType.Practical => new PracticalExam(time, numberOfQuestions),
                ExamType.Final => new FinalExam(time, numberOfQuestions),
                _ => throw new ArgumentOutOfRangeException(nameof(examType), "Invalid exam type.")
            };
        }


    }
}
