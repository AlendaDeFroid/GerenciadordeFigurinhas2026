using System;
using System.Drawing;
using System.Windows.Forms;

namespace GerenciadorFigurinhas
{
    public partial class FormPrincipal : Form
    {
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuCadastro;
        private ToolStripMenuItem menuLista;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusVersao;
        private ToolStripStatusLabel statusAutores;

        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Álbum Copa 2026 - Gerenciador de Figurinhas";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            try
            {
                string bgPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagens", "bg_copa_2026.png");
                if (System.IO.File.Exists(bgPath))
                {
                    this.BackgroundImage = Image.FromFile(bgPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { }

            // Setup Menu
            menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.FromArgb(0, 155, 58); // Verde Brasil
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            menuCadastro = new ToolStripMenuItem("Nova Figurinha");
            menuCadastro.Click += MenuCadastro_Click;

            menuLista = new ToolStripMenuItem("Lista de Figurinhas");
            menuLista.Click += MenuLista_Click;

            menuStrip.Items.Add(menuCadastro);
            menuStrip.Items.Add(menuLista);

            // Setup Rodapé
            statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.FromArgb(0, 39, 118); // Azul Brasil
            statusStrip.ForeColor = Color.White;

            statusVersao = new ToolStripStatusLabel("Versão: v1.0.0");
            statusAutores = new ToolStripStatusLabel(" | Integrantes: Dener Eduardo, Ruan Eduardo, Hernandes Vitor");

            statusStrip.Items.Add(statusVersao);
            statusStrip.Items.Add(statusAutores);

            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void MenuCadastro_Click(object sender, EventArgs e)
        {
            var formCadastro = new FormCadastro();
            formCadastro.ShowDialog();
        }

        private void MenuLista_Click(object sender, EventArgs e)
        {
            var formLista = new FormListagem();
            formLista.ShowDialog();
        }
    }
}
