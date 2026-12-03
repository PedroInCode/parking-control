using back_parking_control.Data.Repository;
using back_parking_control.Model;
using back_parking_control.Model.DTO;
using back_parking_control.Service;

namespace frm_parking_control
{
    public partial class frm_RegistrarSaida : Form
    {
        private string numVaga;
        private int idVaga;
        private DadosSaidaVeiculo? dadosSaida = null;
        decimal valorPagamento = 0;
        DateTime dataHoraSaida = DateTime.Now;

        public frm_RegistrarSaida()
        {
            InitializeComponent();
        }

        public frm_RegistrarSaida(string numVaga, int idVaga) : this()
        {
            this.numVaga = numVaga;
            this.idVaga = idVaga;
        }

        private void frm_RegistrarSaida_Load(object sender, EventArgs e)
        {
            txtNumeroVaga.Text = numVaga;
            dadosSaida = SaidaRepository.BuscarMovimentacaoAbertaPorIdVaga(idVaga);

            if (dadosSaida != null)
            {
                mskPlacaveiculo.Text = dadosSaida.Placa;
                txtNomeCliente.Text = dadosSaida.NomeCliente;
                txtCorModelo.Text = $"{dadosSaida.Cor} / {dadosSaida.Modelo}";
                txtDtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");
                AtualizarHorarioSaida();

                dataHoraSaida = dtInfoDtSaida.Value
                    .AddHours(dtInfoHrSaida.Value.Hour)
                    .AddMinutes(dtInfoHrSaida.Value.Minute)
                    .AddSeconds(dtInfoHrSaida.Value.Second);

                CalcularDiferencaPermanencia(dadosSaida.DataHoraEntrada, dataHoraSaida);
            }
            else
            {
                MessageBox.Show("Não foi possível encontrar a movimentação aberta para a vaga selecionada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();

            this.DialogResult = DialogResult.Cancel;
        }

        private void AtualizarHorarioSaida()
        {
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void CalcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;

            int qtdHoras = diferenca.Hours;
            int qtdMinutos = diferenca.Minutes;
            int qtdDias = diferenca.Days;

            valorPagamento = TarifaService.CalcularPagamento(qtdDias, qtdHoras, qtdMinutos);

            if (qtdDias >= 1)
            {
                txtInfoTempoPermanencia.Text =
                    $"{qtdDias.ToString()} {(qtdDias > 1 ? "dias" : "dia")}, " +
                    $"{qtdHoras:D2}:{qtdMinutos:D2}";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutos:D2}";
            }

            lblValorAPagar.Text = valorPagamento.ToString("C2");

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            AtualizarHorarioSaida();
        }

        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            if(dadosSaida == null)
            {
                MessageBox.Show("Não foi possível registrar a saída, pois não há movimentação aberta para a vaga selecionada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool sucesso = SaidaRepository.RegistrarSaida(dadosSaida.IdMovimentacao, dataHoraSaida, valorPagamento);

            if(sucesso)
            {
                MessageBox.Show("Saída registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocorreu um erro ao registrar a saída. Por favor, tente novamente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
