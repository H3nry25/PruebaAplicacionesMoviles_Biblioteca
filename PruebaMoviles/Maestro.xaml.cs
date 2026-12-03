using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles;

public partial class Maestro : ContentPage
{
    private readonly Autores autores;
    private readonly Libros libros;

    public Maestro()
    {
        InitializeComponent();
        autores = new Autores("biblioteca.db");
        libros = new Libros("biblioteca.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarTodos();
    }

    private void CargarTodos()
    {
        AutoresCollectionView.ItemsSource = autores.Leer();
        LibrosCollectionView.ItemsSource = libros.Leer();
    }

    private void cmdVerTodos_Clicked(object sender, EventArgs e)
    {
        CargarTodos();
    }

    private void AutoresCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Autor autorSeleccionado)
        {
            AutoresCollectionView.SelectedItem = null;
            IdEntry.Text = autorSeleccionado.Id.ToString();
            AutorEntry.Text = autorSeleccionado.Nombre;
            NacionalidadEntry.Text = autorSeleccionado.Nacionalidad;
            LibrosCollectionView.ItemsSource = libros.LeerPorAutor(autorSeleccionado.Nombre);
        }
    }

    private void cmdLeerPorAutor_Clicked(object sender, EventArgs e)
    {
        string nombreAutor = AutorEntry.Text ?? string.Empty;

        var autoresEncontrados = autores.LeerPorNombre(nombreAutor);
        if (autoresEncontrados.Count > 0)
        {
            var autor = autoresEncontrados[0];
            IdEntry.Text = autor.Id.ToString();
            AutorEntry.Text = autor.Nombre;
            NacionalidadEntry.Text = autor.Nacionalidad;
        }

        List<Libro> listLibros = libros.LeerPorAutor(nombreAutor);
        LibrosCollectionView.ItemsSource = listLibros;
        if (listLibros.Count == 0)
        {
            DisplayAlertAsync("Información", "No se encontraron libros para el autor especificado", "OK");
        }
    }

    private void cmdCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            var nuevoAutor = autores.Insertar(new Autor
            {
                Nombre = AutorEntry.Text ?? string.Empty,
                Nacionalidad = NacionalidadEntry.Text ?? string.Empty
            });
            IdEntry.Text = nuevoAutor.Id.ToString();
            DisplayAlertAsync("Éxito", "Autor creado con éxito", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al crear el autor. " + ex.Message, "OK");
        }
    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool actualizado = autores.Actualizar(new Autor
            {
                Id = Convert.ToInt32(IdEntry.Text),
                Nombre = AutorEntry.Text ?? string.Empty,
                Nacionalidad = NacionalidadEntry.Text ?? string.Empty
            });

            if (actualizado)
                DisplayAlertAsync("Éxito", "Autor actualizado con éxito", "OK");
            else
                DisplayAlertAsync("Información", "No se pudo actualizar el autor", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al actualizar el autor. " + ex.Message, "OK");
        }
    }

    private void cmdBorrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool eliminado = autores.Eliminar(Convert.ToInt32(IdEntry.Text));
            if (eliminado)
            {
                IdEntry.Text = string.Empty;
                AutorEntry.Text = string.Empty;
                NacionalidadEntry.Text = string.Empty;
                LibrosCollectionView.ItemsSource = null;
                DisplayAlertAsync("Éxito", "Autor eliminado con éxito", "OK");
            }
            else
            {
                DisplayAlertAsync("Información", "No se pudo eliminar el autor", "OK");
            }
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al borrar el autor. " + ex.Message, "OK");
        }
    }

    private void LibrosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Libro libroSeleccionado)
        {
            LibrosCollectionView.SelectedItem = null;
            Navigation.PushAsync(new MainPage(libroSeleccionado));
        }
    }

    private void cmdNuevoLibro_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new MainPage(null, AutorEntry.Text));
    }
}
