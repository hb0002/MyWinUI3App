using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace MyWinUI3App
{
    /// <summary>
    /// Das Hauptfenster der Anwendung.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            // Initialisiert alle Elemente, die in der XAML-Datei definiert sind.
            // Ohne diesen Aufruf bleibt das Fenster leer!
            this.InitializeComponent();

            // Setzt den Text oben in der Fensterzeile
            this.Title = "Mein C# CLI Projekt";
        }

        /// <summary>
        /// Diese Methode wird ausgeführt, wenn der Button 'myButton' geklickt wird.
        /// </summary>
        private void myButton_Click(object sender, RoutedEventArgs e)
        {
            // Wir ändern den Text des Buttons
            myButton.Content = "Geklickt!";
            
            // Wir schreiben eine Nachricht in den leeren TextBlock
            resultText.Text = "Synchronisation mit GitHub bereit!";
            
            // Kleiner Bonus: Konsolenausgabe im Terminal
            Console.WriteLine("Button wurde erfolgreich im WinUI-Fenster gedrückt.");
        }
    }
}