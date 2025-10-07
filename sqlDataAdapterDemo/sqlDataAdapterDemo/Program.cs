using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace sqlDataAdapterDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Id of Any Employees : ");
            int id = Convert.ToInt32(Console.ReadLine());

            string cs= "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            //string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);
            SqlConnection cmd = new SqlConnection(cs);

            //SqlDataAdapter da = new SqlDataAdapter("select * from Employee_tbl", con);
            //SqlDataAdapter da = new SqlDataAdapter("spGetEmployees", con); //call a stored procedure using sqldataAdapter
            SqlDataAdapter da = new SqlDataAdapter("spGetEmployeesById", con);
            da.SelectCommand.CommandType=CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@id", id);

            //data adapter works with dataset
            //DataSet ds = new DataSet();
            //da.Fill(ds);
            //foreach (DataRow dr in ds.Tables[0].Rows)
            //{
            //    //Console.WriteLine("ID : {0} ), Name : {1} ), Gender: {2} ), Age: {3} ), Salary: {4} ), City: {5} )", 
            //    //    dr["id"], dr["name"], dr["gender"], dr["age"], dr["salary"], dr["city"]);

            //    Console.WriteLine("{0}, {1}, {2}, {3}, {4}, {5}", dr[0], dr[1], dr[2], dr[3], dr[4], dr[5]);
            //}
            //Console.ReadLine();

            //Console.WriteLine("--------------------------------------------------");

            ////data adapter works with datatable
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Console.WriteLine("ID : {0}, Name : {1}, Gender: {2}, Age: {3}, Salary: {4}, City: {5}",
                    dr["id"], dr["name"], dr["gender"], dr["age"], dr["salary"], dr["city"]);
            }
            Console.ReadLine();








        }
    }
}