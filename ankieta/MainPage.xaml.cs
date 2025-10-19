using System;
using Microsoft.Maui.Controls;

namespace TechCoreAnkieta
{
    public partial class Ankieta : ContentPage
    {
        public Ankieta()
        {
            InitializeComponent();
            LabelOcena.Text = $"{(int)SliderOcena.Value} / 10";
        }

        private void SliderOcena_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int wartosc = (int)Math.Round(e.NewValue);
            LabelOcena.Text = $"{wartosc} / 10";
        }

        private string PobierzWybranegoPrelegenta()
        {
            foreach (var child in PrelegenciStack.Children)
            {
                if (child is RadioButton rb && rb.IsChecked)
                    return rb.Content?.ToString() ?? "Nieznany prelegent";
            }
            return "Nie wybrano prelegenta";
        }

        private async void ButtonWyslij_Clicked(object sender, EventArgs e)
        {
            string prelegent = PobierzWybranegoPrelegenta();
            int ocena = (int)Math.Round(SliderOcena.Value);
            string email = string.IsNullOrWhiteSpace(EntryEmail.Text)
                ? "Brak adresu e-mail"
                : EntryEmail.Text.Trim();

            string tytul = "Dziękujemy za opinię";
            string tresc = $"Sesja prelegenta {prelegent} została oceniona na {ocena}/10. Twój e-mail: {email}.";

            await DisplayAlert(tytul, tresc, "Super!");
        }
    }
}
