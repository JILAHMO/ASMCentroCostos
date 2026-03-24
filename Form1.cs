using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ASMCentroCostos
{
    public partial class Form1 : Form
    {
        private DataTable DatosCentrodeCostos;
        decimal sumaIngresado = 0;
        decimal sumaFacturado = 0;
        public Form1()
        {
            InitializeComponent();

            CargarInfoComboBox();
            CargarDataGridViewCentroCostos();
            SumarCostoIngresado();
            SumarTotalFacturado();
            FormatearDataGrid();
        }

        public SqlConnection ObtenerConexion()
        {
            SqlConnection conn = new SqlConnection(@"Server=DESKTOP-ODLM8CU\COMPAC;Database=adASM;User Id=sa;Password=Compac2026;Encrypt=True;TrustServerCertificate=True;");
            conn.Open();
            return conn;
        }
        private void CargarInfoComboBox()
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
        private void CargarDataGridViewCentroCostos()
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                {
                    string query = "USE adASM" +
                        "\r\n\r\nSELECT ALM.CIDALMACEN, ALM.CCODIGOALMACEN AS CODIGOALMACEN, ALM.CNOMBREALMACEN AS [CLIENTE],\r\n" +
                        "ALM.CTEXTOEXTRA1 AS [DESCRIPCION TRABAJO] ,\r\nTRIM(CV.CVALORCLASIFICACION) AS [STATUS],\r\n" +
                        "ALM.CFECHAALTAALMACEN AS [FECHA ALMACEN],\r\n\r\nSUM ( CASE WHEN D.CIDDOCUMENTODE IN (19,32) THEN MV.CTOTAL ELSE 0 END ) AS [COSTO TOTAL INGRESADO]," +
                        "\r\nSUM ( CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN MV.CTOTAL ELSE 0 END ) AS [TOTAL FACTURADO]," +
                        "\r\nSUM ( CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN D.CTOTAL - D.CPENDIENTE ELSE 0 END ) AS [TOTAL ABONADO]," +
                        "\r\nSUM ( CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN D.CPENDIENTE ELSE 0 END ) AS [PENDIENTE PAGO]," +
                        "\r\nCASE \r\n        WHEN SUM(CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN MV.CTOTAL ELSE 0 END) = 0 \r\n        THEN 0\r\n        ELSE \r\n            ROUND(\r\n                (\r\n                    (SUM(CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN MV.CTOTAL ELSE 0 END) \r\n                     - SUM(CASE WHEN D.CIDDOCUMENTODE IN (19,32) THEN MV.CTOTAL ELSE 0 END))\r\n                    / SUM(CASE WHEN D.CIDDOCUMENTODE IN (3,4) THEN MV.CTOTAL ELSE 0 END)\r\n                ) * 100, 2\r\n            )\r\n    END AS [MARGEN UTILIDAD %]\r\n" +
                        "FROM admMovimientos MV\r\nLEFT JOIN admDocumentos D\r\nON MV.CIDDOCUMENTO= D.CIDDOCUMENTO\r\n\r\nLEFT JOIN admAlmacenes ALM\r\nON MV.CIDALMACEN = ALM.CIDALMACEN\r\n\r\nLEFT JOIN admClasificacionesValores CV\r\nON CV.CIDVALORCLASIFICACION= ALM.CIDVALORCLASIFICACION1\r\nWHERE D.CCANCELADO =0 AND ALM.CCODIGOALMACEN <> 'ASM' AND ALM.CCODIGOALMACEN <> '1' \r\nAND ALM.CCODIGOALMACEN <> '(Ninguno)'\r\n\r\n" +
                        "GROUP BY ALM.CIDALMACEN,ALM.CCODIGOALMACEN, ALM.CNOMBREALMACEN, CV.CVALORCLASIFICACION,ALM.CFECHAALTAALMACEN,ALM.CTEXTOEXTRA1\r\nORDER BY ALM.CCODIGOALMACEN";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DatosCentrodeCostos = new DataTable();
                        da.Fill(DatosCentrodeCostos);

                        dataGridViewCentroCosto.DataSource = DatosCentrodeCostos;
                        if (dataGridViewCentroCosto.Columns.Contains("CIDALMACEN"))
                        {
                            dataGridViewCentroCosto.Columns["CIDALMACEN"].Visible = false;
                        }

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

        private void SumarCostoIngresado()
        {

            sumaIngresado = 0;

            foreach (DataGridViewRow fila in dataGridViewCentroCosto.Rows)
            {
                if (fila.Cells["COSTO TOTAL INGRESADO"].Value != null)
                {
                    decimal valor;
                    if (decimal.TryParse(fila.Cells["COSTO TOTAL INGRESADO"].Value.ToString(), out valor))
                    {
                        sumaIngresado += valor;
                    }
                }
            }

            TextBoxGenIngresado.Text = sumaIngresado.ToString();
        }

        private void SumarTotalFacturado()
        {
            sumaFacturado = 0;

            foreach (DataGridViewRow fila in dataGridViewCentroCosto.Rows)
            {
                if (fila.Cells["TOTAL FACTURADO"].Value != null)
                {
                    decimal valor;
                    if (decimal.TryParse(fila.Cells["TOTAL FACTURADO"].Value.ToString(), out valor))
                    {
                        sumaFacturado += valor;
                    }
                }
            }

            TextBoxGenFacturado.Text = sumaFacturado.ToString();
        }

        private void FiltrarCombo(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos != null)
            {
                string valor = ComboBoxStatus.Text;

                if (!string.IsNullOrEmpty(valor))
                {
                    DataView dv = new DataView(DatosCentrodeCostos);
                    dv.RowFilter = $"STATUS = '{valor}'"; // Ajusta la columna
                    dataGridViewCentroCosto.DataSource = dv;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
                else
                {
                    // Restaurar información original
                    dataGridViewCentroCosto.DataSource = DatosCentrodeCostos;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
            }
        }

        private void FiltraCodigoAlmacen(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos != null)
            {
                string valor = TextBoxCodigoAlmacen.Text.Trim();
                if (!string.IsNullOrEmpty(valor))
                {
                    DataView dv = new DataView(DatosCentrodeCostos);
                    dv.RowFilter = $"CODIGOALMACEN LIKE '%{valor}%'";
                    dataGridViewCentroCosto.DataSource = dv;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
                else
                {
                    // Restaurar información original
                    dataGridViewCentroCosto.DataSource = DatosCentrodeCostos;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
            }
        }
        private void LimpiarFiltros()
        {
            TextBoxCliente.Clear();
            TextBoxCodigoAlmacen.Clear();
            DateTimeFechaAlmacen.Value = DateTime.Now;

        }


        private void FormatearDataGrid()
        {
            // Ajustar columnas al contenido
            dataGridViewCentroCosto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Ajustar filas al contenido
            dataGridViewCentroCosto.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Encabezados
            dataGridViewCentroCosto.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            dataGridViewCentroCosto.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Estilo de celdas
            dataGridViewCentroCosto.DefaultCellStyle.Font = new Font("Segoe UI", 8);
            dataGridViewCentroCosto.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dataGridViewCentroCosto.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSkyBlue;
        }

        private void ButtonActualizar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
            CargarDataGridViewCentroCostos();
            SumarCostoIngresado();
            SumarTotalFacturado();
            FormatearDataGrid();

        }

        private void FiltrarCliente(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos != null)
            {
                string valor = TextBoxCliente.Text.Trim();
                if (!string.IsNullOrEmpty(valor))
                {
                    DataView dv = new DataView(DatosCentrodeCostos);
                    dv.RowFilter = $"CLIENTE LIKE '%{valor}%'";
                    dataGridViewCentroCosto.DataSource = dv;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
                else
                {
                    // Restaurar información original
                    dataGridViewCentroCosto.DataSource = DatosCentrodeCostos;
                    SumarCostoIngresado();
                    SumarTotalFacturado();
                    FormatearDataGrid();
                }
            }
        }

        private void FiltrarXFecha(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos != null)
            {
                // Filtrar por columna FECHA ALMACEN
                DataView dv = new DataView(DatosCentrodeCostos);
                string fecha = DateTimeFechaAlmacen.Value.ToString("yyyy-MM-dd");
                dv.RowFilter = $"[FECHA ALMACEN] = #{fecha}#";
                dataGridViewCentroCosto.DataSource = dv;
                SumarCostoIngresado();
                SumarTotalFacturado();
                FormatearDataGrid();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ListadoClientes clientes = new ListadoClientes();
            clientes.ShowDialog();
        }
        public void RecibirDatoForm(string dato)
        {
            TextBoxCodigoAlmacen.Text = dato;
        }

        private void AjustarForm(object sender, EventArgs e)
        {
            // Opción 1: Maximizar
            this.WindowState = FormWindowState.Maximized;

            // Opción 2: Ajustar manualmente al tamaño de la pantalla
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;
        }

        private void EventosDataGrid(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {

                if (dataGridViewCentroCosto.Columns[e.ColumnIndex].Name == "STATUS")
                {
                    var StatusAlmacen = dataGridViewCentroCosto.Rows[e.RowIndex].Cells["Status"].Value;
                    var CidAlmacen = dataGridViewCentroCosto.Rows[e.RowIndex].Cells["CIDALMACEN"].Value;

                    foreach (Form frm in Application.OpenForms)
                    {
                        if (frm is CambiarStatus)
                        {
                            ((CambiarStatus)frm).RecibirDatoForm(CidAlmacen.ToString());
                            frm.BringToFront();
                            return;
                        }
                    }


                    // Si no está abierto, lo creas
                    CambiarStatus nuevo = new CambiarStatus();
                    nuevo.RecibirDatoForm(CidAlmacen.ToString());
                    nuevo.Show();
                }
            }
        }
    }
}
