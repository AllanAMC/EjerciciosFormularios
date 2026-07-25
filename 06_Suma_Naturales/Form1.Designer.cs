#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio06;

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
        lblTitulo = new Label();
        lblTexto1 = new Label();
        txtN = new TextBox();
        btnAccion1 = new Button();
        lblResultado = new Label();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitulo.Location = new Point(30, 20);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(522, 46);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "06. Suma de números naturales";
        // 
        // lblTexto1
        // 
        lblTexto1.AutoSize = true;
        lblTexto1.Location = new Point(30, 90);
        lblTexto1.Name = "lblTexto1";
        lblTexto1.Size = new Size(108, 28);
        lblTexto1.TabIndex = 1;
        lblTexto1.Text = "Número N:";
        // 
        // txtN
        // 
        txtN.Location = new Point(230, 90);
        txtN.Name = "txtN";
        txtN.Size = new Size(190, 34);
        txtN.TabIndex = 2;
        // 
        // btnAccion1
        // 
        btnAccion1.Location = new Point(230, 145);
        btnAccion1.Name = "btnAccion1";
        btnAccion1.Size = new Size(150, 38);
        btnAccion1.TabIndex = 3;
        btnAccion1.Text = "Sumar de 1 a N";
        btnAccion1.UseVisualStyleBackColor = true;
        btnAccion1.Click += Calcular;
        // 
        // lblResultado
        // 
        lblResultado.BackColor = Color.White;
        lblResultado.BorderStyle = BorderStyle.FixedSingle;
        lblResultado.Location = new Point(114, 223);
        lblResultado.Name = "lblResultado";
        lblResultado.Padding = new Padding(10);
        lblResultado.Size = new Size(510, 120);
        lblResultado.TabIndex = 4;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(11F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(780, 560);
        Controls.Add(lblTitulo);
        Controls.Add(lblTexto1);
        Controls.Add(txtN);
        Controls.Add(btnAccion1);
        Controls.Add(lblResultado);
        Font = new Font("Segoe UI", 10F);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Suma de números naturales";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtN = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
