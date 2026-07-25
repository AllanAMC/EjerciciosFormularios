using System;
using System.Windows.Forms;

namespace Ejercicio10;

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
        int auxiliar = Math.Abs(numero);
        int suma = 0;
        do
        {
            suma = suma + auxiliar % 10;
            auxiliar = auxiliar / 10;
        }
        while (auxiliar != 0);
        lblResultado.Text = "La suma de los dígitos de " + numero + " es: " + suma;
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
