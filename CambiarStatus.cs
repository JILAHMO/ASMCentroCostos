using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace ASMCentroCostos
{
    public partial class CambiarStatus : Form
    {
        public CambiarStatus()
        {
            InitializeComponent();
            cargarStatusCombo();
        }
        public SqlConnection ObtenerConexion()
        {
            SqlConnection conn = new SqlConnection(@"Server=DESKTOP-ODLM8CU\COMPAC;Database=adASM;User Id=sa;Password=Compac2026;Encrypt=True;TrustServerCertificate=True;");
            conn.Open();
            return conn;
        }
        private void cargarStatusCombo()
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                {
                    string query = "SELECT CIDCLASIFICACION, CVALORCLASIFICACION " +
                                   "FROM admClasificacionesValores " +
                                   "WHERE CIDCLASIFICACION = 19";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ComboBoxStatus.DataSource = dt;
                        ComboBoxStatus.DisplayMember = "CVALORCLASIFICACION";
                        ComboBoxStatus.ValueMember = "CIDCLASIFICACION";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error de SQL: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void RecibirDatoForm(string dato)
        {
            TextBoxCidalmacen.Text = dato;
        }
    }
}
