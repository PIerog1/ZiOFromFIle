namespace ZiOFromFIle
{
    public partial class MainPage : ContentPage
    {
        string sciezkaTekstu => Path.Combine(
        FileSystem.Current.AppDataDirectory, "moj_tekst.txt");

        public MainPage()
        {
            InitializeComponent();
        }
        async void OnZapiszTekstClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ZapisEntry.Text))
            {
                await DisplayAlertAsync("Błąd", "Wpisz tekst do zapisania.", "OK");
                return;
            }

            // >>> Sekcja 3.2 — Zapis tekstu do pliku
            await File.WriteAllTextAsync(sciezkaTekstu, ZapisEntry.Text);

            ZapisEntry.Text = "";
            await DisplayAlertAsync("Sukces", "Tekst zapisany w pliku moj_tekst.txt", "OK");
        }


        /// <summary>
        /// Odczytuje tekst z pliku i wyświetla w Label.
        /// >>> Sekcja 3.2: File.ReadAllTextAsync
        /// >>> Sekcja 3.3: File.Exists — sprawdzanie istnienia
        ///
        /// ZAWSZE sprawdzajcie File.Exists przed odczytem!
        /// Próba odczytu nieistniejącego pliku → FileNotFoundException.
        /// </summary>
        async void OnOdczytajTekstClicked(object sender, EventArgs e)
        {
            // >>> Sekcja 3.3 — Sprawdź czy plik istnieje
            if (File.Exists(sciezkaTekstu))
            {
                // >>> Sekcja 3.2 — Odczyt tekstu z pliku
                string tresc = await File.ReadAllTextAsync(sciezkaTekstu);

                OdczytanyTekstLabel.Text = tresc;
                OdczytanyTekstLabel.TextColor = Colors.Black;
            }
            else
            {
                OdczytanyTekstLabel.Text = "(plik nie istnieje — zapisz coś najpierw)";
                OdczytanyTekstLabel.TextColor = Colors.Red;
            }
        }

    }
}
