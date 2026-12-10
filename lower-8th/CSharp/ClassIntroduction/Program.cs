// Run it first. Then answer the questions in the comments before you change anything.

Stack a = new Stack(3);
Stack b = new Stack(5);

a.Push(10);
a.Push(20);
b.Push(99);

Console.WriteLine(a.Pop());
// 1. What gets printed? Why not 99?
// 99 is pushed to b not a

Console.WriteLine(a.Count());
Console.WriteLine(b.Count());
// 2. a and b run the same code. Why do they give different answers?
// they don't. a.Pop() removed 20 from a, so a contains only 10 and b contains only 99, so both are length 1
a.Push(1);
a.Push(2);
a.Push(3);
// 3. a was made with new Stack(3). What happens here, and which line of the class decides that?
// after pushing 1 and 2, there is no more space in the stack for the push of 3. so it returns stack full (line 47)

Stack c = b;
c.Push(42);
Console.WriteLine(b.Count());
// 4. Predict first. Have you seen this behaviour before? (Think lists.cs.)
// answer is 2. c = b is not a deep copy; it just makes both c and b as references to a single stack, so pushing to c edits the original stack b

// a.top = 0;
// 5. Uncomment the line above. What does the error say? Why might the class want to stop you doing this?
// ''Stack.top' is inaccessible due to its protection level'. The class doesn't want you to be able to edit top as it stores the current top of the stack; if you could edit this you could add more items than allowed which would break the stack
// ------------------------------------------------------------------

Stack s = new Stack(3);

Check(s.IsEmpty(), "new stack is empty");
s.Push(5);
s.Push(8);

Check(s.Peek() == 8, "Peek sees the top");
Check(s.Count() == 2, "Peek doesn't remove");
Check(!s.IsEmpty(), "not empty after Push");

Queue q = new Queue(3);
Check(q.IsEmpty(), "new queue is empty");
q.Enqueue(1);
q.Enqueue(2);
q.Enqueue(3);
Check(q.IsFull(), "full after 3");
Check(q.Dequeue() == 1, "first in, first out");
Check(q.Dequeue() == 2, "then 2");
q.Enqueue(4);
q.Enqueue(5);
Check(q.Count() == 3, "two dequeued, two more enqueued");
Check(q.Dequeue() == 3, "3 is still at the front");
Check(q.Dequeue() == 4, "then 4");
Check(q.Dequeue() == 5, "then 5");
Check(q.IsEmpty(), "empty again");

static void Check(bool ok, string name)
{
    Console.WriteLine($"{(ok ? "[PASS]" : "[FAIL]")} {name}");
}

class Stack
{
    private int[] items;
    private int top;

    public Stack(int size = Int16.MaxValue)
    {
        items = new int[size];
        top = -1;
    }

    public void Push(int item)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Stack full");
            return;
        }
        top++;
        items[top] = item;
    }

    public int Pop()
    {
        if (top != -1)
        {
            int item = items[top];
            top--;
            return item;
        }

        throw new Exception("cannot pop from an empty stack!");
    }

    public int Peek()
    {
        if (top >= 0) return items[top];
        Console.WriteLine("Cannot peak an empty list!");
        return 0;
    }
    
    public int Count()
    {
        return top + 1;
    }

    public bool IsEmpty()
    {
        return top == -1;
    }
}

class Queue
{
    private int[] items;
    private int top;
    
    public Queue (int size = Int16.MaxValue)
    {
        items = new int[size];
        top = -1;
    }
    
    public void Enqueue(int item)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Queue full");
            return;
        }
        top++;
        items[top] = item;
    }

    public int Dequeue()
    {
        if (top != -1)
        {
            int item = items[0];
            top--;
            for (int i = 0; i <= top; i++)
            {
                items[i] = items[i + 1];
            }
            return item;
        }
        
        throw new Exception("cannot pop from an empty queue!");
    }
    
    public int Peek()
    {
        return items[0];
    }
    
    public int Count()
    {
        return top + 1;
    }

    public bool IsEmpty()
    {
        return top == -1;
    }

    public bool IsFull()
    {
        return (top == items.Length - 1);
    }
}

// 7. Define the following terms:
//
//     · class
// a blueprint for creating objects that all have the same member functions
//     · object
// an instance of a class
//     · instance
// a single thing created from a class
//     · instantiation
// creating an instance
//     · new
// creating a new instance
//     · constructor
// the method that initialises parameters of a class from its instantiation
//     · attribute (also called a field)
// a 'variable' inside the class that stores some data
//     · method
// the functions belonging to a class
//     · state
// 
//     · behaviour
//
//     · access modifier
//
//     · public
// a method/attribute that can be accessed by whatever calls the function
//     · private
// a method/attribute that can only be called within the class itself by other methods
//     · encapsulation
// hiding the internals of an object and only exposing the parts that should be changed
//     · information hiding
// same as encapsulation?
//     · reference type
//
//     · overloading