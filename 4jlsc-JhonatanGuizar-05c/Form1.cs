using _4jlsc_JhonatanGuizar_05c._4JLSC_JhonatanGuizar_04cs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace _4jlsc_JhonatanGuizar_05c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double altura = Convert.ToDouble(tbAltura.Text);
                double basefig = Convert.ToDouble(tbBase.Text);
                double radio = Convert.ToDouble(tbRadio.Text);

                if (rbCuadrilatero.Checked && basefig != 0 && altura != 0)
                {
                    Cuadrilatero figura = new Cuadrilatero(basefig, altura);
                    double area = figura.Area();
                    string descripcion = figura.Descripcion();
                    MessageBox.Show($"El área es: {area} - {descripcion}", "Opción 1 - Cuadrilátero", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (rbTriangulo.Checked && basefig != 0 && altura != 0)
                {
                    Triangulo figura = new Triangulo(basefig, altura);
                    double area = figura.Area();
                    string descripcion = figura.Descripcion();
                    MessageBox.Show($"El área es: {area} - {descripcion}", "Opción 2 - Triángulo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (rbCirculo.Checked && radio != 0)
                {
                    Circulo figura = new Circulo(radio);
                    double area = figura.Area();
                    string descripcion = figura.Descripcion();
                    MessageBox.Show($"El área es: {area} - {descripcion}", "Opción 3 - Círculo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ingrese valores diferentes a cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception i)
            {
                MessageBox.Show("Ingrese valores correctos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
