using Microsoft.Win32.SafeHandles;

internal class Program
{

    static void Main()
    {
        hanoi('A', 'B', 'C');
        hanoi(from:'A', to: 'C',aux: 'B');
        hanoi(to:'A');
        hanoi();
        void hanoi(char from = 'A',char aux = 'B',char to = 'C')
        {
            Console.WriteLine($"{from} > {aux} > {to}");
        }
    }
}
