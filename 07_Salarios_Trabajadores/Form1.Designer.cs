#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio07;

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
        txtCantidad = new TextBox();
        btnAccion1 = new Button();
        lblTexto2 = new Label();
        txtHoras = new TextBox();
        lblTexto3 = new Label();
        txtTarifa = new TextBox();
        btnAgregar = new Button();
        lblEstado = new Label();
        txtLista = new TextBox();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitulo.Location = new Point(30, 20);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(565, 46);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "07. Salarios de varios trabajadores";
        // 
        // lblTexto1
        // 
        lblTexto1.AutoSize = true;
        lblTexto1.Location = new Point(30, 80);
        lblTexto1.Name = "lblTexto1";
        lblTexto1.Size = new Size(237, 28);
        lblTexto1.TabIndex = 1;
        lblTexto1.Text = "Cantidad de trabajadores:";
        // 
        // txtCantidad
        // 
        txtCantidad.Location = new Point(270, 80);
        txtCantidad.Name = "txtCantidad";
        txtCantidad.Size = new Size(100, 34);
        txtCantidad.TabIndex = 2;
        // 
        // btnAccion1
        // 
        btnAccion1.Location = new Point(390, 76);
        btnAccion1.Name = "btnAccion1";
        btnAccion1.Size = new Size(110, 38);
        btnAccion1.TabIndex = 3;
        btnAccion1.Text = "Iniciar";
        btnAccion1.UseVisualStyleBackColor = true;
        btnAccion1.Click += Iniciar;
        // 
        // lblTexto2
        // 
        lblTexto2.AutoSize = true;
        lblTexto2.Location = new Point(30, 130);
        lblTexto2.Name = "lblTexto2";
        lblTexto2.Size = new Size(163, 28);
        lblTexto2.TabIndex = 4;
        lblTexto2.Text = "Horas trabajadas:";
        // 
        // txtHoras
        // 
        txtHoras.Location = new Point(230, 130);
        txtHoras.Name = "txtHoras";
        txtHoras.Size = new Size(140, 34);
        txtHoras.TabIndex = 5;
        // 
        // lblTexto3
        // 
        lblTexto3.AutoSize = true;
        lblTexto3.Location = new Point(30, 175);
        lblTexto3.Name = "lblTexto3";
        lblTexto3.Size = new Size(62, 28);
        lblTexto3.TabIndex = 6;
        lblTexto3.Text = "Tarifa:";
        // 
        // txtTarifa
        // 
        txtTarifa.Location = new Point(230, 175);
        txtTarifa.Name = "txtTarifa";
        txtTarifa.Size = new Size(140, 34);
        txtTarifa.TabIndex = 7;
        // 
        // btnAgregar
        // 
        btnAgregar.Enabled = false;
        btnAgregar.Location = new Point(390, 150);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(190, 38);
        btnAgregar.TabIndex = 8;
        btnAgregar.Text = "Agregar trabajador";
        btnAgregar.UseVisualStyleBackColor = true;
        btnAgregar.Click += Agregar;
        // 
        // lblEstado
        // 
        lblEstado.BackColor = Color.White;
        lblEstado.BorderStyle = BorderStyle.FixedSingle;
        lblEstado.Location = new Point(147, 229);
        lblEstado.Name = "lblEstado";
        lblEstado.Padding = new Padding(10);
        lblEstado.Size = new Size(340, 65);
        lblEstado.TabIndex = 9;
        // 
        // txtLista
        // 
        txtLista.Location = new Point(47, 321);
        txtLista.Multiline = true;
        txtLista.Name = "txtLista";
        txtLista.ReadOnly = true;
        txtLista.ScrollBars = ScrollBars.Vertical;
        txtLista.Size = new Size(626, 174);
        txtLista.TabIndex = 10;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(11F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(780, 560);
        Controls.Add(lblTitulo);
        Controls.Add(lblTexto1);
        Controls.Add(txtCantidad);
        Controls.Add(btnAccion1);
        Controls.Add(lblTexto2);
        Controls.Add(txtHoras);
        Controls.Add(lblTexto3);
        Controls.Add(txtTarifa);
        Controls.Add(btnAgregar);
        Controls.Add(lblEstado);
        Controls.Add(txtLista);
        Font = new Font("Segoe UI", 10F);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Salarios de varios trabajadores";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private TextBox txtCantidad = null!;
    private Button btnAccion1 = null!;
    private Label lblTexto2 = null!;
    private TextBox txtHoras = null!;
    private Label lblTexto3 = null!;
    private TextBox txtTarifa = null!;
    private Button btnAgregar = null!;
    private Label lblEstado = null!;
    private TextBox txtLista = null!;
}
