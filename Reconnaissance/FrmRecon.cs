using BLL;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reconnaissance
{
    public partial class FrmRecon : Form
    {
        #region Variables
        private VideoCapture _grabber;
        private readonly FaceBLL _faceBll = new FaceBLL();
        private CascadeClassifier _faceCascade;
        private Image<Gray, byte> _result;
        private List<string> _namePersons = new List<string>();
        #endregion




        public FrmRecon()
        {
            InitializeComponent();
            try
            {
                // Charger le classificateur Haar (version moderne)
                _faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

                // Charger les visages entraînés
                _faceBll.LoadTrainedFaces();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur d'initialisation : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        
        private void FrameGrabber(object sender, EventArgs e)
        {
            Mat frame = _grabber.QueryFrame();  // Récupère l’image brute (type Mat)
            if (frame != null)
            {
                Image<Bgr, byte> currentFrame = frame.ToImage<Bgr, byte>().Resize(320, 240, Inter.Cubic);
                // ... ton traitement ensuite
            }


        }


        #region
        private void btnstartCapture_Click(object sender, EventArgs e)
        {
            try
            {
                _grabber = new VideoCapture(0);

                if (!_grabber.IsOpened)
                {
                    MessageBox.Show("Impossible de se connecter à la caméra.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Application.Idle += FrameGrabber;

                MessageBox.Show("Reconnaissance démarrée !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        

        private void FrmRecon_Load(object sender, EventArgs e)
        {
            try
            {
                // Charger les noms des visages entraînés
                List<string> faceNames = _faceBll.GetTrainedFaceNames();

                // Afficher dans la ListBox
                if (listBoxFaces != null)
                {
                    listBoxFaces.Items.Clear();
                    foreach (var name in faceNames)
                    {
                        listBoxFaces.Items.Add(name);
                    }
                }

                // Afficher le nombre de visages (si vous avez un label)
                if (label2 != null)
                {
                    label2.Text = $"Visages entraînés : {faceNames.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_grabber != null)
                {
                    Application.Idle -= FrameGrabber;
                    _grabber.Dispose();
                    _grabber = null;

                    if (imageBox1 != null)
                    {
                        imageBox1.Image = null;
                    }

                    if (label2 != null)
                    {
                        label2.Text = "0";
                    }

                    MessageBox.Show("Reconnaissance arrêtée.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'arrêt : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

                
        #region Nettoyage à la fermeture
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (_grabber != null)
                {
                    Application.Idle -= FrameGrabber;
                    _grabber.Dispose();
                    _grabber = null;
                }
            }
            catch { }

            base.OnFormClosing(e);
        }
        #endregion


    }


}


