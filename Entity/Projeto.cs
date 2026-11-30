using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace GestaoTarefas.Entity
{
    public class Projeto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public UInt32 Id { get; set; }
        private String _nome;
        public List<Colaborador> Colaboradores { get; set; } = new();
        public List<Tarefa> TarefasProjeto { get; set; } = new();
		public UInt32 GerenteId { get; set; }
		public Colaborador Gerente { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Termino { get; set; }

        public String Nome{
            get
            {
                return _nome;
            }
            set
            {
                if (value.Length < 3 || value.Length > 25)
                {
                    throw new ArgumentException("Nome do projeto deve conter entre 3 e 25 caracteres");
                }
                _nome = value;
            }
        }

		public override string ToString()
		{
			var gerenteName = Gerente?.ColaboradorUsuario ?? "Sem Gerente";
			return $"Nome: {Nome}\nInicio: {Inicio.ToShortDateString()}\nTermino: {Termino.ToShortDateString()}\nGerente: {gerenteName}\nTotal Tarefas: {TarefasProjeto.Count}";
		}
    }
}
