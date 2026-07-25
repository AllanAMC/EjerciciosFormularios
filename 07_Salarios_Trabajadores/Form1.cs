using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio07;

public partial class Form1 : Form
{
    private int cantidad;
    private int actual;
    private double total;

    public Form1()
    {
        InitializeComponent();
    }

    private void Iniciar(object? sender, EventArgs e)
    {
        if (!LeerInt(txtCantidad, "cantidad de trabajadores", out cantidad))
        {
            return;
        }
        if (cantidad <= 0)
        {
            MessageBox.Show("La cantidad debe ser mayor que cero.");
            return;
        }
        actual = 0;
        total = 0;
        txtLista.Clear();
        btnAgregar.Enabled = true;
        lblEstado.Text = "Ingrese los datos del trabajador 1 de " + cantidad + ".";
    }

    private void Agregar(object? sender, EventArgs e)
    {
        double horas, tarifa;
        if (!LeerDouble(txtHoras, "horas", out horas) || !LeerDouble(txtTarifa, "tarifa", out tarifa))
        {
            return;
        }
        if (horas < 0 || tarifa < 0)
        {
            MessageBox.Show("No se permiten valores negativos.");
            return;
        }
        actual++;
        double salario = horas * tarifa;
        total = total + salario;
        txtLista.AppendText("Trabajador " + actual + ": salario " + F(salario) + Environment.NewLine);
        txtHoras.Clear();
        txtTarifa.Clear();
        txtHoras.Focus();
        if (actual >= cantidad)
        {
            btnAgregar.Enabled = false;
            lblEstado.Text = "Proceso terminado. Suma de salarios: " + F(total);
        }
        else
            lblEstado.Text = "Ingrese los datos del trabajador " + (actual + 1) + " de " + cantidad + ".";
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

    private string F(double numero)
    {
        return numero.ToString("0.##");
    }
}
