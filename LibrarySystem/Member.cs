public class Member
{
    private string name;

    public string Name { get => name; }

    private List<LibraryItem> borrowedItems;
    public Member(string name)
    {
        this.name = name;
        borrowedItems = new List<LibraryItem>();
    }

    public void BorrowItem(LibraryItem item)
    {
        if (borrowedItems.Count >= 3)
        {
            Console.WriteLine("You cannot borrow more than 3 items.");
        }
        else
        {
            borrowedItems.Add(item);
            Console.WriteLine($"{item.Title} has been added to {Name}'s list of borrowed books.") ;
        }
    }

    public void RetrunItems(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            Console.WriteLine($"{item.Title} has been successfully returned.");
        }
        else
        {
            Console.WriteLine($"{item.Title} was not in the list of borrowed items.");
        }
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return borrowedItems;
    }
}