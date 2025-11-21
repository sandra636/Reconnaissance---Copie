using BLL;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reconnaissance
{
    public partial class FrmDetect : Form
    {
        private VideoCapture _grabber;
        private readonly FaceBLL faceBLL;
        private CascadeClassifier _faceCascade;
        private Image<Bgr, byte> _currentFrame;
        private Image<Gray, byte> _result;
        private Image<Gray, byte> _trainedFace=null;
        private int _faceCount = 0;



        public FrmDetect()
        {
            InitializeComponent();
            _faceCascade = new CascadeClassifier("haarCascade_frontaleface_default.xml");
            faceBLL.LoadTrainedFaces();
            btnEntrainer.Visible = false;
            btnDetection.Visible = false;
        }
        private void FrameGrabber(object sender, EventArgs e)
        {
            try
            {
                if (_grabber == null || ! _grabber.IsOpened) return;
                Mat frame = new Mat();
                _grabber.Read(frame);
                if (frame.IsEmpty) return;
                _currentFrame = frame.ToImage<Bgr, byte>().Resize(320, 240, Emgu.CV.CvEnum.Inter.Cubic);
                Image<Gray, byte> gray = _currentFrame.Convert<Gray, byte>();
                Rectangle[] facesDetected = _faceCascade.DetectMultiScale(gray, 1.2, 10, new Size(20,20),Size.Empty);


                _faceCount = 0;
                foreach(Rectangle face in facesDetected)
                {
                    _faceCount++;
                    _currentFrame.ROI= face;
                    _result = _currentFrame.Copy().Convert<Gray, byte>().Resize(100, 100, Inter.Cubic);
                    _currentFrame.ROI=Rectangle.Empty;
                    CvInvoke.Rectangle(_currentFrame, face, new MCvScalar(0, 0, 255), 2);
                    
                }
                imageBox1.Image = _currentFrame;
            }
          
            catch(Exception ex) {

                Console.WriteLine("Ereur lors du traitement de l'image:" + ex.Message);
            }

        }

        private void btnDemarrer_Click(object sender, EventArgs e)
        {
            try
            {
                _grabber = new VideoCapture(0);
                if(!_grabber.IsOpened)
                {
                    MessageBox.Show("Erreur : impossible de se connecter a la camera.", "Erreur camera ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Application.Idle += FrameGrabber;
                btnDetection.Visible = true;
                MessageBox.Show("camera demarée avec succes","succes",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erreur:" + ex.Message,"Erreur",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
        }

        private void btnArret_Click(object sender, EventArgs e)
        {
            try
            {
               if(_grabber != null)
                {
                    Application.Idle -= FrameGrabber;
                    _grabber.Dispose();
                    _grabber = null;
                    imageBox1.Image = null;
                    imageBox2 = null;
                    btnEntrainer.Visible = false;
                    btnDetection.Visible=false;
                    MessageBox.Show("camera arrete" ,"infomationr",MessageBoxButtons.OK,MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("aucune camera en cours d'execution","information",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("erreur lors de l'arret de la camera :" + ex.Message, "erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnDetection_Click(object sender, EventArgs e)
        {
            try
            {
                if (_result == null)
                {
                    MessageBox.Show("aucun visage detecté. veuillez vous positionner devant la camera","aucun visage",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
                txtNom.Visible = true;
                btnEntrainer.Visible = true;
                _trainedFace = _result.Resize(100, 100, Inter.Cubic);
                imageBox2.Image = _trainedFace;
                MessageBox.Show("visage detecte ! entrez un nom et cliquez sur train face","visage detecte",MessageBoxButtons.OK,MessageBoxIcon.Information);
                txtNom.Focus();
            }
           
            catch(Exception ex)
            {
                MessageBox.Show("erreur lors de le detection :" + ex.Message, "erreur", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnEntrainer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNom.Text))
                {
                    MessageBox.Show("veuillez entrez un nom avant d'entrainner le visage le visage","non requis",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
                if(_trainedFace == null)
                {
                    MessageBox.Show("aucun visage a entrainer .Veuiller d'abord  detecter un visage ", "aucun visage", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                faceBLL.TrainNewFace(txtNom.Text.Trim(), _trainedFace);

                MessageBox.Show(txtNom.Text + " - Informations ajoutées avec succès !",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Réinitialise les contrôles après l'entraînement
                txtNom.Clear();
                imageBox2.Image = null;

                // Si vous avez un label1, décommentez cette ligne
                // label1.Visible = false;
                btnEntrainer.Visible = false;
                _trainedFace = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'entraînement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            try
            {
                // Arrête la caméra si elle est en cours d'exécution
                if (_grabber != null)
                {
                    Application.Idle -= FrameGrabber;
                    _grabber.Dispose();
                    _grabber = null;
                }

                // Retourne à l'écran de démarrage
                Form1 s = new Form1();
                s.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du retour : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }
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

    }
}
