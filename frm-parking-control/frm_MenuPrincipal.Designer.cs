namespace frm_parking_control
{
    partial class frm_MenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            GpnlMenu = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            GbtnSair = new Guna.UI2.WinForms.Guna2GradientButton();
            GbtnRegistrarEntrada = new Guna.UI2.WinForms.Guna2GradientButton();
            GbtnCadastroCliente = new Guna.UI2.WinForms.Guna2GradientButton();
            btnInicio = new Guna.UI2.WinForms.Guna2GradientButton();
            GpnlTitulo = new Guna.UI2.WinForms.Guna2Panel();
            GbtnEscondeMenu = new Guna.UI2.WinForms.Guna2Button();
            lblTitulo = new Label();
            GpnlTituloCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTituloSecao = new Label();
            lblSubtituloSecao = new Label();
            ctrlMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            ctrlMaximize = new Guna.UI2.WinForms.Guna2ControlBox();
            ctrlClose = new Guna.UI2.WinForms.Guna2ControlBox();
            GpnlPrincipal = new Guna.UI2.WinForms.Guna2Panel();
            pnlInicio = new Guna.UI2.WinForms.Guna2Panel();
            lblBoasVindas = new Label();
            lblInstrucao = new Label();
            btnAtalhoCliente = new Guna.UI2.WinForms.Guna2Button();
            btnAtalhoEntrada = new Guna.UI2.WinForms.Guna2Button();
            borderlessForm = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            dragCabecalho = new Guna.UI2.WinForms.Guna2DragControl(components);
            GpnlMenu.SuspendLayout();
            GpnlTitulo.SuspendLayout();
            GpnlTituloCard.SuspendLayout();
            GpnlPrincipal.SuspendLayout();
            pnlInicio.SuspendLayout();
            SuspendLayout();
            //
            // GpnlMenu
            //
            GpnlMenu.Controls.Add(GbtnSair);
            GpnlMenu.Controls.Add(GbtnRegistrarEntrada);
            GpnlMenu.Controls.Add(GbtnCadastroCliente);
            GpnlMenu.Controls.Add(btnInicio);
            GpnlMenu.Controls.Add(GpnlTitulo);
            GpnlMenu.Dock = DockStyle.Left;
            GpnlMenu.FillColor = Color.FromArgb(10, 42, 92);
            GpnlMenu.FillColor2 = Color.FromArgb(10, 42, 92);
            GpnlMenu.FillColor3 = Color.FromArgb(5, 31, 71);
            GpnlMenu.FillColor4 = Color.FromArgb(5, 31, 71);
            GpnlMenu.Location = new Point(0, 0);
            GpnlMenu.Name = "GpnlMenu";
            GpnlMenu.Size = new Size(221, 651);
            GpnlMenu.TabIndex = 0;
            //
            // GpnlTitulo
            //
            GpnlTitulo.Controls.Add(GbtnEscondeMenu);
            GpnlTitulo.Controls.Add(lblTitulo);
            GpnlTitulo.Dock = DockStyle.Top;
            GpnlTitulo.FillColor = Color.FromArgb(5, 31, 71);
            GpnlTitulo.Location = new Point(0, 0);
            GpnlTitulo.Name = "GpnlTitulo";
            GpnlTitulo.Size = new Size(221, 67);
            GpnlTitulo.TabIndex = 0;
            //
            // GbtnEscondeMenu
            //
            GbtnEscondeMenu.BorderRadius = 6;
            GbtnEscondeMenu.Cursor = Cursors.Hand;
            GbtnEscondeMenu.FillColor = Color.FromArgb(5, 31, 71);
            GbtnEscondeMenu.Font = new Font("Segoe UI", 15F);
            GbtnEscondeMenu.ForeColor = Color.White;
            GbtnEscondeMenu.HoverState.FillColor = Color.FromArgb(20, 62, 125);
            GbtnEscondeMenu.Location = new Point(11, 11);
            GbtnEscondeMenu.Name = "GbtnEscondeMenu";
            GbtnEscondeMenu.Size = new Size(48, 45);
            GbtnEscondeMenu.TabIndex = 0;
            GbtnEscondeMenu.Text = "☰";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Arial", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(66, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "UrbanPark";
            //
            // btnInicio
            //
            btnInicio.Animated = true;
            btnInicio.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            btnInicio.Checked = true;
            btnInicio.CheckedState.FillColor = Color.FromArgb(39, 133, 43);
            btnInicio.CheckedState.FillColor2 = Color.FromArgb(39, 133, 43);
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.Dock = DockStyle.Top;
            btnInicio.FillColor = Color.Transparent;
            btnInicio.FillColor2 = Color.Transparent;
            btnInicio.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            btnInicio.ForeColor = Color.White;
            btnInicio.HoverState.FillColor = Color.FromArgb(20, 62, 125);
            btnInicio.HoverState.FillColor2 = Color.FromArgb(20, 62, 125);
            btnInicio.Location = new Point(0, 67);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(221, 50);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Início";
            btnInicio.TextAlign = HorizontalAlignment.Left;
            btnInicio.TextOffset = new Point(14, 0);
            //
            // GbtnCadastroCliente
            //
            GbtnCadastroCliente.Animated = true;
            GbtnCadastroCliente.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            GbtnCadastroCliente.CheckedState.FillColor = Color.FromArgb(39, 133, 43);
            GbtnCadastroCliente.CheckedState.FillColor2 = Color.FromArgb(39, 133, 43);
            GbtnCadastroCliente.Cursor = Cursors.Hand;
            GbtnCadastroCliente.Dock = DockStyle.Top;
            GbtnCadastroCliente.FillColor = Color.Transparent;
            GbtnCadastroCliente.FillColor2 = Color.Transparent;
            GbtnCadastroCliente.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            GbtnCadastroCliente.ForeColor = Color.White;
            GbtnCadastroCliente.HoverState.FillColor = Color.FromArgb(20, 62, 125);
            GbtnCadastroCliente.HoverState.FillColor2 = Color.FromArgb(20, 62, 125);
            GbtnCadastroCliente.Location = new Point(0, 117);
            GbtnCadastroCliente.Name = "GbtnCadastroCliente";
            GbtnCadastroCliente.Size = new Size(221, 50);
            GbtnCadastroCliente.TabIndex = 2;
            GbtnCadastroCliente.Text = "Cadastro de Cliente";
            GbtnCadastroCliente.TextAlign = HorizontalAlignment.Left;
            GbtnCadastroCliente.TextOffset = new Point(14, 0);
            //
            // GbtnRegistrarEntrada
            //
            GbtnRegistrarEntrada.Animated = true;
            GbtnRegistrarEntrada.Cursor = Cursors.Hand;
            GbtnRegistrarEntrada.Dock = DockStyle.Top;
            GbtnRegistrarEntrada.FillColor = Color.Transparent;
            GbtnRegistrarEntrada.FillColor2 = Color.Transparent;
            GbtnRegistrarEntrada.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            GbtnRegistrarEntrada.ForeColor = Color.White;
            GbtnRegistrarEntrada.HoverState.FillColor = Color.FromArgb(20, 62, 125);
            GbtnRegistrarEntrada.HoverState.FillColor2 = Color.FromArgb(20, 62, 125);
            GbtnRegistrarEntrada.Location = new Point(0, 167);
            GbtnRegistrarEntrada.Name = "GbtnRegistrarEntrada";
            GbtnRegistrarEntrada.Size = new Size(221, 50);
            GbtnRegistrarEntrada.TabIndex = 3;
            GbtnRegistrarEntrada.Text = "Registrar Entrada";
            GbtnRegistrarEntrada.TextAlign = HorizontalAlignment.Left;
            GbtnRegistrarEntrada.TextOffset = new Point(14, 0);
            //
            // GbtnSair
            //
            GbtnSair.Animated = true;
            GbtnSair.Cursor = Cursors.Hand;
            GbtnSair.Dock = DockStyle.Bottom;
            GbtnSair.FillColor = Color.Transparent;
            GbtnSair.FillColor2 = Color.Transparent;
            GbtnSair.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            GbtnSair.ForeColor = Color.White;
            GbtnSair.HoverState.FillColor = Color.FromArgb(184, 50, 50);
            GbtnSair.HoverState.FillColor2 = Color.FromArgb(184, 50, 50);
            GbtnSair.Location = new Point(0, 601);
            GbtnSair.Name = "GbtnSair";
            GbtnSair.Size = new Size(221, 50);
            GbtnSair.TabIndex = 4;
            GbtnSair.Text = "Sair";
            GbtnSair.TextAlign = HorizontalAlignment.Left;
            GbtnSair.TextOffset = new Point(14, 0);
            //
            // GpnlTituloCard
            //
            GpnlTituloCard.Controls.Add(ctrlClose);
            GpnlTituloCard.Controls.Add(ctrlMaximize);
            GpnlTituloCard.Controls.Add(ctrlMinimize);
            GpnlTituloCard.Controls.Add(lblSubtituloSecao);
            GpnlTituloCard.Controls.Add(lblTituloSecao);
            GpnlTituloCard.Dock = DockStyle.Top;
            GpnlTituloCard.FillColor = Color.White;
            GpnlTituloCard.FillColor2 = Color.White;
            GpnlTituloCard.FillColor3 = Color.White;
            GpnlTituloCard.FillColor4 = Color.White;
            GpnlTituloCard.Location = new Point(221, 0);
            GpnlTituloCard.Name = "GpnlTituloCard";
            GpnlTituloCard.Size = new Size(1050, 67);
            GpnlTituloCard.TabIndex = 1;
            //
            // lblTituloSecao
            //
            lblTituloSecao.AutoSize = true;
            lblTituloSecao.BackColor = Color.Transparent;
            lblTituloSecao.Font = new Font("Arial", 15.75F, FontStyle.Bold);
            lblTituloSecao.ForeColor = Color.FromArgb(5, 31, 71);
            lblTituloSecao.Location = new Point(24, 12);
            lblTituloSecao.Name = "lblTituloSecao";
            lblTituloSecao.TabIndex = 0;
            lblTituloSecao.Text = "Menu Principal";
            //
            // lblSubtituloSecao
            //
            lblSubtituloSecao.AutoSize = true;
            lblSubtituloSecao.BackColor = Color.Transparent;
            lblSubtituloSecao.Font = new Font("Arial", 9.75F);
            lblSubtituloSecao.ForeColor = Color.FromArgb(90, 90, 90);
            lblSubtituloSecao.Location = new Point(26, 41);
            lblSubtituloSecao.Name = "lblSubtituloSecao";
            lblSubtituloSecao.TabIndex = 1;
            lblSubtituloSecao.Text = "Escolha uma opção";
            //
            // ctrlMinimize
            //
            ctrlMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ctrlMinimize.BorderRadius = 6;
            ctrlMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            ctrlMinimize.FillColor = Color.White;
            ctrlMinimize.HoverState.FillColor = Color.FromArgb(218, 218, 218);
            ctrlMinimize.IconColor = Color.FromArgb(5, 31, 71);
            ctrlMinimize.Location = new Point(887, 19);
            ctrlMinimize.Name = "ctrlMinimize";
            ctrlMinimize.Size = new Size(45, 29);
            ctrlMinimize.TabIndex = 2;
            //
            // ctrlMaximize
            //
            ctrlMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ctrlMaximize.BorderRadius = 6;
            ctrlMaximize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            ctrlMaximize.FillColor = Color.White;
            ctrlMaximize.HoverState.FillColor = Color.FromArgb(218, 218, 218);
            ctrlMaximize.IconColor = Color.FromArgb(5, 31, 71);
            ctrlMaximize.Location = new Point(938, 19);
            ctrlMaximize.Name = "ctrlMaximize";
            ctrlMaximize.Size = new Size(45, 29);
            ctrlMaximize.TabIndex = 3;
            //
            // ctrlClose
            //
            ctrlClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ctrlClose.BorderRadius = 6;
            ctrlClose.FillColor = Color.White;
            ctrlClose.HoverState.FillColor = Color.FromArgb(184, 50, 50);
            ctrlClose.HoverState.IconColor = Color.White;
            ctrlClose.IconColor = Color.FromArgb(5, 31, 71);
            ctrlClose.Location = new Point(989, 19);
            ctrlClose.Name = "ctrlClose";
            ctrlClose.Size = new Size(45, 29);
            ctrlClose.TabIndex = 4;
            //
            // GpnlPrincipal
            //
            GpnlPrincipal.Controls.Add(pnlInicio);
            GpnlPrincipal.Dock = DockStyle.Fill;
            GpnlPrincipal.FillColor = Color.FromArgb(240, 240, 240);
            GpnlPrincipal.Location = new Point(221, 67);
            GpnlPrincipal.Name = "GpnlPrincipal";
            GpnlPrincipal.Size = new Size(1050, 584);
            GpnlPrincipal.TabIndex = 2;
            //
            // pnlInicio
            //
            pnlInicio.Controls.Add(btnAtalhoEntrada);
            pnlInicio.Controls.Add(btnAtalhoCliente);
            pnlInicio.Controls.Add(lblInstrucao);
            pnlInicio.Controls.Add(lblBoasVindas);
            pnlInicio.Dock = DockStyle.Fill;
            pnlInicio.FillColor = Color.FromArgb(240, 240, 240);
            pnlInicio.Location = new Point(0, 0);
            pnlInicio.Name = "pnlInicio";
            pnlInicio.Size = new Size(1050, 584);
            pnlInicio.TabIndex = 0;
            //
            // lblBoasVindas
            //
            lblBoasVindas.AutoSize = true;
            lblBoasVindas.BackColor = Color.Transparent;
            lblBoasVindas.Font = new Font("Arial", 21.75F, FontStyle.Bold);
            lblBoasVindas.ForeColor = Color.FromArgb(5, 31, 71);
            lblBoasVindas.Location = new Point(40, 40);
            lblBoasVindas.Name = "lblBoasVindas";
            lblBoasVindas.TabIndex = 0;
            lblBoasVindas.Text = "Bem-vindo ao UrbanPark";
            //
            // lblInstrucao
            //
            lblInstrucao.AutoSize = true;
            lblInstrucao.BackColor = Color.Transparent;
            lblInstrucao.Font = new Font("Arial", 14.25F);
            lblInstrucao.ForeColor = Color.Black;
            lblInstrucao.Location = new Point(42, 86);
            lblInstrucao.Name = "lblInstrucao";
            lblInstrucao.TabIndex = 1;
            lblInstrucao.Text = "Selecione uma opção para começar.";
            //
            // btnAtalhoCliente
            //
            btnAtalhoCliente.BackColor = Color.Transparent;
            btnAtalhoCliente.BorderColor = Color.FromArgb(205, 210, 218);
            btnAtalhoCliente.BorderRadius = 12;
            btnAtalhoCliente.BorderThickness = 1;
            btnAtalhoCliente.Cursor = Cursors.Hand;
            btnAtalhoCliente.FillColor = Color.White;
            btnAtalhoCliente.Font = new Font("Arial", 14.25F, FontStyle.Bold);
            btnAtalhoCliente.ForeColor = Color.FromArgb(5, 31, 71);
            btnAtalhoCliente.HoverState.BorderColor = Color.FromArgb(39, 133, 43);
            btnAtalhoCliente.HoverState.FillColor = Color.FromArgb(235, 246, 235);
            btnAtalhoCliente.Location = new Point(40, 140);
            btnAtalhoCliente.Name = "btnAtalhoCliente";
            btnAtalhoCliente.Size = new Size(300, 160);
            btnAtalhoCliente.TabIndex = 2;
            btnAtalhoCliente.Text = "Cadastro de Cliente";
            //
            // btnAtalhoEntrada
            //
            btnAtalhoEntrada.BackColor = Color.Transparent;
            btnAtalhoEntrada.BorderColor = Color.FromArgb(205, 210, 218);
            btnAtalhoEntrada.BorderRadius = 12;
            btnAtalhoEntrada.BorderThickness = 1;
            btnAtalhoEntrada.Cursor = Cursors.Hand;
            btnAtalhoEntrada.FillColor = Color.White;
            btnAtalhoEntrada.Font = new Font("Arial", 14.25F, FontStyle.Bold);
            btnAtalhoEntrada.ForeColor = Color.FromArgb(5, 31, 71);
            btnAtalhoEntrada.HoverState.BorderColor = Color.FromArgb(39, 133, 43);
            btnAtalhoEntrada.HoverState.FillColor = Color.FromArgb(235, 246, 235);
            btnAtalhoEntrada.Location = new Point(370, 140);
            btnAtalhoEntrada.Name = "btnAtalhoEntrada";
            btnAtalhoEntrada.Size = new Size(300, 160);
            btnAtalhoEntrada.TabIndex = 3;
            btnAtalhoEntrada.Text = "Registrar Entrada";
            //
            // borderlessForm
            //
            borderlessForm.BorderRadius = 10;
            borderlessForm.ContainerControl = this;
            borderlessForm.TransparentWhileDrag = true;
            //
            // dragCabecalho
            //
            dragCabecalho.TargetControl = GpnlTituloCard;
            //
            // frm_MenuPrincipal
            //
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1271, 651);
            Controls.Add(GpnlPrincipal);
            Controls.Add(GpnlTituloCard);
            Controls.Add(GpnlMenu);
            Font = new Font("Arial", 14.25F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 4, 5, 4);
            Name = "frm_MenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UrbanPark | Menu Principal";
            GpnlMenu.ResumeLayout(false);
            GpnlTitulo.ResumeLayout(false);
            GpnlTitulo.PerformLayout();
            GpnlTituloCard.ResumeLayout(false);
            GpnlTituloCard.PerformLayout();
            GpnlPrincipal.ResumeLayout(false);
            pnlInicio.ResumeLayout(false);
            pnlInicio.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel GpnlMenu;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel GpnlTituloCard;
        private Guna.UI2.WinForms.Guna2Panel GpnlTitulo;
        private Guna.UI2.WinForms.Guna2GradientButton btnInicio;
        private Guna.UI2.WinForms.Guna2GradientButton GbtnCadastroCliente;
        private Guna.UI2.WinForms.Guna2GradientButton GbtnRegistrarEntrada;
        private Guna.UI2.WinForms.Guna2GradientButton GbtnSair;
        private Label lblTitulo;
        private Label lblTituloSecao;
        private Label lblSubtituloSecao;
        private Guna.UI2.WinForms.Guna2Panel GpnlPrincipal;
        private Guna.UI2.WinForms.Guna2Panel pnlInicio;
        private Label lblBoasVindas;
        private Label lblInstrucao;
        private Guna.UI2.WinForms.Guna2Button btnAtalhoCliente;
        private Guna.UI2.WinForms.Guna2Button btnAtalhoEntrada;
        private Guna.UI2.WinForms.Guna2Button GbtnEscondeMenu;
        private Guna.UI2.WinForms.Guna2ControlBox ctrlMinimize;
        private Guna.UI2.WinForms.Guna2ControlBox ctrlMaximize;
        private Guna.UI2.WinForms.Guna2ControlBox ctrlClose;
        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessForm;
        private Guna.UI2.WinForms.Guna2DragControl dragCabecalho;
    }
}
