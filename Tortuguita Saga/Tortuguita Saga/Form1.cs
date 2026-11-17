using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Tortuguita_Saga
{
    public partial class Form1 : Form
    {
        // =====================================
        // BLOCK - EASY
        // =====================================

        private Image block1;
        private Image block2;
        private Image blockBoss;

        private Point posBlock1 = new Point(700, 160);
        private Point posBlock2 = new Point(850, 160);
        private Point posBlockBoss = new Point(980, 100);


        // =====================================
        // BON O BON - MEDIUM
        // =====================================

        private Image bonobon1;
        private Image bonobon2;
        private Image bonobonBoss;

        private Point posBonobon1 = new Point(965, 320);
        private Point posBonobon2 = new Point(965, 450);
        private Point posBonobonBoss = new Point(850, 470);


        // =====================================
        // 7 BELO - HARD
        // =====================================

        private Image belo1;
        private Image belo2;
        private Image beloBoss;

        private Point posBelo1 = new Point(715, 570);
        private Point posBelo2 = new Point(630, 570);
        private Point posBeloBoss = new Point(495, 515);


        // =====================================
        // ARENAS DOS BOSSES
        // =====================================

        private Image arenaBlock;
        private Image arenaBonobon;
        private Image arenaBelo;

        private Point posArenaBlock = new Point(935, 80);
        private Point posArenaBonobon = new Point(800, 450);
        private Point posArenaBelo = new Point(447, 500);


        // =====================================
        // BARREIRAS
        // =====================================

        private Image barreiraBlock;
        private Image barreiraBonobon;
        private Image barreira7Belo;

        private Rectangle posBarreiraBlock =
            new Rectangle(952, 260, 64, 64);

        private Rectangle posBarreiraBonobon =
            new Rectangle(730, 560, 100, 100);

        private Rectangle posBarreira7Belo =
            new Rectangle(350, 550, 100, 100);


        // =====================================
        // CONTROLE DE DERROTA DOS BOSSES
        // =====================================


        private bool bossBlockDerrotado = false;
        private bool bossBonobonDerrotado = false;
        private bool bossBeloDerrotado = false;

        private bool block1Derrotado = false;
        private bool block2Derrotado = false;
        private bool blockBossDerrotado = false;

        private bool bonobon1Derrotado = false;
        private bool bonobon2Derrotado = false;
        private bool bonobonBossDerrotado = false;

        private bool belo1Derrotado = false;
        private bool belo2Derrotado = false;
        private bool beloBossDerrotado = false;


        // =====================================
        // PERSONAGEM
        // =====================================

        private Image playerSheet;

        private Timer timerMovimento;

        // Posição dos pés do personagem
        private PointF posJogador;

        // Velocidade do personagem
        private float velocidadeJogador = 2.2f;

        // Direção da animação:
        // 0 = frente
        // 1 = esquerda
        // 2 = direita
        // 3 = costas

        private int linhaAnimacao = 0;

        // Quadro atual da animação
        private int quadroAnimacao = 0;

        private int contadorAnimacao = 0;

        // Caminho automático passando pelos três grupos de inimigos.
        // Os pontos de parada são: Block 1, Block 2, Boss Block,
        // Bon o Bon 1, Bon o Bon 2, Boss Bon o Bon,
        // 7Belo 1, 7Belo 2 e Boss 7Belo.
        private PointF[] caminhoJogador =
        {
            new PointF(390, 315),
            new PointF(470, 315),
            new PointF(550, 300),
            new PointF(610, 270),
            new PointF(650, 220),  // Block 1
            new PointF(720, 220),
            new PointF(800, 220),  // Block 2
            new PointF(930, 240),
            new PointF(930, 350),
            new PointF(984, 350),  // Frente da escada do Boss Block
            new PointF(1040, 350),
            new PointF(1040, 335),
            new PointF(1020, 335), // Bon o Bon 1
            new PointF(1020, 430),
            new PointF(1020, 470), // Bon o Bon 2
            new PointF(980, 520),
            new PointF(900, 620),
            new PointF(850, 650), // Frente da arena do Boss Bon o Bon
            new PointF(800, 680),
            new PointF(715, 650),
            new PointF(715, 625), // 7Belo 1
            new PointF(630, 650),
            new PointF(630, 625), // 7Belo 2
            new PointF(550, 650),
            new PointF(500, 680),
            new PointF(495, 680)  // Frente da arena do Boss 7Belo
        };

        // Índices dos pontos em que o personagem deve parar para batalhar.
        private int[] pontosDeParada = { 4, 6, 9, 12, 14, 17, 20, 22, 25 };
        private int paradaAtual = 0;
        private int indiceDestino = 1;
        private bool batalhaIniciada = false;



        // =====================================
        // SISTEMA DE BATALHA E BANCO DE PERGUNTAS
        // =====================================

        private int vidasJogador = 3;
        private int pontuacao = 0;
        private int perguntaAtual = 0;
        private int acertosBatalha = 0;

        // 0 = Block (fácil), 1 = Bon o Bon (médio), 2 = 7Belo (difícil)
        private int grupoAtual = 0;

        // 0 = primeiro monstrinho, 1 = segundo monstrinho, 2 = Boss
        private int etapaInimigo = 0;

        private Random sorteador = new Random();

        private class Pergunta
        {
            public string Enunciado;
            public string[] Alternativas;
            public int RespostaCorreta;

            public Pergunta(string enunciado, string[] alternativas, int respostaCorreta)
            {
                Enunciado = enunciado;
                Alternativas = alternativas;
                RespostaCorreta = respostaCorreta;
            }
        }

        // BLOCK - FÁCIL
        private List<Pergunta> bancoPerguntasBlock = new List<Pergunta>
        {
            new Pergunta("Qual ingrediente é a base do chocolate?", new string[] { "A) Cacau", "B) Morango", "C) Limão", "D) Uva" }, 0),
            new Pergunta("De qual planta vem o cacau?", new string[] { "A) Macieira", "B) Cacaueiro", "C) Bananeira", "D) Laranjeira" }, 1),
            new Pergunta("Qual destes é um tipo de chocolate?", new string[] { "A) Chocolate ao leite", "B) Chocolate de tomate", "C) Chocolate de alface", "D) Chocolate de arroz" }, 0),
            new Pergunta("Qual ingrediente é usado para adoçar muitos chocolates?", new string[] { "A) Sal", "B) Açúcar", "C) Pimenta", "D) Vinagre" }, 1),
            new Pergunta("Qual destes produtos é feito a partir do cacau?", new string[] { "A) Manteiga de cacau", "B) Azeite", "C) Farinha de trigo", "D) Café solúvel" }, 0),
            new Pergunta("Qual destes costuma ser vendido em barra?", new string[] { "A) Chocolate", "B) Suco", "C) Refrigerante", "D) Água" }, 0)
        };

        // BON O BON - MÉDIO
        private List<Pergunta> bancoPerguntasBonobon = new List<Pergunta>
        {
            new Pergunta("Qual é a principal matéria-prima do chocolate?", new string[] { "A) Cacau", "B) Milho", "C) Arroz", "D) Batata" }, 0),
            new Pergunta("O que caracteriza um bombom recheado?", new string[] { "A) Possui recheio envolvido por uma cobertura", "B) É sempre líquido", "C) Não possui cobertura", "D) É feito apenas de farinha" }, 0),
            new Pergunta("Qual destes ingredientes é comum em recheios doces?", new string[] { "A) Creme", "B) Vinagre", "C) Pimenta-do-reino", "D) Mostarda" }, 0),
            new Pergunta("Qual é a função da embalagem individual de um bombom?", new string[] { "A) Proteger e conservar o produto", "B) Aumentar seu peso", "C) Mudar seu sabor", "D) Substituir os ingredientes" }, 0),
            new Pergunta("O que acontece com o chocolate quando é aquecido demais?", new string[] { "A) Pode queimar ou perder a textura", "B) Vira água", "C) Congela", "D) Fica mais salgado" }, 0),
            new Pergunta("Qual destes sabores é frequentemente usado em doces?", new string[] { "A) Amendoim", "B) Alho", "C) Cebola", "D) Picles" }, 0)
        };

        // 7BELO - DIFÍCIL
        private List<Pergunta> bancoPerguntasBelo = new List<Pergunta>
        {
            new Pergunta("Qual ingrediente é a base da maioria das balas tradicionais?", new string[] { "A) Farinha", "B) Açúcar", "C) Sal", "D) Óleo" }, 1),
            new Pergunta("Para que serve o ácido cítrico em algumas balas?", new string[] { "A) Dar cor azul", "B) Aumentar o tamanho", "C) Proporcionar sabor ácido", "D) Substituir o açúcar" }, 2),
            new Pergunta("O que ajuda a definir a textura de uma bala durante a fabricação?", new string[] { "A) A temperatura e o ponto de cozimento", "B) A cor da embalagem", "C) O formato da loja", "D) O tamanho da caixa de transporte" }, 0),
            new Pergunta("Qual é uma função da gelatina em balas de goma?", new string[] { "A) Adoçar", "B) Dar cor", "C) Aumentar a acidez", "D) Dar estrutura e elasticidade" }, 3),
            new Pergunta("O que pode acontecer se uma calda de açúcar não atingir o ponto correto?", new string[] { "A) A bala pode ficar com textura inadequada", "B) A bala vira chocolate", "C) O açúcar desaparece", "D) O produto deixa de ter sabor" }, 0),
            new Pergunta("Por que a umidade precisa ser controlada em muitos tipos de bala?", new string[] { "A) Para mudar o nome do produto", "B) Para ajudar a manter a textura e a conservação", "C) Para transformar açúcar em farinha", "D) Para deixar a embalagem mais pesada" }, 1)
        };

        private List<Pergunta> perguntasSelecionadas = new List<Pergunta>();


        // =====================================
        // PAINEL DE BATALHA
        // =====================================

        private Panel painelBatalha;
        private Label tituloBatalha;
        private Label textoBatalha;
        private Label lblStatusBatalha;
        private Label lblProgressoBatalha;

        private Button[] botoesRespostas = new Button[4];


        // =====================================
        // CONSTRUTOR
        // =====================================

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Configuração do mapa
            pictureBoxMapa.Dock = DockStyle.Fill;
            pictureBoxMapa.SizeMode = PictureBoxSizeMode.StretchImage;


            // =====================================
            // CARREGAR INIMIGOS
            // =====================================

            string pasta = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Enemys"
            );


            // BLOCK

            string pastaBlock = Path.Combine(pasta, "Block");

            block1 = Image.FromFile(
                Path.Combine(pastaBlock, "block1.png"));

            block2 = Image.FromFile(
                Path.Combine(pastaBlock, "block2.png"));

            blockBoss = Image.FromFile(
                Path.Combine(pastaBlock, "blockBoss.png"));


            // BON O BON

            string pastaBonobon = Path.Combine(pasta, "Bonobon");

            bonobon1 = Image.FromFile(
                Path.Combine(pastaBonobon, "bonobon1.png"));

            bonobon2 = Image.FromFile(
                Path.Combine(pastaBonobon, "bonobon2.png"));

            bonobonBoss = Image.FromFile(
                Path.Combine(pastaBonobon, "bonobonBoss.png"));


            // 7 BELO

            string pastaBelo = Path.Combine(pasta, "7Belo");

            belo1 = Image.FromFile(
                Path.Combine(pastaBelo, "7belo1.png"));

            belo2 = Image.FromFile(
                Path.Combine(pastaBelo, "7belo2.png"));

            beloBoss = Image.FromFile(
                Path.Combine(pastaBelo, "7beloBoss.png"));


            // =====================================
            // CARREGAR ARENAS
            // =====================================

            string pastaArenas = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Map",
                "Arenas"
            );

            arenaBlock = Image.FromFile(
                Path.Combine(pastaArenas, "blockAren.png"));

            arenaBonobon = Image.FromFile(
                Path.Combine(pastaArenas, "bonobonAren.png"));

            arenaBelo = Image.FromFile(
                Path.Combine(pastaArenas, "7beloAren.png"));


            // =====================================
            // CARREGAR BARREIRAS
            // =====================================

            string pastaBarreiras = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Map",
                "Barriers"
            );

            barreiraBlock = Image.FromFile(
                Path.Combine(pastaBarreiras, "blockBarreira.png"));

            barreiraBonobon = Image.FromFile(
                Path.Combine(pastaBarreiras, "bonobonBarreira.png"));

            barreira7Belo = Image.FromFile(
                Path.Combine(pastaBarreiras, "7BeloBarreira.png"));


            // =====================================
            // CARREGAR PERSONAGEM
            // =====================================

            string pastaPlayer = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Player"
            );

            playerSheet = Image.FromFile(
                Path.Combine(pastaPlayer, "playerTartur.png")
            );

            // Posição inicial
            posJogador = caminhoJogador[0];


            // =====================================
            // CRIAR PAINEL DE BATALHA
            // =====================================

            CriarPainelBatalha();


            // =====================================
            // DESENHAR ELEMENTOS
            // =====================================

            pictureBoxMapa.Paint += DesenharInimigos;


            // =====================================
            // TIMER DO PERSONAGEM
            // =====================================

            timerMovimento = new Timer();

            timerMovimento.Interval = 30;

            timerMovimento.Tick += MoverJogador;

            timerMovimento.Start();
        }


        // =====================================
        // DESENHAR ELEMENTOS SOBRE O MAPA
        // =====================================

        private void DesenharInimigos(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;


            // =====================================
            // ARENAS
            // =====================================

            g.DrawImage(
                arenaBlock,
                posArenaBlock.X,
                posArenaBlock.Y,
                160,
                160
            );

            g.DrawImage(
                arenaBonobon,
                posArenaBonobon.X,
                posArenaBonobon.Y,
                160,
                160
            );

            g.DrawImage(
                arenaBelo,
                posArenaBelo.X,
                posArenaBelo.Y,
                160,
                160
            );


            // =====================================
            // BARREIRAS
            // =====================================

            if (!bossBlockDerrotado)
            {
                g.DrawImage(barreiraBlock, posBarreiraBlock);
            }

            if (!bossBonobonDerrotado)
            {
                g.DrawImage(barreiraBonobon, posBarreiraBonobon);
            }

            if (!bossBeloDerrotado)
            {
                g.DrawImage(barreira7Belo, posBarreira7Belo);
            }


            // =====================================
            // BLOCK
            // =====================================

            if (!block1Derrotado)
                g.DrawImage(block1, posBlock1.X, posBlock1.Y, 48, 48);

            if (!block2Derrotado)
                g.DrawImage(block2, posBlock2.X, posBlock2.Y, 48, 48);

            if (!bossBlockDerrotado)
                g.DrawImage(blockBoss, posBlockBoss.X, posBlockBoss.Y, 64, 64);


            // BON O BON
            if (!bonobon1Derrotado)
                g.DrawImage(bonobon1, posBonobon1.X, posBonobon1.Y, 48, 48);
            if (!bonobon2Derrotado)
                g.DrawImage(bonobon2, posBonobon2.X, posBonobon2.Y, 48, 48);
            if (!bossBonobonDerrotado)
                g.DrawImage(bonobonBoss, posBonobonBoss.X, posBonobonBoss.Y, 64, 64);

            // 7 BELO
            if (!belo1Derrotado)
                g.DrawImage(belo1, posBelo1.X, posBelo1.Y, 48, 48);
            if (!belo2Derrotado)
                g.DrawImage(belo2, posBelo2.X, posBelo2.Y, 48, 48);
            if (!bossBeloDerrotado)
                g.DrawImage(beloBoss, posBeloBoss.X, posBeloBoss.Y, 64, 64);




            if (playerSheet != null)
            {
                // Cada quadro mede 384 x 256
                Rectangle origem = new Rectangle(
                    quadroAnimacao * 384,
                    linhaAnimacao * 256,
                    384,
                    256
                );

                // Tamanho visual do personagem
                // A posição representa os pés da tartaruga
                Rectangle destino = new Rectangle(
                    (int)posJogador.X - 48,
                    (int)posJogador.Y - 64,
                    96,
                    64
                );

                g.DrawImage(
                    playerSheet,
                    destino,
                    origem,
                    GraphicsUnit.Pixel
                );
            }
        }


        // =====================================
        // MOVIMENTAÇÃO AUTOMÁTICA
        // =====================================

        private void MoverJogador(object sender, EventArgs e)
        {
            if (batalhaIniciada)
                return;

            if (indiceDestino >= caminhoJogador.Length)
            {
                FinalizarJogoVitoria();
                return;
            }

            PointF destino = caminhoJogador[indiceDestino];
            float dx = destino.X - posJogador.X;
            float dy = destino.Y - posJogador.Y;
            float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distancia <= velocidadeJogador)
            {
                posJogador = destino;
                indiceDestino++;

                if (paradaAtual < pontosDeParada.Length &&
                    indiceDestino - 1 == pontosDeParada[paradaAtual])
                {
                    IniciarBatalhaAtual();
                    pictureBoxMapa.Invalidate();
                    return;
                }
            }
            else
            {
                AtualizarDirecao(dx, dy);
                posJogador.X += (dx / distancia) * velocidadeJogador;
                posJogador.Y += (dy / distancia) * velocidadeJogador;
            }

            contadorAnimacao++;
            if (contadorAnimacao >= 4)
            {
                quadroAnimacao++;
                if (quadroAnimacao >= 4)
                    quadroAnimacao = 0;
                contadorAnimacao = 0;
            }

            pictureBoxMapa.Invalidate();
        }


        // =====================================
        // ATUALIZAR DIREÇÃO DO PERSONAGEM
        // =====================================

        private void AtualizarDirecao(float dx, float dy)
        {
            if (Math.Abs(dx) > Math.Abs(dy))
            {
                if (dx > 0)
                    linhaAnimacao = 2; // Direita
                else
                    linhaAnimacao = 1; // Esquerda
            }
            else
            {
                if (dy > 0)
                    linhaAnimacao = 0; // Frente
                else
                    linhaAnimacao = 3; // Costas
            }
        }


        // =====================================
        // CRIAR PAINEL DE BATALHA
        // =====================================

        private void CriarPainelBatalha()
        {
            painelBatalha = new Panel();

            painelBatalha.Size = new Size(520, 360);
            painelBatalha.BackColor = Color.FromArgb(35, 35, 55);
            painelBatalha.BorderStyle = BorderStyle.FixedSingle;
            painelBatalha.Visible = false;

            painelBatalha.Location = new Point(
                (pictureBoxMapa.ClientSize.Width - painelBatalha.Width) / 2,
                (pictureBoxMapa.ClientSize.Height - painelBatalha.Height) / 2
            );


            // TÍTULO

            tituloBatalha = new Label();

            tituloBatalha.Text = "BATALHA - BLOCK";
            tituloBatalha.ForeColor = Color.Gold;
            tituloBatalha.Font = new Font("Arial", 18, FontStyle.Bold);
            tituloBatalha.TextAlign = ContentAlignment.MiddleCenter;
            tituloBatalha.Location = new Point(10, 10);
            tituloBatalha.Size = new Size(500, 40);


            // STATUS: VIDAS E PONTUAÇÃO

            lblStatusBatalha = new Label();

            lblStatusBatalha.ForeColor = Color.White;
            lblStatusBatalha.Font = new Font("Arial", 11, FontStyle.Bold);
            lblStatusBatalha.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBatalha.Location = new Point(10, 50);
            lblStatusBatalha.Size = new Size(500, 30);


            // PERGUNTA

            textoBatalha = new Label();

            textoBatalha.ForeColor = Color.White;
            textoBatalha.Font = new Font("Arial", 12, FontStyle.Bold);
            textoBatalha.TextAlign = ContentAlignment.MiddleCenter;
            textoBatalha.Location = new Point(20, 90);
            textoBatalha.Size = new Size(480, 55);


            // ALTERNATIVAS

            for (int i = 0; i < 4; i++)
            {
                botoesRespostas[i] = new Button();

                botoesRespostas[i].Size = new Size(225, 45);

                botoesRespostas[i].Location = new Point(
                    i % 2 == 0 ? 20 : 275,
                    i < 2 ? 165 : 220
                );

                botoesRespostas[i].Font = new Font(
                    "Arial",
                    10,
                    FontStyle.Bold
                );

                botoesRespostas[i].BackColor = Color.FromArgb(65, 65, 90);
                botoesRespostas[i].ForeColor = Color.White;
                botoesRespostas[i].FlatStyle = FlatStyle.Flat;

                int resposta = i;

                botoesRespostas[i].Click += (sender, e) =>
                {
                    VerificarRespostaBlock(resposta);
                };

                painelBatalha.Controls.Add(botoesRespostas[i]);
            }


            // PROGRESSO

            lblProgressoBatalha = new Label();

            lblProgressoBatalha.ForeColor = Color.LightGray;
            lblProgressoBatalha.Font = new Font("Arial", 10);
            lblProgressoBatalha.TextAlign = ContentAlignment.MiddleCenter;
            lblProgressoBatalha.Location = new Point(10, 285);
            lblProgressoBatalha.Size = new Size(500, 35);


            painelBatalha.Controls.Add(tituloBatalha);
            painelBatalha.Controls.Add(lblStatusBatalha);
            painelBatalha.Controls.Add(textoBatalha);
            painelBatalha.Controls.Add(lblProgressoBatalha);

            pictureBoxMapa.Controls.Add(painelBatalha);

            painelBatalha.BringToFront();
        }


        // =====================================
        // NOMES E BANCO DO GRUPO ATUAL
        // =====================================

        private string ObterNomeGrupo()
        {
            if (grupoAtual == 0) return "BLOCK";
            if (grupoAtual == 1) return "BON O BON";
            return "7BELO";
        }

        private string ObterNomeInimigo()
        {
            if (etapaInimigo == 0) return "MONSTRINHO 1";
            if (etapaInimigo == 1) return "MONSTRINHO 2";
            return "BOSS";
        }

        private List<Pergunta> ObterBancoAtual()
        {
            if (grupoAtual == 0) return bancoPerguntasBlock;
            if (grupoAtual == 1) return bancoPerguntasBonobon;
            return bancoPerguntasBelo;
        }


        // =====================================
        // INICIAR BATALHA ATUAL
        // =====================================

        private void IniciarBatalhaAtual()
        {
            batalhaIniciada = true;
            timerMovimento.Stop();

            // Bosses ficam à frente da escada, olhando para cima.
            linhaAnimacao = etapaInimigo == 2 ? 3 : 2;
            quadroAnimacao = 0;

            perguntaAtual = 0;
            acertosBatalha = 0;
            perguntasSelecionadas.Clear();

            int quantidadePerguntas = etapaInimigo == 2 ? 3 : 1;
            List<Pergunta> bancoDisponivel = new List<Pergunta>(ObterBancoAtual());

            // Sorteia sem repetir perguntas dentro da mesma batalha.
            for (int i = 0; i < quantidadePerguntas; i++)
            {
                int indiceSorteado = sorteador.Next(bancoDisponivel.Count);
                perguntasSelecionadas.Add(bancoDisponivel[indiceSorteado]);
                bancoDisponivel.RemoveAt(indiceSorteado);
            }

            painelBatalha.Visible = true;
            painelBatalha.BringToFront();
            pictureBoxMapa.Invalidate();
            MostrarPerguntaAtual();
        }


        // =====================================
        // MOSTRAR PERGUNTA SORTEADA
        // =====================================

        private void MostrarPerguntaAtual()
        {
            if (perguntaAtual >= perguntasSelecionadas.Count)
            {
                AvaliarResultadoBoss();
                return;
            }

            Pergunta pergunta = perguntasSelecionadas[perguntaAtual];
            tituloBatalha.Text = "BATALHA - " + ObterNomeGrupo() + " - " + ObterNomeInimigo();
            textoBatalha.Text = pergunta.Enunciado;
            lblStatusBatalha.Text = $"Vidas: {vidasJogador}     |     Pontuação: {pontuacao}";

            if (etapaInimigo == 2)
                lblProgressoBatalha.Text = $"Pergunta {perguntaAtual + 1} de 3     |     Acertos: {acertosBatalha}";
            else
                lblProgressoBatalha.Text = "Acerte a pergunta para derrotar o monstrinho!";

            for (int i = 0; i < 4; i++)
            {
                botoesRespostas[i].Text = pergunta.Alternativas[i];
                botoesRespostas[i].Enabled = true;
                botoesRespostas[i].Visible = true;
            }
        }


        // =====================================
        // VERIFICAR RESPOSTA
        // =====================================

        private void VerificarRespostaBlock(int respostaEscolhida)
        {
            if (!batalhaIniciada || perguntaAtual >= perguntasSelecionadas.Count)
                return;

            Pergunta pergunta = perguntasSelecionadas[perguntaAtual];
            int pontosPorAcerto = (grupoAtual + 1) * 10;

            if (respostaEscolhida == pergunta.RespostaCorreta)
            {
                acertosBatalha++;
                pontuacao += pontosPorAcerto;

                // Para os dois monstrinhos, um acerto encerra a batalha.
                if (etapaInimigo < 2)
                {
                    MessageBox.Show(
                        $"Resposta correta! +{pontosPorAcerto} pontos! Você derrotou o inimigo!",
                        "Muito bem!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VencerInimigoAtual();
                    return;
                }
            }
            else
            {
                vidasJogador--;
                MessageBox.Show(
                    "Resposta incorreta! Você perdeu uma vida.",
                    "Ops!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (vidasJogador <= 0)
            {
                FinalizarBatalhaDerrota();
                return;
            }

            // No Boss, cada uma das três perguntas é respondida uma vez.
            // Nos monstrinhos, uma resposta errada permite tentar de novo.
            if (etapaInimigo == 2)
            {
                perguntaAtual++;
                if (perguntaAtual >= 3)
                {
                    AvaliarResultadoBoss();
                    return;
                }
            }

            MostrarPerguntaAtual();
        }


        // =====================================
        // AVALIAR RESULTADO DO BOSS
        // =====================================

        private void AvaliarResultadoBoss()
        {
            if (acertosBatalha >= 2)
            {
                MessageBox.Show(
                    "Você acertou pelo menos 2 das 3 perguntas!",
                    "Boss derrotado!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VencerInimigoAtual();
            }
            else
            {
                FinalizarBatalhaDerrota();
            }
        }


        // =====================================
        // AVANÇAR PARA O PRÓXIMO INIMIGO
        // =====================================

        private void VencerInimigoAtual()
        {
            if (grupoAtual == 0)
            {
                if (etapaInimigo == 0) block1Derrotado = true;
                else if (etapaInimigo == 1) block2Derrotado = true;
                else bossBlockDerrotado = true;
            }
            else if (grupoAtual == 1)
            {
                if (etapaInimigo == 0) bonobon1Derrotado = true;
                else if (etapaInimigo == 1) bonobon2Derrotado = true;
                else bossBonobonDerrotado = true;
            }
            else
            {
                if (etapaInimigo == 0) belo1Derrotado = true;
                else if (etapaInimigo == 1) belo2Derrotado = true;
                else bossBeloDerrotado = true;
            }

            paradaAtual++;

            if (etapaInimigo < 2)
            {
                etapaInimigo++;
            }
            else
            {
                grupoAtual++;
                etapaInimigo = 0;
            }

            pictureBoxMapa.Invalidate();

            if (grupoAtual >= 3)
            {
                FinalizarJogoVitoria();
                return;
            }

            painelBatalha.Visible = false;
            batalhaIniciada = false;
            timerMovimento.Start();
        }


        // =====================================
        // FINALIZAR JOGO COM VITÓRIA
        // =====================================

        private void FinalizarJogoVitoria()
        {
            batalhaIniciada = true;
            timerMovimento.Stop();
            painelBatalha.Visible = true;
            painelBatalha.BringToFront();

            tituloBatalha.Text = "TODAS AS ARENAS CONCLUÍDAS!";
            textoBatalha.Text = $"Parabéns! Você venceu os três grupos!\nPontuação: {pontuacao} pontos.";
            lblStatusBatalha.Text = "VITÓRIA!";
            lblProgressoBatalha.Text = $"Vidas restantes: {vidasJogador}";

            foreach (Button botao in botoesRespostas)
                botao.Visible = false;
        }


        // =====================================
        // FINALIZAR BATALHA COM DERROTA
        // =====================================

        private void FinalizarBatalhaDerrota()
        {
            batalhaIniciada = true;
            timerMovimento.Stop();
            tituloBatalha.Text = "FIM DE JOGO!";
            textoBatalha.Text = $"Você ficou sem vidas ou não venceu o Boss.\nPontuação: {pontuacao} pontos.";
            lblStatusBatalha.Text = "DERROTA";
            lblProgressoBatalha.Text = "Tente novamente para vencer o desafio.";

            foreach (Button botao in botoesRespostas)
                botao.Visible = false;
        }


        // =====================================
        // DERROTAR BOSSES
        // =====================================

        private void DerrotarBossBlock()
        {
            bossBlockDerrotado = true;

            pictureBoxMapa.Invalidate();
        }

        private void DerrotarBossBonobon()
        {
            bossBonobonDerrotado = true;

            pictureBoxMapa.Invalidate();
        }

        private void DerrotarBossBelo()
        {
            bossBeloDerrotado = true;

            pictureBoxMapa.Invalidate();
        }


        // =====================================
        // LIBERAR MEMÓRIA
        // =====================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerMovimento?.Stop();

            timerMovimento?.Dispose();


            block1?.Dispose();
            block2?.Dispose();
            blockBoss?.Dispose();

            bonobon1?.Dispose();
            bonobon2?.Dispose();
            bonobonBoss?.Dispose();

            belo1?.Dispose();
            belo2?.Dispose();
            beloBoss?.Dispose();

            arenaBlock?.Dispose();
            arenaBonobon?.Dispose();
            arenaBelo?.Dispose();

            barreiraBlock?.Dispose();
            barreiraBonobon?.Dispose();
            barreira7Belo?.Dispose();

            playerSheet?.Dispose();

            base.OnFormClosed(e);
        }
    }
}
