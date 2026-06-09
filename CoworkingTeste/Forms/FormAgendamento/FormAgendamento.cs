using System.Windows.Forms;
using CoworkingTeste.Models;
using CoworkingTeste.Repositories;

namespace CoworkingTeste
{
    public partial class FormAgendamento : Form 
    {
        // criando um objeto do repositório de agendamento para usar as funções de listar, inserir, excluir e atualizar os agendamentos no banco de dados
        private readonly AgendamentoRepository _repoAgendamento = new AgendamentoRepository();
        // criando um objeto do repositório de salas para usar as função de listar 
        private readonly SalaRepository _repoSala = new SalaRepository();
        public FormAgendamento()
        {
            InitializeComponent();
        }

        //função para carregar os agendamentos do banco de dados e mostrar no DataGridView quando a janela for carregada
        private void FormAgendamento_Load(object sender, EventArgs e)
        {
            CarregarSalas(); //chama a função para carregar as salas do banco de dados e mostrar no comboBox
            CarregarAgendamentos(); //chama a função para carregar os agendamentos do banco de dados e mostrar no DataGridView
        }

        //função para carregar as salas do banco de dados e mostrar no comboBox quando a janela for carregada
        private void CarregarSalas() 
        {
            try
            {
                comboBoxSala.Items.Clear(); //limpa o comboBox para evitar duplicação de itens 
                var lista = _repoSala.Listar(); //chama a função listar do repositório de salas para obter a lista de salas do banco de dados 
                 
                foreach (Sala sala in lista) //para cada sala na lista de salas obtida do banco de dados
                {
                    string item = sala.Id + " - " + sala.Nome; //cria um item com o formato "id - nome" para mostrar no comboBox 
                    comboBoxSala.Items.Add(item); //adiciona o item ao comboBox 
                } 

            }catch (Exception erro)
            {
                MessageBox.Show("Erro ao carregar salas: " + erro.Message);  
            }
        }

        // função para carregar os agendamentos do banco de dados e mostrar no DataGridView quando a janela for carregada
        private void CarregarAgendamentos()
        {
            try
            {
                var lista = _repoAgendamento.Listar(); //chama a função listar do repositório de agendamento para obter a lista de agendamentos do banco de dados 
                dgvAgendamento.DataSource = lista; //define a fonte de dados do DataGridView como a lista de agendamentos obtida do banco de dados para mostrar os agendamentos na tabela
                 
                //configura as colunas do DataGridView para mostrar os dados de forma mais legível para o usuário  
                dgvAgendamento.Columns["Id"].Visible = false; //oculta a coluna de id do agendamento, pois não é relevante para o usuário 
                dgvAgendamento.Columns["IdSala"].Visible = false; //oculta a coluna de id da sala, pois não é relevante para o usuário
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao carregar agendamentos: " + erro.Message);
            }
        }

        //função para fechar a janela de agendamento e voltar para o menu quando o botão "Voltar" for clicado
        private void btnVoltaAgendamento_Click(object sender, EventArgs e)
        {
            this.Close(); //fecha a janela de agendamento, voltando para o menu
        }

        //função para criar um novo agendamento no banco de dados com base na sala selecionada e nas datas e horas de início e fim selecionadas quando o botão "Criar Agendamento" for clicado
        private void btnCriarAgendamento_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxSala.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecione uma sala para o agendamento."); //avisa o usuário se não selecionou uma sala para o agendamento 
                    return;
                }

                if (dtpFim.Value <= dtpInicio.Value) //verifica se a data e hora de fim do agendamento é menor ou igual à data e hora de início, o que não é permitido para um agendamento válido 
                {
                    MessageBox.Show("A data e hora de fim do agendamento deve ser maior que a data e hora de início."); //avisa o usuário se a data e hora de fim do agendamento não for válida 
                    return;
                }

                string linhaSala = comboBoxSala.SelectedItem.ToString(); //pega a linha selecionada no comboBox de salas 
                int idSala = int.Parse(linhaSala.Split(' ')[0]); //separa o id da sala do nome usando o espaço como separador e converte para inteiro 

                _repoAgendamento.Inserir(idSala, dtpInicio.Value, dtpFim.Value); //chama a função inserir do repositório de agendamento para inserir um novo agendamento no banco de dados com base no id da sala selecionada e nas datas e horas de início e fim selecionadas 

                MessageBox.Show("Agendamento criado com sucesso!"); //avisa o usuário que o agendamento foi criado com sucesso 

                CarregarAgendamentos(); //recarrega os dados do DataGridView para mostrar o novo agendamento criado
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao criar agendamento: " + erro.Message); 
            }
        }

        private void btnExcluirAgendamento_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAgendamento.CurrentRow == null)
                {
                    MessageBox.Show("Por favor, selecione um agendamento para excluir."); //avisa o usuário se não selecionou um agendamento para excluir 
                    return; //para a execução do método se não houver um agendamento selecionado
                } 
                 
                int idAgendamento = (int)dgvAgendamento.CurrentRow.Cells["Id"].Value; //pega o id do agendamento selecionado na tabela usando o nome da coluna "Id" e converte para inteiro 
                DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir este agendamento?", "Confirmação", MessageBoxButtons.YesNo); //pergunta ao usuário se ele tem certeza que quer excluir o agendamento selecionado 
                 
                if (confirmacao == DialogResult.Yes)
                {
                    _repoAgendamento.Excluir(idAgendamento); //chama a função excluir do repositório de agendamento para excluir o agendamento do banco de dados com base no id do agendamento selecionado 
                    MessageBox.Show("Agendamento excluído com sucesso!"); //avisa o usuário que o agendamento foi excluído com sucesso 
                    CarregarAgendamentos(); //recarrega os dados do DataGridView para refletir a exclusão do agendamento
                } 

            }catch (Exception erro)
            {
                MessageBox.Show("Erro ao excluir agendamento: " + erro.Message);
            }
        }
    }
}
