using System.Collections.ObjectModel;
using TarefasApp.Models;

namespace TarefasApp.Services
{
    public static class TarefaRepository
    {
        
        public static ObservableCollection<Tarefa> Tarefas { get; private set; } = new ObservableCollection<Tarefa>
        {
            
            new Tarefa { Titulo = "Entregar projeto tuller", Descricao = "Projeto feito por Cauã Barros da Costa e Eduardo Miranda", Prioridade = "Alta" },
            new Tarefa { Titulo = "Estudar .NET MAUI", Descricao = "Finalizar o projeto da lista de tarefas.", Prioridade = "Média" },
            new Tarefa { Titulo = "Próxima nota", Descricao = "esperando próximo tp do tuller", Prioridade = "Baixa" }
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