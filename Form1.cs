namespace proyecto5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras, tecla de retroceso y espacio
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void txtNombreApellido_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Convierte todo a minúsculas y luego la primera letra a mayúscula
                string texto = txt.Text.ToLower();
                txt.Text = char.ToUpper(texto[0]) + texto.Substring(1);

                // Mueve el cursor al final para que no salte de posición
                txt.SelectionStart = txt.Text.Length;
            }
        }


        private void txtSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y teclas de control (como Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                // Evitar borrar la fila nueva vacía
                if (dataGridView1.Rows[e.RowIndex].IsNewRow)
                    return;

                var confirm = MessageBox.Show("¿Desea eliminar este registro?", "Confirmar",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ruta = ofd.FileName;
                    pictureBox1.Image = Image.FromFile(ruta);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    textBox4.Text = ruta;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Validar que haya imagen
            if (pictureBox1.Image == null || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Debe seleccionar una imagen antes de guardar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar campos de texto
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                (!radioButton3.Checked && !radioButton2.Checked) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Complete todos los campos antes de guardar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sexo = radioButton3.Checked ? "Hombre" : "Mujer";

            // Agregar fila con todos los datos, incluyendo imagen y ruta
            dataGridView1.Rows.Add(
                textBox1.Text,                       // Apellido
                textBox2.Text,                       // Nombre
                dateTimePicker1.Value.ToShortDateString(), // Fecha
                sexo,                                // Sexo
                textBox3.Text,
                "Eliminar",                           // Eliminar
                pictureBox1.Image,                   // Foto
                textBox4.Text                     // Ruta
            );

            // Limpiar campos
            textBox1.Clear();
            textBox2.Clear();
            radioButton3.Checked = false;
            radioButton2.Checked = false;
            textBox3.Clear();
            textBox4.Clear();
            pictureBox1.Image = null;
            dateTimePicker1.Value = DateTime.Today;

            // Luego de guardar, actualizamos el color de la fila correspondiente
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells["Saldo"].Value != null &&
                    decimal.TryParse(fila.Cells["Saldo"].Value.ToString(), out decimal saldo))
                {
                    if (saldo < 50)
                    {
                        fila.DefaultCellStyle.BackColor = Color.Red;
                        fila.DefaultCellStyle.ForeColor = Color.White; // para que el texto
                    }
                    else
                        {
                            // Restaurar color por defecto si no sea legible
                            //cumple la condición
                            fila.DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
                            fila.DefaultCellStyle.ForeColor = dataGridView1.DefaultCellStyle.ForeColor;
                        }
                    }
                }

            }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Evitar columnas duplicadas si ya existen
            if (dataGridView1.Columns["Foto"] == null)
            {
                var colFoto = new DataGridViewImageColumn();
                colFoto.Name = "Foto";
                colFoto.HeaderText = "Foto";
                colFoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dataGridView1.Columns.Add(colFoto);
            }

            if (dataGridView1.Columns["Ruta"] == null)
            {
                var colRuta = new DataGridViewTextBoxColumn();
                colRuta.Name = "Ruta";
                colRuta.HeaderText = "Ruta";
                colRuta.Visible = true; // Cambia a false si querés ocultarla
                dataGridView1.Columns.Add(colRuta);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                // Imagen
                if (dataGridView1.CurrentRow.Cells["Foto"].Value is Image img)
                {
                    pictureBox1.Image = img;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox1.Image = null;
                }

                // Ruta
                textBox4.Text = dataGridView1.CurrentRow.Cells["Ruta"].Value?.ToString() ?? "";
            }
        }

    }

}

