#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio19;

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
        this.txtNumero1 = new TextBox();
        this.lblTexto2 = new Label();
        this.txtNumero2 = new TextBox();
        this.btnCalcular = new Button();
        this.btnAccion2 = new Button();
        this.lblEstado = new Label();
        this.txtHistorial = new TextBox();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "19. Calculadora repetitiva";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 80);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Primer número:";

        // txtNumero1
        this.txtNumero1.Location = new Point(220, 80);
        this.txtNumero1.Name = "txtNumero1";
        this.txtNumero1.Size = new Size(190, 34);
        this.txtNumero1.TabIndex = 2;

        // lblTexto2
        this.lblTexto2.AutoSize = true;
        this.lblTexto2.Location = new Point(30, 125);
        this.lblTexto2.Name = "lblTexto2";
        this.lblTexto2.TabIndex = 3;
        this.lblTexto2.Text = "Segundo número:";

        // txtNumero2
        this.txtNumero2.Location = new Point(220, 125);
        this.txtNumero2.Name = "txtNumero2";
        this.txtNumero2.Size = new Size(190, 34);
        this.txtNumero2.TabIndex = 4;

        // btnCalcular
        this.btnCalcular.Location = new Point(430, 100);
        this.btnCalcular.Name = "btnCalcular";
        this.btnCalcular.Size = new Size(180, 38);
        this.btnCalcular.TabIndex = 5;
        this.btnCalcular.Text = "Calcular proceso";
        this.btnCalcular.UseVisualStyleBackColor = true;
        this.btnCalcular.Click += Calcular;

        // btnAccion2
        this.btnAccion2.Location = new Point(430, 150);
        this.btnAccion2.Name = "btnAccion2";
        this.btnAccion2.Size = new Size(180, 38);
        this.btnAccion2.TabIndex = 6;
        this.btnAccion2.Text = "Reiniciar";
        this.btnAccion2.UseVisualStyleBackColor = true;
        this.btnAccion2.Click += Reiniciar;

        // lblEstado
        this.lblEstado.BackColor = Color.White;
        this.lblEstado.BorderStyle = BorderStyle.FixedSingle;
        this.lblEstado.Location = new Point(110, 195);
        this.lblEstado.Name = "lblEstado";
        this.lblEstado.Padding = new Padding(10);
        this.lblEstado.Size = new Size(560, 60);
        this.lblEstado.TabIndex = 7;

        // txtHistorial
        this.txtHistorial.Location = new Point(70, 275);
        this.txtHistorial.Multiline = true;
        this.txtHistorial.Name = "txtHistorial";
        this.txtHistorial.ScrollBars = ScrollBars.Vertical;
        this.txtHistorial.Size = new Size(640, 220);
        this.txtHistorial.TabIndex = 8;

        // Propiedades iniciales
        this.txtHistorial.ReadOnly = true;
        this.lblEstado.Text = "Proceso 1 de 10.";

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Calculadora repetitiva";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtNumero1);
        this.Controls.Add(this.lblTexto2);
        this.Controls.Add(this.txtNumero2);
        this.Controls.Add(this.btnCalcular);
        this.Controls.Add(this.btnAccion2);
        this.Controls.Add(this.lblEstado);
        this.Controls.Add(this.txtHistorial);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtNumero1 = null!;
    private Label lblTexto2 = null!;
    private TextBox txtNumero2 = null!;
    private Button btnCalcular = null!;
    private Button btnAccion2 = null!;
    private Label lblEstado = null!;
    private TextBox txtHistorial = null!;
}
