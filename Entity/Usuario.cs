using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoTask.Entity
{
    public class Usuario
    {
        public UInt32 Id {  get; set; }
        public String UsuarioApelido { get; set; }
        private String _senha;
        public String UsuarioNome { get; set; }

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
			return $"{Id} \n Usuario: {UsuarioApelido} \n senha{_senha}";
		}
	}
}
