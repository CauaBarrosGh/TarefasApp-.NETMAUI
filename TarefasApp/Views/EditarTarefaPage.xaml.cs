using TarefasApp.Models;
using TarefasApp.Services;

namespace TarefasApp.Views
{
    [QueryProperty(nameof(TarefaId), "TarefaId")]
    public partial class EditarTarefaPage : ContentPage
    {
        private Tarefa _tarefa;
        public string TarefaId { get; set; }

        public EditarTarefaPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (Guid.TryParse(TarefaId, out Guid id))
            {
                _tarefa = TarefaRepository.ObterTarefaPorId(id);
                if (_tarefa != null)
                {
                    
                    TituloEntry.Text = _tarefa.Titulo;
                    DescricaoEditor.Text = _tarefa.Descricao;
                    PrioridadePicker.SelectedItem = _tarefa.Prioridade;
                }
            }
        }

        private async void OnSalvarClicked(object sender, EventArgs e)
        {
            if (_tarefa != null)
            {
                
                _tarefa.Titulo = TituloEntry.Text;
                _tarefa.Descricao = DescricaoEditor.Text;
                _tarefa.Prioridade = PrioridadePicker.SelectedItem as string;

                TarefaRepository.AtualizarTarefa(_tarefa);
                await Shell.Current.GoToAsync("../..");
            }
        }
    }
}