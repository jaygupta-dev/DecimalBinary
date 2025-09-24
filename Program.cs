namespace BinaryConversion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Deciaml Number");
            string? inp = Console.ReadLine();
            int num = !string.IsNullOrEmpty(inp) ? Convert.ToInt32(inp) : 0;
            string result = string.Empty;
            

            while (num > 0)
            {
                int rem = num % 2;
               num = num / 2;
                result += rem;
            }

            string binary = string.Empty;

            for (int i= result.Length -1; i >= 0;i--)
            {
                binary += result[i];
            }

            Console.WriteLine(binary);
            Console.ReadLine();
        }
    }
}
