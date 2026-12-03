class ItemPedido
{
    private Produto produto;
    private int quantidade;


    public ItemPedido(Produto produto, int quantidade)
    {
        this.produto = produto;
        this.quantidade = quantidade;
    }

    public int Quantidade
    {
        get { return quantidade; }
        set { quantidade = value; }
    }

    public Produto Produto
    {
        get { return produto; }
        set { produto = value; }
    }

    public double CalcularValorTotal()
    {
        double result = quantidade * produto.Preco;
        return result;
    }

    public long CalcularPesoTotal()
    {
        return (long)produto.Gramas * quantidade;
    }
}
