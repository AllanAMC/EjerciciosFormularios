using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio27;

public partial class Form1 : Form
{
    private double totalEgresos;
    private int contador;
    private const double CajaInicial = 371;

    public Form1()
    {
        InitializeComponent();
    }

    private void Registrar(object? sender, EventArgs e)
    {
        double egreso;
        if (!LeerDouble(txtEgreso, "egreso", out egreso))
        {
            return;
        }
        if (egreso == -1)
        {
            btnAgregar.Enabled = false;
            lblEstado.Text = "PROCESO TERMINADO\nTotal de egresos: " + F(totalEgresos) + "    Saldo en caja: " + F(CajaInicial - totalEgresos);
            return;
        }
        if (egreso < 0)
        {
            MessageBox.Show("El egreso no puede ser negativo. Use -1 solamente para terminar.");
            return;
        }
        contador++;
        totalEgresos = totalEgresos + egreso;
        txtHistorial.AppendText("Egreso " + contador + ": " + F(egreso) + Environment.NewLine);
        lblEstado.Text = "Total de egresos: " + F(totalEgresos) + "\nSaldo en caja: " + F(CajaInicial - totalEgresos);
        txtEgreso.Clear();
        txtEgreso.Focus();
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        contador = 0;
        totalEgresos = 0;
        txtEgreso.Clear();
        txtHistorial.Clear();
        btnAgregar.Enabled = true;
        lblEstado.Text = "Total de egresos: 0\nSaldo en caja: 371";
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
