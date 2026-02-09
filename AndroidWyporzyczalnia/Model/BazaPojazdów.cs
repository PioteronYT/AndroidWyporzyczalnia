using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AndroidWyporzyczalnia.Model
{
    internal static class BazaPojazdów
    {
        public static List<Pojazd> pojazdy = new List<Pojazd>
        {
            new Samochod("opel", 2017, 4),
            new Samochod("opel", 2010, 2),
            new Samochod("audi", 2022, 5),
            new Motocykl("BMW", 2025, false),
            new Motocykl("Polaris", 2002, true),
            new Motocykl("Honda", 2015, false)
        };
    }
}