using System;

	public class Swapping
	{
		public void Swap(int a, int b)

		{
			int temp = a;
			a = b;
			b = temp;
			Console.WriteLine($"a={a} b={b}");

		}
	    public void EvenOrOdd(int a)
	    {
		if (a % 2 == 0) Console.WriteLine("Even");
		else Console.WriteLine("Odd");
	    }
	    public void PrintTable(int n)
	    {

                  for(int i=1;i<=10;i++)
		          {
			Console.WriteLine($"{n}*{i}={i * n}");
		           }
	     }
	     public void Sum()
	{
		int sum = 0,num;

		Console.WriteLine("enter numbers and enter 0 to stop");
		while((num=Convert.ToInt32(Console.ReadLine()))!=0)
				{
			sum += num;
		}
		Console.WriteLine("sum is:" + sum);
	}
	}
