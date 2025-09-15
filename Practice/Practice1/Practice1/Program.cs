using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice1
{

    public class Books
    {
        string BookName;
        string Authorname;

        public Books(string BookName,string Authorname)
        {
            this.BookName = BookName;
            this.Authorname = Authorname;
        }

        public void display()
        {
            Console.WriteLine($"The BookName is {BookName} and The Author name is {Authorname}");
        }
    }

    public class BookShelf
    {
        private Books[] bookArray = new Books[5];

        public object this[int index]
        {
            get
            {
                if (index >= 0 && index < bookArray.Length)
                    return bookArray[index];
                else
                    throw new IndexOutOfRangeException("Invalid index");
            }
            set
            {
                if (index >= 0 && index < bookArray.Length)
                    bookArray[index] = (Books)value;
                else
                    throw new IndexOutOfRangeException("Invalid index");
            }
        }

        public void DisplayBooks()
        {
           for(int i = 0; i < bookArray.Length; i++)
            {
                if (bookArray[i] != null)
                {
                    bookArray[i].display();
                }
                else
                    Console.WriteLine($"Slot {i + 1}: Empty");
            }   
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            BookShelf shelf = new BookShelf();

            shelf[0] = new Books("The Alchemist", "Paulo Coelho");
            shelf[1] = new Books("Clean Code", "Robert C. Martin");
            shelf[2] = new Books("1984", "George Orwell");
            shelf[3] = new Books("To Kill a Mockingbird", "Harper Lee");
            shelf[4] = new Books("The Pragmatic Programmer", "Andrew Hunt");

            shelf.DisplayBooks();

            Console.ReadLine();
        }
    }
}


/*
 using System;
using System.IO;

class Program2
{
    static void WriteStringArrayToBinary()
    {
        Console.Write("Enter the number of strings you want to write: ");
        int count = int.Parse(Console.ReadLine());

        string[] messages = new string[count];
        for (int i = 0; i < count; i++)
        {
            Console.Write($"Enter string {i + 1}: ");
            messages[i] = Console.ReadLine();
        }

        using (BinaryWriter writer = new BinaryWriter(File.Open("C:\\Users\\saisatyam\\Desktop\\Csharp\\StringArrayFile.bin", FileMode.Create)))
        {
            writer.Write(messages.Length); // Write the number of strings
            foreach (string message in messages)
            {
                writer.Write(message);
            }
        }
    }

    static void ReadStringArrayFromBinary()
    {
        using (BinaryReader reader = new BinaryReader(File.Open("C:\\Users\\saisatyam\\Desktop\\Csharp\\StringArrayFile.bin", FileMode.Open)))
        {
            int count = reader.ReadInt32(); // Read the number of strings
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("String " + (i + 1) + ": " + reader.ReadString());
            }
        }
    }

    static void Main()
    {
        WriteStringArrayToBinary();
        ReadStringArrayFromBinary();
    }
}



using System;
using System.IO;

class Program3
{
    static void Main()
    {
        string filePath = "C:\\Users\\saisatyam\\Desktop\\Csharp\\SampleTextFile.txt";

        try
        {
            int lineCount = File.ReadAllLines(filePath).Length;
            Console.WriteLine("Number of lines in the file: " + lineCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error reading the file: " + ex.Message);
        }
    }
}

 */