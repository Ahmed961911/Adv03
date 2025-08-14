
namespace ConsoleApp1
{
    
    internal class Program
    {
        #region Question_1 Function
        public static void ReversedQueue<T>(Queue<T> queue)
        {
            Stack<T> stack = new Stack<T>();
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }
        #endregion

        #region Question_2 Function
        static bool IsBalanced (string P)
        {
            Stack<char> chars = new Stack<char>();
            foreach (var ch in P)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    chars.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (chars.Count == 0)
                        return false;

                    char top = chars.Pop();

                    if ((ch == ')' && top != '(') ||
                    (ch == '}' && top != '{') ||
                    (ch == ']' && top != '['))
                    {
                        return false;
                    }
                }
                
            }
            return chars.Count == 0;
        }
        

        #endregion

        static void Main(string[] args)
        {
            #region Question_1
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("Ahmed");
            queue.Enqueue("Amr");
            queue.Enqueue("Omar");
            queue.Enqueue("Aly");

            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("--------------After Reversing------------");

            ReversedQueue<string>(queue);

            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Question_2

            string s = "[()]{}";
            if (IsBalanced(s))
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");

            string m = "([)]{}";
            if (IsBalanced(m))
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");
            #endregion
        }
    }
}
