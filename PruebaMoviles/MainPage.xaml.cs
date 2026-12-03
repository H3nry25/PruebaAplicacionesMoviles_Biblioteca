using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles
{
    public partial class MainPage : ContentPage
    {
        private readonly Libros libros;

        public MainPage()
        {
            InitializeComponent();
            libros = new Libros("biblioteca.db");
        }

        public MainPage(Libro? libro, string? autorNombre = null)
        {
            InitializeComponent();
            libros = new Libros("biblioteca.db");
            if (libro != null)
            {
                // modo edición
                IdEntry.Text = libro.Id.ToString();
                TituloEntry.Text = libro.Titulo;
                EditorialEntry.Text = libro.Editorial;
                AnioEntry.Text = libro.AnioPublicacion.ToString();
                PaginasEntry.Text = libro.Paginas.ToString();
                PrecioEntry.Text = libro.Precio.ToString();
                AutorEntry.Text = libro.Autor;
            }
            else
            {
                // modo creación
                IdEntry.Text = string.Empty;
                TituloEntry.Text = string.Empty;
                EditorialEntry.Text = string.Empty;
                AnioEntry.Text = string.Empty;
                PaginasEntry.Text = string.Empty;
                PrecioEntry.Text = string.Empty;
                AutorEntry.Text = autorNombre ?? string.Empty;
            }
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevoLibro = libros.Insertar(
                    new Libro
                    {
                        Titulo = TituloEntry.Text ?? string.Empty,
                        Editorial = EditorialEntry.Text ?? string.Empty,
                        AnioPublicacion = Convert.ToInt32(AnioEntry.Text),
                        Paginas = Convert.ToInt32(PaginasEntry.Text),
                        Precio = Convert.ToDouble(PrecioEntry.Text),
                        Autor = AutorEntry.Text ?? string.Empty
                    }
                );
                IdEntry.Text = nuevoLibro.Id.ToString();
                DisplayAlertAsync("Éxito", "Libro creado con éxito", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al crear el libro. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Libro? libro = libros.LeerPorId(Convert.ToInt32(IdEntry.Text));
                if (libro != null)
                {
                    TituloEntry.Text = libro.Titulo;
                    EditorialEntry.Text = libro.Editorial;
                    AnioEntry.Text = libro.AnioPublicacion.ToString();
                    PaginasEntry.Text = libro.Paginas.ToString();
                    PrecioEntry.Text = libro.Precio.ToString();
                    AutorEntry.Text = libro.Autor;
                }
                else
                {
                    DisplayAlertAsync("Información", "Libro no encontrado", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer el libro. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = libros.Actualizar(new Libro
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    Titulo = TituloEntry.Text ?? string.Empty,
                    Editorial = EditorialEntry.Text ?? string.Empty,
                    AnioPublicacion = Convert.ToInt32(AnioEntry.Text),
                    Paginas = Convert.ToInt32(PaginasEntry.Text),
                    Precio = Convert.ToDouble(PrecioEntry.Text),
                    Autor = AutorEntry.Text ?? string.Empty
                });

                if (actualizado)
                    DisplayAlertAsync("Éxito", "Libro actualizado con éxito", "OK");
                else
                    DisplayAlertAsync("Información", "No se pudo actualizar el libro", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al actualizar el libro. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool eliminado = libros.Eliminar(Convert.ToInt32(IdEntry.Text));
                if (eliminado)
                {
                    IdEntry.Text = string.Empty;
                    TituloEntry.Text = string.Empty;
                    EditorialEntry.Text = string.Empty;
                    AnioEntry.Text = string.Empty;
                    PaginasEntry.Text = string.Empty;
                    PrecioEntry.Text = string.Empty;
                    AutorEntry.Text = string.Empty;
                    DisplayAlertAsync("Éxito", "Libro eliminado con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo eliminar el libro", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al borrar el libro. " + ex.Message, "OK");
            }
        }

        private void cmdVolver_Clicked(object sender, EventArgs e)
        {
            // regresar a la página maestro
            Navigation.PopAsync();
        }
    }
}
