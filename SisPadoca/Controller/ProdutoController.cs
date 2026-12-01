using System;
using System.Collections.Generic;
using System.Text;
using SisPadoca.Model; // ou models, depende

namespace SisPadoca.Controller
{
    public class ProdutoController
    {
        private List<Produto> listaProdutos = new List<Produto>();

        // método para resolver o erro "Salvar"
        public void Salvar(Produto p)
        {
            // lógica para salvar (ex: inserir na lista ou no banco)
            listaProdutos.Add(p);
        }

        // método para resolver o erro "Editar"
        public void Editar(Produto p)
        {
            // lógica para atualizar o produto existente
            var produtoExistente = listaProdutos.FirstOrDefault(x => x.Id == p.Id);

            if (produtoExistente != null)
            {
                // Atualiza as propriedades com os novos valores da tela
                produtoExistente.Nome = p.Nome;
                produtoExistente.Preco = p.Preco;
                produtoExistente.Quantidade = p.Quantidade;
                produtoExistente.NCM = p.NCM;
                produtoExistente.Descricao = p.Descricao;
                produtoExistente.CodigoBarras = p.CodigoBarras;
                produtoExistente.Lote = p.Lote;
                produtoExistente.UnidadeMedida = p.UnidadeMedida;
            }
            else
            {
                throw new Exception("Produto não encontrado para edição.");
            }
        }

        public List<Produto> Listar()
        {
            return listaProdutos;
        }
    }
}