#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio12;

partial class Form1
{
    private IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTitulo = new Label();
        this.lblTexto1 = new Label();
        this.txtNumeros = new TextBox();
        this.btnAccion1 = new Button();
        this.lblResultado = new Label();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "12. Clasificación de 50 números";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 75);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Ingrese exactamente 50 números separados por espacios, comas o líneas:";

        // txtNumeros
        this.txtNumeros.Location = new Point(70, 110);
        this.txtNumeros.Multiline = true;
        this.txtNumeros.Name = "txtNumeros";
        this.txtNumeros.ScrollBars = ScrollBars.Vertical;
        this.txtNumeros.Size = new Size(640, 170);
        this.txtNumeros.TabIndex = 2;

        // btnAccion1
        this.btnAccion1.Location = new Point(290, 300);
        this.btnAccion1.Name = "btnAccion1";
        this.btnAccion1.Size = new Size(150, 38);
        this.btnAccion1.TabIndex = 3;
        this.btnAccion1.Text = "Clasificar";
        this.btnAccion1.UseVisualStyleBackColor = true;
        this.btnAccion1.Click += Calcular;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(70, 360);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(640, 135);
        this.lblResultado.TabIndex = 4;

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Clasificación de 50 números";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtNumeros);
        this.Controls.Add(this.btnAccion1);
        this.Controls.Add(this.lblResultado);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtNumeros = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
