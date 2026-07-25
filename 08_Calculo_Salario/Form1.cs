using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio08;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double horas, tarifa;
        if (!LeerDouble(txtHoras, "horas", out horas) || !LeerDouble(txtTarifa, "tarifa", out tarifa))
        {
            return;
        }
        if (horas < 0 || tarifa < 0)
        {
            MessageBox.Show("No se permiten valores negativos.");
            return;
        }
        lblResultado.Text = "Salario del trabajador: " + F(horas * tarifa);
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
