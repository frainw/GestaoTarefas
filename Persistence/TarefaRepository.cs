using Microsoft.EntityFrameworkCore;
using GestaoTarefas.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoTask.Persistence
{
    public class TarefaRepository
    {
        public void Save(Tarefa tarefa)
        {
            try
            {
                using (Repository repository = new Repository())
                {
                   if (tarefa.Id == 0)
                    {
                        repository.Tarefas.Add(tarefa);
                    }
                    else
                    {
                        repository.Tarefas.Entry(tarefa).State = 
                            EntityState.Modified;
                    }
                   repository.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Delete(Tarefa tarefa)
        {
            try
            {
                using(Repository repository = new())
                { 
                    repository.Tarefas.Attach(tarefa);
                    repository.Tarefas.Remove(tarefa);
                    repository.SaveChanges();
                }
				
			}
            catch (Exception)
            {
                throw;
            }
        }
        public List<Tarefa> FindAll()
        {
            try
            {
                using (Repository repository = new())
                {
                    return repository.Tarefas.ToList();
                }
            }

            catch (Exception)
            {
                throw;
            }
        }

        public List<Tarefa> FindByChecked()
        {

            try
            {
                using (Repository repository = new())
                {
                    return repository.Tarefas.Where(t => t.ConclusaoEfetiva.HasValue).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public String[] FindByAuthor(Colaborador colaborador)
        {
            using(Repository repository = new Repository())
            {
                return repository.Tarefas.Where(t => t.GerenteAuthorId == colaborador.Id).Select(t => t.Descricao.ToString()).ToArray();
            }
        }

        public List<Tarefa> FindByColaboration(Colaborador colaborador)
        {
            try
            {
                using(Repository repository = new Repository())
                {
                    return repository.Tarefas.Where(t => t.ColaboradorId == colaborador.Id || t.ColaboradorId == colaborador.Id).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<Tarefa> FindbyProjetoName(string projetoname)
        {
			try
			{
				using (Repository repository = new Repository())
				{
					return repository.Tarefas.Where(t => t.ProjetoPertencente.Nome == projetoname).ToList();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

    }
}
