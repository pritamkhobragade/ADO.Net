using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace sqlDataReaderDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cs= "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            //string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Employee_tbl";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                //properties 
                //Console.WriteLine(dr.FieldCount);
                //Console.WriteLine(dr.HasRows);
                //Console.WriteLine(dr.IsClosed);

                //methods
                Console.WriteLine(dr.GetName(1));

                //while (dr.Read())
                //{
                //    //Console.WriteLine("Id : " + dr["id"] + " Name : " + dr["name"] + " Gender : " + dr["gender"] +
                //    //    " Age : " + dr["age"] + " Salary : " + dr["salary"] + " City : " + dr["city"] ); //concatetation syntax

                //    Console.WriteLine("Id : {0}, Name : {1}, Gender : {2}, Age : {3}, Salary : {4}, City : {5}", 
                //        dr["id"], dr["name"], dr["gender"], dr["age"], dr["salary"], dr["city"]);  //placeholder syntax
                //}
            }

            con.Close();

            Console.ReadLine();

        }
    }
}
