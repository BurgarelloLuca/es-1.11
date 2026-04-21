namespace es_1._11
{
    internal class Program
    {
        static void ProcessoInfinito()
        {
            int i= 0;
            while (true)
            {
                Console.WriteLine($"Processo infinito: {i}");
                Thread.Sleep(300); 
                i++;
            }
        }
        static void ProcessoBreve()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Processo breve: {i}");
                Thread.Sleep(300);
            }
        }
        static void Main(string[] args)
        {
            var pb = new Thread(ProcessoBreve);
            var pi = new Thread(ProcessoInfinito);
            pb.IsBackground = true;
            pb.Start();
            pi.Start();
            pb.Join();
        }
    }
}
