#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio27;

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
        this.lblTexto2 = new Label();
        this.lblTexto3 = new Label();
        this.txtEgreso = new TextBox();
        this.btnAgregar = new Button();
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
        this.lblTitulo.Text = "27. Control de caja";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 75);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Caja inicial:";

        // lblTexto2
        this.lblTexto2.AutoSize = true;
        this.lblTexto2.Location = new Point(230, 75);
        this.lblTexto2.Name = "lblTexto2";
        this.lblTexto2.TabIndex = 2;
        this.lblTexto2.Text = "371";

        // lblTexto3
        this.lblTexto3.AutoSize = true;
        this.lblTexto3.Location = new Point(30, 120);
        this.lblTexto3.Name = "lblTexto3";
        this.lblTexto3.TabIndex = 3;
        this.lblTexto3.Text = "Egreso (-1 termina):";

        // txtEgreso
        this.txtEgreso.Location = new Point(230, 120);
        this.txtEgreso.Name = "txtEgreso";
        this.txtEgreso.Size = new Size(140, 34);
        this.txtEgreso.TabIndex = 4;

        // btnAgregar
        this.btnAgregar.Location = new Point(400, 116);
        this.btnAgregar.Name = "btnAgregar";
        this.btnAgregar.Size = new Size(140, 38);
        this.btnAgregar.TabIndex = 5;
        this.btnAgregar.Text = "Registrar";
        this.btnAgregar.UseVisualStyleBackColor = true;
        this.btnAgregar.Click += Registrar;

        // btnAccion2
        this.btnAccion2.Location = new Point(560, 116);
        this.btnAccion2.Name = "btnAccion2";
        this.btnAccion2.Size = new Size(120, 38);
        this.btnAccion2.TabIndex = 6;
        this.btnAccion2.Text = "Reiniciar";
        this.btnAccion2.UseVisualStyleBackColor = true;
        this.btnAccion2.Click += Reiniciar;

        // lblEstado
        this.lblEstado.BackColor = Color.White;
        this.lblEstado.BorderStyle = BorderStyle.FixedSingle;
        this.lblEstado.Location = new Point(110, 180);
        this.lblEstado.Name = "lblEstado";
        this.lblEstado.Padding = new Padding(10);
        this.lblEstado.Size = new Size(560, 75);
        this.lblEstado.TabIndex = 7;

        // txtHistorial
        this.txtHistorial.Location = new Point(70, 275);
        this.txtHistorial.Multiline = true;
        this.txtHistorial.Name = "txtHistorial";
        this.txtHistorial.ScrollBars = ScrollBars.Vertical;
        this.txtHistorial.Size = new Size(640, 210);
        this.txtHistorial.TabIndex = 8;

        // Propiedades iniciales
        this.txtHistorial.ReadOnly = true;
        this.lblEstado.Text = "Total de egresos: 0\nSaldo en caja: 371";

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Control de caja";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.lblTexto2);
        this.Controls.Add(this.lblTexto3);
        this.Controls.Add(this.txtEgreso);
        this.Controls.Add(this.btnAgregar);
        this.Controls.Add(this.btnAccion2);
        this.Controls.Add(this.lblEstado);
        this.Controls.Add(this.txtHistorial);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private Label lblTexto2 = null!;
    private Label lblTexto3 = null!;
    private TextBox txtEgreso = null!;
    private Button btnAgregar = null!;
    private Button btnAccion2 = null!;
    private Label lblEstado = null!;
    private TextBox txtHistorial = null!;
}
