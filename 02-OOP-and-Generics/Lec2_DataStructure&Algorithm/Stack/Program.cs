using System.Collections;
using System.Collections.Generic;
namespace Stack
{
    internal class Program
    {
        static void Main(string[] args)
        { // Intialization
            //string[] myNames = new string[] { "Ahmed", "Mostafa", "Nader" };
            //Stack<string> names = new Stack<string>(myNames);
            ////Convert a stack DS to Array
            // var myNewArr=names.ToArray();
            //foreach (var namde in myNewArr) 
            //{
            //    Console.WriteLine(namde);
            //}
            //// Adding items
            //names.Push("Sameh");
            //names.Push("Sara");
            //foreach (var namme in names)
            //{
            //    Console.WriteLine(namme);
            //}
            //// access top element 1-peek, 2-pop
            //string name = names.Peek(); //without deleting it
            //string name2 = names.Pop(); //remove it from stack
            //// remove item
            //names.Pop();
            //// search for item
            //foreach (var namme in names)
            //{
            //    if (namme =="Mostafa")
            //        Console.WriteLine("Founded");
            //}
            //for (int i = 0; i < names.Count; i++)
            //{
            //    if(names.Pop()=="sara")
            //        Console.WriteLine("Founded");
            //}
            //while (names.Count>0)
            //{
            //    string Name = names.Pop();
            //    if (name == "sameh")
            //        Console.WriteLine("Founded");
            //}
            //bool isHas =names.Contains("Sameh");
            //// clear list
            //names.Clear();

           
            #region stack 
            // // Intialization
            // string[] stackitems = new string[3] { "ahmed","Mohamed","Ali"};
            // Stack<string> myStack = new Stack<string>(stackitems);

            // // Adding items
            // myStack.Push("Mostafa");

            // // access top element
            //string name= myStack.Peek(); //operate with it without deleting from stack
            // name += "Mahmoud";
            // myStack.Push(name);
            // myStack.Pop();
            // Console.WriteLine(myStack.Peek());

            // // remove item
            // myStack.Pop();

            // // search for item
            // //way1 loop
            // foreach (string s in myStack)
            // {
            //    if(s=="Mostafa")
            //     {
            //         Console.WriteLine("Founded");
            //     }

            //     Console.WriteLine($" {s}");
            // }
            // //way2 Contains fun
            // myStack.Contains("Mostafa"); //return true if it founded ,false or not

            // // clear list
            // myStack.Clear();

            
            #endregion

            List<string>notes = new List<string>();
            Stack<string> undo = new Stack<string>();
            while (true)
            {
                Console.WriteLine(@"""1-Add Text
 2-Remove Text
 3-Undo
 4-Show All
 5- Exit""");
                int nChoice=0;
                bool isvalid = int.TryParse(Console.ReadLine(), out nChoice);

                switch (nChoice)
                {
                    case 1:
                        Add();
                        break;
                    case 2:
                        Remove(); 
                        break;
                    case 3:
                        Undo();
                        break;
                    case 4:
                        Show();
                        break;
                    case 5:
                        return;

                }
    
            }

            void Add()
            {
                Console.WriteLine("Please, Add an item");
                notes.Add(Console.ReadLine());
                Show();
            }
            void Remove()
            {
                if(notes.Count==0)
                {
                    Console.WriteLine("Nothing to remove");
                    return;
                }
                string word = notes[notes.Count-1];
                undo.Push(word);
                notes.Remove(word);
                Show();
            }

            void Undo()
            {
                if (notes.Count == 0)
                {
                    Console.WriteLine("Nothing to undo");
                    return;
                }
                string word =undo.Pop();
                notes.Add(word);
                Show();
            }
            void Show()
            {
                foreach (var item in notes)
                {
                    Console.WriteLine(item);
                }
            }

        }
    }
}
