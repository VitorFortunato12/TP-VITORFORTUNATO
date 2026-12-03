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
        Pedido pedidoAnterior = historico.Desempilhar();

        if (pedidoAnterior == null)
        {
            Console.WriteLine("Não há parada anterior no histórico.");
            return;
        }

        if (!listaPedidos.PosicionarEm(pedidoAnterior.Id_Pedido))
        {
            historico.Empilhar(pedidoAnterior);
            Console.WriteLine("A parada anterior foi removida da rota.");
            return;
        }

        Console.WriteLine($"Você voltou para: {pedidoAnterior.Endereco}");
    }

    public void MostrarRota()
    {
        if (listaPedidos.EstaVazia())
        {
            Console.WriteLine("Nenhum pedido na rota de entrega.");
            return;
        }

        Console.WriteLine($"Rota de Entrega - Entregador: {nomeEntregador}");
        Console.WriteLine("----------------------------------------");

        listaPedidos.Mostrar();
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
}