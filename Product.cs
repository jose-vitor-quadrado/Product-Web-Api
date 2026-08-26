public class Product
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public string Cor { get; set; }
    public string Marca { get; set; }
    public bool Ativo { get; set; }

    public Product(
        int id, 
        string descricao, 
        string cor, 
        string marca, 
        bool ativo
    )
    {
        Id = id;
        Descricao = descricao;
        Cor = cor;
        Marca = marca;
        Ativo = ativo;
    }

    public Product() {}
}