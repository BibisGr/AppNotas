namespace AppNotas
{
    public partial class Form1 : Form
    {
        List<Alumno> alumnos = new List<Alumno>();
        int contador = 0;
        private string rutaEscribir = "c://";

        public Form1()
        {
            InitializeComponent();
            string name = nameTB.Text;
            string lastName = lastNameTB.Text;
        }

        private void addBTN_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                Alumno alumnoNew = new Alumno(contador, nameTB.Text, lastNameTB.Text,
                    (float)nota1NUD.Value, (float)nota2NUD.Value, (float)nota3NUD.Value);
                alumnos.Add(alumnoNew);
                notaFinalTB.Text = alumnoNew.CalcularPromedio().ToString();
                contador++;
                limpiarCampos();
                pasarLista(alumnos);
            }
            else
            {
                MessageBox.Show("Debe completar los campos de nombre y apellido");
            }

        }
        private bool validarDatos()
        {
            if (nameTB.Text == "" || lastNameTB.Text == "")
            {
                return false;
            }
            else return true;
        }

        private void limpiarCampos()
        {
            nameTB.Text = "";
            lastNameTB.Text = "";
            nota1NUD.Value = 0;
            nota2NUD.Value = 0;
            nota3NUD.Value = 0;
            notaFinalTB.Text = "";
        }
        private void pasarLista(List<Alumno> L)
        {
            lbAlumnos.Items.Clear();
            foreach (Alumno alumno in L)
            {
                lbAlumnos.Items.Add(alumno.Id + "-" + alumno.Name + " " + alumno.LastName + " Nota1 " + alumno.Nota1
                    + " Nota2 " + alumno.Nota2 + " Nota3 " + alumno.Nota3 + " Final " + alumno.Notafinal);
            }
        }

        private void nota1NUD_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nota2NUD_ValueChanged(object sender, EventArgs e)
        {
        }

        private void nota3NUD_ValueChanged(object sender, EventArgs e)
        {
        }

        private void updateBTN_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                int seleccionado = extraerSeleccionado();

                foreach (Alumno a in alumnos)
                {
                    if (a.Id == seleccionado)
                    {
                        a.LastName = lastNameTB.Text;
                        a.Name = nameTB.Text;
                        a.Nota1 = (float)nota1NUD.Value;
                        a.Nota2 = (float)nota2NUD.Value;
                        a.Nota3 = (float)nota3NUD.Value;
                        a.Notafinal = a.CalcularPromedio();
                    }
                }
                limpiarCampos();
                pasarLista(alumnos);
            }
            else
            {
                MessageBox.Show("Debe completar los campos de nombre y apellido");
            }
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                int seleccionado = extraerSeleccionado();

                foreach (Alumno a in alumnos)
                {
                    if (a.Id == seleccionado)
                    {
                        alumnos.Remove(a);
                        break;
                    }
                }
                limpiarCampos();
                pasarLista(alumnos);
            }
            else
            {
                MessageBox.Show("Debe completar los campos de nombre y apellido");
            }
        }

        private void lbAlumnos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int seleccionado = extraerSeleccionado();
            foreach (Alumno a in alumnos)
            {
                if (a.Id == seleccionado)
                {
                    lastNameTB.Text = a.LastName;
                    nameTB.Text = a.Name;
                    nota1NUD.Value = (decimal)a.Nota1;
                    nota2NUD.Value = (decimal)a.Nota2;
                    nota3NUD.Value = (decimal)a.Nota3;
                    notaFinalTB.Text = a.Notafinal.ToString();
                }
            }
        }

        private int extraerSeleccionado()
        {
            int seleccionado;
            if (lbAlumnos.SelectedIndex != -1)
            {
                String[] trozos = lbAlumnos.SelectedItem.ToString().Split('-');

                seleccionado = int.Parse(trozos[0]);
            }
            else { seleccionado = -1; }
            return seleccionado;
        }

        private void save_Click(object sender, EventArgs e)
        {
            if(saveFileDialog1.ShowDialog()== DialogResult.OK)
            {
                rutaEscribir = saveFileDialog1.FileName;
                fileRutaTB.Text = rutaEscribir;
                escribirAlumno();
            }
        }

        private void escribirAlumno()
        {
            if (rutaEscribir != null) 
            {
                StreamWriter salida = File.CreateText(rutaEscribir);
                foreach(Alumno a in alumnos)
                {
                    salida.WriteLine(a.Id + ";" + a.Name + ";" + a.LastName + ";" + a.Nota1
                    + ";" + a.Nota2 + ";" + a.Nota3);

                }
                salida.Close();
            }   
        }

        private void Open_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog()== DialogResult.OK)
            {
                rutaEscribir = openFileDialog1.FileName;
                fileRutaTB.Text = rutaEscribir;
                cargarLista();
                rellenarDatos();
            }
        }

        private void rellenarDatos()
        {
            lbAlumnos.Items.Clear();
            foreach(Alumno a in alumnos)
            {
                lbAlumnos.Items.Add(a.Name + "-" + a.LastName + " " + a.Nota1 + " " + a.Nota2 + " " + +a.Nota3 + " Nota Final" +  a.Notafinal);
            }
        }

        private void cargarLista()
        {
            alumnos.Clear();
            StreamReader entrada = File.OpenText(rutaEscribir);
            String linea = entrada.ReadLine();
            while(linea != null)
            {
                String[] trozos = linea.Split(';');
                Alumno alumno = new Alumno(int.Parse(trozos[0]), trozos[1], trozos[2],
                    float.Parse(trozos[3]), float.Parse(trozos[4]), float.Parse(trozos[5]));
                alumnos.Add(alumno);
                linea = entrada.ReadLine();
            }
            entrada.Close();

        }
    }
}
