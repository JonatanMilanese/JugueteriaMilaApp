using JugueteriaMilaApp.Models;

namespace JugueteriaMilaApp.Services;

public class UsuarioService
{
    private readonly List<Usuario> _usuarios = new()
    {
        new Usuario { Id = 1, UsuarioNombre = "admin", Password = "admin123", NombreCompleto = "Administrador", Rol = "Administrador", Imagen = "images/usuarios/admin.png" },
        new Usuario { Id = 2, UsuarioNombre = "jony",  Password = "1234",     NombreCompleto = "Jonatan Milanese", Rol = "General",     Imagen = "images/usuarios/user.png" }
    };

    private int _nextId = 3;

    public IEnumerable<Usuario> GetAll() => _usuarios.OrderBy(u => u.Id);
    public Usuario? GetById(int id) => _usuarios.FirstOrDefault(u => u.Id == id);
    public Usuario? GetByLogin(string user, string pass) =>
        _usuarios.FirstOrDefault(u => u.UsuarioNombre == user && u.Password == pass);

    public void Create(Usuario u) { u.Id = _nextId++; _usuarios.Add(u); }
    public bool Update(Usuario u)
    {
        var e = GetById(u.Id);
        if (e is null) return false;
        e.UsuarioNombre = u.UsuarioNombre; e.Password = u.Password;
        e.NombreCompleto = u.NombreCompleto; e.Rol = u.Rol; e.Imagen = u.Imagen;
        return true;
    }
    public bool Delete(int id)
    {
        var e = GetById(id);
        if (e is null) return false;
        _usuarios.Remove(e); return true;
    }
}
