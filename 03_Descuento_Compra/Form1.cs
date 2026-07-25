using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio03;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double monto;
        if (!LeerDouble(txtMonto, "monto", out monto))
        {
            return;
        }
        if (monto <= 0)
        {
            MessageBox.Show("El monto debe ser mayor que cero.");
            return;
        }
        double porcentaje = monto > 100 ? 0.10 : 0.20;
        double descuento = monto * porcentaje;
        lblResultado.Text = "Descuento: " + F(descuento) + " (" + F(porcentaje * 100) + "%)\nTotal a pagar: " + F(monto - descuento);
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
