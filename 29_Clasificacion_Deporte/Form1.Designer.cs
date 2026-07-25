#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio29;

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
        this.cboDeporte = new ComboBox();
        this.btnAgregar = new Button();
        this.btnAccion2 = new Button();
        this.lblResultado = new Label();
        this.txtHistorial = new TextBox();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        this.lblTitulo.Location = new Point(30, 20);
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "29. Clasificación por deporte";

        // lblTexto1
        this.lblTexto1.AutoSize = true;
        this.lblTexto1.Location = new Point(30, 85);
        this.lblTexto1.Name = "lblTexto1";
        this.lblTexto1.TabIndex = 1;
        this.lblTexto1.Text = "Deporte del alumno:";

        // cboDeporte
        this.cboDeporte.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboDeporte.FormattingEnabled = true;
        this.cboDeporte.Items.AddRange(new object[] { "Fútbol", "Básquet", "Vóley", "Ajedrez" });
        this.cboDeporte.Location = new Point(230, 85);
        this.cboDeporte.Name = "cboDeporte";
        this.cboDeporte.Size = new Size(180, 34);
        this.cboDeporte.TabIndex = 2;
        this.cboDeporte.SelectedIndex = 0;

        // btnAgregar
        this.btnAgregar.Location = new Point(430, 81);
        this.btnAgregar.Name = "btnAgregar";
        this.btnAgregar.Size = new Size(180, 38);
        this.btnAgregar.TabIndex = 3;
        this.btnAgregar.Text = "Agregar alumno";
        this.btnAgregar.UseVisualStyleBackColor = true;
        this.btnAgregar.Click += Agregar;

        // btnAccion2
        this.btnAccion2.Location = new Point(620, 81);
        this.btnAccion2.Name = "btnAccion2";
        this.btnAccion2.Size = new Size(100, 38);
        this.btnAccion2.TabIndex = 4;
        this.btnAccion2.Text = "Reiniciar";
        this.btnAccion2.UseVisualStyleBackColor = true;
        this.btnAccion2.Click += Reiniciar;

        // lblResultado
        this.lblResultado.BackColor = Color.White;
        this.lblResultado.BorderStyle = BorderStyle.FixedSingle;
        this.lblResultado.Location = new Point(110, 140);
        this.lblResultado.Name = "lblResultado";
        this.lblResultado.Padding = new Padding(10);
        this.lblResultado.Size = new Size(560, 95);
        this.lblResultado.TabIndex = 5;

        // txtHistorial
        this.txtHistorial.Location = new Point(70, 255);
        this.txtHistorial.Multiline = true;
        this.txtHistorial.Name = "txtHistorial";
        this.txtHistorial.ScrollBars = ScrollBars.Vertical;
        this.txtHistorial.Size = new Size(640, 225);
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
        this.Text = "Clasificación por deporte";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTexto1);
        this.Controls.Add(this.cboDeporte);
        this.Controls.Add(this.btnAgregar);
        this.Controls.Add(this.btnAccion2);
        this.Controls.Add(this.lblResultado);
        this.Controls.Add(this.txtHistorial);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo = null!;
    private Label lblTexto1 = null!;
    private ComboBox cboDeporte = null!;
    private Button btnAgregar = null!;
    private Button btnAccion2 = null!;
    private Label lblResultado = null!;
    private TextBox txtHistorial = null!;
}
