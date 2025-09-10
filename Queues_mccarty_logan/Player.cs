using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queues_mccarty_logan
{
    internal class Player
    {
       //will get the players gamertag and health deatials
        public int Health { get; set; }

        public string GamerTag { get; }

        public Player(int healthParam, string nameParam) 
        { 
            Health = healthParam;
            GamerTag = nameParam;
        }

       //joins the players in the Q to the game
        public void JoinGame(Game game, Queue<Player> queue)
        {
            if(game.CurrentPlayers == game.MaxPlayers)
            {
                queue.Enqueue(this);
            }
            else
            {
                Console.WriteLine("Joining Game!");
                game.CurrentPlayers++;
            }
        }

       //will return and print out there gamer tag
        public override string ToString()
        {
            return GamerTag;
        }
    }
}
