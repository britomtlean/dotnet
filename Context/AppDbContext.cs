using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Web_API.Models;

namespace Web_API.Context
{
    public class AppDbContext : DbContext
    {

        //Construtor para receber a conexão
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        //Criacao de objeto para representar a minha tabela baseado na classe criada em Models
        public DbSet<Contato> contatos { get; set; }
    }
}
