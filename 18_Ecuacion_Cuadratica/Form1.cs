using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio18;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double a, b, c;
        if (!LeerDouble(txtA, "a", out a) || !LeerDouble(txtB, "b", out b) || !LeerDouble(txtC, "c", out c))
        {
            return;
        }
        if (a == 0)
        {
            MessageBox.Show("El coeficiente a debe ser diferente de cero.");
            return;
        }
        double discriminante = b * b - 4 * a * c;
        if (discriminante > 0)
        {
            double x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
            double x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
            lblResultado.Text = "Discriminante: " + F(discriminante) + "\nDos soluciones reales:\nx1 = " + F(x1) + "\nx2 = " + F(x2);
        }
        else if (discriminante == 0)
        {
            double x = -b / (2 * a);
            lblResultado.Text = "Discriminante: 0\nUna solución real: x = " + F(x);
        }
        else
        {
            double real = -b / (2 * a);
            double imaginaria = Math.Sqrt(-discriminante) / Math.Abs(2 * a);
            lblResultado.Text = "Discriminante: " + F(discriminante) + "\nRaíces imaginarias:\nx1 = " + F(real) + " + " + F(imaginaria) + "i\nx2 = " + F(real) + " - " + F(imaginaria) + "i";
        }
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
