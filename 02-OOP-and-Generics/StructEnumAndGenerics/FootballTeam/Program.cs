namespace FootballTeam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome in The Egyption Legue..");
            int teamNum = 0;
            Console.Write("Enter The Number of Football Teams:  ");
            bool isValid = int.TryParse(Console.ReadLine(), out teamNum);
            if(!isValid)
            {
                Console.WriteLine("Enter a valid value");
                return;
            }
            List<Team> teams = new List<Team>(teamNum);

            InputTeamData(teams,teamNum);
            DisplayTeamDatat(teams);
            DisplayWinner(teams);


        }

        static string CalculateWinnerTeam(List<Team>Teams)
        {
            string WinnerName = "";
            int Winner = 0;

            foreach (var item in Teams)
            {
                if (item.TotalPoint() > Winner)
                {
                    Winner = item.TotalPoint();
                    WinnerName = item.Name;
                }
            }
            return WinnerName;
        }
        static void InputTeamData(List<Team>teams, int teamCount)
        {
            Console.Clear();
            for (int i = 0; i < teamCount; i++)
            {
                Team team = new Team();

                Console.Write("Insert Team name: ");
                team.Name = Console.ReadLine();

                Console.Write($"Insert Id Team #{i + 1}: ");
                team.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Win numbers: ");
                team.Win = int.Parse(Console.ReadLine());

                Console.Write("Enter Lose numbers: ");
                team.Lose = int.Parse(Console.ReadLine());

                Console.Write("Enter Draw numbers: ");
                team.Draw = int.Parse(Console.ReadLine());
                teams.Add(team);
            }
        }

        static void DisplayTeamDatat(List<Team> teams)
        {
            foreach (var item in teams)
            {
                Console.WriteLine(item.ToString());
                Console.WriteLine("*********************************");
            }
        }

        static void DisplayWinner(List<Team> teams)
        {
            Console.WriteLine("***************************");
            Console.WriteLine($"Winner: {CalculateWinnerTeam(teams)}");
            Console.WriteLine("***************************");
        }
    }
}
