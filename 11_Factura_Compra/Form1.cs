using System;
using System.Globalization;
using System.Windows.Forms;

namespace Ejercicio11;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(object? sender, EventArgs e)
    {
        double precio;
        int cantidad;
        if (!LeerDouble(txtPrecio, "precio", out precio) || !LeerInt(txtCantidad, "cantidad", out cantidad))
        {
            return;
        }
        if (precio < 0 || cantidad <= 0)
        {
            MessageBox.Show("El precio no puede ser negativo y la cantidad debe ser mayor que cero.");
            return;
        }
        double venta = precio * cantidad;
        double iva = Math.Round(venta * 0.15, 2);
        double bruto = venta + iva;
        double descuento = bruto >= 50 ? Math.Round(bruto * 0.05, 2) : 0;
        double total = bruto - descuento;
        lblResultado.Text = "Precio de venta: " + F(venta) + "\nIVA (15%): " + F(iva) + "\nPrecio bruto: " + F(bruto) +
            "\nDescuento: " + F(descuento) + "\nTotal a pagar: " + F(total);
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
