using System;
using System.Collections.Generic;

class NoCategoria
{
    public string categoria;
    public List<Produto> produtos;
    public NoCategoria esq, dir;
    public int nivel;

    public NoCategoria(string categoria, Produto produto)
    {
        this.categoria = categoria;
        produtos = new List<Produto>();
        produtos.Add(produto);
        esq = null;
        dir = null;
        nivel = 1;
    }

    public void SetNivel()
    {
        nivel = 1 + Math.Max(GetNivel(esq), GetNivel(dir));
    }

    public static int GetNivel(NoCategoria no)
    {
        if (no == null)
        {
            return 0;
        }

        return no.nivel;
    }
}