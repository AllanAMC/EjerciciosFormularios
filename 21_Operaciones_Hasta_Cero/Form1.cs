using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio21;

public partial class Form1 : Form
{
    private int proceso;

    public Form1()
    {
        InitializeComponent();
    }

    private void Procesar(object? sender, EventArgs e)
    {
        double a;
        if (!LeerDouble(txtNumero1, "primer número", out a))
        {
            return;
        }
        if (a == 0)
        {
            lblEstado.Text = "FINAL DEL PROCESO";
            btnProcesar.Enabled = false;
            return;
        }
        double b;
        if (!LeerDouble(txtNumero2, "segundo número", out b))
        {
            return;
        }
        proceso++;
        txtHistorial.AppendText("PROCESO " + proceso + Environment.NewLine + "Suma: " + F(a + b) + Environment.NewLine +
            "Resta: " + F(a - b) + Environment.NewLine + "Multiplicación: " + F(a * b) + Environment.NewLine);
        txtHistorial.AppendText(b == 0 ? "División: no se puede dividir entre cero" + Environment.NewLine + Environment.NewLine : "División: " + F(a / b) + Environment.NewLine + Environment.NewLine);
        lblEstado.Text = "Procesos realizados: " + proceso;
        txtNumero1.Clear();
        txtNumero2.Clear();
        txtNumero1.Focus();
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        proceso = 0;
        txtHistorial.Clear();
        txtNumero1.Clear();
        txtNumero2.Clear();
        lblEstado.Text = "";
        btnProcesar.Enabled = true;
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
