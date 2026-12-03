class Fila
{
    private Pedido[] array = Array.Empty<Pedido>();
    private int primeiro, ultimo;
    private LogLogistica log = new LogLogistica();

    public Fila() { Inicializar(5); }
    public Fila(int tamanho)
    {
        Inicializar(tamanho);
    }
    public void Inicializar(int tamanho)
    {
        array = new Pedido[tamanho + 1];
        primeiro = ultimo = 0;
    }
    public void Inserir(Pedido x)
    {
        if (((ultimo + 1) % array.Length) == primeiro)
        {
            int quantidade = array.Length - 1;
            Pedido[] novoArray = new Pedido[array.Length + Math.Max(1, quantidade)];
            for (int i = 0; i < quantidade; i++)
            {
                novoArray[i] = array[(primeiro + i) % array.Length];
            }
            array = novoArray;
            primeiro = 0;
            ultimo = quantidade;
        }
        array[ultimo] = x;
        ultimo = (ultimo + 1) % array.Length;
        log.Registrar($"PEDIDO ENFILEIRADO | {x.Id_Pedido} | {x.NomeCliente} | {x.Endereco} ");
    }
    public Pedido Remover()
    {
        if (primeiro == ultimo)
        {
            throw new Exception("Erro!");
        }
        Pedido resp = array[primeiro];
        primeiro = (primeiro + 1) % array.Length;
        return resp;
    }

    public bool EstaVazia()
    {
        return primeiro == ultimo;
    }

    public void Mostrar()
    {
        if (primeiro == ultimo)
        {
            Console.WriteLine("Nenhum pedido aguardando despacho.");
            return;
        }

        int i = primeiro;
        int posicao = 1;

        while (i != ultimo)
        {
            Pedido pedido = array[i];

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Posição na fila: {posicao}");
            Console.WriteLine($"Pedido: {pedido.Id_Pedido}");
            Console.WriteLine($"Cliente: {pedido.NomeCliente}");
            Console.WriteLine($"Endereço: {pedido.Endereco}");
            Console.WriteLine($"Valor: {pedido.CalcularValorTotal():C}");
            Console.WriteLine($"Peso: {pedido.CalcularPesoTotal()} g");

            i = (i + 1) % array.Length;
            posicao++;
        }

        Console.WriteLine("----------------------------------------");
    }
}
