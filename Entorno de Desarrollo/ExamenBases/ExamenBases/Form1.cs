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

namespace ExamenBases
{
    public partial class Form1: Form
    {
        private MySqlConnection _conexion;

        public Form1()
        {
            InitializeComponent();
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            builder.Server = "localhost";
            builder.Port = 3306;
            builder.UserID = "root";
            builder.Password = "BlancyIsHere9877";
            builder.Database = "practicas";

            _conexion = new MySqlConnection(builder.ToString());
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtNombreAlumno.Text == "" || txtNombreEmpresa.Text == "")
            {
                MessageBox.Show("tienes que ingresar el nombre del alumno");
                return;

            }
            else
            {
                try
                {
                    _conexion.Open();
                    String query = "INSERT INTO practicas (alumno, empresa) VALUES (@alumno, @empresa)";
                    MySqlCommand cmd = new MySqlCommand(query, _conexion);

                    String nombreAlumno = txtNombreAlumno.Text;
                    String nombreEmpresa = txtNombreEmpresa.Text;

                    cmd.Parameters.AddWithValue("@alumno", nombreAlumno);
                    cmd.Parameters.AddWithValue("@empresa", nombreEmpresa);
                    cmd.Prepare();

                    cmd.ExecuteNonQuery();

                    limpiarCampos();

                    listBox1.Items.Clear();

                    string selectQuery = "SELECT * FROM practicas";
                    MySqlCommand selectCmd = new MySqlCommand(selectQuery, _conexion);
                    MySqlDataReader lector = selectCmd.ExecuteReader();
                    while (lector.Read())
                    {
                        listBox1.Items.Add(lector.GetString(1) + " " + lector.GetString(2));
                    }

                    lector.Close();
                    _conexion.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error; " + ex.Message);
                }
            }
  
        }
        private void limpiarCampos()
        {
            txtNombreAlumno.Clear();
            txtNombreEmpresa.Clear();
        }
    }
}
