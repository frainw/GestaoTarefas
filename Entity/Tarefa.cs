using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoTask.Entity
{
    public class Tarefa
    {
        public UInt32 Id {  get; set; }
        public String descricao;
        public DateTime inicioPrevisto { get; set; }
        public DateTime terminoPrevisto { get; set; }
        public DateTime? conclusaoEfetiva { get; set; }
        public UInt32 UsuarioAutorId { get; set; }
        public Boolean Concluida => conclusaoEfetiva.HasValue;
        public String Descricao 
        { 
            get 
            { 
                return descricao; 
            } 
            set 
            {
                if (value.Length < 3 || value.Length > 100)
                {
                    throw new ArgumentException("Descrição deve ter entre 3 e 100 caracteres");
                }
                descricao = value;
            } 
        }
		public override String ToString() { 
        
            return $"{Descricao} [" + terminoPrevisto.ToShortDateString() + "]";
        }
    }
}
