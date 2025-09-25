// Local: Views/MainPage.xaml.cs

using System.Collections.ObjectModel;
using TarefasApp.Models;
using TarefasApp.Services;

namespace TarefasApp.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Este método é chamado toda vez que a página aparece na tela.
        // É o lugar perfeito para garantir que a lista esteja sempre atualizada.
        protected override void OnAppearing()
        {
            base.OnAppearing();
            TarefasCollectionView.ItemsSource = TarefaRepository.ObterTodasTarefas();
        }

        // Navega para a página de adicionar nova tarefa.
        private async void OnAdicionarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AdicionarTarefaPage));
        }

        // Navega para a página de detalhes da tarefa selecionada.
        private async void OnTarefaSelecionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Tarefa tarefa)
            {
                // Navega para DetalhePage passando o Id da tarefa como parâmetro na URL
                await Shell.Current.GoToAsync($"{nameof(DetalhePage)}?TarefaId={tarefa.Id}");

                // Limpa a seleção para que o mesmo item possa ser tocado novamente
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}