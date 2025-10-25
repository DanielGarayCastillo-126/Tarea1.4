using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarVendedores();
            CargarProductos();
        }
    }

    // Corrección del error CS0118
    private void CargarVendedores()
    {
        // En lugar de usar 'de' como tipo, declaramos correctamente la variable
        List<Vendedor> listaVendedores = new List<Vendedor>();

        // Simulación de datos
        listaVendedores.Add(new Vendedor { Id = 1, Nombre = "Juan Pérez", Email = "juan@example.com" });
        listaVendedores.Add(new Vendedor { Id = 2, Nombre = "María García", Email = "maria@example.com" });

        // Asignar al control
        gvVendedores.DataSource = listaVendedores;
        gvVendedores.DataBind();
    }

    // Corrección del error CS0161
    private bool deleteProduct(int productId)
    {
        try
        {
            // Lógica para eliminar el producto
            if (productId > 0)
            {
                // Simulación de eliminación exitosa
                return true;
            }
            else
            {
                // Se agrega el return que faltaba
                return false;
            }
        }
        catch (Exception ex)
        {
            // Se agrega el return que faltaba en la ruta de excepción
            return false;
        }
    }

    // Corrección del error CS1056
    private string FormatearMensaje(string nombre)
    {
        // Uso correcto de cadena interpolada con $         return $"Hola, {nombre}. Bienvenido al sistema.";

        // Alternativa sin interpolación:
        // return "Hola, " + nombre + ". Bienvenido al sistema.";
    }

    // Corrección del error CS1012
    private void ProcesarTexto()
    {
        // Corrección: usar string en lugar de char para múltiples caracteres
        string textoLargo = "Esto es una cadena de texto";

        // Para un solo carácter, usar char correctamente
        char caracter = 'A';

        // Asignar a una etiqueta
        lblMensaje.Text = textoLargo;
    }

    private void CargarProductos()
    {
        List<Producto> listaProductos = new List<Producto>();

        // Simulación de datos
        listaProductos.Add(new Producto { Id = 1, Nombre = "Laptop", Precio = 1200.50m, Stock = 10 });
        listaProductos.Add(new Producto { Id = 2, Nombre = "Mouse", Precio = 25.75m, Stock = 50 });

        gvProductos.DataSource = listaProductos;
        gvProductos.DataBind();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        // Obtener valores del formulario
        string nombre = txtNombre.Text;
        string email = txtEmail.Text;

        // Validar campos
        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email))
        {
            // Corrección del error CS1056 en el mensaje
            lblError.Text = "Por favor, complete todos los campos";
            return;
        }

        // Crear objeto y guardar (simulación)
        Vendedor nuevoVendedor = new Vendedor
        {
            Nombre = nombre,
            Email = email
        };

        // Mostrar mensaje de éxito
        // Corrección del error CS1056 en el mensaje
        lblExito.Text = $"Vendedor {nombre} guardado correctamente";

        // Recargar datos
        CargarVendedores();
    }
}

// Clases de modelo
public class Vendedor
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
}

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}