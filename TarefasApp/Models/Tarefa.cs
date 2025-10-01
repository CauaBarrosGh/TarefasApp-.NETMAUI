using TarefasApp.ViewModels; 

namespace TarefasApp.Models
{
    
    public class Tarefa : ObservableObject
    {
        private Guid _id = Guid.NewGuid();
        public Guid Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(); 
            }
        }

        private string _titulo;
        public string Titulo
        {
            get => _titulo;
            set
            {
                _titulo = value;
                OnPropertyChanged(); 
            }
        }

        private string _descricao;
        public string Descricao
        {
            get => _descricao;
            set
            {
                _descricao = value;
                OnPropertyChanged();
            }
        }

        private DateTime _dataCriacao = DateTime.Now;
        public DateTime DataCriacao
        {
            get => _dataCriacao;
            set
            {
                _dataCriacao = value;
                OnPropertyChanged();
            }
        }

        private string _prioridade;
        public string Prioridade
        {
            get => _prioridade;
            set
            {
                _prioridade = value;
                OnPropertyChanged();
            }
        }
    }
}