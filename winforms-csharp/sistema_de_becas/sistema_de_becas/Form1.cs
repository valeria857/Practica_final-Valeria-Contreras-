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

namespace sistema_de_becas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CargarTiposBeca()
        {
            using (SqlConnection conexion = DbHelper.ObtenerConexion())
            {
                // uno los campos del las becas
                string query = "SELECT id_tipo, nombre + ' — $' + CAST(monto_mensual AS VARCHAR) + '/mes (Cupos: ' + CAST(cupo_anual AS VARCHAR) + ')' AS descripcion FROM tipos_beca WHERE activo = 1";
                SqlCommand comando = new SqlCommand(query, conexion);

                try
                {
                    conexion.Open();
                    SqlDataReader lector = comando.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(lector);

                    //si no se encuentran registros 
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("La consulta a la base de datos se hizo con éxito, pero la tabla 'tipos_beca' no tiene registros activos (activo = 1).", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    cmbTipoBeca.DataSource = dt;
                    cmbTipoBeca.DisplayMember = "descripcion";
                    cmbTipoBeca.ValueMember = "id_tipo";

                    //limpia al inicio el combobox
                    cmbTipoBeca.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error crítico al conectar con SQL Server:\n\n" + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            CargarTiposBeca();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //para campos basios 
            string duiText = txtDui.Text.Replace("-", "").Trim();
            string telefonoText = txtTelefono.Text.Replace("-", "").Trim();

            if (string.IsNullOrEmpty(duiText) || duiText.Length < 9)
            {
                MessageBox.Show("Debe ingresar un DUI válido de 9 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("El campo Nombres es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombres.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("El campo Apellidos es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellidos.Focus();
                return;
            }

            //validar edad
            int edad = DateTime.Today.Year - dtpNacimiento.Value.Year;
            if (dtpNacimiento.Value.Date > DateTime.Today.AddYears(-edad)) edad--;

            if (edad < 15 || edad > 30)
            {
                MessageBox.Show("El aspirante debe tener entre 15 y 30 años de edad para optar a una beca.", "Validación de Edad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNacimiento.Focus();
                return;
            }

            // validacon para genero
            if (!rbFemenino.Checked && !rbMasculino.Checked)
            {
                MessageBox.Show("Debe seleccionar el sexo del aspirante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sexoSelected = rbFemenino.Checked ? "F" : "M";

            //validacion telefono
            if (string.IsNullOrEmpty(telefonoText) || telefonoText.Length < 8)
            {
                MessageBox.Show("Debe ingresar un número de teléfono válido de 8 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            //validacion institucion
            if (string.IsNullOrWhiteSpace(txtInstitucion.Text))
            {
                MessageBox.Show("Debe ingresar la institución educativa de procedencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInstitucion.Focus();
                return;
            }

            //validacion promedio 
            decimal promedio = 0;
            if (!decimal.TryParse(txtPromedio.Text, out promedio) || promedio < 6.00m || promedio > 10.00m)
            {
                MessageBox.Show("El promedio académico debe ser un valor decimal entre 6.00 y 10.00.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPromedio.Focus();
                return;
            }

            // validacion ingreo familiar 
            decimal ingreso = 0;
            if (!decimal.TryParse(txtIngreso.Text, out ingreso) || ingreso <= 0)
            {
                MessageBox.Show("Debe ingresar un monto de ingreso familiar válido (mayor que 0).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIngreso.Focus();
                return;
            }

            //validacion tipo beca 
            if (cmbTipoBeca.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de beca de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoBeca.Focus();
                return;
            }
            int idTipoBecaSelected = Convert.ToInt32(cmbTipoBeca.SelectedValue);


            //guardar regustro 
            using (SqlConnection conexion = DbHelper.ObtenerConexion())
            {
                // Consulta SQL para la tabla aspirantes
                string query = @"INSERT INTO aspirantes 
                        (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo, institucion_estudio, promedio, ingreso_familiar, id_tipo) 
                        VALUES 
                        (@dui, @nombres, @apellidos, @fecha_nacimiento, @sexo, @telefono, @correo, @institucion_estudio, @promedio, @ingreso_familiar, @id_tipo)";

                SqlCommand comando = new SqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@dui", txtDui.Text);
                comando.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                comando.Parameters.AddWithValue("@apellidos", txtApellidos.Text.Trim());
                comando.Parameters.AddWithValue("@fecha_nacimiento", dtpNacimiento.Value.Date);
                comando.Parameters.AddWithValue("@sexo", sexoSelected); // Enviará 'F' o 'M' cumpliendo lo elegido
                comando.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                comando.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim());
                comando.Parameters.AddWithValue("@institucion_estudio", txtInstitucion.Text.Trim());
                comando.Parameters.AddWithValue("@promedio", promedio);
                comando.Parameters.AddWithValue("@ingreso_familiar", ingreso);
                comando.Parameters.AddWithValue("@id_tipo", idTipoBecaSelected);

                try
                {
                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("¡Registro de aspirante completado con éxito!", "Registro Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("El número de DUI ya se encuentra registrado en el sistema.", "Error de Duplicidad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtDui.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

            private void LimpiarFormulario()
            {
                // limpiar cajas de texto
                txtDui.Clear();
                txtNombres.Clear();
                txtApellidos.Clear();
                txtTelefono.Clear();
                txtCorreo.Clear();
                txtInstitucion.Clear();
                txtPromedio.Clear();
                txtIngreso.Clear();

                //resetear la fecha de nacimiento al día de hoy
                dtpNacimiento.Value = DateTime.Today;

                // limpiar los radioButtons
                rbFemenino.Checked = false;
                rbMasculino.Checked = false;

                //resetear el comboBox para que aparezca vacío de nuevo
                cmbTipoBeca.SelectedIndex = -1;

                //colocar el cursor de vuelta en la primera caja (DUI)
                txtDui.Focus();
            }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario(); 
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea cerrar el registro?", "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit(); // Cierra el programa por completo
            }
        }


        //iconos 
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            btnGuardar.PerformClick();
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarTiposBeca(); // Vuelve a consultar las becas de SQL
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            btnCancelar.PerformClick(); // Ejecuta la misma confirmación de salida
        }


        //buscar aspirante
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            string duiABuscar = txtDui.Text.Replace("-", "").Trim();

            if (string.IsNullOrEmpty(duiABuscar) || duiABuscar.Length < 9)
            {
                MessageBox.Show("Por favor, ingrese un número de DUI completo para buscar al aspirante.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                return;
            }

            using (SqlConnection conexion = DbHelper.ObtenerConexion())
            {
                //busca al aspirante en tu tabla real
                string query = "SELECT * FROM aspirantes WHERE dui = @dui";
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@dui", txtDui.Text); 

                try
                {
                    conexion.Open();
                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read()) //si lo encuentra
                    {
                        //se llenan laos texbos con los regirstro
                        txtNombres.Text = lector["nombres"].ToString();
                        txtApellidos.Text = lector["apellidos"].ToString();
                        dtpNacimiento.Value = Convert.ToDateTime(lector["fecha_nacimiento"]);

                        
                        string sexo = lector["sexo"].ToString();
                        if (sexo == "F") rbFemenino.Checked = true;
                        else if (sexo == "M") rbMasculino.Checked = true;

                        txtTelefono.Text = lector["telefono"].ToString();
                        txtCorreo.Text = lector["correo"] == DBNull.Value ? "" : lector["correo"].ToString();
                        txtInstitucion.Text = lector["institucion_estudio"].ToString();
                        txtPromedio.Text = lector["promedio"].ToString();
                        txtIngreso.Text = lector["ingreso_familiar"].ToString();
                        cmbTipoBeca.SelectedValue = lector["id_tipo"];

                        
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún aspirante registrado con ese número de DUI.", "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //imprimir
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            //primero ve si hay datos en pantalla
            if (string.IsNullOrWhiteSpace(txtNombres.Text) || string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Debe cargar o registrar a un aspirante en pantalla antes de poder exportar su ficha.", "Exportar a PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //para guardar el archivo
            SaveFileDialog guardarArchivoDialogo = new SaveFileDialog();
            guardarArchivoDialogo.Filter = "Documento PDF (*.pdf)|*.pdf";
            guardarArchivoDialogo.Title = "Guardar Ficha de Aspirante como PDF";
            //nombre de archivo con nombre del aspirante
            guardarArchivoDialogo.FileName = $"Ficha_Beca_{txtNombres.Text.Trim()}_{txtApellidos.Text.Trim()}".Replace(" ", "_");

            if (guardarArchivoDialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    //se imprime directamente usando "Microsoft Print to PDF"
                    printDocument1.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    printDocument1.PrinterSettings.PrintToFile = true;
                    printDocument1.PrinterSettings.PrintFileName = guardarArchivoDialogo.FileName;
                    printDocument1.Print();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al intentar generar el archivo PDF: " + ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtDui.Focus(); // Pone el cursor en la caja del DUI inmediatamente
        }


        //ayuda
        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de Registro de Aspirantes a Becas\n\n" +
                    "Desarrollado para: Alcaldía Municipal de Colón\n" +
                    "Programadora: Valeria Patricia\n" +
                    "Año: 2026\n\n",
                    "Acerca del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        //reportes 
        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conexion = DbHelper.ObtenerConexion())
            {
                // Consulta para contar aspirantes y sumar montos mensuales de sus becas asignadas
                string query = @"SELECT COUNT(a.id_aspirante) AS Total, 
                                ISNULL(SUM(t.monto_mensual), 0) AS TotalMonto 
                         FROM aspirantes a
                         INNER JOIN tipos_beca t ON a.id_tipo = t.id_tipo";

                SqlCommand comando = new SqlCommand(query, conexion);

                try
                {
                    conexion.Open();
                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        int totalAspirantes = Convert.ToInt32(lector["Total"]);
                        decimal totalDinero = Convert.ToDecimal(lector["TotalMonto"]);

                        MessageBox.Show($"--- ALCALDÍA DE COLÓN ---\n\n" +
                                        $"Aspirantes registrados: {totalAspirantes}\n" +
                                        $"Presupuesto mensual proyectado: ${totalDinero:N2}\n\n" +
                                        $"¡Base de datos funcionando al 100%!",
                                        "Resumen del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar el reporte rápido: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        //imprimir ficha
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //se definen las fuentes
            Font fuenteTituloPrincipal = new Font("Arial", 18, FontStyle.Bold);
            Font fuenteSubtitulo = new Font("Arial", 12, FontStyle.Bold);
            Font fuenteSeccion = new Font("Arial", 10, FontStyle.Bold);
            Font fuenteTexto = new Font("Arial", 10, FontStyle.Regular);

            Brush pincelPrincipal = Brushes.Black;
            Brush pincelAzulOscuro = new SolidBrush(Color.FromArgb(26, 54, 93)); 
            Brush fondoCelesteClaro = new SolidBrush(Color.FromArgb(235, 248, 255)); 

            float x = 80;
            float y = 80;
            float espacioLinea = 25;

            //lo que se ve en el aechivo
            e.Graphics.DrawString("ALCALDÍA MUNICIPAL DE COLÓN", fuenteTituloPrincipal, pincelAzulOscuro, x, y);
            y += 30;
            e.Graphics.DrawString("Ficha de Registro Oficial de Aspirante a Beca", fuenteSubtitulo, pincelPrincipal, x, y);
            y += 20;
            e.Graphics.DrawString($"Fecha de Generación: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")} | Estado: Pendiente de Evaluación", fuenteTexto, Brushes.Gray, x, y);
            y += 25;

            e.Graphics.DrawLine(new Pen(Color.FromArgb(26, 54, 93), 2), x, y, x + 650, y);
            y += 20;

            //datos personales
            e.Graphics.FillRectangle(fondoCelesteClaro, x, y, 650, 22);
            e.Graphics.DrawString("DATOS PERSONALES", fuenteSeccion, pincelAzulOscuro, x + 5, y + 3);
            y += 35;

            e.Graphics.DrawString("DUI:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(txtDui.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Nombre Completo:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString($"{txtNombres.Text} {txtApellidos.Text}", fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Fecha de Nacimiento:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(dtpNacimiento.Value.ToShortDateString(), fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Sexo:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString((rbFemenino.Checked ? "Femenino" : rbMasculino.Checked ? "Masculino" : "No especificado"), fuenteTexto, pincelPrincipal, x + 180, y);
            y += 35;

            //informacoin de contacto
            e.Graphics.FillRectangle(fondoCelesteClaro, x, y, 650, 22);
            e.Graphics.DrawString("INFORMACIÓN DE CONTACTO", fuenteSeccion, pincelAzulOscuro, x + 5, y + 3);
            y += 35;

            e.Graphics.DrawString("Teléfono:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(txtTelefono.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Correo Electrónico:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(txtCorreo.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += 35;

            //informacion academica
            e.Graphics.FillRectangle(fondoCelesteClaro, x, y, 650, 22);
            e.Graphics.DrawString("INFORMACIÓN ACADÉMICA Y SOCIOECONÓMICA", fuenteSeccion, pincelAzulOscuro, x + 5, y + 3);
            y += 35;

            e.Graphics.DrawString("Institución de Origen:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(txtInstitucion.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Promedio Académico:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(txtPromedio.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Ingreso Familiar Mensual:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString($"${txtIngreso.Text}", fuenteTexto, pincelPrincipal, x + 180, y);
            y += espacioLinea;

            e.Graphics.DrawString("Beca Solicitada:", fuenteSeccion, pincelPrincipal, x, y);
            e.Graphics.DrawString(cmbTipoBeca.Text, fuenteTexto, pincelPrincipal, x + 180, y);
            y += 60;

            //frimas
            float anchoColumna = 650 / 2;
          
            e.Graphics.DrawLine(Pens.Gray, x + 30, y, x + anchoColumna - 30, y);
            e.Graphics.DrawString("Firma del Aspirante", fuenteSeccion, pincelPrincipal, x + 65, y + 5);
            e.Graphics.DrawString($"{txtNombres.Text} {txtApellidos.Text}", fuenteTexto, Brushes.Gray, x + 55, y + 20);

            e.Graphics.DrawLine(Pens.Gray, x + anchoColumna + 30, y, x + (anchoColumna * 2) - 30, y);
            e.Graphics.DrawString("Firma del Receptor", fuenteSeccion, pincelPrincipal, x + anchoColumna + 75, y + 5);
            e.Graphics.DrawString("Alcaldía Municipal de Colón", fuenteTexto, Brushes.Gray, x + anchoColumna + 60, y + 20);
        }


        //nuevo
        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        //impromir 
        private void imprimirFichaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripButton4_Click(sender, e);
        }

        //salir
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnCancelar.PerformClick();
        }

        //lipiar
        private void limpiarCamposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        //guardar
        private void guardarAspiranteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnGuardar.PerformClick();
        }

        //buscar
        private void buscarPorDUIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripButton3_Click(sender, e);
        }
    }
}
