class PilhaHistorico
{
    private const int Limite = 10;

    private class No
    {
        public Pedido Pedido { get; }
        public No Proximo { get; set; }

        public No(Pedido pedido, No proximo)
        {
            Pedido = pedido;
            Proximo = proximo;
        }
    }

    private No topo;
    private int quantidade;

    public bool EstaVazia()
    {
        return topo == null;
    }

    public void Empilhar(Pedido pedido)
    {
        No novoTopo = new No(pedido, topo);
        topo = novoTopo;

        if (quantidade < Limite)
        {
            quantidade++;
            return;
        }

        No penultimo = novoTopo;

        while (penultimo.Proximo != null && penultimo.Proximo.Proximo != null)
        {
            penultimo = penultimo.Proximo;
        }

        penultimo.Proximo = null;
    }

    public Pedido Desempilhar()
    {
        if (topo == null)
        {
            return null;
        }

        Pedido pedido = topo.Pedido;
        topo = topo.Proximo;
        quantidade--;

        return pedido;
    }
    public void Mostrar()
    {
        if (EstaVazia())
        {
            Console.WriteLine("Não há paradas no histórico.");
            return;
        }

        Console.WriteLine("Histórico da rota, da parada mais recente à mais antiga:");

        for (No no = topo; no != null; no = no.Proximo)
        {
            Console.WriteLine($"Pedido {no.Pedido.Id_Pedido} | {no.Pedido.Endereco}");
        }
    }
}