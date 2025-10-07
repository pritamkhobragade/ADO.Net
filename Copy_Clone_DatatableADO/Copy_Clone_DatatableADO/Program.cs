using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Copy_Clone_DatatableADO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string cs= "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
                //string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

                SqlConnection con = new SqlConnection(cs);
                string query = "select * from Employee_tbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable employees = new DataTable();
                da.Fill(employees);

                Console.WriteLine("----- Original DataTable -----");
                foreach (DataRow dr in employees.Rows)
                {
                    Console.WriteLine(dr["id"] + " " + dr["name"] + " " + dr["gender"] + " " +
                        dr["age"] + " " + dr["salary"] + " " + dr["city"]);
                }


                // Create a copy of the DataTable
                //DataTable copyDataTable = employees.Copy();
                //Console.WriteLine("\n ----- Copy DataTable -----");
                //foreach (DataRow dr in copyDataTable.Rows)
                //{
                //    Console.WriteLine(dr["id"] + " " + dr["name"] + " " + dr["gender"] + " " +
                //        dr["age"] + " " + dr["salary"] + " " + dr["city"]);
                //}


                // Create a clone of the DataTable
                DataTable CloneDataTable = employees.Clone();
                Console.WriteLine("\n ----- Clone DataTable -----");

                // Displaying data in the Clone DataTable
                //if (CloneDataTable.Rows.Count > 0)
                //{
                //    foreach (DataRow dr in CloneDataTable.Rows)
                //    {
                //        Console.WriteLine(dr["id"] + " " + dr["name"] + " " + dr["gender"] + " " +
                //            dr["age"] + " " + dr["salary"] + " " + dr["city"]);
                //    }

                //}
                //else
                //{
                //    Console.WriteLine("No data found in Clone DataTable");
                //}


                // Adding new row to the Clone DataTable
                if (CloneDataTable.Rows.Count > 0)
                {
                    Console.WriteLine("No data found in Clone DataTable");
                }
                else
                {
                    CloneDataTable.Rows.Add(21, "Pritam Dk", "Male", 23, 50000, "Chimur");
                    
                }
                foreach (DataRow dr in CloneDataTable.Rows)
                {
                    Console.WriteLine(dr["id"] + " " + dr["name"] + " " + dr["gender"] + " " +
                        dr["age"] + " " + dr["salary"] + " " + dr["city"]);
                }

                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
     
        
        }
    }
}
