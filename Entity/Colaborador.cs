using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoTarefas.Entity
{
    public class Colaborador
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public UInt32 Id {  get; set; }
        public String ColaboradorUsuario { get; set; }
        private String _senha;
        public String ColaboradorNome { get; set; }
		public List<Projeto> ProjetosGerenciados { get; set; } = new();
        public List<Projeto> ProjetosColaborados { get; set; } = new();
        public List<Tarefa> Tarefas { get; set; } = new();
		public String Senha
        {
            get
            {
                return _senha;
            }
            set
            {
                if(value.Length < 8 && value.Length > 20)
                {
                    throw new ArgumentException("Senha deve conter entre 8 e 20 caracteries");
                }
                _senha = value;
            }
        }

		public override String ToString()
		{
			return $" Id: {Id} \n Usuario: {ColaboradorUsuario} \n Projetos totais: {ProjetosColaborados.Count() + ProjetosGerenciados.Count()}\n Projetos gerenciados: {ProjetosGerenciados.Count()}";
		}
	}
}
