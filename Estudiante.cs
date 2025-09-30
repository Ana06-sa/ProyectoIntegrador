using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoIntegrador
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Calificacion { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}, Calificación: {Calificacion}";
        }
    }
    public class Repositorio<T>
    {
        private List<T> elementos = new List<T>();

        // Agregar elemento
        public void Agregar(T item)
        {
            elementos.Add(item);
        }

        // Eliminar por índice
        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < elementos.Count)
                elementos.RemoveAt(indice);
        }

        // Listar todos
        public List<T> Listar()
        {
            return elementos;
        }

        // Obtener elemento por índice
        public T Obtener(int indice)
        {
            if (indice >= 0 && indice < elementos.Count)
                return elementos[indice];
            return default(T);
        }

        // Cantidad de elementos
        public int Contar()
        {
            return elementos.Count;
        }
    }
    public class GestorEstudiantes
    {
        private Estudiante[] arregloEstudiantes = new Estudiante[10]; // arreglo fijo
        private int contador = 0;
        private Repositorio<Estudiante> repositorio = new Repositorio<Estudiante>();

        // Registrar estudiante
        public string AgregarEstudiante(string nombre, int edad, double calificacion)
        {
            if (contador < arregloEstudiantes.Length)
            {
                Estudiante est = new Estudiante()
                {
                    Id = contador + 1,
                    Nombre = nombre,
                    Edad = edad,
                    Calificacion = calificacion
                };

                arregloEstudiantes[contador] = est;
                repositorio.Agregar(est);
                contador++;

                return "Estudiante agregado con éxito";
            }
            else
            {
                return "Lleno (máximo 10 estudiantes)";
            }
        }

        // Mostrar todos los estudiantes
        public List<Estudiante> ListarEstudiantes()
        {
            return repositorio.Listar();
        }

        // Buscar estudiante recursivo
        public Estudiante BuscarPorId(int id)
        {
            return BuscarRecursivo(arregloEstudiantes, id, 0);
        }

        private Estudiante BuscarRecursivo(Estudiante[] arr, int id, int index)
        {
            if (index >= contador) return null;
            if (arr[index].Id == id) return arr[index];
            return BuscarRecursivo(arr, id, index + 1);
        }

        // Calcular promedio recursivo
        public double CalcularPromedio()
        {
            if (contador == 0) return 0;
            return CalcularPromedioRecursivo(arregloEstudiantes, contador, 0, 0);
        }

        private double CalcularPromedioRecursivo(Estudiante[] arr, int total, int index, double suma)
        {
            if (index == total) return suma / total;
            return CalcularPromedioRecursivo(arr, total, index + 1, suma + arr[index].Calificacion);
        }
    }
}
