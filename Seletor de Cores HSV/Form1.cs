using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeletorCoresHSV
{
    public partial class Form1 : Form
    {
        private Button btnAbrirSeletor;
        private TextBox txtInformacoes;
        private Panel containerCentral;

        public Form1()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Configurações da Janela Principal
            this.Text = "Seletor de Cores Profissional";
            this.Size = new Size(600, 450);
            this.MinimumSize = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Criamos um container invisível para manter tudo centralizado
            containerCentral = new Panel();
            containerCentral.Size = new Size(350, 150);
            // Faz o painel flutuar no centro
            containerCentral.Location = new Point((this.ClientSize.Width - containerCentral.Width) / 2, 
                                                (this.ClientSize.Height - containerCentral.Height) / 2);
            containerCentral.Anchor = AnchorStyles.None; 

            // Botão com design mais limpo
            btnAbrirSeletor = new Button();
            btnAbrirSeletor.Text = "Escolher Cor (HSV/RGB)";
            btnAbrirSeletor.Size = new Size(350, 50);
            btnAbrirSeletor.Location = new Point(0, 20);
            btnAbrirSeletor.FlatStyle = FlatStyle.Flat;
            btnAbrirSeletor.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            btnAbrirSeletor.Click += BtnAbrirSeletor_Click;

            // TextBox com as informações
            txtInformacoes = new TextBox();
            txtInformacoes.Text = "Nenhuma cor selecionada";
            txtInformacoes.Size = new Size(350, 40);
            txtInformacoes.Location = new Point(0, 90);
            txtInformacoes.ReadOnly = true;
            txtInformacoes.TextAlign = HorizontalAlignment.Center;
            txtInformacoes.Font = new Font("Consolas", 14, FontStyle.Bold);
            txtInformacoes.BorderStyle = BorderStyle.FixedSingle;

            // Adiciona os controles ao container e o container ao Form
            containerCentral.Controls.Add(btnAbrirSeletor);
            containerCentral.Controls.Add(txtInformacoes);
            this.Controls.Add(containerCentral);

            // Evento para manter centralizado ao redimensionar a janela
            this.Resize += (s, e) => {
                containerCentral.Location = new Point((this.ClientSize.Width - containerCentral.Width) / 2, 
                                                    (this.ClientSize.Height - containerCentral.Height) / 2);
            };
        }

        private void BtnAbrirSeletor_Click(object sender, EventArgs e)
        {
            using (ColorDialog seletor = new ColorDialog())
            {
                seletor.FullOpen = true; 
                seletor.Color = this.BackColor;

                if (seletor.ShowDialog() == DialogResult.OK)
                {
                    Color cor = seletor.Color;
                    this.BackColor = cor;

                    // Formatação
                    string hex = ColorTranslator.ToHtml(cor);
                    string rgb = $"{cor.R}, {cor.G}, {cor.B}";
                    
                    txtInformacoes.Text = $"{hex} | RGB({rgb})";

                    // Ajusta cores dos elementos para não "sumirem" no fundo
                    AjustarContraste(cor);
                }
            }
        }

        private void AjustarContraste(Color corFundo)
        {
            // Calcula o brilho da cor de fundo (Fórmula de Luminância)
            double brilho = (0.299 * corFundo.R + 0.587 * corFundo.G + 0.114 * corFundo.B) / 255;
            
            // Se o fundo for escuro, texto fica branco. Se claro, texto fica preto.
            Color corTexto = brilho > 0.5 ? Color.Black : Color.White;

            btnAbrirSeletor.ForeColor = corTexto;
            btnAbrirSeletor.FlatAppearance.BorderColor = corTexto;
            
            // Opcional: manter o textbox legível independente do fundo
            txtInformacoes.BackColor = Color.White;
            txtInformacoes.ForeColor = Color.Black;
        }
    }
}