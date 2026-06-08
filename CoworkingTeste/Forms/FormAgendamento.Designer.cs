namespace CoworkingTeste
{
    partial class FormAgendamento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAgendamento = new Label();
            comboBoxSala = new ComboBox();
            lblSelecionarSala = new Label();
            lblInicio = new Label();
            lblFim = new Label();
            dtpInicio = new DateTimePicker();
            dtpFim = new DateTimePicker();
            dgvAgendamento = new DataGridView();
            lblAgendamentosBanco = new Label();
            lblInfoAgendamento = new Label();
            btnCriarAgendamento = new Button();
            btnExcluirAgendamento = new Button();
            btnVoltaAgendamento = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAgendamento).BeginInit();
            SuspendLayout();
            // 
            // lblAgendamento
            // 
            lblAgendamento.AutoSize = true;
            lblAgendamento.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgendamento.Location = new Point(273, 61);
            lblAgendamento.Name = "lblAgendamento";
            lblAgendamento.Size = new Size(256, 50);
            lblAgendamento.TabIndex = 5;
            lblAgendamento.Text = "Agendamento";
            // 
            // comboBoxSala
            // 
            comboBoxSala.FormattingEnabled = true;
            comboBoxSala.Location = new Point(114, 161);
            comboBoxSala.Name = "comboBoxSala";
            comboBoxSala.Size = new Size(278, 28);
            comboBoxSala.TabIndex = 6;
            // 
            // lblSelecionarSala
            // 
            lblSelecionarSala.AutoSize = true;
            lblSelecionarSala.Location = new Point(114, 138);
            lblSelecionarSala.Name = "lblSelecionarSala";
            lblSelecionarSala.Size = new Size(118, 20);
            lblSelecionarSala.TabIndex = 7;
            lblSelecionarSala.Text = "Selecione a sala:";
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(113, 192);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(48, 20);
            lblInicio.TabIndex = 8;
            lblInicio.Text = "Inicio:";
            // 
            // lblFim
            // 
            lblFim.AutoSize = true;
            lblFim.Location = new Point(113, 244);
            lblFim.Name = "lblFim";
            lblFim.Size = new Size(36, 20);
            lblFim.TabIndex = 9;
            lblFim.Text = "Fim:";
            // 
            // dtpInicio
            // 
            dtpInicio.CustomFormat = "dd/MM/yy HH:mm";
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.Location = new Point(114, 215);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.ShowUpDown = true;
            dtpInicio.Size = new Size(278, 27);
            dtpInicio.TabIndex = 10;
            // 
            // dtpFim
            // 
            dtpFim.CustomFormat = "dd/MM/yy HH:mm";
            dtpFim.Format = DateTimePickerFormat.Custom;
            dtpFim.Location = new Point(113, 267);
            dtpFim.Name = "dtpFim";
            dtpFim.ShowUpDown = true;
            dtpFim.Size = new Size(279, 27);
            dtpFim.TabIndex = 11;
            // 
            // dgvAgendamento
            // 
            dgvAgendamento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgendamento.Location = new Point(419, 161);
            dgvAgendamento.Name = "dgvAgendamento";
            dgvAgendamento.RowHeadersWidth = 51;
            dgvAgendamento.Size = new Size(289, 159);
            dgvAgendamento.TabIndex = 12;
            // 
            // lblAgendamentosBanco
            // 
            lblAgendamentosBanco.AutoSize = true;
            lblAgendamentosBanco.Location = new Point(422, 138);
            lblAgendamentosBanco.Name = "lblAgendamentosBanco";
            lblAgendamentosBanco.Size = new Size(145, 20);
            lblAgendamentosBanco.TabIndex = 13;
            lblAgendamentosBanco.Text = "Lista agendamentos:";
            // 
            // lblInfoAgendamento
            // 
            lblInfoAgendamento.AutoSize = true;
            lblInfoAgendamento.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfoAgendamento.ForeColor = SystemColors.ControlDarkDark;
            lblInfoAgendamento.Location = new Point(419, 328);
            lblInfoAgendamento.Name = "lblInfoAgendamento";
            lblInfoAgendamento.Size = new Size(289, 17);
            lblInfoAgendamento.TabIndex = 14;
            lblInfoAgendamento.Text = "Selecione um agendamento da lista para exluir. ";
            // 
            // btnCriarAgendamento
            // 
            btnCriarAgendamento.Location = new Point(112, 313);
            btnCriarAgendamento.Name = "btnCriarAgendamento";
            btnCriarAgendamento.Size = new Size(120, 32);
            btnCriarAgendamento.TabIndex = 15;
            btnCriarAgendamento.Text = "Criar";
            btnCriarAgendamento.UseVisualStyleBackColor = true;
            btnCriarAgendamento.Click += btnCriarAgendamento_Click;
            // 
            // btnExcluirAgendamento
            // 
            btnExcluirAgendamento.Location = new Point(273, 313);
            btnExcluirAgendamento.Name = "btnExcluirAgendamento";
            btnExcluirAgendamento.Size = new Size(119, 32);
            btnExcluirAgendamento.TabIndex = 17;
            btnExcluirAgendamento.Text = "Excluir";
            btnExcluirAgendamento.UseVisualStyleBackColor = true;
            btnExcluirAgendamento.Click += btnExcluirAgendamento_Click;
            // 
            // btnVoltaAgendamento
            // 
            btnVoltaAgendamento.Location = new Point(12, 12);
            btnVoltaAgendamento.Name = "btnVoltaAgendamento";
            btnVoltaAgendamento.Size = new Size(84, 35);
            btnVoltaAgendamento.TabIndex = 18;
            btnVoltaAgendamento.Text = "Voltar";
            btnVoltaAgendamento.UseVisualStyleBackColor = true;
            btnVoltaAgendamento.Click += btnVoltaAgendamento_Click;
            // 
            // FormAgendamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltaAgendamento);
            Controls.Add(btnExcluirAgendamento);
            Controls.Add(btnCriarAgendamento);
            Controls.Add(lblInfoAgendamento);
            Controls.Add(lblAgendamentosBanco);
            Controls.Add(dgvAgendamento);
            Controls.Add(dtpFim);
            Controls.Add(dtpInicio);
            Controls.Add(lblFim);
            Controls.Add(lblInicio);
            Controls.Add(lblSelecionarSala);
            Controls.Add(comboBoxSala);
            Controls.Add(lblAgendamento);
            Name = "FormAgendamento";
            Text = "Coworking - Agendamento";
            Load += FormAgendamento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAgendamento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAgendamento;
        private ComboBox comboBoxSala;
        private Label lblSelecionarSala;
        private Label lblInicio;
        private Label lblFim;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFim;
        private DataGridView dgvAgendamento;
        private Label lblAgendamentosBanco;
        private Label lblInfoAgendamento;
        private Button btnCriarAgendamento;
        private Button btnExcluirAgendamento;
        private Button btnVoltaAgendamento;
    }
}