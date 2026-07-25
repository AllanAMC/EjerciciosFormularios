using System;
using System.Windows.Forms;

namespace Ejercicio26;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        int n;
        if (!LeerInt(txtN, "N", out n))
        {
            return;
        }
        if (n < 8)
        {
            MessageBox.Show("El número final no puede ser menor que 8.");
            return;
        }
        long suma = 0;
        for (int i = 8; i <= n; i++)
            suma = suma + i;
        lblResultado.Text = "Suma del rango 8 hasta " + n + ": " + suma;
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
