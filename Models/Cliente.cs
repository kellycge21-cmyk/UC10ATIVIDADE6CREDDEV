using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredDev.Api.Models
{
    [Table("tb_cliente")]
        public class Cliente
        {
            [Key]
            [Column("cd_cliente")]
            public int Id { get; set; }

            [Column("nm_cliente")]
            public string Nome { get; set; }

            [Column("ds_cpf")]
            public string Cpf { get; set; }

            [Column("ds_email")]
            public string Email { get; set; }

            [Column("fl_ativo")]
            public bool Ativo { get; set;}

            [Column("dt_criacao")]
            public DateTime DataCriacao { get; set; }

            //Navegação
            public ICollection<Cartao> Cartoes { get; set;}
            public ICollection<Fatura> Faturas { get; set;}
        }
    }