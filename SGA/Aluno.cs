public class Aluno
{   public int id { get; set; }
    public string Nome { get; set; }
    public int Idade { get; set; }
    public string CPF { get; set; }
    public string Endereco { get; set; }

    public override string ToString()
    {
        return $"Nome: {Nome}, Idade: {Idade}, CPF: {CPF}, Endereço: {Endereco}";
    }
}