//4-1
// Console.WriteLine("利用while寫一程式求N個數字的最大值:");
// Console.WriteLine("請先輸入N:");
// int N = Convert.ToInt32(Console.ReadLine());
// while(N <= 0)
// {
//     Console.WriteLine("N不得小於0請重新輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }
// while (N < 0)
// {
//     Console.WriteLine("提示：Ｎ不得小於0");
//     Console.WriteLine("請先輸入N:");
//     N = Convert.ToInt32(Console.ReadLine());
// }
// int max = int.MinValue;
// int i = 0;
// while ( i < N)
// {
//     Console.WriteLine($"第{i + 1}個數字是:");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > max)
//     {
//         max = input;
//     }
//      i++;
// }

// Console.WriteLine($"最大的數字是{max}");

//4-2
// Console.WriteLine("利用while寫一程式求一個等差級數數字的和，一共有N個數字，程式應該輸入最小的起始值以及數字間的差:");
// Console.WriteLine("請輸入Ｎ:");
// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("請輸入起始值:");
// int a1 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("請輸入等差值:");
// int d = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// int i = 0;
// while (i < n)
// {
//     sum += a1 + i * d;
//     i++;
// }
// Console.WriteLine(n * (2 * a1 + (n - 1) * d) / 2);//驗證
// Console.WriteLine(sum);

//4-3
// Console.WriteLine("利用while寫一程式，讀入N個數字，然後找出所有小於13的數，再求這些數字的和:");
// Console.WriteLine("請輸入Ｎ:");
// int N = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// int i = 0;
// while (i < N)
// {
//     Console.WriteLine($"第{i + 1}個數字是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input < 13)
//     {
//         sum += input;
//     }
//     i++;
// }
// Console.WriteLine("小於13的數字的和是" + sum);

//4-4
// Console.WriteLine("利用while寫一程式，讀入N個數字，找到第一個大於7而小於10的數字就停止，而且列印出這個數字:");
// Console.WriteLine("請輸入Ｎ:");
// int N = Convert.ToInt32(Console.ReadLine());
// bool a = true;
// int i = 0;
// while (i < N)
// {
//     Console.WriteLine($"第{i + 1}個數字是");
//     int input = Convert.ToInt32(Console.ReadLine());
//     if (input > 7 && input < 10)
//     {
        
//         Console.WriteLine("印出:"+input);
//         break;
//     }
//     i++;
// }
// if (a)
// {
//     Console.WriteLine("沒有找到");
// }

//4-5
// Console.WriteLine("利用while寫一程式，讀入a1,a2,…,a5和b1,b2,…,b5。找到第一個ai>bi，即停止，並列印出ai及bi:");
// bool found = false;
// for(int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"請輸入a{i+1}:");
//     int a = Convert.ToInt32(Console.ReadLine());
//     Console.WriteLine($"請輸入b{i+1}:");
//     int b = Convert.ToInt32(Console.ReadLine());

//     if (a > b)
//     {
//         found = true;
//         Console.WriteLine($"印出a{i+1}是{a}和b{i+1}是{b}");
//         break;
//     }

// }
// if (!found)
//     {
//         Console.WriteLine("沒有找到");
//     }

//補充一
// Console.WriteLine("1.Eric覺得麥蒂勞的39元漢堡實在太便宜、太好吃了，因此他決定晚餐要把口袋裡所有錢通通拿來吃39元漢堡。假設他每5分鐘就能吃一個漢堡，請隨意輸入一個時間，輸出這段時間吃漢堡的紀錄:");
// int t = Convert.ToInt32(Console.ReadLine());
// int i = 0;
// while (i < t)
// {
//     Console.WriteLine($"Eric吃了1個漢堡");
//     i += 5;
// }
// Console.WriteLine($"吃了{t / 5}個漢堡，總耗時{t}分鐘，剩餘{t % 5}分鐘");

//補充二
// Console.WriteLine("小明貸款買房花560萬，每個月可還4萬，每還12個月，因為年終獎金可以多還一萬，請問需要幾個月還清:");
// int total = 560 * 10000;   // 欠款 560 萬
// int monthly = 4 * 10000;   // 每月還 4 萬
// int bonus = 1 * 10000;     // 年終多還 1 萬
// int month = 0;

// while (total > 0)
// {
//     total -= monthly;
//     month++;
//     if (month % 12 == 0)
//     {
//         total -= bonus;
//     }
// }
// Console.WriteLine(month+"個月");

//補充三
// Console.WriteLine(".系統隨機產生一個數字，讓使用者數入數字，直到猜中才離開程式！，猜錯時，要提示是比較大還是比較小:");
// Random random = new Random();
// int num = random.Next(1,1000); // 生成1到1000的數字，不然根本猜不到
// Console.WriteLine("請輸入猜的數字：");
// int input = Convert.ToInt32(Console.ReadLine());
// while (num != input)
// {
//     if (input > num)
//     {
//         Console.WriteLine("再低一點");
//     }
//     else
//     {
//         Console.WriteLine("再高一點");
//     }
//     Console.WriteLine("請輸入猜的數字：");
//     input = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine("猜對了");

//bonus1
// Console.WriteLine("請輸入要建立多高的聖誕樹：");
// int input = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("請輸入聖誕樹要顯示的符號：");
// string a = Console.ReadLine() ?? "~";
// Console.WriteLine("開始建立聖誕樹.....");

// for (int i = 0; i < input; i++)
// {
//     for (int j = 0; j < input - i - 1; j++)
//     {
//         Console.Write(" ");
//     }
//     for (int j = 0; j < 2 * i + 1; j++)
//     {
//         Console.Write(a);//A
//     }
//     Console.WriteLine();
// }
// int treeHeight = (int)input / 3;
// for (int i = 0; i < treeHeight; i++)
// {
//     for (int j = 0; j < input - 2; j++)
//     {
//         Console.Write(" ");
//     }
//     Console.Write("| |");
//     Console.WriteLine();
// }

//bonus2
// Console.WriteLine("請輸入 N:");
// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"費氏數列第 {n} 個數是: {Fibonacci(n)}");   // 在這裡呼叫

// // func
// int Fibonacci(int num)
// {
//     if (num == 0)
//     {
//         return 0;
//     }
//     else if (num == 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return Fibonacci(num - 1) + Fibonacci(num - 2);
//     }
// }