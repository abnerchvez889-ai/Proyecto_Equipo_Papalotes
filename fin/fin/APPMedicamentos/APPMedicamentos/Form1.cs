using MySql.Data.MySqlClient;
using MySql.Data.Types;
using Org.BouncyCastle.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPMedicamentos
{
    public partial class Form1 : Form
    {
        static string conexionDB = "Server=localhost;Database=farmacia;Uid=root;Pwd=;Convert Zero Datetime=True;Allow Zero Datetime=True;";

        private int idMedicamentoSeleccionado = -1;
        private string nombreMedicamentoSeleccionado = "";

        private Panel panelMenuLateral;
        private Button btnAdministrarMedicamentos;
        private Button btnRevisarFechas;
        private Button btnDoctores;
        private Button btnMenuToggle;

        private Timer timerMenu;
        private bool menuExpandido = false;
        private int anchoMenuExpandido = 220;
        private int anchoMenuContraido = 50;

        private Form formularioActivo = null;

        public DataTable Informacion_grid()
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                try
                {
                    conn.Open();
                    string consulta = @"
                    SELECT 
                        m.ID_Medicamento, 
                        m.Nombre_Medicamento, 
                        m.Medida_Medicamento,
                        
                        COALESCE((SELECT SUM(mi.Cantidad_Ingresada) 
                                 FROM medicamento_ingresado mi 
                                 WHERE mi.ID_Medicamento = m.ID_Medicamento), 0) AS Total_Ingresado,
                        
                        COALESCE((SELECT SUM(me.Cantidad_Egresada) 
                                 FROM medicamento_egresado me 
                                 WHERE me.ID_Medicamento = m.ID_Medicamento), 0) AS Total_Egresado,
                        
                        m.Cantidad_Existente
                    FROM 
                        medicamento m
                    ORDER BY 
                        m.Nombre_Medicamento";

                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                    adapter.Fill(tabla);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al cargar datos del grid: " + ex.Message, "Error de DB",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return tabla;
        }


        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
            panel1.Visible = true;
            panel1.BringToFront();
        }

        public void InsertarMedicamento(DataGridView dataGridView)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombreM.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre del medicamento.", "Campo Requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNombreM.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxCantidadM.Text))
            {
                MessageBox.Show("Por favor ingrese la cantidad del medicamento.", "Campo Requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxCantidadM.Focus();
                return;
            }

            if (comboBoxEleccion.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor seleccione una medida de medicamento.", "Campo Requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxEleccion.Focus();
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                try
                {
                    conn.Open();
                    string consultaInsertar = @"
                    INSERT INTO medicamento (Nombre_Medicamento, Medida_Medicamento, Cantidad_Existente, Fecha_Insercion)
                    VALUES (@nombre, @medida, @cantidad, @fecha)";

                    MySqlCommand comandoInsertar = new MySqlCommand(consultaInsertar, conn);
                    comandoInsertar.Parameters.AddWithValue("@nombre", textBoxNombreM.Text);
                    comandoInsertar.Parameters.AddWithValue("@medida", comboBoxEleccion.Text);
                    comandoInsertar.Parameters.AddWithValue("@cantidad", Convert.ToInt32(textBoxCantidadM.Text));
                    comandoInsertar.Parameters.AddWithValue("@fecha", DateTime.Now.Date);

                    int filasAfectadas = comandoInsertar.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Medicamento insertado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBoxNombreM.Clear();
                        textBoxCantidadM.Clear();
                        comboBoxEleccion.SelectedIndex = -1;

                        dataGridView1.DataSource = Informacion_grid();
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al insertar medicamento: " + ex.Message, "Error",
                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                    idMedicamentoSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["ID_Medicamento"].Value);
                    nombreMedicamentoSeleccionado = filaSeleccionada.Cells["Nombre_Medicamento"].Value.ToString();
                }
                catch (Exception)
                {
                    idMedicamentoSeleccionado = -1;
                    nombreMedicamentoSeleccionado = "";
                }
            }
        }

        private void IngresarMedicamento()
        {
            if (idMedicamentoSeleccionado == -1)
            {
                MessageBox.Show("Por favor seleccione un medicamento del grid.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxAgregarCM.Text) || !int.TryParse(textBoxAgregarCM.Text, out int cantidadIngreso) || cantidadIngreso <= 0)
            {
                MessageBox.Show("Por favor ingrese una cantidad numérica positiva.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Desea ingresar {cantidadIngreso} unidades de {nombreMedicamentoSeleccionado}?",
                "Confirmar Ingreso",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
                return;

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                MySqlTransaction transaccion = null;
                try
                {
                    conn.Open();
                    transaccion = conn.BeginTransaction();

                    string consultaIngreso = @"
                    INSERT INTO medicamento_ingresado (Cantidad_Ingresada, Fecha_Aumento, ID_Medicamento)
                    VALUES (@cantidad, @fecha, @idMedicamento)";

                    MySqlCommand comandoIngreso = new MySqlCommand(consultaIngreso, conn, transaccion);
                    comandoIngreso.Parameters.AddWithValue("@cantidad", cantidadIngreso);
                    comandoIngreso.Parameters.AddWithValue("@fecha", DateTime.Now);
                    comandoIngreso.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoIngreso.ExecuteNonQuery();

                    string consultaActualizar = @"
                    UPDATE medicamento 
                    SET Cantidad_Existente = Cantidad_Existente + @cantidad 
                    WHERE ID_Medicamento = @idMedicamento";

                    MySqlCommand comandoActualizar = new MySqlCommand(consultaActualizar, conn, transaccion);
                    comandoActualizar.Parameters.AddWithValue("@cantidad", cantidadIngreso);
                    comandoActualizar.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoActualizar.ExecuteNonQuery();

                    transaccion.Commit();

                    MessageBox.Show("Medicamento ingresado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBoxAgregarCM.Clear();
                    dataGridView1.DataSource = Informacion_grid();
                }
                catch (MySqlException ex)
                {
                    transaccion?.Rollback();
                    MessageBox.Show("Error al ingresar medicamento: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void QuitarMedicamento()
        {
            if (idMedicamentoSeleccionado == -1)
            {
                MessageBox.Show("Por favor seleccione un medicamento del grid.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxQuitarCM.Text, out int cantidadQuitar) || cantidadQuitar <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero positivo.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxQuitarCM.Focus();
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Desea quitar {cantidadQuitar} unidades de {nombreMedicamentoSeleccionado}?",
                "Confirmar Egreso",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (resultado == DialogResult.No)
                return;

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                MySqlTransaction transaccion = null;
                try
                {
                    conn.Open();
                    transaccion = conn.BeginTransaction();

                    string consultaEgreso = @"
                    INSERT INTO medicamento_egresado (Cantidad_Egresada, Fecha_Egreso, ID_Medicamento)
                    VALUES (@cantidad, @fecha, @idMedicamento)";

                    MySqlCommand comandoEgreso = new MySqlCommand(consultaEgreso, conn, transaccion);
                    comandoEgreso.Parameters.AddWithValue("@cantidad", cantidadQuitar);
                    comandoEgreso.Parameters.AddWithValue("@fecha", DateTime.Now);
                    comandoEgreso.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoEgreso.ExecuteNonQuery();

                    string consultaActualizar = @"
                    UPDATE medicamento 
                    SET Cantidad_Existente = GREATEST(Cantidad_Existente - @cantidad, 0) 
                    WHERE ID_Medicamento = @idMedicamento";

                    MySqlCommand comandoActualizar = new MySqlCommand(consultaActualizar, conn, transaccion);
                    comandoActualizar.Parameters.AddWithValue("@cantidad", cantidadQuitar);
                    comandoActualizar.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoActualizar.ExecuteNonQuery();

                    transaccion.Commit();

                    MessageBox.Show("Cantidad quitada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBoxQuitarCM.Clear();
                    dataGridView1.DataSource = Informacion_grid();
                }
                catch (MySqlException ex)
                {
                    transaccion?.Rollback();
                    MessageBox.Show("Error al quitar medicamento: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public Form1()
        {
            InitializeComponent();

            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

            timerMenu = new Timer();
            timerMenu.Interval = 10;
            timerMenu.Tick += TimerMenu_Tick;

            CrearMenuLateral();
            CrearBotonToggle();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Informacion_grid();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void textBoxNombreM_TextChanged(object sender, EventArgs e) { }
        private void buttonAdministrarM_Click(object sender, EventArgs e) { }
        private void comboBoxEleccion_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBoxCantidadM_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            InsertarMedicamento(dataGridView1);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void textBoxAgregarCM_TextChanged(object sender, EventArgs e) { }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            IngresarMedicamento();
        }

        private void textBoxQuitarCM_TextChanged(object sender, EventArgs e) { }

        private void buttonQuitar_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e) { }
        private void button_RevisarFechas_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }

        private void CrearBotonToggle()
        {
            btnMenuToggle = new Button();
            btnMenuToggle.Text = "☰";
            btnMenuToggle.Size = new Size(50, 50);
            btnMenuToggle.Location = new Point(0, 10);
            btnMenuToggle.BackColor = Color.FromArgb(0, 120, 110);
            btnMenuToggle.ForeColor = Color.White;
            btnMenuToggle.FlatStyle = FlatStyle.Flat;
            btnMenuToggle.FlatAppearance.BorderSize = 0;
            btnMenuToggle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            btnMenuToggle.Cursor = Cursors.Hand;
            btnMenuToggle.TextAlign = ContentAlignment.MiddleCenter;

            btnMenuToggle.MouseEnter += (s, e) => {
                btnMenuToggle.BackColor = Color.FromArgb(0, 100, 90);
            };
            btnMenuToggle.MouseLeave += (s, e) => {
                btnMenuToggle.BackColor = Color.FromArgb(0, 120, 110);
            };

            btnMenuToggle.Click += BtnMenuToggle_Click;

            panelMenuLateral.Controls.Add(btnMenuToggle);
            btnMenuToggle.BringToFront();
        }

        private void CrearMenuLateral()
        {
            panelMenuLateral = new Panel();
            panelMenuLateral.Width = anchoMenuContraido;
            panelMenuLateral.Height = this.ClientSize.Height;
            panelMenuLateral.Location = new Point(0, 0);
            panelMenuLateral.BackColor = Color.FromArgb(0, 150, 136);
            panelMenuLateral.Dock = DockStyle.Left;

            btnAdministrarMedicamentos = CrearBotonMenu("         📋 Administrar", 70);
            btnRevisarFechas = CrearBotonMenu("         📅 Revisar Fechas", 130);
            btnDoctores = CrearBotonMenu("         👨‍⚕️ Doctores", 190);

            btnAdministrarMedicamentos.Click += BtnAdministrarMedicamentos_Click;
            btnRevisarFechas.Click += BtnRevisarFechas_Click;
            btnDoctores.Click += BtnDoctores_Click;

            panelMenuLateral.Controls.Add(btnAdministrarMedicamentos);
            panelMenuLateral.Controls.Add(btnRevisarFechas);
            panelMenuLateral.Controls.Add(btnDoctores);

            this.Controls.Add(panelMenuLateral);
            panelMenuLateral.BringToFront();
        }

        private Button CrearBotonMenu(string texto, int posicionY)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(220, 45);
            btn.Location = new Point(0, posicionY);
            btn.BackColor = Color.FromArgb(0, 150, 136);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);

            btn.MouseEnter += (s, e) => {
                btn.BackColor = Color.FromArgb(0, 120, 110);
            };
            btn.MouseLeave += (s, e) => {
                btn.BackColor = Color.FromArgb(0, 150, 136);
            };

            return btn;
        }

        private void BtnMenuToggle_Click(object sender, EventArgs e)
        {
            timerMenu.Start();
        }

        private void TimerMenu_Tick(object sender, EventArgs e)
        {
            if (menuExpandido)
            {
                panelMenuLateral.Width -= 10;
                if (panelMenuLateral.Width <= anchoMenuContraido)
                {
                    panelMenuLateral.Width = anchoMenuContraido;
                    menuExpandido = false;
                    timerMenu.Stop();
                    btnMenuToggle.Text = "☰";
                }
            }
            else
            {
                panelMenuLateral.Width += 10;
                if (panelMenuLateral.Width >= anchoMenuExpandido)
                {
                    panelMenuLateral.Width = anchoMenuExpandido;
                    menuExpandido = true;
                    timerMenu.Stop();
                    btnMenuToggle.Text = "✕";
                }
            }
        }

        private void BtnAdministrarMedicamentos_Click(object sender, EventArgs e)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
                formularioActivo = null;
            }
            panel3.Visible = true;
            panel3.BringToFront();
        }

        private void BtnRevisarFechas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Has seleccionado: Revisar Fechas", "Menú",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDoctores_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnContenido(new Formdoctores());
        }

        private void MostrarFormularioEnContenido(Form formHijo)
        {
            if (formularioActivo != null)
                formularioActivo.Close();

            formularioActivo = formHijo;
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            panel3.Visible = false;
            this.Controls.Add(formHijo);
            formHijo.BringToFront();
            formHijo.Show();
        }

        private void textBoxQuitarCM_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void buttonQuitar_Click_1(object sender, EventArgs e)
        {
            QuitarMedicamento();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonInsertarM_Click(object sender, EventArgs e)
        {
            InsertarMedicamento(dataGridView1);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            panel2.BringToFront();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}