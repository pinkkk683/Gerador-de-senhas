using System;
using System.Text;

public class Gerador
{
    private static readonly string letrasMinusculas = "abcdefghijklmnopqrstuvwxyz";
    private static readonly string letrasMaiusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static readonly string numeros = "0123456789";
    private static readonly string simbolos = "!@#$%^&*()_-+=<>?";

    private static readonly string todosCaracteres = letrasMinusculas + letrasMaiusculas + numeros + simbolos;

    private Random rnd = new Random();

    public string GerarSenha(int tamanho)
    {
        StringBuilder senha = new StringBuilder();

        for (int i = 0; i < tamanho; i++)
        {
            int index = rnd.Next(todosCaracteres.Length);
            senha.Append(todosCaracteres[index]);
        }

        return senha.ToString();
    }
}
