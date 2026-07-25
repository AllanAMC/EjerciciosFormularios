using System;
using System.Numerics;
using System.Windows.Forms;

namespace Ejercicio13;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        int numero;
        if (!LeerInt(txtNumero, "número", out numero))
        {
            return;
        }
        if (numero < 0)
        {
            MessageBox.Show("El factorial solo se calcula para enteros no negativos.");
            return;
        }
        if (numero > 500)
        {
            MessageBox.Show("Use un número de 0 a 500 para mantener el ejercicio sencillo.");
            return;
        }
        BigInteger factorial = 1;
        for (int i = 1; i <= numero; i++)
            factorial = factorial * i;
        lblResultado.Text = numero + "! = " + factorial;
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
