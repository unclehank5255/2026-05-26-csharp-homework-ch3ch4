//3-1for
// Console.WriteLine("輸入10個整數，求其最小值:");
// int min =int.MaxValue;
// for(int i = 0; i < 10; i++)
// {
//     Console.WriteLine($"第{i+1}個數是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input < min)
//     {
//         min = input;
//     }
// }
// Console.WriteLine($"最小值是{min}");

//3-1while
// Console.WriteLine("輸入10個整數，求其最小值:");
// int min = int.MaxValue;
// int i = 0;
// while (i < 10 )
// {
//     Console.WriteLine($"第{i + 1}個數是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input < min)
//     {
//         min = input;
//     }
//     i++;
// }
// Console.WriteLine($"最小值是{min}");

//3-2for
// Console.WriteLine("輸入N個整數，求其最小值:");
// Console.Write("先輸入N:");
// int N = Convert.ToInt32(Console.ReadLine());
// while (N <= 0)
// {
//     Console.Write("N 必須大於 0，請重新輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }
// int min = int.MaxValue;
// for (int i = 0; i < N; i++)
// {
//     Console.WriteLine($"第{i + 1}個數是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input < min)
//     {
//         min = input;
//     }
// }
// Console.WriteLine($"最小值是{min}");

//3-2while
// Console.WriteLine("輸入N個整數，求其最小值:");
// Console.Write("先輸入N:");
// int N = Convert.ToInt32(Console.ReadLine());
// while (N <= 0)
// {
//     Console.Write("N 必須大於 0，請重新輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }
// int min = int.MaxValue;
// int i = 0;
// while (i < N)
// {
//     Console.WriteLine($"第{i + 1}個數是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input < min)
//     {
//         min = input;
//     }
//     i++;
// }
// Console.WriteLine($"最小值是{min}");

//3-3for
// Console.WriteLine("輸入10個整數，列出其中所有大於12的數字:");
// int[] results =new int[10];
// int count = 0; 
// for(int i = 0; i < 10; i++)
// {
//     Console.Write($"第{i+1}個數是:");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > 12)
//     {
//         results[count]=input;
//         count++;
//     }
// }
// if(count>0){
// Console.WriteLine("大於12的數字分別是:");
// for(int i = 0; i < count; i++)
// {
//     Console.WriteLine(results[i]);
// }
// }
// else
// Console.WriteLine("沒有找到大於12的數字");

//3-3while
// Console.WriteLine("輸入10個整數，列出其中所有大於12的數字:");
// int[] results = new int[10];
// int count = 0;
// int i = 0;
// while (i < 10)
// {
//     Console.Write($"第{i + 1}個數是:");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > 12)
//     {
//         results[count] = input;
//         count++;
//     }
//     i++;
// }
// if (count > 0)
// {
//     Console.WriteLine("大於12的數字分別是:");
//     int j = 0;
//     while (j < count)
//     {
//         Console.WriteLine(results[j]);
//         j++;
//     }
// }
// else
//     Console.WriteLine("沒有找到大於12的數字");
//3-4for

// Console.WriteLine("輸入10個整數，列出其中所有大於12的數字的總和:");
// int sum =0;
// for(int i = 0; i < 10; i++)
// {
//     Console.Write($"第{i+1}個數是:");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > 12)
//     {
//         sum+=input;
//     }
// }
// Console.WriteLine($"大於12的數字總和是:{sum}");

//3-4while
// Console.WriteLine("輸入10個整數，列出其中所有大於12的數字的總和:");
// int sum = 0;
// int i = 0;
// while (i < 10)
// {
//     Console.Write($"第{i + 1}個數是:");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > 12)
//     {
//         sum += input;
//     }
//     i++;
// }
// Console.WriteLine($"大於12的數字總和是:{sum}");

//3-5for
// Console.WriteLine("輸入N個數字，求其所有奇數中的最大值:");
// Console.WriteLine("請先輸入Ｎ:");
// int N = Convert.ToInt32(Console.ReadLine());
// while (N <= 0)
// {
//     Console.Write("N 必須大於 0，請重新輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }

// int max = int.MinValue;
// for (int i = 0; i < N; i++)
// {
//     Console.WriteLine($"第{i + 1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num > max && num % 2 != 0)
//     {
//         max = num;
//     }
// }
// if (max == int.MinValue)
// {
//     Console.WriteLine("你沒有輸入到奇數喔");
// }
// else
//     Console.WriteLine($"奇數最大值是:{max}");

//3.5while
// Console.WriteLine("輸入N個數字，求其所有奇數中的最大值:");
// Console.WriteLine("請先輸入Ｎ");
// int N = Convert.ToInt32(Console.ReadLine());
// while (N <= 0)
// {
//     Console.Write("N 必須大於 0，請重新輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }
// int max = int.MinValue;
// int i = 0;
// while (i < N)
// {
//     Console.WriteLine($"第{i + 1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num > max && num % 2 != 0)
//     {
//         max = num;
//     }
//     i++;
// }
// if (max == int.MinValue)
// {
//     Console.WriteLine("你沒有輸入到奇數喔");
// }
// else
//     Console.WriteLine($"奇數最大值是:{max}");

