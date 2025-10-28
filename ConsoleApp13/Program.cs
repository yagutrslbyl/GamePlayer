using ConsoleApp13;
using System.ComponentModel;
using System.Globalization;

Console.WriteLine("1.Add Player");
Console.WriteLine("2. Update Player's Score");
Console.WriteLine("3.Remove Player");
Console.WriteLine("4. Display Info");
int choice = Convert.ToInt32(Console.ReadLine());
switch (choice) 
{ 
    case 1:
    {
            Console.WriteLine("Creat new Player");
            string PlayerName = Console.ReadLine();
            int score = Convert.ToInt32(Console.ReadLine());
            new GamePlayer(PlayerName, score);
            
        break;
    }
    case 2:
        {
            Console.WriteLine("Write Id");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Write New Score.");
            int score = Convert.ToInt32(Console.ReadLine());
            for(int i=0; i<GamePlayer.newPlayers.Length; i++)
            {
                if (id == i)
                {
                    GamePlayer.newPlayers[i].UpdateScore(score);
                }
            }
            break;
        }
    case 3:
        {
            Console.WriteLine("silinecek oyuncunun id-sini daxil et");
            int Sil_Id = Convert.ToInt32(Console.ReadLine());
            for(int i=0; i<GamePlayer.newPlayers.Length; i++)
            {
                if (Sil_Id == i)
                {
                    GamePlayer.RemovePlayer(GamePlayer.newPlayers[i]);
                }
            }
           
            break;
        }
    case 4:
        {
            foreach(GamePlayer item in GamePlayer.newPlayers)
            {
                item.DisplayInfo();
                
            }
            break;
        }

}