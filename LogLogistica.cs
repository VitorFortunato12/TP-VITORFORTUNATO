using System;
using System.IO;

class LogLogistica
{
    private string caminho;

    public LogLogistica(string caminho = "log_logistica.txt")
    {
        this.caminho = Path.Combine(AppContext.BaseDirectory, caminho);
    }

    public void Registrar(string mensagem)
    {
        string dataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        string linha = $"{dataHora} | {mensagem}";

        File.AppendAllText(caminho, linha + Environment.NewLine);
    }
}