//3.6for
// Console.WriteLine("輸入N個數字，求其所有正數之平方的加總:");
// Console.WriteLine("請先輸入Ｎ");
// int N = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// for(int i = 0; i < N; i++)
// {
//     Console.WriteLine($"第{i+1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if(num>0 )
//     {
//         num*=num;
//         sum+=num;
//     }
// }
// Console.WriteLine($"總和是:{sum}");

//3.6while
// Console.WriteLine("輸入N個數字，求其所有正數之平方的加總:");
// Console.WriteLine("請先輸入Ｎ");
// int N = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// int i = 0;
// while( i < N)
// {
//     Console.WriteLine($"第{i+1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if(num>0 )
//     {
//         num*=num;
//         sum+=num;
//     }
//     i++;
// }
// Console.WriteLine($"總和是:{sum}");

//3.7for
// Console.WriteLine("輸入N個數字，其中有些是負數，將這些負數轉換成正數:");
// Console.WriteLine("請先輸入Ｎ:");
// int N = Convert.ToInt32(Console.ReadLine());
// int[] result = new int[N];
// int count = 0;
// for (int i = 0; i < N; i++)
// {
//     Console.WriteLine($"第{i + 1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num < 0)
//     {
//         num *= -1;
//         result[count] = num;
//         count++;
//     }
//     else
//     {
//         result[count] = num;
//         count++;
//     }
// }

// Console.WriteLine($"轉換後是:");
// for (int i = 0; i < count; i++)
// {
//     Console.WriteLine(result[i]);
// }


//3.7while
// Console.WriteLine("輸入N個數字，其中有些是負數，將這些負數轉換成正數:");
// Console.WriteLine("請先輸入Ｎ:");
// int N = Convert.ToInt32(Console.ReadLine());
// int[] result = new int[N];
// int count = 0;
// int i = 0;
// while (i < N)
// {
//     Console.WriteLine($"第{i + 1}個數字是:");
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num < 0)
//     {
//         num *= -1;
//         result[count] = num;
//         count++;
//     }
//     else
//     {
//         result[count] = num;
//         count++;
//     }
//     i++;
// }

// Console.WriteLine($"轉換後是:");
// int j = 0;
// while (j < count)
// {
//     Console.WriteLine(result[j]);
//     j++;
// }


//補充題第一題for
// Console.WriteLine("判斷101-200之間有多少個質數，並輸出所有質數:");
// int num = 101;
// int n = 200;
// int count = 0;
// int[] arr = new int[n];
// int result = (int)Math.Round(Math.Sqrt(200));

// for (int i = num; i <= n; i++)
// {
//     bool isPrime = true;
//     for (int j = 2; j <= result; j++)
//     {
//         if (i % j == 0)
//         {
//             isPrime = false;
//             break;
//         }

//     }
//     if (isPrime)
//     {
//         arr[count] = i;
//         count++;
//     }
// }
//  Console.WriteLine("質數是:");
// for (int i = 0; i < count; i++)
// {
//     Console.WriteLine(arr[i]);
// }

//補充題第一題while
// Console.WriteLine("判斷101-200之間有多少個質數，並輸出所有質數:");
// int num = 101;
// int n = 200;
// int count = 0;
// int[] arr = new int[n];
// int result = (int)Math.Round(Math.Sqrt(200));

// for (int i = num; i <= n; i++)
// {
//     bool isPrime = true;
//     for (int j = 2; j <= result; j++)
//     {
//         if (i % j == 0)
//         {
//             isPrime = false;
//             break;
//         }

//     }
//     if (isPrime)
//     {
//         arr[count] = i;
//         count++;
//     }
// }
//  Console.WriteLine("質數是:");
// for (int i = 0; i < count; i++)
// {
//     Console.WriteLine(arr[i]);
// }

//補充題第二題for
// Console.WriteLine("輸入一個數，輸出其質因數:");
// int input = Convert.ToInt32(Console.ReadLine());

// List<int> arr = new List<int>();

// for (int i = 2; i * i <= input; i++)
// {
//     while (input % i == 0)
//     {
//         arr.Add(i);
//         input /= i;
//     }

// }
// if (input > 1)
// {
//     arr.Add(input);
// }
// Console.WriteLine(string.Join(" × ", arr));

//補充第二題while
// Console.WriteLine("輸入一個數，輸出其質因數:");
// int input = Convert.ToInt32(Console.ReadLine());

// List<int> arr = new List<int>();
// int i = 2;
// while (i * i <= input)
// {
//     while (input % i == 0)
//     {
//         arr.Add(i);
//         input /= i;
//     }
//     i++;
// }
// if (input > 1)
// {
//     arr.Add(input);
// }
// Console.WriteLine(string.Join(" × ", arr));

//補充第三題for
// Console.WriteLine("求100到300中可以被3與7整除的個數:");
// int count = 0;
// for(int i =100; i <= 300; i++)
// {
//     if(i%3==0 && i % 7 == 0)
//     {
//         count++;
//     }
// }
// Console.WriteLine($"{count}個");

//補充第三題while
// Console.WriteLine("求100到300中可以被3與7整除的個數:");
// int i = 100;
// int count = 0;
// while (i <= 300)
// {
//     if (i % 3 == 0 && i % 7 == 0)
//     {
//         count++;
//     }
//     i++;
// }
// Console.WriteLine($"{count}個");
