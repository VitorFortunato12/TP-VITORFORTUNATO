class RotaEntrega
{

    private string nomeEntregador;
    private ListaDupla listaPedidos;
    private PilhaHistorico historico;
    private LogLogistica log;

    public RotaEntrega(string nomeEntregador)
    {
        this.nomeEntregador = nomeEntregador;
        this.listaPedidos = new ListaDupla();
        this.historico = new PilhaHistorico();
        this.log = new LogLogistica();
    }

    public void AdicionarPedido(Pedido pedido)
    {
        listaPedidos.InserirFim(pedido);
        log.Registrar($"PEDIDO DESPACHADO | {pedido.Id_Pedido} | {pedido.Endereco}");
    }

    public void Avancar()
    {
        Pedido pedidoAnterior = listaPedidos.PedidoAtual();

        if (pedidoAnterior == null)
        {
            if (!listaPedidos.Iniciar())
            {
                Console.WriteLine("Nenhum pedido na rota de entrega.");
                return;
            }
        }
        else
        {
            if (!listaPedidos.Avancar())
            {
                Console.WriteLine("Você já está na última parada da rota.");
                return;
            }

            historico.Empilhar(pedidoAnterior);
        }

        Pedido pedidoAtual = listaPedidos.PedidoAtual();
        Console.WriteLine($"Parada atual: {pedidoAtual.Endereco}");
    }

    public void Desfazer()
    {
        Pedido pedidoAtual = listaPedidos.PedidoAtual();

        while (!historico.EstaVazia())
        {
            Pedido pedidoAnterior = historico.Desempilhar();

            if (pedidoAtual != null && pedidoAnterior.Id_Pedido == pedidoAtual.Id_Pedido)
            {
                continue;
            }

            if (listaPedidos.PosicionarEm(pedidoAnterior.Id_Pedido))
            {
                Console.WriteLine($"Você voltou para: {pedidoAnterior.Endereco}");
                return;
            }
        }

        Console.WriteLine("Não há parada anterior no histórico.");
    }
    public void MostrarRota(int criterio = 0)
    {
        if (listaPedidos.EstaVazia())
        {
            Console.WriteLine("Nenhum pedido na rota de entrega.");
            return;
        }

        List<Pedido> pedidos = listaPedidos.CopiarPedidos();

        switch (criterio)
        {
            case 1:
                MergeSort.Ordenar(pedidos, (a, b) =>
                    string.Compare(a.NomeCliente, b.NomeCliente,
                        StringComparison.CurrentCultureIgnoreCase));
                break;

            case 2:
                MergeSort.Ordenar(pedidos, (a, b) =>
                    a.CalcularPesoTotal().CompareTo(b.CalcularPesoTotal()));
                break;

            case 3:
                MergeSort.Ordenar(pedidos, (a, b) =>
                    a.CalcularValorTotal().CompareTo(b.CalcularValorTotal()));
                break;
        }

        Console.WriteLine($"Rota de Entrega - Entregador: {nomeEntregador}");
        Console.WriteLine("----------------------------------------");

        for (int i = 0; i < pedidos.Count; i++)
        {
            Pedido pedido = pedidos[i];

            Console.WriteLine(
                $"{i + 1}. Pedido {pedido.Id_Pedido} | Cliente: {pedido.NomeCliente} | " +
                $"Endereço: {pedido.Endereco} | Peso: {pedido.CalcularPesoTotal()} g | " +
                $"Valor: {pedido.CalcularValorTotal():C}");
        }
    }

    public bool SubirPrioridade(int idPedido)
    {
        return listaPedidos.SubirPrioridade(idPedido);
    }

    public bool DescerPrioridade(int idPedido)
    {
        return listaPedidos.DescerPrioridade(idPedido);
    }

    public string NomeEntregador
    {
        get { return nomeEntregador; }
        set { nomeEntregador = value; }
    }

    public void ConfirmarEntrega()
    {
        Pedido pedidoAtual = listaPedidos.PedidoAtual();

        if (pedidoAtual == null)
        {
            Console.WriteLine("Nenhuma parada atual. Inicie a rota pela opção 8.");
            return;
        }

        if (pedidoAtual.Entregue)
        {
            Console.WriteLine($"O pedido {pedidoAtual.Id_Pedido} já foi entregue.");
            return;
        }

        log.Registrar($"PEDIDO ENTREGUE | {pedidoAtual.Id_Pedido} | {pedidoAtual.Endereco}");
        pedidoAtual.MarcarComoEntregue();

        Console.WriteLine($"Entrega do pedido {pedidoAtual.Id_Pedido} confirmada.");
    }

    public void BuscarPedido(int idPedido)
    {
        Pedido pedidoEncontrado = listaPedidos.Buscar(idPedido);
        if (pedidoEncontrado != null)
        {
            Console.WriteLine($"Pedido encontrado: ID {pedidoEncontrado.Id_Pedido},Nome cliente: {pedidoEncontrado.NomeCliente}, Endereço: {pedidoEncontrado.Endereco}, Entregue? {pedidoEncontrado.Entregue}");
        }
        else
        {
            Console.WriteLine($"Pedido com ID {idPedido} não encontrado na rota.");
        }
    }
    public void RemoverPedido(int idPedido)
    {
        Pedido pedidoRemovido = listaPedidos.RemoverPorId(idPedido);

        if (pedidoRemovido == null)
        {
            Console.WriteLine($"Pedido com ID {idPedido} não encontrado na rota.");
            return;
        }

        log.Registrar($"ROTA ALTERADA | PEDIDO {pedidoRemovido.Id_Pedido} | REMOVIDO");
        Console.WriteLine($"Pedido {pedidoRemovido.Id_Pedido} removido da rota.");
    }
    public void MostrarHistorico()
    {
        historico.Mostrar();
    }
}
