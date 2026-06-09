namespace CoworkingTeste
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }
         
        //
        private void btnSala_Click(object sender, EventArgs e)
        {
            // Cria a janela de salas
            FormSala telaSalas = new FormSala();
            // Abre a janela de salas (menu continua aberto atrás)
            telaSalas.Show();
        }

        private void btnAgendamento_Click(object sender, EventArgs e)
        {
            // Cria a janela de agendamentos
            FormAgendamento telaAgendamento = new FormAgendamento();
            // Abre a janela de salas (menu continua aberto atrás)
            telaAgendamento.Show();
        }


    }
}
