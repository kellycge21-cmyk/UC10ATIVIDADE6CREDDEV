using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CredDev.Api.Models
{
    public class PagamentoRequest
    {
        public string ds_numero_cartao { get; set; }

        public string ds_cvv { get; set; }

        public decimal vl_compra { get; set; }

        public int? nr_parcelas { get; set; }
    }
}