using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusquedaPractica
{
    class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public override string ToString() => $"[{Id}] {Nombre}";
    }

    class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Año { get; set; }
        public string Descripcion { get; set; }
        public override string ToString() => $"{Titulo} - {Autor} ({Año})";
    }

    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Práctica: Algoritmos de Búsqueda ===");
                Console.WriteLine("1) Ejercicio 1 - Búsqueda lineal en arreglo");
                Console.WriteLine("2) Ejercicio 2 - Búsqueda binaria en lista ordenada");
                Console.WriteLine("3) Ejercicio 3 - Búsqueda de texto en cadena (manual)");
                Console.WriteLine("4) Ejercicio 4 - Búsqueda en colección de objetos (Estudiantes)");
                Console.WriteLine("5) Ejercicio 5 - Valor máximo y mínimo (contando iteraciones)");
                Console.WriteLine("6) Ejercicio 6 - Búsqueda exhaustiva en matriz 10x10");
                Console.WriteLine("7) Caso de estudio - Biblioteca Digital (varias búsquedas)");
                Console.WriteLine("0) Salir");
                Console.Write("Elige opción: ");
                var key = Console.ReadLine();
                switch (key)
                {
                    case "1": Ejercicio1(); break;
                    case "2": Ejercicio2(); break;
                    case "3": Ejercicio3(); break;
                    case "4": Ejercicio4(); break;
                    case "5": Ejercicio5(); break;
                    case "6": Ejercicio6(); break;
                    case "7": CasoEstudio(); break;
                    case "0": return;
                    default: Console.WriteLine("Opción no válida. Enter para continuar..."); Console.ReadLine(); break;
                }
            }
        }

        // ---------- Ejercicio 1 ----------
        static void Ejercicio1()
        {
            int[] arr = new int[20];
            for (int i = 0; i < arr.Length; i++) arr[i] = rnd.Next(0, 101);
            Console.WriteLine("Arreglo generado (20 enteros):");
            Console.WriteLine(string.Join(", ", arr));
            Console.Write("Ingresa número a buscar: ");
            if (int.TryParse(Console.ReadLine(), out int objetivo))
            {
                int pos = BusquedaLineal(arr, objetivo);
                if (pos >= 0) Console.WriteLine($"Número encontrado en posición (0-based): {pos}");
                else Console.WriteLine("Número no encontrado en el arreglo.");
            }
            else Console.WriteLine("Entrada inválida.");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        static int BusquedaLineal(int[] arr, int objetivo)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == objetivo) return i;
            }
            return -1;
        }

        // ---------- Ejercicio 2 ----------
        static void Ejercicio2()
        {
            List<int> lista = new List<int>();
            for (int i = 0; i < 30; i++) lista.Add(rnd.Next(0, 200));
            lista.Sort();
            Console.WriteLine("Lista ordenada (30 números):");
            Console.WriteLine(string.Join(", ", lista));
            Console.Write("Ingresa número a buscar con búsqueda binaria manual: ");
            if (int.TryParse(Console.ReadLine(), out int objetivo))
            {
                int left = 0, right = lista.Count - 1, iter = 0;
                while (left <= right)
                {
                    iter++;
                    int mid = left + (right - left) / 2;
                    Console.WriteLine($"Iter {iter}: izquierda={left}, derecha={right}, mitad={mid}, valorMitad={lista[mid]}");
                    if (lista[mid] == objetivo)
                    {
                        Console.WriteLine($"Encontrado en índice {mid} (0-based). Iteraciones: {iter}");
                        Console.WriteLine("Enter para volver...");
                        Console.ReadLine();
                        return;
                    }
                    else if (lista[mid] < objetivo) left = mid + 1;
                    else right = mid - 1;
                }
                Console.WriteLine($"No encontrado. Iteraciones: {iter}");
            }
            else Console.WriteLine("Entrada inválida.");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        // ---------- Ejercicio 3 ----------
        static void Ejercicio3()
        {
            Console.WriteLine("Ingresa un párrafo:");
            string parrafo = Console.ReadLine() ?? "";
            Console.WriteLine("Ingresa la palabra a buscar:");
            string palabra = Console.ReadLine() ?? "";
            int count = ContarAparicionesManual(parrafo, palabra);
            Console.WriteLine($"La palabra \"{palabra}\" aparece {count} veces (no distingue mayúsc/minúsc).");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        static int ContarAparicionesManual(string texto, string palabra)
        {
            if (string.IsNullOrEmpty(palabra)) return 0;
            string t = texto.ToLowerInvariant();
            string p = palabra.ToLowerInvariant();
            int count = 0;
            for (int i = 0; i <= t.Length - p.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < p.Length; j++)
                {
                    if (t[i + j] != p[j]) { match = false; break; }
                }
                if (match)
                {
                    // opcional: asegurarse de que sea palabra completa (no parte de otra palabra)
                    bool leftOk = (i == 0) || !Char.IsLetterOrDigit(t[i - 1]);
                    bool rightOk = (i + p.Length == t.Length) || !Char.IsLetterOrDigit(t[i + p.Length]);
                    if (leftOk && rightOk) count++;
                }
            }
            return count;
        }

        // ---------- Ejercicio 4 ----------
        static void Ejercicio4()
        {
            var estudiantes = GenerarEstudiantes(10);
            Console.WriteLine("Listado de estudiantes:");
            estudiantes.ForEach(e => Console.WriteLine(e));
            Console.Write("Buscar por ID (búsqueda lineal). Ingresa ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                int pos = BusquedaLinealEstudiantes(estudiantes, id);
                if (pos >= 0) Console.WriteLine($"Estudiante encontrado: {estudiantes[pos]} (indice {pos})");
                else Console.WriteLine("No existe estudiante con ese ID.");
            }
            else Console.WriteLine("ID inválido.");

            Console.WriteLine();
            Console.WriteLine("Ahora búsqueda por Nombre (búsqueda binaria). Ordenando alfabéticamente...");
            estudiantes = estudiantes.OrderBy(s => s.Nombre, StringComparer.InvariantCultureIgnoreCase).ToList();
            estudiantes.ForEach(e => Console.WriteLine(e));
            Console.Write("Ingresa nombre a buscar: ");
            string nombre = Console.ReadLine() ?? "";
            int idx = BusquedaBinariaPorNombre(estudiantes, nombre);
            if (idx >= 0) Console.WriteLine($"Encontrado: {estudiantes[idx]} (índice {idx})");
            else Console.WriteLine("No encontrado por nombre.");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        static List<Estudiante> GenerarEstudiantes(int n)
        {
            var lista = new List<Estudiante>();
            var nombres = new[] { "Ana", "Bruno", "Carlos", "Diana", "Eduardo", "Fernanda", "Gabriel", "Hector", "Irene", "Julio", "Karla", "Lorenzo" };
            for (int i = 0; i < n; i++)
            {
                lista.Add(new Estudiante { Id = 1000 + i, Nombre = nombres[rnd.Next(nombres.Length)] + " " + (char)('A' + rnd.Next(0, 26)) + "." });
            }
            return lista;
        }

        static int BusquedaLinealEstudiantes(List<Estudiante> lista, int id)
        {
            for (int i = 0; i < lista.Count; i++)
                if (lista[i].Id == id) return i;
            return -1;
        }

        static int BusquedaBinariaPorNombre(List<Estudiante> lista, string nombre)
        {
            int l = 0, r = lista.Count - 1;
            string objetivo = nombre.Trim();
            while (l <= r)
            {
                int m = l + (r - l) / 2;
                int cmp = String.Compare(lista[m].Nombre, objetivo, StringComparison.InvariantCultureIgnoreCase);
                if (cmp == 0) return m;
                if (cmp < 0) l = m + 1;
                else r = m - 1;
            }
            return -1;
        }

        // ---------- Ejercicio 5 ----------
        static void Ejercicio5()
        {
            var lista = new List<int>();
            for (int i = 0; i < 20; i++) lista.Add(rnd.Next(-50, 151));
            Console.WriteLine("Lista:");
            Console.WriteLine(string.Join(", ", lista));
            (int max, int min, int iter) = EncontrarMaxMin(lista);
            Console.WriteLine($"Máximo: {max}");
            Console.WriteLine($"Mínimo: {min}");
            Console.WriteLine($"Iteraciones realizadas: {iter}");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        static (int max, int min, int iter) EncontrarMaxMin(List<int> list)
        {
            if (list == null || list.Count == 0) throw new ArgumentException("Lista vacía");
            int max = list[0], min = list[0], iter = 0;
            for (int i = 1; i < list.Count; i++)
            {
                iter++;
                if (list[i] > max) max = list[i];
                if (list[i] < min) min = list[i];
            }
            // iter cuenta comparaciones principales (puedes ajustar para contar más)
            return (max, min, iter);
        }

        // ---------- Ejercicio 6 ----------
        static void Ejercicio6()
        {
            int[,] mat = new int[10, 10];
            for (int i = 0; i < 10; i++)
                for (int j = 0; j < 10; j++)
                    mat[i, j] = rnd.Next(0, 500);

            Console.WriteLine("Matriz 10x10 generada. (Se muestra fila por fila)");
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++) Console.Write($"{mat[i, j],4}");
                Console.WriteLine();
            }

            Console.Write("Ingresa número a buscar en la matriz: ");
            if (int.TryParse(Console.ReadLine(), out int objetivo))
            {
                var encontrados = new List<(int fila, int col)>();
                for (int i = 0; i < 10; i++)
                    for (int j = 0; j < 10; j++)
                        if (mat[i, j] == objetivo) encontrados.Add((i, j));
                if (encontrados.Count > 0)
                {
                    Console.WriteLine("Encontrado en posiciones (fila,col) 0-based:");
                    encontrados.ForEach(p => Console.WriteLine($"({p.fila},{p.col})"));
                }
                else Console.WriteLine("No encontrado en la matriz.");
            }
            else Console.WriteLine("Entrada inválida.");
            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        // ---------- Caso de Estudio ----------
        static void CasoEstudio()
        {
            // Datos de ejemplo
            var libros = new List<Libro>
            {
                new Libro{Titulo="Introducción a C#", Autor="Ana Perez", Año=2010, Descripcion="Manual básico de C# y programación orientada a objetos."},
                new Libro{Titulo="Algoritmos y Estructuras", Autor="Bruno Diaz", Año=2005, Descripcion="Estudio de algoritmos clásicos: búsqueda, ordenamiento, grafos."},
                new Libro{Titulo="Bases de Datos", Autor="Carlos Soto", Año=2018, Descripcion="Conceptos, SQL y diseño de bases de datos relacionales."},
                new Libro{Titulo="Programación Avanzada", Autor="Diana Lopez", Año=2022, Descripcion="Patrones, optimización y temas avanzados."},
                new Libro{Titulo="Sistemas y Redes", Autor="Eduardo Ruiz", Año=2000, Descripcion="Introducción a redes y sistemas operativos."},
            };

            Console.WriteLine("Caso de Estudio: Biblioteca Digital (datos de ejemplo):");
            libros.ForEach(l => Console.WriteLine(l));

            // 1) Búsqueda lineal en lista de libros por título
            Console.Write("Buscar libro por título (búsqueda lineal). Ingresa texto: ");
            string q = Console.ReadLine() ?? "";
            var encontrados = new List<Libro>();
            foreach (var b in libros)
            {
                if (ContarAparicionesManual(b.Titulo.ToLowerInvariant(), q.ToLowerInvariant()) > 0)
                    encontrados.Add(b);
            }
            Console.WriteLine("Resultados:");
            encontrados.ForEach(x => Console.WriteLine(x));

            // 2) Búsqueda binaria en lista ordenada de autores
            var autores = libros.Select(x => x.Autor).Distinct().OrderBy(x => x, StringComparer.InvariantCultureIgnoreCase).ToList();
            Console.WriteLine("Autores (ordenados):");
            autores.ForEach(a => Console.WriteLine(a));
            Console.Write("Buscar autor (búsqueda binaria). Ingresa nombre completo o parcial exacto: ");
            string autorBusq = Console.ReadLine() ?? "";
            int posAutor = BusquedaBinariaAutores(autores, autorBusq);
            if (posAutor >= 0) Console.WriteLine($"Autor encontrado: {autores[posAutor]} (índice {posAutor})");
            else Console.WriteLine("Autor no encontrado por búsqueda binaria (revisa exactitud y orden).");

            // 3) Libro más reciente y más antiguo
            var masReciente = libros.OrderByDescending(l => l.Año).First();
            var masAntiguo = libros.OrderBy(l => l.Año).First();
            Console.WriteLine($"Libro más reciente: {masReciente}");
            Console.WriteLine($"Libro más antiguo: {masAntiguo}");

            // 4) Búsqueda de coincidencias en descripciones
            Console.Write("Buscar palabra en descripciones: ");
            string pbus = Console.ReadLine() ?? "";
            Console.WriteLine("Resultados en descripciones:");
            foreach (var b in libros)
            {
                int c = ContarAparicionesManual(b.Descripcion, pbus);
                if (c > 0) Console.WriteLine($"{b} -> apariciones: {c}");
            }

            Console.WriteLine("Enter para volver...");
            Console.ReadLine();
        }

        static int BusquedaBinariaAutores(List<string> autores, string objetivo)
        {
            int l = 0, r = autores.Count - 1;
            while (l <= r)
            {
                int m = l + (r - l) / 2;
                int cmp = String.Compare(autores[m], objetivo, StringComparison.InvariantCultureIgnoreCase);
                if (cmp == 0) return m;
                else if (cmp < 0) l = m + 1;
                else r = m - 1;
            }
            return -1;
        }
    }
}
