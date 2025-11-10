namespace SimpleQuiz
{
    class Question // Question class
    {
        public string Text { get; set; } // Question text
        public string Answer { get; set; } // Correct answer

        public Question(string text, string answer) // Constructor
        {
            Text = text;
            Answer = answer;
        }

        public bool IsCorrect(string userAnswer) // Check answer
        {
            return userAnswer.Trim().ToLower() == Answer.ToLower(); // Case-insensitive comparison // INSPIRED BY AI
        }
    }
}