using back_parking_control.Data.Repository;
using back_parking_control.Model;
using back_parking_control.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace back_parking_control.Service;

public static class TarifaService
{
    public static decimal CalcularPagamento(Permanencia tempoPermanencia)
    {
        decimal valorTotal = 0;

        DadosTarifa tarifaVigente = TarifaRepository.BuscarVigente()!;

        //horas incluidas 1 - 12 | horas adicionais - 6 | Pernoite - 35 | Diaria - 50

        if(tarifaVigente != null || tempoPermanencia != null)
        {
            if(tempoPermanencia.DiasPermanencia >= 1)
            {
                valorTotal += tarifaVigente.ValorDiaria * tempoPermanencia.DiasPermanencia;
            }
            if(tempoPermanencia.HorasTotalPermanencia >= 1)
            {
                valorTotal += tarifaVigente.ValorInicial;

                if(tempoPermanencia.HorasTotalPermanencia > 1)
                {
                    valorTotal += tarifaVigente.ValorHoraAdicional * (tempoPermanencia.HorasTotalPermanencia - 1);
                }
            }
        }

        return valorTotal;
    }
}
