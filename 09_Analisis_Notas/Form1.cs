using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Ejercicio09;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        List<double> notas;
        if (!LeerLista(txtNotas.Text, out notas))
        {
            return;
        }
        if (notas.Count == 0)
        {
            MessageBox.Show("Ingrese al menos una nota.");
            return;
        }
        if (notas.Any(n => n < 0 || n > 20))
        {
            MessageBox.Show("Todas las notas deben estar entre 0 y 20.");
            return;
        }
        List<double> aprobadas = notas.Where(n => n > 10.5).ToList();
        List<double> desaprobadas = notas.Where(n => n <= 10.5).ToList();
        string promA = aprobadas.Count == 0 ? "No hay" : F(aprobadas.Average());
        string promD = desaprobadas.Count == 0 ? "No hay" : F(desaprobadas.Average());
        lblResultado.Text = "Cantidad aprobadas: " + aprobadas.Count + "\nCantidad desaprobadas: " + desaprobadas.Count +
            "\nPromedio aprobadas: " + promA + "\nPromedio desaprobadas: " + promD + "\nPromedio general: " + F(notas.Average());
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
