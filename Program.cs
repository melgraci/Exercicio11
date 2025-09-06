


using System;

class Program
{
    static string decodificar(string fraseCodificada)
    {
        int n = fraseCodificada.Length;
        int pos = 0;
        char[] decodifica = new char[n];

        for (int i=0;i<n;i++) /*Fiz com o auxílio da IA para fazer as comparações ,
                                pois não entendi muito bem kkk, porém 
                                acho que desse jeito tbm n esta correto(se o senhor puder postar o crreto*/ 
        {
            if (fraseCodificada[i] != 'p' && fraseCodificada[i] != 'P')
            {
                decodifica[pos] = fraseCodificada[i];
                pos++;
            }
            else
            {
                if (i + 1 < n && (fraseCodificada[i + 1] == 'p' || fraseCodificada[i + 1] == 'P'))
                {
                    
                    decodifica[pos] = 'p';
                    pos++;
                    i++; 
                }
                else if (i + 1 < n &&
                         (fraseCodificada[i + 1] == 'a' || fraseCodificada[i + 1] == 'e' || fraseCodificada[i + 1] == 'i' ||
                          fraseCodificada[i + 1] == 'o' || fraseCodificada[i + 1] == 'u' ||
                          fraseCodificada[i + 1] == 'A' || fraseCodificada[i + 1] == 'E' || fraseCodificada[i + 1] == 'I' ||
                          fraseCodificada[i + 1] == 'O' || fraseCodificada[i + 1] == 'U'))
                {
                    
                }
                else
                {
                    
                    decodifica[pos] = fraseCodificada[i];
                    pos++;
                }
            }
        }

        return new string(decodifica, 0, pos);
    }

    static void Main()
    {
        Console.WriteLine("Entre com uma frase codificada:");
        string frase = Console.ReadLine();
        Console.WriteLine("Frase decodificada: " + decodificar(frase));
    }
}
