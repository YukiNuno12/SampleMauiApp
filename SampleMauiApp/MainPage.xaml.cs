namespace SampleMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        
        // MockData
        var items = new List<string>();
        for (int i = 1; i <= 30; i++)
        {
            items.Add($"Item {i}");
        }
        TestCollectionView.ItemsSource = items;
    }
}