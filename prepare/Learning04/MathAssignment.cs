using System;

namespace Learning04{
    public class  MathAssignment : Assignment
    {
        private string _textbookSection;
        private string _problems;
        public MathAssignment(string name, string topic, string txtb, string problems) : base(name, topic)
        {
            _textbookSection = txtb;
            _problems = problems;
        }
        public string GetHomeworkList()
        {
            return "Textbook Section: " + _textbookSection + "\nProblems: " + _problems;
        }
    }
}