namespace Practica11_Estilos_AnderssonBeltre;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        UpdateThemeLabel();
    }

    private void OnDetectThemeClicked(object sender, EventArgs e)
    {
        UpdateThemeLabel();
    }

    private void UpdateThemeLabel()
    {
        var theme = Application.Current?.RequestedTheme ?? AppTheme.Unspecified;
        ThemeLabel.Text = $"Tema actual: {theme}";
    }
}