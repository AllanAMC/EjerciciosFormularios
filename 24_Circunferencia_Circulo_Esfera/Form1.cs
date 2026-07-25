using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio24;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double radio;
        if (!LeerDouble(txtRadio, "radio", out radio))
        {
            return;
        }
        if (radio <= 0)
        {
            MessageBox.Show("El radio debe ser mayor que cero.");
            return;
        }
        double longitud = 2 * Math.PI * radio;
        double area = Math.PI * radio * radio;
        double volumen = (4.0 / 3.0) * Math.PI * Math.Pow(radio, 3);
        lblResultado.Text = "Longitud de la circunferencia: " + F(longitud) + "\nÁrea del círculo: " + F(area) + "\nVolumen de la esfera: " + F(volumen);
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
