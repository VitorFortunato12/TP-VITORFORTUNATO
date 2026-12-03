using System;
using System.Collections.Generic;

class AvlCategorias
{
    private NoCategoria raiz;

    public void Inserir(Produto produto)
    {
        string categoria = produto.Categoria.Trim();
        raiz = Inserir(categoria, produto, raiz);
    }

    private NoCategoria Inserir(string categoria, Produto produto, NoCategoria no)
    {
        if (no == null)
        {
            return new NoCategoria(categoria, produto);
        }

        int comparacao = string.Compare(
            categoria, no.categoria, StringComparison.OrdinalIgnoreCase);

        if (comparacao < 0)
        {
            no.esq = Inserir(categoria, produto, no.esq);
        }
        else if (comparacao > 0)
        {
            no.dir = Inserir(categoria, produto, no.dir);
        }
        else
        {
            no.produtos.Add(produto);
            return no;
        }

        return Balancear(no);
    }

    public List<Produto> Buscar(string categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
        {
            return new List<Produto>();
        }

        return Buscar(categoria.Trim(), raiz);
    }

    private List<Produto> Buscar(string categoria, NoCategoria no)
    {
        if (no == null)
        {
            return new List<Produto>();
        }

        int comparacao = string.Compare(
            categoria, no.categoria, StringComparison.OrdinalIgnoreCase);

        if (comparacao < 0)
        {
            return Buscar(categoria, no.esq);
        }

        if (comparacao > 0)
        {
            return Buscar(categoria, no.dir);
        }

        return new List<Produto>(no.produtos);
    }

    private NoCategoria Balancear(NoCategoria no)
    {
        int fator = NoCategoria.GetNivel(no.dir) - NoCategoria.GetNivel(no.esq);

        if (fator == 2)
        {
            int fatorFilhoDir =
                NoCategoria.GetNivel(no.dir.dir) - NoCategoria.GetNivel(no.dir.esq);

            if (fatorFilhoDir < 0)
            {
                no.dir = RotacionarDir(no.dir);
            }

            return RotacionarEsq(no);
        }

        if (fator == -2)
        {
            int fatorFilhoEsq =
                NoCategoria.GetNivel(no.esq.dir) - NoCategoria.GetNivel(no.esq.esq);

            if (fatorFilhoEsq > 0)
            {
                no.esq = RotacionarEsq(no.esq);
            }

            return RotacionarDir(no);
        }

        no.SetNivel();
        return no;
    }

    private NoCategoria RotacionarDir(NoCategoria no)
    {
        NoCategoria noEsq = no.esq;
        no.esq = noEsq.dir;
        noEsq.dir = no;

        no.SetNivel();
        noEsq.SetNivel();

        return noEsq;
    }

    private NoCategoria RotacionarEsq(NoCategoria no)
    {
        NoCategoria noDir = no.dir;
        no.dir = noDir.esq;
        noDir.esq = no;

        no.SetNivel();
        noDir.SetNivel();

        return noDir;
    }
}