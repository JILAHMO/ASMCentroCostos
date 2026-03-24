using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ASMCentroCostos
{
    public partial class CambiarStatus : Form
    {
        private readonly string ConnectionString = @"Server=DESKTOP-TBGVDVH;Database=adASM;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Pooling=False;";

        public CambiarStatus()
        {
            InitializeComponent();
            CargarStatusCombo();
        }

        private SqlConnection ObtenerConexion()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private void CargarStatusCombo()
        {
            try
            {
                using (var conn = ObtenerConexion())
                {
                    const string query = "SELECT CIDCLASIFICACION, CVALORCLASIFICACION FROM admClasificacionesValores WHERE CIDCLASIFICACION = 19";

                    using (var cmd = new SqlCommand(query, conn))
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        ComboBoxStatus.DataSource = dt;
                        ComboBoxStatus.DisplayMember = "CVALORCLASIFICACION";
                        ComboBoxStatus.ValueMember = "CIDCLASIFICACION";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error de SQL: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RecibirDatoForm(string dato)
        {
            TextBoxCidalmacen.Text = dato;
        }
    }
}
