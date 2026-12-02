using back_parking_control.Data.Repository;
using back_parking_control.Model.DTO;

namespace frm_parking_control
{
    public partial class frm_RegistrarSaida : Form
    {
        private string numVaga;
        private int idVaga;
        private DadosSaidaVeiculo? dadosSaida = null;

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

                DateTime dataHoraSaida = dtInfoDtSaida.Value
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

        private int CalcularDiferencaHoras(DateTime dataHoraEntrada, DateTime dataHoraSaida)
        {
            TimeSpan diferenca = dataHoraSaida - dataHoraEntrada;
            MessageBox.Show($"Diferença de horas: {diferenca.TotalHours:F2} horas", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return (int)diferenca.TotalHours;
        }

        private void CalcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;
            
            int qtdHoras = (int)diferenca.TotalHours;
            int qtdMinutos = diferenca.Minutes;
            int dias = qtdHoras / 24;

            if(qtdHoras >= 24)
            {
                qtdHoras = qtdHoras % 24;
                string mensagemDias = dias == 1 ? "dia" : "dias";
                txtInfoTempoPermanencia.Text = $" {dias:D2} {mensagemDias}, {qtdHoras:D2} horas e {qtdMinutos:D2} minutos";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $" {qtdHoras:D2} horas e {qtdMinutos:D2} minutos";
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            AtualizarHorarioSaida();
        }
    }
}
