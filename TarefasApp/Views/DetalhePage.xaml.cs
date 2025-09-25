// Local: Views/DetalhePage.xaml.cs

using TarefasApp.Models;
using TarefasApp.Services;

namespace TarefasApp.Views
{
    // A interface IQueryAttributable permite que a página receba dados via URL de navegação.
    [QueryProperty(nameof(TarefaId), "TarefaId")]
    public partial class DetalhePage : ContentPage
    {
        private Tarefa _tarefa;
        public string TarefaId { get; set; }

        public DetalhePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (Guid.TryParse(TarefaId, out Guid id))
            {
                _tarefa = TarefaRepository.ObterTarefaPorId(id);
                BindingContext = _tarefa;
            }
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            if (_tarefa != null)
            {
                await Shell.Current.GoToAsync($"{nameof(EditarTarefaPage)}?TarefaId={_tarefa.Id}");
            }
        }

        private async void OnExcluirClicked(object sender, EventArgs e)
        {
            if (_tarefa != null)
            {
                bool confirmar = await DisplayAlert("Confirmar", $"Deseja excluir a tarefa '{_tarefa.Titulo}'?", "Sim", "Não");
                if (confirmar)
                {
                    TarefaRepository.RemoverTarefa(_tarefa);
                    await Shell.Current.GoToAsync(".."); // Navega para a página anterior
                }
            }
        }
    }
}