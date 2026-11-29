using System.ComponentModel;

namespace FootballTeam
{
    struct Team
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; }
        public int Win { get; set; }
        public int Draw { get; set; }
        public int Lose { get; set; }
        #endregion

        #region Methods
        public int TotalPoint()
        {
            return Win + Draw;
        }

        public void HirePlayer()
        {

        }

        public void Print()
        {

        }
        #endregion
        public override string ToString()
        {
            return $"Team Id: {Id}\nTeam Name: {Name}\n" +
                $"Win: {Win}\nDraw: {Draw}\nLose: {Lose}\n" +
                $"Total Points: {(Win*3)+Draw}";
        }



    }
}
