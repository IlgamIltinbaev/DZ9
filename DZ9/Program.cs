using BigRaceClass;
using GameClass;
using GameInterface;
using TeamClass;
namespace Latypova
{
    class Program
    {
        static void Main()
        {
            List<Team> teams = new List<Team>
            {
                new Team("Россия"),
                new Team("Франция"),
                new Team("Китай"),
                new Team("Казахстан")
            };
            List<IGame> games = new List<IGame>
            {
                new BeachGame(),
                new MousetrapGame(),
                new SeaGame(),
                new FishingGame(),
                new PostmenGame(),
                new HillGame(),
                new DragonGame()
            };
            BigRace bigRace = new BigRace(teams, games);
            bigRace.ConductGames();
            bigRace.PrintResults();
        }
    }
}