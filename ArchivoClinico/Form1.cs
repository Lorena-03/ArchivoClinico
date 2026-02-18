using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace ArchivoClinico
{
    public partial class Form1 : Form
    {
        private DataTable tabla;
        private int indice = 1;

        public Form1()
        {
            InitializeComponent();

            InicializarTabla();
            InicializarComboBox();
        }

        //INICIALIZACIONES
        private void InicializarComboBox()
        {
            cmbTipoArchivo.Items.Clear();
            cmbTipoArchivo.Items.Add("Secuencial");
            cmbTipoArchivo.Items.Add("Indexado");
            cmbTipoArchivo.Items.Add("Directo");

            if (cmbTipoArchivo.Items.Count > 0)
                cmbTipoArchivo.SelectedIndex = 0;
        }

        private void InicializarTabla()
        {
            tabla = new DataTable();
            tabla.Columns.Add("ID", typeof(int));
            tabla.Columns.Add("Nombre", typeof(string));
            tabla.Columns.Add("Edad", typeof(int));
            tabla.Columns.Add("Habitacion", typeof(string));
            tabla.Columns.Add("FechaEntrada", typeof(DateTime));
            tabla.Columns.Add("FechaSalida", typeof(DateTime));

            dgvPacientes.DataSource = tabla;
        }

        //AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtEdad.Text == "" || txtHabitacion.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            DataRow fila = tabla.NewRow();
            fila["ID"] = indice++;
            fila["Nombre"] = txtNombre.Text;
            fila["Edad"] = int.Parse(txtEdad.Text);
            fila["Habitacion"] = txtHabitacion.Text;
            fila["FechaEntrada"] = dtpEntrada.Value.Date;
            fila["FechaSalida"] = dtpSalida.Value.Date;

            tabla.Rows.Add(fila);
            LimpiarCampos();
        }

        //GUARDAR
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos|*.txt;*.dat";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                switch (cmbTipoArchivo.Text)
                {
                    case "Secuencial":
                        GuardarSecuencial(sfd.FileName);
                        break;

                    case "Indexado":
                        GuardarIndexado(sfd.FileName);
                        break;

                    case "Directo":
                        GuardarDirecto(sfd.FileName);
                        break;
                }
            }
        }

        private void GuardarSecuencial(string ruta)
        {
            using StreamWriter sw = new StreamWriter(ruta);
            foreach (DataRow f in tabla.Rows)
            {
                sw.WriteLine($"{f["ID"]}|{f["Nombre"]}|{f["Edad"]}|{f["Habitacion"]}|{((DateTime)f["FechaEntrada"]).ToShortDateString()}|{((DateTime)f["FechaSalida"]).ToShortDateString()}");
            }
            MessageBox.Show("Archivo Secuencial guardado correctamente");
        }

        private void GuardarIndexado(string ruta)
        {
            string rutaIndice = Path.Combine(
                Path.GetDirectoryName(ruta) ?? "",
                "indice.txt");

            using StreamWriter datos = new StreamWriter(ruta);
            using StreamWriter indiceFile = new StreamWriter(rutaIndice);

            int posicion = 0;
            foreach (DataRow f in tabla.Rows)
            {
                datos.WriteLine($"{f["ID"]}|{f["Nombre"]}|{f["Edad"]}|{f["Habitacion"]}|{((DateTime)f["FechaEntrada"]).ToShortDateString()}|{((DateTime)f["FechaSalida"]).ToShortDateString()}");
                indiceFile.WriteLine($"{f["Nombre"]}={posicion}");
                posicion++;
            }

            MessageBox.Show("Archivo Indexado guardado con índice");
        }

        private void GuardarDirecto(string ruta)
        {
            using FileStream fs = new FileStream(ruta, FileMode.Create);
            using BinaryWriter bw = new BinaryWriter(fs);

            foreach (DataRow f in tabla.Rows)
            {
                bw.Write((int)f["ID"]);
                bw.Write(f["Nombre"].ToString().PadRight(30));
                bw.Write((int)f["Edad"]);
                bw.Write(f["Habitacion"].ToString().PadRight(10));
                bw.Write(((DateTime)f["FechaEntrada"]).ToBinary());
                bw.Write(((DateTime)f["FechaSalida"]).ToBinary());
            }

            MessageBox.Show("Archivo Directo guardado correctamente");
        }

        //ABRIR
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                tabla.Clear();
                indice = 1;

                if (cmbTipoArchivo.Text == "Directo")
                    AbrirDirecto(ofd.FileName);
                else
                    AbrirTexto(ofd.FileName);
            }
        }

        private void AbrirTexto(string ruta)
        {
            foreach (string linea in File.ReadAllLines(ruta))
            {
                string[] d = linea.Split('|');
                tabla.Rows.Add(
                    indice++,
                    d[1],
                    int.Parse(d[2]),
                    d[3],
                    DateTime.Parse(d[4]),
                    DateTime.Parse(d[5])
                );
            }
        }

        private void AbrirDirecto(string ruta)
        {
            using FileStream fs = new FileStream(ruta, FileMode.Open);
            using BinaryReader br = new BinaryReader(fs);

            while (fs.Position < fs.Length)
            {
                int id = br.ReadInt32();
                string nombre = br.ReadString().Trim();
                int edad = br.ReadInt32();
                string hab = br.ReadString().Trim();
                DateTime entrada = DateTime.FromBinary(br.ReadInt64());
                DateTime salida = DateTime.FromBinary(br.ReadInt64());

                tabla.Rows.Add(id, nombre, edad, hab, entrada, salida);
                indice = id + 1;
            }
        }

        //BUSCAR
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();

            foreach (DataGridViewRow row in dgvPacientes.Rows)
            {
                row.Selected = row.Cells["Nombre"].Value
                    .ToString().ToLower().Contains(texto);
            }
        }

        //MODIFICAR
        private void btnModificar_Click(object sender, EventArgs e)
        {
            dgvPacientes.BeginEdit(true);
        }

        //ELIMINAR 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count > 0)
                dgvPacientes.Rows.RemoveAt(dgvPacientes.SelectedRows[0].Index);
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtHabitacion.Clear();
        }
    }
}
