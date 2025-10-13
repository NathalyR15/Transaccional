using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Transaccional
{
    public partial class Form1 : Form
    {
        private const string ConnString =
           "Server=NATH;Database=Biblioteca;Trusted_Connection=True;TrustServerCertificate=True;";

        private DataTable dtEditoriales;
        private DataTable dtLibros;

        // Para generar TempKey de editoriales
        private int nextTempKey = 1;
        public Form1()
        {
            InitializeComponent();

            //LLamar a las funciones
            CrearTablasEnMemoria();
            ConfigurarGrids();
            WireEvents();
        }
        private void CrearTablasEnMemoria()
        {

            dtEditoriales = new DataTable();
            dtEditoriales.Columns.Add("TempKey", typeof(int));
            dtEditoriales.Columns.Add("nombreeditorial", typeof(string));
            dtEditoriales.Columns.Add("pais", typeof(string));
            dtEditoriales.Columns.Add("estado", typeof(bool));
            dtEditoriales.PrimaryKey = new[] { dtEditoriales.Columns["TempKey"] };


            dtLibros = new DataTable();
            dtLibros.Columns.Add("ISBN", typeof(string));
            dtLibros.Columns.Add("titulo", typeof(string));
            dtLibros.Columns.Add("anio", typeof(int));
            dtLibros.Columns.Add("comentario", typeof(string));
            dtLibros.Columns.Add("EditorialTempKey", typeof(int));
        }

        private void ConfigurarGrids()
        {
            //Editoriales 
            dgveditoriales.AutoGenerateColumns = false;
            dgveditoriales.DataSource = dtEditoriales;

            dgveditoriales.Columns.Clear();
            dgveditoriales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TempKey",
                HeaderText = "TempKey",
                DataPropertyName = "TempKey",
                Visible = false
            });
            dgveditoriales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "nombreeditorial",
                HeaderText = "Nombre editorial",
                DataPropertyName = "nombreeditorial",
                Width = 200
            });
            dgveditoriales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "pais",
                HeaderText = "País",
                DataPropertyName = "pais",
                Width = 120
            });
            dgveditoriales.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "estado",
                HeaderText = "Activo",
                DataPropertyName = "estado",
                Width = 70
            });

            //Libros
            dgvlibros.AutoGenerateColumns = false;
            dgvlibros.DataSource = dtLibros;
            dgvlibros.AllowUserToAddRows = true;

            dgvlibros.Columns.Clear();
            dgvlibros.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ISBN", DataPropertyName = "ISBN", Width = 120 });
            dgvlibros.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Título", DataPropertyName = "titulo", Width = 220 });
            dgvlibros.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Año", DataPropertyName = "anio", Width = 60 });
            dgvlibros.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Comentario", DataPropertyName = "comentario", Width = 220 });

            // Combo que muestra el nombre de la editorial pero guarda el TempKey
            var colEditorial = new DataGridViewComboBoxColumn
            {
                HeaderText = "Editorial",
                DataPropertyName = "EditorialTempKey",
                DataSource = dtEditoriales,
                DisplayMember = "nombreeditorial",
                ValueMember = "TempKey",
                Width = 160
            };
            dgvlibros.Columns.Add(colEditorial);
        }

        private void WireEvents()
        {
            // Asigna TempKey automáticamente cuando se añade una fila en editoriales
            dgveditoriales.DefaultValuesNeeded += (s, e) =>
            {
                e.Row.Cells["TempKey"].Value = nextTempKey++;
                e.Row.Cells["estado"].Value = true;
            };


            dgvlibros.DataError += (s, e) =>
            {
                // Silenciar errores de formato del ComboBox si el usuario aún no eligió editorial
                e.ThrowException = false;
            };


            button1.Click += button1_Click;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgveditoriales.EndEdit();
            dgvlibros.EndEdit();
            BindingContext[dtEditoriales].EndCurrentEdit();
            BindingContext[dtLibros].EndCurrentEdit();

            if (dtEditoriales.Rows.Count == 0)
            {
                MessageBox.Show("Agrega al menos una Editorial.");
                return;
            }
            if (dtLibros.Rows.Count == 0)
            {
                MessageBox.Show("Agrega al menos un Libro.");
                return;
            }


            foreach (DataRow r in dtLibros.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;
                if (r.IsNull("EditorialTempKey"))
                {
                    MessageBox.Show("Hay libros sin Editorial asignada.");
                    return;
                }
            }

            try
            {
                using (var cn = new SqlConnection(ConnString))
                using (var cmd = new SqlCommand("dbo.InsertarEditorialesYLibros", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    var p1 = cmd.Parameters.AddWithValue("@ListaEditoriales", dtEditoriales);
                    p1.SqlDbType = SqlDbType.Structured;
                    p1.TypeName = "dbo.TipoEditorial";

                    var p2 = cmd.Parameters.AddWithValue("@ListaLibros", dtLibros);
                    p2.SqlDbType = SqlDbType.Structured;
                    p2.TypeName = "dbo.TipoLibro";

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Datos guardados correctamente");


                dtEditoriales.Clear();
                dtLibros.Clear();
                nextTempKey = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connString = "Server=DESKTOP-O3TLS9V;Database=Biblioteca;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    MessageBox.Show("Conexión exitosa a la base de datos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
