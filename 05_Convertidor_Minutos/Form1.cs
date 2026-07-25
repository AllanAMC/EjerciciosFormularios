using System;
using System.Windows.Forms;

namespace Ejercicio05;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        int total;
        if (!LeerInt(txtMinutos, "minutos", out total))
        {
            return;
        }
        if (total < 0)
        {
            MessageBox.Show("El tiempo no puede ser negativo.");
            return;
        }
        int dias = total / 1440;
        int resto = total % 1440;
        int horas = resto / 60;
        int minutos = resto % 60;
        lblResultado.Text = "Equivale a " + dias + " día(s), " + horas + " hora(s) y " + minutos + " minuto(s).";
    }

    private bool LeerInt(TextBox caja, string nombre, out int valor)
    {
        if (!int.TryParse(caja.Text.Trim(), out valor))
        {
            MessageBox.Show("Ingrese un número entero válido para " + nombre + ".", "Dato incorrecto");
            caja.Focus();
            return false;
        }
        return true;
    }
}
