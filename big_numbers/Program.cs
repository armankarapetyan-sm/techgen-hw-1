namespace big_numbers;

class Program
{
    static void Main(string[] args)
    {
        string a = "-6";
        string b = "-1";

        string resAdd = BigNumber.Add(a, b);
        string resSub = BigNumber.Sub(a, b);

        Console.WriteLine(resAdd);
        Console.WriteLine(resSub);
    }
}