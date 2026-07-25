using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Ejercicio14;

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
        if (numeros.Count != 100)
        {
            MessageBox.Show("Debe ingresar exactamente 100 números. Cantidad actual: " + numeros.Count);
            return;
        }
        lblResultado.Text = "Promedio de los 100 números: " + F(numeros.Average());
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

    private string F(double numero)
    {
        return numero.ToString("0.##");
    }
}
