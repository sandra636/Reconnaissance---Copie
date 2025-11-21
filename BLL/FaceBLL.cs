using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Emgu.CV;
using System.IO;
using Emgu.CV.Structure; 
using DTO;
using System.Drawing;

namespace BLL
{
    public class FaceBLL
    {
        private   FaceDAL faceDAL=new FaceDAL();
        private List<Image<Gray, byte>> trainingImages = new List<Image<Gray, byte>>();
        private List<string> labels = new List<string>();
        private EigenObjectRecognizer recognizer;

public void LoadTrainedFaces()
        {
            var faces = faceDAL.GetAllFaces();
            foreach(var face in faces)
            {
                string name = face.Name;
                byte[] faceData = face.FaceData;

                //Convertit les donnees faciales en image
                using (MemoryStream ms = new MemoryStream(faceData))

                {
                   Bitmap bmp = new Bitmap(ms); // ✅ conversion correcte
                    Image<Gray, byte> faceImage = new Image<Gray, byte>(bmp); // ✅ création de l’image EmguCV
                    trainingImages.Add(faceImage);
                    labels.Add(name);


                }

            }
            if (trainingImages.Count > 0)
            {
                MCvTermCriteria termcit = new MCvTermCriteria(trainingImages.Count, 0.001);
                recognizer = new EigenObjectRecognizer(trainingImages.ToArray(),
                    labels.ToArray(), 1000, ref termcit);
            }

        }
        public void TrainNewFace(string name, Image<Gray, byte> faceImage)
        {
            using(MemoryStream ms =new MemoryStream())
            {
                faceImage.ToBitmap().Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                byte[] faceData = ms.ToArray();
                var FaceDTO = new FaceDTO { Name = name, FaceData = faceData };
                faceDAL.InsertFace(FaceDTO);
             }
            trainingImages.Add(faceImage);
            labels.Add(name);
            MCvTermCriteria termcrit = new MCvTermCriteria(trainingImages.Count, 0.001);
            recognizer = new EigenObjectRecognizer( trainingImages.ToArray(),
            labels.ToArray(),
            1000 , 
            ref termcrit  );
        }
        public List<string> GetTrainedFaceNames()
        {
            // Si les visages ont été chargés depuis la base
            if (labels != null && labels.Count > 0)
                return labels;

            // Sinon, on recharge depuis la base via le DAL
            var faces = faceDAL.GetAllFaces();
            return faces.Select(f => f.Name).ToList();
        }

        public string RecongnizeFace(Image<Gray, byte> faceImage)
        {
            return recognizer?.Recognize(faceImage) ?? "Non reconnu";
        }
    }
   
}
