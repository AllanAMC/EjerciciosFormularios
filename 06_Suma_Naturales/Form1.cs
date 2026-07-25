using System;
using System.Windows.Forms;

namespace Ejercicio06;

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
        if (n < 1)
        {
            MessageBox.Show("N debe ser un natural mayor o igual que 1.");
            return;
        }
        long suma = 0;
        for (int i = 1; i <= n; i++)
            suma = suma + i;
        lblResultado.Text = "La suma desde 1 hasta " + n + " es: " + suma;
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
