Q1();
Q2();
Q3();
Q4();
Q5();
Q6();
Q7();
Q8();
Q9();
Q10();
PrintFirstBook();
static void Q1()
{
    int pages = 464;

    if (pages > 300)
    {
        Console.WriteLine("Long Book");
    }
    else
    {
        Console.WriteLine("Short Book");
    }
}

static void Q2()
{
    int pages = 464;
    bool isAvailable = true;

    if (pages > 300 && isAvailable == true)
    {
        Console.WriteLine("You can borrow this book");
    }
}
static void Q3()
{
    string title = "Refactoring";

    switch (title)
    {
        case "Clean Code":
            Console.WriteLine("Great choice!");
            break;

        case "Refactoring":
            Console.WriteLine("Nice pick!");
            break;

        default:
            Console.WriteLine("Never heard of it");
            break;
    }
}
static void Q4()
{
    int pages = 464;

    string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

    Console.WriteLine(sizeLabel);
}
static void Q5()
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

    for (int i = 0; i < books.Length; i++)
    {
        Console.WriteLine((i + 1) + ". " + books[i]);
    }
}
static void Q6()
{
    string[] books = { "Clean Code" , "The Pragmatic Programmer", "Refactoring" };
int i = 0;
    while (i < books.Length)
    {
        Console.WriteLine(books[i]);
        i++;
    }
}
static void Q7()
{
    int i = 0;
    do
    {
        Console.WriteLine("Checking book...");
        i++;
    }
    while (i < 3);
}
static void Q8()
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    foreach (string book in books)
    {
        Console.WriteLine(book);
}
}
static void Q9()
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

    foreach (string book in books)
    {
        if (book == "Refactoring")
        {
            break;
        }

        Console.WriteLine(book);
    }
}
static void Q10()
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

    foreach (string book in books)
    {
        if (book == "The Pragmatic Programmer")
        {
            continue;
        }

        Console.WriteLine(book);
    }
}
static void PrintFirstBook()
{
    string[] books =
    {
        "Clean Code",
        "The Pragmatic Programmer",
        "Refactoring"
    };

    if (books.Length == 0)
    {
        return;
    }

    Console.WriteLine(books[0]);
}


