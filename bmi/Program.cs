namespace bmi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Diak> list = new List<Diak>();
            var sorok = File.ReadAllLines("bmi.txt", System.Text.Encoding.Latin1).Skip(1);
            foreach (var sor in sorok)
            {

                Console.WriteLine(sor);
                string[] darabok = sor.Split(";");
                string nev = darabok[0];
                int eletkor = int.Parse(darabok[1]);
                int magassag = int.Parse(darabok[2]);
                int testsuly = int.Parse(darabok[3]);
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

                double atlag = 0;
                foreach (var diak in list)
                {
                    atlag += diak.Testsuly;
                }
                atlag /= list.Count;
                Console.WriteLine($"5..feladat: A diákok átlagos testsúlya: {atlag:F2} kg");
                int atlagsuly = 0;
                foreach (var diak in list)
                {
                    if (d.Bmi() == "Normal")
                    {
                        atlagsuly++;
                    }
                }

                Console.WriteLine($"5. b feladat: egészséges diákok száma: {atlagsuly} darab");



                string fajlba = "Név;Bmi/n";
                foreach (var diak in list)
                {
                    double magassagM = diak.Magassag / 100.0;
                    double bmi = diak.Testsuly / (magassagM * magassagM);
                    fajlba += $"{diak.Nev};{bmi:F2}/n";
                }
                File.WriteAllText("egeszseges_diakok.txt", fajlba);

            }
        }
        }
    }
}
