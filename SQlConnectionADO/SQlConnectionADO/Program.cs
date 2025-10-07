using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data; // Core ADO.NET classes
using System.Data.SqlClient; // SQL Server data provider
using System.Configuration; // For ConfigurationManager

namespace SQlConnectionADO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program.Connection();
            Console.ReadLine();
        }

        static void Connection()
        {
            //string cs= "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            //SqlConnection con = new SqlConnection(cs);
            //con.Open();
            //try
            //{
            //    if (con.State == ConnectionState.Open)
            //    {
            //        Console.WriteLine("Connection is Open");
            //    }
            //    else
            //    {
            //         Console.WriteLine("Connection is Closed");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //finally
            //{

            //    con.Close();
            //}

            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    con.Open();
                    if (con.State == ConnectionState.Open)
                    {
                        Console.WriteLine("Connection is Open");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            { 
                con.Close();
            }


        }


    }
}
