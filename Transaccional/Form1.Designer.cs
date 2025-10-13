namespace Transaccional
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
            dgveditoriales = new DataGridView();
            dgvlibros = new DataGridView();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgveditoriales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvlibros).BeginInit();
            SuspendLayout();
            // 
            // dgveditoriales
            // 
            dgveditoriales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgveditoriales.Location = new Point(25, 296);
            dgveditoriales.Name = "dgveditoriales";
            dgveditoriales.RowHeadersWidth = 51;
            dgveditoriales.Size = new Size(613, 416);
            dgveditoriales.TabIndex = 0;
            // 
            // dgvlibros
            // 
            dgvlibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvlibros.Location = new Point(663, 296);
            dgvlibros.Name = "dgvlibros";
            dgvlibros.RowHeadersWidth = 51;
            dgvlibros.Size = new Size(724, 416);
            dgvlibros.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(717, 205);
            label1.Name = "label1";
            label1.Size = new Size(186, 30);
            label1.TabIndex = 2;
            label1.Text = "Envio de Datos";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(966, 104);
            button1.Name = "button1";
            button1.Size = new Size(348, 96);
            button1.TabIndex = 3;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Beige;
            button2.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(474, 104);
            button2.Name = "button2";
            button2.Size = new Size(164, 115);
            button2.TabIndex = 4;
            button2.Text = "Verificar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Honeydew;
            label2.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(25, 104);
            label2.Name = "label2";
            label2.Size = new Size(341, 115);
            label2.TabIndex = 5;
            label2.Text = "Comprobar conexión a la Base de Datos";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1406, 741);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(dgvlibros);
            Controls.Add(dgveditoriales);
            ForeColor = Color.Black;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgveditoriales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvlibros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgveditoriales;
        private DataGridView dgvlibros;
        private Label label1;
        private Button button1;
        private Button button2;
        private Label label2;
    }
}
