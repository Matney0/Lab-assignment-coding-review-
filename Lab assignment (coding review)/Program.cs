using System;

namespace Lab_assignment__coding_review_
{
    internal class Program
    {
        public class BubbleSort
        {
            public static void Sort(int[] arr)
            {

                int n = arr.Length;
                //Int i is the number of loop iterations
                //Number of loops starts at 0, as long as it's less than the array length it will continue 
                for (int i = 0; i < n; i++)
                {
                    //Int j is the current number being compared, as long as it doesnt surpass the array length it'll continue
                    //Have to take away 1 from n because j+1 is being compared to j
                    for (int j = 0; j < n - 1; j++)
                    {
                        //Comparing ajecent numbers
                        //arr[j] is the original number, arr[j +1] is the ajecent number to it 
                        if (arr[j] > arr[j + 1])
                        {
                            //Swaps the placement if the orginal number is greater than the ajecent number 
                            int tempPlace = arr[j];
                            //Changes their postions 
                            arr[j] = arr[j + 1];
                            arr[j + 1] = tempPlace;
                        }
                    }
                }
            }
            public static void SortMulti(int[,] arr)
            {
                //Gotta redifined the length of the multi dimensional array for rows and columns
                int rows = arr.GetLength(0);
                int cols = arr.GetLength(1);
                //As long as the iterations is lesser than the rows it will continue to loop
                for (int i= 0; i < rows; i++)
                {
                    for(int pass = 0; pass < cols - 1; pass++)
                    for (int j = 0; j < cols - 1 - pass; j++)
                    {
                        if (arr[i, j] > arr[i, j + 1])
                        {
                            int tempPlace = arr[i, j];
                            arr[i, j] = arr[i, j + 1];
                            arr[i, j + 1] = tempPlace;
                        }
                    }
                }
            }


            public static void Main(string[] args)
            {
                //Array
                int[] numberArray = { 12, 7, 4, 27, 1, 13, 19, 6, 30, 9, 8 };

                //Multi dimensional array
                int[,] multiArray = { { 54, 3, 21, 50, 57, 7, 73, 24, 85, 79 },
                { 33, 11, 19, 33, 51, 72, 80, 6, 78, 25},
                {1, 65, 4, 86, 71, 52, 16, 77, 29, 13},
                {23, 44,90, 70, 28, 17, 53, 64, 62, 83},
                {55, 98, 22, 89, 34, 75, 56, 58, 27, 35},
                { 87, 88, 8, 61, 74, 14, 66, 20, 59, 81},
                {18, 76, 2, 5, 26, 84, 15, 82, 9, 60} };

                //Text message for the user
                Console.WriteLine("Welcome to the number sorter! Numbers will be counted by ascensding order.");
                Console.WriteLine("Here's the starting number array");
                foreach (int num in numberArray)
                {
                    Console.WriteLine(num + " ");
                }
                //Sorts the numbers after being displayed in their original order
                Sort(numberArray);

                Console.WriteLine("Heres the number array sorted");
                foreach (int num in numberArray)
                {
                    Console.WriteLine(num + " ");
                }


                Console.WriteLine("Here's the starting multi dimensional array");
                foreach (int num in numberArray)
                { 
                    Console.WriteLine(num + " ");
                }
                Console.WriteLine("Heres the sorted multi dimensional array");
                SortMulti(multiArray);

                foreach (int num in numberArray)

                {
                    //Please let me commit 
                    Console.WriteLine(num + " ");
                }


            }
        }
    }
}

