namespace Tevek;

internal class Program
{
    static void Main(string[] args)
    {
        FileManager fileManager = new FileManager();
        List<Teve> tevek = fileManager.BeolvasTeveket("teve.csv");
        Csapat csapat1 = new Csapat("Csapat1");
        Csapat csapat2 = new Csapat("Csapat2");
        for (int i = 0; i < tevek.Count; i++)
        {
            if (i % 2 == 0)
            {
                csapat1.HozzaadTeve(tevek[i]);
            }
            else
            {
                csapat2.HozzaadTeve(tevek[i]);
            }
        }
        Farm farm = new Farm("Farm1");
        farm.Hozzaad(csapat1);
        farm.Hozzaad(csapat2);
        double osszteherbiras = 0;
        foreach (Csapat csapat in farm.csapatok)
        {
           osszteherbiras += csapat.OsszTeherbiras();
        }
        Console.WriteLine($"Az Osszteherbirasa a csapatoknak{osszteherbiras}");
        double atlagEletkor = 0;
        foreach (Csapat csapat in farm.csapatok)
        {
            atlagEletkor += csapat.AtlagEletkor();
        }
        Console.WriteLine($"Az atlagEletkor {atlagEletkor}");
        Teve legidosebb = csapat1.tevek[0];
        foreach (Csapat csapat in farm.csapatok)
        {
            if(legidosebb.eletkor < csapat.LegidosebbTeve().eletkor)
            {
                legidosebb = csapat.LegidosebbTeve();
            }
        }
        Console.WriteLine($"A legidosebb teve: {legidosebb}");
        Console.WriteLine($"A legnagyobb teherbirasu csapat: {farm.LegnagyobbTeherbirasuCsapat().nev}");


    }
}
