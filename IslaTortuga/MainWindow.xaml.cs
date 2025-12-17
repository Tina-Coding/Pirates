using System.Windows;

namespace IslaTortuga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random _Random = new Random();
        Pirate _pirate = new Pirate();
        Tortuga _tortuga = new Tortuga();
        
        


        public MainWindow()
        {
            InitializeComponent();
            InitializeSelectRankComboBox();
            lstPirates.ItemsSource = _tortuga.GetPirates(); // skriver ut listan i Listbox enligt "Override-funktionens" definition
        }

        // Metod för att fylla comboboxen med titlar
        private void InitializeSelectRankComboBox()
        {

            cboSelectRank.Items.Add("Deckhand");
            cboSelectRank.Items.Add("Boatswain");
            cboSelectRank.Items.Add("Powder Monkey");
            cboSelectRank.Items.Add("Gunner");
            cboSelectRank.Items.Add("Sailing Master");
            cboSelectRank.Items.Add("Quartermaster");
            cboSelectRank.Items.Add("Captain");
            cboSelectRank.Items.Add("Legend");
            cboSelectRank.SelectedIndex = 0;


        } 

        // Knapp för att skapa en ny pirat
        private void OnCreateNewPirateClick(object sender, RoutedEventArgs e)
        {
            string PirateName = GetPirateName(txtPirateFirstName.Text, txtPirateLastName.Text);       // Fixar till piratnamnet
            string parrot = txtParrotName.Text;
            _tortuga.ÁddNewPirate(PirateName, parrot, yearstarted: int.Parse(txtPirateYear.Text)); // skapar ny pirat 
            PrintLists();
        }


        // Knapp för att rekrytera besättningsmedlemmar
        private void OnRecruitCrewMembersClick(object sender, RoutedEventArgs e)
        {
            // Hämtar värden från gränssnittet och tilldelas variabler
            string SelectedTitle = cboSelectRank.Text;
            int NumOfPirates = int.Parse(txtNumberOfPirates.Text);

            _pirate.GetRank(SelectedTitle);                            // Hämtar rankingvärdet från vald titel
            int Ranking = _pirate.Rank;                                
            _tortuga.GetPiratesByRank(Ranking, NumOfPirates);          // Hämtar pirater från aktuell rank
            PrintLists();

            string title = _tortuga.GetComboBoxValue(rank: 0);          // Anropar metod som kan se vilken den lägsta Ranken som finns kvar i listan av outhyra pirater
            cboSelectRank.Text = title;                                   
        }



        // Knapp för att rekrytera alla besättningsmedlemmar
        // del av bonusuppgiften
        private void OnGetWholeCrewClick(object sender, RoutedEventArgs e)
        {
            int[] CrewList = [_Random.Next(0, 20), _Random.Next(0, 20), _Random.Next(0, 20), _Random.Next(0, 20)]; // Array med random pirater av respektive rank
            _tortuga.GetPiratesByRank(CrewList);
            PrintLists();

        }


        // Eventhanterare för att hantera dubbelklick på en pirat
        private void OnPirateDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
        

        Pirate selectedPirate = lstPirates.SelectedItem as Pirate;      // Skapar ett objekt och hämtar det valda objektet i piratlistan och konverterar det till en pirat
        
            // Kontrollerar om piraten har en papegoja
            if (selectedPirate.PiratesParrot == null)
            {  
                MessageBox.Show($"Arr, {selectedPirate.Name}");        // Om papegojan är null svarar bara piraten 
            }
            else
            {
                string message = txtMessage.Text;
                string FullMessage = selectedPirate.PiratesParrot.Talk(message); // Om papegojan finns svarar papegojan istället
                MessageBox.Show(FullMessage);
            }   
        }


        public void PrintLists()
        {
            lstCrewMembers.ItemsSource = null;                          // nollställer listboxen för de uthyrda piraterna
            lstCrewMembers.ItemsSource = _tortuga.GetHiredPirates();    // skriver ut lista i listboxen för de uthyrda piraterna
            lstPirates.ItemsSource = null;                              // nollställer listboxen för de ej uthyrda piraterna
            lstPirates.ItemsSource = _tortuga.GetPirates();             // skriver ut lista i listboxen för de ej uthyrda piraterna
        }

        /// <summary>
        /// Metod som gör om för och efternamn till piratnamn   
        /// </summary>
        /// <param name="FirstName"></param>
        /// <param name="Lastname"></param>
        /// <returns></returns>
        public string GetPirateName(string FirstName, string Lastname)
        {
            string FullName = FirstName + " " + Lastname;
            return FullName;
        }
    }
}