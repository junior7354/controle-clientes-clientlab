using System.Globalization;
using ControleClientesClientLab.Models;

List<Clientes> clientes = new();
const string ARQUIVO = "clientes.txt";

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

CarregarArquivo();

while (true)
{
    Console.WriteLine("\n=== CONTROLE DE CLIENTES (ClientLab) ===");
    Console.WriteLine("1 - Cadastrar Pessoa Física (PF)");
    Console.WriteLine("2 - Cadastrar Pessoa Jurídica (PJ)");
    Console.WriteLine("3 - Listar clientes");
    Console.WriteLine("4 - Salvar em arquivo");
    Console.WriteLine("5 - Carregar do arquivo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");
    string? op = Console.ReadLine();

    switch (op)
    {
        case "1":
            CadastrarPF();
            break;
        case "2":
            CadastrarPJ();
            break;
        case "3":
            Listar();
            break;
        case "4":
            SalvarArquivo();
            break;
        case "5":
            CarregarArquivo();
            break;
        case "0":
            SalvarArquivo();
            Console.WriteLine("Saindo...");
            return;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

void CadastrarPF()
{
    Console.WriteLine("\n--- Cadastro PF ---");
    PessoaFisica pf = new();

    pf.Nome = LerTextoObrigatorio("Nome: ");
    pf.Endereco = LerTextoObrigatorio("Endereço: ");
    pf.CPF = LerDocumento("CPF (11 dígitos): ", 11);
    pf.RG = LerTextoObrigatorio("RG: ");

    float v = LerFloat("Valor (R$): ");
    pf.Pagar_Imposto(v);

    clientes.Add(pf);
    Console.WriteLine("PF cadastrada com sucesso!");
}

void CadastrarPJ()
{
    Console.WriteLine("\n--- Cadastro PJ ---");
    PessoaJuridica pj = new();

    pj.Nome = LerTextoObrigatorio("Nome: ");
    pj.Endereco = LerTextoObrigatorio("Endereço: ");
    pj.CNPJ = LerDocumento("CNPJ (14 dígitos): ", 14);
    pj.IE = LerTextoObrigatorio("IE: ");

    float v = LerFloat("Valor (R$): ");
    pj.Pagar_Imposto(v);

    clientes.Add(pj);
    Console.WriteLine("PJ cadastrada com sucesso!");
}

void Listar()
{
    Console.WriteLine("\n--- LISTA DE CLIENTES ---");
    if (clientes.Count == 0)
    {
        Console.WriteLine("Nenhum cliente cadastrado.");
        return;
    }

    for (int i = 0; i < clientes.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {clientes[i]}");
    }
}

string LerTextoObrigatorio(string msg)
{
    while (true)
    {
        Console.Write(msg);
        string? txt = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(txt))
            return txt.Trim();

        Console.WriteLine("Valor obrigatório. Tente novamente.");
    }
}

string LerDocumento(string msg, int tamanho)
{
    while (true)
    {
        Console.Write(msg);
        string? doc = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(doc))
        {
            Console.WriteLine("Documento obrigatório.");
            continue;
        }

        // remove tudo que não é dígito
        doc = new string(doc.Where(char.IsDigit).ToArray());

        if (doc.Length != tamanho)
        {
            Console.WriteLine($"Deve conter exatamente {tamanho} dígitos.");
            continue;
        }

        return doc;
    }
}

float LerFloat(string msg)
{
    while (true)
    {
        Console.Write(msg);
        string? entrada = Console.ReadLine();

        if (float.TryParse(entrada, out float v) && v >= 0)
            return v;

        Console.WriteLine("Valor inválido. Digite um número >= 0.");
    }
}

void SalvarArquivo()
{
    using StreamWriter sw = new(ARQUIVO);

    foreach (var c in clientes)
    {
        // Formato simples por linha:
        // PF;Nome;Endereco;CPF;RG;Valor
        // PJ;Nome;Endereco;CNPJ;IE;Valor

        if (c is PessoaFisica pf)
            sw.WriteLine($"PF;{pf.Nome};{pf.Endereco};{pf.CPF};{pf.RG};{pf.Valor}");
        else if (c is PessoaJuridica pj)
            sw.WriteLine($"PJ;{pj.Nome};{pj.Endereco};{pj.CNPJ};{pj.IE};{pj.Valor}");
    }

    Console.WriteLine("Arquivo salvo com sucesso!");
}

void CarregarArquivo()
{
    if (!File.Exists(ARQUIVO))
        return;

    clientes.Clear();

    var linhas = File.ReadAllLines(ARQUIVO);
    foreach (var linha in linhas)
    {
        var p = linha.Split(';');
        if (p.Length < 6) continue;

        string tipo = p[0];

        if (tipo == "PF")
        {
            var pf = new PessoaFisica
            {
                Nome = p[1],
                Endereco = p[2],
                CPF = p[3],
                RG = p[4]
            };
            float v = float.Parse(p[5]);
            pf.Pagar_Imposto(v);
            clientes.Add(pf);
        }
        else if (tipo == "PJ")
        {
            var pj = new PessoaJuridica
            {
                Nome = p[1],
                Endereco = p[2],
                CNPJ = p[3],
                IE = p[4]
            };
            float v = float.Parse(p[5]);
            pj.Pagar_Imposto(v);
            clientes.Add(pj);
        }
    }

    Console.WriteLine("Arquivo carregado!");
}