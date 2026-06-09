using System;

delegate int MyDel(int a,int b);


public class Class1
{
    public static string str = "";
	public static int Add(int a,int b)
	{
		return a + b;
	}
    public static int Sub(int a, int b)
    {
        return a - b;
    }
    public static int Mul(int a, int b)
    {
        return a * b;
    }
    public static int Div(int a, int b)
    {
        return a / b;
    }
}
