using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredDev.Api.Models
{
    [Table("tb_cartao_credito")]
    public class Cartao
    {
        [Key]
        [Column("cd_cartao")]
        public int Id { get; set; }

        [Column("cd_cliente")]
        public int ClienteId { get; set; }

        [Column("ds_numero")]
        public string NumeroCartao { get; set; }

        [Column("ds_cvv")]
        public string Cvv { get; set; }

        [Column("ds_validade")]
        public string Validade { get; set; }

        [Column("vl_limite")]
        public decimal Limite { get; set; }

        //Navegação
        public Cliente Cliente { get; set; }
    }
}