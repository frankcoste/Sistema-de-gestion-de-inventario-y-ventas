using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class frmClientes : Form
    {
        string NombreAnterior;
        public frmClientes()
        {
            InitializeComponent();
            Listar();
            formato();
        }
        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NPersona.ListarClientes();
                this.formato();
                this.Limpiar();
                lblTotal.Text = $"Total de Registros:\t{dgvListado.Rows.Count}";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        private void formato()
        {
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[2].Visible = false;

        }
        //Limpiar campos
        private void Limpiar()
        {
            txtBuscar.Clear();
            dgvListado.Columns[0].Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
            btnActualizar.Visible = false;
            btnInsertar.Visible = true;


            txtId.Clear();
            txtId.Clear();
            txtNombre.Clear();
            txtNumDocumento.Clear();
            txtDireccion.Clear();
            txtNumero.Clear();
            txtEmail.Clear();
            cmbTipoDocumento.SelectedIndex = 0;


            errorProvider1.Clear();
        }
        private void Buscar()
        {
            dgvListado.DataSource = NPersona.BuscarClientes(txtBuscar.Text);
            this.formato();
            this.Limpiar();
            lblTotal.Text = $"Total de Registros: \t {dgvListado.RowCount}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
        private void mensajeError(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        //Mensaje OK para ahorrar codigo
        private void MensajeOK(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty || txtEmail.Text == string.Empty)
                {
                    this.mensajeError("Favor ingresar los datos indicados");
                    errorProvider1.SetError(txtNombre, "Ingrese un nombre para el articulo");
                }
                else
                {
                    respuesta = NPersona.Insertar("Cliente", txtNombre.Text, cmbTipoDocumento.Text, txtNumDocumento.Text, txtDireccion.Text, txtNumero.Text, txtEmail.Text);
                    if (respuesta.Equals("OK"))
                    {
                        this.MensajeOK("Se inserto el usuario correctamente");
                        this.Limpiar();
                        this.Listar();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";
                

                if (txtNombre.Text == string.Empty || txtEmail.Text == string.Empty)
                {
                    this.mensajeError("Ingrese los datos indicados");
                    errorProvider1.SetError(txtNombre, "El nombre no puede estar vacio");
                }
                else
                {
                    
                    respuesta = NPersona.Actualizar(Convert.ToInt32(txtId.Text),"Cliente",this.NombreAnterior.ToString(), txtNombre.Text, cmbTipoDocumento.Text, txtNumDocumento.Text, txtDireccion.Text, txtNumero.Text, txtEmail.Text);

                    if (respuesta.Equals("OK"))
                    {
                        this.MensajeOK("la persona se actualizo correctamente");
                        this.Limpiar();
                        this.Listar();
                    }
                    else
                    {
                        mensajeError(respuesta);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeleccionar.Checked)
            {
                dgvListado.Columns[0].Visible = true;
                btnEliminar.Visible = true;
            }
            else
            {
                dgvListado.Columns[0].Visible = false;
                btnEliminar.Visible = false;
            }
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkSeleccion = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chkSeleccion.Value = !Convert.ToBoolean(chkSeleccion.Value);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea eliminar los clientes seleccionados?", "Eliminar clientes", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NPersona.Eliminar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK($"El Cliente {row.Cells[3].Value} se elimino correctamente");
                            }
                            else
                            {
                                this.mensajeError(respuesta);
                            }
                        }
                    }
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;

                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                cmbTipoDocumento.Text = dgvListado.CurrentRow.Cells["Tipo_Documento"].Value.ToString();
                txtNumDocumento.Text = dgvListado.CurrentRow.Cells["Num_Documento"].Value.ToString();
                txtDireccion.Text = dgvListado.CurrentRow.Cells["Direccion"].Value.ToString();
                txtNumero.Text = dgvListado.CurrentRow.Cells["Telefono"].Value.ToString();
                txtEmail.Text = dgvListado.CurrentRow.Cells["Email"].Value.ToString();
                
                TabControl1.SelectedIndex = 1;

                this.NombreAnterior = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Listar();
            this.Limpiar();
            TabControl1.SelectedIndex = 0;
        }
    }
}
