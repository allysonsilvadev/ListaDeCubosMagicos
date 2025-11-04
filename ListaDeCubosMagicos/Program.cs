// Coleção de cubo mágico

void EscreveLinha(string texto, ConsoleColor cor = ConsoleColor.Gray)
{
    Console.ForegroundColor = cor;
    Console.WriteLine(texto);
}

void Escreve(string texto, ConsoleColor cor = ConsoleColor.Gray)
{
    Console.ForegroundColor = cor;
    Console.Write(texto);
}

void Limpar()
{
    Console.Clear();
}

List<string> itens = new List<string>();
itens.Add("Mirroe Blocks");
itens.Add("Pyraminx");
itens.Add("3x3x3");


string opcaoPrincipal = "";

do
{
    Limpar();
    EscreveLinha("Minha coleção de Cubos Mágicos", ConsoleColor.Green);
    EscreveLinha("Desenvolvido por Allyson Silva - RA 942516484\n", ConsoleColor.DarkGray);

    EscreveLinha("Digite uma opção:\n");
    EscreveLinha("1 - Listar Cubos", ConsoleColor.Blue);
    EscreveLinha("S - Sair\n", ConsoleColor.Red);

    Escreve("Opção:");
    opcaoPrincipal = Console.ReadLine().ToLower();

    switch (opcaoPrincipal)
    {
        case "1":
            ListarItens();
            break;
        default:
            break;
    }

} while (opcaoPrincipal != "s");

void ListarItens()
{
    string opcaoLista = "";

    do
    {
        Limpar();

        EscreveLinha("Lista de Cubos Mágicos\n");
        for (int i = 0; i < itens.Count; i++)
        {
            string numero = (i + 1).ToString();
            string item = itens[i];
            EscreveLinha($"{numero} - {item}", ConsoleColor.Yellow);
        }

        EscreveLinha("\nDigite o número do Item ou:\n");
        EscreveLinha("N - Adicionar Novo item", ConsoleColor.Green);
        EscreveLinha("V - Para voltar\n", ConsoleColor.Red);
        EscreveLinha("Opção: ");
        opcaoLista = Console.ReadLine().ToLower();

        switch (opcaoLista)
        {
            case "n":
                NovoItem();
                break;
            default:
                int numeroItem = 0;
                if (int.TryParse(opcaoLista, out numeroItem))
                {
                    int indice = numeroItem - 1;
                    Detalhes(indice);
                }
                break;
        }

    } while (opcaoLista != "v");
}

void NovoItem()
{
    Limpar();

    EscreveLinha("Digite o nome do Cubo Mágico");
    Escreve("Nome: ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    string novoItem = Console.ReadLine();
    itens.Add(novoItem);
}

void Detalhes(int indice)
{
    string opcaoDetalhe = "";

    do
    {
        Limpar();

        EscreveLinha(itens[indice], ConsoleColor.Yellow);
        EscreveLinha("\nDigite uma opção:\n");
        EscreveLinha("R - Renomear", ConsoleColor.Blue);
        EscreveLinha("X - Excluir", ConsoleColor.Red);
        EscreveLinha("V - Voltar", ConsoleColor.Red);

        Escreve("\nOpção: ");
        opcaoDetalhe = Console.ReadLine().ToLower();

        switch (opcaoDetalhe)
        {
            case "r":
                Escreve("Novo nome: ");
                string novoNome = Console.ReadLine();
                itens[indice] = novoNome;
                break;
            case "x":
                itens.RemoveAt(indice);
                opcaoDetalhe = "v";
                break;
            default:
                break;
        }

    } while (opcaoDetalhe != "v");
}