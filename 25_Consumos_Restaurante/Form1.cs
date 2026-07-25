using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio25;

public partial class Form1 : Form
{
    private int contador;
    private double total;

    public Form1()
    {
        InitializeComponent();
    }

    private void Agregar(object? sender, EventArgs e)
    {
        double consumo;
        if (!LeerDouble(txtConsumo, "consumo", out consumo))
        {
            return;
        }
        if (consumo < 0)
        {
            MessageBox.Show("El consumo no puede ser negativo.");
            return;
        }
        contador++;
        double descuento = consumo > 130 ? consumo * 0.15 : 0;
        double neto = consumo - descuento;
        total = total + neto;
        txtHistorial.AppendText("Cliente " + contador + ": consumo " + F(consumo) + ", descuento " + F(descuento) + ", neto " + F(neto) + Environment.NewLine);
        txtConsumo.Clear();
        txtConsumo.Focus();
        if (contador >= 130)
        {
            btnAgregar.Enabled = false;
            lblEstado.Text = "FIN DEL PROCESO. Total de los 130 consumos: " + F(total);
        }
        else
            lblEstado.Text = "Cliente " + (contador + 1) + " de 130. Total acumulado: " + F(total);
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        contador = 0;
        total = 0;
        txtConsumo.Clear();
        txtHistorial.Clear();
        btnAgregar.Enabled = true;
        lblEstado.Text = "Cliente 1 de 130. Si el consumo supera 130, recibe 15% de descuento.";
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
