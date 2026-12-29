using AForge.Fuzzy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace EstacionamentoFuzzy
{
    public partial class Form1 : Form
    {
        double proporcaoX, proporcaoY;

        // Ângulo atual do carro (graus), usado para desenhá-lo virado na direção do movimento
        double anguloAtual = 90;

        public Form1()
        {
            InitializeComponent();

            // Evita que o carro pisque ao ser redesenhado
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(carro, true, null);

            carro.Visible = false;
            panelVaga.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Iniciar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Iniciar()
        {
            proporcaoX = Convert.ToDouble(panelCarro.Size.Width) / 100D;
            proporcaoY = Convert.ToDouble(panelCarro.Size.Height) / 100D;

            panelVaga.Location = new Point((panelCarro.Width - panelVaga.Width) / 2, panelVaga.Location.Y);

            carro.Visible = true;
            panelVaga.Visible = true;
            double r = 1;
            double phi = Convert.ToDouble(txtPhi.Text);
            double x = Convert.ToDouble(txtX.Text);
            double y = Convert.ToDouble(txtY.Text);
            phi = NormalizarAngulo(phi);
            anguloAtual = phi;

            while(y < 96)
            {
                //Atualiza a posição do volante
                int theta = evalFis(x, phi);

                //Atualiza a posição do carro
                phi = NormalizarAngulo(phi + theta);
                anguloAtual = phi;
                x = x + (r * Math.Cos(phi * Math.PI / 180));
                y = y + (r * Math.Sin(phi * Math.PI / 180));
            
                //Desenha o carro
                PlotCar(x, y);

                System.Threading.Thread.Sleep(10);
            }
        }

        private int evalFis(double x, double phi)
        {
            FuzzySet fsAntes = new FuzzySet("Antes", new TrapezoidalFunction(0, 0, 40, 50));
            FuzzySet fsMeio = new FuzzySet("Meio", new TrapezoidalFunction(49, 50, 50, 51));
            FuzzySet fsDepois = new FuzzySet("Depois", new TrapezoidalFunction(50, 60, 100, 100));

            //Input 1
            LinguisticVariable lvPosX = new LinguisticVariable("X", 0, 100);
            lvPosX.AddLabel(fsAntes);
            lvPosX.AddLabel(fsMeio);
            lvPosX.AddLabel(fsDepois);

            FuzzySet fsSudeste = new FuzzySet("Sudeste", new TrapezoidalFunction(-90, -45, -45, 0));
            FuzzySet fsLeste = new FuzzySet("Leste", new TrapezoidalFunction(-45, 0, 0, 45));
            FuzzySet fsNordeste = new FuzzySet("Nordeste", new TrapezoidalFunction(0, 45, 45, 90));
            FuzzySet fsNorte = new FuzzySet("Norte", new TrapezoidalFunction(45, 90, 90, 135));
            FuzzySet fsNoroeste = new FuzzySet("Noroeste", new TrapezoidalFunction(90, 135, 135, 180));
            FuzzySet fsOeste = new FuzzySet("Oeste", new TrapezoidalFunction(135, 180, 180, 225));
            FuzzySet fsSudoeste = new FuzzySet("Sudoeste", new TrapezoidalFunction(180, 225, 225, 270));

            //Input 2
            LinguisticVariable lvAnguloPhi = new LinguisticVariable("Phi", -90, 270);
            lvAnguloPhi.AddLabel(fsSudeste);
            lvAnguloPhi.AddLabel(fsLeste);
            lvAnguloPhi.AddLabel(fsNordeste);
            lvAnguloPhi.AddLabel(fsNorte);
            lvAnguloPhi.AddLabel(fsNoroeste);
            lvAnguloPhi.AddLabel(fsOeste);
            lvAnguloPhi.AddLabel(fsSudoeste);

            FuzzySet fsDireita = new FuzzySet("Direita", new TrapezoidalFunction(-30, -30, -5, -1));
            FuzzySet fsEsquerda = new FuzzySet("Esquerda", new TrapezoidalFunction(1, 5, 30, 30));
            FuzzySet fsFrente = new FuzzySet("Frente", new TrapezoidalFunction(-10, 0, 0, 10));

            //Output
            LinguisticVariable lvAnguloTheta = new LinguisticVariable("Theta", -30, 30);
            lvAnguloTheta.AddLabel(fsDireita);
            lvAnguloTheta.AddLabel(fsEsquerda);
            lvAnguloTheta.AddLabel(fsFrente);

            Database fuzzyDB = new Database();
            fuzzyDB.AddVariable(lvPosX);
            fuzzyDB.AddVariable(lvAnguloPhi);
            fuzzyDB.AddVariable(lvAnguloTheta);

            //Sistema de inferência
            InferenceSystem IS = new InferenceSystem(fuzzyDB, new CentroidDefuzzifier(1000));

            //Regras
            IS.NewRule("Rule 1", "IF X IS Antes AND Phi IS Sudeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 2", "IF X IS Antes AND Phi IS Leste THEN Theta IS Frente");
            IS.NewRule("Rule 3", "IF X IS Antes AND Phi IS Nordeste THEN Theta IS Direita");
            IS.NewRule("Rule 4", "IF X IS Antes AND Phi IS Norte THEN Theta IS Direita");
            IS.NewRule("Rule 5", "IF X IS Antes AND Phi IS Noroeste THEN Theta IS Direita");
            IS.NewRule("Rule 6", "IF X IS Antes AND Phi IS Oeste THEN Theta IS Direita");
            IS.NewRule("Rule 7", "IF X IS Antes AND Phi IS Sudoeste THEN Theta IS Direita");
            IS.NewRule("Rule 8", "IF X IS Meio AND Phi IS Sudeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 9", "IF X IS Meio AND Phi IS Leste THEN Theta IS Esquerda");
            IS.NewRule("Rule 10", "IF X IS Meio AND Phi IS Nordeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 11", "IF X IS Meio AND Phi IS Norte THEN Theta IS Frente");
            IS.NewRule("Rule 12", "IF X IS Meio AND Phi IS Noroeste THEN Theta IS Direita");
            IS.NewRule("Rule 13", "IF X IS Meio AND Phi IS Oeste THEN Theta IS Direita");
            IS.NewRule("Rule 14", "IF X IS Meio AND Phi IS Sudoeste THEN Theta IS Direita");
            IS.NewRule("Rule 15", "IF X IS Depois AND Phi IS Sudeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 16", "IF X IS Depois AND Phi IS Leste THEN Theta IS Esquerda");
            IS.NewRule("Rule 17", "IF X IS Depois AND Phi IS Nordeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 18", "IF X IS Depois AND Phi IS Norte THEN Theta IS Esquerda");
            IS.NewRule("Rule 19", "IF X IS Depois AND Phi IS Noroeste THEN Theta IS Esquerda");
            IS.NewRule("Rule 20", "IF X IS Depois AND Phi IS Oeste THEN Theta IS Frente");
            IS.NewRule("Rule 21", "IF X IS Depois AND Phi IS Sudoeste THEN Theta IS Direita");

            //Inputs (mantidos dentro do universo das variáveis para que sempre haja pertinência)
            IS.SetInput("X", (float)Math.Max(0.5, Math.Min(99.5, x)));
            IS.SetInput("Phi", (float)NormalizarAngulo(phi));

            try
            {
                return Convert.ToInt32(IS.Evaluate("Theta"));
            }
            catch (Exception)
            {
                // Nenhuma regra disparou: mantém o volante reto neste passo
                return 0;
            }
        }

        // Leva o ângulo para o intervalo (-90, 270), o mesmo universo da variável Phi
        private static double NormalizarAngulo(double angulo)
        {
            while (angulo >= 270) angulo -= 360;
            while (angulo <= -90) angulo += 360;
            return angulo;
        }

        //private int evalFis(double x, double phi)
        //{
        //    // linguistic labels (fuzzy sets) that compose the distances
        //    FuzzySet fsAntes = new FuzzySet( "Antes", new TrapezoidalFunction( 0, 0, 30, 49 ) );
        //    FuzzySet fsMeio = new FuzzySet( "Meio", new TrapezoidalFunction( 30, 50, 50, 70 ) );
        //    FuzzySet fsDepois = new FuzzySet( "Depois", new TrapezoidalFunction( 51, 70, 100, 100 ) );

        //    // front distance (input)
        //    LinguisticVariable lvPosX = new LinguisticVariable( "X", 0, 100 );
        //    lvPosX.AddLabel( fsAntes );
        //    lvPosX.AddLabel( fsMeio );
        //    lvPosX.AddLabel( fsDepois );

        //    // linguistic labels (fuzzy sets) that compose the angle
        //    FuzzySet fsSudeste = new FuzzySet( "Sudeste", new TrapezoidalFunction( -90, -45, -45, 0 ) );
        //    FuzzySet fsLeste = new FuzzySet( "Leste", new TrapezoidalFunction( -45, 0, 0, 45 ) );
        //    FuzzySet fsNordeste = new FuzzySet( "Nordeste", new TrapezoidalFunction( 0, 45, 45, 90 ) );
        //    FuzzySet fsNorte = new FuzzySet( "Norte", new TrapezoidalFunction( 45, 90, 90, 135 ) );
        //    FuzzySet fsNoroeste = new FuzzySet("Noroeste", new TrapezoidalFunction(90, 135, 135, 180));
        //    FuzzySet fsOeste = new FuzzySet("Oeste", new TrapezoidalFunction(135, 180, 180, 225));
        //    FuzzySet fsSudoeste = new FuzzySet("Sudoeste", new TrapezoidalFunction(180, 225, 225, 270));

        //    // angle
        //    LinguisticVariable lvAnguloPhi = new LinguisticVariable( "Phi", -90, 270 );
        //    lvAnguloPhi.AddLabel( fsSudeste );
        //    lvAnguloPhi.AddLabel( fsLeste );
        //    lvAnguloPhi.AddLabel( fsNordeste );
        //    lvAnguloPhi.AddLabel( fsNorte );
        //    lvAnguloPhi.AddLabel(fsNoroeste);
        //    lvAnguloPhi.AddLabel(fsOeste);
        //    lvAnguloPhi.AddLabel(fsSudoeste);

        //    FuzzySet fsDireita = new FuzzySet("Direita", new TrapezoidalFunction(-30, - 30, - 5, - 1));
        //    FuzzySet fsEsquerda = new FuzzySet("Esquerda", new TrapezoidalFunction(1, 5, 30, 30));
        //    FuzzySet fsFrente = new FuzzySet("Frente", new TrapezoidalFunction(-10, 0, 0, 10));

        //    // front distance (input)
        //    LinguisticVariable lvAnguloTheta = new LinguisticVariable("Theta", -30, 30);
        //    lvAnguloTheta.AddLabel(fsDireita);
        //    lvAnguloTheta.AddLabel(fsEsquerda);
        //    lvAnguloTheta.AddLabel(fsFrente);

        //    // the database
        //    Database fuzzyDB = new Database( );
        //    fuzzyDB.AddVariable( lvPosX );
        //    fuzzyDB.AddVariable( lvAnguloPhi );
        //    fuzzyDB.AddVariable( lvAnguloTheta );

        //    // creating the inference system
        //    InferenceSystem IS = new InferenceSystem( fuzzyDB, new CentroidDefuzzifier( 1000 ) );

        //    // going Straight
        //    //IS.NewRule( "Rule 1", "IF FrontalDistance IS Far THEN Theta IS Zero" );
        //    IS.NewRule("Rule 1", "IF X IS Antes AND Phi IS Sudeste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 2", "IF X IS Antes AND Phi IS Leste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 3", "IF X IS Antes AND Phi IS Nordeste THEN Theta IS Frente");
        //    IS.NewRule("Rule 4", "IF X IS Antes AND Phi IS Norte THEN Theta IS Direita");
        //    IS.NewRule("Rule 5", "IF X IS Antes AND Phi IS Noroeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 6", "IF X IS Antes AND Phi IS Oeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 7", "IF X IS Antes AND Phi IS Sudoeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 8", "IF X IS Meio AND Phi IS Sudeste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 9", "IF X IS Meio AND Phi IS Leste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 10", "IF X IS Meio AND Phi IS Nordeste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 11", "IF X IS Meio AND Phi IS Norte THEN Theta IS Frente");
        //    IS.NewRule("Rule 12", "IF X IS Meio AND Phi IS Noroeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 13", "IF X IS Meio AND Phi IS Oeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 14", "IF X IS Meio AND Phi IS Sudoeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 15", "IF X IS Depois AND Phi IS Sudeste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 16", "IF X IS Depois AND Phi IS Leste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 17", "IF X IS Depois AND Phi IS Nordeste THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 18", "IF X IS Depois AND Phi IS Norte THEN Theta IS Esquerda");
        //    IS.NewRule("Rule 19", "IF X IS Depois AND Phi IS Noroeste THEN Theta IS Frente");
        //    IS.NewRule("Rule 20", "IF X IS Depois AND Phi IS Oeste THEN Theta IS Direita");
        //    IS.NewRule("Rule 21", "IF X IS Depois AND Phi IS Sudoeste THEN Theta IS Direita");

        //    // inference section

        //    // setting inputs
        //    IS.SetInput( "X", (float)x );
        //    IS.SetInput("Phi", (float)phi );

        //    int theta = Convert.ToInt32(IS.Evaluate("Theta"));
        //    return theta;           
        //}

        private void PlotCar(double x, double y)
        {
            int posicaoX = Convert.ToInt32(x * proporcaoX) - (carro.Width / 2);
            int posicaoY = panelCarro.Size.Height - (Convert.ToInt32(y * proporcaoY) + (carro.Height));

            carro.Location = new Point(posicaoX, posicaoY);
            this.Refresh();
        }

        // Desenha o carro visto de cima, girado conforme o ângulo Phi
        private void carro_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Origem no centro do painel; Phi cresce no sentido anti-horário e o eixo Y da tela é invertido
            g.TranslateTransform(carro.Width / 2f, carro.Height / 2f);
            g.RotateTransform((float)-anguloAtual);

            // O carro é desenhado apontando para a direita (+X): 24 px de comprimento e 12 px de largura
            using (SolidBrush pneu = new SolidBrush(Color.FromArgb(40, 40, 40)))
            {
                g.FillRectangle(pneu, -9f, -7f, 5f, 2f);
                g.FillRectangle(pneu, 4f, -7f, 5f, 2f);
                g.FillRectangle(pneu, -9f, 5f, 5f, 2f);
                g.FillRectangle(pneu, 4f, 5f, 5f, 2f);
            }

            using (GraphicsPath carroceria = RetanguloArredondado(new RectangleF(-12f, -6f, 24f, 12f), 4f))
            using (SolidBrush azul = new SolidBrush(Color.DodgerBlue))
            using (Pen contorno = new Pen(Color.FromArgb(0, 70, 160), 1f))
            {
                g.FillPath(azul, carroceria);
                g.DrawPath(contorno, carroceria);
            }

            using (SolidBrush teto = new SolidBrush(Color.FromArgb(25, 105, 205)))
            {
                g.FillRectangle(teto, -6f, -4.5f, 7.5f, 9f);
            }

            using (SolidBrush vidro = new SolidBrush(Color.FromArgb(205, 230, 250)))
            {
                g.FillRectangle(vidro, 2f, -4.5f, 3.5f, 9f);   // para-brisa
                g.FillRectangle(vidro, -9f, -4f, 2.5f, 8f);    // vidro traseiro
            }

            using (SolidBrush farol = new SolidBrush(Color.Gold))
            {
                g.FillEllipse(farol, 9.5f, -5f, 2.5f, 2.5f);
                g.FillEllipse(farol, 9.5f, 2.5f, 2.5f, 2.5f);
            }
        }

        private static GraphicsPath RetanguloArredondado(RectangleF r, float raio)
        {
            float d = raio * 2f;
            GraphicsPath caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180f, 90f);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            caminho.CloseFigure();
            return caminho;
        }
    }
}
