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
    public partial class ListadoClientes : Form
    {
        private DataTable DatosCentrodeCostos;
        public ListadoClientes()
        {
            InitializeComponent();

            CargarListadoAlmacenes();
        }
        public SqlConnection ObtenerConexion()
        {
            SqlConnection conn = new SqlConnection(@"Server=DESKTOP-ODLM8CU\COMPAC;Database=adASM;User Id=sa;Password=Compac2026;Encrypt=True;TrustServerCertificate=True;");
            conn.Open();
            return conn;
        }
        private void CargarListadoAlmacenes()
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                {
                    string query = "SELECT CIDALMACEN , CCODIGOALMACEN AS CODIGO, " +
                        "CNOMBREALMACEN AS [DESCRIPCION ALMACEN]  FROM admAlmacenes WHERE CCODIGOALMACEN <> '(Ninguno)'\r\nAND CCODIGOALMACEN <> '999' " +
                        "AND CCODIGOALMACEN <> 'ASM' AND CCODIGOALMACEN <> '1'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DatosCentrodeCostos = new DataTable();
                        da.Fill(DatosCentrodeCostos);

                        dataGridViewClientes.DataSource = DatosCentrodeCostos;
                        if (dataGridViewClientes.Columns.Contains("CIDALMACEN"))
                        {
                            dataGridViewClientes.Columns["CIDALMACEN"].Visible = false;
                        }

                    }
                }
                FormatearDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormatearDataGrid()
        {
            // Ajustar columnas al contenido
            dataGridViewClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Ajustar filas al contenido
            dataGridViewClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Encabezados
            dataGridViewClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewClientes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Estilo de celdas
            dataGridViewClientes.DefaultCellStyle.Font = new Font("Segoe UI", 8);
            dataGridViewClientes.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Alternar color de filas
            dataGridViewClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSkyBlue;
        }

        private void FiltrarCodigoAlmacen(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos != null)
            {
                string valor = TextBoxCodigoAlmacen.Text.Trim();
                if (!string.IsNullOrEmpty(valor))
                {
                    DataView dv = new DataView(DatosCentrodeCostos);
                    dv.RowFilter = $"Codigo LIKE '%{valor}%'";
                    dataGridViewClientes.DataSource = dv;

                    FormatearDataGrid();
                }
                else
                {
                    // Restaurar información original
                    dataGridViewClientes.DataSource = DatosCentrodeCostos;

                    FormatearDataGrid();
                }
            }
        }

        private void MandarValorForm(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string valor = dataGridViewClientes.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

              
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm is Form1)
                    {
                        ((Form1)frm).RecibirDatoForm(valor);
                        frm.BringToFront(); // Opcional: lo trae al frente
                        this.Close();
                        return;
                    }
                }
                

                // Si no está abierto, lo creas
                Form1 nuevo = new Form1();
                nuevo.RecibirDatoForm(valor);
                nuevo.Show();

                this.Close();
            }
        }
    }
}
            
         
