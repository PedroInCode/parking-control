using back_parking_control.Data.Repository;
using back_parking_control.Model.DTO;

namespace frm_parking_control
{
    public partial class frm_RegistrarSaida : Form
    {
        private string numVaga;
        private int idVaga;
        private DadosSaidaVeiculo? dadosVeiculo = null;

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
            dadosVeiculo = SaidaRepository.BuscarMovimentacaoAbertaPorIdVaga(idVaga);

            if (dadosVeiculo != null)
            {
                mskPlacaveiculo.Text = dadosVeiculo.Placa;
                txtNomeCliente.Text = dadosVeiculo.NomeCliente;
                txtCorModelo.Text = $"{dadosVeiculo.Cor} / {dadosVeiculo.Modelo}";
                txtDtHoraEntrada.Text = dadosVeiculo.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");
                dtInfoDtSaida.Value = DateTime.Now.Date;
                dtInfoHrSaida.Value = DateTime.Today
                    .AddHours(DateTime.Now.Hour)
                    .AddMinutes(DateTime.Now.Minute);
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
    }
}
