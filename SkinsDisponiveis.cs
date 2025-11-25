namespace SkinsSystem;

internal class SkinsDisponiveis
{

    // oque estamos fazendo aqui e utilizar o conceito de composicao
    public SkinsDisponiveis(string nomedaskin, string condicaodaskin, decimal precodaskin, int iddaskin)
    {
        NomeDaSkin = nomedaskin;
        CondicaoDaSkin = condicaodaskin;
        PrecoDaSkin = precodaskin;
        IdDaSkin = iddaskin;

    }
    public string NomeDaSkin { get; set; }
    public string CondicaoDaSkin { get; set; }
    public decimal PrecoDaSkin { get; set; }
    public int IdDaSkin { get; set; }



    // queremos definir a compra da skin pelo ID dela
    // entao precisamos receber o ID como parametro no metodo ComprarSkin

    // porem como o ID ja existe na classe Skins, podemos acessar ele atraves de um objeto dessa classe
    // entao precisamos passar esse objeto como parametro no metodo ComprarSkin

    // assim podemos acessar o ID da skin atraves do objeto recebido como parametro
    // e definir a compra da skin pelo ID dela
    // dessa forma estamos utilizando o conceito de composicao
    // onde a classe SkinsDisponiveis possui um objeto da classe Skins

    public void ComprarSkin(Skins skin)
    // recebendo o objeto skin como parametro
    // agora precisamos acessar o ID da skin atraves do objeto recebido
    {
        skin.IdDaSkin.ToString();
        Console.WriteLine($"Voce comprou a skin: {skin.NomeDaSkin} por {skin.PrecoDaSkin} reais.");
    }

}
