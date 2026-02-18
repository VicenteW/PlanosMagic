using System.Drawing;
using System.Drawing.Imaging.Effects;
using System.IO;
using System.Media;


namespace PlanosMagic;

public partial class Form1 : Form
{
    private PictureBox? pictureBox; //Para mostrar las imagenes, el picture box
    private Button? btnSeleccionarCarpeta;
    private Button? btnMostrarAleatorio;
    private Label? lblEstado;
    private Label? lblContador;
    //private ComboBox? cmbTipoImagen;
    private Panel? panelBotones;
    private Panel? panelImagen;
    private Panel? panelContadores;
    private StatusStrip? barraEstado;
    private ToolStripStatusLabel? lblInfoArchivo;
    //Contadores
    private Label? lblplayer1;
    private Label? lblplayer2;
    private Label? lblplayer3;
    private Label? lblplayer4;
    private Button? btnplayer1up;
    private Button? btnplayer1down;
    private Button? btnplayer2up;
    private Button? btnplayer2down;
    private Button? btnplayer3up;
    private Button? btnplayer3down;
    private Button? btnplayer4up;
    private Button? btnplayer4down;
    private int life1 = 40;
    private int life2 = 40;
    private int life3 = 40;
    private int life4 = 40;
    

    //Variables de trabajo
    private string carpeta = "";
    private string[] archivosImagen = Array.Empty<string>();
    private Random random = new Random();

    public Form1()
    {
        InitializeComponent();
        ConfigurarFormulario();
        CrearControles();
        CrearContadores();
        ConfigurarEventos();
        /*InitializeComponent();
        this.Text = "Portal Interplanar";
        this.Size = new System.Drawing.Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        //Descripcion del boton
        Button btnViajar = new Button();
        btnViajar.Text = "Cambio de Plano";
        btnViajar.Location = new System.Drawing.Point(50, 50);
        btnViajar.Size = new System.Drawing.Size(150, 50);
        //Evento del boton
        btnViajar.Click += (sender, e) =>
        {
          MessageBox.Show("SI FUNCIONA");  
        };
        // Agregar el boton al formulario
        this.Controls.Add(btnViajar);*/

    }

    private void ConfigurarFormulario()
    {
        this.Text = "Portal Interplanar"; 
        this.Size = new Size(1300, 700);
        this.MinimumSize = new Size(100, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.LightGray;
    }

    private void CrearControles()
    {
        /*lblEstado = new Label();
        lblEstado.Text = "Select your folder";
        lblEstado.Location = new Point(20, 20);
        lblEstado.Size = new Size(400, 30);
        lblEstado.Font = new Font("Arial", 12, FontStyle.Bold);

        this.Controls.Add(lblEstado);*/

        panelBotones = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(this.ClientSize.Width, 80),
            BackColor = Color.FromArgb(45, 45, 48), //Dark Theme
            Dock = DockStyle.Top,
            Padding = new Padding(10)
        };

        //Botton de carpeta
        btnSeleccionarCarpeta = new Button
        {
            Text = "Seleccionar Carpeta",
            Location = new Point(20, 20),
            Size = new Size(180, 40),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 123, 255),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = {BorderSize = 0}
        };

