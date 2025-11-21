using DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DAL
{
    public class FaceDAL
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;
        public List<FaceDTO> GetAllFaces()
        {
            List<FaceDTO> faces = new List<FaceDTO>();
            try
            {
                using(SqlConnection cnx =new SqlConnection(connectionString))
                {
                    cnx.Open();
                    string query = "SELECT Name, FaceData FROM Faces";
                    using(SqlCommand cmd=new SqlCommand(query, cnx))
                    {
                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader.GetString(0);
                                byte[] faceData = (byte[])reader["FaceData"];
                                FaceDTO face = new FaceDTO()
                                {
                                    Name = name,
                                    FaceData = faceData
                                };
                                faces.Add(face);
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("une erreur est survenue lors de la recuperation des visages" + ex.Message);
            }
            return faces;
        }
        public void InsertFace(FaceDTO faceDTO)
        {
            try
            {
                using(SqlConnection cnx =new SqlConnection(connectionString))
                {
                    cnx.Open();
                    string query = "INSERT INTO Faces(Name,FaceData)Values(@Name,@FaceData)";
                    using(SqlCommand cmd =new SqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Name", faceDTO.Name);
                        cmd.Parameters.AddWithValue("@FaceData", faceDTO.FaceData);
                        cmd.ExecuteNonQuery();

                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("une erreur est survenue lors de l'insertion d'un visage :" + ex.Message);
            }
        }
    }
   
}
