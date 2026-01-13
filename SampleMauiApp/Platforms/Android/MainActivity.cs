using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using Google.Android.Material.AppBar;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;
using AViewGroup = Android.Views.ViewGroup;

namespace SampleMauiApp;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window.SetStatusBarColor(Android.Graphics.Color.White);
        
        if (Build.VERSION.SdkInt >= BuildVersionCodes.VanillaIceCream)
        {
            WindowCompat.SetDecorFitsSystemWindows(Window, false);
            ViewCompat.SetOnApplyWindowInsetsListener(Window.DecorView, new WindowInsetsHandler());
        }
    }
}

public class WindowInsetsHandler : Java.Lang.Object, IOnApplyWindowInsetsListener
{
    public WindowInsetsCompat? OnApplyWindowInsets(AView? v, WindowInsetsCompat? insets)
    {
        if (v == null || insets == null)
        {
            return insets;
        }

        var systemBars = insets.GetInsets(WindowInsetsCompat.Type.SystemBars());
        var ime = insets.GetInsets(WindowInsetsCompat.Type.Ime());
        var displayCutout = insets.GetInsets(WindowInsetsCompat.Type.DisplayCutout());
        v.SetPadding(
            Math.Max(systemBars.Left, displayCutout.Left),
            Math.Max(systemBars.Top, displayCutout.Top),
            Math.Max(systemBars.Right, displayCutout.Right),
            Math.Max(systemBars.Bottom, ime.Bottom));

        return WindowInsetsCompat.Consumed;
    }
}

public class SimpleToolbarHandler : ToolbarHandler
{
    protected override MaterialToolbar CreatePlatformElement()
    {
        var context = MauiContext?.Context ?? throw new InvalidOperationException("Context cannot be null");
        var toolbar = new MaterialToolbar(context);
        
        var actionBarHeight = GetActionBarHeight(context);
        var layoutParams = new AppBarLayout.LayoutParams(AViewGroup.LayoutParams.MatchParent, actionBarHeight);
        layoutParams.ScrollFlags = 0;
        toolbar.LayoutParameters = layoutParams;

        return toolbar;
    }
    
    private int GetActionBarHeight(Android.Content.Context context)
    {
        var typedArray = context.Theme?.ObtainStyledAttributes(new[] { Android.Resource.Attribute.ActionBarSize });
        var height = typedArray?.GetDimensionPixelSize(0, 0) ?? 0;
        typedArray?.Recycle();
        return height;
    }
}