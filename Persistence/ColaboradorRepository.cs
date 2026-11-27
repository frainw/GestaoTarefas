using Microsoft.EntityFrameworkCore;
using GestaoTarefas.Entity;
using GestaoTarefas.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using ProtoTask.Persistence;

namespace GestaoTarefas.Persistence
{
    internal class ColaboradorRepository
    {
        public void Save(Colaborador colaborador)
        {
            try
            {
                using (Repository repository = new Repository())
                {
                    if (colaborador.Id == 0)
                    {
                        
						repository.Colaboradores.Add(colaborador);
                    }
                    else
                    {
                        repository.Colaboradores.Entry(colaborador).State = EntityState.Modified;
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
                return repository.Colaboradores.Any(u => usuario.ColaboradorUsuario == u.ColaboradorUsuario);
            }
        }

        public bool IsSenhaCorrect(Colaborador usuario)
        {
            using(Repository repository = new Repository())
            {
                Colaborador? usuario2 = repository.Colaboradores.FirstOrDefault(u => u.ColaboradorApelido == usuario.ColaboradorUsuario);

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
                return repository.Colaboradores.Where(u => u.ColaboradorApelido == usuario.ColaboradorNome).FirstOrDefault();
			}
		}

		public Colaborador? FindById(UInt32 Id )
        {
            using(Repository repository = new Repository())
            {
                return repository.Colaboradores.Where(u => u.Id == Id).FirstOrDefault();
            }
        }
	}
}
