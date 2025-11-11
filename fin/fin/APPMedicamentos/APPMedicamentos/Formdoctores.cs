using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace APPMedicamentos
{
	// Form de Doctores: carga/insertar doctores usando Nombre y Apellido,
	// mostrando ID_Doctores como identificador. Se habilita el botón solo
	// cuando ambos campos tienen texto.
	public partial class Formdoctores : Form
	{
		private DataGridView dataGridViewDoctores;
		private TextBox textboxNombreDoc;
		private TextBox textboxApellidoDoc;
		
		private Label labelTitulo;
		private Label labelNombre;
		private Label labelApellido;

		private static readonly string conexionDB =
			"Server=localhost;Database=farmacia;Uid=root;Pwd=;Convert Zero Datetime=True;Allow Zero Datetime=True;";

        public Formdoctores()
        {
            InitializeComponent();
            ConfigurarEventos();
            CargarDoctores();
        }

        

		private void ConfigurarEventos()
		{
			this.textboxNombreDoc.TextChanged += (s, e) => ValidarCampos();
			this.textboxApellidoDoc.TextChanged += (s, e) => ValidarCampos();
			this.buttonInsertarDoc.Click += (s, e) => InsertarDoctor();
		}

		private void ValidarCampos()
		{
			buttonInsertarDoc.Enabled =
				!string.IsNullOrWhiteSpace(textboxNombreDoc.Text) &&
				!string.IsNullOrWhiteSpace(textboxApellidoDoc.Text);
		}

		private void CargarDoctores()
		{
			using (var conexion = new MySqlConnection(conexionDB))
			{
				conexion.Open();
				// Traemos ID y Nombre_Doctor; luego para mostrar Nombre/Apellido los separamos en columnas calculadas
				var consulta = @"SELECT ID_Doctores, Nombre_Doctor FROM doctores ORDER BY ID_Doctores DESC";
				var adaptador = new MySqlDataAdapter(consulta, conexion);
				var tabla = new DataTable();
				adaptador.Fill(tabla);

				// Construir una vista con columnas Nombre y Apellido separadas (visual)
				var vista = new DataTable();
				vista.Columns.Add("ID_Doctor", typeof(int));
				vista.Columns.Add("Nombre", typeof(string));
				vista.Columns.Add("Apellido", typeof(string));

				foreach (DataRow row in tabla.Rows)
				{
					int id = Convert.ToInt32(row["ID_Doctores"]);
					string nombreCompleto = row["Nombre_Doctor"].ToString();
					string nombre = nombreCompleto;
					string apellido = string.Empty;
					int idx = nombreCompleto.LastIndexOf(' ');
					if (idx > 0)
					{
						nombre = nombreCompleto.Substring(0, idx);
						apellido = nombreCompleto.Substring(idx + 1);
					}
					vista.Rows.Add(id, nombre, apellido);
				}

				dataGridViewDoctores.DataSource = vista;
			}
		}

		private void InsertarDoctor()
		{
			try
			{
				var nombre = textboxNombreDoc.Text.Trim();
				var apellido = textboxApellidoDoc.Text.Trim();
				if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
				{
					MessageBox.Show("Complete nombre y apellido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var nombreCompleto = nombre + " " + apellido; // persistimos en Nombre_Doctor

				using (var conexion = new MySqlConnection(conexionDB))
				{
					conexion.Open();
					var cmd = new MySqlCommand(@"INSERT INTO doctores (Nombre_Doctor) VALUES (@nombre)", conexion);
					cmd.Parameters.AddWithValue("@nombre", nombreCompleto);
					cmd.ExecuteNonQuery();
				}

				MessageBox.Show("Doctor insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
				textboxNombreDoc.Clear();
				textboxApellidoDoc.Clear();
				CargarDoctores();
			}
			catch (MySqlException ex)
			{
				MessageBox.Show("Error al insertar doctor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

        private void Formdoctores_Load(object sender, EventArgs e)
        {

        }
    }
}
