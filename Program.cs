using C__Adv_ASS02;
using System.Collections;

namespace C__Adv_ASS02
{
    static class helper
    {
        public static int CountGreaterThanX(int[] arr, int x)
        {
            int count = 0;
            foreach (var num in arr)
                if (num > x) count++;
            return count;

        }
        public static bool IsPalindrome(int[] arr)
        {
            int i = 0, j = arr.Length - 1;
            while (i < j)
            {
                if (arr[i] != arr[j]) return false;
                i++; j--;
            }
            return true;
        }
        public static void ReverseQueue<T>(Queue<T> queue)
        {
            Stack<T> stack = new Stack<T>();
            while (queue.Count > 0)
                stack.Push(queue.Dequeue());

            while (stack.Count > 0)
                queue.Enqueue(stack.Pop());

        }
     
        public static bool IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();
            Dictionary<char, char> pairs = new Dictionary<char, char>
        {
            { ')' ,'(' },
            { ']', '[' },
            { '}', '{' }
        };

            foreach (char ch in str)
            {
                if (pairs.ContainsValue(ch)) // opening
                    stack.Push(ch);

                else if (pairs.ContainsKey(ch)) // closing
                {
                    if (stack.Count == 0 || stack.Pop() != pairs[ch])
                        return false;
                }
            }

            return stack.Count == 0;


        }

        public static int[] RemoveDublicates(int[] arr)
        {
            HashSet<int> sets = new HashSet<int>(arr);
         
            return arr.Distinct().ToArray();
        }

        public static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = 0; i <= list.Count - 1; i++)
            {
                if ((int)list[i] % 2 != 0)
                    list.RemoveAt(i);
            }
        }

        public static void SearchInStack(Stack<int> stack, int target)
        {
            int count = 0;
            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Target was found and the count = {count}");
                    return;
                }
            }
            Console.WriteLine("target was not found");
        }

        public static int[] ArrayIntersection(int[] arr1, int[] arr2)
        {
            var dict = new Dictionary<int, int>();
            foreach (var num in arr1)
                if (!dict.ContainsKey(num)) dict[num] = 1;
                else dict[num]++;

            List<int> result = new List<int>();

            foreach (var num in arr2)
            {
                if (dict.ContainsKey(num) && dict[num] > 0)
                {
                    result.Add(num);
                    dict[num]--;
                }

            }
            return result.ToArray();
        }

        public static List<int> FindContiguousSublist(List<int> list, int target)
        {
            int start = 0, sum = 0;
            
            for (int i = 0; i < list.Count; i++)
            {
                sum += list[i];
                while (sum > target)
                {
                    sum -= list[start];
                    start++;
                }
                if (sum == target)
                    return list.GetRange(start, i - start + 1);
            }
            return null;

        }


        public static void ReverseFirstK<T>(Queue<T> queue, int k)
        {
            if (k <= 0 || k > queue.Count) return;

            Stack<T> stack = new Stack<T>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
            //int val = queue.Count - k; // remaining elements in the queue


            for (int i = 0; i < queue.Count - k; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            int[] arr1 = { 11, 5, 3 };
            int[] queries = { 1, 5, 13 };

            foreach (int q in queries) {
                Console.WriteLine(helper.CountGreaterThanX(arr1,q);
            }
            #endregion
            #region Q2
            int[] arr2 = { 1, 2, 3, 3, 2, 1 };
            if (helper.IsPalindrome(arr2))
                Console.WriteLine("palindrome");
            else
                Console.WriteLine("not palindrome");


            #endregion
            #region Q2
            // 1 , 2 ,3 ,2,1 => palindrome
            //int[] arr = { 1, 3, 3, 2, 1 };
            //if(Helper.IsPalindrome(arr)) 
            //    Console.WriteLine("palindrome");
            //else 
            //    Console.WriteLine("not palindrome");

            #endregion


            #region Q3
            //Queue<int> q1 = new Queue<int>(new[] { 1,2,3});
            //Helper.ReverseQueue(q1);
            //Console.WriteLine(string.Join(", ", q1));

            #endregion

            #region Q4
            //string s = "[()]{}";
            //Console.WriteLine(helper.IsBalanced(s) ? "Balanced" : "Not Balanced");
            #endregion


            #region Q5
            //int[] arr = { 1, 1, 2, 4, 5, 2, 7, 9, 9 };
            //int []DistincetArray = helper.RemoveDublicates(arr);
            //foreach(int Darr in DistincetArray)
            //    Console.WriteLine(Darr);

            #endregion

            #region Q6
            //ArrayList list = new ArrayList() { 1,2,3,4,5,6,7,8,9};
            //helper.RemoveOddNumbers(list);
            //foreach (int item in list)
            //    Console.WriteLine(item);
            #endregion

            #region Q7
            //Queue GenericQueue = new Queue();

            //GenericQueue.Enqueue(1);
            //GenericQueue.Enqueue("Apple");
            //GenericQueue.Enqueue(5.7);
            //foreach (var item in GenericQueue) Console.WriteLine(item);
            #endregion

            #region Q8
            //Stack<int> stack = new Stack<int>(new[] { 10, 20, 30, 40, 50 });
            //helper.SearchInStack(stack, 50);
            #endregion

            #region Q9
            //int []arr1 = new int[] { 1, 2, 3, 4, 4 };
            //int []arr2 = new int[] { 10, 4, 4 };

            //Console.WriteLine(string.Join(", ",helper.ArrayIntersection(arr1, arr2)));
            #endregion


            #region Q10
            //List<int> sublist = helper.FindContiguousSublist(new List<int> { 1, 2, 3, 7, 5 }, 12);
            //foreach(var item in sublist) Console.WriteLine(item);
            #endregion

            #region Q11
            //Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            //Helper.ReverseFirstK(queue, 3);
            //Console.WriteLine(string.Join(", ", queue));
            #endregion

        }
    }
}
