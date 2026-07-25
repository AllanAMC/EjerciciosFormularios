#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio04;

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
        this.txtSegundos = new TextBox();
        this.btnAccion1 = new Button();
        this.lblResultado = new Label();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "04. Convertidor de segundos";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 90);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Tiempo en segundos:";

        // txtSegundos
        this.txtSegundos.Location = new Point(230, 90);
        this.txtSegundos.Name = "txtSegundos";
        this.txtSegundos.Size = new Size(190, 27);
        this.txtSegundos.TabIndex = 2;

        // btnAccion1
        this.btnAccion1.Location = new Point(230, 145);
        this.btnAccion1.Name = "btnAccion1";
        this.btnAccion1.Size = new Size(150, 38);
        this.btnAccion1.TabIndex = 3;
        this.btnAccion1.Text = "Convertir";
        this.btnAccion1.UseVisualStyleBackColor = true;
        this.btnAccion1.Click += Calcular;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(30, 215);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(680, 120);
        this.lblResultado.TabIndex = 4;

        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Convertidor de segundos";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtSegundos);
        this.Controls.Add(this.btnAccion1);
        this.Controls.Add(this.lblResultado);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtSegundos = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
