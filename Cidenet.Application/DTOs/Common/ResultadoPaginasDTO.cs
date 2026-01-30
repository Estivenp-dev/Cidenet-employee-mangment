using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.DTOs.Common
{
    public class ResultadoPaginasDTO<T>
    {
        // Lista de items de tipo T
        public List<T> Items { get; set; } = new();
        public int Pagina { get; set; }
        public int TamañoPagina { get; set; }
        public int TotalItems { get; set; }

        // Calculo del total de paginas
        public int TotalPages =>
            (int)Math.Ceiling((double)TotalItems / TamañoPagina);

    }
}