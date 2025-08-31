using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agendamentos.App.Models
{
    public class ServicoModel
    {
        public string? Nome { get; set; }
        public string? DuracaoMinutos { get; set; }
        public decimal? Preco { get; set; }
    }
}