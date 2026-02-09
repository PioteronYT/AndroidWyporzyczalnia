using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using AndroidWyporzyczalnia.Model;
using AndroidX.AppCompat.App;
using System.Collections.Generic;
using static AndroidX.RecyclerView.Widget.RecyclerView;

namespace AndroidWyporzyczalnia
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        List<string> listaNazw = new List<string>();
        ListView pojazdyListView;
        ImageButton addButton;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.activity_main);

            addButton = FindViewById<ImageButton>(Resource.Id.imageButton1);
            pojazdyListView = FindViewById<ListView>(Resource.Id.listView1);
            foreach (Pojazd pojazd in BazaPojazdów.pojazdy)
            {
                listaNazw.Add(pojazd.GetOpisShort());
            }
            pojazdyListView.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, listaNazw);

            addButton.Click += DodajElement;
        }

        private void DodajElement(object sender, System.EventArgs e)
        {
            Intent intent = new Intent(this, typeof(AddActivity));

            StartActivity(intent);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
        protected override void OnResume()
        {
            base.OnResume();

            listaNazw = new List<string>();
            foreach (Pojazd pojazd in BazaPojazdów.pojazdy)
            {
                listaNazw.Add(pojazd.GetOpisShort());
            }
            pojazdyListView.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, listaNazw);
        }
    }
}