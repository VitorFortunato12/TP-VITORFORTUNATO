using System.Globalization;

class Program
{

    static void CadastrarProduto(CatalogoProdutos catalogo)
    {

        Console.WriteLine("DIGITE O SKU DO PRODUTO:");
        string sku = Console.ReadLine();

        if (catalogo.ExisteSKU(sku) == true)
        {
            Console.WriteLine("SKU JA CADASTRADA!");
        }
        else
        {
            Console.WriteLine("DIGITE O NOME DO PRODUTO:");
            string nome = Console.ReadLine();
            Console.WriteLine("DIGITE A CATEGORIA");
            string categoria = Console.ReadLine();
            Console.WriteLine("DIGITE O PREÇO");
            double preco = double.Parse(Console.ReadLine());
            Console.WriteLine("DIGITE O PESO");
            int peso = int.Parse(Console.ReadLine());

            Produto produto = new Produto(sku, nome, categoria, preco, peso);
            catalogo.CadastrarProduto(produto);
            Console.WriteLine("PRODUTO CADASTRADO COM SUCESSO!");
        }
    }

    static Pedido CadastrarPedido(CatalogoProdutos catalogo, int idPedido)
    {
        Console.WriteLine("DIGITE O NOME DO CLIENTE:");
        string nomeCliente = Console.ReadLine();
        Console.WriteLine("DIGITE O ENDEREÇO DO CLIENTE:");
        string endereco = Console.ReadLine();

        Pedido pedido = new Pedido(idPedido, nomeCliente, endereco);

        while (true)
        {
            Console.WriteLine("DIGITE O SKU DO PRODUTO (OU 'SAIR' PARA FINALIZAR):");
            string sku = Console.ReadLine();

            if (sku.ToUpper() == "SAIR")
            {
                break;
            }

            Produto produto = catalogo.BuscarPorId(sku);
            if (produto == null)
            {
                Console.WriteLine("PRODUTO NÃO ENCONTRADO!");
                continue;
            }

            Console.WriteLine("DIGITE A QUANTIDADE:");
            int quantidade = int.Parse(Console.ReadLine());

            ItemPedido itemPedido = new ItemPedido(produto, quantidade);
            pedido.AdicionarItemPedido(itemPedido);
        }

        double valorTotal = pedido.CalcularValorTotal();
        double pesoTotal = pedido.CalcularPesoTotal();
        Console.WriteLine($"PEDIDO CADASTRADO COM SUCESSO! VALOR TOTAL: {valorTotal:C}, PESO TOTAL: {pesoTotal}g");

        return pedido;
    }

