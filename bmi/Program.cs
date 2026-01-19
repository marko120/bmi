namespace bmi
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Diak> list = new List<Diak>();
             var sorok=File.ReadAllLines("bmi.txt", System.Text.Encoding.Latin1).Skip(1);
            foreach (var sor in sorok) 
            {

                Console.WriteLine(sor);
                string[] darabok = sor.Split(";");
                string nev = darabok[0];
                int eletkor = Convert.ToInt32(darabok[1]);
                int magassag = Convert.ToInt32(darabok[2]);
                int testsuly = Convert.ToInt32(darabok[3]);
                Diak d = new Diak(nev, eletkor, magassag, testsuly);
                list.Add(d);

            }

        }
    }
}
