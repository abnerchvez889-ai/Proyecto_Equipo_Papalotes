namespace APPMedicamentos
{
    partial class Formdoctores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitulo = new System.Windows.Forms.Label();
            this.dataGridViewDoctores = new System.Windows.Forms.DataGridView();
            this.textboxNombreDoc = new System.Windows.Forms.TextBox();
            this.textboxApellidoDoc = new System.Windows.Forms.TextBox();
            this.buttonInsertarDoc = new System.Windows.Forms.Button();
            this.labelNombre = new System.Windows.Forms.Label();
            this.labelApellido = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctores)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitulo.Location = new System.Drawing.Point(24, 20);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(277, 37);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "Gestión de Doctores";
            // 
            // dataGridViewDoctores
            // 
            this.dataGridViewDoctores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewDoctores.ColumnHeadersHeight = 29;
            this.dataGridViewDoctores.Location = new System.Drawing.Point(24, 70);
            this.dataGridViewDoctores.Name = "dataGridViewDoctores";
            this.dataGridViewDoctores.ReadOnly = true;
            this.dataGridViewDoctores.RowHeadersWidth = 51;
            this.dataGridViewDoctores.Size = new System.Drawing.Size(720, 340);
            this.dataGridViewDoctores.TabIndex = 1;
            // 
            // textboxNombreDoc
            // 
            this.textboxNombreDoc.Location = new System.Drawing.Point(24, 450);
            this.textboxNombreDoc.Name = "textboxNombreDoc";
            this.textboxNombreDoc.Size = new System.Drawing.Size(200, 22);
            this.textboxNombreDoc.TabIndex = 3;
            // 
            // textboxApellidoDoc
            // 
            this.textboxApellidoDoc.Location = new System.Drawing.Point(248, 450);
            this.textboxApellidoDoc.Name = "textboxApellidoDoc";
            this.textboxApellidoDoc.Size = new System.Drawing.Size(200, 22);
            this.textboxApellidoDoc.TabIndex = 5;
            // 
            // buttonInsertarDoc
            // 
            this.buttonInsertarDoc.Enabled = false;
            this.buttonInsertarDoc.Location = new System.Drawing.Point(472, 447);
            this.buttonInsertarDoc.Name = "buttonInsertarDoc";
            this.buttonInsertarDoc.Size = new System.Drawing.Size(140, 26);
            this.buttonInsertarDoc.TabIndex = 6;
            this.buttonInsertarDoc.Text = "Insertar Doctor";
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(24, 430);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(56, 16);
            this.labelNombre.TabIndex = 2;
            this.labelNombre.Text = "Nombre";
            // 
            // labelApellido
            // 
            this.labelApellido.AutoSize = true;
            this.labelApellido.Location = new System.Drawing.Point(248, 430);
            this.labelApellido.Name = "labelApellido";
            this.labelApellido.Size = new System.Drawing.Size(57, 16);
            this.labelApellido.TabIndex = 4;
            this.labelApellido.Text = "Apellido";
            // 
            // Formdoctores
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(789, 499);
            this.Controls.Add(this.labelTitulo);
            this.Controls.Add(this.dataGridViewDoctores);
            this.Controls.Add(this.labelNombre);
            this.Controls.Add(this.textboxNombreDoc);
            this.Controls.Add(this.labelApellido);
            this.Controls.Add(this.textboxApellidoDoc);
            this.Controls.Add(this.buttonInsertarDoc);
            this.Name = "Formdoctores";
            this.Load += new System.EventHandler(this.Formdoctores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxNombreDoc;
        private System.Windows.Forms.TextBox textBoxApellidoD;
        private System.Windows.Forms.Button buttonInsertarDoc;
    }
}