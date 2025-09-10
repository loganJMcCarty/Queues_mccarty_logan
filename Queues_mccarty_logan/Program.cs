namespace Queues_mccarty_logan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game myGame = new Game(50, 49);
            
            //are the players in Queue waiting to join game
            Queue<Player> waitingToJoinQ = new Queue<Player>();

            Player p1 = new Player(100, "MMSix");
            Player p2 = new Player(100, "xXAwesomenessXx");
            Player p3 = new Player(100, "Get Good");
            Player p4 = new Player(100, "ZombieSlaya");

            p1.JoinGame(myGame, waitingToJoinQ);
            p2.JoinGame(myGame, waitingToJoinQ);
            p3.JoinGame(myGame, waitingToJoinQ);
            p4.JoinGame(myGame, waitingToJoinQ);

            //will display the list of player that are in the Queue.
            Console.WriteLine("Players in da Q:");
            foreach(Player Player in waitingToJoinQ)
            {
                Console.WriteLine(Player);
            }

            //Does a maxplayer check and will kick the extra player to Match the colifikations gor the game.
            myGame.KickPlayer();
            myGame.CheckQueue(waitingToJoinQ);

            Console.WriteLine("\nPlayers in da Q:");
            foreach (Player Player in waitingToJoinQ)
            {
                Console.WriteLine(Player);
            }
        }
    }
}
