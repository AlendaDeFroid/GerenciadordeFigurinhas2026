using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GerenciadorFigurinhas.Models;
using GerenciadorFigurinhas.Data;

namespace GerenciadorFigurinhas
{
    public partial class FormCadastro : Form
    {
        private PictureBox pbFoto;
        private TextBox txtNome;
        private ComboBox cbSelecao;
        private ComboBox cbTipo;
        private CheckBox chkObtido;
        private CheckBox chkDesejado;
        private Button btnSalvar;
        private Button btnSelecionarFoto;
        private string caminhoFotoAtual = "";

        private Figurinha figurinhaAtual;

        public FormCadastro(Figurinha fig = null)
        {
            InitializeComponent();
            ConfigurarInterface();
            
            if (fig != null)
            {
                figurinhaAtual = fig;
                PreencherCampos();
            }
        }

        private void ConfigurarInterface()
        {
            this.Text = "Cadastro de Figurinha";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            var fontPadrao = new Font("Segoe UI", 10);

            // Título
            var lblTitulo = new Label { Text = "Nova Figurinha", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(0, 155, 58), Location = new Point(20, 20), AutoSize = true };
            this.Controls.Add(lblTitulo);

            // Foto
            pbFoto = new PictureBox { Location = new Point(20, 60), Size = new Size(150, 200), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            btnSelecionarFoto = new Button { Text = "Selecionar Foto", Location = new Point(20, 270), Size = new Size(150, 30), Font = fontPadrao, BackColor = Color.LightGray };
            btnSelecionarFoto.Click += BtnSelecionarFoto_Click;
            this.Controls.Add(pbFoto);
            this.Controls.Add(btnSelecionarFoto);

            // Nome
            var lblNome = new Label { Text = "Nome da Figurinha:", Location = new Point(200, 60), AutoSize = true, Font = fontPadrao };
            txtNome = new TextBox { Location = new Point(200, 80), Width = 250, Font = fontPadrao };
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);

            // Seleção
            var lblSelecao = new Label { Text = "Seleção:", Location = new Point(200, 120), AutoSize = true, Font = fontPadrao };
            cbSelecao = new ComboBox { Location = new Point(200, 140), Width = 250, Font = fontPadrao, DropDownStyle = ComboBoxStyle.DropDownList };
            cbSelecao.Items.AddRange(new[] { "Brasil", "Argentina", "França", "Alemanha", "Espanha", "Inglaterra", "Portugal", "Outra" });
            this.Controls.Add(lblSelecao);
            this.Controls.Add(cbSelecao);

            // Tipo
            var lblTipo = new Label { Text = "Tipo:", Location = new Point(200, 180), AutoSize = true, Font = fontPadrao };
            cbTipo = new ComboBox { Location = new Point(200, 200), Width = 250, Font = fontPadrao, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTipo.Items.AddRange(new[] { "Comum", "Especial/Brilhante", "Lenda" });
            this.Controls.Add(lblTipo);
            this.Controls.Add(cbTipo);

            // Status
            chkObtido = new CheckBox { Text = "Já Adquirida (Obtida)?", Location = new Point(200, 240), AutoSize = true, Font = fontPadrao };
            chkDesejado = new CheckBox { Text = "Está na Lista de Desejos?", Location = new Point(200, 270), AutoSize = true, Font = fontPadrao };
            this.Controls.Add(chkObtido);
            this.Controls.Add(chkDesejado);

            // Salvar
            btnSalvar = new Button { Text = "Salvar Figurinha", Location = new Point(20, 330), Size = new Size(430, 40), Font = new Font("Segoe UI", 12, FontStyle.Bold), BackColor = Color.FromArgb(0, 155, 58), ForeColor = Color.White };
            btnSalvar.Click += BtnSalvar_Click;
            this.Controls.Add(btnSalvar);
        }

        private void BtnSelecionarFoto_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    caminhoFotoAtual = ofd.FileName;
                    pbFoto.ImageLocation = caminhoFotoAtual;
                }
            }
        }

        private void PreencherCampos()
        {
            txtNome.Text = figurinhaAtual.Nome;
            cbSelecao.SelectedItem = figurinhaAtual.Selecao;
            cbTipo.SelectedItem = figurinhaAtual.Tipo;
            chkObtido.Checked = figurinhaAtual.IsObtido;
            chkDesejado.Checked = figurinhaAtual.IsDesejado;
            caminhoFotoAtual = figurinhaAtual.CaminhoFoto;
            
            if (!string.IsNullOrWhiteSpace(caminhoFotoAtual) && File.Exists(caminhoFotoAtual))
            {
                pbFoto.ImageLocation = caminhoFotoAtual;
            }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            // Validação
            if (string.IsNullOrWhiteSpace(txtNome.Text) || 
                cbSelecao.SelectedItem == null || 
                cbTipo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, preencha os campos obrigatórios (Nome, Seleção e Tipo).", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idAtual = figurinhaAtual != null ? figurinhaAtual.Id : Guid.NewGuid().ToString();

            // Cópia local da foto
            string caminhoFinal = caminhoFotoAtual;
            if (!string.IsNullOrEmpty(caminhoFotoAtual) && !caminhoFotoAtual.StartsWith(AppDomain.CurrentDomain.BaseDirectory))
            {
                try
                {
                    string pastaImagens = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagens");
                    if (!Directory.Exists(pastaImagens)) Directory.CreateDirectory(pastaImagens);
                    
                    string extensao = Path.GetExtension(caminhoFotoAtual);
                    string nomeArquivoNovo = $"{idAtual}{extensao}";
                    string caminhoDestino = Path.Combine(pastaImagens, nomeArquivoNovo);
                    
                    File.Copy(caminhoFotoAtual, caminhoDestino, true);
                    caminhoFinal = caminhoDestino;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao copiar imagem: " + ex.Message);
                }
            }

            var fig = new Figurinha
            {
                Id = idAtual,
                Nome = txtNome.Text.Trim(),
                Selecao = cbSelecao.SelectedItem.ToString(),
                Tipo = cbTipo.SelectedItem.ToString(),
                IsObtido = chkObtido.Checked,
                IsDesejado = chkDesejado.Checked,
                CaminhoFoto = caminhoFinal
            };

            RepositorioArquivo.AdicionarOuAtualizar(fig);
            MessageBox.Show("Figurinha salva com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
