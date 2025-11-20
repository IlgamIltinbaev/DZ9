using GameInterface;
using TeamClass;

namespace BigRaceClass
{
    public class BigRace
    {
        private List<Team> _teams;
        private List<IGame> _games;
        public BigRace(List<Team> teams, List<IGame> games)
        {
            _teams = teams;
            _games = games;
        }
        public void ConductGames()
        {
            foreach (IGame game in _games)
            {
                game.Play(_teams);
            }
        }
        public void PrintResults()
        {
            Console.WriteLine("\nРезультаты:");
            foreach (Team team in _teams)
            {
                Console.WriteLine($"{team.Name}: {team.Points} очков");
            }
        }
    }
}
