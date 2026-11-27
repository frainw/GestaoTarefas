using System;
using System.Collections.Generic;
using System.Text;


namespace GestaoTarefas.Entity
{
    internal class Projeto
    {
        public UInt32 Id { get; set; }
        private String _nome;
        private List<Colaborador> _colaboradores;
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
    }
}
