using System;    
using System.Linq;
using GestaoTarefas.Entity;
using Microsoft.EntityFrameworkCore;
using GestaoTarefas.Persistence;
using ProtoTask.Persistence;
namespace GestaoTarefas.Persistence
{

    public class ProjetoRepository
    {

        public void Save(Projeto projeto)
        {
			using (Repository repository = new Repository())
			{
				SaveInternal(projeto, repository);
				repository.SaveChanges();
			}
		}

		public void Save(Projeto projeto, Repository repository)
		{
			SaveInternal(projeto, repository);
		}

		private void SaveInternal(Projeto projeto, Repository repository)
		{
			if (projeto.Id == 0)
			{
				repository.Attach(projeto.Gerente);

				foreach (var colaborador in projeto.Colaboradores.Where(c => c.Id != projeto.Gerente.Id))
				{
					repository.Attach(colaborador);
				}

				repository.Projetos.Add(projeto);
			}
			else
			{
				repository.Projetos.Update(projeto);
			}
		}

        public List<Projeto> FindByGerente(Colaborador gerente)
        {
            try{
                using(Repository repository = new Repository())
                {
                    return repository.Projetos.Where(u => u.Gerente == gerente).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		public Projeto FindById(UInt32 Id)
		{
			try
			{
				using (Repository repository = new Repository())
				{
					return repository.Projetos.Include(p => p.Gerente).Where(u => u.Id == Id).FirstOrDefault();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
		public List<string> FindByPart(Colaborador colaborador)
		{
			try
			{
				using (Repository repository = new Repository())
				{
					return repository.Projetos.Where(p => p.GerenteId == colaborador.Id || p.Colaboradores.Any(c => c.Id == colaborador.Id)).Select(p => p.Nome).ToList();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
