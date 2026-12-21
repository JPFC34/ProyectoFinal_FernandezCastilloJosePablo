using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_FernandezCastilloJosePablo.Models;

public interface IPaginacion
{
    int PaginaActual { get; }
    int TotalPaginas { get; }
    int TotalRegistros { get; }
}

// Lista con datos de paginación para las pantallas con muchos registros
public class ListaPaginada<T> : List<T>, IPaginacion
{
    public int PaginaActual { get; }
    public int TotalPaginas { get; }
    public int TotalRegistros { get; }

    private ListaPaginada(List<T> elementos, int total, int pagina, int tamano)
    {
        TotalRegistros = total;
        TotalPaginas = (int)Math.Ceiling(total / (double)tamano);
        PaginaActual = pagina;
        AddRange(elementos);
    }

    public static async Task<ListaPaginada<T>> CrearAsync(IQueryable<T> fuente, int pagina, int tamano)
    {
        var total = await fuente.CountAsync();
        var paginas = (int)Math.Ceiling(total / (double)tamano);
        if (pagina > paginas) pagina = paginas;
        if (pagina < 1) pagina = 1;

        var elementos = await fuente.Skip((pagina - 1) * tamano).Take(tamano).ToListAsync();
        return new ListaPaginada<T>(elementos, total, pagina, tamano);
    }
}
