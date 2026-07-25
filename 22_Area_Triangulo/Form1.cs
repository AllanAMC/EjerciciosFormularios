using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio22;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double a, b, c;
        if (!LeerDouble(txtA, "lado A", out a) || !LeerDouble(txtB, "lado B", out b) || !LeerDouble(txtC, "lado C", out c))
        {
            return;
        }
        if (a <= 0 || b <= 0 || c <= 0)
        {
            MessageBox.Show("Los lados deben ser mayores que cero.");
            return;
        }
        if (a + b <= c || a + c <= b || b + c <= a)
        {
            MessageBox.Show("Los valores no forman un triángulo válido.");
            return;
        }
        double s = (a + b + c) / 2;
        double area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        lblResultado.Text = "Semiperímetro: " + F(s) + "\nÁrea del triángulo: " + F(area);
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
