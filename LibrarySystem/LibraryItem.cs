public abstract class LibraryItem
{
    public enum ItemType
    {
        Novels, Magazine, TextBook
    }
    private int id;
    private string title;
    private ItemType itemType;

    public int Id { get => id; } 
    public string Title { get => title; } 
    public ItemType ItType { get => itemType; } 
    public LibraryItem(int id, string title, ItemType itemType)
    {
        this.id = id;
        this.title = title;
        this.itemType = itemType;
    }

    public abstract string GetDetails();


}