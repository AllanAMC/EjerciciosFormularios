#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio28;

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
        this.txtNota1 = new TextBox();
        this.lblTexto2 = new Label();
        this.txtNota2 = new TextBox();
        this.btnAccion1 = new Button();
        this.lblResultado = new Label();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "28. Promedio de dos notas";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 90);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Primera nota:";

        // txtNota1
        this.txtNota1.Location = new Point(230, 90);
        this.txtNota1.Name = "txtNota1";
        this.txtNota1.Size = new Size(190, 34);
        this.txtNota1.TabIndex = 2;

        // lblTexto2
        this.lblTexto2.AutoSize = true;
        this.lblTexto2.Location = new Point(30, 135);
        this.lblTexto2.Name = "lblTexto2";
        this.lblTexto2.TabIndex = 3;
        this.lblTexto2.Text = "Segunda nota:";

        // txtNota2
        this.txtNota2.Location = new Point(230, 135);
        this.txtNota2.Name = "txtNota2";
        this.txtNota2.Size = new Size(190, 34);
        this.txtNota2.TabIndex = 4;

        // btnAccion1
        this.btnAccion1.Location = new Point(230, 190);
        this.btnAccion1.Name = "btnAccion1";
        this.btnAccion1.Size = new Size(180, 38);
        this.btnAccion1.TabIndex = 5;
        this.btnAccion1.Text = "Calcular promedio";
        this.btnAccion1.UseVisualStyleBackColor = true;
        this.btnAccion1.Click += Calcular;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(110, 255);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(560, 120);
        this.lblResultado.TabIndex = 6;

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Promedio de dos notas";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtNota1);
        this.Controls.Add(this.lblTexto2);
        this.Controls.Add(this.txtNota2);
        this.Controls.Add(this.btnAccion1);
        this.Controls.Add(this.lblResultado);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtNota1 = null!;
    private Label lblTexto2 = null!;
    private TextBox txtNota2 = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
