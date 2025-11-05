using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Doble
{
    public partial class Form1 : Form
    {
        //Instancia de la lista doble
        private ListaDoble lista;
        public Form1()
        {
            InitializeComponent();
            //inicializar la lista
            lista = new ListaDoble();
            this.Text = "Lista Doblemente enlazada";
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDato.Text, out int dato))
            {
                lista.InsertarFinal(dato);
                MessageBox.Show($"Nodo con dato '{dato}' insertado al final.", "Inserción Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDato.Clear();
                txtDato.Focus();

                // Opcional: Refrescar la vista por defecto al insertar
                RecorrerYMostrar(lista.RecorrerAdelante());
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un número entero válido.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDato.Clear();
                txtDato.Focus();
            }
        }

        private void btnRecorrerAdelante_Click(object sender, EventArgs e)
        {
            List<string> recorrido = lista.RecorrerAdelante();
            RecorrerYMostrar(recorrido, "Recorrido Adelante (Inicio -> Fin)");
        }

        private void btnRecorrerAtras_Click(object sender, EventArgs e)
        {
            List<string> recorrido = lista.RecorrerAtras();
            RecorrerYMostrar(recorrido, "Recorrido Atrás (Fin -> Inicio)");
        }

        private void RecorrerYMostrar(List<string> recorrido, string titulo = "Estado Actual")
        {
            lstRecorrido.Items.Clear();
            lstRecorrido.Items.Add($"--- {titulo} ---");
            foreach (string item in recorrido)
            {
                lstRecorrido.Items.Add(item);
            }
            lstRecorrido.Items.Add("------------------------");
        }
    }
}
