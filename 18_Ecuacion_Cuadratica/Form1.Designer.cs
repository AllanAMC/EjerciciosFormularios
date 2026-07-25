#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio18;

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
        this.txtA = new TextBox();
        this.lblTexto2 = new Label();
        this.txtB = new TextBox();
        this.lblTexto3 = new Label();
        this.txtC = new TextBox();
        this.btnAccion1 = new Button();
        this.lblResultado = new Label();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "18. Ecuación cuadrática";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 85);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Coeficiente a:";

        // txtA
        this.txtA.Location = new Point(230, 85);
        this.txtA.Name = "txtA";
        this.txtA.Size = new Size(190, 34);
        this.txtA.TabIndex = 2;

        // lblTexto2
        this.lblTexto2.AutoSize = true;
        this.lblTexto2.Location = new Point(30, 130);
        this.lblTexto2.Name = "lblTexto2";
        this.lblTexto2.TabIndex = 3;
        this.lblTexto2.Text = "Coeficiente b:";

        // txtB
        this.txtB.Location = new Point(230, 130);
        this.txtB.Name = "txtB";
        this.txtB.Size = new Size(190, 34);
        this.txtB.TabIndex = 4;

        // lblTexto3
        this.lblTexto3.AutoSize = true;
        this.lblTexto3.Location = new Point(30, 175);
        this.lblTexto3.Name = "lblTexto3";
        this.lblTexto3.TabIndex = 5;
        this.lblTexto3.Text = "Coeficiente c:";

        // txtC
        this.txtC.Location = new Point(230, 175);
        this.txtC.Name = "txtC";
        this.txtC.Size = new Size(190, 34);
        this.txtC.TabIndex = 6;

        // btnAccion1
        this.btnAccion1.Location = new Point(230, 230);
        this.btnAccion1.Name = "btnAccion1";
        this.btnAccion1.Size = new Size(150, 38);
        this.btnAccion1.TabIndex = 7;
        this.btnAccion1.Text = "Resolver";
        this.btnAccion1.UseVisualStyleBackColor = true;
        this.btnAccion1.Click += Calcular;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(70, 295);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(640, 150);
        this.lblResultado.TabIndex = 8;

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Ecuación cuadrática";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtA);
        this.Controls.Add(this.lblTexto2);
        this.Controls.Add(this.txtB);
        this.Controls.Add(this.lblTexto3);
        this.Controls.Add(this.txtC);
        this.Controls.Add(this.btnAccion1);
        this.Controls.Add(this.lblResultado);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtA = null!;
    private Label lblTexto2 = null!;
    private TextBox txtB = null!;
    private Label lblTexto3 = null!;
    private TextBox txtC = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
