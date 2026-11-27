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

        public void Save(Projeto projeto) {
            try
            {
                using (Repository repository = new Repository())
                {
                    if (projeto.Id == 0)
                    {

                        repository.Projetos.Add(projeto);
                    }
                    else
                    {
                        repository.Projetos.Entry(projeto).State = EntityState.Modified;
                    }

                    repository.SaveChanges();
                }
            }
            }


            catch (Exception)
            {
                throw;
            }
        }
    
}