        //Boton aleatorio
        btnMostrarAleatorio = new Button
        {
            Text = "Planeswalk",
            Location = new Point(220, 20),
            Size = new Size(180, 40),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 123, 255),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = {BorderSize = 0}
        };

          /* 4. COMBOBOX "Tipo de imagen"
            cmbTipoImagen = new ComboBox
            {
                Location = new Point(420, 20),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoImagen.Items.AddRange(new object[] { 
                "Todas las imágenes", 
                "Solo .jpg", 
                "Solo .png" 
            });
            cmbTipoImagen.SelectedIndex = 0;*/

        //Label Contador
        lblContador = new Label
        {
            Text = "Sin carpeta seleccionada",
            Location = new Point(440, 28),
            Size = new Size(250, 30),
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        };

        //Panel de la imagen
        panelImagen = new Panel
        {
          Location = new Point(20, 100),
          Size = new Size(800, this. ClientSize.Height - 180),
          BackColor = Color.FromArgb(50, 50, 55),
          BorderStyle = BorderStyle.FixedSingle,
          AutoScroll = true,
          Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        //Panel para contadores
        panelContadores = new Panel
        {
            Location = new Point(840, 100),
            Size = new Size(400, this.ClientSize.Height - 180),
            BackColor = Color.FromArgb(30, 30, 45),
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right | AnchorStyles.Left
        };

        //Picture box
        pictureBox = new PictureBox
        {
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(50, 50, 55)
        };

        lblEstado = new Label
        {
            Text = "Selecciona una carpeta con imágenes de planos",
            Location = new Point(20,20),
            Size = new Size(400, 30),
            Font = new Font("Segoe UI", 10, FontStyle.Italic),
            ForeColor = Color.White,
            BackColor = Color.Transparent
        };

        //
        //Barra de estado inferior
        barraEstado = new StatusStrip();
        lblInfoArchivo = new ToolStripStatusLabel("Listos para comenzar");
        barraEstado.Items.Add(lblInfoArchivo);

        //Agregamos los controles previamente creados
        panelBotones.Controls.Add(btnSeleccionarCarpeta);
        panelBotones.Controls.Add(btnMostrarAleatorio);
        //panelBotones.Controls.Add(cmbTipoImagen);
        panelBotones.Controls.Add(lblContador);

        //Agregar el picture box a la imagen
        panelImagen.Controls.Add(pictureBox);
        panelImagen.Controls.Add(lblEstado);
       
        //Agregamos los paneles
        this.Controls.Add(panelBotones);
        this.Controls.Add(panelImagen);
        this.Controls.Add(barraEstado);
        this.Controls.Add(panelContadores);

    }

    private void CrearContadores()
    {
        if(panelContadores == null) return;

        int anchoPanel = panelContadores.Width;
        int altoPanel = panelContadores.Height;

        // Dimensiones calculadas
    int anchoControl = 70;        // Ancho de cada control (label/botón)
    int altoLabel = 45;           // Alto del label de vida
    int altoBoton = 30;           // Alto de cada botón
    int espacioHorizontal = 15;    // Espacio entre grupos
    int separacionVertical = 5;    // Espacio entre botón y label
    
    // Calcular ancho total de un grupo (label + botones superpuestos)
    int anchoGrupo = anchoControl;
    
    // Calcular cuántos grupos caben y el espacio total
    int totalGrupos = 4;
    int anchoTotalGrupos = (anchoGrupo * totalGrupos) + (espacioHorizontal * (totalGrupos - 1));
    int inicioX = (anchoPanel - anchoTotalGrupos) / 2;  // Centrar horizontalmente
    
    // ALTURAS:
    // Botón superior: margenSuperior
    // Label: margenSuperior + altoBoton + separacionVertical
int altoTotalGrupo = altoBoton + separacionVertical + altoLabel + separacionVertical + altoBoton;
int inicioY = (altoPanel - altoTotalGrupo) / 2;  // Centrar verticalmente

int posYUp = inicioY;
int posYLabel = inicioY + altoBoton + separacionVertical;
int posYDown = posYLabel + altoLabel + separacionVertical;
        // ===== JUGADOR 1 (Rojo) =====
    int x1 = inicioX;
    
    lblplayer1 = new Label
    {
        Text = "40",
        Location = new Point(x1, posYLabel),
        Size = new Size(anchoControl, altoLabel),
        Font = new Font("Segoe UI", 24, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Red,
        TextAlign = ContentAlignment.MiddleCenter,
        FlatStyle = FlatStyle.Flat
    };

    btnplayer1up = new Button
    {
        Text = "\u25B2",
        Location = new Point(x1, posYUp),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Red,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    btnplayer1down = new Button
    {
        Text = "\u25BC",
        Location = new Point(x1, posYDown),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Red,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    // ===== JUGADOR 2 (Azul) =====
    int x2 = inicioX + anchoGrupo + espacioHorizontal;
    
    lblplayer2 = new Label
    {
        Text = "40",
        Location = new Point(x2, posYLabel),
        Size = new Size(anchoControl, altoLabel),
        Font = new Font("Segoe UI", 24, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Blue,
        TextAlign = ContentAlignment.MiddleCenter,
        FlatStyle = FlatStyle.Flat
    };

    btnplayer2up = new Button
    {
        Text = "\u25B2",
        Location = new Point(x2, posYUp),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Blue,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    btnplayer2down = new Button
    {
        Text = "\u25BC",
        Location = new Point(x2, posYDown),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Blue,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    // ===== JUGADOR 3 (Verde) =====
    int x3 = inicioX + (anchoGrupo + espacioHorizontal) * 2;
    
    lblplayer3 = new Label
    {
        Text = "40",
        Location = new Point(x3, posYLabel),
        Size = new Size(anchoControl, altoLabel),
        Font = new Font("Segoe UI", 24, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Green,
        TextAlign = ContentAlignment.MiddleCenter,
        FlatStyle = FlatStyle.Flat
    };

    btnplayer3up = new Button
    {
        Text = "\u25B2",
        Location = new Point(x3, posYUp),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Green,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    btnplayer3down = new Button
    {
        Text = "\u25BC",
        Location = new Point(x3, posYDown),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Green,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    // ===== JUGADOR 4 (Negro) =====
    int x4 = inicioX + (anchoGrupo + espacioHorizontal) * 3;
    
    lblplayer4 = new Label
    {
        Text = "40",
        Location = new Point(x4, posYLabel),
        Size = new Size(anchoControl, altoLabel),
        Font = new Font("Segoe UI", 24, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Black,
        TextAlign = ContentAlignment.MiddleCenter,
        FlatStyle = FlatStyle.Flat
    };

    btnplayer4up = new Button
    {
        Text = "\u25B2",
        Location = new Point(x4, posYUp),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Black,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    btnplayer4down = new Button
    {
        Text = "\u25BC",
        Location = new Point(x4, posYDown),
        Size = new Size(anchoControl, altoBoton),
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Black,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    panelContadores.Controls.Add(lblplayer1);
    panelContadores.Controls.Add(btnplayer1up);
    panelContadores.Controls.Add(btnplayer1down);
    
    panelContadores.Controls.Add(lblplayer2);
    panelContadores.Controls.Add(btnplayer2up);
    panelContadores.Controls.Add(btnplayer2down);
    
    panelContadores.Controls.Add(lblplayer3);
    panelContadores.Controls.Add(btnplayer3up);
    panelContadores.Controls.Add(btnplayer3down);
    
    panelContadores.Controls.Add(lblplayer4);
    panelContadores.Controls.Add(btnplayer4up);
    panelContadores.Controls.Add(btnplayer4down);
    }

// Declaracion de los eventos con su metodo
    private void ConfigurarEventos()
    {
        btnSeleccionarCarpeta!.Click += BtnSeleccionarCarpeta_Click;
        btnMostrarAleatorio!.Click += BtnMostrarAleatorio_Click;
        //Botones 1
        btnplayer1up!.Click += BtnPlayer1Up_Click;
        btnplayer1down!.Click += BtnPlayer1Down_Click;
        //Botones 2
        btnplayer2up!.Click += BtnPlayer2Up_Click;
        btnplayer2down!.Click += BtnPlayer2Down_Click;
        //botones 3
        btnplayer3up!.Click += BtnPlayer3Up_Click;
        btnplayer3down!.Click += BtnPlayer3Down_Click;
        //Botones 4
        btnplayer4up!.Click += BtnPlayer4Up_Click;
        btnplayer4down!.Click += BtnPlayer4Down_Click;
        //cmbTipoImagen.SelectedIndexChanged += cmbTipoImagen_SelectedIndexChanged;
        this.Resize += Form1_Resize;
        
    }


    //Eventos
    //Botones del jugador 1
    private void BtnPlayer1Up_Click(object? sender, EventArgs e)
    {
        life1++;
        lblplayer1?.Text = Convert.ToString(life1);
    }
    private void BtnPlayer1Down_Click(object? sender, EventArgs e)
    {
        life1--;
        lblplayer1?.Text = Convert.ToString(life1);
    }
    //Botones del jugador 2
    private void BtnPlayer2Up_Click(object? sender, EventArgs e)
    {
        life2++;
        lblplayer2?.Text = Convert.ToString(life2);
    }
    private void BtnPlayer2Down_Click(object? sender, EventArgs e)
    {
        life2--;
        lblplayer2?.Text = Convert.ToString(life2);
    }
    //Botones del jugador 3
    private void BtnPlayer3Up_Click(object? sender, EventArgs e)
    {
        life3++;
        lblplayer3?.Text = Convert.ToString(life3);
    }
    private void BtnPlayer3Down_Click(object? sender, EventArgs e)
    {
        life3--;
        lblplayer3?.Text = Convert.ToString(life3);
    }
    //Botones del jugador 4
    private void BtnPlayer4Up_Click(object? sender, EventArgs e)
    {
        life4++;
        lblplayer4?.Text = Convert.ToString(life4);
    }
    private void BtnPlayer4Down_Click(object? sender, EventArgs e)
    {
        life4--;
        lblplayer4?.Text = Convert.ToString(life4);
    }
    private void BtnSeleccionarCarpeta_Click(object? sender, EventArgs e)
    {
        using (FolderBrowserDialog dialog = new FolderBrowserDialog())
        {
            dialog.Description = "Selecciona la carpeta con tus planos";
            dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if(dialog.ShowDialog() == DialogResult.OK)
            {
                carpeta = dialog.SelectedPath; 
                CargarImagenes();
            }
        }
    }

    
    private void CargarImagenes()
    {
        try
        {
         string[] extensiones = { "*.jpg", ".jpeg", "*.png"};
         var archivos = new System.Collections.Generic.List<string>();

         foreach (string ext in extensiones)
            {
                archivos.AddRange(Directory.GetFiles(carpeta, ext));
            }   
            archivosImagen = archivos.ToArray();

            if (archivosImagen.Length > 0)
            {
                lblContador!.Text = $"{archivosImagen.Length} planos encontrados";
                btnMostrarAleatorio!.Enabled = true;
                lblEstado!.Text = $"Carpeta cargada: {carpeta}";

                MostrarImagenAleatoria();

            }
            else
            {
                MessageBox.Show("No se encontraron imagenes en la carpeta seleccionada", "Sin Imagenes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblContador!.Text = "Sin chispa para viajar";
                btnMostrarAleatorio!.Enabled = false;
            }
        }
        catch(Exception ex)
        {
            MessageBox.Show($"Error al cargar imagenes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void BtnMostrarAleatorio_Click(object? sender, EventArgs e)
    {
        MostrarImagenAleatoria();
    }

    private void MostrarImagenAleatoria()
    {
        if(archivosImagen.Length > 0)
        {
            try
            {
                int indice = random.Next(archivosImagen.Length);
                string rutaImagen = archivosImagen[indice];

                pictureBox!.Image?.Dispose();
                pictureBox.Image = Image.FromFile(rutaImagen);

                lblEstado!.Text = $"Mostrando: {Path.GetFileName(rutaImagen)}";
                lblInfoArchivo!.Text = $"{Path.GetFileName(rutaImagen)} | {new FileInfo(rutaImagen).Length / 1024} KB";

                this.Text = $"Planos Magic - {Path.GetFileName(rutaImagen)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la imagen: {ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /* private void CmbTipoImagen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(carpetaSeleccionada))
            {
                CargarImagenes(); // Recargar con filtro
            }
        }*/

    private void Form1_Resize(object? sender, EventArgs e)
    {
        if(panelImagen != null)
        {
            panelImagen.Size = new Size(
                800,
                this.ClientSize.Height - 180
            );
        }
        if(panelContadores != null)
        {
            panelContadores.Location = new Point(840,100);
            panelContadores.Size = new Size(
                this.ClientSize.Width - 860,
                this.ClientSize.Height - 180 
            );
        }
        panelContadores?.Controls.Clear();
        CrearContadores();
    }
    
    


}
