using System;
using System.Collections.Generic;

namespace SimpleQuiz
{
    class Program
    {
        static void Main(string[] args)
        {
            int score = 0; // Initialize score

            // Create a list of questions
            List<Question> questions = new List<Question> // Initialize list of questions
            {
                new Question("What is the capital of Sweden?", "Stockholm"), // Questions recommended by AI
                new Question("How many legs does a spider have?", "8"),
                new Question("Which planet is closest to the Sun?", "Mercury")
            };

            Console.WriteLine(" Welcome to the Quiz!\n"); // Welcome message

            // Go through each question
            foreach (var question in questions) // Loop through questions // foreach loop inspired by AI
            {
                Console.Write(question.Text + " "); // Display questionq
                string answer = Console.ReadLine();

                if (question.IsCorrect(answer)) // Check if the answer is correct
                {
                    Console.WriteLine(" Correct!\n");
                    score++;
                }
                else
                {
                    Console.WriteLine($" Wrong! The correct answer is: {question.Answer}\n"); // Provide correct answer
                }
            }

            Console.WriteLine($" You got {score} points out of {questions.Count}!"); // Display final score
        }
    }
}
