using System;

class ListaDupla
{
    private NoRota primeiro;
    private NoRota ultimo;
    private NoRota atual;
    private int quantidade;
    private LogLogistica log;

    public ListaDupla()
    {
        primeiro = new NoRota();
        ultimo = primeiro;
        atual = null;
        quantidade = 0;
        log = new LogLogistica();
    }

    public int Tamanho()
    {
        return quantidade;
    }

    public bool EstaVazia()
    {
        return quantidade == 0;
    }

    public void InserirInicio(Pedido pedido)
    {
        Inserir(pedido, 0);
    }

    public void InserirFim(Pedido pedido)
    {
        Inserir(pedido, quantidade);
    }

    public void Inserir(Pedido pedido, int posicao)
    {
        if (pedido == null)
        {
            throw new Exception("O pedido não pode ser nulo.");
        }

        if (posicao < 0 || posicao > quantidade)
        {
            throw new Exception("Posição inválida.");
        }

        NoRota anterior = ultimo;

        if (posicao < quantidade)
        {
            anterior = primeiro;

            for (int i = 0; i < posicao; i++)
            {
                anterior = anterior.Proximo;
            }
        }

        NoRota novo = new NoRota(pedido);
        novo.Anterior = anterior;
        novo.Proximo = anterior.Proximo;
        anterior.Proximo = novo;

        if (novo.Proximo == null)
        {
            ultimo = novo;
        }
        else
        {
            novo.Proximo.Anterior = novo;
        }

        quantidade++;
    }

    public Pedido RemoverInicio()
    {
        return Remover(0);
    }

    public Pedido RemoverFim()
    {
        return Remover(quantidade - 1);
    }

    public Pedido Remover(int posicao)
    {
        if (EstaVazia())
        {
            throw new Exception("A rota está vazia.");
        }

        if (posicao < 0 || posicao >= quantidade)
        {
            throw new Exception("Posição inválida.");
        }

        NoRota removido = ultimo;

        if (posicao < quantidade - 1)
        {
            removido = primeiro.Proximo;

            for (int i = 0; i < posicao; i++)
            {
                removido = removido.Proximo;
            }
        }

        NoRota anterior = removido.Anterior;
        NoRota proximo = removido.Proximo;

        anterior.Proximo = proximo;

        if (proximo == null)
        {
            ultimo = anterior;
        }
        else
        {
            proximo.Anterior = anterior;
        }

        if (atual == removido)
        {
            if (proximo != null)
            {
                atual = proximo;
            }
            else if (anterior != primeiro)
            {
                atual = anterior;
            }
            else
            {
                atual = null;
            }
        }

        removido.Anterior = null;
        removido.Proximo = null;
        quantidade--;

        return removido.Pedido;
    }

    public Pedido Buscar(int idPedido)
    {
        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            if (no.Pedido.Id_Pedido == idPedido)
            {
                return no.Pedido;
            }
        }

        return null;
    }

    public bool Iniciar()
    {
        if (atual == null)
        {
            atual = primeiro.Proximo;
        }

        return atual != null;
    }

    public Pedido PedidoAtual()
    {
        if (atual == null)
        {
            return null;
        }

        return atual.Pedido;
    }

    public bool Avancar()
    {
        if (atual == null || atual.Proximo == null)
        {
            return false;
        }

        atual = atual.Proximo;
        return true;
    }

    public bool Voltar()
    {
        if (atual == null || atual.Anterior == primeiro)
        {
            return false;
        }

        atual = atual.Anterior;
        return true;
    }

    public bool SubirPrioridade(int idPedido)
    {
        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            if (no.Pedido.Id_Pedido == idPedido)
            {
                NoRota anterior = no.Anterior;

                if (anterior == primeiro)
                {
                    return false;
                }

                Pedido temporario = anterior.Pedido;
                anterior.Pedido = no.Pedido;
                no.Pedido = temporario;

                if (atual == no)
                {
                    atual = anterior;
                }
                else if (atual == anterior)
                {
                    atual = no;
                }

                log.Registrar($"ROTA ALTERADA | PEDIDO {idPedido} | SUBIU NA PRIORIDADE");
                return true;
            }
        }

        return false;
    }

    public bool DescerPrioridade(int idPedido)
    {
        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            if (no.Pedido.Id_Pedido == idPedido)
            {
                NoRota proximo = no.Proximo;

                if (proximo == null)
                {
                    return false;
                }

                Pedido temporario = proximo.Pedido;
                proximo.Pedido = no.Pedido;
                no.Pedido = temporario;

                if (atual == no)
                {
                    atual = proximo;
                }
                else if (atual == proximo)
                {
                    atual = no;
                }

                log.Registrar($"ROTA ALTERADA | PEDIDO {idPedido} | DESCEU NA PRIORIDADE");
                return true;
            }
        }

        return false;
    }

    public void Mostrar()
    {
        if (EstaVazia())
        {
            Console.WriteLine("Nenhum pedido nesta rota.");
            return;
        }

        int posicao = 1;

        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            Console.WriteLine($"{posicao}. Pedido {no.Pedido.Id_Pedido} | {no.Pedido.Endereco}");
            posicao++;
        }
    }

    public bool PosicionarEm(int idPedido)
    {
        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            if (no.Pedido.Id_Pedido == idPedido)
            {
                atual = no;
                return true;
            }
        }

        return false;
    }
    public Pedido RemoverPorId(int idPedido)
    {
        int posicao = 0;

        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            if (no.Pedido.Id_Pedido == idPedido)
            {
                return Remover(posicao);
            }

            posicao++;
        }

        return null;
    }

    public List<Pedido> CopiarPedidos()
    {
        List<Pedido> copia = new List<Pedido>();

        for (NoRota no = primeiro.Proximo; no != null; no = no.Proximo)
        {
            copia.Add(no.Pedido);
        }

        return copia;
    }
}