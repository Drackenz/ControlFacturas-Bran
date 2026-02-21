
namespace ControlFacturas_Bran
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
            ListViewGroup listViewGroup2 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            label1 = new Label();
            textBox1 = new TextBox();
            btnRegistrar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNumFact = new TextBox();
            txtMontoFact = new TextBox();
            txtFechaFact = new TextBox();
            btnCancelar = new Button();
            lblTotalFact = new Label();
            label7 = new Label();
            lblComision = new Label();
            lblTotalSub = new Label();
            lvFacturas = new ListView();
            lblFecha = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            numFact = new ColumnHeader();
            fechaFact = new ColumnHeader();
            montoFact = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(316, 9);
            label1.Name = "label1";
            label1.Size = new Size(286, 25);
            label1.TabIndex = 0;
            label1.Text = "Control de facturas de vendedores";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(148, 64);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(435, 31);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(466, 162);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(112, 34);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(373, 113);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 3;
            label2.Text = "Fecha Fact";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(113, 496);
            label3.Name = "label3";
            label3.Size = new Size(116, 25);
            label3.TabIndex = 4;
            label3.Text = "Total facturas";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(308, 496);
            label4.Name = "label4";
            label4.Size = new Size(119, 25);
            label4.TabIndex = 5;
            label4.Text = "Total subtotal";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(113, 459);
            label5.Name = "label5";
            label5.Size = new Size(460, 25);
            label5.TabIndex = 6;
            label5.Text = "Monto asignados al vendedor por el registro de facturas";
            // 
            // txtNumFact
            // 
            txtNumFact.Location = new Point(148, 113);
            txtNumFact.Name = "txtNumFact";
            txtNumFact.Size = new Size(219, 31);
            txtNumFact.TabIndex = 7;
            txtNumFact.TextChanged += txtNumFact_TextChanged;
            // 
            // txtMontoFact
            // 
            txtMontoFact.Location = new Point(148, 162);
            txtMontoFact.Name = "txtMontoFact";
            txtMontoFact.Size = new Size(219, 31);
            txtMontoFact.TabIndex = 8;
            txtMontoFact.TextChanged += txtMontoFact_TextChanged;
            // 
            // txtFechaFact
            // 
            txtFechaFact.Location = new Point(466, 110);
            txtFechaFact.Name = "txtFechaFact";
            txtFechaFact.Size = new Size(117, 31);
            txtFechaFact.TabIndex = 9;
            txtFechaFact.TextChanged += textBox4_TextChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(605, 162);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTotalFact
            // 
            lblTotalFact.AutoSize = true;
            lblTotalFact.Location = new Point(113, 546);
            lblTotalFact.Name = "lblTotalFact";
            lblTotalFact.Size = new Size(59, 25);
            lblTotalFact.TabIndex = 11;
            lblTotalFact.Text = "label6";
            lblTotalFact.Click += lblTotalFact_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(543, 496);
            label7.Name = "label7";
            label7.Size = new Size(163, 25);
            label7.TabIndex = 12;
            label7.Text = "Comision asignada";
            // 
            // lblComision
            // 
            lblComision.AutoSize = true;
            lblComision.Location = new Point(543, 546);
            lblComision.Name = "lblComision";
            lblComision.Size = new Size(59, 25);
            lblComision.TabIndex = 13;
            lblComision.Text = "label8";
            lblComision.Click += label8_Click;
            // 
            // lblTotalSub
            // 
            lblTotalSub.AutoSize = true;
            lblTotalSub.Location = new Point(308, 546);
            lblTotalSub.Name = "lblTotalSub";
            lblTotalSub.Size = new Size(59, 25);
            lblTotalSub.TabIndex = 14;
            lblTotalSub.Text = "label9";
            lblTotalSub.Click += lblTotalSub_Click;
            // 
            // lvFacturas
            // 
            lvFacturas.Columns.AddRange(new ColumnHeader[] { numFact, fechaFact, montoFact });
            lvFacturas.FullRowSelect = true;
            lvFacturas.GridLines = true;
            listViewGroup2.Header = "ListViewGroup";
            listViewGroup2.Name = "listViewGroup1";
            lvFacturas.Groups.AddRange(new ListViewGroup[] { listViewGroup2 });
            lvFacturas.Location = new Point(61, 213);
            lvFacturas.Name = "lvFacturas";
            lvFacturas.Size = new Size(656, 233);
            lvFacturas.TabIndex = 15;
            lvFacturas.UseCompatibleStateImageBehavior = false;
            lvFacturas.View = View.Details;
            lvFacturas.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(743, 70);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(21, 25);
            lblFecha.TabIndex = 16;
            lblFecha.Text = "F";
            lblFecha.Click += lblFecha_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(648, 70);
            label11.Name = "label11";
            label11.Size = new Size(57, 25);
            label11.TabIndex = 17;
            label11.Text = "Fecha";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(61, 64);
            label12.Name = "label12";
            label12.Size = new Size(89, 25);
            label12.TabIndex = 18;
            label12.Text = "Vendedor";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(61, 119);
            label13.Name = "label13";
            label13.Size = new Size(93, 25);
            label13.TabIndex = 19;
            label13.Text = "N° Factura";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(48, 165);
            label14.Name = "label14";
            label14.Size = new Size(102, 25);
            label14.TabIndex = 20;
            label14.Text = "Monto Fact";
            // 
            // numFact
            // 
            numFact.Text = "Num Factura";
            numFact.Width = 120;
            // 
            // fechaFact
            // 
            fechaFact.Text = "Fecha de facturacion";
            fechaFact.Width = 200;
            // 
            // montoFact
            // 
            montoFact.Text = "Monto Facturado";
            montoFact.Width = 200;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 610);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(lblFecha);
            Controls.Add(lvFacturas);
            Controls.Add(lblTotalSub);
            Controls.Add(lblComision);
            Controls.Add(label7);
            Controls.Add(lblTotalFact);
            Controls.Add(btnCancelar);
            Controls.Add(txtFechaFact);
            Controls.Add(txtMontoFact);
            Controls.Add(txtNumFact);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRegistrar);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button btnRegistrar;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNumFact;
        private TextBox txtMontoFact;
        private TextBox txtFechaFact;
        private Button btnCancelar;
        private Label lblTotalFact;
        private Label label7;
        private Label lblComision;
        private Label lblTotalSub;
        private ListView lvFacturas;
        private Label lblFecha;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private ColumnHeader numFact;
        private ColumnHeader fechaFact;
        private ColumnHeader montoFact;
    }
}
