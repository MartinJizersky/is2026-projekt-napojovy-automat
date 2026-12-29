// Nápojový automat
// Automat bude poskytovat několik druhů nápojů - pole s názvy (každý nápoj bude mít cenu a potřebné ingredience)
// Systém placení (vhazování mincí)
// Systém pro správu surovin v automatu - pokud dojdou suroviny tak vyskočí hláška "požádat o doplnění surovin"
// Další nápady: vizualizovat klikání na automatu, volba velikosti kelímku, množství cukru

/***** === Úvodní obrazovka v konzoli === *****/
// Zatím jen návrh - Na konci předělat do finální verze
Console.Clear();
Console.WriteLine(@"
+------------------------------+
|       NÁPOJOVÝ AUTOMAT       |
|==============================|
|  +----------------+  +----+  |
|  |                |  | || |  |
|  |    VÍTEJTE!    |  | () |  |
|  |  ------------  |  +----+  |
|  |   Káva & Čaj   |  [1][2]  |
|  |                |  [3][4]  |
|  +----------------+  [____]  |
|                              |
|      +----------------+      |
|      |      ) (       |      |
|      |     |___|D     |      |
|      +----------------+      |
+------------------------------+
");

/***** === Základní nastavení === *****/
// Zásoby surovin v automatu
int water = 1000;   // ml
int milk = 750;     // ml
int coffee = 150;   // g
int tea = 50;       // g
int cocoa = 100;    // g
int syrup = 150;    // ml
int cups = 10;      // ks

// Druhy nápojů
Beverage[] drinks =
{
    new Beverage { Name = "Neperlivá voda", Price = 15, Water = 250}, // Water
    new Beverage { Name = "Čaj", Price = 30, Water = 250, Tea = 10}, // Water, tea
    new Beverage { Name = "Espresso", Price = 40, Water = 50, Coffee = 20}, // Water, coffee
    new Beverage { Name = "Cappuccino", Price = 60, Water = 250, Milk = 100, Coffee = 25}, // Water, milk, cofee
    new Beverage { Name = "Latte", Price = 50, Water = 200, Milk = 150, Coffee = 25}, // Water, milk, coffee
    new Beverage { Name = "Americano", Price = 45, Water = 150, Coffee = 20}, // Water, coffee
    new Beverage { Name = "Kakao", Price = 35, Milk = 250, Cocoa = 30}, // Milk, cocoa
    new Beverage { Name = "Horká čokoláda", Price = 45, Water = 50, Milk = 200, Cocoa = 25}, // Water, milk, cocoa
    new Beverage { Name = "Limonáda", Price = 25, Water = 250, Syrup = 30}, // Water, syrup
};

Console.WriteLine(drinks[3].Name);
Console.WriteLine(drinks[3].Price);





// Definice šablony objektu Beverage
class Beverage
{
    public string Name {get; set; } = ""; // 'get' povoluje hodnotu číst, 'set' povoluje hodnotu měnit, "" - výchozí hodnota
    public int Price {get; set; }
    public int Water {get; set; }
    public int Milk {get; set;}
    public int Coffee {get; set;}
    public int Tea {get; set;}
    public int Cocoa {get; set;}
    public int Syrup {get; set;}
}