using System;
using System.Collections.Generic;

static class MergeSort
{
    public static void Ordenar<T>(List<T> lista, Comparison<T> comparar)
    {
        if (lista.Count < 2)
        {
            return;
        }

        T[] auxiliar = new T[lista.Count];
        Ordenar(lista, auxiliar, 0, lista.Count - 1, comparar);
    }

    private static void Ordenar<T>(
        List<T> lista, T[] auxiliar, int inicio, int fim, Comparison<T> comparar)
    {
        if (inicio >= fim)
        {
            return;
        }

        int meio = inicio + (fim - inicio) / 2;

        Ordenar(lista, auxiliar, inicio, meio, comparar);
        Ordenar(lista, auxiliar, meio + 1, fim, comparar);
        Intercalar(lista, auxiliar, inicio, meio, fim, comparar);
    }

    private static void Intercalar<T>(
        List<T> lista, T[] auxiliar, int inicio, int meio, int fim,
        Comparison<T> comparar)
    {
        int esquerda = inicio;
        int direita = meio + 1;
        int posicao = inicio;

        while (esquerda <= meio && direita <= fim)
        {
            if (comparar(lista[esquerda], lista[direita]) <= 0)
            {
                auxiliar[posicao] = lista[esquerda];
                esquerda++;
            }
            else
            {
                auxiliar[posicao] = lista[direita];
                direita++;
            }

            posicao++;
        }

        while (esquerda <= meio)
        {
            auxiliar[posicao] = lista[esquerda];
            esquerda++;
            posicao++;
        }

        while (direita <= fim)
        {
            auxiliar[posicao] = lista[direita];
            direita++;
            posicao++;
        }

        for (int i = inicio; i <= fim; i++)
        {
            lista[i] = auxiliar[i];
        }
    }
}