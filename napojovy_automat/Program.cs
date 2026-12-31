// Nápojový automat
// Dodělat ještě případ pro nedostatek cukru
// Zkusit vizualizovat stav surovin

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
    Console.WriteLine("Návod: Nejdříve si vyberte nápoj, poté zvolte způsob platby.");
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
int sugar = 50;    // g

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


/***** === Algoritmus automatu === *****/
string again = "a";
string refill;

while (again.ToLower() == "a")
{
    vending_machine();

    // Pokud počet kelímku klesne na nulu, nelze objednat další nápoj, dokud se nedoplní zásoby
    if (cups <= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("V automatu došly kelímky! Bez doplnění nelze vydat žádný nápoj.");
        Console.ResetColor();

        Console.Write("Chcete požádat obsluhu o doplnění zásob? (a / n):   ");
        refill = (Console.ReadLine() ?? "").Trim().ToLower();
        while (refill != "a" && refill != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Zadali jste špatnou hodnotu!");
            Console.ResetColor();
            Console.Write("Zadejte 'a' (ano) nebo 'n' (ne):   ");
            refill = (Console.ReadLine() ?? "").Trim().ToLower();
        }

        if (refill == "a")
        {
            ingredients_refill();
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Bez kelímků nelze objednat žádný nápoj.");
            break; // ukončí program
        }
    }

    // Zobrazení menu
    Console.Write("Chcete zobrazit nabídku nápojů? (a / n)   ");
    string show_menu = (Console.ReadLine() ?? "").ToLower();
    if (show_menu == "a")
        menu();

    Console.WriteLine();

    // Zvolení nápoje
    Console.Write($"Zadejte číslo nápoje (1 - {drinks.Length}):   ");
    int choice; // Uložení vybraného nápoje

    // Není dostatek ingrediencí
    while (true)
    {
        if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > drinks.Length){ // Pokud je číslo mimo rozsah nabídky tak se hláška pro vybrání nápoje vypíše znovu
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Neplatná volba. Zadejte číslo od 1 do {drinks.Length}:   ");
            Console.ResetColor();
        }
        else if (!check_ingredients(drinks[choice - 1])){
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Omlouváme se. Na nápoj {drinks[choice-1].Name} není dostatek ingrediencí.");
            Console.ResetColor();

            // Dotaz na doplnění ingrediencí
            Console.Write("Chcete požádat obsluhu o doplnění zásob? (a / n):   ");
            refill = (Console.ReadLine() ?? "").ToLower();
            while (refill != "a" && refill != "n")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Zadali jste špatnou hodnotu!");
                Console.ResetColor();
                Console.Write("Zadejte 'a' (ano) nebo 'n' (ne):   ");
                refill = (Console.ReadLine() ?? "").ToLower();
            }
            if (refill == "a"){
                ingredients_refill();
                break;
            // Zvolení jiného nápoje
            } else {
                Console.WriteLine("Vyberte si jiný nápoj");
            }
        } 
        else {
            break; // Je dostatek surovin
        }
    }
    // Vypsání volby
    Console.WriteLine($"Vybrali jste si: {drinks[choice-1].Name}");
    Console.WriteLine($"Cena nápoje: {drinks[choice-1].Price} Kč");

    // Zvolení množství cukru
    int sugar_amount = 0; // Uložení množství cukru
    if (choice != 1) // Mimo nápoj 1 (voda)
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write("Zvolte si množství cukru: |0 - 10  (10 = 2 čajové lžičky)|:   ");
            if (!int.TryParse(Console.ReadLine(), out sugar_amount) || sugar_amount < 0 || sugar_amount > 10){
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Zadali jste neplatné množství. Zadejte číslo od 0 do 10:   ");
                Console.ResetColor();
            }
            else if (sugar_amount > sugar){
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Omlouváme se. V automatu zbývá pouze {sugar} g cukru.");
                Console.ResetColor();

                // Dotaz na doplnění ingrediencí
                Console.Write("Chcete požádat obsluhu o doplnění zásob? (a / n):   ");
                refill = (Console.ReadLine() ?? "").ToLower();
                while (refill != "a" && refill != "n")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Zadali jste špatnou hodnotu!");
                    Console.ResetColor();
                    Console.Write("Zadejte 'a' (ano) nebo 'n' (ne):   ");
                    refill = (Console.ReadLine() ?? "").ToLower();
                }
                if (refill == "a"){
                    ingredients_refill();
                    break;

                } else if (sugar == 0){
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Nápoj bude připraven bez cukru");
                    Console.ResetColor();
                    break;
                } else {
                    Console.WriteLine($"Zvolte prosím menší množství cukru (0 - {sugar}):   ");
                }
            } 
            else {
                break; // Je dostatek cukru
            }
        }
    }

    // Způsob platby - hotově / kartou

    string payment_method;
    Console.WriteLine($"Zaplaťte: {drinks[choice-1].Price} Kč. Hotově nebo kartou? (h / k):   ");
    Console.WriteLine();
    payment_method = (Console.ReadLine() ?? "").ToLower().Trim();
    while (payment_method != "h" && payment_method != "k"){ // Špatně zadaná hodnota
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Špatně zadaný způsob platby. Zkuste to znovu.");
        Console.ResetColor();
        payment_method = (Console.ReadLine() ?? "").ToLower().Trim();
    }

    // Platba kartou
    if (payment_method == "k"){
        vending_machine();
        pay_by_card(drinks[choice-1].Price);
    }

    // Platba hotově
    int paid_amount;
    if (payment_method == "h"){
        vending_machine();
        paid_amount = pay_by_cash(drinks[choice-1].Price);
        // Přeplatek
        int change = paid_amount - drinks[choice-1].Price;
        if (change > 0)
            Console.WriteLine($"Automat vrací přeplatek {change} Kč.");
        
        // Dokončení platby v hotovosti
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Platba proběhla úspěšně!");
        Console.ResetColor();
    }

    // Zpracování nápoje
    make_drink(drinks[choice - 1], sugar_amount);

    // Dotaz na znovuspuštění automatu
    Console.WriteLine(water);
    Console.WriteLine(milk);
    Console.WriteLine(coffee);
    Console.WriteLine(tea);
    Console.WriteLine(cocoa);
    Console.WriteLine(syrup);
    Console.WriteLine(cups);
    Console.WriteLine(sugar);
    Console.Write("Chcete si koupit další nápoj? (a / n):   ");
    again = (Console.ReadLine() ?? "").ToLower();
}


