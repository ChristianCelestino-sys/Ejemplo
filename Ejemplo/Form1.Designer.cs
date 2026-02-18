namespace Ejemplo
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtID = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            btnInsertarSecuencial = new Button();
            btnInsertarIndexado = new Button();
            btnBuscarDirecto = new Button();
            btnMostrarSecuencial = new Button();
            btnBuscarIndexado = new Button();
            dataGridView1 = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Edad = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 24);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 53);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 86);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Edad:";
            // 
            // txtID
            // 
            txtID.Location = new Point(80, 16);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(80, 45);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(80, 83);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(100, 23);
            txtEdad.TabIndex = 5;
            // 
            // btnInsertarSecuencial
            // 
            btnInsertarSecuencial.Location = new Point(19, 142);
            btnInsertarSecuencial.Name = "btnInsertarSecuencial";
            btnInsertarSecuencial.Size = new Size(97, 41);
            btnInsertarSecuencial.TabIndex = 6;
            btnInsertarSecuencial.Text = "Insertar Secuencial";
            btnInsertarSecuencial.UseVisualStyleBackColor = true;
            btnInsertarSecuencial.Click += btnInsertarSecuencial_Click;
            // 
            // btnInsertarIndexado
            // 
            btnInsertarIndexado.Location = new Point(138, 142);
            btnInsertarIndexado.Name = "btnInsertarIndexado";
            btnInsertarIndexado.Size = new Size(97, 41);
            btnInsertarIndexado.TabIndex = 7;
            btnInsertarIndexado.Text = "Insertar Indexado";
            btnInsertarIndexado.UseVisualStyleBackColor = true;
            btnInsertarIndexado.Click += btnInsertarIndexado_Click;
            // 
            // btnBuscarDirecto
            // 
            btnBuscarDirecto.Location = new Point(255, 201);
            btnBuscarDirecto.Name = "btnBuscarDirecto";
            btnBuscarDirecto.Size = new Size(97, 41);
            btnBuscarDirecto.TabIndex = 8;
            btnBuscarDirecto.Text = "Buscar Directo";
            btnBuscarDirecto.UseVisualStyleBackColor = true;
            btnBuscarDirecto.Click += btnBuscarDirecto_Click;
            // 
            // btnMostrarSecuencial
            // 
            btnMostrarSecuencial.Location = new Point(19, 201);
            btnMostrarSecuencial.Name = "btnMostrarSecuencial";
            btnMostrarSecuencial.Size = new Size(97, 41);
            btnMostrarSecuencial.TabIndex = 9;
            btnMostrarSecuencial.Text = "Mostrar Secuencial";
            btnMostrarSecuencial.UseVisualStyleBackColor = true;
            btnMostrarSecuencial.Click += btnMostrarSecuencial_Click;
            // 
            // btnBuscarIndexado
            // 
            btnBuscarIndexado.Location = new Point(138, 201);
            btnBuscarIndexado.Name = "btnBuscarIndexado";
            btnBuscarIndexado.Size = new Size(97, 41);
            btnBuscarIndexado.TabIndex = 10;
            btnBuscarIndexado.Text = "Mostrar Indexado";
            btnBuscarIndexado.UseVisualStyleBackColor = true;
            btnBuscarIndexado.Click += btnBuscarIndexado_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, Nombre, Edad });
            dataGridView1.Location = new Point(19, 268);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(333, 150);
            dataGridView1.TabIndex = 12;
            // 
            // Id
            // 
            Id.HeaderText = "id";
            Id.Name = "Id";
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            // 
            // Edad
            // 
            Edad.HeaderText = "Edad";
            Edad.Name = "Edad";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(399, 450);
            Controls.Add(dataGridView1);
            Controls.Add(btnBuscarIndexado);
            Controls.Add(btnMostrarSecuencial);
            Controls.Add(btnBuscarDirecto);
            Controls.Add(btnInsertarIndexado);
            Controls.Add(btnInsertarSecuencial);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtID;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private Button btnInsertarSecuencial;
        private Button btnInsertarIndexado;
        private Button btnBuscarDirecto;
        private Button btnMostrarSecuencial;
        private Button btnBuscarIndexado;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Edad;
    }
}
