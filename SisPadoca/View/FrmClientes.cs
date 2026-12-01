using MySql.Data.MySqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SisPadoca.Controller;
using SisPadoca.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SisPadoca.View
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();
        private bool modoEdicao = false;

        public FrmClientes()
        {
            InitializeComponent();
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            string erro;
            if (!new Conexao().Testar(out erro))
            {
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            dgvClientes.DataSource = _controller.Listar();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente()
            {
                CPF = MtbCPF.Text.Trim(),
                Nome = TxbNome.Text.Trim(),
                Sexo = CmbSexo.Text.Trim(),
                Data_Nasc = Convert.ToDateTime(DtpDataNasc.Text.Trim()),
                Celular = MtbCelular.Text,
                Email = TxbEmail.Text.Trim(),
                Cep = MtbCEP.Text.Trim(),
                Cidade = TxbCidade.Text.Trim(),
                Estado = CmbEstado.Text.Trim()
            };

            string erro;

            if (modoEdicao)
            {
                // Atualiza um cliente existente
                erro = _controller.Editar(cliente);
            }
            else
            {
                // Cadastra um novo cliente
                erro = _controller.Salvar(cliente);
            }

            if (erro != null)
            {
                MessageBox.Show(erro, "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            modoEdicao = false;
            MtbCPF.Enabled = true;

            CarregarGrid();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // teste
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox or ComboBox
                    or DateTimePicker or MaskedTextBox)
                {
                    ctrl.Enabled = true;
                }
            }

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox or ComboBox
                    or DateTimePicker or MaskedTextBox)
                {
                    ctrl.Text = null;
                }
            }

            MtbCPF.Focus();
            BtnExcluir.Enabled = false;
            BtnEditar.Enabled = false;
            BtnSalvar.Enabled = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MtbCPF.Text)) return;

            if (MessageBox.Show("Excluir este cliente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string erro = _controller.Excluir(MtbCPF.Text);
            if (erro != null)
            {
                MessageBox.Show(erro);
                return;
            }

            CarregarGrid();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var linha = dgvClientes.Rows[e.RowIndex];

            if (linha != null)
            {
                MtbCPF.Text = linha.Cells["cpf"].Value?.ToString() ?? "";
                TxbNome.Text = linha.Cells["nome"].Value?.ToString() ?? "";
                CmbSexo.SelectedItem = linha.Cells["sexo"].Value?.ToString();

                if (linha.Cells["data_nasc"].Value != null && linha.Cells["data_nasc"].Value != DBNull.Value)
                    DtpDataNasc.Value = Convert.ToDateTime(linha.Cells["data_nasc"].Value);

                MtbCelular.Text = linha.Cells["celular"].Value?.ToString() ?? "";
                TxbEmail.Text = linha.Cells["email"].Value?.ToString() ?? "";
                MtbCEP.Text = linha.Cells["cep"].Value?.ToString() ?? "";
                TxbCidade.Text = linha.Cells["cidade"].Value?.ToString() ?? "";
                CmbEstado.Text = linha.Cells["estado"].Value?.ToString() ?? "";
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            modoEdicao = true;

            // Impede a alteração do CPF
            MtbCPF.Enabled = false;

            MessageBox.Show(
                "Altere os dados desejados e clique em Salvar.",
                "Modo de edição",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnRelatorio_Click(object sender, EventArgs e)
        {
            // Abre janela para o usuário escolher onde salvar o PDF
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Arquivo PDF|*.pdf",
                FileName = $"Relatorio_Clientes_{DateTime.Now:yyyyMMdd}.pdf"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        GerarPdfClientes(sfd.FileName);

                        // Abre o PDF automaticamente após gerar
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao gerar PDF: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void GerarPdfClientes(string caminhoArquivo)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape()); // Paisagem (melhor para muitas colunas)
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial));

                    // Cabeçalho
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Relatório de Cadastro de Clientes").FontSize(18).SemiBold().FontColor(Colors.Blue.Darken2);
                            col.Item().Text($"Emitido em: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
                        });
                    });

                    // Conteúdo (Tabela)
                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        // Definição da largura das 9 colunas da sua tela
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(75);  // CPF
                            columns.RelativeColumn(2);   // Nome
                            columns.ConstantColumn(55);  // Sexo
                            columns.ConstantColumn(65);  // Data Nasc
                            columns.ConstantColumn(75);  // Celular
                            columns.RelativeColumn(2);   // E-mail
                            columns.ConstantColumn(55);  // CEP
                            columns.ConstantColumn(35);  // Estado
                            columns.RelativeColumn(1.2f);// Cidade
                        });

                        // Cabeçalho da Tabela
                        string[] cabecalhos = { "CPF", "Nome", "Sexo", "Nasc.", "Celular", "E-mail", "CEP", "UF", "Cidade" };
                        table.Header(header =>
                        {
                            foreach (var titulo in cabecalhos)
                            {
                                header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                      .Text(titulo).FontColor(Colors.White).SemiBold();
                            }
                        });

                        // Linhas da Tabela (lendo direto da dgvClientes)
                        bool linhaAlternada = false;
                        foreach (DataGridViewRow row in dgvClientes.Rows)
                        {
                            // Ignora a linha vazia de inserção no final do grid
                            if (row.IsNewRow) continue;

                            var corFundo = linhaAlternada ? Colors.Grey.Lighten4 : Colors.White;
                            linhaAlternada = !linhaAlternada;

                            for (int i = 0; i < 9; i++)
                            {
                                string valor = row.Cells[i].Value?.ToString() ?? "";
                                table.Cell().Background(corFundo).BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                     .Padding(4).Text(valor);
                            }
                        }
                    });

                    // Rodapé com numeração de página
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            })
            .GeneratePdf(caminhoArquivo);
        }
    }
}