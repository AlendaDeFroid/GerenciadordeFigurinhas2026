using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GerenciadorFigurinhas.Models;
using GerenciadorFigurinhas.Data;

namespace GerenciadorFigurinhas
{
    public partial class FormListagem : Form
    {
        private TextBox txtFiltroNome;
        private CheckBox chkFiltroAdquiridas;
        private CheckBox chkFiltroDesejadas;
        private DataGridView dgvFigurinhas;

        public FormListagem()
        {
            InitializeComponent();
            ConfigurarInterface();
            CarregarDados();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Lista de Figurinhas - Copa 2026";
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            var fontPadrao = new Font("Segoe UI", 10);

            // Filtros Panel
            var panelFiltros = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(240, 240, 240) };
            
            var lblNome = new Label { Text = "Buscar Nome:", Location = new Point(10, 25), AutoSize = true, Font = fontPadrao };
            txtFiltroNome = new TextBox { Location = new Point(110, 22), Width = 200, Font = fontPadrao };
            txtFiltroNome.TextChanged += (s, e) => CarregarDados();

            chkFiltroAdquiridas = new CheckBox { Text = "Somente Adquiridas", Location = new Point(330, 25), AutoSize = true, Font = fontPadrao };
            chkFiltroAdquiridas.CheckedChanged += (s, e) => CarregarDados();

            chkFiltroDesejadas = new CheckBox { Text = "Somente Desejadas", Location = new Point(490, 25), AutoSize = true, Font = fontPadrao };
            chkFiltroDesejadas.CheckedChanged += (s, e) => CarregarDados();

            panelFiltros.Controls.Add(lblNome);
            panelFiltros.Controls.Add(txtFiltroNome);
            panelFiltros.Controls.Add(chkFiltroAdquiridas);
            panelFiltros.Controls.Add(chkFiltroDesejadas);
            
            this.Controls.Add(panelFiltros);

            // DataGridView
            dgvFigurinhas = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowTemplate = { Height = 40 }
            };
            
            dgvFigurinhas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Width = 150 });
            dgvFigurinhas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Selecao", HeaderText = "Seleção", Width = 120 });
            dgvFigurinhas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", Width = 120 });
            dgvFigurinhas.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsObtido", HeaderText = "Adquirida", Width = 80 });
            dgvFigurinhas.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsDesejado", HeaderText = "Desejo", Width = 80 });
            
            // Botoes Acao
            dgvFigurinhas.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Ação", Text = "Alternar Adquirida", UseColumnTextForButtonValue = true, Width = 110, Name = "btnObtido" });
            dgvFigurinhas.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Ação", Text = "Alternar Desejo", UseColumnTextForButtonValue = true, Width = 110, Name = "btnDesejo" });
            dgvFigurinhas.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Ver", Text = "Visualizar", UseColumnTextForButtonValue = true, Width = 80, Name = "btnVer" });
            dgvFigurinhas.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Excluir", Text = "Excluir", UseColumnTextForButtonValue = true, Width = 80, Name = "btnExcluir" });

            dgvFigurinhas.CellClick += DgvFigurinhas_CellClick;

            this.Controls.Add(dgvFigurinhas);
            dgvFigurinhas.BringToFront(); // To be below the dock top panel
        }

        private void CarregarDados()
        {
            var todas = RepositorioArquivo.ListarTodas();

            // Aplicação de Filtros combinados
            if (!string.IsNullOrWhiteSpace(txtFiltroNome.Text))
                todas = todas.Where(f => f.Nome.IndexOf(txtFiltroNome.Text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            
            if (chkFiltroAdquiridas.Checked)
                todas = todas.Where(f => f.IsObtido).ToList();
                
            if (chkFiltroDesejadas.Checked)
                todas = todas.Where(f => f.IsDesejado).ToList();

            dgvFigurinhas.DataSource = todas;
        }

        private void DgvFigurinhas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var figurinha = (Figurinha)dgvFigurinhas.Rows[e.RowIndex].DataBoundItem;
                string colName = dgvFigurinhas.Columns[e.ColumnIndex].Name;

                if (colName == "btnObtido")
                {
                    figurinha.IsObtido = !figurinha.IsObtido;
                    RepositorioArquivo.AdicionarOuAtualizar(figurinha);
                    CarregarDados();
                }
                else if (colName == "btnDesejo")
                {
                    figurinha.IsDesejado = !figurinha.IsDesejado;
                    RepositorioArquivo.AdicionarOuAtualizar(figurinha);
                    CarregarDados();
                }
                else if (colName == "btnExcluir")
                {
                    var res = MessageBox.Show($"Deseja excluir definitivamente a figurinha '{figurinha.Nome}'?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.Yes)
                    {
                        RepositorioArquivo.Excluir(figurinha.Id);
                        CarregarDados();
                    }
                }
                else if (colName == "btnVer")
                {
                    var form = new FormCadastro(figurinha);
                    form.ShowDialog();
                    CarregarDados(); // Atualiza caso tenha sido salva alteração
                }
            }
        }
    }
}
