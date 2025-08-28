using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace GeradorDeSenhasAvalonia




{
    public partial class MainWindow : Window
    {
        // ------------- histórico de senhas ---------------
        public ObservableCollection<string> HistoricoSenhas { get; } = new ObservableCollection<string>();



        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            GerarButton.Click += GerarButton_Click;
            CopiarButton.Click += CopiarButton_Click;
        }

        // -------------- gerador --------------------------
        private void GerarButton_Click(object? sender, RoutedEventArgs e)
        {
            if (TamanhoTextBox == null || SenhaTextBox == null)
                return;

            int tamanho = 12;
            if (!int.TryParse(TamanhoTextBox.Text, out tamanho) || tamanho < 4)
                tamanho = 12;

            string senha = GerarSenha(tamanho);
            SenhaTextBox.Text = senha;





            // ----------- histórico ---------------------------
            HistoricoSenhas.Insert(0, senha);
        }





        // --------------- clipboard --------------------------
        private async void CopiarButton_Click(object? sender, RoutedEventArgs e)
        {
            if (SenhaTextBox == null)
                return;

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null)



            {
#pragma warning disable CS8602 
                await topLevel.Clipboard.SetTextAsync(SenhaTextBox.Text);
#pragma warning restore CS8602 
            }
        }





        // --------------- gera a senha aleatoriamente -----------
        private string GerarSenha(int tamanho)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, tamanho)
                                        .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
