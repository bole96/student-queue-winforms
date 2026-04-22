using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fakultet
{
    public partial class frmSkola : Form
    {
        frmUnosStudenata frm;
        Queue<Student> redStudenata;
        public frmSkola()
        {
            InitializeComponent();
            redStudenata = new Queue<Student>();
        }

        public void Prikaz()
        {
            listBox1.Items.Clear();
            foreach(Student student in redStudenata)
            {
                listBox1.Items.Add(student);
            }
        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            frm = new frmUnosStudenata();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                redStudenata.Enqueue(frm.student);
                Prikaz();
            }
        }

        private void btnIzbaci_Click(object sender, EventArgs e)
        {
            if(redStudenata.Count > 0)
            {
                redStudenata.Dequeue();
                MessageBox.Show("Student izbacen!","Potvrda!",MessageBoxButtons.OK,MessageBoxIcon.Information);
                Prikaz();
            }
            else
            {
                MessageBox.Show("Nema studenata!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnIzbaciSve_Click(object sender, EventArgs e)
        {
            if (redStudenata.Count > 0)
            {
                redStudenata.Clear();
                MessageBox.Show("Svi studenti izbaceni!", "Potvrda!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Prikaz();
            }
            else
            {
                MessageBox.Show("Nema studenata!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
               
        }

        private void btnExport_Click(object sender, EventArgs e)
        {

            using (StreamWriter sw = new StreamWriter("studenti.txt"))
            {
                foreach(Student s in  redStudenata)
                {
                    sw.WriteLine(s);
                }
                MessageBox.Show("Uspesno sacuvano!", "Potvrda!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
