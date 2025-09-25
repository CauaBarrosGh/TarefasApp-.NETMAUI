// Local: Models/Tarefa.cs

namespace TarefasApp.Models
{
    public class Tarefa
    {
        /// <summary>
        /// Identificador único para cada tarefa.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Título da tarefa.
        /// </summary>
        public string Titulo { get; set; }

        /// <summary>
        /// Descrição detalhada da tarefa.
        /// </summary>
        public string Descricao { get; set; }

        /// <summary>
        /// Data e hora em que a tarefa foi criada ou deve ser concluída.
        /// </summary>
        public DateTime DataCriacao { get; set; } = DateTime.Now;

        /// <summary>
        /// Nível de prioridade (ex: Baixa, Média, Alta).
        /// </summary>
        public string Prioridade { get; set; }
    }
}