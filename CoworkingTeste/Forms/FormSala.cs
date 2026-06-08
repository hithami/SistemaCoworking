using System.Windows.Forms;
using CoworkingTeste.Models;
using CoworkingTeste.Repositories;


namespace CoworkingTeste
{
    public partial class FormSala : Form
    {
        //criando um objeto do repositório de salas para usar as funções de listar, inserir, excluir e atualizar as salas no banco de dados
        private readonly SalaRepository _repo = new SalaRepository();
        public FormSala()
        {
            InitializeComponent();
        }

        //função para carregar as salas do banco de dados e mostrar na listbox quando a janela for carregada
        private void FormSala_Load(object sender, EventArgs e)
        {
            CarregarSalas(); //chama a função para carregar as salas do banco de dados e mostrar na listbox
        }

        //função para carregar as salas do banco de dados e mostrar na listbox quando a janela for carregada
        private void CarregarSalas()
        {
            try //tenta carregar as salas do banco de dados e mostrar na listbox, se houver algum erro, captura a exceção e mostra uma mensagem de erro para o usuário
            {
                listBoxSala.Items.Clear(); //limpa a listbox para evitar duplicação de itens 
                var lista = _repo.Listar(); //chama a função listar do repositório para obter a lista de salas do banco de dados 

                foreach (Sala sala in lista) //para cada sala na lista de salas obtida do banco de dados
                {
                    string item = sala.Id + " - " + sala.Nome; //cria um item com o formato "id - nome" para mostrar na listbox 
                    listBoxSala.Items.Add(item); //adiciona o item à listbox 
                }
            }
            catch (Exception erro) //captura qualquer erro que possa ocorrer durante a conexão com o banco de dados ou a leitura dos dados e exibe uma mensagem de erro para o usuário
            {
                MessageBox.Show("Erro ao carregar salas: " + erro.Message); //avisa o usuário se houve algum erro 
            }

        }
        //função para fechar a janela de salas e voltar para o menu quando o botão "Voltar" for clicado
        private void btnVoltaSala_Click(object sender, EventArgs e)
        {
            this.Close(); //fecha a janela de salas, voltando para o menu
        }

        //função para criar uma nova sala no banco de dados com o nome digitado na caixa de texto quando o botão "Criar Sala" for clicado
        private void btnCriarSala_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtbNomeSala.Text))
                {
                    MessageBox.Show("Digite um nome para a sala.");
                    return;
                }

                _repo.Inserir(txtbNomeSala.Text); //chama a função inserir do repositório para criar uma nova sala no banco de dados com o nome digitado na caixa de texto 
                MessageBox.Show("Sala criada com sucesso!"); //avisa o usuário que a sala foi criada 

                txtbNomeSala.Clear(); //limpa a caixa de texto para o próximo uso 
                CarregarSalas(); //recarrega a lista de salas para mostrar a nova sala criada
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao criar sala: " + erro.Message); //avisa o usuário se houve algum erro 
            }
        }

        //função para excluir a sala selecionada na listbox do banco de dados quando o botão "Excluir Sala" for clicado
        private void btnExcluirSala_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxSala.SelectedItem == null)
                {
                    MessageBox.Show("Selecione uma sala para excluir.");
                    return;
                }

                string linhaSelecionada = listBoxSala.SelectedItem.ToString();
                int idSala = int.Parse(linhaSelecionada.Split(' ')[0]); //separa o id da sala do nome usando o espaço como separador e converte para inteiro ]

                DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir esta sala?", "Confirmação", MessageBoxButtons.YesNo); //pergunta ao usuário se ele tem certeza que quer excluir a sala selecionada 

                if (confirmacao == DialogResult.Yes)
                {
                    _repo.Excluir(idSala); //chama a função excluir do repositório para excluir a sala do banco de dados com base no id da sala selecionada 
                    MessageBox.Show("Sala excluída com sucesso!"); //avisa o usuário que a sala foi excluída 
                    CarregarSalas(); //recarrega a lista de salas para refletir a exclusão
                }



            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao excluir sala: " + erro.Message);
            }
        }

        //função para preparar a edição da sala selecionada na listbox, preenchendo a caixa de texto com o nome da sala para que o usuário possa editar, quando o botão "Editar Sala" for clicado
        private void btnEditarSala_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxSala.SelectedItem == null)
                {
                    MessageBox.Show("Selecione uma sala para editar.");
                    return;
                }

                string linhaSelecionada = listBoxSala.SelectedItem.ToString(); //pega a linha selecionada na listbox  
                string novoNome = linhaSelecionada.Substring(linhaSelecionada.IndexOf("-") + 2); //separa o nome da sala do id usando o espaço como separador (considerando que o formato é "id - nome") 

                txtbNomeSala.Text = novoNome; //preenche a caixa de texto com o nome da sala selecionada para que o usuário possa editar

            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao preparar edição: " + erro.Message);
            }
        }

        //função para confirmar a edição da sala selecionada na listbox, atualizando o nome da sala no banco de dados com o novo nome digitado na caixa de texto quando o botão "Confirmar Edição" for clicado
        private void btnConfirmaEdicao_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxSala.SelectedItem == null)
                {
                    MessageBox.Show("Selecione uma sala para confirmar a edição.");
                    return;
                } else if (string.IsNullOrWhiteSpace(txtbNomeSala.Text))
                {
                    MessageBox.Show("Digite um nome para a sala.");
                    return;
                }

                string linhaSelecionada = listBoxSala.SelectedItem.ToString(); //pega a linha selecionada na listbox
                int idSala = int.Parse(linhaSelecionada.Split(' ')[0]); //separa o id da sala do nome usando o espaço como separador e converte para inteiro 

                DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja editar esta sala?", "Confirmação", MessageBoxButtons.YesNo); //pergunta ao usuário se ele tem certeza que quer editar a sala selecionada 

                if (confirmacao == DialogResult.Yes)
                {
                    _repo.Atualizar(idSala, txtbNomeSala.Text); //chama a função atualizar do repositório para atualizar o nome da sala no banco de dados com base no id da sala selecionada e no novo nome digitado na caixa de texto 
                    MessageBox.Show("Sala editada com sucesso!"); //avisa o usuário que a sala foi editada 
                    CarregarSalas(); //recarrega a lista de salas para refletir a edição 
                    txtbNomeSala.Clear(); //limpa a caixa de texto para o próximo uso
                }
            } catch (Exception erro)
            {
                MessageBox.Show("Erro ao editar sala: " + erro.Message); 
            }
        }
    }
}   
