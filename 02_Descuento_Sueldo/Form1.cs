using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio02;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double sueldo;
        if (!LeerDouble(txtSueldo, "sueldo", out sueldo))
        {
            return;
        }
        if (sueldo < 0)
        {
            MessageBox.Show("El sueldo no puede ser negativo.");
            return;
        }
        double descuento;
        if (sueldo <= 1000)
            descuento = sueldo * 0.10;
        else if (sueldo <= 2000)
            descuento = 1000 * 0.10 + (sueldo - 1000) * 0.05;
        else
            descuento = 1000 * 0.10 + 1000 * 0.05 + (sueldo - 2000) * 0.03;
        double neto = sueldo - descuento;
        lblResultado.Text = "Descuento: " + F(descuento) + "\nSueldo neto: " + F(neto);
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
