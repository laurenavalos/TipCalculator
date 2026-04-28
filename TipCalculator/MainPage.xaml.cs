namespace TipCalculator;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void CalculateTip(double percent)
    {
        if (double.TryParse(txtBill.Text, out double bill))
        {
            double tip = bill * percent;
            double total = bill + tip;

            lblDisplay.Text = $"Tip: {tip:C}\nTotal: {total:C}";
        }
        else
        {
            lblDisplay.Text = "Please enter a valid number";
        }
    }
    
    private void Tip15_OnClicked(object sender, EventArgs e)
    {
        CalculateTip(0.15);
    }
    private void Tip18_OnClicked(object sender, EventArgs e)
    {
        CalculateTip(0.18);
    }
    private void Tip20_OnClicked(object sender, EventArgs e)
    {
        CalculateTip(0.20);
    }
}