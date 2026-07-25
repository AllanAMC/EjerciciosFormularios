using System;
using System.Windows.Forms;

namespace Ejercicio16;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Agregar(object? sender, EventArgs e)
    {
        string texto = txtCaracter.Text.Trim();
        if (texto.Length != 1)
        {
            MessageBox.Show("Ingrese solamente un carácter.");
            return;
        }
        char caracter = char.ToLower(texto[0]);
        txtHistorial.AppendText("Ingresado: " + caracter + Environment.NewLine);
        if ("aeiou".Contains(caracter))
        {
            lblResultado.Text = "La primera vocal ingresada fue: " + caracter;
            btnAgregar.Enabled = false;
        }
        else
            lblResultado.Text = "Todavía no se ha ingresado una vocal.";
        txtCaracter.Clear();
        txtCaracter.Focus();
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        txtCaracter.Clear();
        txtHistorial.Clear();
        lblResultado.Text = "";
        btnAgregar.Enabled = true;
        txtCaracter.Focus();
    }
}
