using System;
using System.Windows.Forms;

namespace Ejercicio29;

public partial class Form1 : Form
{
    private int contador;
    private int futbol;
    private int basquet;
    private int voley;
    private int ajedrez;

    public Form1()
    {
        InitializeComponent();
        MostrarConteo();
    }

    private void Agregar(object? sender, EventArgs e)
    {
        contador++;
        string deporte = cboDeporte.Text;
        if (deporte == "Fútbol")
        {
            futbol++;
        }
        else if (deporte == "Básquet")
        {
            basquet++;
        }
        else if (deporte == "Vóley")
        {
            voley++;
        }
        else if (deporte == "Ajedrez")
        {
            ajedrez++;
        }
        txtHistorial.AppendText("Alumno " + contador + ": " + deporte + Environment.NewLine);
        MostrarConteo();
        if (contador >= 10)
        {
            btnAgregar.Enabled = false;
        }
    }

    private void MostrarConteo()
    {
        lblResultado.Text = "Alumnos registrados: " + contador + " de 10\nFútbol: " + futbol + "    Básquet: " + basquet +
            "    Vóley: " + voley + "    Ajedrez: " + ajedrez;
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        contador = futbol = basquet = voley = ajedrez = 0;
        txtHistorial.Clear();
        btnAgregar.Enabled = true;
        MostrarConteo();
    }
}
