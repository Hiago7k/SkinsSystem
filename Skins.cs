namespace SkinsSystem;

internal class Skins
{
    public Skins(string nomedaskin, string condicaodaskin, decimal precodaskin, Skins iddaskin)
    {

        NomeDaSkin = nomedaskin;
        CondicaoDaSkin = condicaodaskin;
        PrecoDaSkin = precodaskin;
        IdDaSkin = iddaskin;
    }

    public string NomeDaSkin { get; set; }
    public string CondicaoDaSkin { get; set; }
    public decimal PrecoDaSkin { get; set; }


    public Skins IdDaSkin { get; set; }


    // metodo de estoque de skins

    List<Skins> skinsDisponiveis = new List<Skins>();

    public void AdicionarSkin(Skins skin)
    {
        skinsDisponiveis.Add(skin);
    }   

    public void EstoqueDeSkins()
    { 
        foreach(var skin in skinsDisponiveis)
        {
            Console.WriteLine($"Nome da Skin: {skin.NomeDaSkin}, Condição: {skin.CondicaoDaSkin}, Preço: {skin.PrecoDaSkin:C}, ID da Skin: {skin.IdDaSkin}");
        }
    }

}
