using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio30;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Comprobar(object? sender, EventArgs e)
    {
        bool correcto = txtClave1.Text.Trim().ToLower() == "tienes" &&
            txtClave2.Text.Trim().ToLower() == "que ser" &&
            txtClave3.Text.Trim().ToLower() == "invitado" &&
            txtClave4.Text.Trim().ToLower() == "para" &&
            txtClave5.Text.Trim().ToLower() == "ingresar";
        lblResultado.Text = correcto ? "BIENVENIDO A LA FIESTA" : "TE EQUIVOCASTE DE FIESTA";
        lblResultado.ForeColor = correcto ? Color.DarkGreen : Color.DarkRed;
    }
}
