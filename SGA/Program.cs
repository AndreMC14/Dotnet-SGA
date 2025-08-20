class Program
{
    static void Main(string[] args)
    {
        ICadastrar cadastro = new Cadastrar();
        SGA sistema = new SGA(cadastro);
        sistema.ExibirMenu();
    }
}


  