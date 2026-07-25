#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio20;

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
        this.txtNumero = new TextBox();
        this.btnProcesar = new Button();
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
        this.lblTitulo.Text = "20. Cubo y raíz cuadrada";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 85);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Ingrese un número (0 termina):";

        // txtNumero
        this.txtNumero.Location = new Point(300, 85);
        this.txtNumero.Name = "txtNumero";
        this.txtNumero.Size = new Size(140, 34);
        this.txtNumero.TabIndex = 2;

        // btnProcesar
        this.btnProcesar.Location = new Point(470, 81);
        this.btnProcesar.Name = "btnProcesar";
        this.btnProcesar.Size = new Size(130, 38);
        this.btnProcesar.TabIndex = 3;
        this.btnProcesar.Text = "Procesar";
        this.btnProcesar.UseVisualStyleBackColor = true;
        this.btnProcesar.Click += Procesar;

        // btnAccion2
        this.btnAccion2.Location = new Point(470, 130);
        this.btnAccion2.Name = "btnAccion2";
        this.btnAccion2.Size = new Size(130, 38);
        this.btnAccion2.TabIndex = 4;
        this.btnAccion2.Text = "Reiniciar";
        this.btnAccion2.UseVisualStyleBackColor = true;
        this.btnAccion2.Click += Reiniciar;

        // lblEstado
        this.lblEstado.BackColor = Color.White;
        this.lblEstado.BorderStyle = BorderStyle.FixedSingle;
        this.lblEstado.Location = new Point(190, 145);
        this.lblEstado.Name = "lblEstado";
        this.lblEstado.Padding = new Padding(10);
        this.lblEstado.Size = new Size(400, 65);
        this.lblEstado.TabIndex = 5;

        // txtHistorial
        this.txtHistorial.Location = new Point(70, 230);
        this.txtHistorial.Multiline = true;
        this.txtHistorial.Name = "txtHistorial";
        this.txtHistorial.ScrollBars = ScrollBars.Vertical;
        this.txtHistorial.Size = new Size(640, 250);
        this.txtHistorial.TabIndex = 6;

        // Propiedades iniciales
        this.txtHistorial.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Cubo y raíz cuadrada";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtNumero);
        this.Controls.Add(this.btnProcesar);
        this.Controls.Add(this.btnAccion2);
        this.Controls.Add(this.lblEstado);
        this.Controls.Add(this.txtHistorial);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtNumero = null!;
    private Button btnProcesar = null!;
    private Button btnAccion2 = null!;
    private Label lblEstado = null!;
    private TextBox txtHistorial = null!;
}
