// Local: Views/AdicionarTarefaPage.xaml.cs

using TarefasApp.Models;
using TarefasApp.Services;

namespace TarefasApp.Views
{
    public partial class AdicionarTarefaPage : ContentPage
    {
        public AdicionarTarefaPage()
        {
            InitializeComponent();
        }

        private async void OnSalvarClicked(object sender, EventArgs e)
        {
            var novaTarefa = new Tarefa
            {
                Titulo = TituloEntry.Text,
                Descricao = DescricaoEditor.Text,
                Prioridade = PrioridadePicker.SelectedItem as string,
                DataCriacao = DateTime.Now
            };

            TarefaRepository.AdicionarTarefa(novaTarefa);
            await Shell.Current.GoToAsync(".."); // Volta para a página anterior
        }
    }
}