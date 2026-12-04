using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Content.PM;
using Android.Graphics.Drawables;
using Android.OS;
using PoznejHrademMaui.Platforms.Android;
using CommunityToolkit.Mvvm.Messaging;
using PoznejHrademMaui.Services;

namespace PoznejHrademMaui
{
    [BroadcastReceiver(Enabled = true, Exported = false)]
    public class WidgetUpdateReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            AppWidgetManager appWidgetManager = AppWidgetManager.GetInstance(context);
            ComponentName widgetComponent = new ComponentName(context, Java.Lang.Class.FromType(typeof(MyAppWidgetProvider)));

            // Zavolejte aktualizační metodu widgetu
            int[] appWidgetIds = appWidgetManager.GetAppWidgetIds(widgetComponent);
            MyAppWidgetProvider widgetProvider = new MyAppWidgetProvider();
            widgetProvider.OnUpdate(context, appWidgetManager, appWidgetIds);
        }


    }
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
            | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
        LaunchMode = LaunchMode.SingleTop)]
    public class MainActivity : MauiAppCompatActivity
    {
        public const string ScanQrAction = "cz.poznejmesto.scanqr";

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            RegisterShortcut();
            HandleIntent(Intent);
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            HandleIntent(intent);
        }

        private void HandleIntent(Intent? intent)
        {
            if (intent?.Action != ScanQrAction)
                return;

            intent.SetAction(null);
            WeakReferenceMessenger.Default.Send(new ScanQrRequestedMessage());
        }

        private void RegisterShortcut()
        {
            var intent = new Intent(this, typeof(MainActivity));
            intent.SetAction(ScanQrAction);

            var shortcut = new ShortcutInfo.Builder(this, "scan_qr")
                .SetShortLabel("Skenuj")
                .SetLongLabel("Skenuj do tajenky")
                .SetIcon(Icon.CreateWithResource(this, Resource.Drawable.photo_camera_svgrepo_com))
                .SetIntent(intent)
                .Build();

            var manager = (ShortcutManager?)GetSystemService(ShortcutService);
            manager?.SetDynamicShortcuts(new List<ShortcutInfo> { shortcut });
        }
    }
}
