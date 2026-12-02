class NoRota
{
    private Pedido pedido;
    private NoRota anterior;
    private NoRota proximo;

    public NoRota()
    {
        pedido = null;
        anterior = null;
        proximo = null;
    }

    public NoRota(Pedido pedido)
    {
        this.pedido = pedido;
        anterior = null;
        proximo = null;
    }

    public Pedido Pedido
    {
        get { return pedido; }
        set { pedido = value; }
    }

    public NoRota Anterior
    {
        get { return anterior; }
        set { anterior = value; }
    }

    public NoRota Proximo
    {
        get { return proximo; }
        set { proximo = value; }
    }
}