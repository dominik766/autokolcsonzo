using autokolcsonzo;
List<Auto> autok = new List<Auto>();
if (File.Exists("autok.txt")){
    foreach(string sor in File.ReadAllLines("autok.txt")){
        if (!string.IsNullOrWhiteSpace(sor)){
            Auto auto = new Auto(sor);
            autok.Add(auto);
            Console.WriteLine(auto);}}}
// linq fuggvenyek ! (mindig nagybetus valtozokat hasznalni!)
// 5 kulonbozo adat kozul mire kell figyelni,
// mire rakja a sum fuggvenyt (segedvaltozoval, itt "a")
int osszKm = autok.Sum(a => a.FutottKm);
//double, mert nem biztos h egesz szam jon ki eredmenykent
double AtlagKm = autok.Average(a => a.NapiDij);
int minKm = autok.Min(a => a.FutottKm);
int maxBerlet = autok.Max(a => a.NapiDij);
//non case sensitive method
int teherDB = autok.Count(a => a.KategoriaEgyezik("teherautó"));
//case sensitive method
int teherDB2 = autok.Count(a => a.Kategoria == "Teherautó");
bool vanOlcso = autok.Any(a => a.NapiDij < 10000);
Console.WriteLine($"Összes megtett kilométer: {osszKm:N0}");
Console.WriteLine($"Átlagos napi bérleti díj: {AtlagKm:N0}");
Console.WriteLine($"Legkevesebb futott kilométer: {minKm:N0}");
Console.WriteLine($"Legmagasabb napi bérleti díj: {maxBerlet:N0}");
Console.WriteLine($"Teherautók száma a flottában: {teherDB:N0}");
Console.WriteLine($"Van 10 000 Ft alatti napi díjú autó? {(vanOlcso ? "Igen" : "Nem")}");