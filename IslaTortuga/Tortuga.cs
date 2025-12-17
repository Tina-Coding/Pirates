using System.Xml.Linq;

namespace IslaTortuga
{
    public class Tortuga
    {
        List<Pirate> Piratecrew = new List<Pirate>();
        Pirate pirate = new Pirate(); 
        #region pirates

         private List<Pirate> _pirates = new List<Pirate>
        {
            new Pirate {Name="Mae Whiskey-Woo", Rank=2},
            new Pirate {Name="Polly d’Plank", Rank=1},
            new Pirate {Name="Toothless Pete", Rank=1},
            new Pirate {Name="Ruth O’Patches", Rank=1},
            new Pirate {Name="Vicky FishMonger", Rank=2},
            new Pirate {Name="Mabel Hook-Hand", Rank=2},
            new Pirate {Name="Klumpsy Bill", Rank=3},
            new Pirate {Name="Pete Peg-Leg", Rank=2},
            new Pirate {Name="Lady Marilyn Man-Eater", Rank=2},
            new Pirate {Name="Janie Big-Lips", Rank=2},
            new Pirate {Name="Clara Shadows", Rank=1},
            new Pirate {Name="Musclemouth Mike", Rank=1},
            new Pirate {Name="Jacob Cutter", Rank=3},
            new Pirate {Name="One-Leg Nellie", Rank=4},
            new Pirate {Name="Bill Bones", Rank=1},
            new Pirate {Name="Randell Rummy", Rank=3},
            new Pirate {Name="Betty Tuna-Breath", Rank=5},
            new Pirate {Name="Esme Dark-Waters", Rank=5},
            new Pirate {Name="Dirty Danny", Rank=4},
            new Pirate {Name="One-Eye Wendy", Rank=3},
            new Pirate {Name="Shark-Fin Suzie", Rank=4},
            new Pirate {Name="Malvo Razor-Face", Rank=3},
            new Pirate {Name="One-Tooth John", Rank=2},
            new Pirate {Name="Mighty Mary", Rank=4},
            new Pirate {Name="Crazy Kellie", Rank=2},
            new Pirate {Name="Pistol-Grin Gary", Rank=2},
            new Pirate {Name="Moonie Two-Toe", Rank=5},
            new Pirate {Name="Lady Tide", Rank=5},
            new Pirate {Name="Pearl Bailey", Rank=1},
            new Pirate {Name="Eavy Smokebarrel", Rank=5},
            new Pirate {Name="Chipper Goldheart", Rank=1},
            new Pirate {Name="Jonas Rattler", Rank=3},
            new Pirate {Name="Wade Wilds", Rank=3},
            new Pirate {Name="Boney Brenda", Rank=4},
            new Pirate {Name="Martha One-Eyed", Rank=6},
            new Pirate {Name="Silver-Tooth Samuel", Rank=2},
            new Pirate {Name="Opal Sea-Wolf", Rank=5},
            new Pirate {Name="Handsome Jimmy", Rank=2},
            new Pirate {Name="Carrie Atlantis", Rank=1},
            new Pirate {Name="Big Jones", Rank=1},
            new Pirate {Name="Jack Red-Locks", Rank=3},
            new Pirate {Name="Roger Starky", Rank=4},
            new Pirate {Name="Cut-Throat Connie", Rank=5},
            new Pirate {Name="John Blackeye", Rank=1},
            new Pirate {Name="Liza Mcgee", Rank=5},
            new Pirate {Name="George Balding", Rank=3},
            new Pirate {Name="Oscar Foul", Rank=3},
            new Pirate {Name="Nancy Tall-Tide", Rank=5},
            new Pirate {Name="Lady Cassandra", Rank=2},
            new Pirate {Name="Crimson Seadog", Rank=1},
            new Pirate {Name="Poopdeck Pete", Rank=1},
            new Pirate {Name="Maximus Dark-Skull", Rank=1},
            new Pirate {Name="Salty Sarah", Rank=4},
            new Pirate {Name="Suzie McGraw", Rank=2},
            new Pirate {Name="Garrick Roach", Rank=3},
            new Pirate {Name="Mad Michael", Rank=2},
            new Pirate {Name="Mazie Deep-Waters", Rank=1},
            new Pirate {Name="Lou-Lou Stubbs", Rank=1},
            new Pirate {Name="Glory Jones", Rank=1},
            new Pirate {Name="Kellie Strong-Heart", Rank=4},
            new Pirate {Name="Edwin ‘No Money’ Mables", Rank=3},
            new Pirate {Name="Vince Puffypants", Rank=3},
            new Pirate {Name="Wainwright ‘Bird Eye’ Shelley", Rank=1},
            new Pirate {Name="Vera Sparrow", Rank=1},
            new Pirate {Name="Finn O’Fish", Rank=4},
            new Pirate {Name="Shiverin’ Shelley", Rank=4},
            new Pirate {Name="Mary Jane Death-Bringer", Rank=6},
            new Pirate {Name="Old Chipper", Rank=2},
            new Pirate {Name="Pete Blackbeard", Rank=1},
            new Pirate {Name="Joy McStubby", Rank=5},
            new Pirate {Name="Liza Scallywag", Rank=3},
            new Pirate {Name="Sadie Waters", Rank=5},
            new Pirate {Name="Daisy O’Jelly", Rank=2},
            new Pirate {Name="Penelope Precious", Rank=4},
            new Pirate {Name="Barnacle Bill", Rank=2},
            new Pirate {Name="Speechless Mike", Rank=2},
            new Pirate {Name="Hunter Brendan", Rank=2},
            new Pirate {Name="Jason Sea Legs", Rank=2},
            new Pirate {Name="Gordon Rough", Rank=3},
            new Pirate {Name="Silvera Snake-Eyes", Rank=4},
            new Pirate {Name="Nancy Lobster-Legs", Rank=5},
            new Pirate {Name="Peggy One-Leg", Rank=1},
            new Pirate {Name="Evie Shark-Bait", Rank=1},
            new Pirate {Name="Hansel The Handsome", Rank=3},
            new Pirate {Name="Mary Gun-Powder", Rank=5},
            new Pirate {Name="Celia ‘Butcher’ Tyde", Rank=6},
            new Pirate {Name="Oupsy Winds", Rank=4},
            new Pirate {Name="Ella Treasures", Rank=1},
            new Pirate {Name="Sally Black", Rank=1},
            new Pirate {Name="Bella O’Greed", Rank=1},
            new Pirate {Name="Stinkin’ Pete", Rank=1},
            new Pirate {Name="Voodoo Wendy", Rank=4},
            new Pirate {Name="Theo Stinkalot", Rank=3},
            new Pirate {Name="Misty Winters", Rank=4},
            new Pirate {Name="Black Bill The Feared", Rank=1},
            new Pirate {Name="Rascal Jimmy", Rank=2},
            new Pirate {Name="Peteplank", Rank=1},
            new Pirate {Name="Elnora ‘Evil Grin’ Neale", Rank=4},
            new Pirate {Name="Cannonball Conner", Rank=2},
            new Pirate {Name="Old-Tide Sammy", Rank=1},
            new Pirate {Name="Dumpsy Shark-tooth", Rank=4},
            new Pirate {Name="Paddy Sparrow", Rank=3},
            new Pirate {Name="Wyatt Gold", Rank=3},
            new Pirate {Name="Thunder Dave", Rank=1},
            new Pirate {Name="Miranda Gold-Tooth", Rank=6},
            new Pirate {Name="Churchhill Evans", Rank=4},
            new Pirate {Name="Lazy-Eye Louie", Rank=2},
            new Pirate {Name="Jilly Buckets", Rank=5},
            new Pirate {Name="Pancake Precious", Rank=3},
            new Pirate {Name="Sugar-Tongue Shelly", Rank=4},
            new Pirate {Name="Winter Greybeard", Rank=1},
            new Pirate {Name="Davey Dark-Skull", Rank=1}
        };
        #endregion


        

