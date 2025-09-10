using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queues_mccarty_logan
{
    internal class Game
    {
        // is and iniger that wiil get the object for the clases      
        public int MaxPlayers { get; }

        public int CurrentPlayers { get; set; }

        public Game(int maxP, int currentP)
        {
            MaxPlayers = maxP;
            CurrentPlayers = currentP;
        }

        //if ts counts more player then the max it will kick the exra players
        //it will also display a message if the count detects no players and will display a messege 
        public void KickPlayer() 
        { 
            CurrentPlayers--;
        }

        public void CheckQueue(Queue<Player> playerQueue)
        {
            if(playerQueue.Count > MaxPlayers)
            {
                if(playerQueue.Count > 0)
                {
                    playerQueue.Dequeue();
                    CurrentPlayers++;
                }
                else
                {
                    Console.WriteLine("No players in the queue");
                }
            }
        }
    }
}
