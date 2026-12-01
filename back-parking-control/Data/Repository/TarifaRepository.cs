using back_parking_control.Model.DTO;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace back_parking_control.Data.Repository;

public class TarifaRepository
{
    /// <summary>
    /// Busca a tarifa vigente na data informada.
    /// Retorna null caso não exista tarifa válida.
    /// </summary>
    public static DadosTarifa? BuscarTarifaVigente(DateTime dataReferencia)
    {
        const string sql = @"
            SELECT
                id_tarifa AS IdTarifa,
                horas_incluidas AS HorasIncluidas,
                valor_inicial AS ValorInicial,
                valor_hora_adicional AS ValorHoraAdicional,
                valor_pernoite AS ValorPernoite,
                valor_diaria AS ValorDiaria,
                inicio_vigencia AS InicioVigencia,
                fim_vigencia AS FimVigencia

            FROM tarifas

            WHERE
                inicio_vigencia <= @dataReferencia
                AND (
                    fim_vigencia IS NULL
                    OR fim_vigencia >= @dataReferencia
                )

            ORDER BY inicio_vigencia DESC

            LIMIT 1;";

        using var comando = new MySqlCommand(sql);

        comando.Parameters.AddWithValue(
            "@dataReferencia",
            dataReferencia
        );

        using var leitor = Banco.ExecutarConsulta(comando);

        if (!leitor.Read())
            return null;

        return new DadosTarifa
        {
            IdTarifa = leitor.GetInt32("IdTarifa"),
            HorasIncluidas = leitor.GetInt32("HorasIncluidas"),

            ValorInicial = leitor.GetDecimal("ValorInicial"),
            ValorHoraAdicional = leitor.GetDecimal("ValorHoraAdicional"),
            ValorPerNoite = leitor.GetDecimal("ValorPernoite"),
            ValorDiaria = leitor.GetDecimal("ValorDiaria"),

            InicioVigencia = leitor.GetDateTime("InicioVigencia"),

            FimVigencia = leitor.IsDBNull(leitor.GetOrdinal("FimVigencia"))
                ? null
                : leitor.GetDateTime("FimVigencia")
        };
    }
}