/***** === Funkce === *****/

/*** Nabídka ***/
void menu()
{
    Console.WriteLine("Nabídka nápojů:");
    for (int i = 0; i < drinks.Length; i++)
    {
        Console.WriteLine($"{i+1}. {drinks[i].Name} - {drinks[i].Price} Kč");
    }
}

/*** Platba kartou ***/
void pay_by_card(int price)
{
    Console.WriteLine($"Částka k úhradě: {price} Kč");
    Console.Write("Přiložtě kartu k terminálu (stiskněte libovolnou klávesu). ");
    Console.ReadKey(true); // true - klávesa se nevypíše do konzole

    Console.WriteLine();
    Console.WriteLine("Zpracovávám platbu...");
    Thread.Sleep(1500); // Pauza
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Platba {price} Kč byla schválena!");
    Console.ResetColor();
}

/*** Platba hotově ***/
int pay_by_cash(int price)
{
    Console.WriteLine("Automat přijímá pouze mince o hodnotě: 1Kč, 2Kč, 5Kč, 10Kč, 20Kč a 50Kč");
    int[] allowed_coins = {1, 2, 5, 10, 20, 50};
    int inserted = 0;

    // Cyklus vhazování mincí - opakuje se dokud nebude vhozen dostatečný počet mincí
    while (inserted < price){
        Console.Write($"Zbývá zaplatit {price - inserted} Kč. Jakou minci vhazujete?:   ");
        int coin;

        // Kontrola, zda vhozená mince je celé číslo a je jednou z povolených mincí
        if (int.TryParse(Console.ReadLine(), out coin) && Array.IndexOf(allowed_coins, coin) != -1) // -1 aby se nevracela hodnota 0 (obsazena)
        {
            inserted += coin;
            Console.WriteLine($"Přijata mince {coin} Kč. Celkem vhozeno: {inserted} Kč.");
            Console.WriteLine();
        } else {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Neplatná mince! Zadejte hodnotu mince znovu:   ");
            Console.ResetColor();
        }
    }
    return inserted;

}

/*** Kontrola surovin ***/
bool check_ingredients(Beverage drink)
{
    return water >= drink.Water &&
           milk >= drink.Milk &&
           coffee >= drink.Coffee &&
           tea >= drink.Tea &&
           cocoa >= drink.Cocoa &&
           syrup >= drink.Syrup &&
           cups >= 1;
}

/*** Doplnění ingrediencí ***/
void ingredients_refill()
{
    Console.WriteLine();
    Console.WriteLine("Přivolávám obsluhu k doplnění automatu...");
    Thread.Sleep(2500);
    Console.WriteLine("Probíhá doplňování surovin...");
    Thread.Sleep(3000);

    water = 1000; 
    milk = 750; 
    coffee = 150;
    tea = 50;    
    cocoa = 100; 
    syrup = 150; 
    cups = 10;
    sugar = 50; 

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Zásoby byly úspěšně doplněny!");
    Console.ResetColor();
}

/*** Zpracování nápoje ***/
void make_drink(Beverage drink, int sugar_needed)
{
    water -= drink.Water;
    milk -= drink.Milk;
    coffee -= drink.Coffee;
    tea -= drink.Tea;
    cocoa -= drink.Cocoa;
    syrup -= drink.Syrup;
    cups -= 1;
    if (sugar_needed <= sugar) // Ochrana proti množství cukru v záporných číslech
        sugar -= sugar_needed;

    Console.WriteLine($"Připravuji {drink.Name}...");
    Thread.Sleep(2000);
}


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