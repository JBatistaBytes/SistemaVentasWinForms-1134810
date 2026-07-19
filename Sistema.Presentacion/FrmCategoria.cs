using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmCategoria : Form
    {
        private int id;
        private string nombreAnterior;

        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await this.Eliminar();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        #region "Mis Metodos"

        //metodo para resetar la interfaz
        private void Limpiar()
        {
            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtDescripcion.Clear();


            btnInsertar.Visible = true;
            btnActualizar.Visible = false;

            DgvListado.Columns[0].Visible = false;

            btnActivar.Visible = false;
            btnEliminar.Visible = false;
            BtnDesactivar.Visible = false;

            ChkSeleccionar.Checked = false;
        }

        //Metodo para mostrar un mensaje de cuando algo salga bien
        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Metodo para mostrar un mensaje de cuando algo salga mal
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        //Funcion para darle formato al DataGridView
        private void Formato()
        {
            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;
            DgvListado.Columns[2].Width = 225;
            DgvListado.Columns[2].HeaderText = "Nombre Categoria";
            DgvListado.Columns[3].Width = 590;
            DgvListado.Columns[3].HeaderText = "Descripcion";
            DgvListado.Columns[4].Width = 120;
        }

        //Listar categorias
        private async Task Listar()
        {
            try
            {
                //llenar el DataGridView con el DataTable
                DgvListado.DataSource = await NCategoria.ListarAsync();
                this.Formato();
                this.Limpiar();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";

            }
            catch (Exception ex)
            {

                this.MensajeError(ex.Message);
            }
        }
        //Insertar una categoria
        private async Task Insertar()
        {
            try
            {
                string Respuesta = "";
                //Validar que los campos obligatorios esten completos
                if (TxtNombre.Text == string.Empty)
                {
                    this.MensajeError("Debe completar los campos obligatorios");
                }
                else
                {
                    Respuesta = await NCategoria.InsertarAsync(TxtNombre.Text.Trim(), TxtDescripcion.Text.Trim());
                    if (Respuesta == "OK")
                    {
                        MensajeOk("La categoria se guardo Correctamente");
                        await this.Listar();
                        TabPrincipal.SelectedIndex = 0;

                    }
                    else
                    {
                        MensajeError(Respuesta);
                    }
                }
            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }

        //Actualizar una Categoria
        /*private void SeleccionarActulizar()
        {
            try
            {
                this.Limpiar();
                btnInsertar.Visible = false;
                btnActualizar.Visible = true;

                id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
                TxtNombre.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                nombreAnterior = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Descripcion"].Value);

                //nos movemos automaticamente al tab mantenimiento
                TabPrincipal.SelectedIndex = 1;
                
                
            }
            catch (Exception ex)
            {

                MensajeError("Se debe seleccionar una categoria");
            }
        }*/

        private async Task Actualizar()
        {
            try
            {
                string Respuesta = "";

                if (TxtNombre.Text == string.Empty)
                {
                    MensajeError("Debe completar los campos obligatorios");
                    return;
                }
                if (id <= 0 || string.IsNullOrWhiteSpace(nombreAnterior))
                {
                    MensajeError("Debe seleccionar una categoría haciendo doble clic sobre la fila");
                    return;
                }
                else
                {
                    Respuesta = await NCategoria.ActualizarAsync(id, nombreAnterior, TxtNombre.Text.Trim(), TxtDescripcion.Text.Trim());

                    if (Respuesta == "OK")
                    {
                        MensajeOk("La categoria se actualizo correctamente!");
                    }
                    else
                    {
                        MensajeError(Respuesta);
                    }

                    await this.Listar();

                }

            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }
        //filtrar categorias
        private async Task Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = await NCategoria.BuscarAsync(valor);
                this.Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
                //this.Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        //Desactivar categorias
        private async Task Desactivar()
        {
            try
            {
                if (MessageBox.Show("Realmente desea Desactvar la(s) categoria(s) seleccionada(s)", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigoCategoria;
                    string Respuesta = "";
                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Respuesta = await NCategoria.DesactivarAsync(codigoCategoria);

                            if (Respuesta == "OK")
                            {
                                MensajeOk($"La categoria {row.Cells[2].Value} fue desactivada correctamente");
                            }
                            else
                            {
                                MensajeError(Respuesta);
                            }

                        }
                    }
                    await this.Listar(); //refrescar
                }

            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }

        //Activar categorias
        private async Task Activar()
        {
            try
            {
                if (MessageBox.Show("Realmente desea Actvar la(s) categoria(s) seleccionada(s)", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigoCategoria;
                    string Respuesta = "";
                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Respuesta = await NCategoria.ActivarAsync(codigoCategoria);

                            if (Respuesta == "OK")
                            {
                                MensajeOk($"La categoria {row.Cells[2].Value} fue activada correctamente");
                            }
                            else
                            {
                                MensajeError(Respuesta);
                            }

                        }
                    }

                    await this.Listar();
                }

            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }

        //Eliminar categorias
        private async Task Eliminar()
        {
            try
            {
                if (MessageBox.Show("Realmente desea eliminar la(s) categoria(s) seleccionada(s)", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigoCategoria;
                    string Respuesta = "";
                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Respuesta = await NCategoria.EliminarAsync(codigoCategoria);

                            if (Respuesta == "OK")
                            {
                                MensajeOk($"La categoria {row.Cells[2].Value} fue eliminada correctamente");
                            }
                            else
                            {
                                MensajeError(Respuesta);
                            }

                        }
                    }

                    await this.Listar();
                }

            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }

        #endregion

        private async void FrmCategoria_Load(object sender, EventArgs e)
        {
            //Listamos las categorias
            await this.Listar();
            this.Limpiar();
        }

        private async void btnInsertar_Click(object sender, EventArgs e)
        {
            await this.Insertar();
            TabPrincipal.SelectedIndex = 0;
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await this.Actualizar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void TapPrincipal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            await this.Buscar(TxtBuscar.Text);
        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await this.Buscar(TxtBuscar.Text);
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSeleccionar.Checked)
            {
                DgvListado.Columns[0].Visible = true;
                btnActivar.Visible = true;
                BtnDesactivar.Visible = true;
                btnEliminar.Visible = true;
                btnActualizar.Visible = false;

            }
            else
            {
                DgvListado.Columns[0].Visible = false;
                btnActivar.Visible = false;
                BtnDesactivar.Visible = false;
                btnEliminar.Visible = false;
                btnActualizar.Visible = false;
            }
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == DgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)DgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chk.Value = !Convert.ToBoolean(chk.Value);
            }
        }

        private async void BtnDesactivar_Click(object sender, EventArgs e)
        {
            await this.Desactivar();
        }

        private async void btnActivar_Click(object sender, EventArgs e)
        {
            await this.Activar();
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                this.Limpiar();

                btnInsertar.Visible = false;
                btnActualizar.Visible = true;

                id = Convert.ToInt32(DgvListado.Rows[e.RowIndex].Cells["ID"].Value);
                TxtNombre.Text = Convert.ToString(DgvListado.Rows[e.RowIndex].Cells["Nombre"].Value);
                nombreAnterior = Convert.ToString(DgvListado.Rows[e.RowIndex].Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DgvListado.Rows[e.RowIndex].Cells["Descripcion"].Value);

                //nos movemos automaticamente al tab mantenimiento
                TabPrincipal.SelectedIndex = 1;


            }
            catch (Exception)
            {

                MensajeError("Debe seleccionar una categoría válida");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar();
            TabPrincipal.SelectedIndex = 0;
        }
    }
}