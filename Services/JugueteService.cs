using JugueteriaMilaApp.Models;

namespace JugueteriaMilaApp.Services;

public class JugueteService
{
    private readonly List<Juguete> _juguetes = new()
    {
        new Juguete { Id=1,  Nombre="Auto de Carrera", Categoria="Vehículos",    Precio=14999, Stock=8,  Imagen="images/juguetes/auto.png",     Descripcion="Auto deportivo a fricción." },
        new Juguete { Id=2,  Nombre="Muñeca",          Categoria="Muñecos",      Precio=21999, Stock=5,  Imagen="images/juguetes/muneca.png",   Descripcion="Muñeca articulada con vestido." },
        new Juguete { Id=3,  Nombre="Bloques",         Categoria="Didáctico",    Precio=31999, Stock=12, Imagen="images/juguetes/bloques.png",  Descripcion="Set de bloques de construcción." },
        new Juguete { Id=4,  Nombre="Caballito",       Categoria="Clásicos",     Precio=17999, Stock=7,  Imagen="images/juguetes/caballito.png",Descripcion="Caballito balancín." },
        new Juguete { Id=5,  Nombre="Camión",          Categoria="Vehículos",    Precio=22999, Stock=9,  Imagen="images/juguetes/camion.png",   Descripcion="Camión volcador resistente." },
        new Juguete { Id=6,  Nombre="Cocina",          Categoria="Roles",        Precio=45999, Stock=3,  Imagen="images/juguetes/cocina.png",   Descripcion="Cocinita de juego con accesorios." },
        new Juguete { Id=7,  Nombre="Pelota",          Categoria="Deportes",     Precio=9999,  Stock=20, Imagen="images/juguetes/pelota.png",   Descripcion="Pelota liviana multicolor." },
        new Juguete { Id=8,  Nombre="Puzzle",          Categoria="Didáctico",    Precio=13999, Stock=10, Imagen="images/juguetes/puzzle.png",   Descripcion="Rompecabezas 60 piezas." },
        new Juguete { Id=9,  Nombre="Robot",           Categoria="Electrónicos", Precio=38999, Stock=4,  Imagen="images/juguetes/robot.png",    Descripcion="Robot caminante con luces." },
        new Juguete { Id=10, Nombre="Tren",            Categoria="Vehículos",    Precio=27999, Stock=6,  Imagen="images/juguetes/tren.png",     Descripcion="Trencito con vagones imantados." }
    };

    private int _nextId = 11;

    public IEnumerable<Juguete> GetAll(string? filtro = null, string? categoria = null)
    {
        IEnumerable<Juguete> q = _juguetes;
        if (!string.IsNullOrWhiteSpace(filtro))
            q = q.Where(j => j.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                             j.Descripcion.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                             j.Categoria.Contains(filtro, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
            q = q.Where(j => j.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));

        return q.OrderBy(j => j.Id);
    }

    public IEnumerable<string> GetCategorias() =>
        _juguetes.Select(j => j.Categoria).Distinct().OrderBy(c => c).Prepend("Todas");

    public Juguete? GetById(int id) => _juguetes.FirstOrDefault(j => j.Id == id);

    // ABM sencillo para cuando armemos el panel de Juguetes (solo para Admin)
    public void Create(Juguete j) { j.Id = _nextId++; _juguetes.Add(j); }
    public bool Update(Juguete j)
    {
        var e = GetById(j.Id); if (e is null) return false;
        e.Nombre = j.Nombre; e.Categoria = j.Categoria; e.Precio = j.Precio;
        e.Stock = j.Stock; e.Imagen = j.Imagen; e.Descripcion = j.Descripcion;
        return true;
    }
    public bool Delete(int id)
    {
        var e = GetById(id); if (e is null) return false;
        _juguetes.Remove(e); return true;
    }
}
