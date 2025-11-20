using GameInterface;
using TeamClass;
namespace GameClass
{
    public class BeachGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Пляж'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class MousetrapGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Мышеловка'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class SeaGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Море'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class FishingGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Рыбалка'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class PostmenGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Почтальоны'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class HillGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Горка'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
    public class DragonGame : IGame
    {
        public void Play(List<Team> teams)
        {
            Console.WriteLine("Команды участвуют в игре 'Драконы'");
            foreach (Team team in teams)
                team.Points += new Random().Next(0, 6);
        }
    }
}
