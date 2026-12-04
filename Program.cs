// Libraries
using System.Text.Json;

// User Input

// Special for Branch4

Console.WriteLine("Enter the file path to read from (default is 'storage.json'):");
string filePath = Console.ReadLine();
if (string.IsNullOrEmpty(filePath))
{
    filePath = "storage.json";
}

// Function Call
letsPlay(filePath);

// Main Program Application

static void getMenu()
{
    Console.WriteLine("Menu:");
    Console.WriteLine("Type '0' to see the list of commands.");
    Console.WriteLine("1. Add Item");
    Console.WriteLine("2. Remove Item");
    Console.WriteLine("3. Show Items");
    Console.WriteLine("4. Mark Item as Done");
    Console.WriteLine("5. Save and Exit");
    Console.WriteLine("6. Exit");
}

static void letsPlay(string filePath = "storage.json" , string jsonString = "")
{
    readFromFile(filePath, out jsonString, out todoList items);
    Console.WriteLine("Welcome to the To-Do List Application!");
    Console.WriteLine("Type '0' to see the list of commands.");
    while (true)
    {
        Console.WriteLine("Enter a command:");
        string command = Console.ReadLine();
        switch (command.ToLower())
        {
            case "0":
                getMenu();
                break;
            case "1":
                Console.WriteLine("Enter the item name:");
                string itemName = Console.ReadLine();
                Console.WriteLine("Enter the priority (1-5):");
                int.TryParse(Console.ReadLine(), out int parsedPriority);
                while (parsedPriority < 1 || parsedPriority > 5)
                {
                    Console.WriteLine("Invalid priority. Please enter a number between 1 and 5:");
                    int.TryParse(Console.ReadLine(), out  parsedPriority); ;
                }
                todoItem newItem = new todoItem(itemName, parsedPriority);
                items.addItem(newItem);
                Console.WriteLine("Item added successfully.");
                break;
            case "2":
                Console.WriteLine("Enter the item number to remove:");
                int.TryParse(Console.ReadLine(), out int itemNumberToRemove);
                items.removeItem(itemNumberToRemove);
                Console.WriteLine("Item removed successfully.");
                break;
            case "3":
                items.showItems();
                break;
            case "4":
                Console.WriteLine("Enter the item number to mark as done:");
                int.TryParse(Console.ReadLine(), out int parsedItemNumber) ;
                todoItem itemToMarkDone = items.getItem(parsedItemNumber);
                if (itemToMarkDone != null)
                {
                    itemToMarkDone.markAsDone();
                    Console.WriteLine("Item marked as done.");
                }
                else
                {
                    Console.WriteLine("Item not found.");
                }
                break;
            case "5":
                // Saving the items to storage.json
                string json = JsonSerializer.Serialize(
                    new { items = items.getItems().Select(x => new
                    {
                        
                        itemName = x.getItemName(),
                        priority = x.getPriority(),
                        isdone = x.getIsDone()
                    }) },
                    new JsonSerializerOptions { WriteIndented = true }
                );

                File.WriteAllText(filePath, json);

                Console.WriteLine("Items saved to storage.json.");
                return;
            case "6":
                return;
            default:
                Console.WriteLine("Invalid command. Type '0' to see the list of commands.");
                break;
        }
    }
}

// File Reader

static void readFromFile(string filePath , out string jsonString , out todoList items)
{
    jsonString = "";
    items = new todoList();
    try
    {
        jsonString = File.ReadAllText(filePath);

        using (JsonDocument document = JsonDocument.Parse(jsonString))
    {
        JsonElement root = document.RootElement.GetProperty("items");

        foreach (JsonElement element in root.EnumerateArray())
        {
            string itemName = element.GetProperty("itemName").GetString();

            int priority = element.GetProperty("priority").GetInt32();

            bool isdone = element.GetProperty("isdone").GetBoolean();

            todoItem item = new todoItem(itemName, priority);
            if (isdone)
            {
                item.markAsDone();
            }
            items.addItem(item);
        }
    }
        
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("storage.json file not found. Starting with an empty list.");
        items = new todoList();
    }
    catch (JsonException)
    {
        Console.WriteLine("Error deserializing storage.json. Starting with an empty list.");
        items = new todoList();
    }
}



/*
      todoList class 
*/

public class todoList
{
    private List<todoItem> items { set ; get ;}

    
    public todoList()
    {
        this.items = new List<todoItem>();
    }

    public todoList(List<todoItem> items)
    {
        this.items = items;
    }
    
    
    public void addItem(todoItem item)
    {
        this.items.Add(item);
    }

    public void removeItem(int itemNumber)
    {
        if (itemNumber < 1 || itemNumber > this.items.Count)
        {
            Console.WriteLine("Invalid item number.");
            return;
        }
        this.items.RemoveAt(itemNumber - 1);
    }

    public todoItem getItem(int itemNumber)
    {
        if (itemNumber < 1 || itemNumber > this.items.Count)
        {
            return null;
        }
        return this.items[itemNumber - 1];
    }

    public void showItems()
    {
        foreach (todoItem item in this.items)
        {
            item.showItem();
            Console.WriteLine();
        }
        Console.WriteLine("-----------------------------------------------------------------------------------");
    }

    public List<todoItem> getItems()
    {
        return this.items;
    }
}


/*
      todoItem class 
*/

public class todoItem
{
    private String itemName {set ; get ;}
    private int priority {set ; get ;}
    private bool isdone {set ; get ;}

    public todoItem(String itemName , int priority = 1 )
    {
        this.itemName = itemName;
        this.priority = priority;
        this.isdone = false;
    }

    public String getItemName()
    {
        return this.itemName;
    }

    public void setItemName(String itemName)
    {
        this.itemName = itemName;
    }

    public int getPriority()
    {
        return this.priority;
    }

    public void setPriority(int priority)
    {
        this.priority = priority;
    }

    public bool getIsDone()
    {
        return this.isdone;
    }


    public void showItem()
    {
        Console.WriteLine("Item Name: " + this.itemName);
        Console.WriteLine("Priority: " + this.priority);
        Console.WriteLine("Is Done: " + this.isdone);
    }

    public void markAsDone()
    {
        this.isdone = true;
    }
    
}