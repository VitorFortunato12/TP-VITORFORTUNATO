class Pedido
{
    private int id_pedido;
    private string nomeCliente;
    private string endereco;
    private List<ItemPedido> itens;
    private bool entregue;

     public Pedido(int id_pedido, string nomeCliente, string endereco)
    {
        this.endereco = endereco;
        this.id_pedido = id_pedido;
        this.nomeCliente = nomeCliente;
        this.itens = new List<ItemPedido>();
        this.entregue = false;
    }

    public int Id_Pedido
    {
        get { return id_pedido; }
    }

    public string NomeCliente
    {
        get { return nomeCliente; }
        set { nomeCliente = value; }
    }

    public string Endereco
    {
        get { return endereco;}
        set { endereco = value;}
    }

    public void AdicionarItemPedido(ItemPedido itemPedido)
    {
        if( itemPedido != null && itemPedido.Produto!= null && itemPedido.Quantidade > 0)
        {
            for(int i=0; i < itens.Count; i++)
            {
                if (string.Equals(itens[i].Produto.Id, itemPedido.Produto.Id, StringComparison.OrdinalIgnoreCase))
                {
                    if (itemPedido.Quantidade > int.MaxValue - itens[i].Quantidade)
                    {
                        Console.WriteLine("A quantidade total deste SKU ultrapassa o limite de int. A quantidade anterior foi mantida.");
                        return;
                    }
                    itens[i].Quantidade = itens[i].Quantidade + itemPedido.Quantidade;
                    return;
                }
            }
            itens.Add(itemPedido);
        }
    }

    public double CalcularValorTotal()
    {
        double total = 0;
        foreach (ItemPedido item in itens)
        {
            total += item.CalcularValorTotal();
        }
        return total;
    }

    public decimal CalcularPesoTotal()
    {
        decimal total = 0;
        foreach (ItemPedido item in itens)
        {
            total += item.CalcularPesoTotal();
        }
        return total;
    }

    public bool TemItens()
    {
        return itens.Count > 0;
    }

    public void MarcarComoEntregue()
    {
        entregue = true;
    }

    public bool Entregue
    {
        get { return entregue; }
    }
}
