using Microsoft.EntityFrameworkCore;
using GestaoTarefas.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoTask.Persistence
{
    public class Repository : DbContext
    {
        private string _connectionParams = @"server=127.0.0.1;port=3306;uid=root;pwd=aluno;database=gestaotarefas";

        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Colaborador> Colaboradores { get; set; }
        public DbSet<Projeto> Projetos { get; set; }

        public Repository() => Database.EnsureCreated();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_connectionParams);
        }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Gerente -> Projetos 
			modelBuilder.Entity<Projeto>()
				.HasOne(p => p.Gerente)
				.WithMany(c => c.ProjetosGerenciados)
				.HasForeignKey(p => p.GerenteId);

			// Projeto -> Tarefas 
			modelBuilder.Entity<Projeto>()
				.HasMany(p => p.TarefasProjeto)
				.WithOne(t => t.ProjetoPertencente)
				.HasForeignKey(t => t.ProjetoPertencenteId);

			// Projeto <-> Colaborador
			modelBuilder.Entity<Projeto>()
				.HasMany(p => p.Colaboradores)
				.WithMany(c => c.ProjetosColaborados);

			// Colaborador -> Tarefas 
			modelBuilder.Entity<Colaborador>()
				.HasMany(c => c.Tarefas)
				.WithOne(t => t.Colaborador)
				.HasForeignKey(t => t.ColaboradorId);
			modelBuilder.Entity<Projeto>()
			.Property(p => p.Id)
			.ValueGeneratedOnAdd();
		}
	}
}

