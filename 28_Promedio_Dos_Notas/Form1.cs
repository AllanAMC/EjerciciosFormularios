using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio28;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double nota1, nota2;
        if (!LeerDouble(txtNota1, "primera nota", out nota1) || !LeerDouble(txtNota2, "segunda nota", out nota2))
        {
            return;
        }
        if (nota1 < 0 || nota1 > 20 || nota2 < 0 || nota2 > 20)
        {
            MessageBox.Show("Las notas deben estar en la escala de 0 a 20.");
            return;
        }
        double promedio = (nota1 + nota2) / 2;
        lblResultado.Text = "Promedio: " + F(promedio) + "\nResultado: " + (promedio >= 10.5 ? "APROBADO" : "DESAPROBADO");
    }

    private bool LeerDouble(TextBox caja, string nombre, out double valor)
    {
        string texto = caja.Text.Trim().Replace(',', '.');
        if (!double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor))
        {
            MessageBox.Show("Ingrese un valor numérico válido para " + nombre + ".", "Dato incorrecto");
            caja.Focus();
            return false;
        }
        return true;
    }

    private string F(double numero)
    {
        return numero.ToString("0.##");
    }
}
