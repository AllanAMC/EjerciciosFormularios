using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio01;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double horas, tarifa;
        if (!LeerDouble(txtHoras, "horas trabajadas", out horas) ||
            !LeerDouble(txtTarifa, "tarifa", out tarifa)) return;
        if (horas < 0 || tarifa < 0)
        {
            MessageBox.Show("Las horas y la tarifa no pueden ser negativas.");
            return;
        }
        double salario;
        if (horas <= 40)
            salario = horas * tarifa;
        else
            salario = 40 * tarifa + (horas - 40) * tarifa * 1.5;
        lblResultado.Text = "Salario total: " + F(salario);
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
