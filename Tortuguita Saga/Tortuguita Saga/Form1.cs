using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;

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

        private Rectangle posBarreiraBlock = new Rectangle(952, 260, 64, 64);
        private Rectangle posBarreiraBonobon = new Rectangle(730, 560, 100, 100);
        private Rectangle posBarreira7Belo = new Rectangle(350, 550, 100, 100);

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
        private PointF posJogador;
        private float velocidadeJogador = 2.2f;

        // 0 = frente, 1 = esquerda, 2 = direita, 3 = costas
        private int linhaAnimacao = 0;
        private int quadroAnimacao = 0;
        private int contadorAnimacao = 0;

        private int[] direcaoParadas =
        {
            2, // Block 1
            2, // Block 2
            3, // Boss Block
            0, // Bon o Bon 1
            0, // Bon o Bon 2
            3, // Boss Bon o Bon
            1, // 7Belo 1
            1, // 7Belo 2
            3,  // Boss 7Belo
            3 //Baú
        };

        private PointF[] caminhoJogador =
        {
            new PointF(390, 315),
            new PointF(470, 315),
            new PointF(550, 300),
            new PointF(610, 270),
            new PointF(650, 220),
            new PointF(720, 220),
            new PointF(820, 220),
            new PointF(1013, 210),
            new PointF(1013, 210),
            new PointF(1013, 210),
            new PointF(990, 335),
            new PointF(990, 335),
            new PointF(990, 335),
            new PointF(990, 457),
            new PointF(990, 457),
            new PointF(954, 577),
            new PointF(954, 577),
            new PointF(877, 577),
            new PointF(800, 631),
            new PointF(800, 631),
            new PointF(800, 631),
            new PointF(698, 631),
            new PointF(698, 631),
            new PointF(526, 631),
            new PointF(526, 631),
            new PointF(526, 631),
            new PointF(328, 622),
            new PointF(173, 612),
            new PointF(173, 612)

        };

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

        // 0 = Block, 1 = Bon o Bon, 2 = 7Belo
        private int grupoAtual = 0;

        // 0 = primeiro monstrinho, 1 = segundo monstrinho, 2 = Boss
        private int etapaInimigo = 0;

        private Random sorteador = new Random();

        private class Pergunta
        {
            public string Enunciado;
            public string[] Alternativas;
            public int RespostaCorreta;
            public string Dica;

            public Pergunta(string enunciado, string[] alternativas, int respostaCorreta, string dica = "")
            {
                Enunciado = enunciado;
                Alternativas = alternativas;
                RespostaCorreta = respostaCorreta;
                Dica = dica;
            }
        }

        private class RegistroRanking
        {
            public string Nickname;
            public int XP;

            public RegistroRanking(string nickname, int xp)
            {
                Nickname = nickname;
                XP = xp;
            }
        }

        // BLOCK - FÁCIL
        private List<Pergunta> bancoPerguntasBlock = new List<Pergunta>
        {
            new Pergunta("Qual linha de chocolates da Arcor ficou conhecida por um divertido 'ritual' na hora de consumir o produto?", new string[] { "7Belo", "Tortuguita", "Bon o Bon", "Triunfo" }, 1,
                "Pense na marca ligada a um personagem animal e a uma brincadeira na hora de comer, não só ao sabor."),
            new Pergunta("De que país vem a Arcor?", new string[] { "Chile", "Argentina", "Itália", "Suíça" }, 1,
                "É o vizinho do Brasil famoso por tango, mate e alfajor."),
            new Pergunta("Qual marca da Arcor sabe contar até 7?", new string[] { "Bon o Bon", "Tortuguita", "Poosh", "7Belo" }, 3,
                "O nome da marca já carrega um número."),
            new Pergunta("Qual marca da Arcor é ideal para estourar bola de chiclete na cara do amigo?", new string[] { "Triunfo", "Amor", "Butter Toffees", "Poosh" }, 3,
                "Pense em chiclete: só uma marca da lista é de goma de mascar"),
            new Pergunta("Qual bicho é o mascote da Tortuguita e nunca chega atrasado, porque nunca teve pressa?", new string[] { "Coelho", "Preguiça", "Tartaruga", "Caracol" }, 2,
                "Animal lento que carrega a casa nas costas. Pense no casco!"),
            new Pergunta("Qual sabor clássico de Poosh faz festa na boca?", new string[] { "Feijoada", "Tutti frutti", "Cebola", "Churrasco" }, 1,
                "O nome do sabor vem do italiano e significa, literalmente, 'todas as frutas'."),
            new Pergunta("Qual personagem já virou ovo de Páscoa com fone de ouvido de brinde?", new string[] { "Block", "Mogul", "7Belo", "Tortuguita" }, 3,
                "É o personagem mais famoso da Arcor no Brasil, o mesmo mascote que aparece nas versões de Páscoa."),
            new Pergunta("Qual marca da Arcor é para quem acha que chocolate bom é 'muito chocolate, muito recheio'?", new string[] { "Poosh", "Block", "Mogul", "7Belo" }, 1,
                "O nome lembra 'bloco' em inglês, e a proposta da marca é ter chocolate de sobra."),
            new Pergunta("Qual bombom da Arcor é um abraço em forma de doce: wafer crocante, recheio cremoso e chocolate por fora?", new string[] { "Bon o Bon", "Poosh", "Mogul", "7Belo" }, 0,
                "O nome brinca com a palavra 'bom', dita duas vezes. Wafer, recheio e chocolate: é o bombom clássico da marca."),
            new Pergunta("Qual é o nome da marca de biscoitos da Arcor?", new string[] { "Tortuguita", "Triunfo", "Poosh", "7Belo" }, 1,
                "É uma marca bastante conhecida no corredor de biscoitos dos supermercados.")
        };

        // BON O BON - MÉDIO
        private List<Pergunta> bancoPerguntasBonobon = new List<Pergunta>
        {
            new Pergunta("Em 1996, um icônico comercial da Tortuguita foi ao ar em todo o Brasil, marcando uma geração. Qual foi o famoso bordão?", new string[] { "Paspalho", "Estrupício", "Abestado", "Estúpida" }, 3,
                "Pense em uma palavra engraçada, de xingamento leve e antigo."),
            new Pergunta("A Tortuguita é parceira de qual projeto de proteção às tartarugas marinhas?", new string[] { "Tartarugas Ninja", "Projeto Casquinha", "Projeto Tamar", "Operação Casco" }, 2,
                "O nome do projeto é a junção de 'tartaruga' com 'marinha'. Ele atua no litoral brasileiro."),
            new Pergunta("Qual doce brasileiro de amendoim ganhou versão de Bon o Bon?", new string[] { "Pão de queijo", "Coxinha", "Paçoca", "Cuscuz" }, 2,
                "É um doce tradicional de festas juninas, que se desmancha na boca."),
            new Pergunta("Qual marca da Arcor fez gominhas em formato de fantasma para o Halloween?", new string[] { "Poosh", "Block", "Tortuguita", "Mogul" }, 3,
                "Gominhas de fantasma lembram jujubas."),
            new Pergunta("Quem fundou a Arcor?", new string[] { "Willy Wonka", "Papai Noel", "Grinch", "Fulvio Pagani" }, 3,
                "Elimine os nomes fictícios."),
            new Pergunta("O Bon o Bon, que era só bombom, estreou no Brasil em qual categoria nova?", new string[] { "Macarrão", "Sopa", "Biscoito", "Feijão" }, 2,
                "Pense em algo seco e crocante vendido em pacote, que combina com o wafer do bombom. Nada de comida de prato."),
            new Pergunta("Em 2026, o sabor 7Belo foi parar em qual produto 'de academia'?", new string[] { "Halteres", "Esteira", "Creatina e pré-treino", "Cinta modeladora" }, 2,
                "Pense naquele pó que o pessoal mistura na garrafinha antes do treino."),
            new Pergunta("Além do chocolate ao leite, qual versão de chocolate a Tortuguita também tem?", new string[] { "Branco", "Verde", "Invisível", "De feijão" }, 0,
                "Pense na versão mais clara do chocolate."),
            new Pergunta("Qual sabor de 7Belo existe de verdade?", new string[] { "Framboesa", "Brócolis", "Sardinha", "Cebola" }, 0,
                "É um sabor de fruta vermelha, parecido com morango, comum em doces. Elimine os sabores salgados."),
            new Pergunta("A 7Belo é uma bala de que tipo?", new string[] { "Mastigável", "Líquida", "Feita de ferro", "Que vira fumaça" }, 0,
                "Pense na textura: uma bala que você mastiga. Líquida, de ferro e de fumaça não fazem sentido para bala.")
        };

        // 7BELO - DIFÍCIL
        private List<Pergunta> bancoPerguntasBelo = new List<Pergunta>
        {
            new Pergunta("Em que ano a Arcor iniciou suas atividades no Brasil?", new string[] { "1971", "1981", "1984", "1993" }, 1,
                "Foi nos anos 80, bem no começo da década. Entre as opções, duas são dessa época: pense na mais próxima do início."),
            new Pergunta("A Arcor está presente em cerca de quantos países?", new string[] { "Só 3", "12", "Cerca de 120", "Só 1" }, 2,
                "Ela é multinacional de grande porte. Elimine os extremos."),
            new Pergunta("Qual destas marcas NÃO pertence à Arcor?", new string[] { "Bon o Bon", "Poosh", "7Belo", "Nutella" }, 3,
                "Uma das marcas é de uma multinacional italiana famosa por um creme de avelã."),
            new Pergunta("Qual dessas marcas a Arcor comprou da Nestlé?", new string[] { "Kit Kat", "Poosh", "Bis", "Sonho de Valsa" }, 1,
                "Entre as opções, três são chocolates muito conhecidos. A Arcor é forte em guloseimas, então pense em goma de mascar."),
            new Pergunta("Em qual cidade paulista fica a fábrica de chocolates da Arcor?", new string[] { "Gramado", "Bragança Paulista", "Fortaleza", "Manaus" }, 1,
                "Só uma das opções fica em São Paulo. As outras ficam no Sul, no Nordeste e no Norte do país."),
            new Pergunta("Em que ano a Arcor foi fundada?", new string[] { "1851", "2021", "2001", "1951" }, 3,
                "Foi em meados do século XX, depois da Segunda Guerra Mundial."),
            new Pergunta("Em qual cidade nasceu a Arcor?", new string[] { "Arroyito", "Buenos Aires", "Rosário", "Mendoza" }, 0,
                "Não é a capital nem uma grande cidade: é um município pequeno da província de Córdoba, na Argentina."),
            new Pergunta("A Arcor estreou em qual evento 'gamer' gigante do Brasil?", new string[] { "Rock in Rio", "Brasil Game Show (BGS)", "Festa do Peão", "Feira do Livro" }, 1,
                "Pense em um evento de games."),
            new Pergunta("Qual é o nome da linha de Mogul que chegou ao Brasil?", new string[] { "Mogul 180", "Mogul 360", "Mogul 90", "Mogul 1000" }, 1,
                "O número no nome lembra um giro completo, em graus."),
            new Pergunta("As gominhas Mogul 360 chamam atenção por serem...?", new string[] { "Quadradas e invisíveis", "Gigantes como pneus", "Capazes de cantar quando mordidas", "Translúcidas e em 3D" }, 3,
                "A linha '360' sugere uma gominha que dá para ver por todos os lados.")
        };

        private List<Pergunta> perguntasSelecionadas = new List<Pergunta>();

        // Mantém as perguntas restantes do grupo atual para não repetir
        // perguntas entre os inimigos do mesmo nível.
        private List<Pergunta> perguntasDisponiveisGrupo;

        // =====================================
        // MENU, NICKNAME E RANKING
        // =====================================

        private Panel painelMenu;
        private Panel painelNickname;
        private TextBox txtNickname;
        private string nicknameJogador = "";
        private string caminhoRanking;
        private bool rankingSalvo = false;
        private Panel painelFaixa;
        private ComboBox cmbFaixa;
        private string faixaEtaria = "";

        // =====================================
        // PAINEL DE BATALHA
        // =====================================

        private Panel painelBatalha;
        private Label tituloBatalha;
        private Label textoBatalha;
        private Label lblStatusBatalha;
        private Label lblProgressoBatalha;

        private Button[] botoesRespostas = new Button[4];
        private Button btnDica;
        private Button btnVoltarMenu;
        private AudioFileReader leitorMusica;
        private WaveOutEvent saidaMusica;
        private bool musicaTocando = false;
        private string pastaSons;
        private AudioFileReader leitorEfeito;
        private WaveOutEvent saidaEfeito;
        private Image bauFinal;
        private HashSet<Pergunta> perguntasComDica = new HashSet<Pergunta>();
        private System.Diagnostics.Stopwatch cronometro = new System.Diagnostics.Stopwatch();
        private int[] questoesPorNivel = new int[3];
        private int[] acertosPorNivel = new int[3];

        // =====================================
        // CONSTRUTOR
        // =====================================

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            pictureBoxMapa.Dock = DockStyle.Fill;
            pictureBoxMapa.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Text = "Tortuguita Saga";
            /*
            pictureBoxMapa.MouseMove += (sender, e) =>
            {
                this.Text = $"Tortuguita Saga - X: {e.X} | Y: {e.Y}";
            };
            */

            // =====================================
            // CARREGAR INIMIGOS
            // =====================================

            string pasta = Path.Combine(Application.StartupPath, "Assets", "Enemys");

            string pastaBlock = Path.Combine(pasta, "Block");
            block1 = Image.FromFile(Path.Combine(pastaBlock, "block1.png"));
            block2 = Image.FromFile(Path.Combine(pastaBlock, "block2.png"));
            blockBoss = Image.FromFile(Path.Combine(pastaBlock, "blockBoss.png"));

            string pastaBonobon = Path.Combine(pasta, "Bonobon");
            bonobon1 = Image.FromFile(Path.Combine(pastaBonobon, "bonobon1.png"));
            bonobon2 = Image.FromFile(Path.Combine(pastaBonobon, "bonobon2.png"));
            bonobonBoss = Image.FromFile(Path.Combine(pastaBonobon, "bonobonBoss.png"));

            string pastaBelo = Path.Combine(pasta, "7Belo");
            belo1 = Image.FromFile(Path.Combine(pastaBelo, "7belo1.png"));
            belo2 = Image.FromFile(Path.Combine(pastaBelo, "7belo2.png"));
            beloBoss = Image.FromFile(Path.Combine(pastaBelo, "7beloBoss.png"));

            // =====================================
            // CARREGAR BAÚ
            // =====================================
            bauFinal = Image.FromFile(
                Path.Combine(Application.StartupPath, "Assets", "Map", "bau_aberto.png")
            );

            // =====================================
            // CARREGAR ARENAS
            // =====================================

            string pastaArenas = Path.Combine(Application.StartupPath, "Assets", "Map", "Arenas");
            arenaBlock = Image.FromFile(Path.Combine(pastaArenas, "blockAren.png"));
            arenaBonobon = Image.FromFile(Path.Combine(pastaArenas, "bonobonAren.png"));
            arenaBelo = Image.FromFile(Path.Combine(pastaArenas, "7beloAren.png"));

            // =====================================
            // CARREGAR BARREIRAS
            // =====================================

            string pastaBarreiras = Path.Combine(Application.StartupPath, "Assets", "Map", "Barriers");
            barreiraBlock = Image.FromFile(Path.Combine(pastaBarreiras, "blockBarreira.png"));
            barreiraBonobon = Image.FromFile(Path.Combine(pastaBarreiras, "bonobonBarreira.png"));
            barreira7Belo = Image.FromFile(Path.Combine(pastaBarreiras, "7BeloBarreira.png"));

            // =====================================
            // CARREGAR PERSONAGEM
            // =====================================

            string pastaPlayer = Path.Combine(Application.StartupPath, "Assets", "Player");
            playerSheet = Image.FromFile(Path.Combine(pastaPlayer, "playerTartur.png"));

            posJogador = caminhoJogador[0];
            pastaSons = Path.Combine(Application.StartupPath, "Sounds");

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

            // O timer só será iniciado depois de informar o nickname.
            caminhoRanking = Path.Combine(Application.StartupPath, "ranking.txt");

            pictureBoxMapa.Visible = false;

            CriarMenuInicial();
            CriarPainelNickname();
            CriarPainelFaixaEtaria();
        }

        // =====================================
        // MENU INICIAL
        // =====================================

        private void CriarMenuInicial()
        {
            painelMenu = new Panel();
            painelMenu.Dock = DockStyle.Fill;
            painelMenu.BackColor = Color.FromArgb(25, 25, 45);

            Label titulo = new Label();
            titulo.Text = "TORTUGUITA SAGA";
            titulo.ForeColor = Color.Gold;
            titulo.Font = new Font("Arial", 30, FontStyle.Bold);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Size = new Size(600, 70);
            titulo.Location = new Point(300, 180);

            Button btnStart = new Button();
            btnStart.ForeColor = Color.White;
            btnStart.Text = "START";
            btnStart.Font = new Font("Arial", 16, FontStyle.Bold);
            btnStart.Size = new Size(220, 55);
            btnStart.Location = new Point(490, 300);
            btnStart.Click += (sender, e) =>
            {
                IniciarMusica();
                painelMenu.Visible = false;
                painelNickname.Visible = true;
                painelNickname.BringToFront();
                txtNickname.Focus();
            };

            Button btnRanking = new Button();
            btnRanking.ForeColor = Color.White;
            btnRanking.Text = "RANKING";
            btnRanking.Font = new Font("Arial", 13, FontStyle.Bold);
            btnRanking.Size = new Size(220, 45);
            btnRanking.Location = new Point(490, 375);
            btnRanking.Click += (sender, e) => MostrarRanking();

            painelMenu.Controls.Add(titulo);
            painelMenu.Controls.Add(btnStart);
            painelMenu.Controls.Add(btnRanking);

            this.Controls.Add(painelMenu);
            painelMenu.BringToFront();
        }

        // =====================================
        // TELA DE NICKNAME
        // =====================================

        private void CriarPainelNickname()
        {
            painelNickname = new Panel();
            painelNickname.Dock = DockStyle.Fill;
            painelNickname.BackColor = Color.FromArgb(25, 25, 45);
            painelNickname.Visible = false;

            Label titulo = new Label();
            titulo.Text = "DIGITE SEU NICKNAME";
            titulo.ForeColor = Color.Gold;
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Size = new Size(600, 60);
            titulo.Location = new Point(300, 230);

            txtNickname = new TextBox();
            txtNickname.Font = new Font("Arial", 16);
            txtNickname.TextAlign = HorizontalAlignment.Center;
            txtNickname.MaxLength = 20;
            txtNickname.Size = new Size(300, 35);
            txtNickname.Location = new Point(450, 310);

            Button btnIniciar = new Button();
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Text = "CONTINUAR";
            btnIniciar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnIniciar.Size = new Size(240, 50);
            btnIniciar.Location = new Point(480, 380);
            btnIniciar.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNickname.Text))
                {
                    MessageBox.Show("Digite um nickname para continuar.",
                        "Nickname necessário", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNickname.Focus();
                    return;
                }

                nicknameJogador = txtNickname.Text.Trim().Replace("|", "/");
                rankingSalvo = false;

                painelNickname.Visible = false;
                painelFaixa.Visible = true;
                painelFaixa.BringToFront();

                //pictureBoxMapa.BringToFront();

                //timerMovimento.Start();
                //pictureBoxMapa.Invalidate();
            };

            painelNickname.Controls.Add(titulo);
            painelNickname.Controls.Add(txtNickname);
            painelNickname.Controls.Add(btnIniciar);

            this.Controls.Add(painelNickname);
            painelNickname.BringToFront();
        }

        // =====================================
        // SISTEMA DE RANKING
        // =====================================

        private List<RegistroRanking> CarregarRanking()
        {
            List<RegistroRanking> registros = new List<RegistroRanking>();

            if (!File.Exists(caminhoRanking))
                return registros;

            string[] linhas = File.ReadAllLines(caminhoRanking);

            foreach (string linha in linhas)
            {
                string[] partes = linha.Split('|');

                if (partes.Length == 2)
                {
                    int xp;
                    if (int.TryParse(partes[1], out xp))
                        registros.Add(new RegistroRanking(partes[0], xp));
                }
            }

            return registros;
        }
        private void CriarPainelFaixaEtaria()
        {
            painelFaixa = new Panel();
            painelFaixa.Dock = DockStyle.Fill;
            painelFaixa.BackColor = Color.FromArgb(25, 25, 45);
            painelFaixa.Visible = false;

            Label titulo = new Label();
            titulo.Text = "ESCOLHA SUA FAIXA ETÁRIA";
            titulo.ForeColor = Color.Gold;
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Size = new Size(700, 60);
            titulo.Location = new Point(250, 230);

            cmbFaixa = new ComboBox();
            cmbFaixa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFaixa.Font = new Font("Arial", 14);
            cmbFaixa.Size = new Size(300, 35);
            cmbFaixa.Location = new Point(450, 310);
            cmbFaixa.Items.AddRange(new string[] {
        "Até 12 anos", "13 a 17 anos", "18 a 24 anos",
        "25 a 39 anos", "40 anos ou mais", "Prefiro não informar" });

            Button btnContinuar = new Button();
            btnContinuar.ForeColor = Color.White;
            btnContinuar.Text = "INICIAR AVENTURA";
            btnContinuar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnContinuar.Size = new Size(240, 50);
            btnContinuar.Location = new Point(480, 380);
            btnContinuar.Click += (sender, e) =>
            {
                if (cmbFaixa.SelectedIndex < 0)
                {
                    MessageBox.Show("Escolha uma faixa etária para continuar.",
                        "Faixa etária necessária", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                faixaEtaria = cmbFaixa.SelectedItem.ToString();

                painelFaixa.Visible = false;
                pictureBoxMapa.Visible = true;
                pictureBoxMapa.BringToFront();

                cronometro.Restart();
                timerMovimento.Start();
                pictureBoxMapa.Invalidate();
            };

            painelFaixa.Controls.Add(titulo);
            painelFaixa.Controls.Add(cmbFaixa);
            painelFaixa.Controls.Add(btnContinuar);

            this.Controls.Add(painelFaixa);
            painelFaixa.BringToFront();
        }

        private void MostrarRanking()
        {
            List<RegistroRanking> registros = CarregarRanking();

            if (registros.Count == 0)
            {
                MessageBox.Show("Ainda não há pontuações registradas.",
                    "Ranking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            registros.Sort((a, b) => b.XP.CompareTo(a.XP));

            string texto = "RANKING - MELHORES PONTUAÇÕES\n\n";
            int limite = Math.Min(10, registros.Count);

            for (int i = 0; i < limite; i++)
                texto += $"{i + 1}. {registros[i].Nickname} - {registros[i].XP} XP\n";

            MessageBox.Show(texto, "Ranking",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SalvarRanking()
        {
            if (rankingSalvo || string.IsNullOrWhiteSpace(nicknameJogador))
                return;

            try
            {
                List<RegistroRanking> registros = CarregarRanking();
                RegistroRanking registroExistente = null;

                foreach (RegistroRanking registro in registros)
                {
                    if (string.Equals(registro.Nickname, nicknameJogador,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        registroExistente = registro;
                        break;
                    }
                }

                if (registroExistente == null)
                {
                    registros.Add(new RegistroRanking(nicknameJogador, pontuacao));
                }
                else if (pontuacao > registroExistente.XP)
                {
                    registroExistente.XP = pontuacao;
                    registroExistente.Nickname = nicknameJogador;
                }

                List<string> linhas = new List<string>();

                foreach (RegistroRanking registro in registros)
                    linhas.Add(registro.Nickname + "|" + registro.XP);

                File.WriteAllLines(caminhoRanking, linhas);
                rankingSalvo = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível salvar o ranking.\n" + ex.Message,
                    "Erro ao salvar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =====================================
        // DESENHAR ELEMENTOS SOBRE O MAPA
        // =====================================

        private void DesenharInimigos(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // ARENAS
            g.DrawImage(arenaBlock, posArenaBlock.X, posArenaBlock.Y, 160, 160);
            g.DrawImage(arenaBonobon, posArenaBonobon.X, posArenaBonobon.Y, 160, 160);
            g.DrawImage(arenaBelo, posArenaBelo.X, posArenaBelo.Y, 160, 160);

            //BAÚ
            e.Graphics.DrawImage(bauFinal, 141, 529, 64, 64);

            // BARREIRAS
            if (!bossBlockDerrotado)
                g.DrawImage(barreiraBlock, posBarreiraBlock);

            if (!bossBonobonDerrotado)
                g.DrawImage(barreiraBonobon, posBarreiraBonobon);

            if (!bossBeloDerrotado)
                g.DrawImage(barreira7Belo, posBarreira7Belo);

            // BLOCK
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
                Rectangle origem = new Rectangle(
                    quadroAnimacao * 384,
                    linhaAnimacao * 256,
                    384,
                    256
                );

                Rectangle destino = new Rectangle(
                    (int)posJogador.X - 48,
                    (int)posJogador.Y - 64,
                    96,
                    64
                );

                g.DrawImage(playerSheet, destino, origem, GraphicsUnit.Pixel);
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
                linhaAnimacao = 3; // Olha para cima
                quadroAnimacao = 0;

                pictureBoxMapa.Invalidate();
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
                    linhaAnimacao = direcaoParadas[paradaAtual];
                    quadroAnimacao = 0;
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
                    linhaAnimacao = 2;
                else
                    linhaAnimacao = 1;
            }
            else
            {
                if (dy > 0)
                    linhaAnimacao = 0;
                else
                    linhaAnimacao = 3;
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

            tituloBatalha = new Label();
            tituloBatalha.Text = "BATALHA - BLOCK";
            tituloBatalha.ForeColor = Color.Gold;
            tituloBatalha.Font = new Font("Arial", 18, FontStyle.Bold);
            tituloBatalha.TextAlign = ContentAlignment.MiddleCenter;
            tituloBatalha.Location = new Point(10, 10);
            tituloBatalha.Size = new Size(500, 40);

            lblStatusBatalha = new Label();
            lblStatusBatalha.ForeColor = Color.White;
            lblStatusBatalha.Font = new Font("Arial", 11, FontStyle.Bold);
            lblStatusBatalha.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBatalha.Location = new Point(10, 50);
            lblStatusBatalha.Size = new Size(500, 30);

            textoBatalha = new Label();
            textoBatalha.ForeColor = Color.White;
            textoBatalha.Font = new Font("Arial", 12, FontStyle.Bold);
            textoBatalha.TextAlign = ContentAlignment.MiddleCenter;
            textoBatalha.Location = new Point(20, 90);
            textoBatalha.Size = new Size(480, 55);

            for (int i = 0; i < 4; i++)
            {
                botoesRespostas[i] = new Button();
                botoesRespostas[i].Size = new Size(225, 45);
                botoesRespostas[i].Location = new Point(
                    i % 2 == 0 ? 20 : 275,
                    i < 2 ? 165 : 220
                );
                botoesRespostas[i].Font = new Font("Arial", 10, FontStyle.Bold);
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

            lblProgressoBatalha = new Label();
            lblProgressoBatalha.ForeColor = Color.LightGray;
            lblProgressoBatalha.Font = new Font("Arial", 10);
            lblProgressoBatalha.TextAlign = ContentAlignment.MiddleCenter;
            lblProgressoBatalha.Location = new Point(10, 285);
            lblProgressoBatalha.Size = new Size(500, 35);

            btnDica = new Button();
            btnDica.Text = "💡 Dica";
            btnDica.Size = new Size(100, 30);
            btnDica.Location = new Point(210, 320);
            btnDica.BackColor = Color.Gold;
            btnDica.ForeColor = Color.Black;
            btnDica.FlatStyle = FlatStyle.Flat;
            btnDica.Click += (sender, e) =>
            {
                Pergunta p = perguntasSelecionadas[perguntaAtual];

                if (perguntasComDica.Add(p))

                {
                    pontuacao = Math.Max(0, pontuacao - 5);
                    lblStatusBatalha.Text = $"Vidas: {vidasJogador}     |     Pontuação: {pontuacao}";
                }
                MessageBox.Show(p.Dica + "\n\n(Dica usada: -5 pontos)", "Dica",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            painelBatalha.Controls.Add(btnDica);

            btnVoltarMenu = new Button();
            btnVoltarMenu.Text = "VOLTAR AO MENU";
            btnVoltarMenu.Font = new Font("Arial", 11, FontStyle.Bold);
            btnVoltarMenu.Size = new Size(200, 45);
            btnVoltarMenu.Location = new Point(160, 220);
            btnVoltarMenu.BackColor = Color.FromArgb(65, 65, 90);
            btnVoltarMenu.ForeColor = Color.White;
            btnVoltarMenu.FlatStyle = FlatStyle.Flat;
            btnVoltarMenu.Visible = false;
            btnVoltarMenu.Click += (sender, e) => VoltarAoMenu();
            painelBatalha.Controls.Add(btnVoltarMenu);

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
            if (etapaInimigo == 0) return "INIMIGO 1";
            if (etapaInimigo == 1) return "INIMIGO 2";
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

            quadroAnimacao = 0;
            perguntaAtual = 0;
            acertosBatalha = 0;
            perguntasSelecionadas.Clear();

            // Inicializa o conjunto apenas uma vez por grupo.
            if (perguntasDisponiveisGrupo == null)
                perguntasDisponiveisGrupo = new List<Pergunta>(ObterBancoAtual());

            int quantidadePerguntas = etapaInimigo == 2 ? 3 : 1;

            // Perguntas usadas são removidas do conjunto do nível atual.
            for (int i = 0;
                 i < quantidadePerguntas && perguntasDisponiveisGrupo.Count > 0;
                 i++)
            {
                int indiceSorteado = sorteador.Next(perguntasDisponiveisGrupo.Count);
                perguntasSelecionadas.Add(perguntasDisponiveisGrupo[indiceSorteado]);
                perguntasDisponiveisGrupo.RemoveAt(indiceSorteado);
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

            lblProgressoBatalha.Text = etapaInimigo == 2
            ? $"Pergunta {perguntaAtual + 1} de {perguntasSelecionadas.Count}     |     Acertos: {acertosBatalha}"
            : "Acerte a pergunta para derrotar o monstrinho!";

            for (int i = 0; i < 4; i++)
            {
                botoesRespostas[i].Text = pergunta.Alternativas[i];
                botoesRespostas[i].Enabled = true;
                botoesRespostas[i].Visible = true;
            }

            btnDica.Visible = true;
            btnDica.Enabled = !string.IsNullOrEmpty(pergunta.Dica);
            btnVoltarMenu.Visible = false;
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
            questoesPorNivel[grupoAtual]++;

            if (respostaEscolhida == pergunta.RespostaCorreta)
            {
                acertosBatalha++;
                acertosPorNivel[grupoAtual]++;
                TocarEfeito("som_acerto.wav");
                pontuacao += pontosPorAcerto;
            }
            else
            {
                vidasJogador--;
                TocarEfeito("som_erro.wav");
                MessageBox.Show(
                    "Resposta incorreta! Você perdeu uma vida.\nResposta certa: "
                    + pergunta.Alternativas[pergunta.RespostaCorreta],
                    "Ops!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (vidasJogador <= 0)
            {
                FinalizarBatalhaDerrota();
                return;
            }

            if (etapaInimigo == 2)
            {
                perguntaAtual++;
            }
            else if (respostaEscolhida == pergunta.RespostaCorreta)
            {
                perguntaAtual++;   // acertou: acaba as perguntas e avalia
            }

            MostrarPerguntaAtual();

        }

        // =====================================
        // AVALIAR RESULTADO DO BOSS
        // =====================================

        private void AvaliarResultadoBoss()
        {
            int minimo = etapaInimigo == 2 ? 2 : 1;   // monstrinho: 1 de 1 | boss: 2 de 3

            if (acertosBatalha >= minimo)
            {
                MessageBox.Show(
                    "Você acertou " + acertosBatalha + " de " + perguntasSelecionadas.Count + " perguntas!",
                    "Inimigo derrotado!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                // O próximo grupo começa com seu próprio banco completo.
                if (grupoAtual < 3)
                {
                    perguntasDisponiveisGrupo = new List<Pergunta>(ObterBancoAtual());

                }
            }

            pictureBoxMapa.Invalidate();

            painelBatalha.Visible = false;
            batalhaIniciada = false;

            // Retoma a caminhada, inclusive depois do último boss.
            timerMovimento.Start();
        }

        // =====================================
        // FINALIZAR JOGO COM VITÓRIA
        // =====================================

        private void FinalizarJogoVitoria()

        {
            SalvarRanking();
            cronometro.Stop();
            PararMusica();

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

            btnDica.Visible = false;
            btnVoltarMenu.Visible = true;
            MostrarRelatorio();
        }

        // =====================================
        // FINALIZAR BATALHA COM DERROTA
        // =====================================

        private void FinalizarBatalhaDerrota()
        {
            SalvarRanking();

            cronometro.Stop();

            batalhaIniciada = true;
            timerMovimento.Stop();

            painelBatalha.Visible = true;
            painelBatalha.BringToFront();

            tituloBatalha.Text = "FIM DE JOGO!";
            textoBatalha.Text = $"Você ficou sem vidas ou não venceu o Boss.\nPontuação: {pontuacao} pontos.";
            lblStatusBatalha.Text = "DERROTA";
            lblProgressoBatalha.Text = "Tente novamente para vencer o desafio.";

            foreach (Button botao in botoesRespostas)
                botao.Visible = false;

            btnDica.Visible = false;
            btnVoltarMenu.Visible = true;
        }
        private string Classificar(double p)
        {
            if (p >= 90) return "Mestre das Marcas";
            if (p >= 70) return "Conhecedor de Marcas";
            if (p >= 50) return "Aprendiz";
            return "Iniciante";
        }

        private void MostrarRelatorio()
        {
            string[] nomes = { "Fácil", "Médio", "Difícil" };
            int[] pesos = { 10, 20, 30 };
            int totalQ = 0, totalA = 0, maximo = 0;
            string porNivel = "";

            for (int n = 0; n < 3; n++)
            {
                totalQ += questoesPorNivel[n];
                totalA += acertosPorNivel[n];
                maximo += questoesPorNivel[n] * pesos[n];

                double p = questoesPorNivel[n] == 0
                    ? 0
                    : acertosPorNivel[n] * 100.0 / questoesPorNivel[n];

                porNivel += $"{nomes[n]}: {acertosPorNivel[n]}/{questoesPorNivel[n]} ({p:F1}%)\n";
            }

            double geral = totalQ == 0 ? 0 : totalA * 100.0 / totalQ;
            int dicas = perguntasComDica.Count;
            int tempo = (int)cronometro.Elapsed.TotalSeconds;
            double media = totalQ == 0 ? 0 : (double)tempo / totalQ;
            string ritmo = media <= 10 ? "Rápido" : media <= 20 ? "Normal" : "Pausado";
            double pctPontos = maximo == 0 ? 0 : pontuacao * 100.0 / maximo;

            string texto =
                "Jogador: " + nicknameJogador + "\n" +
                "Faixa etária: " + faixaEtaria + "\n\n" +
                "Desempenho por nível:\n" + porNivel + "\n" +
                $"Total: {totalA} acertos e {totalQ - totalA} erros ({geral:F1}%)\n" +
                $"Pontuação: {pontuacao} de {maximo} ({pctPontos:F1}%)\n" +
                $"Dicas usadas: {dicas} (-{dicas * 5} pontos)\n" +
                $"Tempo: {tempo / 60} min {tempo % 60} s | Média: {media:F1} s por questão\n" +
                "Ritmo: " + ritmo + "\n\n" +
                "Classificação: " + Classificar(geral);

            MessageBox.Show(texto, "Resumo da partida",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================
        // VOLTAR AO MENU INICIAL
        // =====================================

        private void VoltarAoMenu()
        {
            PararMusica();
            timerMovimento.Stop();

            block1Derrotado = block2Derrotado = blockBossDerrotado = false;
            bonobon1Derrotado = bonobon2Derrotado = bonobonBossDerrotado = false;
            belo1Derrotado = belo2Derrotado = beloBossDerrotado = false;
            bossBlockDerrotado = bossBonobonDerrotado = bossBeloDerrotado = false;

            vidasJogador = 3;
            pontuacao = 0;
            perguntaAtual = 0;
            acertosBatalha = 0;
            grupoAtual = 0;
            etapaInimigo = 0;
            paradaAtual = 0;
            indiceDestino = 1;
            batalhaIniciada = false;
            rankingSalvo = false;
            perguntasDisponiveisGrupo = null;
            perguntasComDica.Clear();
            questoesPorNivel = new int[3];
            acertosPorNivel = new int[3];
            cronometro.Reset();
            perguntasSelecionadas.Clear();

            posJogador = caminhoJogador[0];
            linhaAnimacao = 0;
            quadroAnimacao = 0;
            contadorAnimacao = 0;

            btnVoltarMenu.Visible = false;
            painelBatalha.Visible = false;
            pictureBoxMapa.Visible = false;
            txtNickname.Clear();
            cmbFaixa.SelectedIndex = -1;
            painelFaixa.Visible = false;

            painelMenu.Visible = true;
            painelMenu.BringToFront();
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
        // SISTEMA DE ÁUDIO (NAudio)
        // =====================================

        private void IniciarMusica()
        {
            PararMusica();

            leitorMusica = new AudioFileReader(
                Path.Combine(pastaSons, "musica_jogo.wav"));
            leitorMusica.Volume = 0.25f;

            saidaMusica = new WaveOutEvent();
            saidaMusica.Init(leitorMusica);

            // Quando a música chegar ao fim, volta ao início sem interromper o jogo.
            saidaMusica.PlaybackStopped += (sender, e) =>
            {
                if (musicaTocando && leitorMusica != null && saidaMusica != null)
                {
                    leitorMusica.Position = 0;
                    saidaMusica.Play();
                }
            };

            musicaTocando = true;
            saidaMusica.Play();
        }

        private void PararMusica()
        {
            musicaTocando = false;

            if (saidaMusica != null)
            {
                saidaMusica.Stop();
                saidaMusica.Dispose();
                saidaMusica = null;
            }

            if (leitorMusica != null)
            {
                leitorMusica.Dispose();
                leitorMusica = null;
            }
        }

        private void TocarEfeito(string nomeArquivo)
        {
            // Libera o efeito anterior, caso ainda esteja tocando.
            if (saidaEfeito != null)
            {
                saidaEfeito.Stop();
                saidaEfeito.Dispose();
                saidaEfeito = null;
            }

            if (leitorEfeito != null)
            {
                leitorEfeito.Dispose();
                leitorEfeito = null;
            }

            leitorEfeito = new AudioFileReader(Path.Combine(pastaSons, nomeArquivo));
            leitorEfeito.Volume = 0.40f;

            saidaEfeito = new WaveOutEvent();
            saidaEfeito.Init(leitorEfeito);
            saidaEfeito.Play();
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

            PararMusica();

            saidaEfeito?.Stop();
            saidaEfeito?.Dispose();
            saidaEfeito = null;

            leitorEfeito?.Dispose();
            leitorEfeito = null;

            base.OnFormClosed(e);
        }
    }
}
