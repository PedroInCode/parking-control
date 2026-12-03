using back_parking_control.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace back_parking_control.Data.Repository;

public static class MovimentacaoRepository
{
    /// <summary>
    /// Registra uma entrada. A saída e o valor pago permanecem nulos até o encerramento.
    /// </summary>
    public static bool RegistrarEntrada(Movimentacao movimentacao)
    {
        const string sql = @"
                INSERT INTO movimentacoes
                    (id_veiculo, id_vaga, id_funcionario, entrada)
                VALUES
                    (@idVeiculo, @idVaga, @idFuncionario, @entrada);";

        using var comando = new MySqlCommand(sql);
        comando.Parameters.AddWithValue("@idVeiculo", movimentacao.IdVeiculo);
        comando.Parameters.AddWithValue("@idVaga", movimentacao.IdVaga);
        comando.Parameters.AddWithValue("@idFuncionario", movimentacao.IdFuncionario);
        comando.Parameters.AddWithValue("@entrada", movimentacao.Entrada);

        return Banco.ExecutarComando(comando) > 0;
    }
}
