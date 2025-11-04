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
    public partial class frmUsuarios : Form
    {
        string nombreAnterior;
        public frmUsuarios()
        {
            InitializeComponent();
            Listar();
            this.CargarRoles();
        }   

        //Insertar usuario
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty || cmbRol.Text == string.Empty || txtEmail.Text == string.Empty)
                {
                    this.mensajeError("Favor ingresar los datos indicados");
                    errorProvider1.SetError(txtNombre, "Ingrese un nombre para la categoria");
                }
                else
                {
                    respuesta = NUsuario.Insertar(Convert.ToInt32( cmbRol.SelectedValue), txtNombre.Text, cmbTipoDocumento.Text, txtNumeroDocumento.Text, txtDireccion.Text, txtTelefono.Text, txtEmail.Text, txtClave.Text);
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
        //Actualizar usuario
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty || cmbRol.Text == string.Empty || txtEmail.Text == string.Empty)
                {
                    this.mensajeError("Ingrese los datos indicados");
                    errorProvider1.SetError(txtNombre, "El nombre no puede estar vacio");
                }
                else
                {
                    respuesta = NUsuario.Actualizar(Convert.ToInt32(txtId.Text), Convert.ToInt32(cmbRol.SelectedValue), txtNombre.Text, cmbTipoDocumento.Text, txtNumeroDocumento.Text, txtDireccion.Text, txtTelefono.Text, txtEmail.Text, txtClave.Text, this.nombreAnterior);

                    if (respuesta.Equals("OK"))
                    {
                        this.MensajeOK("El usuario se actualizo correctamente");
                        this.Limpiar();
                        this.Listar();
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }
        //Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Listar();
            TabControl1.SelectedIndex = 0;
        }
        //Desactivar usuario
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea desactivar los usuarios seleccionados?", "Desactivar usuario", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NUsuario.Desactivar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("Lo(s) usuario(s) fueron desactivados correctamente");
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
        //Eliminar usuario
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea eliminar los usuarios seleccionados?", "Eliminar usuarios", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NUsuario.Eliminar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK($"El usuario {row.Cells[5].Value} se elimino correctamente");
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
        //Activar usuario
        private void btnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea activar los usuario(s) seleccionados?", "Activar usuario", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NUsuario.Activar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("Lo(s) usuario(s) fueron activados correctamente");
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
        //Seleccionar para que aparezcan los botones
        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeleccionar.Checked)
            {
                dgvListado.Columns[0].Visible = true;
                btnActivar.Visible = true;
                btnDesactivar.Visible = true;
                btnEliminar.Visible = true;
            }
            else
            {
                dgvListado.Columns[0].Visible = false;
                btnActivar.Visible = false;
                btnDesactivar.Visible = false;
                btnEliminar.Visible = false;
            }
        }
        //Boton buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
        //Doble click para cargar informacion en el mantenimiento
        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;

                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                cmbRol.Text = dgvListado.CurrentRow.Cells["Rol"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                cmbTipoDocumento.Text = dgvListado.CurrentRow.Cells["Tipo_Documento"].Value.ToString();
                txtNumeroDocumento.Text = dgvListado.CurrentRow.Cells["Num_Documento"].Value.ToString();
                txtDireccion.Text = dgvListado.CurrentRow.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = dgvListado.CurrentRow.Cells["Telefono"].Value.ToString();
                txtEmail.Text = dgvListado.CurrentRow.Cells["Email"].Value.ToString();

                TabControl1.SelectedIndex = 1;

                this.nombreAnterior = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        //Click para seleccionar
        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkSeleccion = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chkSeleccion.Value = !Convert.ToBoolean(chkSeleccion.Value);
            }
        }
        //Listar usuario
        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NUsuario.Listar();
                this.formato();
                this.Limpiar();
                lblTotal.Text = $"Total de Registros:\t{dgvListado.Rows.Count}";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        //Buscar usuario
        private void Buscar()
        {
            dgvListado.DataSource = NUsuario.Buscar(txtBuscar.Text);
            this.formato();
            this.Limpiar();
            lblTotal.Text = $"Total de Registros: \t {dgvListado.RowCount}";
        }
        //Mensaje error para ahorrar codigo
        private void mensajeError(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        //Mensaje Ok para ahorrar codigo
        private void MensajeOK(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //Cargar roles
        private void CargarRoles()
        {
            try
            {
                cmbRol.DataSource = NRol.Listar();
                cmbRol.DisplayMember = "nombre";
                cmbRol.ValueMember = "idrol";
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message + ex.StackTrace);
                }
            }
        }
        //Dar formato al datagrid 
        private void formato()
        {
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[2].Visible = false;
            dgvListado.Columns[4].Width = 150;
            dgvListado.Columns[5].Width = 150;
            dgvListado.Columns[6].Width = 150;
            dgvListado.Columns[7].Width = 200;
            dgvListado.Columns[8].Width = 150;
            dgvListado.Columns[9].Width = 150;
        }
        //Limpiar campos
        private void Limpiar()
        {
            txtBuscar.Clear();
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[2].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
            btnActualizar.Visible = false;
            btnInsertar.Visible = true;


            txtId.Clear();
            txtNombre.Clear();
            txtNumeroDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtClave.Clear();


            errorProvider1.Clear();
        }

       
    }
}
