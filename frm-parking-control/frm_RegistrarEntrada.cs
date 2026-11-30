using back_parking_control.Data.Repository;
using back_parking_control.Model;
using back_parking_control.Model.DTO;

namespace frm_parking_control
{
    public partial class frm_RegistrarEntrada : Form
    {
        private string numVaga;
        private int idVaga;
        private DadosEntradaVeiculo? dadosVeiculo = null;

        public frm_RegistrarEntrada()
        {
            InitializeComponent();
        }

        public frm_RegistrarEntrada(string numVaga, int idVaga) : this()
        {
            this.numVaga = numVaga;
            this.idVaga = idVaga;
        }

        private void frm_RegistrarEntrada_Load(object sender, EventArgs e)
        {
            this.txtVagaSelecionada.Text = numVaga;
            this.txtVagaSelecionada.Enabled = false;
            dtInfoDtEntrada.Value = DateTime.Now;
            dtInfoHrEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);

        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {
            dadosVeiculo = new DadosEntradaVeiculo();
            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaveiculo.Text)!;

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veiculo não encontrado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                LimparCampos();
                return;
            }

            MessageBox.Show("Veiculo encontrado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRegistrarEntrada.Enabled = true;
            txtNomeCliente.Text = dadosVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosVeiculo.Cor} / {dadosVeiculo.Modelo}";
            btnRegistrarEntrada.Focus();
        }

        private void mskPlacaveiculo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscarPorPlaca_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }

            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date
                .AddHours(dtInfoHrEntrada.Value.Hour)
                .AddMinutes(dtInfoHrEntrada.Value.Minute)
                .AddSeconds(dtInfoHrEntrada.Value.Second);
            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idVaga = this.idVaga;
            int idFuncionario = 3;

            Movimentacao movimentacao = new(idVeiculo, idVaga, idFuncionario, dataHoraEntrada);

            MovimentacaoRepository.RegistrarEntrada(movimentacao);

            MessageBox.Show("Entrada registrada com sucesso!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }




        //metodo para limpeza de objetos
        private void LimparCampos()
        {
            mskPlacaveiculo.Clear();
            txtNomeCliente.Clear();
            txtCorModelo.Clear();
            mskPlacaveiculo.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();

            this.DialogResult= DialogResult.Cancel;

        }
    }
}
