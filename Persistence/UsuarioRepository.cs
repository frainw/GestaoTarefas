using Microsoft.EntityFrameworkCore;
using ProtoTask.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ProtoTask.Persistence
{
    internal class UsuarioRepository
    {
        public void Save(Usuario usuario)
        {
            try
            {
                using (Repository repository = new Repository())
                {
                    if (usuario.Id == 0)
                    {
                        
						repository.Usuarios.Add(usuario);
                    }
                    else
                    {
                        repository.Usuarios.Entry(usuario).State = EntityState.Modified;
                    }

                    repository.SaveChanges();
                }

            }
            catch (Exception)
            {
                throw;
            }

        }
        public bool IsUsuarioExist(Usuario usuario) {
            using (Repository repository = new Repository())
            {
                return repository.Usuarios.Any(u => usuario.UsuarioApelido == u.UsuarioApelido);
            }
        }

        public bool IsSenhaCorrect(Usuario usuario)
        {
            using(Repository repository = new Repository())
            {
                Usuario? usuario2 = repository.Usuarios.FirstOrDefault(u => u.UsuarioApelido == usuario.UsuarioApelido);

                if(usuario2 == null)
                {
                    return false;
                }

				return usuario.Senha == usuario2.Senha;
			}
        }

		public Usuario? FindByUsuario(Usuario usuario)
        {
			using (Repository repository = new Repository())
			{
                return repository.Usuarios.Where(u => u.UsuarioApelido == usuario.UsuarioApelido).FirstOrDefault();
			}
		}

		public Usuario? FindById(UInt32 Id )
        {
            using(Repository repository = new Repository())
            {
                return repository.Usuarios.Where(u => u.Id == Id).FirstOrDefault();
            }
        }
	}
}
