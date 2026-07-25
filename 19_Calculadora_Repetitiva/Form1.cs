using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio19;

public partial class Form1 : Form
{
    private int proceso;

    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double a, b;
        if (!LeerDouble(txtNumero1, "primer número", out a) || !LeerDouble(txtNumero2, "segundo número", out b))
        {
            return;
        }
        proceso++;
        txtHistorial.AppendText("PROCESO " + proceso + Environment.NewLine);
        txtHistorial.AppendText("Suma: " + F(a + b) + Environment.NewLine);
        txtHistorial.AppendText("Resta: " + F(a - b) + Environment.NewLine);
        txtHistorial.AppendText("Multiplicación: " + F(a * b) + Environment.NewLine);
        txtHistorial.AppendText(b == 0 ? "División: no se puede dividir entre cero" + Environment.NewLine : "División: " + F(a / b) + Environment.NewLine);
        txtHistorial.AppendText(Environment.NewLine);
        txtNumero1.Clear();
        txtNumero2.Clear();
        txtNumero1.Focus();
        if (proceso >= 10)
        {
            btnCalcular.Enabled = false;
            lblEstado.Text = "Final del proceso: se completaron 10 operaciones.";
        }
        else
        {
            lblEstado.Text = "Proceso " + (proceso + 1) + " de 10.";
        }
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        proceso = 0;
        txtHistorial.Clear();
        txtNumero1.Clear();
        txtNumero2.Clear();
        btnCalcular.Enabled = true;
        lblEstado.Text = "Proceso 1 de 10.";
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
