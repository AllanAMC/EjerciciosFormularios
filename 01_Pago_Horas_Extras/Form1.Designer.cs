#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio01;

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
        txtHoras = new TextBox();
        lblTexto2 = new Label();
        txtTarifa = new TextBox();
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
        lblTitulo.Size = new Size(428, 46);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "01. Pago con horas extras";
        // 
        // lblTexto1
        // 
        lblTexto1.AutoSize = true;
        lblTexto1.Location = new Point(30, 85);
        lblTexto1.Name = "lblTexto1";
        lblTexto1.Size = new Size(163, 28);
        lblTexto1.TabIndex = 1;
        lblTexto1.Text = "Horas trabajadas:";
        // 
        // txtHoras
        // 
        txtHoras.Location = new Point(230, 85);
        txtHoras.Name = "txtHoras";
        txtHoras.Size = new Size(190, 34);
        txtHoras.TabIndex = 2;
        // 
        // lblTexto2
        // 
        lblTexto2.AutoSize = true;
        lblTexto2.Location = new Point(30, 130);
        lblTexto2.Name = "lblTexto2";
        lblTexto2.Size = new Size(143, 28);
        lblTexto2.TabIndex = 3;
        lblTexto2.Text = "Tarifa por hora:";
        // 
        // txtTarifa
        // 
        txtTarifa.Location = new Point(230, 130);
        txtTarifa.Name = "txtTarifa";
        txtTarifa.Size = new Size(190, 34);
        txtTarifa.TabIndex = 4;
        // 
        // btnAccion1
        // 
        btnAccion1.Location = new Point(230, 180);
        btnAccion1.Name = "btnAccion1";
        btnAccion1.Size = new Size(150, 38);
        btnAccion1.TabIndex = 5;
        btnAccion1.Text = "Calcular salario";
        btnAccion1.UseVisualStyleBackColor = true;
        btnAccion1.Click += Calcular;
        // 
        // lblResultado
        // 
        lblResultado.BackColor = Color.White;
        lblResultado.BorderStyle = BorderStyle.FixedSingle;
        lblResultado.Location = new Point(92, 255);
        lblResultado.Name = "lblResultado";
        lblResultado.Padding = new Padding(10);
        lblResultado.Size = new Size(559, 123);
        lblResultado.TabIndex = 6;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(11F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(780, 560);
        Controls.Add(lblTitulo);
        Controls.Add(lblTexto1);
        Controls.Add(txtHoras);
        Controls.Add(lblTexto2);
        Controls.Add(txtTarifa);
        Controls.Add(btnAccion1);
        Controls.Add(lblResultado);
        Font = new Font("Segoe UI", 10F);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Pago con horas extras";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtHoras = null!;
    private Label lblTexto2 = null!;
    private TextBox txtTarifa = null!;
    private Button btnAccion1 = null!;
    private Label lblResultado = null!;
}
