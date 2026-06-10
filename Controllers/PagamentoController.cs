using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CredDev.Api.Models;
using CredDev.Api.Contexts;

namespace CredDev.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentoController : ControllerBase
    {
        private readonly CredDevApiContext _context;
        
        public PagamentoController(CredDevApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult ProcessarPagamento([FromBody] PagamentoRequest request)
        {
            string numeroLimpo = request.ds_numero_cartao.Replace(" ", "").Trim();
            string cvvLimpo = request.ds_cvv.Trim();

            var cartao = _context.Cartoes
                .Include(c => c.Cliente)
                .FirstOrDefault(c => c.NumeroCartao.Replace(" ", "") == numeroLimpo);

            if (cartao == null)
            {
                return BadRequest(new { status = "Erro", mensagem = "Cartão não encontrado."});
            }

            if (!cartao.Cliente.Ativo)
            {
                return BadRequest(new { status = "Erro", mensagem = "Cartão bloqueado ou inativo (cliente inativo)."});
            }

            if (cartao.Cvv != cvvLimpo)
            {
                return BadRequest(new { status = "Erro", mensagem = "Código de segurança (CVV) inválido."});
            }

            var faturasPendentes = _context.Faturas
                .Where(f => f.ClienteId == cartao.ClienteId && f.StatusFatura == "Pendente")
                .ToList();

            decimal limiteConsumido = faturasPendentes.Sum(f => f.ValorTotal);
            decimal limiteDisponivel = cartao.Limite - limiteConsumido;

            if (limiteDisponivel < request.vl_compra)
            {
                return BadRequest(new { status = "Erro", mensagem = "Saldo insuficiente."});
            }

            //TRANSAÇÃO APROVADA: Atualizar ou criar fatura 
            int mesAtual = DateTime.Now.Month;
            int anoAtual = DateTime.Now.Year;

            var faturaAtual = faturasPendentes.FirstOrDefault(f => f.Mes == mesAtual && f.Ano == anoAtual);

            string infoParcela = request.nr_parcelas.HasValue && request.nr_parcelas.Value > 1 ? $" (Parc 1/{request.nr_parcelas.Value})" : "";
            
            string descCompra = $"Compra: {request.vl_compra:C}{infoParcela}";

            if (faturaAtual != null)
            {
                faturaAtual.ValorTotal += request.vl_compra;
                faturaAtual.Detalhes += $" | {descCompra}";
            }
            else
            {
                //Cria nova fatura
                faturaAtual = new Fatura
                {
                    ClienteId = cartao.ClienteId,
                    Mes = mesAtual,
                    Ano = anoAtual,
                    ValorTotal = request.vl_compra,
                    StatusFatura = "Pendente",
                    Detalhes = descCompra
                };
                _context.Faturas.Add(faturaAtual);
            }
            _context.SaveChanges();

            decimal limiteRestante = limiteDisponivel - request.vl_compra;

            return Ok(new
            {
                status = "Sucesso",
                mensagem = "Pagamento aprovado com sucesso.",
                limite_restante = limiteRestante
            });
        }
    }
}