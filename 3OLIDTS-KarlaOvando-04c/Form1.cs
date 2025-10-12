using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;//libreria de lectura y escritura
using System.Text.RegularExpressions; //Libreria para la validación de formato de texto
using MySql.Data.MySqlClient; //Libreria de conexión a mysql-BD

namespace _3OLIDTS_KarlaOvando_04c
{
    public partial class Form1 : Form
    {
        string conexionSQL = "Server=localhost;Port=3306;Database=Formulario;Uid=root;Pwd=1234;"; 

        public Form1()
        {
            InitializeComponent();
            //Creacion de manejadores de eventos
            tbNombre.TextChanged += validarNombre;
            tbApellido.TextChanged += validarApellidos;
            tbEstatura.TextChanged += validarEstatura;
            tbEdad.TextChanged += validarEdad;
            tbTelefono.Leave += validarTelefono;
        }

        private void InsertarRegistro(string nombre, string apellidos, int edad, decimal estatura, string telefono, string genero)
        {
            using (MySqlConnection conection = new MySqlConnection(conexionSQL))
            {
                conection.Open();

                string insertQuery = "INSERT INTO resgistros(nombre, apellidos, edad, estatura, telefono, genero) " +
                    "VALUES (@Nombre, @Apellidos, @Edad, @Estatura, @Telefono, @Genero)";
                using (MySqlCommand command = new MySqlCommand(insertQuery, conection))
                {
                    command.Parameters.AddWithValue("@Nombre", nombre);
                    command.Parameters.AddWithValue("@Apellidos", apellidos);
                    command.Parameters.AddWithValue("@Edad", edad);
                    command.Parameters.AddWithValue("@Estatura", estatura);
                    command.Parameters.AddWithValue("@Telefono", telefono);
                    command.Parameters.AddWithValue("@Genero", genero);

                    command.ExecuteNonQuery();
                }
                conection.Close();
            }
        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para el nombre", "Error Nombre", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textbox.Clear();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EdadValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor entero valido para la edad", "Error Edad", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }

        private void validarApellidos(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para el apellidos", "Error Nombre", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textbox.Clear();
            }
        }

        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (textbox.Text.Length == 10 && EsEnteroValido10Digitos(textbox.Text))
            {
                textbox.BackColor = Color.Green;
            }
            else
            {
                textbox.BackColor = Color.Red;
                MessageBox.Show("Ingrese un telefono de 10 dígitos", "Error telefono", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }

        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EstaturaValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para la estatura", "Error Estatura", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }

        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }

        private bool EstaturaValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
            //return false;
        }

        private bool EdadValida(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
            //return false;
        }

        private bool EsEnteroValido10Digitos(string valor)
        {
            //long resultado;
            //return long.TryParse(valor, out resultado) && valor.Length == 10;
            return valor.Length == 10 && valor.All(char.IsDigit) && long.TryParse(valor, out _);
            //string formato = @"^\d{10}$";
            //return Regex.IsWatch(valor, formato);
        }

        private void lbNombre_Click(object sender, EventArgs e)
        {

        }

        private void bnLimpiar_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void bnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellido.Text;
            string edad = tbEdad.Text;
            string telefono = tbTelefono.Text;
            string estatura = tbEstatura.Text;

            string genero = "";

            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }

            if (!string.IsNullOrEmpty(tbApellido.Text) && !string.IsNullOrEmpty(tbNombre.Text) && !string.IsNullOrEmpty(tbEdad.Text) && !string.IsNullOrEmpty(tbEstatura.Text) && !string.IsNullOrEmpty(tbTelefono.Text))
            {
                // Guardar en archivo de texto (como en el original)
                string datos = $"Nombre:{nombre}\n\rApellidos:{apellidos}\n\r" +
                    $"Telefono:{telefono}\n\rEdad:{edad}\n\rEstatura:{estatura}\n\rGenero:{genero}\n\r";
                //el \r es inicio de renglon
                //MessageBox.Show(datos,"Valores ingresados", MessageBoxButtons.OK,MessageBoxIcon.Information);
                string ruta = "C:\\Users\\KARLA\\Downloads\\3OLIDTS2025.txt";
                //string ruta = "C:/Users/KARLA/Downloads/3OLIDTS2025.txt"; 
                //string ruta = @"C:\Users\KARLA\Downloads\3OLIDTS2025.txt";
                bool archivoExiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExiste)
                    {
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }

                // Ahora también guardar en la base de datos
                // Nota: Convertimos edad a entero y estatura a decimal
                if (int.TryParse(edad, out int edadInt) && decimal.TryParse(estatura, out decimal estaturaDecimal))
                {
                    try
                    {
                        InsertarRegistro(nombre, apellidos, edadInt, estaturaDecimal, telefono, genero);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al guardar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("La edad y estatura deben ser valores numéricos válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                MessageBox.Show(datos, "Valores ingresados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}