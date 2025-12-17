using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IslaTortuga
{
    public class Parrot
    {
        private readonly Random _Random = new Random();
        

        private List<string> _insults = new List<string> { 
        "Sjörövarskabb", "Landkrabba", "Tångräka", "Klabbetok", "Sillmjölke", "Snäckskalle", "Kräftnjutare", 
        "Blåsfisk", "Skrubbskädda", "Skunkröv", "Bläckfiskskalle", "Träskpadda", "Spiggknoge", "Kålrotspanna", 
        "Knottriga kummel", "Saltstänkta krabba", "Blodiga bläckfisk", "Snorkråksamling", "Fiskrensätare", "Fjällrumpa",
        "Krabbbenstuggare", "Mossiga mussla", "Styvgrönsaksgegga", "Rumpnosade sjöhäst", "Rödkäftade sillmjölke" };


        public string Name { get; set; }


        /// <summary>
        /// Metod som tar in papegojans namn och som beskriver vad papegojan ska säga
        /// </summary>
        /// <param name="name"></param>
        public Parrot(string name)
        {
            Name = name; 
        }

            public string Talk(string message)
        {
            
            string fullmessage = "";

            string babbelbyxa = String.Empty;

            int RandIndex = _Random.Next(0, _insults.Count); // randomiserar svordom

            string addA = "";
            foreach (char letter in Name)
            {
                addA += "a";
            }

            if (message.Length > 70)
            {
                babbelbyxa = " din babbelbyxa";
            }

             return fullmessage = ("Kr" + addA + " din " + _insults[RandIndex].ToLower() + "! " + message + " ahoy!! " + Name + " äger" + babbelbyxa + "!!!");
        }




    }
}
