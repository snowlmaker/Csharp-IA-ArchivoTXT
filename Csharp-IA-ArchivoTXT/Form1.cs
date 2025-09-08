using System;
using System.IO;
using System.Windows.Forms;

namespace Csharp_IA_ArchivoTXT
{
    public partial class Form1 : Form
    {
        private string rutaArchivo = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (!ValidarCampos())
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Recopilar datos
            string datos = RecopilarDatos();

            // Mostrar datos
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Guardar en archivo
            GuardarEnArchivo(datos);
        }

        private bool ValidarCampos()
        {
            // Verificar que todos los campos obligatorios estén completos
            if (string.IsNullOrWhiteSpace(tbNombre.Text))
                return false;
            if (string.IsNullOrWhiteSpace(tbApellidos.Text))
                return false;
            if (string.IsNullOrWhiteSpace(tbTelefono.Text))
                return false;
            if (string.IsNullOrWhiteSpace(tbEdad.Text))
                return false;
            if (!rbMasculino.Checked && !rbFemenino.Checked)
                return false;

            return true;
        }

        private string RecopilarDatos()
        {
            // Obtener el género seleccionado
            string genero = "";
            if (rbFemenino.Checked)
                genero = "Femenino";
            else if (rbMasculino.Checked)
                genero = "Masculino";

            // Crear cadena con todos los datos
            return $"Nombre: {tbNombre.Text}\r\n" +
                   $"Apellidos: {tbApellidos.Text}\r\n" +
                   $"Telefono: {tbTelefono.Text}\r\n" +
                   $"Edad: {tbEdad.Text}\r\n" +
                   $"Estatura: {tbEstatura.Text}\r\n" +
                   $"Genero: {genero}\r\n" +
                   $"Fecha de registro: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" +
                   new string('-', 30);
        }

        private void GuardarEnArchivo(string datos)
        {
            try
            {
                // Si no se ha seleccionado un archivo, pedir al usuario
                if (string.IsNullOrEmpty(rutaArchivo))
                {
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "Archivos de texto|*.txt|Todos los archivos|*.*";
                    saveDialog.Title = "Guardar archivo de registro";
                    saveDialog.DefaultExt = "txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        rutaArchivo = saveDialog.FileName;
                    }
                    else
                    {
                        return; // El usuario canceló
                    }
                }

                // Determinar si el archivo ya existe
                bool archivoExiste = File.Exists(rutaArchivo);

                // Guardar los datos
                using (StreamWriter writer = new StreamWriter(rutaArchivo, true))
                {
                    if (archivoExiste)
                    {
                        writer.WriteLine(); // Línea en blanco para separar registros
                    }
                    writer.WriteLine(datos);
                }

                MessageBox.Show($"Datos guardados correctamente en:\n{rutaArchivo}", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en archivo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            // Limpiar todos los campos
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;

            // Establecer foco en el primer campo
            tbNombre.Focus();
        }
    }
}