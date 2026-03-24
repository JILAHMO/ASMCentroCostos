using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ASMCentroCostos
{
    public partial class Form1 : Form
    {
        private DataTable? DatosCentrodeCostos;
        private readonly string ConnectionString = @"Server=DESKTOP-TBGVDVH;Database=adASM;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Pooling=False;";
        private static readonly string[] ColumnasNumericas = { "COSTO TOTAL INGRESADO", "TOTAL FACTURADO", "TOTAL ABONADO", "PENDIENTE PAGO", "MARGEN UTILIDAD %" };
        private bool _cargaCompleta = false;

        public Form1()
        {
            InitializeComponent();
            CargarInfoComboBox();
            CargarDataGridViewCentroCostos();
            FormatearDataGrid();
        }

        private SqlConnection ObtenerConexion()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private void CargarInfoComboBox()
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
                        var dr = dt.NewRow();
                        dr["CIDCLASIFICACION"] = DBNull.Value;
                        dr["CVALORCLASIFICACION"] = "TODOS";
                        dt.Rows.InsertAt(dr, 0);
                        ComboBoxStatus.DataSource = dt;
                        ComboBoxStatus.DisplayMember = "CVALORCLASIFICACION";
                        ComboBoxStatus.ValueMember = "CIDCLASIFICACION";
                        ComboBoxStatus.SelectedValue = DBNull.Value;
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

        private void CargarDataGridViewCentroCostos()
        {
            try
            {
                using (var conn = ObtenerConexion())
                {
                    const string query = "SELECT * FROM dbo.fn_RentabilidadPorAlmacen(default)";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        DatosCentrodeCostos = new DataTable();
                        da.Fill(DatosCentrodeCostos);
                        dataGridViewCentroCosto.DataSource = DatosCentrodeCostos;

                        if (dataGridViewCentroCosto.Columns.Contains("CIDALMACEN"))
                            dataGridViewCentroCosto.Columns["CIDALMACEN"]!.Visible = false;

                        AplicarFormatoNumerico();
                        SumarTotales();
                        _cargaCompleta = true;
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

        private void AplicarFormatoNumerico()
        {
            foreach (DataGridViewColumn columna in dataGridViewCentroCosto.Columns)
            {
                if (Array.Exists(ColumnasNumericas, col => col.Equals(columna.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    columna.DefaultCellStyle.Format = "N2";
                    columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void SumarTotales()
        {
            decimal sumaIngresado = 0;
            decimal sumaFacturado = 0;

            foreach (DataGridViewRow fila in dataGridViewCentroCosto.Rows)
            {
                if (fila.IsNewRow) continue;

                var cellIngresado = fila.Cells["COSTO TOTAL INGRESADO"].Value;
                var cellFacturado = fila.Cells["TOTAL FACTURADO"].Value;

                if (cellIngresado != null && cellIngresado != DBNull.Value)
                    sumaIngresado += Convert.ToDecimal(cellIngresado);

                if (cellFacturado != null && cellFacturado != DBNull.Value)
                    sumaFacturado += Convert.ToDecimal(cellFacturado);
            }

            TextBoxGenIngresado.Text = sumaIngresado.ToString("N2");
            TextBoxGenFacturado.Text = sumaFacturado.ToString("N2");
        }

        private void FiltrarDatos()
        {
            if (DatosCentrodeCostos == null || !_cargaCompleta) return;

            DataView dv = new DataView(DatosCentrodeCostos);
            var condiciones = new List<string>();

            if (!string.IsNullOrWhiteSpace(ComboBoxStatus.Text) && ComboBoxStatus.Text != "TODOS")
                condiciones.Add($"STATUS = '{ComboBoxStatus.Text.Replace("'", "''")}'");

            if (!string.IsNullOrWhiteSpace(TextBoxCodigoAlmacen.Text))
                condiciones.Add($"CODIGOALMACEN LIKE '%{TextBoxCodigoAlmacen.Text.Trim().Replace("'", "''")}%'");

            if (!string.IsNullOrWhiteSpace(TextBoxCliente.Text))
                condiciones.Add($"CLIENTE LIKE '%{TextBoxCliente.Text.Trim().Replace("'", "''")}%'");

            dv.RowFilter = condiciones.Count > 0 ? string.Join(" AND ", condiciones) : null;
            dataGridViewCentroCosto.DataSource = dv;
            SumarTotales();
        }

        private void FiltrarCombo(object sender, EventArgs e) => FiltrarDatos();

        private void FiltraCodigoAlmacen(object sender, EventArgs e) => FiltrarDatos();

        private void FiltrarCliente(object sender, EventArgs e) => FiltrarDatos();

        private void FiltrarXFecha(object sender, EventArgs e)
        {
            if (DatosCentrodeCostos == null || !_cargaCompleta) return;

            DataView dv = new DataView(DatosCentrodeCostos);
            string fecha = DateTimeFechaAlmacen.Value.ToString("yyyy-MM-dd");
            dv.RowFilter = $"[FECHA ALMACEN] = #{fecha}#";
            dataGridViewCentroCosto.DataSource = dv;
            SumarTotales();
        }

        private void LimpiarFiltros()
        {
            TextBoxCliente.Clear();
            TextBoxCodigoAlmacen.Clear();
            DateTimeFechaAlmacen.Value = DateTime.Now;
        }

        private void FormatearDataGrid()
        {
            dataGridViewCentroCosto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCentroCosto.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCentroCosto.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            dataGridViewCentroCosto.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCentroCosto.DefaultCellStyle.Font = new Font("Segoe UI", 8);
            dataGridViewCentroCosto.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSkyBlue;
        }

        private void ButtonActualizar_Click(object sender, EventArgs e)
        {
            _cargaCompleta = false;
            LimpiarFiltros();
            CargarDataGridViewCentroCostos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var clientes = new ListadoClientes();
            clientes.ShowDialog();
        }

        public void RecibirDatoForm(string dato)
        {
            TextBoxCodigoAlmacen.Text = dato;
            FiltrarDatos();
        }

        private void AjustarForm(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (Screen.PrimaryScreen != null)
            {
                this.Size = Screen.PrimaryScreen.WorkingArea.Size;
                this.Location = Screen.PrimaryScreen.WorkingArea.Location;
            }
        }

        private void EventosDataGrid(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dataGridViewCentroCosto.Columns[e.ColumnIndex].Name == "STATUS")
            {
                var cidAlmacen = dataGridViewCentroCosto.Rows[e.RowIndex].Cells["CIDALMACEN"].Value?.ToString();
                if (string.IsNullOrEmpty(cidAlmacen)) return;

                foreach (Form frm in Application.OpenForms)
                {
                    if (frm is CambiarStatus cambiarStatus)
                    {
                        cambiarStatus.RecibirDatoForm(cidAlmacen);
                        frm.BringToFront();
                        return;
                    }
                }

                var nuevo = new CambiarStatus();
                nuevo.RecibirDatoForm(cidAlmacen);
                nuevo.Show();
            }
        }
    }
}
