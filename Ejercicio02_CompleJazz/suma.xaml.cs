namespace Ejercicio02_CompleJazz;

public partial class suma : ContentPage
{
	public suma()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        double A = Convert.ToDouble(txtA.Text);
        double B = Convert.ToDouble(txtB.Text);

        double resultado = Math.Pow(A + B, 2) / 2;

        txtResultado.Text = resultado.ToString();
    }
}