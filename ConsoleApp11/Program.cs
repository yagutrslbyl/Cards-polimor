using ConsoleApp11;

Card card = new StandartCard("112", "Yaqut", 2555, 34);
card.Deposit(100);
card.WithDraw(123);
Console.WriteLine($"Cari balans: {card.GetBalance}");

StandartCard scard = new StandartCard("12345678", "Yaqut", 3214, 3);
scard.WithDraw(100);

PremiumCard pcard = new PremiumCard("12344444", "Yaqut", 1244, 12);
pcard.WithDraw(12);
Console.WriteLine(pcard.GetBalance);

BusinessCard bcard = new BusinessCard("1626627", "Yaqut", 1788, 23);
bcard.WithDraw(45);
Console.WriteLine(bcard.GetBalance);
