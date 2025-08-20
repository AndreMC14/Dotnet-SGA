public class SGA
{
    private ICadastrar cadastro;

    public SGA(ICadastrar cadastro)
    {
        this.cadastro = cadastro;
    }

    public void ExibirMenu()
    {
        int opcao;
        do
        {
            Console.WriteLine("\nSistema de Gestão de Alunos - SGA");
            Console.WriteLine("1 - Cadastrar Aluno");
            Console.WriteLine("2 - Listar Alunos");
            Console.WriteLine("3 - Alterar Aluno");
            Console.WriteLine("4 - Remover Aluno");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    CadastrarAluno();
                    break;
                case 2:
                    ListarAlunos();
                    break;
                case 3:
                    AlterarAluno();
                    break;
                case 4:
                    RemoverAluno();
                    break;
            }
        } while (opcao != 0);
    }

    private void CadastrarAluno()
    {
        var aluno = new Aluno();
        Console.WriteLine("Nome: ");
        aluno.Nome = Console.ReadLine();
        Console.WriteLine("Idade: ");
        aluno.Idade = int.Parse(Console.ReadLine());
        Console.WriteLine("CPF: ");
        aluno.CPF = Console.ReadLine();
        Console.WriteLine("Endereço: ");
        aluno.Endereco = Console.ReadLine();
        

        cadastro.AdicionarAluno(aluno);
        Console.Clear();
        Console.WriteLine("Aluno cadastrado com sucesso!");
    }

    private void ListarAlunos()
    {
        var alunos = cadastro.ListarAlunos();
        Console.WriteLine("\nLista de Alunos:");
        foreach (var aluno in alunos)
        {
            Console.WriteLine(aluno);
        }
    }

    private void AlterarAluno()
    {
        Console.WriteLine("Informe o CPF do aluno a alterar: ");
        string cpf = Console.ReadLine();

        var alunoAtualizado = new Aluno();
        Console.WriteLine("Novo Nome: ");
        alunoAtualizado.Nome = Console.ReadLine();
        Console.WriteLine("Nova Idade: ");
        alunoAtualizado.Idade = int.Parse(Console.ReadLine());
        Console.WriteLine("Novo Endereço: ");
        alunoAtualizado.Endereco = Console.ReadLine();
        alunoAtualizado.CPF = cpf;

        if (cadastro.AlterarAluno(cpf, alunoAtualizado))
            Console.WriteLine("Aluno alterado com sucesso!");
        else
            Console.WriteLine("Aluno não encontrado.");
    }

    private void RemoverAluno()
    {
        Console.Write("Informe o CPF do aluno a remover: ");
        string cpf = Console.ReadLine();

        if (cadastro.RemoverAluno(cpf))
            Console.WriteLine("Aluno removido com sucesso!");
        else
            Console.WriteLine("Aluno não encontrado.");
    }
}