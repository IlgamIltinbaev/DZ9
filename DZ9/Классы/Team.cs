using GameInterface;
namespace TeamClass
{
    public class Team
    {
        public string Name { get; set; }
        public int Points { get; set; }
        public Team(string name)
        {
            Name = name;
            Points = 0;
        }
    }
}
