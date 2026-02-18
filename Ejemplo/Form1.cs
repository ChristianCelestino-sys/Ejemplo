using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Ejemplo
{
    public partial class Form1 : Form
    {
        const string archivoSecuencial = "historico.dat";
        const string archivoIndexado = "indexado.dat";
        const string archivoDirecto = "directo.dat";

        const int nombreLongitud = 20;
        const int maxRegistros = 100;
        const int tamañoRegistro = 4 + (nombreLongitud * 2) + 4; // ID + Nombre + Edad

        public Form1()
        {
            InitializeComponent();

            // Configurar columnas del DataGridView
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Edad", "Edad");
        }

        private void btnInsertarSecuencial_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(archivoSecuencial, true))
            {
                sw.WriteLine($"{txtID.Text}|{txtNombre.Text}|{txtEdad.Text}");
            }
            MessageBox.Show("Insertado en archivo secuencial.");

        }

        private void btnMostrarSecuencial_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            if (!File.Exists(archivoSecuencial)) return;

            foreach (var linea in File.ReadAllLines(archivoSecuencial))
            {
                var partes = linea.Split('|');
                dataGridView1.Rows.Add(partes[0], partes[1], partes[2]);
            }

        }

        private void btnInsertarIndexado_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream(archivoIndexado, FileMode.Append, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs, Encoding.UTF8))
            {
                bw.Write(int.Parse(txtID.Text));
                bw.Write(txtNombre.Text);
                bw.Write(int.Parse(txtEdad.Text));
            }
            MessageBox.Show("Insertado en archivo indexado.");

        }

        private void btnBuscarIndexado_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            int idBuscado = int.Parse(txtID.Text);

            using (FileStream fs = new FileStream(archivoIndexado, FileMode.OpenOrCreate, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8))
            {
                while (fs.Position < fs.Length)
                {
                    int id = br.ReadInt32();
                    string nombre = br.ReadString();
                    int edad = br.ReadInt32();

                    if (id == idBuscado)
                    {
                        dataGridView1.Rows.Add(id, nombre, edad);
                        return;
                    }
                }
            }
            MessageBox.Show("No encontrado en archivo indexado.");

        }

        private int CalcularPosicion(int id) => id % maxRegistros;

        private void btnInsertarDirecto_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            int edad = int.Parse(txtEdad.Text);
            string nombre = txtNombre.Text.PadRight(nombreLongitud).Substring(0, nombreLongitud);

            int posicion = CalcularPosicion(id) * tamañoRegistro;

            using (FileStream fs = new FileStream(archivoDirecto, FileMode.OpenOrCreate, FileAccess.Write))
            {
                fs.Seek(posicion, SeekOrigin.Begin);
                using (BinaryWriter bw = new BinaryWriter(fs, Encoding.Unicode, true))
                {
                    bw.Write(id);
                    bw.Write(nombre.ToCharArray());
                    bw.Write(edad);
                }
            }
            MessageBox.Show("Insertado en archivo directo.");
        }

        private void btnBuscarDirecto_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            int idBuscado = int.Parse(txtID.Text);
            int posicion = CalcularPosicion(idBuscado) * tamañoRegistro;

            using (FileStream fs = new FileStream(archivoDirecto, FileMode.OpenOrCreate, FileAccess.Read))
            {
                if (posicion >= fs.Length)
                {
                    MessageBox.Show("Registro no encontrado.");
                    return;
                }

                fs.Seek(posicion, SeekOrigin.Begin);
                using (BinaryReader br = new BinaryReader(fs, Encoding.Unicode, true))
                {
                    int id = br.ReadInt32();
                    char[] nombreChars = br.ReadChars(nombreLongitud);
                    int edad = br.ReadInt32();

                    if (id == 0)
                    {
                        MessageBox.Show("Registro eliminado.");
                        return;
                    }

                    string nombre = new string(nombreChars).Trim();
                    dataGridView1.Rows.Add(id, nombre, edad);
                }
            }
        }
    }
}