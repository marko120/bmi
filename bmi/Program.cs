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


                foreach (var diak in list)
                {
                    Console.WriteLine(d);
                }
                Console.WriteLine("-----------");
                Console.WriteLine($"3.feladat : A diákok száma: {list.Count} ");


                Diak legmagasabb = list[0];
                foreach (var diak in list)
                {
                    if (diak.Magassag > legmagasabb.Magassag)
                    {
                        legmagasabb = diak;
                    }
                }

                Console.WriteLine($"b.feladat: A legmagasabb diák: {legmagasabb.Nev}, {legmagasabb.Magassag} cm");

                foreach (var diak in list)
                {
                    Console.WriteLine($"{diak.Nev} - {diak.Bmi()}");
                }


                double atlag = 0;
                foreach (var diak in list)
                {
                    atlag += diak.Testsuly;
                }
                atlag /= list.Count;
                Console.WriteLine($"d.feladat: A diákok átlagos testsúlya: {atlag} kg");

            }

        }
    }
}
