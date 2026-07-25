using System;
using System.Windows.Forms;

namespace Ejercicio04;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        int total;
        if (!LeerInt(txtSegundos, "segundos", out total))
        {
            return;
        }
        if (total < 0)
        {
            MessageBox.Show("El tiempo no puede ser negativo.");
            return;
        }
        int minutos = total / 60;
        int segundos = total % 60;
        int faltan = segundos == 0 ? 0 : 60 - segundos;
        lblResultado.Text = "Equivale a " + minutos + " minuto(s) y " + segundos + " segundo(s).\nSegundos para completar el siguiente minuto: " + faltan;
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
