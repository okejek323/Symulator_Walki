// See https://aka.ms/new-console-template for more information

using FightSim;

Postac Bohater = new Postac();
Bohater.imie = "Maciej";

Postac Zloczyńca = new Postac();
Zloczyńca.imie = "Mateusz";


Random rnd = new Random();
int num1 = rnd.Next(10, 50);

Bohater.Atakuj(Zloczyńca, num1);
Console.WriteLine($"{Bohater.imie} zadał {num1} obrażeń {Zloczyńca.imie}");
Zloczyńca.OtrzymajObrazenia(num1);
Console.WriteLine($"\n{Zloczyńca.imie} ma {Zloczyńca.punktyZycia} hp");



