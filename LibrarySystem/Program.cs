
public class Program
{
    public static void Main()
    {
        LibraryManager library = new LibraryManager();

        library.AddItem(new Novel(1, "Harry Potter", "J.K. Rowling"));
        library.AddItem(new Magazine(2, "Window of South", 68));
        library.AddItem(new TextBook(3, "Software Quality and Testing", "Sharlock"));

        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        library.RegisterMember(alice);
        library.RegisterMember(bob);

        library.ShowCatalog();

        for (int id = 1; id <= 3; id++)
        {
            LibraryItem item = library.FindItemById(id);
            alice.BorrowItem(item);
        }

        LibraryItem item4 = new Novel(4, "Twenty Thousand Leagues Under the Sea", "Jules Verne");
        alice.BorrowItem(item4);
    }
}