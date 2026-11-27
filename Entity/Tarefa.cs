using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoTarefas.Entity
{
    public class Tarefa
    {
        public UInt32 Id {  get; set; }
        private String _descricao;
        public DateTime InicioPrevisto { get; set; }
        public DateTime TerminoPrevisto { get; set; }
        public DateTime? ConclusaoEfetiva { get; set; }
        public UInt32 UsuarioAutorId { get; set; }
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
        
            return $"{Descricao} [" + InicioPrevisto.ToShortDateString() + "]";
        }
    }
}
