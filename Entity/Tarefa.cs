using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoTarefas.Entity
{
	public class Tarefa
	{
		public enum EstadoTarefa
		{
			A_FAZER = 1,
			EM_EXECUCAO = 2,
			CONCLUIDA = 3

		}
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public UInt32 Id {  get; set; }
        private String _descricao;
        public Boolean Pessoal;
		public UInt32? ProjetoPertencenteId { get; set; }
		public Projeto? ProjetoPertencente { get; set; }
		public DateTime InicioPrevisto { get; set; }
        public DateTime TerminoPrevisto { get; set; }
        public DateTime? ConclusaoEfetiva { get; set; }
        public UInt32 GerenteAuthorId { get; set; }
        public Colaborador GerenteAuthor { get; set; }      
        public Colaborador Colaborador { get; set; }
        public UInt32 ColaboradorId { get; set; }       
        public EstadoTarefa estado { get; set; }
        public Boolean Concluida => ConclusaoEfetiva.HasValue;
        

        public String Descricao 
        { 
            get 
            { 
                return _descricao; 
            } 
            set 
            {
                if (value.Length < 3 && value.Length > 100)
                {
                    throw new ArgumentException("Descrição deve ter entre 3 e 100 caracteres");
                }
                _descricao = value;
            } 
        }
		public override String ToString() { 
        
            return $"{Descricao}|Projeto: {ProjetoPertencente}|Inicio: {InicioPrevisto}|Resposavel: {Colaborador}";
        }
    }
}
