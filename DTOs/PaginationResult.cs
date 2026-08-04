namespace CustomersApi.DTOs
{
    public class PaginationResult<T>
    {

        // La lista con los 20 o 100 usuarios (según el tamaño de página)
        public List<T> Items { get; set; } = [];

        // Número de página actual (ej: Página 1)
        public int PageNumber { get; set; } = 1;

        // Cuántos elementos se pidieron por página (ej: 20)
        public int PageSize { get; set; } = 20;

        // Total de usuarios existentes en toda la base de datos (ej: 500)
        public int TotalItems { get; set; } = 0;

        // Total de páginas calculadas (ej: 500 / 20 = 25 páginas)
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        // Atajos útiles para el frontend
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