    static void Main(string[] args)
    {
        try
        {
            // Carregar o catálogo de produtos a partir do arquivo CSV
            CatalogoProdutos catalogo = new CatalogoProdutos();
            catalogo.CarregarArq(Path.Combine(Directory.GetCurrentDirectory(), "produtos_catalogo.csv"));

            RotaEntrega rotaEntrega = new RotaEntrega("João Silva");

            Fila filaPedidos = new Fila();
            int proximoIdPedido = 1;

            // Menu de opções
            int opcao = 1000;
            Console.WriteLine("BEM VINDO AO TP SINISTRO, ESCOLHA AS OPCOES");
            while (opcao != 0)
            {
                Console.WriteLine();
                Console.WriteLine("==================================");
                Console.WriteLine("0- SAIR");
                Console.WriteLine("1- BUSCAR PRODUTO POR ID SKU");
                Console.WriteLine("2- CADASTRAR PRODUTO");
                Console.WriteLine("3- CADASTRAR PEDIDO");
                Console.WriteLine("4- MOSTRAR FILA DE PEDIDOS");
                Console.WriteLine("5- DESPACHAR PRÓXIMO PEDIDO");
                Console.WriteLine("6- MOSTRAR ROTA DE ENTREGA");
                Console.WriteLine("7- ALTERAR PRIORIDADE NA ROTA DE ENTREGA:");
                Console.WriteLine("8- AVANÇAR NA ROTA DE ENTREGA");
                Console.WriteLine("9- DESFAZER ÚLTIMA AÇÃO NA ROTA DE ENTREGA");
                Console.WriteLine("10- CONFIRMAR ENTREGA");
                Console.WriteLine("11- BUSCAR PEDIDO POR ID NA ROTA DE ENTREGA");
                Console.WriteLine("12- REMOVER PEDIDO DA ROTA");
                Console.WriteLine("13- CONSULTAR HISTÓRICO DA ROTA");
                Console.WriteLine("14- BUSCAR PRODUTOS POR CATEGORIA");
                Console.WriteLine("==================================");
                Console.WriteLine();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        break;

                    case 1:
                        Console.WriteLine("DIGITE O ID:");
                        string resp = Console.ReadLine()?.Trim(); // Remove espaços extras nas pontas
                        Produto result = catalogo.BuscarPorId(resp);

                        if (result != null)
                        {
                            Console.WriteLine($"NOME: {result.Nome}, CATEGORIA: {result.Categoria}, PREÇO: {result.Preco:C}, PESO: {result.Gramas}g");
                        }
                        else
                        {
                            Console.WriteLine("Produto não encontrado!");
                        }
                        break;


                    case 2:
                        CadastrarProduto(catalogo);
                        break;

                    case 3:
                        Pedido novoPedido = CadastrarPedido(catalogo, proximoIdPedido);
                        if (novoPedido.TemItens())
                        {
                            filaPedidos.Inserir(novoPedido);
                            Console.WriteLine($"PEDIDO {novoPedido.Id_Pedido} ADICIONADO À FILA COM SUCESSO!");
                            proximoIdPedido++;
                        }
                        else
                        {
                            Console.WriteLine("PEDIDO NÃO FOI ADICIONADO À FILA, POIS NÃO POSSUI ITENS.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("FILA DE PEDIDOS:");
                        filaPedidos.Mostrar();
                        break;

                    case 5:
                        if (!filaPedidos.EstaVazia())
                        {
                            Pedido pedidoDespachado = filaPedidos.Remover();
                            rotaEntrega.AdicionarPedido(pedidoDespachado);
                            Console.WriteLine($"PEDIDO {pedidoDespachado.Id_Pedido} DESPACHADO COM SUCESSO!");
                        }
                        else
                        {
                            Console.WriteLine("NÃO HÁ PEDIDOS NA FILA PARA DESPACHAR.");
                        }
                        break;

                    case 6:
                        Console.WriteLine("0- ORDEM ORIGINAL DA ROTA");
                        Console.WriteLine("1- NOME DO CLIENTE (A-Z)");
                        Console.WriteLine("2- PESO DO PEDIDO (MENOR PARA O MAIOR)");
                        Console.WriteLine("3- VALOR DO PEDIDO (MENOR PARA O MAIOR)");

                        if (!int.TryParse(Console.ReadLine(), out int ordemRota) ||
                            ordemRota < 0 || ordemRota > 3)
                        {
                            Console.WriteLine("Opção de ordenação inválida.");
                            break;
                        }

                        rotaEntrega.MostrarRota(ordemRota);
                        break;

                    case 7:
                        Console.WriteLine("DIGITE O ID DO PEDIDO PARA ALTERAR A PRIORIDADE:");
                        int idPedido = int.Parse(Console.ReadLine());
                        Console.WriteLine("DIGITE 1 PARA SUBIR PRIORIDADE OU 2 PARA DESCER PRIORIDADE:");
                        int acao = int.Parse(Console.ReadLine());

                        bool sucesso = false;
                        if (acao == 1)
                        {
                            sucesso = rotaEntrega.SubirPrioridade(idPedido);
                        }
                        else if (acao == 2)
                        {
                            sucesso = rotaEntrega.DescerPrioridade(idPedido);
                        }

                        if (sucesso)
                        {
                            Console.WriteLine($"PRIORIDADE DO PEDIDO {idPedido} ALTERADA COM SUCESSO!");
                        }
                        else
                        {
                            Console.WriteLine($"NÃO FOI POSSÍVEL ALTERAR A PRIORIDADE DO PEDIDO {idPedido}. VERIFIQUE SE O ID ESTÁ CORRETO.");
                        }
                        break;

                    case 8:
                        rotaEntrega.Avancar();
                        break;

                    case 9:
                        rotaEntrega.Desfazer();
                        break;

                    case 10:
                        rotaEntrega.ConfirmarEntrega();
                        break;

                    case 11:
                        Console.WriteLine("DIGITE O ID DO PEDIDO PARA BUSCAR:");
                        int idBusca = int.Parse(Console.ReadLine());
                        rotaEntrega.BuscarPedido(idBusca);
                        break;

                    case 12:
                        Console.WriteLine("DIGITE O ID DO PEDIDO PARA REMOVER:");
                        if (!int.TryParse(Console.ReadLine(), out int idRemocao) || idRemocao <= 0)
                        {
                            Console.WriteLine("ID inválido.");
                            break;
                        }
                        rotaEntrega.RemoverPedido(idRemocao);
                        break;

                    case 13:
                        rotaEntrega.MostrarHistorico();
                        break;

                    case 14:
                        Console.WriteLine("DIGITE A CATEGORIA PARA BUSCAR PRODUTOS:");
                        var categoriaBusca = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(categoriaBusca))
                        {
                            Console.WriteLine("Digite uma categoria válida.");
                            break;
                        }

                        List<Produto> produtosEncontrados = catalogo.BuscarPorCategoria(categoriaBusca);

                        if (produtosEncontrados.Count == 0)
                        {
                            Console.WriteLine("Nenhum produto encontrado nessa categoria.");
                            break;
                        }

                        Console.WriteLine("0- ORDEM ORIGINAL");
                        Console.WriteLine("1- NOME DO PRODUTO (A-Z)");

                        if (!int.TryParse(Console.ReadLine(), out int ordemProdutos) ||
                            ordemProdutos < 0 || ordemProdutos > 1)
                        {
                            Console.WriteLine("Opção de ordenação inválida.");
                            break;
                        }

                        if (ordemProdutos == 1)
                        {
                            MergeSort.Ordenar(produtosEncontrados, (a, b) =>
                                string.Compare(a.Nome, b.Nome, StringComparison.CurrentCultureIgnoreCase));
                        }

                        foreach (Produto produto in produtosEncontrados)
                        {
                            Console.WriteLine(
                                $"SKU: {produto.Id} | Nome: {produto.Nome} | " +
                                $"Preço: {produto.Preco:C} | Peso: {produto.Gramas} g");
                        }
                        break;


                    default:
                        Console.WriteLine("Opcao Invalida");
                        break;
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Arquivo não encontrado.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro: {ex.ToString()}");
        }
    }
}