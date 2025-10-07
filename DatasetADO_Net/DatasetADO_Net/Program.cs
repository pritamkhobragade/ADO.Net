using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace DatasetADO_Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
                //string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

                SqlConnection con = new SqlConnection(cs);

                string query = "spGetSchool";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataSet ds = new DataSet();
                da.Fill(ds);

                ds.Tables[0].TableName = "Teacher";
                ds.Tables[1].TableName = "Student";


                Console.WriteLine("\n ----- Teacher Data -----\n");
                foreach (DataRow dr in ds.Tables["Teacher"].Rows)
                {
                    Console.WriteLine(dr[0] + " " + dr[1] + " " + dr[2] + " " + dr[3] + " ");
                }

                Console.WriteLine("\n ===============================================");

                Console.WriteLine("\n----- Student Data ----- \n");
                foreach (DataRow dr in ds.Tables["Student"].Rows)
                {
                    Console.WriteLine(dr[0] + " " + dr[1] + " " + dr[2] + " " + dr[3] + " " +
                        dr[4] + " " + dr[5] + " ");
                }



                //string Teacherquery = "select * from Teacher"; 
                // string Studentquery =  "select * from Student";

                //SqlDataAdapter da1 = new SqlDataAdapter(Teacherquery, con);
                //SqlDataAdapter da2 = new SqlDataAdapter(Studentquery, con);
                //DataSet teacher = new DataSet();
                //da1.Fill(teacher);

                //DataSet student = new DataSet();
                //da2.Fill(student);

                //DataSet ds = new DataSet();
                //ds.Tables.Add(teacher);
                //ds.Tables.Add(student);

                //Console.WriteLine("\n ----- Teacher Data -----\n");
                //foreach (DataRow dr in ds.Tables[0].Rows)
                //{
                //    Console.WriteLine(dr[0] + " " + dr[1] + " " + dr[2] + " " + dr[3] + " ");
                //}

                //Console.WriteLine("\n ===============================================");

                //Console.WriteLine("\n----- Student Data ----- \n");
                //foreach (DataRow dr in ds.Tables[1].Rows)
                //{
                //    Console.WriteLine(dr[0] + " " + dr[1] + " " + dr[2] + " " + dr[3] + " " +
                //        dr[4] + " " + dr[5] + " ");
                //}



            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            Console.ReadLine();

        }
    }
}
