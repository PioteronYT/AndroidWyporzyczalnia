using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidWyporzyczalnia.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AndroidWyporzyczalnia
{
    [Activity(Label = "AddActivity")]
    public class AddActivity : Activity
    {
        bool autoFormActive = true;
        EditText editMarka;
        EditText editRocznik;
        EditText editIloscDrzwi;
        CheckBox checkZabytek;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_add);

            editMarka = FindViewById<EditText>(Resource.Id.editText1);
            editRocznik = FindViewById<EditText>(Resource.Id.editText2);
            editIloscDrzwi = FindViewById<EditText>(Resource.Id.editText3);
            checkZabytek = FindViewById<CheckBox>(Resource.Id.checkBox1);

            FindViewById<RadioButton>(Resource.Id.radioButton1).Click += ZmienFormularz;
            FindViewById<RadioButton>(Resource.Id.radioButton2).Click += ZmienFormularz;
            FindViewById<Button>(Resource.Id.button1).Click += Dodaj;
        }

        private void Dodaj(object sender, EventArgs e)
        {
            if (autoFormActive)
            {
                BazaPojazdów.pojazdy.Add(new Samochod(editMarka.Text, ushort.Parse(editRocznik.Text), int.Parse(editIloscDrzwi.Text)));
            }
            else
            {
                BazaPojazdów.pojazdy.Add(new Motocykl(editMarka.Text, ushort.Parse(editRocznik.Text), checkZabytek.Checked));
            }

            Finish();
        }

        private void ZmienFormularz(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            LinearLayout AutoPartForm = FindViewById<LinearLayout>(Resource.Id.linearLayout2);
            LinearLayout MotocyklPartForm = FindViewById<LinearLayout>(Resource.Id.linearLayout3);

            if (radioButton.Text == "Auto")
            {
                AutoPartForm.Visibility = ViewStates.Visible;
                MotocyklPartForm.Visibility = ViewStates.Gone;
                autoFormActive = true;
            }
            else
            {
                AutoPartForm.Visibility = ViewStates.Gone;
                MotocyklPartForm.Visibility = ViewStates.Visible;
                autoFormActive = false;
            }
        }
    }
}