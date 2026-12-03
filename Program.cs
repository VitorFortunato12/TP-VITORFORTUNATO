class Program
{

    static string LerEntrada()
    {
        string? entrada = Console.ReadLine();
        if (entrada == null)
        {
            throw new EndOfStreamException();
        }
        return entrada.Trim();
    }

    static bool LerInteiroPositivo(string campo, out int valor)
    {
        if (!int.TryParse(LerEntrada(), out valor) || valor <= 0)
        {
            Console.WriteLine($"{campo}: digite um número inteiro maior que zero.");
            return false;
        }
        return true;
    }

    static bool LerCampoProduto(string campo, out string valor)
    {
        Console.WriteLine($"DIGITE {campo.ToUpper()} DO PRODUTO:");
        valor = LerEntrada();
        if (valor == "" || valor.Contains(';'))
        {
            Console.WriteLine($"Preencha {campo} sem usar ponto e vírgula.");
            return false;
        }
        return true;
    }

    static void CadastrarProduto(CatalogoProdutos catalogo)
    {
        if (!LerCampoProduto("o SKU", out string sku))
        {
            return;
        }
        if (sku.Equals("SAIR", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("SAIR é reservado para finalizar a seleção de itens.");
            return;
        }
        if (catalogo.ExisteSKU(sku))
        {
            Console.WriteLine("SKU JÁ CADASTRADO!");
            return;
        }
        if (!LerCampoProduto("o nome", out string nome) ||
            !LerCampoProduto("a categoria", out string categoria))
        {
            return;
        }
        Console.WriteLine("DIGITE O PREÇO");
        if (!CatalogoProdutos.TentarLerPreco(LerEntrada(), out double preco))
        {
            Console.WriteLine("Preço inválido. Digite um número maior ou igual a zero, como 19,90.");
            return;
        }
        Console.WriteLine("DIGITE O PESO");
        if (!LerInteiroPositivo("Peso", out int peso))
        {
            return;
        }

        Produto produto = new Produto(sku, nome, categoria, preco, peso);
        catalogo.CadastrarProduto(produto);
        Console.WriteLine("PRODUTO CADASTRADO COM SUCESSO!");
    }

    static Pedido? CadastrarPedido(CatalogoProdutos catalogo, int idPedido)
    {
        Console.WriteLine("DIGITE O NOME DO CLIENTE:");
        string nomeCliente = LerEntrada();
        if (nomeCliente == "")
        {
            Console.WriteLine("Preencha o nome do cliente.");
            return null;
        }
        Console.WriteLine("DIGITE O ENDEREÇO DO CLIENTE:");
        string endereco = LerEntrada();
        if (endereco == "")
        {
            Console.WriteLine("Preencha o endereço do cliente.");
            return null;
        }

        Pedido pedido = new Pedido(idPedido, nomeCliente, endereco);

        while (true)
        {
            Console.WriteLine("DIGITE O SKU DO PRODUTO (OU 'SAIR' PARA FINALIZAR):");
            string sku = LerEntrada();

            if (sku.Equals("SAIR", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (sku == "")
            {
                Console.WriteLine("Digite um SKU ou SAIR.");
                continue;
            }
            Produto? produto = catalogo.BuscarPorId(sku);
            if (produto == null)
            {
                Console.WriteLine("PRODUTO NÃO ENCONTRADO!");
                continue;
            }

            Console.WriteLine("DIGITE A QUANTIDADE:");
            if (!LerInteiroPositivo("Quantidade", out int quantidade))
            {
                continue;
            }

            ItemPedido itemPedido = new ItemPedido(produto, quantidade);
            pedido.AdicionarItemPedido(itemPedido);
        }

        return pedido;
    }

    static void Main(string[] args)
    {

        //Link do repositório: https://github.com/VitorFortunato12/TP-VITORFORTUNATO.git
        try
        {
            // Carregar o catálogo de produtos a partir do arquivo CSV
            CatalogoProdutos catalogo = new CatalogoProdutos();
            catalogo.CarregarArq(Path.Combine(Directory.GetCurrentDirectory(), "produtos_catalogo.csv"));

            RotaEntrega rotaEntrega = new RotaEntrega("João Silva");

            Fila filaPedidos = new Fila();
            int proximoIdPedido = 1;

            // Menu de opções
            Console.WriteLine("BEM VINDO AO TP SINISTRO, ESCOLHA AS OPCOES");
            while (true)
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
                if (!int.TryParse(LerEntrada(), out int opcao) || opcao < 0 || opcao > 14)
                {
                    Console.WriteLine("Opção inválida. Digite um número de 0 a 14.");
                    continue;
                }

                switch (opcao)
                {
                    case 0:
                        return;

                    case 1:
                        Console.WriteLine("DIGITE O ID:");
                        string resp = LerEntrada();
                        if (resp == "")
                        {
                            Console.WriteLine("Digite um SKU para buscar.");
                            break;
                        }
                        Produto? result = catalogo.BuscarPorId(resp);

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
                        Pedido? novoPedido = CadastrarPedido(catalogo, proximoIdPedido);
                        if (novoPedido == null)
                        {
                            break;
                        }
                        if (novoPedido.TemItens())
                        {
                            filaPedidos.Inserir(novoPedido);
                            Console.WriteLine($"PEDIDO {novoPedido.Id_Pedido} ADICIONADO À FILA COM SUCESSO!");
                            Console.WriteLine($"VALOR TOTAL: {novoPedido.CalcularValorTotal():C}, PESO TOTAL: {novoPedido.CalcularPesoTotal()}g");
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

                        if (!int.TryParse(LerEntrada(), out int ordemRota) ||
                            ordemRota < 0 || ordemRota > 3)
                        {
                            Console.WriteLine("Opção de ordenação inválida.");
                            break;
                        }

                        rotaEntrega.MostrarRota(ordemRota);
                        break;

                    case 7:
                        Console.WriteLine("DIGITE O ID DO PEDIDO PARA ALTERAR A PRIORIDADE:");
                        if (!LerInteiroPositivo("ID", out int idPedido))
                        {
                            break;
                        }
                        Console.WriteLine("DIGITE 1 PARA SUBIR PRIORIDADE OU 2 PARA DESCER PRIORIDADE:");
                        if (!int.TryParse(LerEntrada(), out int acao) || acao < 1 || acao > 2)
                        {
                            Console.WriteLine("Opção de prioridade inválida. Digite 1 ou 2.");
                            break;
                        }

                        bool sucesso;
                        if (acao == 1)
                        {
                            sucesso = rotaEntrega.SubirPrioridade(idPedido);
                        }
                        else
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
                        if (!LerInteiroPositivo("ID", out int idBusca))
                        {
                            break;
                        }
                        rotaEntrega.BuscarPedido(idBusca);
                        break;

                    case 12:
                        Console.WriteLine("DIGITE O ID DO PEDIDO PARA REMOVER:");
                        if (!LerInteiroPositivo("ID", out int idRemocao))
                        {
                            break;
                        }
                        rotaEntrega.RemoverPedido(idRemocao);
                        break;

                    case 13:
                        rotaEntrega.MostrarHistorico();
                        break;

                    case 14:
                        Console.WriteLine("DIGITE A CATEGORIA PARA BUSCAR PRODUTOS:");
                        string categoriaBusca = LerEntrada();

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

                        if (!int.TryParse(LerEntrada(), out int ordemProdutos) ||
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
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Entrada encerrada.");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Arquivo do catálogo não encontrado: {ex.FileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro: {ex.Message}");
        }
    }
}
