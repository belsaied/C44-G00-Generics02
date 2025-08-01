using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace C44_G00_Generics02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CountNumbersGreaterThanX();
            Console.WriteLine(new string('-',50));
            CheckArrayPalindrome();
            Console.WriteLine(new string('-', 50));
            ReverseQueueUsingStack();
            Console.WriteLine(new string('-', 50));
            CheckBalancedParentheses();
            Console.WriteLine(new string('-', 50));
            RemoveDuplicateElements();
            Console.WriteLine(new string('-', 50));
            RemoveOddNumbersFromArrayList();
            Console.WriteLine(new string('-', 50));
            CreateQueueWithDifferentDataTypes();
            Console.WriteLine(new string('-', 50));
            SearchTargetInStack();
            Console.WriteLine(new string('-', 50));
            FindArrayIntersection();
            Console.WriteLine(new string('-', 50));
            FindContiguousSubarrayWithTargetSum();
            Console.WriteLine(new string('-', 50));
            ReverseFirstKElementsInQueue();

            Console.WriteLine(Environment.NewLine);
        }

        #region 1 .Numbers Greater than X 
        static void CountNumbersGreaterThanX()
        {
            Console.WriteLine("Count numbers greater than X");

            int arraySize = 0, numQueries = 0;

            //  Get valid array size and query count
            while (true)
            {
                Console.Write("Enter array size and number of queries (ex -> 3 3): ");
                string[] input = Console.ReadLine().Split();

                if (input.Length != 2 ||
                    !int.TryParse(input[0], out arraySize) ||
                    !int.TryParse(input[1], out numQueries) ||
                    arraySize <= 0 || numQueries <= 0)
                {
                    Console.WriteLine("Invalid input. Please enter two positive integers separated by space.");
                    continue;
                }
                break;
            }

            //  Get array elements with validation
            int[] arr = new int[arraySize];
            while (true)
            {
                Console.Write("Enter array elements (space-separated): ");
                string[] arrayInput = Console.ReadLine().Split();

                if (arrayInput.Length != arraySize)
                {
                    Console.WriteLine($"You must enter exactly {arraySize} elements.");
                    continue;
                }

                bool valid = true;
                for (int i = 0; i < arraySize; i++)
                {
                    if (!int.TryParse(arrayInput[i], out arr[i]))
                    {
                        Console.WriteLine("Invalid input. All elements must be integers.");
                        valid = false;
                        break;
                    }
                }

                if (valid) break;
            }

            //  Process each query
            for (int i = 0; i < numQueries; i++)
            {
                int query;
                while (true)
                {
                    Console.Write($"Enter query {i + 1} (integer): ");
                    string queryInput = Console.ReadLine();

                    if (int.TryParse(queryInput, out query))
                        break;

                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }

                int count = 0;
                foreach (int num in arr)
                {
                    if (num > query) count++;
                }

                Console.WriteLine($"Numbers greater than {query}: {count}");
            }

            
        }
        #endregion

        #region 2. Check if the array isPalindrome.
        static void CheckArrayPalindrome()
        {
            Console.WriteLine("Check palindrome of an array");

            int[] arr;

            while (true)
            {
                Console.Write("Enter array elements (space-separated integers): ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                    continue;
                }

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                arr = new int[parts.Length];

                bool valid = true;
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!int.TryParse(parts[i], out arr[i]))
                    {
                        Console.WriteLine($"Invalid number: '{parts[i]}'. Please enter only integers.");
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    if (arr.Length < 2)
                    {
                        Console.WriteLine("Please enter at least two numbers.");
                        continue;
                    }
                    break;
                }
            }

            bool isPalindrome = true;
            for (int i = 0; i < arr.Length / 2; i++)
            {
                if (arr[i] != arr[arr.Length - 1 - i])
                {
                    isPalindrome = false;
                    break;
                }
            }

            Console.WriteLine(isPalindrome ? "YES" : "NO");
            Console.WriteLine();
        }
        #endregion

        #region 3.reverse queue using Stack
        //A queue is FIFO
        // A stack is LIFO
        //So pushing queue elements into a stack and then popping them reverses the order.
        static void ReverseQueueUsingStack()
        {
            Console.WriteLine(" Reverse queue using stack");

            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            Console.Write("Original: ");
            PrintQueue(CloneQueue(queue));

            ReverseQueue(queue);

            Console.Write("Reversed: ");
            PrintQueue(queue);
            Console.WriteLine();
        }

        static void ReverseQueue(Queue queue)
        {
            Stack stack = new Stack();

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

        #region 4.Check Balanced Parantheses.
        static void CheckBalancedParentheses()
        {
            Console.WriteLine("Check balanced parentheses");

            string input;
            while (true)
            {
                Console.Write("Enter brackets to check if they are balanced (only (), {}, [] allowed): ");
                input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                    continue;
                }

                if (!ContainsOnlyBrackets(input))
                {
                    Console.WriteLine("Invalid input. Only the characters (, ), [, ], {, } are allowed.");
                    continue;
                }

                break;
            }

            bool isBalanced = IsBalancedWithStack(input);
            Console.WriteLine(isBalanced ? "Balanced " : "Not Balanced ");
            Console.WriteLine();
        }

        static bool ContainsOnlyBrackets(string input)
        {
            foreach (char c in input)
            {
                if (c != '(' && c != ')' && c != '[' && c != ']' && c != '{' && c != '}')
                {
                    return false;
                }
            }
            return true;
        }

        static bool IsBalancedWithStack(string s)
        {
            Stack stack = new Stack();

            foreach (char c in s)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;

                    char top = (char)stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
        #endregion


        #region 5.remove  array duplicates.
        static void RemoveDuplicateElements()
        {
            Console.WriteLine(" Remove duplicates");

            int[] arr = { 1, 2, 2, 3, 4, 4, 5 };
            int[] unique = GetArrayWithoutDuplicates(arr);

            Console.Write("Result: ");
            foreach (int num in unique)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\n");
        }
        // Takes an array of integers arr(which may contain duplicates).
        //Creates a new ArrayList called temp to hold only unique values.
        //For each number in arr, it checks if that number is already in temp:
        //If yes → skip it.
        //If no → add it to temp.
        static int[] GetArrayWithoutDuplicates(int[] arr)
        {
            ArrayList temp = new ArrayList();

            foreach (int num in arr)
            {
                bool found = false;
                foreach (int existing in temp)
                {
                    if ((int)existing == num)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    temp.Add(num);
                }
            }

            int[] result = new int[temp.Count];
            for (int i = 0; i < temp.Count; i++)
            {
                result[i] = (int)temp[i];
            }

            return result;
        }
        #endregion

        #region 6 . remove odd numbers from arraylist
        static void RemoveOddNumbersFromArrayList()
        {
            Console.WriteLine(" Remove odd numbers");

            ArrayList list = new ArrayList { 1, 2, 3, 4, 5, 6, 7, 8 };

            Console.Write("Original: ");
            foreach (int num in list) Console.Write(num + " ");
            Console.WriteLine();

            RemoveAllOddNumbers(list);

            Console.Write("After removing odds: ");
            foreach (int num in list) Console.Write(num + " ");
            Console.WriteLine("\n");
        }

        static void RemoveAllOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if ((int)list[i] % 2 == 1)
                {
                    list.RemoveAt(i);
                }
            }
        }
        #endregion


        #region 7. queue with differnt DTypes.
        static void CreateQueueWithDifferentDataTypes()
        {
            Console.WriteLine(" Queue with different data types");

            Queue queue = new Queue();

            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);

            Console.WriteLine("Queue contents:");
            foreach (object item in queue)
            {
                Console.WriteLine($"Type: {item.GetType().Name}, Value: {item}");
            }
            Console.WriteLine();
        }
        #endregion

        #region 8 . Search the target in the stack.

        static void SearchTargetInStack()
        {
            Console.WriteLine("Search in stack");

            Stack stack = new Stack();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Push(50);

            Console.WriteLine("Current Stack: [50, 40, 30, 20, 10] (Top to Bottom)");

            int target;

            while (true)
            {
                Console.Write("Enter target to search: ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                    continue;
                }

                if (!int.TryParse(input, out target))
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                    continue;
                }

                break;
            }

            FindTargetInStack(stack, target);
            Console.WriteLine();
        }

        static void FindTargetInStack(Stack stack, int target)
        {
            Stack temp = new Stack();
            int count = 0;
            bool found = false;

            while (stack.Count > 0)
            {
                int current = (int)stack.Pop();
                temp.Push(current);
                count++;

                if (current == target)
                {
                    found = true;
                    break;
                }
            }

            // Restore the original stack
            while (temp.Count > 0)
            {
                stack.Push(temp.Pop());
            }

            if (found)
            {
                Console.WriteLine($" Target {target} was found after checking {count} element(s).");
            }
            else
            {
                Console.WriteLine($" Target {target} was not found in the stack.");
            }
        }
        #endregion


        #region Q_9 : 2 arrays intersection 
        static void FindArrayIntersection()
        {
            Console.WriteLine(" Array intersection");

            int[] arr1 = { 1, 2, 3, 4, 4 };
            int[] arr2 = { 10, 4, 4 };

            int[] intersection = GetIntersectionOfTwoArrays(arr1, arr2);

            Console.Write("Intersection: [");
            for (int i = 0; i < intersection.Length; i++)
            {
                Console.Write(intersection[i]);
                if (i < intersection.Length - 1) Console.Write(",");
            }
            Console.WriteLine("]\n");
        }

        static int[] GetIntersectionOfTwoArrays(int[] arr1, int[] arr2)
        {
            ArrayList result = new ArrayList();

            // For each element in arr1
            foreach (int num1 in arr1)
            {
                // Count how many times it appears in arr1
                int count1 = 0;
                foreach (int x in arr1)
                {
                    if (x == num1) count1++;
                }

                // Count how many times it appears in arr2
                int count2 = 0;
                foreach (int x in arr2)
                {
                    if (x == num1) count2++;
                }

                // If it exists in both arrays
                if (count2 > 0)
                {
                    // Count how many times we already added this number to result
                    int alreadyAdded = 0;
                    foreach (int x in result)
                    {
                        if ((int)x == num1) alreadyAdded++;
                    }

                    // Add it if we haven't reached the minimum count yet
                    int minCount = count1 < count2 ? count1 : count2;
                    if (alreadyAdded < minCount)
                    {
                        result.Add(num1);
                    }
                }
            }

            int[] finalResult = new int[result.Count];
            for (int i = 0; i < result.Count; i++)
            {
                finalResult[i] = (int)result[i];
            }

            return finalResult;
        }
        #endregion

        #region Q_10 : find subarray with a target sum.
        static void FindContiguousSubarrayWithTargetSum()
        {
            Console.WriteLine(" Contiguous subarray with target sum");

            int[] arr = { 1, 2, 3, 7, 5 };
            int target = 12;

            int[] result = GetSubarrayWithTargetSum(arr, target);

            if (result.Length > 0)
            {
                Console.Write("Result: [");
                for (int i = 0; i < result.Length; i++)
                {
                    Console.Write(result[i]);
                    if (i < result.Length - 1) Console.Write(", ");
                }
                Console.WriteLine("]");
            }
            else
            {
                Console.WriteLine("No subarray found");
            }
            Console.WriteLine();
        }

        static int[] GetSubarrayWithTargetSum(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                int sum = 0;
                for (int j = i; j < arr.Length; j++)
                {
                    sum += arr[j];
                    if (sum == target)
                    {
                        int[] result = new int[j - i + 1];
                        for (int k = 0; k < result.Length; k++)
                        {
                            result[k] = arr[i + k];
                        }
                        return result;
                    }
                }
            }
            return new int[0];
        }
        #endregion

        #region Q11. Reverse first k elements in the queue
        static void ReverseFirstKElementsInQueue()
        {
            Console.WriteLine(" Reverse first K elements of queue");

            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);
            queue.Enqueue(5);

            int k;
            while (true)
            {
                Console.Write($"Enter value of K (1 to {queue.Count}): ");
                if (int.TryParse(Console.ReadLine(), out k) && k >= 1 && k <= queue.Count)
                {
                    break;
                }
                Console.WriteLine($"Invalid input. Please enter an integer between 1 and {queue.Count}.");
            }

            Console.Write("Original: ");
            PrintQueue(CloneQueue(queue));  // the implemenation of print queue is in the region 3 (reverse queue using stack)

            ReverseFirstKElements(queue, k);

            Console.Write("After reversing first " + k + ": ");
            PrintQueue(queue);
            Console.WriteLine();
        }

        static void ReverseFirstKElements(Queue queue, int k)
        {
            Stack stack = new Stack();

            // Push first k elements to stack
            for (int i = 0; i < k && queue.Count > 0; i++)
            {
                stack.Push(queue.Dequeue());
            }

            // Pop from stack and enqueue (this reverses them)
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            // Move remaining elements to back
            int remaining = queue.Count - k;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }
        #endregion


        #region Helper methods to print & clone the queue (used in region 3 , 11)
        // Hepler method to print the queue.
        static void PrintQueue(Queue queue)
        {
            Console.Write("[");
            object[] arr = new object[queue.Count];
            queue.CopyTo(arr, 0);

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1) Console.Write(", ");
            }
            Console.WriteLine("]");
        }

        // Helper method to clone a queue
        static Queue CloneQueue(Queue original)
        {
            Queue clone = new Queue();
            object[] arr = new object[original.Count];
            original.CopyTo(arr, 0);

            foreach (object item in arr)
            {
                clone.Enqueue(item);
            }

            return clone;
        } 
        #endregion
    }
}
