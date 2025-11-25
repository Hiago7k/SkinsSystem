using System;
using SkinsSystem;

Skins skins = new Skins("AK-47 | Redline", "Field-Tested", 15.50m, 1);
skins.AdicionarSkin(skins);
Skins skins2 = new Skins("USP | PrintStream", "Factory-New", 450.10m, 2);
skins.AdicionarSkin(skins2);












Console.WriteLine("Seja Bem vindo a Orange Store");

bool lojaAberta = true;

while(lojaAberta)
{ 

Console.WriteLine("\nEscolha uma das opções abaixo:");

Console.WriteLine("1 - Para ver o estoque de Skins");
Console.WriteLine("2 - Quero comprar uma Skin");
Console.WriteLine("3 - Quero vender uma Skin");
Console.WriteLine("4 - Quero vender uma Skin");
Console.WriteLine("5 - Sair..");

int escolha = int.Parse(Console.ReadLine()!);

switch (escolha)
{
    case 1:
            skins.EstoqueDeSkins();
            break;

    case 2:
            Console.WriteLine("Qual skin do estoque deseja comprar?:");
            skins.EstoqueDeSkins();
            Console.WriteLine("Por gentileza digite o ID da skin que deseja: ");
            int idDesejado = int.Parse(Console.ReadLine()!);
            
            SkinsDisponiveis skinEscolhida = new SkinsDisponiveis(skins.NomeDaSkin, skins.CondicaoDaSkin, skins.PrecoDaSkin, skins.IdDaSkin);
            skinEscolhida.IdDaSkin = idDesejado;
            skinEscolhida.ComprarSkin();         
           

            // implementar a logica de compra aqui
            Console.WriteLine($"Parabéns pela compra da skin {skins.NomeDaSkin} por {skins.PrecoDaSkin:C} reais!");
            break;

    case 3:
        break;

    case 4:
           
        break;

    case 5:
            lojaAberta = false;
            break;

    default:
                Console.WriteLine("Opção inválida, tente novamente.");
        break;
}
}