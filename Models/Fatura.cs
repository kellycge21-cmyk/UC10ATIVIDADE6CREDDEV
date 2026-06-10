using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredDev.Api.Models
{
    [Table("tb_fatura")]
    public class Fatura
    {
        [Key]
        [Column("cd_fatura")]
        public int Id { get; set; }

        [Column("cd_cliente")]
        public int ClienteId { get; set; }

        [Column("qt_mes")]
        public int Mes { get; set; }

        [Column("qt_ano")]
        public int Ano { get; set; }

        [Column("vl_total")]
        public decimal ValorTotal { get; set; }

        [Column("st_fatura")]
        public string StatusFatura { get; set; } // 'Pendente', 'Paga', etc.

        [Column("ds_detalhes")]
        public string Detalhes { get; set; }

        //Navegação
        public Cliente Cliente { get; set; }
    }
}