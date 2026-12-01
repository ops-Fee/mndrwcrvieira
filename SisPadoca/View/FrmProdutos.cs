using SisPadoca.Controller;
using SisPadoca.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SisPadoca
{
    public partial class FrmProdutos : Form
    {
        private bool modoEdicao = false;

        private ProdutoController _controller = new ProdutoController();
        public FrmProdutos()
        {
            InitializeComponent();
        }
        // ==========================================
        // MÉTODOS AUXILIARES DE ESTADO
        // ==========================================

        private void ConfigurarEstadoInicial()
        {
            // Bloqueia todos os campos de texto para escrita
            TxbNCM.Enabled = false;
            TxbDescricao.Enabled = false;
            TxbBarcode.Enabled = false;
            TxbLote.Enabled = false;
            CmbUnidade.Enabled = false;

            // Controla quais botões ficam disponíveis no início
            BtnNovo.Enabled = true;       // Pode criar novo
            BtnSalvar.Enabled = false;    // Ainda não está a salvar nada
            BtnCancelar.Enabled = false;  // Nada para cancelar
            BtnEditar.Enabled = false;    // Precisa selecionar um produto antes
            BtnExcluir.Enabled = false;   // Precisa selecionar um produto antes
            BtnLimpar.Enabled = false;    // Campos já estão limpos
            BtnFechar.Enabled = true;     // Sempre pode fechar o form
        }

        private void HabilitarEdicao()
        {
            // Liberta os campos para o utilizador preencher
            TxbNCM.Enabled = true;
            TxbDescricao.Enabled = true;
            TxbBarcode.Enabled = true;
            TxbLote.Enabled = true;
            CmbUnidade.Enabled = true;

            // Alterna os botões ativados/desativados para o modo de edição
            BtnNovo.Enabled = false;
            BtnSalvar.Enabled = true;     // Agora pode guardar
            BtnCancelar.Enabled = true;   // Pode desistir da ação
            BtnEditar.Enabled = false;
            BtnExcluir.Enabled = false;
            BtnLimpar.Enabled = true;
            BtnFechar.Enabled = false;    // Impede fechar a meio de um cadastro
        }

        private void LimparCamposFormulario()
        {
            // Limpa o conteúdo de todos os campos de texto
            TxbNCM.Clear();
            TxbDescricao.Clear();
            TxbDescricao.Clear();
            TxbLote.Clear();
            CmbUnidade.SelectedIndex = -1; // Remove seleção do combobox
        }

        // ==========================================
        // EVENTOS DOS BOTÕES
        // ==========================================

        private void btnNovo_Click(object sender, EventArgs e)
        {
            // 1. Limpa os campos para garantir que entram vazios
            LimparCamposFormulario();

            // 2. Liberta os campos e ajusta os botões para permitir a escrita
            HabilitarEdicao();

            // 3. Coloca o foco cursor no primeiro campo para facilitar a digitação do utilizador
            TxbNCM.Focus();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // 1. Cria o objeto Produto recolhendo os dados dos campos do formulário
            var produto = new Produto()
            {
                NCM = TxbNCM.Text.Trim(),
                Descricao = TxbDescricao.Text.Trim(),
                CodigoBarras = TxbBarcode.Text.Trim(),
                Lote = TxbLote.Text.Trim(),
                UnidadeMedida = CmbUnidade.Text.Trim()
            };

            string erro;

            try
            {
                if (modoEdicao)
                {
                    // Atualiza o produto existente via controller
                    _controller.Editar(produto);
                }
                else
                {
                    // Cadastra um novo produto via controller
                    _controller.Salvar(produto);
                }

                // Se chegou aqui, deu tudo certo!
                MessageBox.Show("Operação realizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                modoEdicao = false;
            }
            catch (Exception ex)
            {
                // Se o controller jogou um erro, ele cai aqui
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Se deu tudo certo, limpa o estado de edição e atualiza o formulário/grid
            modoEdicao = false;

            // Se tiveres um campo chave que bloqueavas na edição (como o código de barras), podes reativá-lo aqui:
            // txtCodigoBarras.Enabled = true;

            // Retorna os botões e campos ao estado inicial que criamos antes
            ConfigurarEstadoInicial();

            // Se tiveres uma DataGridView de produtos no formulário, descomenta a linha abaixo:
            // CarregarGrid();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Pergunta ao utilizador se realmente quer cancelar para evitar perda acidental de dados
            DialogResult resposta = MessageBox.Show("Deseja cancelar a operação? Os dados não salvos serão perdidos.",
                                        "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                LimparCamposFormulario();
                ConfigurarEstadoInicial();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            // Apenas limpa os campos atuais sem alterar o estado dos botões
            LimparCamposFormulario();
            TxbNCM.Focus();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            // Fecha o formulário atual
            this.Close();
        }
    }
}
