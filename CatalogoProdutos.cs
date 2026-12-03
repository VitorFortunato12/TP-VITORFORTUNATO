using System.Globalization;

class CatalogoProdutos
{

    private Dictionary<string, Produto> catalogo = new Dictionary<string, Produto>(StringComparer.OrdinalIgnoreCase);

    private LogLogistica log = new LogLogistica();

    private string? caminho;
    private AvlCategorias avlCategorias = new AvlCategorias();

    public void CarregarArq(string arq)
    {
        this.caminho = arq;
        string[] linhas = File.ReadAllLines(arq);
        this.avlCategorias = new AvlCategorias();
        catalogo = new Dictionary<string, Produto>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] campos = linhas[i].Split(';');

            double preco = double.Parse(campos[3], CultureInfo.InvariantCulture);
            int peso = int.Parse(campos[4], CultureInfo.InvariantCulture);

            Produto produto = new Produto(campos[0], campos[1], campos[2], preco, peso);
            catalogo.Add(produto.Id, produto);
            avlCategorias.Inserir(produto);
        }
    }

    public static bool TentarLerPreco(string texto, out double preco)
    {
        return double.TryParse(texto.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out preco) && double.IsFinite(preco) && preco >= 0;
    }

    public Produto? BuscarPorId(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        catalogo.TryGetValue(id.Trim(), out Produto? result);
        return result;
    }


    public bool ExisteSKU(string id)
    {
        return BuscarPorId(id) != null;
    }

    public void CadastrarProduto(Produto produto)
    {
        if (caminho == null)
        {
            throw new InvalidOperationException("Carregue o catálogo antes de cadastrar produtos.");
        }

        string linha = $"{produto.Id};{produto.Nome};{produto.Categoria};{produto.Preco.ToString(CultureInfo.InvariantCulture)};{produto.Gramas.ToString(CultureInfo.InvariantCulture)}";
        using (FileStream arquivo = File.Open(caminho, FileMode.Open, FileAccess.ReadWrite, FileShare.Read))
        {
            // O último registro do CSV pode ter sido salvo sem quebra de linha.
            arquivo.Seek(-1, SeekOrigin.End);
            int ultimo = arquivo.ReadByte();
            using StreamWriter escritor = new StreamWriter(arquivo);
            if (ultimo != '\n' && ultimo != '\r')
            {
                escritor.WriteLine();
            }
            escritor.WriteLine(linha);
        }
        catalogo.Add(produto.Id, produto);
        avlCategorias.Inserir(produto);
        log.Registrar($"PRODUTO CADASTRADO | {produto.Id} | {produto.Nome}");
    }

    public List<Produto> BuscarPorCategoria(string categoria)
    {
        return avlCategorias.Buscar(categoria);
    }
}
