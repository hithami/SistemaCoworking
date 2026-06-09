namespace CoworkingTeste
{
    partial class FormSala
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
            lblSala = new Label();
            txtbNomeSala = new TextBox();
            btnCriarSala = new Button();
            listBoxSala = new ListBox();
            btnExcluirSala = new Button();
            btnEditarSala = new Button();
            btnVoltaSala = new Button();
            lblNovaSala = new Label();
            lblLista = new Label();
            lblInfoSala = new Label();
            btnConfirmaEdicao = new Button();
            SuspendLayout();
            // 
            // lblSala
            // 
            lblSala.AutoSize = true;
            lblSala.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSala.Location = new Point(330, 61);
            lblSala.Name = "lblSala";
            lblSala.Size = new Size(105, 50);
            lblSala.TabIndex = 4;
            lblSala.Text = "Salas";
            // 
            // txtbNomeSala
            // 
            txtbNomeSala.Location = new Point(216, 153);
            txtbNomeSala.MaxLength = 50;
            txtbNomeSala.Name = "txtbNomeSala";
            txtbNomeSala.Size = new Size(225, 27);
            txtbNomeSala.TabIndex = 5;
            // 
            // btnCriarSala
            // 
            btnCriarSala.Location = new Point(447, 153);
            btnCriarSala.Name = "btnCriarSala";
            btnCriarSala.Size = new Size(111, 29);
            btnCriarSala.TabIndex = 6;
            btnCriarSala.Text = "Criar";
            btnCriarSala.UseVisualStyleBackColor = true;
            btnCriarSala.Click += btnCriarSala_Click;
            // 
            // listBoxSala
            // 
            listBoxSala.FormattingEnabled = true;
            listBoxSala.Location = new Point(215, 208);
            listBoxSala.Name = "listBoxSala";
            listBoxSala.Size = new Size(343, 124);
            listBoxSala.TabIndex = 7;
            // 
            // btnExcluirSala
            // 
            btnExcluirSala.Location = new Point(213, 358);
            btnExcluirSala.Name = "btnExcluirSala";
            btnExcluirSala.Size = new Size(99, 33);
            btnExcluirSala.TabIndex = 8;
            btnExcluirSala.Text = "Excluir Sala";
            btnExcluirSala.UseVisualStyleBackColor = true;
            btnExcluirSala.Click += btnExcluirSala_Click;
            // 
            // btnEditarSala
            // 
            btnEditarSala.Location = new Point(318, 358);
            btnEditarSala.Name = "btnEditarSala";
            btnEditarSala.Size = new Size(99, 33);
            btnEditarSala.TabIndex = 9;
            btnEditarSala.Text = "Editar Sala";
            btnEditarSala.UseVisualStyleBackColor = true;
            btnEditarSala.Click += btnEditarSala_Click;
            // 
            // btnVoltaSala
            // 
            btnVoltaSala.Location = new Point(12, 12);
            btnVoltaSala.Name = "btnVoltaSala";
            btnVoltaSala.Size = new Size(84, 35);
            btnVoltaSala.TabIndex = 10;
            btnVoltaSala.Text = "Voltar";
            btnVoltaSala.UseVisualStyleBackColor = true;
            btnVoltaSala.Click += btnVoltaSala_Click;
            // 
            // lblNovaSala
            // 
            lblNovaSala.AutoSize = true;
            lblNovaSala.Location = new Point(215, 130);
            lblNovaSala.Name = "lblNovaSala";
            lblNovaSala.Size = new Size(77, 20);
            lblNovaSala.TabIndex = 11;
            lblNovaSala.Text = "Nova sala:";
            // 
            // lblLista
            // 
            lblLista.AutoSize = true;
            lblLista.Location = new Point(215, 183);
            lblLista.Name = "lblLista";
            lblLista.Size = new Size(77, 20);
            lblLista.TabIndex = 12;
            lblLista.Text = "Lista Salas";
            // 
            // lblInfoSala
            // 
            lblInfoSala.AutoSize = true;
            lblInfoSala.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfoSala.ForeColor = SystemColors.ControlDarkDark;
            lblInfoSala.Location = new Point(213, 335);
            lblInfoSala.Name = "lblInfoSala";
            lblInfoSala.Size = new Size(288, 17);
            lblInfoSala.TabIndex = 13;
            lblInfoSala.Text = "Selecione uma sala da lista para exluir ou editar";
            // 
            // btnConfirmaEdicao
            // 
            btnConfirmaEdicao.Location = new Point(423, 358);
            btnConfirmaEdicao.Name = "btnConfirmaEdicao";
            btnConfirmaEdicao.Size = new Size(135, 33);
            btnConfirmaEdicao.TabIndex = 14;
            btnConfirmaEdicao.Text = "Confirmar Edição";
            btnConfirmaEdicao.UseVisualStyleBackColor = true;
            btnConfirmaEdicao.Click += btnConfirmaEdicao_Click;
            // 
            // FormSala
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirmaEdicao);
            Controls.Add(lblInfoSala);
            Controls.Add(lblLista);
            Controls.Add(lblNovaSala);
            Controls.Add(btnVoltaSala);
            Controls.Add(btnEditarSala);
            Controls.Add(btnExcluirSala);
            Controls.Add(listBoxSala);
            Controls.Add(btnCriarSala);
            Controls.Add(txtbNomeSala);
            Controls.Add(lblSala);
            Name = "FormSala";
            Text = "Coworking - Sala";
            Load += FormSala_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSala;
        private TextBox txtbNomeSala;
        private Button btnCriarSala;
        private ListBox listBoxSala;
        private Button btnExcluirSala;
        private Button btnEditarSala;
        private Button btnVoltaSala;
        private Label lblNovaSala;
        private Label lblLista;
        private Label lblInfoSala;
        private Button btnConfirmaEdicao;
    }
}