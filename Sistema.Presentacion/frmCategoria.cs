using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{
    public partial class frmCategoria : Form
    {
        string NombreAntetior;
        public frmCategoria()
        {
            InitializeComponent();
        }

        //Metodos CRUD

        private void Listar()
        {
            try
            {
                dgvListado.DataSource = Ncategorias.Listar();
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
            dgvListado.Columns[1].Visible = true;
            dgvListado.Columns[2].Width = 150;
            dgvListado.Columns[3].Width = 300;
            dgvListado.Columns[3].HeaderText = "Descripcion";
            dgvListado.Columns[4].Width = 100;
        }

        private void Buscar()
        {
            dgvListado.DataSource = Ncategorias.Buscar(txtBuscar.Text);
            this.formato();
            this.Limpiar();
            lblTotal.Text = $"Total de Registros: \t {dgvListado.RowCount}";
        }

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            this.Listar();

        }
        private void Limpiar()
        {
            txtBuscar.Clear();
            dgvListado.Columns[0].Visible =false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
            btnActualizar.Visible = false;
            btnInsertar.Visible = true;

            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            errorProvider1.Clear();
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
        //Metodo para mostrar mensaje de error
        private void mensajeError(string msg)
        {
            MessageBox.Show(msg,"Sistema de ventas",MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void MensajeOK(string msg)
        {
            MessageBox.Show(msg,"Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if(txtNombre.Text == string.Empty || txtId.Text == string.Empty)
                {
                    this.mensajeError("Ingrese los datos indicados");
                    errorProvider1.SetError(txtNombre, "El nombre no puede estar vacio");
                }
                else
                {
                    respuesta = Ncategorias.Actualizar(Convert.ToInt32(txtId.Text),this.NombreAntetior , txtNombre.Text , txtDescripcion.Text);

                    if(respuesta.Equals("OK"))
                    {
                        this.MensajeOK("La categoria se actualizo correctamente");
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

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty)
                {
                    this.mensajeError("Favor ingresar los datos indicados");
                    errorProvider1.SetError(txtNombre, "Ingrese un nombre para la categoria");
                }
                else
                {
                    respuesta = Ncategorias.Insertar(txtNombre.Text, txtDescripcion.Text);
                    if (respuesta.Equals("OK"))
                    {
                        this.MensajeOK("Se inserto la categoria correctamente");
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

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;
                
                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = dgvListado.CurrentRow.Cells["Descripcion"].Value.ToString();

                TabControl1.SelectedIndex = 1;

                this.NombreAntetior = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message );
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Listar();
            TabControl1.SelectedIndex = 0;
        }

        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if(chkSeleccionar.Checked )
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

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkSeleccion = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chkSeleccion.Value = !Convert.ToBoolean(chkSeleccion.Value);
            }
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

               Resultado = MessageBox.Show("Desea activar los registros seleccionados?","Activar categorias", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if(Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = Ncategorias.Activar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("La(s) categotira(s) fueron activados correctamente");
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

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea desactivar los registros seleccionados?", "Desactivar categorias", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = Ncategorias.Desactivar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("La(s) categotira(s) fueron desactivadas correctamente");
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea eliminar los registros seleccionados?", "Eliminar categorias", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = Ncategorias.Eliminar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK($"La categoria {row.Cells[2].Value} se elimino correctamente");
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
    }
}
