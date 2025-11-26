namespace apGrafo
{
  partial class FrmGrafos
  {
    /// <summary>
    /// Variável de designer necessária.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Limpar os recursos que estão sendo usados.
    /// </summary>
    /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Código gerado pelo Windows Form Designer

    /// <summary>
    /// Método necessário para suporte ao Designer - não modifique 
    /// o conteúdo deste método com o editor de código.
    /// </summary>
    private void InitializeComponent()
    {
      this.dgvGrafo = new System.Windows.Forms.DataGridView();
      this.label1 = new System.Windows.Forms.Label();
      this.txtResultado = new System.Windows.Forms.TextBox();
      this.btnOrdenacao1 = new System.Windows.Forms.Button();
      this.btnOrdenacao2 = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.btnProfundidade = new System.Windows.Forms.Button();
      this.btnLargura = new System.Windows.Forms.Button();
      this.btnArvoreGeradoraMinima = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.dgvGrafo)).BeginInit();
      this.SuspendLayout();
      // 
      // dgvGrafo
      // 
      this.dgvGrafo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvGrafo.Location = new System.Drawing.Point(2, 4);
      this.dgvGrafo.Name = "dgvGrafo";
      this.dgvGrafo.Size = new System.Drawing.Size(400, 434);
      this.dgvGrafo.TabIndex = 0;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(409, 13);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(58, 13);
      this.label1.TabIndex = 1;
      this.label1.Text = "Resultado:";
      // 
      // txtResultado
      // 
      this.txtResultado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtResultado.Location = new System.Drawing.Point(412, 30);
      this.txtResultado.Name = "txtResultado";
      this.txtResultado.Size = new System.Drawing.Size(387, 20);
      this.txtResultado.TabIndex = 2;
      // 
      // btnOrdenacao1
      // 
      this.btnOrdenacao1.Location = new System.Drawing.Point(548, 64);
      this.btnOrdenacao1.Name = "btnOrdenacao1";
      this.btnOrdenacao1.Size = new System.Drawing.Size(88, 30);
      this.btnOrdenacao1.TabIndex = 3;
      this.btnOrdenacao1.Text = "Exemplo 1";
      this.btnOrdenacao1.UseVisualStyleBackColor = true;
      this.btnOrdenacao1.Click += new System.EventHandler(this.btnOrdenacao1_Click);
      // 
      // btnOrdenacao2
      // 
      this.btnOrdenacao2.Location = new System.Drawing.Point(642, 64);
      this.btnOrdenacao2.Name = "btnOrdenacao2";
      this.btnOrdenacao2.Size = new System.Drawing.Size(75, 30);
      this.btnOrdenacao2.TabIndex = 4;
      this.btnOrdenacao2.Text = "Exemplo 2";
      this.btnOrdenacao2.UseVisualStyleBackColor = true;
      this.btnOrdenacao2.Click += new System.EventHandler(this.btnOrdenacao2_Click);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(412, 73);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(116, 13);
      this.label2.TabIndex = 5;
      this.label2.Text = "Ordenação Topológica";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(415, 126);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(54, 13);
      this.label3.TabIndex = 6;
      this.label3.Text = "Percursos";
      // 
      // btnProfundidade
      // 
      this.btnProfundidade.Location = new System.Drawing.Point(548, 115);
      this.btnProfundidade.Name = "btnProfundidade";
      this.btnProfundidade.Size = new System.Drawing.Size(88, 30);
      this.btnProfundidade.TabIndex = 7;
      this.btnProfundidade.Text = "Profundidade";
      this.btnProfundidade.UseVisualStyleBackColor = true;
      this.btnProfundidade.Click += new System.EventHandler(this.btnProfundidade_Click);
      // 
      // btnLargura
      // 
      this.btnLargura.Location = new System.Drawing.Point(642, 115);
      this.btnLargura.Name = "btnLargura";
      this.btnLargura.Size = new System.Drawing.Size(75, 30);
      this.btnLargura.TabIndex = 8;
      this.btnLargura.Text = "Largura";
      this.btnLargura.UseVisualStyleBackColor = true;
      this.btnLargura.Click += new System.EventHandler(this.btnLargura_Click);
      // 
      // btnArvoreGeradoraMinima
      // 
      this.btnArvoreGeradoraMinima.Location = new System.Drawing.Point(723, 115);
      this.btnArvoreGeradoraMinima.Name = "btnArvoreGeradoraMinima";
      this.btnArvoreGeradoraMinima.Size = new System.Drawing.Size(75, 48);
      this.btnArvoreGeradoraMinima.TabIndex = 9;
      this.btnArvoreGeradoraMinima.Text = "Árvore Geradora Mínima";
      this.btnArvoreGeradoraMinima.UseVisualStyleBackColor = true;
      // 
      // FrmGrafos
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(803, 450);
      this.Controls.Add(this.btnArvoreGeradoraMinima);
      this.Controls.Add(this.btnLargura);
      this.Controls.Add(this.btnProfundidade);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.btnOrdenacao2);
      this.Controls.Add(this.btnOrdenacao1);
      this.Controls.Add(this.txtResultado);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.dgvGrafo);
      this.Name = "FrmGrafos";
      this.Text = "Estudo de grafos";
      ((System.ComponentModel.ISupportInitialize)(this.dgvGrafo)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DataGridView dgvGrafo;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox txtResultado;
    private System.Windows.Forms.Button btnOrdenacao1;
    private System.Windows.Forms.Button btnOrdenacao2;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Button btnProfundidade;
    private System.Windows.Forms.Button btnLargura;
    private System.Windows.Forms.Button btnArvoreGeradoraMinima;
  }
}