        public List<Pirate> GetPirates()
        {
            return _pirates.OrderBy(p => p.Name).ToList();
  
        }
        public List<Pirate> GetHiredPirates()
        {
            return Piratecrew.ToList();

        }

        public Tortuga()
        {
            
        }

        /// <summary>
        /// Metod som lägger till ny pirat i piratlistan och lägger även till papegoja om piraten har en
        /// </summary>
        /// <param name="newpirate"></param>
        public void ÁddNewPirate(string PirateName, string parrot, int yearstarted)
        {
            if (parrot.Length == 0)
            {
                pirate = new Pirate(PirateName, yearstarted);         // Skapar pirat utan papegoja
            }
            else
            {
                pirate = new Pirate(PirateName, yearstarted, parrot); // Skapar pirat med papegoja
            }
            _pirates.Add(pirate); // Lägger till piraten i piratlistan
        }



        public void GetPiratesByRank(int Rank, int numofpirates)
        {
            int CountListMembers = Piratecrew.Count + numofpirates;

            for (int i = 0; i < _pirates.Count; i++)          // Loopar igenom hela piratlistan och jämför det valda rankingvärdet med de befintliga rankingvärderna i orginallistan 
            {
                Pirate PirateCrew = _pirates[i];
                if (PirateCrew.Rank == Rank)
                {
                    Piratecrew.Add(PirateCrew);           // Lägger till den uthyra piraten i den nya listan
                    _pirates.Remove(PirateCrew);             // Plockar samtidigt bort den uthyra piraten från orginallistan

                    if (Piratecrew.Count >= CountListMembers)
                    {                        
                        break;
                    }                    
                }
            }
        }

        public void GetPiratesByRank(int[] CrewList)
        {
            int[] RankArray = new int[CrewList.Length];        // array med Rankingvärderna som läggs till i for-loopen

            // Lägger in Rankvärde i respektive index i ny array i en loop
            for (int i = 0; i < CrewList.Length; i++)
            {
                RankArray[i] += i + 1;
            }

            // Anropar GetPiratesByRank och skickar in indexvärderna som parametrar till metoden.
            for (int i = 0; i < CrewList.Length; i++)
            {
                GetPiratesByRank(RankArray[i], CrewList[i]);
            }
        }

        /// <summary>
        /// Metod som letar ut högsta befintliga rank i den befintliga listan av outhyra pirater och visar den överst i Comboboxen
        /// </summary>
        /// <param name="rank"></param>
        public string GetComboBoxValue(int rank)
        {

            bool rankfound = false;
            string title = string.Empty;

            // Loopar igenom varje piratobjekt och letar efter längsta rang som finns kvar i listan med outhyra pirater
            foreach (Pirate pirate in _pirates)
            {
                
                if (pirate.Rank == rank)
                {
                    title = pirate.GetTitle(rank);
                    rankfound = true;
                    break;
                    
                }
                
            }

            // om inte ranken hittas i listan ökar ranken med 1 och metoden anropar sig själv med det nya rankvärdet
            if (!rankfound || title == null)
            {
                rank++;
                title = GetComboBoxValue(rank);
                
            }
            return title;

        }

    }
}
