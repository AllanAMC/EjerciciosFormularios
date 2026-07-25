using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio23;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double a, b;
        if (!LeerDouble(txtA, "primer cateto", out a) || !LeerDouble(txtB, "segundo cateto", out b))
        {
            return;
        }
        if (a <= 0 || b <= 0)
        {
            MessageBox.Show("Los catetos deben ser mayores que cero.");
            return;
        }
        double hipotenusa = Math.Sqrt(a * a + b * b);
        lblResultado.Text = "Hipotenusa: " + F(hipotenusa);
    }

    private bool LeerDouble(TextBox caja, string nombre, out double valor)
    {
        string texto = caja.Text.Trim().Replace(',', '.');
        if (!double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor))
        {
            MessageBox.Show("Ingrese un valor numérico válido para " + nombre + ".", "Dato incorrecto");
            caja.Focus();
            return false;
        }
        return true;
    }

    private string F(double numero)
    {
        return numero.ToString("0.##");
    }
}
