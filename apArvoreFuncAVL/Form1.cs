using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace apArvore
{
  public partial class FrmFuncionario : Form
  {
    public FrmFuncionario()
    {
      InitializeComponent();
    }

    ArvoreAVL<Funcionario> arvore, arvoreB;



    private void button1_Click(object sender, EventArgs e)
    {

    }

    private void FrmArvore_Load(object sender, EventArgs e)
    {
      arvore = new ArvoreAVL<Funcionario>();
      arvore.LerArquivoDeRegistros("c:\\temp\\func.dat");
    }

    private void btnEm_Ordem_Click(object sender, EventArgs e)
    {

    }

    private void btnPos_Ordem_Click(object sender, EventArgs e)
    {

    }

    private void pbArvore_Paint(object sender, PaintEventArgs e)
    {

    }

    private void button7_Click(object sender, EventArgs e)
    {

    }

    private void button2_Click(object sender, EventArgs e)
    {

    }

    private void button3_Click(object sender, EventArgs e)
    {

    }

    private void button4_Click(object sender, EventArgs e)
    {

    }

    private void button5_Click(object sender, EventArgs e)
    {

    }

    private void button6_Click(object sender, EventArgs e)
    {

    }

    private void btnPorNiveis_Click(object sender, EventArgs e)
    {

    }

    private void btnLargura_Click(object sender, EventArgs e)
    {
 
    }

    private void btnAntecessores_Click(object sender, EventArgs e)
    {
     
    }

    private void pnlArvore_Paint(object sender, PaintEventArgs e)
    {
      arvore.Desenhar(pnlArvore);
    }

    private void panel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void btnExibir_Click(object sender, EventArgs e)
    {
      if (txtMatricula.Text != "")
      {
        var proc = new Funcionario(int.Parse(txtMatricula.Text));
        if (arvore.Existe(proc))  // Existe ajusta o ponteiro "atual" da árvore
        {
          var func = arvore.Atual.Info; // funcionário apontado por "atual"
          txtNome.Text = func.Nome;
          dtpNascimento.Value = func.Nascimento;
          txtCodigoSecao.Text = func.CodigoSecao.ToString();
          txtMatriculaChefe.Text = func.MatriculaChefe.ToString();
          txtSalario.Text = func.Salario.ToString();
          udDependentes.Value = func.QuantosDependentes;
          chkAfastado.Checked = func.Afastado;
        }
        else
          MessageBox.Show("Não encontrou essa matrícula!");
        pnlArvore.Invalidate();
      }
    }

    private void btnIncluir_Click(object sender, EventArgs e)
    {
      if (txtMatricula.Text != "" /* e os demais campos também */)
      {
        var func = new Funcionario(int.Parse(txtMatricula.Text),
                        txtNome.Text, dtpNascimento.Value,
                        int.Parse(txtCodigoSecao.Text),
                        int.Parse(txtMatriculaChefe.Text),
                        (int)udDependentes.Value,
                        double.Parse(txtSalario.Text),
                        chkAfastado.Checked);
        try
        {
          arvore.InserirBalanceado(func);
          MessageBox.Show("Funcionário incluído!");
        }
        catch {
          MessageBox.Show("Funcionário já existe, não incluiu!");
        }
        pnlArvore.Invalidate();
      }
    }

    private void button8_Click(object sender, EventArgs e)
    {

    }

    private void FrmFuncionario_FormClosing(object sender, FormClosingEventArgs e)
    {
      arvore.GravarArquivoDeRegistros("c:\\temp\\func.dat");
    }

    private void btnExcluir_Click(object sender, EventArgs e)
    {
      if (txtMatricula.Text != "")
      {
        var funcAExcluir = new Funcionario(int.Parse(txtMatricula.Text));
        if (arvore.Excluir(funcAExcluir))
          MessageBox.Show("Funcionário excluído");
        else
          MessageBox.Show("Matrícula não encontrada, não excluído");
        pnlArvore.Invalidate();
      }
    }

    private void button1_Click_1(object sender, EventArgs e)
    {

    }
  }
}
