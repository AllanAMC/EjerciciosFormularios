#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio30;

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
        this.txtClave1 = new TextBox();
        this.lblTexto2 = new Label();
        this.txtClave2 = new TextBox();
        this.lblTexto3 = new Label();
        this.txtClave3 = new TextBox();
        this.lblTexto4 = new Label();
        this.txtClave4 = new TextBox();
        this.lblTexto5 = new Label();
        this.txtClave5 = new TextBox();
        this.btnAccion1 = new Button();
        this.lblResultado = new Label();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "30. Control de acceso a una fiesta";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 75);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Primera clave:";

        // txtClave1
        this.txtClave1.Location = new Point(230, 75);
        this.txtClave1.Name = "txtClave1";
        this.txtClave1.Size = new Size(190, 34);
        this.txtClave1.TabIndex = 2;

        // lblTexto2
        this.lblTexto2.AutoSize = true;
        this.lblTexto2.Location = new Point(30, 115);
        this.lblTexto2.Name = "lblTexto2";
        this.lblTexto2.TabIndex = 3;
        this.lblTexto2.Text = "Segunda clave:";

        // txtClave2
        this.txtClave2.Location = new Point(230, 115);
        this.txtClave2.Name = "txtClave2";
        this.txtClave2.Size = new Size(190, 34);
        this.txtClave2.TabIndex = 4;

        // lblTexto3
        this.lblTexto3.AutoSize = true;
        this.lblTexto3.Location = new Point(30, 155);
        this.lblTexto3.Name = "lblTexto3";
        this.lblTexto3.TabIndex = 5;
        this.lblTexto3.Text = "Tercera clave:";

        // txtClave3
        this.txtClave3.Location = new Point(230, 155);
        this.txtClave3.Name = "txtClave3";
        this.txtClave3.Size = new Size(190, 34);
        this.txtClave3.TabIndex = 6;

        // lblTexto4
        this.lblTexto4.AutoSize = true;
        this.lblTexto4.Location = new Point(30, 195);
        this.lblTexto4.Name = "lblTexto4";
        this.lblTexto4.TabIndex = 7;
        this.lblTexto4.Text = "Cuarta clave:";

        // txtClave4
        this.txtClave4.Location = new Point(230, 195);
        this.txtClave4.Name = "txtClave4";
        this.txtClave4.Size = new Size(190, 34);
        this.txtClave4.TabIndex = 8;

        // lblTexto5
        this.lblTexto5.AutoSize = true;
        this.lblTexto5.Location = new Point(30, 235);
        this.lblTexto5.Name = "lblTexto5";
        this.lblTexto5.TabIndex = 9;
        this.lblTexto5.Text = "Quinta clave:";

        // txtClave5
        this.txtClave5.Location = new Point(230, 235);
        this.txtClave5.Name = "txtClave5";
        this.txtClave5.Size = new Size(190, 34);
        this.txtClave5.TabIndex = 10;

        // btnAccion1
        this.btnAccion1.Location = new Point(230, 290);
        this.btnAccion1.Name = "btnAccion1";
        this.btnAccion1.Size = new Size(190, 38);
        this.btnAccion1.TabIndex = 11;
        this.btnAccion1.Text = "Comprobar acceso";
        this.btnAccion1.UseVisualStyleBackColor = true;
        this.btnAccion1.Click += Comprobar;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(110, 355);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(560, 100);
        this.lblResultado.TabIndex = 12;

        this.AutoScaleDimensions = new SizeF(11F, 28F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.AutoScroll = false;
        this.BackColor = Color.WhiteSmoke;
        this.ClientSize = new Size(780, 560);
        this.Font = new Font("Segoe UI", 10F);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Control de acceso a una fiesta";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.txtClave1);
        this.Controls.Add(this.lblTexto2);
        this.Controls.Add(this.txtClave2);
        this.Controls.Add(this.lblTexto3);
        this.Controls.Add(this.txtClave3);
        this.Controls.Add(this.lblTexto4);
        this.Controls.Add(this.txtClave4);
        this.Controls.Add(this.lblTexto5);
        this.Controls.Add(this.txtClave5);
        this.Controls.Add(this.btnAccion1);
        this.Controls.Add(this.lblResultado);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtClave1 = null!;
    private Label lblTexto2 = null!;
    private TextBox txtClave2 = null!;
    private Label lblTexto3 = null!;
    private TextBox txtClave3 = null!;
    private Label lblTexto4 = null!;
    private TextBox txtClave4 = null!;
    private Label lblTexto5 = null!;
    private TextBox txtClave5 = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
