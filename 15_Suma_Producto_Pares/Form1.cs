using System;
using System.Windows.Forms;

namespace Ejercicio15;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        long suma = 0;
        long producto = 1;
        for (int numero = 20; numero <= 30; numero = numero + 2)
        {
            suma = suma + numero;
            producto = producto * numero;
        }
        lblResultado.Text = "Suma: " + suma + "\nProducto: " + producto;
    }
}
