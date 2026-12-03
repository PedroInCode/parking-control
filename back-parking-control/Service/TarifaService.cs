using back_parking_control.Data.Repository;
using back_parking_control.Model;
using back_parking_control.Model.DTO;


namespace back_parking_control.Service;

public static class TarifaService
{
    public static decimal CalcularPagamento(int qtdDias, int qtdHoras, int qtdMinutos)
    {
        decimal valorTotal = 0;

        DadosTarifa tarifaVigente = TarifaRepository.BuscarVigente()!;

        //horas incluidas 1 - 12 | horas adicionais - 6 | Pernoite - 35 | Diaria - 50

        if(tarifaVigente != null)
        {
            //Calculo de Diaria
            if(qtdDias >= 1)
            {
                valorTotal += tarifaVigente.ValorDiaria * qtdDias;
            }
            //Minutos adicionais
            if (qtdMinutos >= 15)
            {
                valorTotal += tarifaVigente.ValorHoraAdicional;
            }
            //Calculo das horas
            if(qtdHoras >= 1)
            {
                valorTotal += tarifaVigente.ValorInicial; // Valor primeira hora

                //Valor horas Adicionais
                int horasAdicionais = qtdHoras - 1;

                valorTotal += tarifaVigente.ValorHoraAdicional * horasAdicionais;

            }
        }

        return valorTotal;
    }
}
