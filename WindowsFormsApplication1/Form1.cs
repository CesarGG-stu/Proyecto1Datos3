using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace WindowsFormsApplication1
{
    public partial class P1D3 : Form
    {
       
        // ESTADO GLOBAL Y NAVEGACION ENTRE PANELES

        private string _contenidoArchivo = string.Empty;

        private ColaConBicola<Registro> canal1 = new ColaConBicola<Registro>();
        private ColaConBicola<Registro> canal2 = new ColaConBicola<Registro>();
        private ColaConBicola<Registro> canal3 = new ColaConBicola<Registro>();

        private ColaConBicola<Registro> colaGuardado;
        private ColaConBicola<Registro> colaEliminados;

        private Bicola<Pagina> _bicolaPaginas = new Bicola<Pagina>();
        private string _audioBase64Actual = string.Empty;
        private string _rutaAudioTemporal = string.Empty;
        private string _ultimoReporteDestructor = string.Empty;

        private bool _canalesRecorridos = false;
        private bool _fase3Ejecutada = false;
        private bool _fase5Ejecutada = false;

        public P1D3()
        {
            InitializeComponent();
            MostrarPanel(panelPortada);
        }

        private void MostrarPanel(Panel panelActivo)
        {
            if (panelPortada != null) panelPortada.Visible = false;
            if (Panel_Fase1 != null) Panel_Fase1.Visible = false;
            if (panel_Fase2 != null) panel_Fase2.Visible = false;
            if (Panel_Fase3 != null) Panel_Fase3.Visible = false;
            if (Panel_Fase4 != null) Panel_Fase4.Visible = false;
            if (Panel_Fase5 != null) Panel_Fase5.Visible = false;
            if (Panel_Fase6 != null) Panel_Fase6.Visible = false;

            if (panelActivo != null)
            {
                panelActivo.Visible = true;
                panelActivo.BringToFront();
            }
        }

        private void BtnAvanzarFase1_Click(object sender, EventArgs e)
        {
            MostrarPanel(Panel_Fase1);
        }

      
        // FASE 1

        private void btnCargarArchivo_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar archivo de transmisiones";
                dialogo.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";

                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                _contenidoArchivo = File.ReadAllText(dialogo.FileName);
                txtVistaPrevia.Text = ConstruirVistaPrevia(_contenidoArchivo, 60);
            }
        }

        private static string ConstruirVistaPrevia(string contenido, int maxPorLinea)
        {
            if (string.IsNullOrEmpty(contenido))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();

            using (StringReader reader = new StringReader(contenido))
            {
                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    if (linea.Length <= maxPorLinea)
                    {
                        sb.AppendLine(linea);
                    }
                    else
                    {
                        string inicio = linea.Substring(0, maxPorLinea);
                        int extra = linea.Length - maxPorLinea;
                        sb.AppendLine(string.Format("{0}... [+{1:N0} caracteres | total {2:N0}]", inicio, extra, linea.Length));
                    }
                }
            }

            return sb.ToString();
        }

      
        // FASE 2

        private void BtnAvanzarFase2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_contenidoArchivo))
            {
                MessageBox.Show("Primero carga un archivo de transmisiones.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _canalesRecorridos = false;
            canal1 = new ColaConBicola<Registro>();
            canal2 = new ColaConBicola<Registro>();
            canal3 = new ColaConBicola<Registro>();

            txtcanal1.Text = string.Empty;
            txtcanal2.Text = string.Empty;
            txtcanal3.Text = string.Empty;

            if (btnAvanzarFase3 != null)
            {
                btnAvanzarFase3.Enabled = false;
            }

            MostrarPanel(panel_Fase2);
        }

        private void btnRecorrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_contenidoArchivo))
            {
                MessageBox.Show("No hay archivo cargado para recorrer.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChannelEnqueuer(_contenidoArchivo);
            ActualizarVistaCanales();

            _canalesRecorridos = true;
            if (btnAvanzarFase3 != null)
            {
                btnAvanzarFase3.Enabled = true;
            }
        }

        private void btnAvanzarFase3_Click(object sender, EventArgs e)
        {
            if (!_canalesRecorridos)
            {
                MessageBox.Show("Primero debes presionar Recorrer para cargar y revisar los canales.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _fase3Ejecutada = false;
            if (btnAvanzarFase4 != null)
            {
                btnAvanzarFase4.Enabled = false;
            }
            if (colaGuardadosFase3 != null)
            {
                colaGuardadosFase3.Text = string.Empty;
            }
            if (colaEliminadosFase3 != null)
            {
                colaEliminadosFase3.Text = string.Empty;
            }

            MostrarPanel(Panel_Fase3);
        }

        private bool EsApertura(char c)
        {
            return c == '(' || c == '[' || c == '<' || c == '{';
        }

        private bool EsCierreCorrespondiente(char apertura, char cierre)
        {
            return (apertura == '(' && cierre == ')') ||
                   (apertura == '[' && cierre == ']') ||
                   (apertura == '<' && cierre == '>') ||
                   (apertura == '{' && cierre == '}');
        }

        private string[] ExtraerCamposLinea(string linea)
        {
            PilaConBicola<char> pila = new PilaConBicola<char>();
            StringBuilder sb = new StringBuilder();
            List<string> campos = new List<string>();
            bool dentroDeBloque = false;

            for (int i = 0; i < linea.Length; i++)
            {
                char actual = linea[i];

                if (EsApertura(actual))
                {
                    if (!pila.Vacia())
                    {
                        sb.Append(actual);
                    }
                    pila.Apilar(actual);
                    dentroDeBloque = true;
                }
                else if (!pila.Vacia() && EsCierreCorrespondiente(pila.Tope(), actual))
                {
                    pila.Desapilar();

                    if (pila.Vacia())
                    {
                        campos.Add(sb.ToString());
                        sb.Length = 0;
                        dentroDeBloque = false;
                    }
                    else
                    {
                        sb.Append(actual);
                    }
                }
                else if (dentroDeBloque)
                {
                    sb.Append(actual);
                }
            }

            return campos.ToArray();
        }

        private void ChannelEnqueuer(string contenido)
        {
            canal1 = new ColaConBicola<Registro>();
            canal2 = new ColaConBicola<Registro>();
            canal3 = new ColaConBicola<Registro>();

            if (string.IsNullOrEmpty(contenido))
            {
                return;
            }

            using (StringReader reader = new StringReader(contenido))
            {
                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    string lineaLimpia = linea.Trim();
                    if (lineaLimpia.Length == 0)
                    {
                        continue;
                    }

                    string[] campos = ExtraerCamposLinea(lineaLimpia);
                    if (campos.Length < 3)
                    {
                        continue;
                    }

                    int id;
                    int canal;
                    if (!int.TryParse(campos[0].Trim(), out id) || !int.TryParse(campos[1].Trim(), out canal))
                    {
                        continue;
                    }

                    string operacion = campos[2].Trim();
                    string payload = campos.Length >= 4 ? campos[3] : string.Empty;

                    Registro reg = new Registro(id, canal, operacion, payload);

                    if (canal == 1)
                    {
                        canal1.Encolar(reg);
                    }
                    else if (canal == 2)
                    {
                        canal2.Encolar(reg);
                    }
                    else if (canal == 3)
                    {
                        canal3.Encolar(reg);
                    }
                }
            }
        }

        private void MostrarColaEnTextBox(ColaConBicola<Registro> cola, TextBox destino)
        {
            if (cola == null || destino == null)
            {
                return;
            }

            Registro[] elementos = cola.Recorrer();
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < elementos.Length; i++)
            {
                Registro r = elementos[i];
                string payloadCorto = r.Payload;

                if (!string.IsNullOrEmpty(payloadCorto) && payloadCorto.Length > 50)
                {
                    payloadCorto = payloadCorto.Substring(0, 50) + "... [" + r.Payload.Length + " chars]";
                }

                sb.AppendLine(string.Format("({0}) [{1}] <{2}> {{{3}}}", r.Id, r.Canal, r.Operacion, payloadCorto));
            }

            destino.Text = sb.ToString();
        }

        private void ActualizarVistaCanales()
        {
            MostrarColaEnTextBox(canal1, txtcanal1);
            MostrarColaEnTextBox(canal2, txtcanal2);
            MostrarColaEnTextBox(canal3, txtcanal3);
        }

       
        // FASE 3
     
        private void EjecutarFase3_Click(object sender, EventArgs e)
        {
            if (canal1 == null || canal2 == null || canal3 == null)
            {
                MessageBox.Show("Primero encola y recorre los canales en la Fase 2.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (canal1.Vacia() && canal2.Vacia() && canal3.Vacia())
            {
                MessageBox.Show("Los canales ya estan vacios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RoundRobinSimulator(canal1, canal2, canal3);
            ActualizarVistaFase3();

            _fase3Ejecutada = true;
            if (btnAvanzarFase4 != null)
            {
                btnAvanzarFase4.Enabled = true;
            }
        }

        private void btnAvanzarFase4_Click(object sender, EventArgs e)
        {
            if (!_fase3Ejecutada)
            {
                MessageBox.Show("Primero debes presionar Vaciar canales para ejecutar la Fase 3.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrepararVistaFase4();
            MostrarPanel(Panel_Fase4);
        }

        private void RoundRobinSimulator(ColaConBicola<Registro> c1, ColaConBicola<Registro> c2, ColaConBicola<Registro> c3)
        {
            colaGuardado = new ColaConBicola<Registro>();
            colaEliminados = new ColaConBicola<Registro>();

            while (!c1.Vacia() || !c2.Vacia() || !c3.Vacia())
            {
                if (!c1.Vacia())
                {
                    ProcesarRegistroRoundRobin(c1.Desencolar());
                }

                if (!c2.Vacia())
                {
                    ProcesarRegistroRoundRobin(c2.Desencolar());
                }

                if (!c3.Vacia())
                {
                    ProcesarRegistroRoundRobin(c3.Desencolar());
                }
            }
        }

        private void ProcesarRegistroRoundRobin(Registro reg)
        {
            if (reg == null)
            {
                return;
            }

            string op = (reg.Operacion ?? string.Empty).Trim().ToUpperInvariant();

            if (op == "AUDIO" || op == "IMAGEN" || op == "TEXTO")
            {
                colaGuardado.Encolar(reg);
            }
            else if (op == "DESTRUIR")
            {
                colaEliminados.Encolar(reg);
            }
            else if (op == "INVERTIR")
            {
                InvertirColaGuardadoConPila();
            }
        }

        private void InvertirColaGuardadoConPila()
        {
            PilaConBicola<Registro> pilaAux = new PilaConBicola<Registro>();

            while (!colaGuardado.Vacia())
            {
                pilaAux.Apilar(colaGuardado.Desencolar());
            }

            while (!pilaAux.Vacia())
            {
                colaGuardado.Encolar(pilaAux.Desapilar());
            }
        }

        private void ActualizarVistaFase3()
        {
            MostrarColaEnTextBox(colaGuardado, colaGuardadosFase3);
            MostrarColaEnTextBox(colaEliminados, colaEliminadosFase3);
        }

       
        // FASE 4
 
        private void PrepararVistaFase4()
        {
            _ultimoReporteDestructor = string.Empty;

            if (colaEliminados == null || colaEliminados.Vacia())
            {
                McolaEliminadosFase4.Text = "(Cola de eliminados vacia)";
                txtDestructorFase4.Text = "No hay registros en colaEliminados para destruir.";
                return;
            }

            MostrarColaEnTextBox(colaEliminados, McolaEliminadosFase4);
            txtDestructorFase4.Text = "Registros listos para destruir";
        }

        private void EliminarcolaEliminadosFase4_Click(object sender, EventArgs e)
        {
            if (colaEliminados == null || colaEliminados.Vacia())
            {
                McolaEliminadosFase4.Text = "(Cola de eliminados vacia)";
                txtDestructorFase4.Text = "No hay elementos.";
                MessageBox.Show("La cola de eliminados ya esta vacia.", "Fase 4 - Destructor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "Se destruiran todos los registros de colaEliminados y se generara el reporte. Deseas continuar?",
                "Confirmacion - Fase 4",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacion != DialogResult.Yes)
            {
                txtDestructorFase4.Text = "Destruccion cancelada";
                return;
            }

            _ultimoReporteDestructor = Destroyer(colaEliminados);
            MostrarColaEnTextBox(colaEliminados, McolaEliminadosFase4);
            if (string.IsNullOrEmpty(McolaEliminadosFase4.Text))
            {
                McolaEliminadosFase4.Text = "(Cola de eliminados vacia)";
            }

            txtDestructorFase4.Text = _ultimoReporteDestructor;
        }

        private string Destroyer(ColaConBicola<Registro> cola)
        {
            if (cola == null || cola.Vacia())
            {
                return "Reporte Destroyer: cola vacia (0 registros destruidos).";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REPORTE DESTRUCTOR");

            int contador = 0;
            while (!cola.Vacia())
            {
                Registro reg = cola.Desencolar();
                contador++;
                sb.AppendLine(string.Format("[{0}] {1}", contador, reg != null ? reg.ToString() : "(registro nulo)"));
            }

            sb.AppendLine(string.Format("Total de registros destruidos: {0}", contador));
            return sb.ToString();
        }

        private void btnAvanzarFase5_Click(object sender, EventArgs e)
        {
            _fase5Ejecutada = false;
            if (txtResumenFase5 != null)
            {
                txtResumenFase5.Text = string.Empty;
            }
            MostrarPanel(Panel_Fase5);
        }

  
        // FASE 5

        public static Image DecodificarImagenBase64(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
            {
                return null;
            }

            byte[] bytes = Convert.FromBase64String(base64.Trim());

            using (MemoryStream ms = new MemoryStream(bytes))
            using (Image imagenTemporal = Image.FromStream(ms))
            {
                return new Bitmap(imagenTemporal);
            }
        }

        private string GuardarAudioMp3Temporal(string audioBase64)
        {
            if (string.IsNullOrWhiteSpace(audioBase64))
            {
                return string.Empty;
            }

            byte[] audioBytes = Convert.FromBase64String(audioBase64.Trim());
            string tempPath = Path.Combine(Path.GetTempPath(), "audio_bgm.mp3");
            File.WriteAllBytes(tempPath, audioBytes);
            return tempPath;
        }

        private string DesencriptarTextoConPila(string textoCifrado)
        {
            if (string.IsNullOrEmpty(textoCifrado))
            {
                return string.Empty;
            }

            PilaConBicola<char> pila = new PilaConBicola<char>();
            for (int i = 0; i < textoCifrado.Length; i++)
            {
                pila.Apilar(textoCifrado[i]);
            }

            StringBuilder sb = new StringBuilder(textoCifrado.Length);
            while (!pila.Vacia())
            {
                sb.Append(pila.Desapilar());
            }

            return sb.ToString();
        }

        private Bicola<Pagina> StoryBuilder(ColaConBicola<Registro> cola, out string audioBase64)
        {
            Bicola<Pagina> bicolaPaginas = new Bicola<Pagina>();
            audioBase64 = string.Empty;
            Image imagenActual = null;
            int numeroPagina = 1;

            if (cola == null)
            {
                return bicolaPaginas;
            }

            while (!cola.Vacia())
            {
                Registro reg = cola.Desencolar();
                if (reg == null)
                {
                    continue;
                }

                string op = (reg.Operacion ?? string.Empty).Trim().ToUpperInvariant();

                if (op == "AUDIO")
                {
                    audioBase64 = reg.Payload ?? string.Empty;
                }
                else if (op == "IMAGEN")
                {
                    if (!string.IsNullOrWhiteSpace(reg.Payload))
                    {
                        imagenActual = DecodificarImagenBase64(reg.Payload);
                    }
                }
                else if (op == "TEXTO")
                {
                    string textoPlano = DesencriptarTextoConPila(reg.Payload ?? string.Empty);
                    Image copiaImagen = imagenActual != null ? new Bitmap(imagenActual) : null;
                    Pagina pagina = new Pagina(numeroPagina++, copiaImagen, textoPlano);
                    bicolaPaginas.InsertarFinal(pagina);
                }
            }

            return bicolaPaginas;
        }

        private void EjecutarFase5()
        {
            string audioBase64;
            _bicolaPaginas = StoryBuilder(colaGuardado, out audioBase64);
            _audioBase64Actual = audioBase64;

            if (!string.IsNullOrWhiteSpace(_audioBase64Actual))
            {
                _rutaAudioTemporal = GuardarAudioMp3Temporal(_audioBase64Actual);
            }
            else
            {
                _rutaAudioTemporal = string.Empty;
            }

            _fase5Ejecutada = true;
        }

        private string ConstruirResumenFase5()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" RESUMEN FASE 5");
            sb.AppendLine(string.Format("Total de paginas armadas: {0}", _bicolaPaginas != null ? _bicolaPaginas.Cantidad : 0));
            sb.AppendLine(string.Format("Pista AUDIO presente: {0}", !string.IsNullOrWhiteSpace(_audioBase64Actual) ? "Si" : "No"));

            if (!string.IsNullOrWhiteSpace(_rutaAudioTemporal))
            {
                sb.AppendLine(string.Format("MP3 guardado en: {0}", _rutaAudioTemporal));
            }

            return sb.ToString();
        }

        private void MostrarResumenFase5_Click(object sender, EventArgs e)
        {
            if (colaGuardado == null || colaGuardado.Vacia())
            {
                if (_fase5Ejecutada && txtResumenFase5 != null)
                {
                    txtResumenFase5.Text = ConstruirResumenFase5();
                    return;
                }

                MessageBox.Show("No hay registros en colaGuardado para armar el resumen.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            EjecutarFase5();
            if (txtResumenFase5 != null)
            {
                txtResumenFase5.Text = ConstruirResumenFase5();
            }
        }

       
        // FASE 6
 
        private void btnAvanzarFase6_Click(object sender, EventArgs e)
        {
            if (!_fase5Ejecutada && colaGuardado != null && !colaGuardado.Vacia())
            {
                EjecutarFase5();
                if (txtResumenFase5 != null)
                {
                    txtResumenFase5.Text = ConstruirResumenFase5();
                }
            }

            MostrarPanel(Panel_Fase6);
            Carousel(_bicolaPaginas, _audioBase64Actual);
        }

        private Bicola<Pagina> _bicolaCarrusel;
        private string _audioBase64Carrusel = string.Empty;
        private readonly List<Image> _imagenesCargadasFase6 = new List<Image>();

        private void Carousel(Bicola<Pagina> bicolaPaginas, string audioBase64)
        {
            _bicolaCarrusel = bicolaPaginas;
            _audioBase64Carrusel = audioBase64 ?? string.Empty;

            this.KeyPreview = true;
            this.KeyDown -= P1D3_KeyDown_Fase6;
            this.KeyDown += P1D3_KeyDown_Fase6;

            this.FormClosing -= P1D3_FormClosing_Fase6;
            this.FormClosing += P1D3_FormClosing_Fase6;

            if (!string.IsNullOrWhiteSpace(_audioBase64Carrusel))
            {
                try
                {
                    AudioPlayer.ReproducirBase64(_audioBase64Carrusel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo reproducir el audio MP3: " + ex.Message,
                        "Fase 6 - Audio",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }

            MostrarPaginaActualCarrusel(guardarCopiaOpcional: true);
        }

        private void MostrarPaginaActualCarrusel(bool guardarCopiaOpcional)
        {
            if (_bicolaCarrusel == null || _bicolaCarrusel.Vacia())
            {
                if (imagenesgtavi != null)
                {
                    imagenesgtavi.Image = null;
                }
                if (descripciondepagina != null)
                {
                    descripciondepagina.Text = "No hay paginas disponibles en el carrusel.";
                }
                return;
            }

            Pagina actual = _bicolaCarrusel.Frente();
            if (actual == null)
            {
                return;
            }

            if (imagenesgtavi != null)
            {
                imagenesgtavi.SizeMode = PictureBoxSizeMode.Zoom;

                if (actual.Imagen != null)
                {
                    try
                    {
                        imagenesgtavi.Image = actual.Imagen;

                        if (!_imagenesCargadasFase6.Contains(actual.Imagen))
                        {
                            _imagenesCargadasFase6.Add(actual.Imagen);
                        }

                        if (guardarCopiaOpcional)
                        {
                            GuardarImagenOpcionalEnDisco(actual.Imagen, actual.Numero);
                        }
                    }
                    catch (Exception)
                    {
                        imagenesgtavi.Image = null;
                    }
                }
                else
                {
                    imagenesgtavi.Image = null;
                }
            }

            if (descripciondepagina != null)
            {
                string totalStr = _bicolaCarrusel.Tamano().ToString();
                descripciondepagina.Text = string.Format(
                    "Pagina {0} / {1}\r\n{2}",
                    actual.Numero,
                    totalStr,
                    actual.Descripcion ?? string.Empty
                );
            }
        }

        private void GuardarImagenOpcionalEnDisco(Image imagen, int numeroPagina)
        {
            if (imagen == null)
            {
                return;
            }

            try
            {
                string carpetaSalida = Path.Combine(Path.GetTempPath(), "P1D3_Imagenes");
                if (!Directory.Exists(carpetaSalida))
                {
                    Directory.CreateDirectory(carpetaSalida);
                }

                string rutaArchivo = Path.Combine(carpetaSalida, string.Format("pagina_{0}.jpg", numeroPagina));
                imagen.Save(rutaArchivo, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            catch
            {
                // Si no se puede escribir en disco, no bloquea el carrusel
            }
        }


        private void RotarSiguientePagina()
        {
            if (_bicolaCarrusel == null || _bicolaCarrusel.Vacia())
            {
                return;
            }

            Pagina extraida = _bicolaCarrusel.ExtraerFrente();
            if (extraida != null)
            {
                _bicolaCarrusel.InsertarFinal(extraida);
            }

            MostrarPaginaActualCarrusel(guardarCopiaOpcional: false);
        }

        private void RotarAnteriorPagina()
        {
            if (_bicolaCarrusel == null || _bicolaCarrusel.Vacia())
            {
                return;
            }

            Pagina extraida = _bicolaCarrusel.ExtraerFinal();
            if (extraida != null)
            {
                _bicolaCarrusel.InsertarFrente(extraida);
            }

            MostrarPaginaActualCarrusel(guardarCopiaOpcional: false);
        }

        private void botonavanzarfase6_Click(object sender, EventArgs e)
        {
            RotarSiguientePagina();
        }

        private void botonretrocederfase6_Click(object sender, EventArgs e)
        {
            RotarAnteriorPagina();
        }

        private void P1D3_KeyDown_Fase6(object sender, KeyEventArgs e)
        {
            if (Panel_Fase6 == null || !Panel_Fase6.Visible)
            {
                return;
            }

            if (e.KeyCode == Keys.Right)
            {
                e.Handled = true;
                RotarSiguientePagina();
            }
            else if (e.KeyCode == Keys.Left)
            {
                e.Handled = true;
                RotarAnteriorPagina();
            }
        }

        private void P1D3_FormClosing_Fase6(object sender, FormClosingEventArgs e)
        {
            try
            {
                AudioPlayer.Detener();
            }
            catch
            {
                // Evita fallos si el reproductor ya estaba cerrado
            }

            if (imagenesgtavi != null)
            {
                imagenesgtavi.Image = null;
            }

            HashSet<Image> liberadas = new HashSet<Image>();
            for (int i = 0; i < _imagenesCargadasFase6.Count; i++)
            {
                Image img = _imagenesCargadasFase6[i];
                if (img != null && !liberadas.Contains(img))
                {
                    liberadas.Add(img);
                    img.Dispose();
                }
            }
            _imagenesCargadasFase6.Clear();
        }

        
        // EVENTOS VACIOS DEL DISENADOR. NO TOCAR """PELIGRO"""
  
        private void txtVistaPrevia_TextChanged(object sender, EventArgs e) { }
        private void Panel_Fase1_Paint(object sender, PaintEventArgs e) { }
        private void panel_Fase2_Paint_1(object sender, PaintEventArgs e) { }
        private void Fase2txt_TextChanged(object sender, EventArgs e) { }
        private void Canal_3_Click(object sender, EventArgs e) { }
        private void Canal_2_Click(object sender, EventArgs e) { }
        private void Canal_1_Click(object sender, EventArgs e) { }
        private void txtcanal1_TextChanged(object sender, EventArgs e) { }
        private void txtcanal2_TextChanged(object sender, EventArgs e) { }
        private void txtcanal3_TextChanged(object sender, EventArgs e) { }
        private void logoudoportada_Click(object sender, EventArgs e) { }
        private void portadatxt_TextChanged(object sender, EventArgs e) { }
        private void vistapreviafase1_Click(object sender, EventArgs e) { }
        private void fase1lectordearchivos_Click(object sender, EventArgs e) { }
        private void colaEliminadosFase3_TextChanged(object sender, EventArgs e) { }
        private void eliminadosfase3_Click(object sender, EventArgs e) { }
        private void colaGuardadosFase3_TextChanged(object sender, EventArgs e) { }
        private void guardadosfase3_Click(object sender, EventArgs e) { }
        private void txtFase3_TextChanged(object sender, EventArgs e) { }
        private void Panel_Fase4_Paint(object sender, PaintEventArgs e) { }
        private void McolaEliminadosFase4_TextChanged(object sender, EventArgs e) { }
        private void txtDestructorFase4_TextChanged(object sender, EventArgs e) { }
        private void colaEliminadosFase4_Click(object sender, EventArgs e) { }
        private void Panel_Fase6_Paint(object sender, PaintEventArgs e) { }
        
    }
}