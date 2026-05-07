using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaEmp
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Server=LAPTOP-T1AVL78C;Database=SistemaEmpl;Trusted_Connection=True;TrustServerCertificate=True;";

        private TextBox txtId, txtNombre, txtCargo, txtSalario;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar, btnTotalSalarios, btnSalarioMayor;
        private DataGridView dgvEmpleados;
        private Label lblTotalSalarios, lblSalarioMayor;

        public Form1()
        {
            InitializeComponent();
            ConstruirInterfaz();
            CargarEmpleados();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Sistema de Empleados";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            Label titulo = new Label
            {
                Text = "Sistema de Gestión de Empleados",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(titulo);

            Label lblId = CrearLabel("ID:", 40, 90);
            txtId = CrearTextBox(140, 85);
            txtId.ReadOnly = true;

            Label lblNombre = CrearLabel("Nombre:", 40, 130);
            txtNombre = CrearTextBox(140, 125);

            Label lblCargo = CrearLabel("Cargo:", 40, 170);
            txtCargo = CrearTextBox(140, 165);

            Label lblSalario = CrearLabel("Salario:", 40, 210);
            txtSalario = CrearTextBox(140, 205);

            Controls.AddRange(new Control[] {
                lblId, txtId, lblNombre, txtNombre,
                lblCargo, txtCargo, lblSalario, txtSalario
            });

            btnAgregar = CrearBoton("Agregar", 40, 260);
            btnEditar = CrearBoton("Editar", 160, 260);
            btnEliminar = CrearBoton("Eliminar", 280, 260);
            btnLimpiar = CrearBoton("Limpiar", 40, 310);
            btnTotalSalarios = CrearBoton("Total salarios", 160, 310);
            btnSalarioMayor = CrearBoton("Salario mayor", 280, 310);

            btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnTotalSalarios.Click += btnTotalSalarios_Click;
            btnSalarioMayor.Click += btnSalarioMayor_Click;

            Controls.AddRange(new Control[] {
                btnAgregar, btnEditar, btnEliminar,
                btnLimpiar, btnTotalSalarios, btnSalarioMayor
            });

            dgvEmpleados = new DataGridView
            {
                Location = new Point(430, 90),
                Size = new Size(520, 330),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvEmpleados.CellClick += dgvEmpleados_CellClick;
            Controls.Add(dgvEmpleados);

            lblTotalSalarios = new Label
            {
                Text = "Total salarios pagados: C$ 0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(430, 450)
            };

            lblSalarioMayor = new Label
            {
                Text = "Empleado con mayor salario: Ninguno",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(430, 490)
            };

            Controls.Add(lblTotalSalarios);
            Controls.Add(lblSalarioMayor);
        }

        private Label CrearLabel(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
        }

        private TextBox CrearTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = 230,
                Font = new Font("Segoe UI", 10)
            };
        }

        private Button CrearBoton(string texto, int x, int y)
        {
            return new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(110, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }

        private void CargarEmpleados()
        {
            try
            {
                using SqlConnection conexion = new SqlConnection(connectionString);
                string query = "SELECT Id, Nombre, Cargo, Salario FROM Empleados";

                SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dgvEmpleados.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using SqlConnection conexion = new SqlConnection(connectionString);

                string query = @"INSERT INTO Empleados (Nombre, Cargo, Salario)
                                 VALUES (@Nombre, @Cargo, @Salario)";

                using SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Cargo", txtCargo.Text.Trim());
                comando.Parameters.AddWithValue("@Salario", decimal.Parse(txtSalario.Text));

                conexion.Open();
                comando.ExecuteNonQuery();

                MessageBox.Show("Empleado agregado correctamente.");
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar empleado: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Seleccione un empleado para editar.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                using SqlConnection conexion = new SqlConnection(connectionString);

                string query = @"UPDATE Empleados
                                 SET Nombre = @Nombre,
                                     Cargo = @Cargo,
                                     Salario = @Salario
                                 WHERE Id = @Id";

                using SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Cargo", txtCargo.Text.Trim());
                comando.Parameters.AddWithValue("@Salario", decimal.Parse(txtSalario.Text));

                conexion.Open();
                comando.ExecuteNonQuery();

                MessageBox.Show("Empleado actualizado correctamente.");
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar empleado: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Seleccione un empleado para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea eliminar este empleado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.No) return;

            try
            {
                using SqlConnection conexion = new SqlConnection(connectionString);

                string query = "DELETE FROM Empleados WHERE Id = @Id";

                using SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));

                conexion.Open();
                comando.ExecuteNonQuery();

                MessageBox.Show("Empleado eliminado correctamente.");
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar empleado: " + ex.Message);
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEmpleados.Rows[e.RowIndex];

                txtId.Text = fila.Cells["Id"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtSalario.Text = fila.Cells["Salario"].Value.ToString();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnTotalSalarios_Click(object sender, EventArgs e)
        {
            List<Empleado> empleados = ObtenerEmpleados();

            decimal total = empleados.Sum(emp => emp.Salario);

            lblTotalSalarios.Text = "Total salarios pagados: C$ " + total.ToString("N2");
        }

        private void btnSalarioMayor_Click(object sender, EventArgs e)
        {
            List<Empleado> empleados = ObtenerEmpleados();

            if (empleados.Count == 0)
            {
                MessageBox.Show("No hay empleados registrados.");
                return;
            }

            Empleado empleadoMayor = empleados
                .OrderByDescending(emp => emp.Salario)
                .FirstOrDefault();

            lblSalarioMayor.Text =
                $"Empleado con mayor salario: {empleadoMayor.Nombre} - C$ {empleadoMayor.Salario:N2}";
        }

        private List<Empleado> ObtenerEmpleados()
        {
            List<Empleado> empleados = new List<Empleado>();

            try
            {
                using SqlConnection conexion = new SqlConnection(connectionString);

                string query = "SELECT Id, Nombre, Cargo, Salario FROM Empleados";

                using SqlCommand comando = new SqlCommand(query, conexion);

                conexion.Open();

                using SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    empleados.Add(new Empleado
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Cargo = reader.GetString(2),
                        Salario = reader.GetDecimal(3)
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener empleados: " + ex.Message);
            }

            return empleados;
        }

        private bool ValidarCampos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del empleado.");
                txtNombre.Focus();
                return false;
            }

            if (txtCargo.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el cargo del empleado.");
                txtCargo.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSalario.Text, out decimal salario))
            {
                MessageBox.Show("Ingrese un salario válido.");
                txtSalario.Focus();
                return false;
            }

            if (salario <= 0)
            {
                MessageBox.Show("El salario debe ser mayor que cero.");
                txtSalario.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtCargo.Clear();
            txtSalario.Clear();
            txtNombre.Focus();
        }
    }

    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public decimal Salario { get; set; }
    }
}
