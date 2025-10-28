using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public class GamePlayer
    {
        public string PlayerName;
        public int Score;
        public int PlayerID;
        public static int TotalPlayer=0;
        public static int HighestScore=0;
        public static int NextID=0;
        public static GamePlayer[] newPlayers = new GamePlayer[0];

        public GamePlayer(string playerName, int score)
        {
            PlayerName = playerName;
            Score = score;
            TotalPlayer++;
            NextID++;
            PlayerID = NextID;
            if (score > HighestScore)
            {
                HighestScore = score;
            }
        }
        public void UpdateScore(int newScore)
        {
            Score = newScore;

            if (newScore > HighestScore)
                HighestScore = newScore;

        }

        GamePlayer[] Players = new GamePlayer[0];

        public void AddPlayer(GamePlayer p)
        {
            bool isexist = false;
            for(int i=0; i < Players.Length; i++)
            {
                if (p == Players[i])
                {
                    isexist = true;
                    break;
                }
            }
            if (!isexist)
            {
   
                Array.Resize(ref Players, Players.Length + 1);
                Players[^1] = p;
            }
        }

        public void RemovePlayer(GamePlayer p)
        {
            int index = -1;
            for (int i = 0; i < Players.Length; i++)
            {
                if (Players[i] == p)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
                return;

            GamePlayer[] newPlayers = new GamePlayer[Players.Length - 1];
            int k = 0;
            for (int i = 0; i < Players.Length; i++)
            {
                if (i != index)
                {
                    newPlayers[k++] = Players[i];
                }
            }

            Players = newPlayers;
            TotalPlayer--;

            
            HighestScore = 0;
            foreach (var player in Players)
            {
                if (player.Score > HighestScore)
                    HighestScore = player.Score;
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {PlayerID}, Ad: {PlayerName}, Xal: {Score}");
        }
    }
}
