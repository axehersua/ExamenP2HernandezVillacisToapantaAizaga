namespace ExamenP2HernandezVillacisToapantaAizaga;

// MODELO: cada Producto es un elemento del catálogo (personaje u objeto mágico)
public class Producto
{
    // Nombre del personaje u objeto (primera línea de cada TextCell)
    public string Name { get; set; } = "";

    // Habilidad, hechizo o función principal (segunda línea de cada TextCell)
    public string Description { get; set; } = "";
}

public partial class MainPage : ContentPage
{
    // Lista de objetos que mostrará el ListView
    private readonly List<Producto> _catalogo = new();

    public MainPage()
    {
        InitializeComponent();

        CargarCatalogo();                    // 1) crea los objetos
        lvCatalogo.ItemsSource = _catalogo;  // 2) se los entrega al ListView
    }

    // Crea los elementos del catálogo y los agrega a la lista
    private void CargarCatalogo()
    {
        _catalogo.Add(new Producto { Name = "Harry Potter", Description = "El niño que vivió" });
        _catalogo.Add(new Producto { Name = "Hermione Granger", Description = "La bruja más brillante de su generación" });
        _catalogo.Add(new Producto { Name = "Albus Dumbledore", Description = "Director de Hogwarts y maestro de la magia" });
        _catalogo.Add(new Producto { Name = "Varita de Saúco", Description = "La varita más poderosa del mundo" });
        _catalogo.Add(new Producto { Name = "Sombrero Seleccionador", Description = "Determina la casa de cada estudiante" });
        _catalogo.Add(new Producto { Name = "Snitch Dorada", Description = "Pelota alada que decide el partido de Quidditch" });
        _catalogo.Add(new Producto { Name = "Capa de Invisibilidad", Description = "Oculta por completo a quien la viste" });
        _catalogo.Add(new Producto { Name = "Mapa del Merodeador", Description = "Revela dónde está cada persona en el castillo" });
    }

    // Evento ItemTapped: se dispara al tocar un elemento del ListView
    private async void lvCatalogo_ItemTapped(object? sender, ItemTappedEventArgs e)
    {
        // e.Item es el objeto tocado; lo convertimos a Producto
        if (e.Item is not Producto elegido)
            return;

        // Mensaje personalizado con el nombre del elemento
        await DisplayAlertAsync("Catálogo Mágico",
            $"💬 ¡Has seleccionado a {elegido.Name}! 💬", "Cerrar");

        // Quita el resaltado para poder tocar el mismo elemento otra vez
        lvCatalogo.SelectedItem = null;
    }
}
