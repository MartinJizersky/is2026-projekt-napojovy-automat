// Nápojový automat
// Automat bude poskytovat několik druhů nápojů - pole s názvy (každý nápoj bude mít cenu a potřebné ingredience)
// Systém placení (vhazování mincí)
// Systém pro správu surovin v automatu - pokud dojdou suroviny tak vyskočí hláška "požádat o doplnění surovin"
// Další nápady: vizualizovat klikání na automatu, volba velikosti kelímku, množství cukru

/***** === Úvodní obrazovka v konzoli === *****/
// Zatím jen návrh - Na konci předělat do finální verze
void vending_machine()  // Funkce pro vykreslení automatu do konzole
{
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
    Console.WriteLine();
    Console.WriteLine("=====================================================================");
    Console.WriteLine("Návod: Nejdříve si vyberte nápoj, poté vhoďte dostatečný počet mincí.");
    Console.WriteLine("=====================================================================");
    Console.WriteLine();
}

/***** === Základní nastavení === *****/
// Zásoby surovin v automatu
int water = 1000;   // ml
int milk = 750;     // ml
int coffee = 150;   // g
int tea = 50;       // g
int cocoa = 100;    // g
int syrup = 150;    // ml
int cups = 10;      // ks
int sugar = 100;    // g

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


/***** === Algoritmus automatu === *****/
string again = "a";

while (again.ToLower() == "a")
{
    vending_machine();
    // Zobrazení menu
    Console.Write("Chcete zobrazit nabídku nápojů? (a / n)   ");
    string show_menu = Console.ReadLine() ?? "";
    if (show_menu == "a")
        menu();

    Console.WriteLine();
    // Zvolení nápoje
    Console.Write($"Zadejte číslo nápoje (1 - {drinks.Length}):   ");
    int choice; // Uložení vybraného nápoje
    while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > drinks.Length){ // Pokud je číslo mimo rozsah nabídky tak se hláška pro vybrání nápoje vypíše znovu
        Console.Write($"Neplatná volba. Zadejte číslo od 1 do {drinks.Length}:   ");
    }
    
    // Vypsání volby
    Console.WriteLine($"Vybrali jste si: {drinks[choice-1].Name}");
    Console.WriteLine($"Cena nápoje: {drinks[choice-1].Price} Kč");

    // Zvolení množství cukru - pro vše mimo vodu
    if (choice != 1)
    {
        Console.WriteLine();
        Console.Write("Zvolte si množství cukru: |0 - 10  (10 = 2 čajové lžičky)|:   ");
        int sugar_amount; // Uložení množství cukru
        while (!int.TryParse(Console.ReadLine(), out sugar_amount) || sugar_amount < 0 || sugar_amount > 10){
            Console.Write($"Zadali jste neplatné množství. Zadejte číslo od 0 do 10:   ");
        }
        Console.WriteLine(sugar_amount);
    }

    // Způsob platby - hotově / kartou
    vending_machine();
    Console.WriteLine($"Zaplaťte: {drinks[choice-1].Price} Kč. Hotově nebo kartou? (h / k):   ");
    Console.WriteLine();
    string payment_method = (Console.ReadLine() ?? "").ToLower().Trim();
    Console.WriteLine(payment_method);

    again = "n";
}


/***** === Funkce === *****/

// Nabídka
void menu()
{
    Console.WriteLine("Nabídka nápojů:");
    for (int i = 0; i < drinks.Length; i++)
    {
        Console.WriteLine($"{i+1}. {drinks[i].Name} - {drinks[i].Price} Kč");
    }
}

// Platba kartou


// Platba hotově


/***** === Definice šablony objektu Beverage === *****/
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