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
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistema.Presentacion
{
    public partial class frmArticulos : Form
    {
        string NombreAntetior;
        public frmArticulos()
        {
            InitializeComponent();
            this.Listar();
            this.CargarCategorias();
        }

        //Metodos CRUD
        //Listar articulo
        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NArticulos.Listar();
                this.formato();
                this.Limpiar();
                lblTotal.Text = $"Total de Registros:\t{dgvListado.Rows.Count}";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        //darle formato a data grid
        private void formato()
        {
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[2].Visible = false;
            dgvListado.Columns[3].Visible = false;
            dgvListado.Columns[4].Width = 150;
            dgvListado.Columns[5].Width = 150;
            dgvListado.Columns[6].Width = 200;
            dgvListado.Columns[7].Width = 100;
            dgvListado.Columns[8].Width = 200;
            dgvListado.Columns[9].Width = 100;
        }
        //Limpiar campos
        private void Limpiar()
        {
            txtBuscar.Clear();
            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
            btnActualizar.Visible = false;
            btnInsertar.Visible = true;


            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtCodigoBarras.Clear();
            txtPrecioVenta.Clear();
            txtStock.Clear();
            txtImagen.Clear();
            

            errorProvider1.Clear();
        }
        //Buscar articulo
        private void Buscar()
        {
            dgvListado.DataSource = NArticulos.Buscar(txtBuscar.Text);
            this.formato();
            this.Limpiar();
            lblTotal.Text = $"Total de Registros: \t {dgvListado.RowCount}";
        }
        //Cargar categorias en combobox
        private void CargarCategorias()
        {
            try
            {
                cmbCategoria.Items.Clear();
                cmbCategoria.DataSource = NArticulos.listarCategoria();
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "idcategoria";
            }
            catch (Exception ex)
            {

                mensajeError(ex.Message + ex.StackTrace);
            }
        }
        //Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
        //Mensaje error para ahorrar codigo
        private void mensajeError(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        //Mensaje OK para ahorrar codigo
        private void MensajeOK(string msg)
        {
            MessageBox.Show(msg, "Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } 
        //Insertar
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty || cmbCategoria.Text == string.Empty || txtPrecioVenta.Text == string.Empty )
                {
                    this.mensajeError("Favor ingresar los datos indicados");
                    errorProvider1.SetError(txtNombre, "Ingrese un nombre para el articulo");
                }
                else
                {
                    respuesta = NArticulos.Insertar(txtCodigoBarras.Text,txtNombre.Text,Convert.ToDecimal( txtPrecioVenta.Text),Convert.ToInt32(txtStock.Text), txtDescripcion.Text, txtImagen.Text, Convert.ToInt32(cmbCategoria.SelectedValue));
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
        //Actualizar
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = "";

                if (txtNombre.Text == string.Empty || cmbCategoria.Text == string.Empty || txtPrecioVenta.Text == string.Empty)
                {
                    this.mensajeError("Ingrese los datos indicados");
                    errorProvider1.SetError(txtNombre, "El nombre no puede estar vacio");
                }
                else
                {
                    respuesta = NArticulos.Actualizar( Convert.ToInt32(txtId.Text) , Convert.ToInt32(cmbCategoria.SelectedValue) , this.NombreAntetior, txtCodigoBarras.Text , txtNombre.Text,Convert.ToDecimal(txtPrecioVenta.Text),Convert.ToInt32(txtStock.Text) ,txtDescripcion.Text, txtImagen.Text);

                    if (respuesta.Equals("OK"))
                    {
                        this.MensajeOK("El articulo se actualizo correctamente");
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
        //Hacer visibles los botones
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
        //Seleccion del data grid
        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkSeleccion = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chkSeleccion.Value = !Convert.ToBoolean(chkSeleccion.Value);
            }
        }
        //Activar
        private void btnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea activar los articulos seleccionados?", "Activar articulos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NArticulos.Activar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("Lo(s) articulo(s) fueron activados correctamente");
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
        //Desactivar
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea desactivar los articulos seleccionados?", "Desactivar articulos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Resultado == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";

                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigo = Convert.ToInt32(row.Cells[1].Value);
                            respuesta = NArticulos.Desactivar(codigo);

                            if (respuesta == "OK")
                            {
                                this.MensajeOK("Lo(s) articulo(s) fueron desactivados correctamente");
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
        //Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Resultado;

                Resultado = MessageBox.Show("Desea eliminar los articulos seleccionados?", "Eliminar articulos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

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
                                this.MensajeOK($"El articulo {row.Cells[2].Value} se elimino correctamente");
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
        //Seleccionar articulo para ediarlo
        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;

                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                cmbCategoria.Text = dgvListado.CurrentRow.Cells["Categoria"].Value.ToString();
                txtCodigoBarras.Text = dgvListado.CurrentRow.Cells["Codigo"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtPrecioVenta.Text = dgvListado.CurrentRow.Cells["Precio_Venta"].Value.ToString();
                txtStock.Text = dgvListado.CurrentRow.Cells["Stock"].Value.ToString();
                txtDescripcion.Text = dgvListado.CurrentRow.Cells["Descripcion"].Value.ToString();
                txtImagen.Text = dgvListado.CurrentRow.Cells["Imagen"].Value.ToString();

                TabControl1.SelectedIndex = 1;

                this.NombreAntetior = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        //Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Listar();
            TabControl1.SelectedIndex = 0;
        }
    }
}
