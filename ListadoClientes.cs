using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ASMCentroCostos
{
    public partial class ListadoClientes : Form
    {
        private DataTable? DatosCentrodeCostos;
        private readonly string ConnectionString = @"Server=DESKTOP-TBGVDVH;Database=adASM;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Pooling=False;";

        public ListadoClientes()
        {
            InitializeComponent();
            CargarListadoAlmacenes();
        }

        private SqlConnection ObtenerConexion()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private void CargarListadoAlmacenes()
        {
            try
            {
                using (var conn = ObtenerConexion())
                {
                    const string query = @"SELECT CIDALMACEN, CCODIGOALMACEN AS CODIGO, CNOMBREALMACEN AS [DESCRIPCION ALMACEN] 
                                           FROM admAlmacenes 
                                           WHERE CCODIGOALMACEN <> '(Ninguno)' AND CCODIGOALMACEN <> '999' 
                                           AND CCODIGOALMACEN <> 'ASM' AND CCODIGOALMACEN <> '1'";

                    using (var cmd = new SqlCommand(query, conn))
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        DatosCentrodeCostos = new DataTable();
                        da.Fill(DatosCentrodeCostos);
                        dataGridViewClientes.DataSource = DatosCentrodeCostos;

                        if (dataGridViewClientes.Columns.Contains("CIDALMACEN"))
                            dataGridViewClientes.Columns["CIDALMACEN"]!.Visible = false;
                    }
                }
                FormatearDataGrid();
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

        private void FormatearDataGrid()
        {
            dataGridViewClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewClientes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewClientes.DefaultCellStyle.Font = new Font("Segoe UI", 8);
            dataGridViewClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSkyBlue;
        }

        private void FiltrarCodigoAlmacen(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos == null) return;

            var valor = TextBoxCodigoAlmacen.Text.Trim();
            var dv = new DataView(DatosCentrodeCostos);

            dv.RowFilter = string.IsNullOrEmpty(valor) ? null : $"Codigo LIKE '%{valor.Replace("'", "''")}%'";
            dataGridViewClientes.DataSource = dv;
            FormatearDataGrid();
        }

        private void MandarValorForm(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var valorCelda = dataGridViewClientes.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (valorCelda == null) return;

            string valor = valorCelda.ToString() ?? string.Empty;

            foreach (Form frm in Application.OpenForms)
            {
                if (frm is Form1 form1)
                {
                    form1.RecibirDatoForm(valor);
                    frm.BringToFront();
                    Close();
                    return;
                }
            }

            var nuevo = new Form1();
            nuevo.RecibirDatoForm(valor);
            nuevo.Show();
            Close();
        }
    }
}
