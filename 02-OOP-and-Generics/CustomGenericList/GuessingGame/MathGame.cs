namespace GuessingGame
{
    public class MathGame
    {
        int input = 0;
        int correctCount = 0;
        double evaluation = 0;

        static bool EvaluatePerformance(double evaluation)
        {
            //evaluation = (double)(correctCount / 5) * 100;
            if (evaluation >= 50)
            {
                Console.WriteLine($"Great,your scoure is {evaluation}% less than succes scoure");
                return true;
            }
            else
            {
                Console.WriteLine($"try again, your scoure is {evaluation}% less than succes scoure");
                return false;
            }
        }

        static bool AskToContinue()
        {
            while (true)
            {
                Console.WriteLine("let`s go to next level");
                Console.WriteLine("let`s go to next level, Ary you ready? (y/n)");
                char choice = '\0';
                while (!char.TryParse(Console.ReadLine(), out choice))
                    Console.WriteLine("Ooops, Enter a vlalid input");

                if (choice == 'y')
                {
                    Console.Clear();
                    return true;
                }
                else if (choice == 'n')
                    return false;
            }
        }

        public bool PlayLevel(IGameLevel level)
        {

            Console.WriteLine("Welcome in Easy level");


            for (int i = 0; i < level.Questions.Count; i++)
            {
                Console.Write($"what is {level.Questions[i]}: ");
                while (!int.TryParse(Console.ReadLine(), out input))
                    Console.WriteLine("Ooops, Enter a vlalid input");
                if (level.Answers[i] == input)
                {
                    Console.WriteLine("Correct!");
                    correctCount++;
                }
                else
                    Console.WriteLine("Wrong!");
            }
            evaluation = (double)(correctCount / 5) * 100;
            bool isSucces = EvaluatePerformance(evaluation);
            if (isSucces)
            {
                AskToContinue();
            }
            else
            {
                return false;
            }
            return isSucces;
        }

        #region EasyLevelMethod
        //public static void EasyLeevel()
        //{

        //    Console.WriteLine("Welcome in Easy level");
        //    EasyLevel easyLevel = new EasyLevel();
        //    int input = 0;
        //    int correctCount = 0;
        //    float evaluation = 0;
        //    for (int i = 0; i < easyLevel.Questions.Count; i++)
        //    {
        //        Console.Write($"what is {easyLevel.Questions[i]}: ");
        //        while (!int.TryParse(Console.ReadLine(), out input) || easyLevel.Answers[i] != input)
        //            Console.WriteLine("Ooops, Enter a vlalid input");

        //        Console.WriteLine("Correct!");
        //        correctCount++;
        //    }
        //    evaluation = (correctCount / 5) * 100;
        //    if (evaluation > 50)
        //    {
        //        Console.WriteLine($"Great,your scoure is {evaluation}% less than succes scoure");
        //        Console.WriteLine("let`s go to next level");
        //        Console.WriteLine("let`s go to next level, Ary you ready? (y/n)");
        //        char choice = '\0';
        //        while (!char.TryParse(Console.ReadLine(), out choice))
        //            Console.WriteLine("Ooops, Enter a vlalid input");

        //        if (choice == 'y')
        //        {
        //            Console.Clear();
        //            NextLevel();
        //        }
        //        else if (choice == 'n')
        //            return;
        //    }
        //    else
        //    {
        //        Console.WriteLine($"try again, your scoure is {evaluation}% less than succes scoure");
        //        EasyLeevel();
        //    }
        //}


        #endregion

        #region MeduimLevelMethod 
        public static void NextLevel()
        {
            Console.WriteLine("Welcome in Meduim level");
            NextLevel nextLevel = new NextLevel();
            int input = 0;
            bool isValid;
            int correctCount = 0;
            float evaluation = 0;
            for (int i = 0; i < nextLevel.Questions.Count; i++)
            {
                Console.Write($"what is {nextLevel.Questions[i]}: ");
                isValid = int.TryParse(Console.ReadLine(), out input);
                while (!isValid || nextLevel.Answers[i] != input)
                {
                    Console.WriteLine("Ooops, Enter a vlalid input");
                    isValid = int.TryParse(Console.ReadLine(), out input);
                }
                Console.WriteLine("Correct!");
                correctCount++;
            }
            evaluation = (float)(correctCount / nextLevel.Questions.Count) * 100;
            if (evaluation > 50)
            {
                Console.WriteLine($"Great,your scoure is {evaluation}% less than succes scoure");
                Console.WriteLine("you are a hero");
                return;
            }
        }

        #endregion

        public void Start()
        {
            Console.WriteLine("Welcome in Guessing Game...");
            Console.WriteLine("let`s begin!");
            IGameLevel[] levels =
{
                new EasyLevel(),
                new NextLevel()
            };

            foreach (IGameLevel level in levels)
            {
                bool passed = false;

                while (!passed)
                {
                    //double evaluation = PlayLevel(level);

                    passed = EvaluatePerformance(evaluation);

                    if (!passed)
                    {
                        Console.WriteLine("Try the level again.");
                    }
                }

                if (level != levels[^1])
                {
                    if (!AskToContinue())
                        break;
                }
            }

            Console.WriteLine("Thanks for playing!");
        

    }


    }
}



