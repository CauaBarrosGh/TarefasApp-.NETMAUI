// Local: Services/TarefaRepository.cs

using System.Collections.ObjectModel;
using TarefasApp.Models;

namespace TarefasApp.Services
{
    public static class TarefaRepository
    {
        // Usamos ObservableCollection para que a UI possa ser notificada das alterações.
        public static ObservableCollection<Tarefa> Tarefas { get; private set; } = new ObservableCollection<Tarefa>
        {
            // Dados de exemplo para iniciar
            new Tarefa { Titulo = "Comprar Leite", Descricao = "Ir ao mercado comprar leite integral.", Prioridade = "Média" },
            new Tarefa { Titulo = "Estudar .NET MAUI", Descricao = "Finalizar o projeto da lista de tarefas.", Prioridade = "Alta" }
        };

        public static ObservableCollection<Tarefa> ObterTodasTarefas()
        {
            return Tarefas;
        }

        public static Tarefa ObterTarefaPorId(Guid id)
        {
            return Tarefas.FirstOrDefault(t => t.Id == id);
        }

        public static void AdicionarTarefa(Tarefa tarefa)
        {
            if (tarefa != null)
            {
                Tarefas.Add(tarefa);
            }
        }

        public static void AtualizarTarefa(Tarefa tarefaAtualizada)
        {
            var tarefaExistente = ObterTarefaPorId(tarefaAtualizada.Id);
            if (tarefaExistente != null)
            {
                tarefaExistente.Titulo = tarefaAtualizada.Titulo;
                tarefaExistente.Descricao = tarefaAtualizada.Descricao;
                tarefaExistente.Prioridade = tarefaAtualizada.Prioridade;
                tarefaExistente.DataCriacao = tarefaAtualizada.DataCriacao;
            }
        }

        public static void RemoverTarefa(Tarefa tarefa)
        {
            if (tarefa != null)
            {
                Tarefas.Remove(tarefa);
            }
        }
    }
}