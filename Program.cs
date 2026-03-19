using System.Collections;

// List é uma coleção genérica, desde que seja especificado no momento da criação da lista.
/*var carrinho = new List<Produto>() 
{
    new Produto { Nome = "Notebook", Preco = 2500.00 },
    new Produto { Nome = "Smartphone", Preco = 1500.00 },
    new Produto { Nome = "Tablet", Preco = 800.00 }
};

class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
}

foreach (var produto in carrinho)
{
    Console.WriteLine($"Produto: {Nome} - Preço: {Preço}")
}
*/


var pares = NumerosParesComYield();
var contador = 0;
foreach (var par in pares)
{
    contador++;
    Console.WriteLine(par);
    if (contador > 200) break;
}

//O método NumerosParesSemYield é um exemplo de como gerar uma lista completa de números pares até um limite especificado,
//o que pode ser ineficiente em termos de memória e desempenho, especialmente para limites grandes.
IEnumerable<int> NumerosParesSemYield(int limite)
{
    var lista = new List<int>();
    for (int i = 0; i < limite; i++)
    {
        Console.WriteLine($"Processando o número {i}...");
        lista.Add(i * 2);
    }
    return lista;
}

//O método NumerosParesComYield é um exemplo de como usar a palavra-chave yield return para criar
//um iterador personalizado que gera números pares até um limite especificado.
IEnumerable<int> NumerosParesComYield()
{
    var i = 0;
    while (true)
    {
        Console.WriteLine($"Processando o número {i}...");
        yield return i * 2;
        if (i > 100)
        {
            Console.WriteLine("Saindo do Enumerator");
            yield break;//yield break é usado para encerrar a iteração antecipadamente, indicando que não há mais elementos a serem retornados.
        }
        i++;
    }

    /*for (int i = 0; i < limite; i++)
    {
        Console.WriteLine($"Processando o número {i}...");
        yield return i * 2;
    }*/
    
}

var diasDaSemana = new DiasDaSemana();

void PercorrendoComForEach()
{
    foreach (string dia in diasDaSemana)//IEnumerable 
    {
        Console.WriteLine(dia);
    }
}

void PercorrendoComEnumerator()
{
    var enumerator = diasDaSemana.GetEnumerator();
    while (enumerator.MoveNext())
    {
        var dia = enumerator.Current;
        Console.WriteLine(dia);
    }
}

//IEnumerator é uma interface que define os métodos necessários para iterar sobre uma coleção personalizada . Ela inclui o método MoveNext(), que avança para o próximo elemento da coleção,
//o método Reset(), que reinicia a iteração, e a propriedade Current, que retorna o elemento atual da coleção.
class DiasDaSemanaEnumerator : IEnumerator<string>
{
    //A posição inicial é -1, indicando que o enumerador está antes do primeiro elemento da coleção.
    //é necessário para que o método MoveNext() funcione corretamente, avançando para o primeiro elemento quando chamado pela primeira vez.
    private int posicao = -1;
    private string[] dias = { "Domingo", "Segunda-feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado" };
    public string Current => dias[posicao];

    object IEnumerator.Current => Current;

    public void Dispose()
    {
    }

    // MoveNext() retorna true enquanto houver elementos para iterar, e false quando a iteração chegar ao fim da coleção.
    public bool MoveNext()
    {
        posicao++;
        return posicao < dias.Length;
    }

    // Reset() é usado para reiniciar a iteração, definindo a posição de volta para -1,
    // o que significa que o enumerador estará novamente antes do primeiro elemento da coleção.
    public void Reset()
    {
        posicao = -1;
    }
}


class DiasDaSemana : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator()
    {
        //yield return é uma palavra-chave que permite retornar um elemento de cada vez em um método que retorna um IEnumerable ou IEnumerator,
        //facilitando a criação de coleções personalizadas.
        //A responsabilidade do Yield return á da máquina virtual do C# gerenciar o estado do método
        yield return "Domingo";
        yield return "Segunda-Feira";
        yield return "Terça-Feira";
        yield return "Quarta-Feira";
        yield return "Quinta-Feira";
        yield return "Sexta-Feira";
        yield return "Sábado";
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}