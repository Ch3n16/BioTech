namespace BiblioTech
{
    /// <summary>
    /// Clase Libro - Ejercicio 1
    /// Representa un libro de la biblioteca BiblioTech.
    /// </summary>
    public class Libro
    {
        // ==========================================
        // Atributos privados (signo "-" del UML)
        // ==========================================
        private string titulo;
        private string autor;
        private int anyo;
        private bool disponible;

        // ==========================================
        // Constructor con los 4 parámetros
        // ==========================================
        public Libro(string titulo, string autor, int anyo, bool disponible)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.anyo = anyo;
            this.disponible = disponible;
        }

        // ==========================================
        // Métodos GET (signo "+" del UML)
        // ==========================================
        public string getTitulo()
        {
            return titulo;
        }

        public string getAutor()
        {
            return autor;
        }

        public int getAnyo()
        {
            return anyo;
        }

        public bool isDisponible()
        {
            return disponible;
        }

        // ==========================================
        // ToString() - "Título - Autor (Año)"
        // ==========================================
        public override string ToString()
        {
            return titulo + " - " + autor + " (" + anyo + ")";
        }
    }
}