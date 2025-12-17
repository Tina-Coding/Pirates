using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IslaTortuga
{
    public class Pirate
    {
       

        public Parrot PiratesParrot { get; set; } // Hämtar objektet Parrot in i Pirat-klassen och skapar en property

        public string Name { get; set; }


        public int Rank { get; set; }


        public int YearStarted { get; set; }

        public string Title => GetTitle(Rank); // Skickar in Rank-värdet i metoden Ranking för att sätta en titel beroende på ranking. 

        public Pirate()
        {
            
        }
        /// <summary>
        /// Konstruktor som inte tar emot parrot
        /// </summary>
        /// <param name="PirateName"></param>
        /// <param name="yearstarted"></param>
        public Pirate (string PirateName, int yearstarted)
        {

            Name = PirateName;
            YearStarted = yearstarted - 1735;
            Rank = 1;

        }

        /// <summary>
        /// Konstruktor som tar emot parrot
        /// </summary>
        /// <param name="PirateName"></param>
        /// <param name="yearstarted"></param>
        /// <param name="parrot"></param>
        public Pirate(string PirateName, int yearstarted, string parrot)
        {

            Name = PirateName;
            YearStarted = yearstarted - 1735;
            Rank = 1;
            CreateNewParrot(parrot);
        }


        /// <summary>
        /// Metod som skapar en ny papegoja och tilldelar den namn
        /// </summary>
        /// <param name="parrotname"></param>
        /// <returns></returns>
        public string CreateNewParrot(string parrotname)
        {
            Parrot parrot = new Parrot(parrotname); // hämtar papegojanamnet 
            PiratesParrot = parrot;
            return parrot.Name;
        }


        /// <summary>
        /// Metod som skriver ut i listbox namn och titel
        /// </summary>
        /// <returns></returns>
        public override string ToString() 
        {

            if (PiratesParrot == null)
            {
                return $"{Name} ({Title})";    // skriver ut listan med namn och titel      
            }
            else
            {
                return $"{Name} ({Title}) [{PiratesParrot.Name}]";  // skriv ut piraten + titel + papegojans namn 
            }
        }



        /// <summary>
        /// Metod som tar in titel och gör om till rank
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public int GetRank(string title)
        {
                if (title == "Orankad")
                {
                    Rank = 0;
                }
                else if (title == "Deckhand")
                {
                    Rank = 1;
                }
                else if (title == "Boatswain")
                {
                    Rank = 2;
                }
                else if (title == "Powder Monkey")
                {
                    Rank = 3;
                }
                else if (title == "Gunner")
                {
                   Rank = 4;
                }
                else if (title == "Sailing Master")
                {
                    Rank = 5;
                }
                else if (title == "Quartermaster")
                {
                    Rank = 6;
                }
                else if (title == "Captain")
                {
                    Rank = 7;
                }
                else if (title == "Legend")
                {
                    Rank = 8;
                }

                return Rank;

            /// <summary>
            /// Metod som tar in titel och identifierar titel
            /// </summary>
            /// <param name="rank"></param>
            /// <returns></returns>
            /// 
        }
        public string GetTitle(int rank)
        {
            string Title = "";
            rank = Rank;

            if (Rank == 0)
            {
                Title = "Orankad";
            }
            else if (Rank == 1)
            {
                Title = "Deckhand";
            }
            else if (Rank == 2)
            {
                Title = "Boatswain";
            }
            else if (Rank == 3)
            {
                Title = "Powder Monkey";
            }
            else if (Rank == 4)
            {
                Title = "Gunner";
            }
            else if (Rank == 5)
            {
                Title = "Sailing Master";
            }
            else if (Rank == 6)
            {
                Title = "Quartermaster";
            }
            else if (Rank == 7)
            {
                Title = "Captain";
            }
            else if (Rank == 8)
            {
                Title = "Legend";
            }

            return Title;  

            

        }
    }
}
