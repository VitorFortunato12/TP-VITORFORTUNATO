class RotaEntrega
{
    private string nomeEntregador;
    private ListaDupla listaPedidos;

    public RotaEntrega(string nomeEntregador)
    {
        this.nomeEntregador = nomeEntregador;
        this.listaPedidos = new ListaDupla();
    }

    public void AdicionarPedido(Pedido pedido)
    {
        listaPedidos.InserirFim(pedido);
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