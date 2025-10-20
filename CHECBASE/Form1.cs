using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CHECBASE
{
    public partial class Form1 : Form
    {
        string conexionBD = "Server=localhost;Port=3306;Database=formulario;Uid=root;Pwd=0306;";

        public Form1()
        {
            InitializeComponent();

            if (btnbuscar != null)
            {
                btnbuscar.Click += btnbuscar_Click;
            }

            ChecarDatagrid();
            CargarRegistrosEnGrid();
        }

        private DataTable ObtenerRegistros(string filtro = null)
        {
            string sql;
            if (string.IsNullOrEmpty(filtro))
            {
                sql = @"SELECT id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero FROM Registro ORDER BY id DESC;";
            }
            else
            {
                sql = @"SELECT id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero FROM Registro WHERE Nombre LIKE @filtro OR Apellidos LIKE @filtro OR Telefono LIKE @filtro ORDER BY id DESC;";
            }

            using (MySqlConnection connection = new MySqlConnection(conexionBD))
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                if (!string.IsNullOrEmpty(filtro))
                {
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                }

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        private void CargarRegistrosEnGrid()
        {
            try
            {
                DataTable dt = ObtenerRegistros();
                dgvConsulta.DataSource = null;
                dgvConsulta.DataSource = dt;

                if (dgvConsulta.Columns.Contains("id"))
                {
                    dgvConsulta.Columns["id"].Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChecarDatagrid()
        {
            if (dgvConsulta == null)
            {
                dgvConsulta = new DataGridView();
                dgvConsulta.Name = "dgvConsulta";
                dgvConsulta.Dock = DockStyle.Fill;
                dgvConsulta.ReadOnly = true;
                dgvConsulta.AllowUserToAddRows = false;
                dgvConsulta.AllowUserToDeleteRows = false;
                dgvConsulta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                this.Controls.Add(dgvConsulta);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            string filtro = tbxparemetro.Text.Trim();

            try
            {
                DataTable resultados = ObtenerRegistros(filtro);

                dgvConsulta.DataSource = null;
                dgvConsulta.DataSource = resultados;

                if (resultados.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con ese criterio.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}