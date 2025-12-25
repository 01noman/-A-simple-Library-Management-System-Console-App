using System;

namespace LibraryManagementSystem
{
    class LIbraryItem
    {
        public string Title {get; set;}
        public int ItemID {get; set;}
        public bool IsAvailable {get; set;}

        public LIbraryItem (string title, int itemID, bool isAvailable)
        {
            Title = title;
            ItemID = itemID;
            IsAvailable = isAvailable;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {ItemID}");
            Console.WriteLine($"Tite: {Title}");
            Console.WriteLine($"Isavailable: {IsAvailable}");
        }
    }


    class Book : LIbraryItem
    {
        public string Author {get; set;}

        public Book(string title, int itemID, bool isAvailable, string author) : base(title, itemID, isAvailable)
        {
            Author = author;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine("----------------------");
        }
    }

    class Magazine : LIbraryItem
    {
        public int IssueNumber {get; set;}

        public Magazine(string title, int itemID, bool isAvailable, int issueNumber) : base(title, itemID, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"IssueNumber: {IssueNumber}");
            Console.WriteLine("----------------------");
        }
    }

    class PRogram
    {
        public static void Main(string[] args)
        {
           Book book1 = new Book("C programming",101,true,"Abdullah Noman");
           Book book2 = new Book("C# programmin",102,true,"Abdullah Noman");

           Magazine magazine1 = new Magazine("KIshor Alo", 101, true, 40);

           Console.WriteLine("The Information of All Library Items");
           Console.WriteLine("--------------------------------------");


           book1.DisplayInfo();
           book2.DisplayInfo();
           magazine1.DisplayInfo();

           Console.WriteLine("Borrowing Item: book 1..");
           book1.IsAvailable = false;

           book1.DisplayInfo();
           Console.ReadLine();
        }
    }
}