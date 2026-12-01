using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace back_parking_control.Model.DTO;

public class DadosTarifa
{
    public int IdTarifa { get; set; }
    public int HorasIncluidas { get; set; }
    public decimal ValorInicial { get; set; }
    public decimal ValorHoraAdicional { get; set; }
    public decimal ValorPerNoite { get; set; }
    public decimal ValorDiaria { get; set; }
    public DateTime InicioVigencia { get; set; }
    public DateTime? FimVigencia { get; set; } 
}
