using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace apGrafo
{
  public partial class FrmGrafos : Form
  {
    public FrmGrafos()
    {
      InitializeComponent();
    }

    private void btnOrdenacao1_Click(object sender, EventArgs e)
    {
      Grafo oGrafo = new Grafo(dgvGrafo);
      oGrafo.NovoVertice("CS1"); // 0
      oGrafo.NovoVertice("CS2"); // 1
      oGrafo.NovoVertice("DS"); // 2
      oGrafo.NovoVertice("OS"); // 3
      oGrafo.NovoVertice("ALG"); // 4
      oGrafo.NovoVertice("ASM"); // 5
      oGrafo.NovoVertice("TOO"); // 6
      oGrafo.NovoVertice("TED"); // 6
      oGrafo.NovaAresta(0, 1, 1);
      oGrafo.NovaAresta(1, 2, 1);
      oGrafo.NovaAresta(1, 5, 1);
      oGrafo.NovaAresta(2, 3, 1);
      oGrafo.NovaAresta(2, 4, 1);
      oGrafo.NovaAresta(2, 6, 1);
      oGrafo.NovaAresta(2, 7, 1);
      oGrafo.ExibirAdjacencias();
      txtResultado.Text = oGrafo.OrdenacaoTopologica();
    }

    private void btnOrdenacao2_Click(object sender, EventArgs e)
    {
      var oGrafo = new Grafo(dgvGrafo);
      oGrafo.NovoVertice("meias");   // 0
      oGrafo.NovoVertice("sapatos"); // 1
      oGrafo.NovoVertice("relogio"); // 2
      oGrafo.NovoVertice("cueca");   // 3
      oGrafo.NovoVertice("calça");   // 4
      oGrafo.NovoVertice("cinto");   // 5
      oGrafo.NovoVertice("camisa");  // 6
      oGrafo.NovoVertice("casaco");  // 7
      oGrafo.NovoVertice("gravata"); // 8
      oGrafo.NovaAresta(0, 1, 1);
      oGrafo.NovaAresta(3, 4, 1);
      oGrafo.NovaAresta(3, 1, 1);
      oGrafo.NovaAresta(4, 1, 1);
      oGrafo.NovaAresta(4, 5, 1);
      oGrafo.NovaAresta(5, 6, 1);
      oGrafo.NovaAresta(6, 7, 1);
      oGrafo.NovaAresta(6, 8, 1);
      txtResultado.Text = oGrafo.OrdenacaoTopologica();
    }

    private void btnProfundidade_Click(object sender, EventArgs e)
    {
      Grafo aGraph = new Grafo(dgvGrafo);
      aGraph.NovoVertice("A");
      aGraph.NovoVertice("B");
      aGraph.NovoVertice("C");
      aGraph.NovoVertice("D");
      aGraph.NovoVertice("E");
      aGraph.NovoVertice("F");
      aGraph.NovoVertice("G");
      aGraph.NovoVertice("H");
      aGraph.NovoVertice("I");
      aGraph.NovoVertice("J");
      aGraph.NovoVertice("K");
      aGraph.NovoVertice("L");
      aGraph.NovoVertice("M");
      aGraph.NovaAresta(0, 1, 1);
      aGraph.NovaAresta(1, 2, 1);
      aGraph.NovaAresta(2, 3, 1);
      aGraph.NovaAresta(0, 4, 1);
      aGraph.NovaAresta(4, 5, 1);
      aGraph.NovaAresta(5, 6, 1);
      aGraph.NovaAresta(0, 7, 1);
      aGraph.NovaAresta(7, 8, 1);
      aGraph.NovaAresta(8, 9, 1);
      aGraph.NovaAresta(0, 10, 1);
      aGraph.NovaAresta(10, 11, 1);
      aGraph.NovaAresta(11, 12, 1);
      aGraph.ExibirAdjacencias();
      aGraph.PercursoEmProfundidade(txtResultado);
    }

    private void btnLargura_Click(object sender, EventArgs e)
    {
      Grafo aGraph = new Grafo(dgvGrafo);
      aGraph.NovoVertice("A");
      aGraph.NovoVertice("B");
      aGraph.NovoVertice("C");
      aGraph.NovoVertice("D");
      aGraph.NovoVertice("E");
      aGraph.NovoVertice("F");
      aGraph.NovoVertice("G");
      aGraph.NovoVertice("H");
      aGraph.NovoVertice("I");
      aGraph.NovoVertice("J");
      aGraph.NovoVertice("K");
      aGraph.NovoVertice("L");
      aGraph.NovoVertice("M");
      aGraph.NovaAresta(0, 1, 1);
      aGraph.NovaAresta(1, 2, 1);
      aGraph.NovaAresta(2, 3, 1);   
      aGraph.NovaAresta(0, 4, 1);
      aGraph.NovaAresta(4, 5, 1);
      aGraph.NovaAresta(5, 6, 1);
      aGraph.NovaAresta(0, 7, 1);
      aGraph.NovaAresta(7, 8, 1);
      aGraph.NovaAresta(8, 9, 1);
      aGraph.NovaAresta(0, 10, 1);
      aGraph.NovaAresta(10, 11, 1);
      aGraph.NovaAresta(11, 12, 1);
      aGraph.ExibirAdjacencias();
      aGraph.percursoPorLargura(txtResultado);

    }
  }
}
