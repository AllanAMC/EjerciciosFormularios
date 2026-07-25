using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio17;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double numero;
        if (!LeerDouble(txtNumero, "número", out numero))
        {
            return;
        }
        if (numero == Math.Truncate(numero))
            lblResultado.Text = F(numero) + " es un número entero (no tiene parte fraccionaria).";
        else
            lblResultado.Text = F(numero) + " es un número decimal (tiene parte fraccionaria).";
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
