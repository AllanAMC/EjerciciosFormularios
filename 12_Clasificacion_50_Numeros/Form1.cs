using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio12;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        List<double> numeros;
        if (!LeerLista(txtNumeros.Text, out numeros))
        {
            return;
        }
        if (numeros.Count != 50)
        {
            MessageBox.Show("Debe ingresar exactamente 50 números. Cantidad actual: " + numeros.Count);
            return;
        }
        int pares = numeros.Count(n => n % 2 == 0);
        int impares = numeros.Count - pares;
        int positivos = numeros.Count(n => n > 0);
        int negativos = numeros.Count(n => n < 0);
        int ceros = numeros.Count(n => n == 0);
        lblResultado.Text = "Pares: " + pares + "    Impares: " + impares + "\nPositivos: " + positivos +
            "    Negativos: " + negativos + "\nCeros: " + ceros;
    }

    private bool LeerLista(string texto, out List<double> numeros)
    {
        numeros = new List<double>();
        string[] partes = texto.Split(new char[] { ' ', ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string parte in partes)
        {
            double numero;
            if (!double.TryParse(parte.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out numero))
            {
                MessageBox.Show("No se pudo leer el valor: " + parte, "Dato incorrecto");
                return false;
            }
            numeros.Add(numero);
        }
        return true;
    }
}
