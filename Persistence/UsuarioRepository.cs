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
        public void Save(Colaborador usuario)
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
        public bool IsUsuarioExist(Colaborador usuario) {
            using (Repository repository = new Repository())
            {
                return repository.Usuarios.Any(u => usuario.ColaboradorApelido == u.ColaboradorApelido);
            }
        }

        public bool IsSenhaCorrect(Colaborador usuario)
        {
            using(Repository repository = new Repository())
            {
                Colaborador? usuario2 = repository.Usuarios.FirstOrDefault(u => u.ColaboradorApelido == usuario.ColaboradorApelido);

                if(usuario2 == null)
                {
                    return false;
                }

				return usuario.Senha == usuario2.Senha;
			}
        }

		public Colaborador? FindByUsuario(Colaborador usuario)
        {
			using (Repository repository = new Repository())
			{
                return repository.Usuarios.Where(u => u.ColaboradorApelido == usuario.ColaboradorApelido).FirstOrDefault();
			}
		}

		public Colaborador? FindById(UInt32 Id )
        {
            using(Repository repository = new Repository())
            {
                return repository.Usuarios.Where(u => u.Id == Id).FirstOrDefault();
            }
        }
	}
}
