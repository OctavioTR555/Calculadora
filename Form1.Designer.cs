namespace Calculadora
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_Operacion = new Label();
            txtPantalla = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnLimpiar = new Button();
            btnBorrar = new Button();
            btnDivision = new Button();
            btnMultiplicacion = new Button();
            btnSiete = new Button();
            btnOcho = new Button();
            btnNueve = new Button();
            btnResta = new Button();
            btnSuma = new Button();
            btnSeis = new Button();
            btnCinco = new Button();
            btnCuatro = new Button();
            btnUno = new Button();
            btnDos = new Button();
            btnTres = new Button();
            btnIgual = new Button();
            btnDecimal = new Button();
            btnCero = new Button();
            btnCambiarSigno = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_Operacion
            // 
            lbl_Operacion.ForeColor = SystemColors.GrayText;
            lbl_Operacion.Location = new Point(0, 9);
            lbl_Operacion.Name = "lbl_Operacion";
            lbl_Operacion.Size = new Size(320, 25);
            lbl_Operacion.TabIndex = 0;
            lbl_Operacion.Text = "Listo para calcular";
            lbl_Operacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPantalla
            // 
            txtPantalla.Font = new Font("Segoe UI", 22F);
            txtPantalla.Location = new Point(8, 35);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.Size = new Size(320, 56);
            txtPantalla.TabIndex = 1;
            txtPantalla.Text = "0";
            txtPantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnLimpiar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBorrar, 1, 0);
            tableLayoutPanel1.Controls.Add(btnDivision, 2, 0);
            tableLayoutPanel1.Controls.Add(btnMultiplicacion, 3, 0);
            tableLayoutPanel1.Controls.Add(btnSiete, 0, 1);
            tableLayoutPanel1.Controls.Add(btnOcho, 1, 1);
            tableLayoutPanel1.Controls.Add(btnNueve, 2, 1);
            tableLayoutPanel1.Controls.Add(btnResta, 3, 1);
            tableLayoutPanel1.Controls.Add(btnSuma, 3, 2);
            tableLayoutPanel1.Controls.Add(btnSeis, 2, 2);
            tableLayoutPanel1.Controls.Add(btnCinco, 1, 2);
            tableLayoutPanel1.Controls.Add(btnCuatro, 0, 2);
            tableLayoutPanel1.Controls.Add(btnUno, 0, 3);
            tableLayoutPanel1.Controls.Add(btnDos, 1, 3);
            tableLayoutPanel1.Controls.Add(btnTres, 2, 3);
            tableLayoutPanel1.Controls.Add(btnIgual, 3, 3);
            tableLayoutPanel1.Controls.Add(btnDecimal, 2, 4);
            tableLayoutPanel1.Controls.Add(btnCero, 1, 4);
            tableLayoutPanel1.Controls.Add(btnCambiarSigno, 0, 4);
            tableLayoutPanel1.Location = new Point(8, 98);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(320, 350);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 10F);
            btnLimpiar.Location = new Point(3, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(71, 62);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "C";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Font = new Font("Segoe UI", 10F);
            btnBorrar.Location = new Point(83, 3);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(71, 62);
            btnBorrar.TabIndex = 0;
            btnBorrar.Text = "<-";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnDivision
            // 
            btnDivision.Font = new Font("Segoe UI", 10F);
            btnDivision.Location = new Point(163, 3);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(71, 62);
            btnDivision.TabIndex = 0;
            btnDivision.Tag = "/";
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = true;
            btnDivision.Click += BotonOperador_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.Font = new Font("Segoe UI", 10F);
            btnMultiplicacion.Location = new Point(243, 3);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(71, 62);
            btnMultiplicacion.TabIndex = 0;
            btnMultiplicacion.Tag = "*";
            btnMultiplicacion.Text = "x";
            btnMultiplicacion.UseVisualStyleBackColor = true;
            btnMultiplicacion.Click += BotonOperador_Click;
            // 
            // btnSiete
            // 
            btnSiete.Font = new Font("Segoe UI", 10F);
            btnSiete.Location = new Point(3, 73);
            btnSiete.Name = "btnSiete";
            btnSiete.Size = new Size(71, 62);
            btnSiete.TabIndex = 0;
            btnSiete.Text = "7";
            btnSiete.UseVisualStyleBackColor = true;
            btnSiete.Click += BotonDigito_Click;
            // 
            // btnOcho
            // 
            btnOcho.Font = new Font("Segoe UI", 10F);
            btnOcho.Location = new Point(83, 73);
            btnOcho.Name = "btnOcho";
            btnOcho.Size = new Size(71, 62);
            btnOcho.TabIndex = 0;
            btnOcho.Text = "8";
            btnOcho.UseVisualStyleBackColor = true;
            btnOcho.Click += BotonDigito_Click;
            // 
            // btnNueve
            // 
            btnNueve.Font = new Font("Segoe UI", 10F);
            btnNueve.Location = new Point(163, 73);
            btnNueve.Name = "btnNueve";
            btnNueve.Size = new Size(71, 62);
            btnNueve.TabIndex = 0;
            btnNueve.Text = "9";
            btnNueve.UseVisualStyleBackColor = true;
            btnNueve.Click += BotonDigito_Click;
            // 
            // btnResta
            // 
            btnResta.Font = new Font("Segoe UI", 10F);
            btnResta.Location = new Point(243, 73);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(71, 62);
            btnResta.TabIndex = 0;
            btnResta.Tag = "-";
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = true;
            btnResta.Click += BotonOperador_Click;
            // 
            // btnSuma
            // 
            btnSuma.Font = new Font("Segoe UI", 10F);
            btnSuma.Location = new Point(243, 143);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(71, 62);
            btnSuma.TabIndex = 0;
            btnSuma.Tag = "+";
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = true;
            btnSuma.Click += BotonOperador_Click;
            // 
            // btnSeis
            // 
            btnSeis.Font = new Font("Segoe UI", 10F);
            btnSeis.Location = new Point(163, 143);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(71, 62);
            btnSeis.TabIndex = 0;
            btnSeis.Text = "6";
            btnSeis.UseVisualStyleBackColor = true;
            btnSeis.Click += BotonDigito_Click;
            // 
            // btnCinco
            // 
            btnCinco.Font = new Font("Segoe UI", 10F);
            btnCinco.Location = new Point(83, 143);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(71, 62);
            btnCinco.TabIndex = 0;
            btnCinco.Text = "5";
            btnCinco.UseVisualStyleBackColor = true;
            btnCinco.Click += BotonDigito_Click;
            // 
            // btnCuatro
            // 
            btnCuatro.Font = new Font("Segoe UI", 10F);
            btnCuatro.Location = new Point(3, 143);
            btnCuatro.Name = "btnCuatro";
            btnCuatro.Size = new Size(71, 62);
            btnCuatro.TabIndex = 0;
            btnCuatro.Text = "4";
            btnCuatro.UseVisualStyleBackColor = true;
            btnCuatro.Click += BotonDigito_Click;
            // 
            // btnUno
            // 
            btnUno.Font = new Font("Segoe UI", 10F);
            btnUno.Location = new Point(3, 213);
            btnUno.Name = "btnUno";
            btnUno.Size = new Size(71, 62);
            btnUno.TabIndex = 0;
            btnUno.Text = "1";
            btnUno.UseVisualStyleBackColor = true;
            btnUno.Click += BotonDigito_Click;
            // 
            // btnDos
            // 
            btnDos.Font = new Font("Segoe UI", 10F);
            btnDos.Location = new Point(83, 213);
            btnDos.Name = "btnDos";
            btnDos.Size = new Size(71, 62);
            btnDos.TabIndex = 0;
            btnDos.Text = "2";
            btnDos.UseVisualStyleBackColor = true;
            btnDos.Click += BotonDigito_Click;
            // 
            // btnTres
            // 
            btnTres.Font = new Font("Segoe UI", 10F);
            btnTres.Location = new Point(163, 213);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(71, 62);
            btnTres.TabIndex = 0;
            btnTres.Text = "3";
            btnTres.UseVisualStyleBackColor = true;
            btnTres.Click += BotonDigito_Click;
            // 
            // btnIgual
            // 
            btnIgual.Font = new Font("Segoe UI", 10F);
            btnIgual.Location = new Point(243, 213);
            btnIgual.Name = "btnIgual";
            tableLayoutPanel1.SetRowSpan(btnIgual, 2);
            btnIgual.Size = new Size(71, 130);
            btnIgual.TabIndex = 0;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.Font = new Font("Segoe UI", 10F);
            btnDecimal.Location = new Point(163, 283);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(71, 62);
            btnDecimal.TabIndex = 0;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            btnDecimal.Click += BotonOperador_Click;
            // 
            // btnCero
            // 
            btnCero.Font = new Font("Segoe UI", 10F);
            btnCero.Location = new Point(83, 283);
            btnCero.Name = "btnCero";
            btnCero.Size = new Size(71, 62);
            btnCero.TabIndex = 0;
            btnCero.Text = "0";
            btnCero.UseVisualStyleBackColor = true;
            btnCero.Click += BotonDigito_Click;
            // 
            // btnCambiarSigno
            // 
            btnCambiarSigno.Font = new Font("Segoe UI", 10F);
            btnCambiarSigno.Location = new Point(3, 283);
            btnCambiarSigno.Name = "btnCambiarSigno";
            btnCambiarSigno.Size = new Size(71, 62);
            btnCambiarSigno.TabIndex = 0;
            btnCambiarSigno.Text = "+/-";
            btnCambiarSigno.UseVisualStyleBackColor = true;
            btnCambiarSigno.Click += btnCambiarSigno_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 458);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txtPantalla);
            Controls.Add(lbl_Operacion);
            Name = "Form1";
            Text = "Calculadora";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Operacion;
        private TextBox txtPantalla;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnLimpiar;
        private Button btnBorrar;
        private Button btnDivision;
        private Button btnMultiplicacion;
        private Button btnSiete;
        private Button btnOcho;
        private Button btnNueve;
        private Button btnResta;
        private Button btnSuma;
        private Button btnSeis;
        private Button btnCinco;
        private Button btnCuatro;
        private Button btnUno;
        private Button btnDos;
        private Button btnTres;
        private Button btnIgual;
        private Button btnDecimal;
        private Button btnCero;
        private Button btnCambiarSigno;
    }
}
