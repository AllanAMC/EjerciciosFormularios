using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio20;

public partial class Form1 : Form
{
    private int proceso;

    public Form1()
    {
        InitializeComponent();
    }

    private void Procesar(object? sender, EventArgs e)
    {
        double numero;
        if (!LeerDouble(txtNumero, "número", out numero))
        {
            return;
        }
        proceso++;
        if (numero == 0)
        {
            lblEstado.Text = "FINAL DEL PROCESO";
            btnProcesar.Enabled = false;
            return;
        }
        txtHistorial.AppendText("PROCESO " + proceso + ": número " + F(numero) + Environment.NewLine);
        txtHistorial.AppendText("Cubo: " + F(Math.Pow(numero, 3)) + Environment.NewLine);
        txtHistorial.AppendText(numero < 0 ? "Raíz cuadrada: no es real" + Environment.NewLine + Environment.NewLine : "Raíz cuadrada: " + F(Math.Sqrt(numero)) + Environment.NewLine + Environment.NewLine);
        lblEstado.Text = "Procesos realizados: " + proceso;
        txtNumero.Clear();
        txtNumero.Focus();
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        proceso = 0;
        txtHistorial.Clear();
        txtNumero.Clear();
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
