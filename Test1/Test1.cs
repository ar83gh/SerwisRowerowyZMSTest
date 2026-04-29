using SerwisRowerowy;

namespace Test1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void ZnajdzNrSeryjny_PoprawnyWynik()
        {

            var serwis = new SerwisR();

            //Dodajemy 3 zgłoszenia
            serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Przyjęte", 190, new Rower(100123, "Trek", "Marlin 7", 2021, 350)));
            serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "W trakcie", 120, new Rower(100125, "Specialized", "Rockhopper", 2020, 1200)));
            serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Zakończone", 350, new Rower(100126, "Cube", "Aim Pro", 2022, 150)));

            //Wyszukujemy zgłoszenie (jeśli jest to != null)
            var wynik1 = serwis.ZnajdzNrSeryjny(100125);
            var wynik2 = serwis.ZnajdzNrSeryjny(200200);

            //Assert
            //1
            Assert.IsNotNull(wynik1);
            //2
            Assert.AreEqual(100125, wynik1.Rower.NumerSeryjny);
            //3
            Assert.AreEqual("W trakcie", wynik1.Status);
            //4
            Assert.IsNull(wynik2);
        }
    }
}