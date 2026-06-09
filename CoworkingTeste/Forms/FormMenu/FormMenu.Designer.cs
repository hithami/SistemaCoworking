namespace CoworkingTeste
{
    partial class FormMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSala = new Button();
            btnAgendamento = new Button();
            txtCoworking = new Label();
            SuspendLayout();
            // 
            // btnSala
            // 
            btnSala.Location = new Point(311, 164);
            btnSala.Name = "btnSala";
            btnSala.Size = new Size(167, 62);
            btnSala.TabIndex = 0;
            btnSala.Text = "Salas";
            btnSala.UseVisualStyleBackColor = true;
            btnSala.Click += btnSala_Click;
            // 
            // btnAgendamento
            // 
            btnAgendamento.Location = new Point(311, 235);
            btnAgendamento.Name = "btnAgendamento";
            btnAgendamento.Size = new Size(167, 62);
            btnAgendamento.TabIndex = 1;
            btnAgendamento.Text = "Agendamento";
            btnAgendamento.UseVisualStyleBackColor = true;
            btnAgendamento.Click += btnAgendamento_Click;
            // 
            // txtCoworking
            // 
            txtCoworking.AutoSize = true;
            txtCoworking.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoworking.Location = new Point(295, 69);
            txtCoworking.Name = "txtCoworking";
            txtCoworking.Size = new Size(199, 50);
            txtCoworking.TabIndex = 3;
            txtCoworking.Text = "Coworking";
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtCoworking);
            Controls.Add(btnAgendamento);
            Controls.Add(btnSala);
            Name = "FormMenu";
            Text = "Coworking - Menu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSala;
        private Button btnAgendamento;
        private Label txtCoworking;
    }
}
