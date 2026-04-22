using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fakultet
{
    public partial class frmUnosStudenata : Form
    {
        public Student student;
        public frmUnosStudenata()
        {
            InitializeComponent();
        }

        public string VratiCombo()
        {
            return comboBox1.Text;
        }
        public string VratiPol()
        {
            string pom = "";
            foreach (RadioButton rb in groupBox1.Controls)
            {
                if (rb.Checked)
                {
                    pom = rb.Text;
                }
            }
            return pom;
        }

        private void btnPrihvati_Click(object sender, EventArgs e)
        {
            if(!String.IsNullOrEmpty(tbIme.Text) && !String.IsNullOrEmpty(tbGodinaR.Text) && !String.IsNullOrEmpty(VratiCombo()))
            {
                student = new Student();
                student.Ime = tbIme.Text;
                student.Pol = VratiPol();
                student.Smer = VratiCombo();
                student.GodRodjenja = int.Parse(tbGodinaR.Text);
                MessageBox.Show("Uspesno uneto!","Potvrda!",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Popunite sva polja!","Upozorenje!",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            tbGodinaR.Clear();
            tbIme.Clear();
            comboBox1.Items.Clear();
            rbMuski.Checked = false;
            rbZenski.Checked = false;
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbGodinaR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar != (char)8 && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void comboBox1_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(comboBox1.Text))
            {
                errorProvider1.SetError(comboBox1, "Polje je obavezno!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(comboBox1, "");
                e.Cancel = false;
            }
        }

        private void tbIme_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(tbIme.Text))
            {
                errorProvider1.SetError(tbIme, "Polje je obavezno!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbIme, "");
                e.Cancel = false;
            }
        }
    }
}
