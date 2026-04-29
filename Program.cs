using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SerwisRowerowy
{

        public class Rower
        {
            public int NumerSeryjny { get; set; }
            public string Marka { get; set; }
            public string Model { get; set; }
            public int RokProdukcji { get; set; }

            public int Przebieg { get; set; }

            private int Id;
            static int ostatnieId = 0;


            public Rower(int ns, string mk, string ml, int rp, int prz)
            {
                NumerSeryjny = ns;
                Marka = mk;
                Model = ml;
                RokProdukcji = rp;
                Przebieg = prz;
                Id = ++ostatnieId;
            }

            public void InkrementacjaID()
            {
                Id++;
            }

            public void PokazRower()
            {
                Console.WriteLine($"{Id};{NumerSeryjny};{Marka};{Model};{RokProdukcji}");
            }
        }

        public class ZgloszeniaSerwisowe
        {
            private string OpisUsterki { get; set; }
            public string Status { get; private set; }

            public int Koszt { get; private set; }

            public Rower Rower; //wrzucamy konstruktor klasy Rower w konstruktor ZgloszeniaSerwisowe
                                //pozwala odwoływać się bezpośrednio: Rower.NumerSeryjny itd.

            static int ostatnieZgloszenie = 0;
            public int Id;


            public ZgloszeniaSerwisowe(string ou, string st, int ksz, Rower r)
            {
                OpisUsterki = ou;
                Status = st;
                Koszt = ksz;
                Rower = r;
                Id = ++ostatnieZgloszenie;
            }


            public void PokazZgloszenie()
            {
                Console.WriteLine($"{Id};{OpisUsterki};{Status};{Koszt};{Rower.NumerSeryjny};{Rower.Marka};{Rower.Model};{Rower.RokProdukcji};{Rower.Przebieg}");
            }

            public void ZmienStatus(string nowyStatus)
            {
                Console.WriteLine($"Zmieniono status '{Status}' na '{nowyStatus}'");
                Status = nowyStatus;
            }

            public void ZnajdzStatus(string szukanyStatus)
            {
                if (Status == szukanyStatus)
                {
                    Console.WriteLine($"{Id};{OpisUsterki};{Status};{Koszt};{Rower.NumerSeryjny};{Rower.Marka};{Rower.Model};{Rower.RokProdukcji};{Rower.Przebieg}");
                }
            }


        }


        public class SerwisR
        {
            List<ZgloszeniaSerwisowe> ListaZgloszen = new List<ZgloszeniaSerwisowe>();

            public void DodajZgloszenie(ZgloszeniaSerwisowe zgloszenie)
            {
                ListaZgloszen.Add(zgloszenie);
            }

            public void WyswietlZgloszenia()
            {
                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }

            public void WyswietlRowery()
            {
                Console.WriteLine("\nLista rowerów:");

                foreach (var rower in ListaZgloszen)
                {
                    rower.Rower.PokazRower();
                }
            }

            public ZgloszeniaSerwisowe ZnajdzZgloszenie(int edytowaneZgl)
            {
                return ListaZgloszen.FirstOrDefault(z => z.Id == edytowaneZgl);

            }

            public ZgloszeniaSerwisowe ZnajdzNrSeryjny(int nrSeryjny)
            {
                return ListaZgloszen.FirstOrDefault(z => z.Rower.NumerSeryjny == nrSeryjny);
            }


            public void ZmianaStatusu(int edytowaneZgl)
            {
                string staryStatus;

                var zgl = ZnajdzZgloszenie(edytowaneZgl);

                if (zgl != null)
                {
                    Console.WriteLine($"\nZnaleziono następujące zgłoszenie po podanym numerem ID {edytowaneZgl}");

                    zgl.PokazZgloszenie();

                    Console.WriteLine("\nJaki status chcesz wprowadzić? (Przyjęte / W trakcie / Zakończone) ?: ");

                    string nowyStatus = Console.ReadLine();

                    zgl.ZmienStatus(nowyStatus);
                }
                else
                {
                    Console.WriteLine("Brak takiego zgłoszenia w systemie!");
                }
            }


            public void WyszukajPoNrSeryjnym(int nrSeryjny)
            {
                var z = ZnajdzNrSeryjny(nrSeryjny);

                if (z != null)
                {
                    z.PokazZgloszenie();
                }
                else
                {
                    Console.WriteLine("Brak zgłoszenia!");
                }
            }


        //Dla Testu (zwracamy obiekt typu ZgloszenieSerwisowe,który zostaje porównany z zadaną wartości w teście)
        //ale nie użyta bo odwłujemy się od razu do ZnajdzNumerSeryjny które zwraca wartość
        /*
        public ZgloszeniaSerwisowe WyszukajPoNrSeryjnym(int nrSeryjny)
        {
            var z = ZnajdzNrSeryjny(nrSeryjny);

            if (z != null)
            {
                z.PokazZgloszenie();
            }
            else
            {
                Console.WriteLine("Brak zgłoszenia!");
            }

            return z;
        }
        */

        public void WyszukajPoStatusie(string szukanyStatus)
            {
                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.ZnajdzStatus(szukanyStatus);
                }
            }



            //SORTOWANIE
            /*
            public void SortujPoKoszcie()
            {
                ListaZgloszen = ListaZgloszen.OrderBy(z => z.Koszt).ToList();

                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }
            */

            /*

            public void SortujPoRokuProd2()
            {
                ListaZgloszen = ListaZgloszen.OrderBy(z => z.Rower.RokProdukcji).ToList();

                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }
           
            */




            public void SortujPoKoszcie()
            {
                for (int j = 0; j < ListaZgloszen.Count - 1; j++)
                {
                    for (int i = 0; i < ListaZgloszen.Count - 1 - j; i++)
                    {
                        if (ListaZgloszen[i].Koszt > ListaZgloszen[i + 1].Koszt)
                        {
                            var temp = ListaZgloszen[i];
                            ListaZgloszen[i] = ListaZgloszen[i + 1];
                            ListaZgloszen[i + 1] = temp;
                        }
                    }
                }

                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }


            public void SortujPoRokuProd()
            {
                for (int j = 0; j < ListaZgloszen.Count; j++)
                {
                    for (int i = 0; i < ListaZgloszen.Count - 1 - j; i++)
                    {
                        if (ListaZgloszen[i].Rower.RokProdukcji > ListaZgloszen[i + 1].Rower.RokProdukcji)
                        {
                            var temp = ListaZgloszen[i];
                            ListaZgloszen[i] = ListaZgloszen[i + 1];
                            ListaZgloszen[i + 1] = temp;
                        }
                    }
                }

                foreach (var zgloszenie in ListaZgloszen)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }

           



        /*
         // --------- wersja Przed Testem ----------------------
            public void SortujPoStatusie(string ustawionyStatus)
            {

                var przefiltrowane = ListaZgloszen
               .Where(z => z.Status == ustawionyStatus);


                foreach (var zgloszenie in przefiltrowane)
                {
                    zgloszenie.PokazZgloszenie();
                }
            }
        */

        //Dla Testu
        public List<ZgloszeniaSerwisowe> SortujPoStatusie(string ustawionyStatus)
        {
            var przefiltrowane = ListaZgloszen.Where(z => z.Status == ustawionyStatus);
            //... .Where(z => z.Status.Equals(ustawionyStatus, StringComparison.OrdinalIgnoreCase)) nie jest case-sensitive

            return przefiltrowane.ToList();
        }
        }

        internal class Porgram
        {

            static void Main(string[] args)
            {
                SerwisR serwis = new SerwisR();

                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Przyjęte", 190, new Rower(100123, "Trek", "Marlin 7", 2021, 350)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "W trakcie", 120, new Rower(100125, "Specialized", "Rockhopper", 2020, 1200)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Zakończone", 350, new Rower(100126, "Cube", "Aim Pro", 2022, 150)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "W trakcie", 480, new Rower(100127, "Kross", "Hexagon 6.0", 2018, 2200)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Przyjęte", 155, new Rower(100128, "Scott", "Aspect 950", 2021, 540)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "W trakcie", 350, new Rower(100129, "Merida", "Big Nine 300", 2020, 890)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "W trakcie", 222, new Rower(100130, "Cannondale", "Trail 5", 2017, 3100)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Zakończone", 50, new Rower(100131, "Author", "Impulse 29", 2019, 1600)));
                serwis.DodajZgloszenie(new ZgloszeniaSerwisowe("pęknięte szprychy", "Przyjęte", 615, new Rower(100132, "Ghost", "Kato 5", 2023, 80)));


                while (true)
                {
                    Console.WriteLine(" -------- SERWIS ROWEROWY --------");

                    Console.WriteLine("\n1 - Dodaj zgłoszenie serwisowe"
                                    + "\n2 - Zmiana statusu zgłoszenia"
                                    + "\n3 - Wyszukaj po numerze seryjnym"
                                    + "\n4 - Wyszukiwanie po statusie"
                                    + "\n5 - Wyświetl zgłoszenia"
                                    + "\n6 - Wyświetl rowery"
                                    + "\n7 - Sortuj po koszcie"
                                    + "\n8 - Sortuj po roku produkcji"
                                    + "\n9 - Sortuj po statusie"
                                    + "\n10 - KONIEC"
                        );

                    string wybor = Console.ReadLine();

                    if (wybor == "1")
                    {
                        Console.Write("\nPodaj usterkę: ");
                        string usterka = Console.ReadLine();
                        Console.Write("\nPodaj status (Przyjete, W trakcie, Zakończone): ");
                        string status = Console.ReadLine();
                        Console.Write("\nPodaj koszt: ");
                        int.TryParse(Console.ReadLine(), out int koszt);
                        Console.Write("Podaj numer seryjny: ");
                        int.TryParse(Console.ReadLine(), out int nrseryjny);
                        Console.Write("Podaj markę roweru: ");
                        string marka = Console.ReadLine();
                        Console.Write("Podaj model roweru: ");
                        string model = Console.ReadLine();
                        Console.Write("Podaj rok produkcji: ");
                        int.TryParse(Console.ReadLine(), out int rokProd);
                        Console.Write("Podaj przebieg: ");
                        int.TryParse(Console.ReadLine(), out int przebieg);

                        serwis.DodajZgloszenie(new ZgloszeniaSerwisowe(usterka, status, koszt, new Rower(nrseryjny, marka, model, rokProd, przebieg)));
                    }

                    if (wybor == "2")
                    {
                        serwis.WyswietlZgloszenia();
                        Console.Write("\nPodaj Id zgłoszenia,którego status chcesz zmienić:");
                        int.TryParse(Console.ReadLine(), out int edytowaneZgl);
                        serwis.ZmianaStatusu(edytowaneZgl);
                    }

                    if (wybor == "3")
                    {
                        Console.Write("\nPodaj numer seryjny: ");

                        int.TryParse(Console.ReadLine(), out int nrSeryjny);

                        serwis.WyszukajPoNrSeryjnym(nrSeryjny);
                    }

                    if (wybor == "4")
                    {
                        Console.Write("Podaj status, po którym chcesz wyszukać (Przyjęte / W trakcie / Zakończone): ");
                        string szukanyStatus = Console.ReadLine();
                        serwis.WyszukajPoStatusie(szukanyStatus);
                    }


                    if (wybor == "5")
                    {
                        Console.WriteLine("Lista zgłoszeń serwisowych:");
                        Console.WriteLine("ID;Opis usterki;Status;Koszt;Numer seryjny;Marka;Model;Rok produkcji;Przebieg");
                        serwis.WyswietlZgloszenia();
                    }


                    if (wybor == "6")
                    {
                        Console.WriteLine("Lista rowerów:");
                        Console.WriteLine($"Id;NumerSeryjny;Marka;Model;RokProdukcji");
                        serwis.WyswietlRowery();
                    }

                    if (wybor == "7")
                    {
                        Console.WriteLine("Zgłoszenia posortowane po koszcie:");
                        serwis.SortujPoKoszcie();

                    }

                    if (wybor == "8")
                    {
                        Console.WriteLine("Zgloszenie posortowane po roku produkcji:");
                        serwis.SortujPoRokuProd();
                    }

                    if (wybor == "9")
                    {
                        Console.WriteLine("Po jakim statusie chcesz posortować zgłoszenia (Przyjęte / W trakcie / Zakończone)?: ");

                        string status = Console.ReadLine();

                        serwis.SortujPoStatusie(status);

                        Console.WriteLine("Zgłoszenia posortowane po statusie");
                    }

                    if (wybor == "10")
                    {
                        Console.WriteLine("\nKONIEC");

                        return;
                    }


                    Console.Write("Czy chcesz kontunuować? (t/n)");
                    Console.Write("> ");

                    string odp = Console.ReadLine();

                    if (odp == "n")
                    {
                        Console.WriteLine("\nKONIEC");
                        return;
                    }
                }
            }

        }
}