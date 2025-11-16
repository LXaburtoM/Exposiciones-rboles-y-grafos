using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea_de_cola 
{
    public partial class Form1 : Form
    {
        

        Dictionary<string, Dictionary<string, int>> grafo;
        List<string> listaEdificios;
        const int MAX_EDIFICIOS = 6;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            grafo = new Dictionary<string, Dictionary<string, int>>();
            listaEdificios = new List<string>();
        }

        

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombreNodo = tbNombreNodo.Text;
            if (string.IsNullOrWhiteSpace(nombreNodo))
            {
                MessageBox.Show("Por favor, ingrese un nombre para el nodo.");
                return;
            }
            TreeNode nuevoNodo = new TreeNode(nombreNodo);
            if (tvArbol.SelectedNode != null)
            {
                tvArbol.SelectedNode.Nodes.Add(nuevoNodo);
                tvArbol.SelectedNode.Expand();
            }
            else
            {
                tvArbol.Nodes.Add(nuevoNodo);
            }
            tbNombreNodo.Clear();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombreBuscado = tbNombreNodo.Text;
            if (string.IsNullOrWhiteSpace(nombreBuscado))
            {
                MessageBox.Show("Por favor, ingrese un nombre para buscar.");
                return;
            }
            TreeNode nodoEncontrado = BuscarNodoRecursivo(tvArbol.Nodes, nombreBuscado);
            if (nodoEncontrado != null)
            {
                tvArbol.SelectedNode = nodoEncontrado;
                nodoEncontrado.EnsureVisible();
                tbResultadoRecorrido.Text = $"Nodo '{nombreBuscado}' encontrado.";
            }
            else
            {
                tbResultadoRecorrido.Text = $"Nodo '{nombreBuscado}' no fue encontrado.";
            }
        }

        private void btnRecorrer_Click(object sender, EventArgs e)
        {
            tbResultadoRecorrido.Clear();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Recorrido Pre-Orden:");
            foreach (TreeNode nodo in tvArbol.Nodes)
            {
                RecorrerPreOrden(nodo, sb);
            }
            tbResultadoRecorrido.Text = sb.ToString();
        }

        private void btnContarNodos_Click(object sender, EventArgs e)
        {
            int total = 0;
            foreach (TreeNode nodo in tvArbol.Nodes)
            {
                total += ContarNodosRecursivo(nodo);
            }
            tbResultadoRecorrido.Text = $"Total de nodos: {total}";
        }

        private void btnCalcularNivel_Click(object sender, EventArgs e)
        {
            if (tvArbol.SelectedNode != null)
            {
                int nivel = tvArbol.SelectedNode.Level;
                tbResultadoRecorrido.Text = $"El nodo '{tvArbol.SelectedNode.Text}' está en el Nivel {nivel}.";
            }
            else
            {
                int maxNivel = 0;
                foreach (TreeNode nodo in tvArbol.Nodes)
                {
                    maxNivel = Math.Max(maxNivel, CalcularProfundidad(nodo));
                }
                if (maxNivel > 0)
                {
                    tbResultadoRecorrido.Text = $"No hay nodo seleccionado. La profundidad total del árbol es {maxNivel - 1}.";
                }
                else
                {
                    tbResultadoRecorrido.Text = "No hay nodo seleccionado. El árbol está vacío.";
                }
            }
        }

        private void tvArbol_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode nodoClickeado = tvArbol.GetNodeAt(e.X, e.Y);
            if (nodoClickeado == null)
            {
                tvArbol.SelectedNode = null;
            }
        }

        

        private void btnAgregarEdificio_Click(object sender, EventArgs e)
        {
            string nombreEdificio = tbNombreEdificio.Text;
            if (string.IsNullOrWhiteSpace(nombreEdificio))
            {
                MessageBox.Show("Por favor, ingrese un nombre para el edificio.");
                return;
            }
            if (listaEdificios.Count >= MAX_EDIFICIOS)
            {
                MessageBox.Show($"Límite alcanzado. No se pueden agregar más de {MAX_EDIFICIOS} edificios.");
                return;
            }
            if (listaEdificios.Contains(nombreEdificio))
            {
                MessageBox.Show("Ese edificio ya existe.");
                return;
            }
            listaEdificios.Add(nombreEdificio);
            grafo.Add(nombreEdificio, new Dictionary<string, int>());
            cbRutaOrigen.Items.Add(nombreEdificio);
            cbRutaDestino.Items.Add(nombreEdificio);
            cbOrigen.Items.Add(nombreEdificio);
            cbDestino.Items.Add(nombreEdificio);
            tbNombreEdificio.Clear();
            MessageBox.Show($"Edificio '{nombreEdificio}' agregado.");
        }

        private void btnAgregarRuta_Click(object sender, EventArgs e)
        {
            if (cbRutaOrigen.SelectedItem == null || cbRutaDestino.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un origen y un destino.");
                return;
            }
            string origen = cbRutaOrigen.SelectedItem.ToString();
            string destino = cbRutaDestino.SelectedItem.ToString();
            if (origen == destino)
            {
                MessageBox.Show("No puede conectar un edificio consigo mismo.");
                return;
            }
            int distancia;
            if (!int.TryParse(tbDistanciaRuta.Text, out distancia) || distancia <= 0)
            {
                MessageBox.Show("Por favor, ingrese una distancia válida (número positivo).");
                return;
            }
            if (grafo[origen].ContainsKey(destino))
            {
                MessageBox.Show($"Ya existe una ruta entre {origen} y {destino}.");
                return;
            }
            grafo[origen].Add(destino, distancia);
            grafo[destino].Add(origen, distancia);
            MessageBox.Show($"Ruta agregada: {origen} <-> {destino} ({distancia}m)");
            tbDistanciaRuta.Clear();
        }

        private void btnCalcularRuta_Click(object sender, EventArgs e)
        {
            if (cbOrigen.SelectedItem == null || cbDestino.SelectedItem == null)
            {
                MessageBox.Show("Por favor, agregue edificios y seleccione un origen/destino.");
                return;
            }
            string origen = cbOrigen.SelectedItem.ToString();
            string destino = cbDestino.SelectedItem.ToString();
            if (origen == destino)
            {
                lblResultadoRuta.Text = "El origen y el destino son el mismo.";
                return;
            }
            var resultado = Dijkstra(grafo, origen, destino);
            if (resultado.Item2 == int.MaxValue)
            {
                lblResultadoRuta.Text = $"No se encontró ruta de {origen} a {destino}";
            }
            else
            {
                string ruta = string.Join(" -> ", resultado.Item1);
                lblResultadoRuta.Text = $"Ruta: {ruta} (Distancia: {resultado.Item2}m)";
            }
        }

        private void btnMostrarConexiones_Click(object sender, EventArgs e)
        {
            tbInfoGrafo.Clear();
            tbInfoGrafo.AppendText("Lista de Adyacencia (Conexiones):" + Environment.NewLine);
            foreach (var nodo in grafo)
            {
                tbInfoGrafo.AppendText($"[{nodo.Key}] conecta con:" + Environment.NewLine);
                foreach (var vecino in nodo.Value)
                {
                    tbInfoGrafo.AppendText($"  -> {vecino.Key} (Distancia: {vecino.Value}m)" + Environment.NewLine);
                }
            }
        }

        private void btnValidarConexidad_Click(object sender, EventArgs e)
        {
            if (EsConexo(grafo))
            {
                tbInfoGrafo.Text = "Resultado: El grafo SÍ es conexo. (Se puede llegar de cualquier edificio a otro).";
            }
            else
            {
                tbInfoGrafo.Text = "Resultado: El grafo NO es conexo. (Hay edificios aislados).";
            }
        }


       

        private TreeNode BuscarNodoRecursivo(TreeNodeCollection nodos, string texto)
        {
            foreach (TreeNode nodo in nodos)
            {
                if (nodo.Text.Equals(texto, StringComparison.OrdinalIgnoreCase))
                {
                    return nodo;
                }
                TreeNode nodoHijo = BuscarNodoRecursivo(nodo.Nodes, texto);
                if (nodoHijo != null)
                {
                    return nodoHijo;
                }
            }
            return null;
        }

        private void RecorrerPreOrden(TreeNode nodo, StringBuilder sb)
        {
            if (nodo == null) return;
            sb.AppendLine(new string('-', nodo.Level * 2) + " " + nodo.Text);
            foreach (TreeNode hijo in nodo.Nodes)
            {
                RecorrerPreOrden(hijo, sb);
            }
        }

        private int ContarNodosRecursivo(TreeNode nodo)
        {
            if (nodo == null) return 0;
            int conteo = 1;
            foreach (TreeNode hijo in nodo.Nodes)
            {
                conteo += ContarNodosRecursivo(hijo);
            }
            return conteo;
        }

        private int CalcularProfundidad(TreeNode nodo)
        {
            if (nodo == null) return 0;
            if (nodo.Nodes.Count == 0) return 1;
            int maxNivelHijos = 0;
            foreach (TreeNode hijo in nodo.Nodes)
            {
                maxNivelHijos = Math.Max(maxNivelHijos, CalcularProfundidad(hijo));
            }
            return maxNivelHijos + 1;
        }

       

        public Tuple<List<string>, int> Dijkstra(Dictionary<string, Dictionary<string, int>> g, string inicio, string fin)
        {
            var distancias = new Dictionary<string, int>();
            var anterior = new Dictionary<string, string>();
            var nodosPendientes = new List<string>();
            foreach (var nodo in g)
            {
                distancias[nodo.Key] = int.MaxValue;
                anterior[nodo.Key] = null;
                nodosPendientes.Add(nodo.Key);
            }
            if (!distancias.ContainsKey(inicio))
                return Tuple.Create(new List<string>(), int.MaxValue);
            distancias[inicio] = 0;
            while (nodosPendientes.Count > 0)
            {
                nodosPendientes.Sort((x, y) => distancias[x].CompareTo(distancias[y]));
                string nodoActual = nodosPendientes[0];
                nodosPendientes.Remove(nodoActual);
                if (nodoActual == fin) break;
                if (distancias[nodoActual] == int.MaxValue) break;
                if (g.ContainsKey(nodoActual))
                {
                    foreach (var vecino in g[nodoActual])
                    {
                        int nuevaDist = distancias[nodoActual] + vecino.Value;
                        if (nuevaDist < distancias[vecino.Key])
                        {
                            distancias[vecino.Key] = nuevaDist;
                            anterior[vecino.Key] = nodoActual;
                        }
                    }
                }
            }
            var camino = new List<string>();
            string actual = fin;
            while (actual != null)
            {
                camino.Add(actual);
                if (!anterior.ContainsKey(actual)) break;
                actual = anterior[actual];
            }
            camino.Reverse();
            if (camino.Count == 0 || !distancias.ContainsKey(camino[0]) || camino[0] != inicio)
            {
                return Tuple.Create(new List<string>(), int.MaxValue);
            }
            return Tuple.Create(camino, distancias[fin]);
        }

        private bool EsConexo(Dictionary<string, Dictionary<string, int>> g)
        {
            if (g.Count == 0) return true;
            var nodosVisitados = new HashSet<string>();
            var cola = new Queue<string>();
            string nodoInicial = g.Keys.First();
            cola.Enqueue(nodoInicial);
            nodosVisitados.Add(nodoInicial);
            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                if (g.ContainsKey(actual))
                {
                    foreach (var vecino in g[actual].Keys)
                    {
                        if (!nodosVisitados.Contains(vecino))
                        {
                            nodosVisitados.Add(vecino);
                            cola.Enqueue(vecino);
                        }
                    }
                }
            }
            return nodosVisitados.Count == g.Keys.Count;
        }

       
    } 
} 
