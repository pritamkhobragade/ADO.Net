using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SQLCommandADO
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
            //ExecuteReader();
            //string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";

            ////string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            //SqlConnection con = null;
            //try
            //{
            //    using (con = new SqlConnection(cs))
            //    {
            //        string query = "spGetEmployees";
            //        //string query = "SELECT * FROM Employee_tbl";

            //        SqlCommand cmd = new SqlCommand(query, con);
            //        //SqlCommand cmd = new SqlCommand();
            //        //cmd.CommandText = query;
            //        //cmd.Connection = con;

            //        cmd.CommandType = CommandType.StoredProcedure;
            //        con.Open();
            //        SqlDataReader dr = cmd.ExecuteReader();
            //        while (dr.Read())
            //        {
            //            Console.WriteLine("Id = " + dr["Id"] + " Name= " + dr["Name"] + " Gender= " + dr["Gender"] + " Age= " + dr["Age"] + " Salary= " + dr["Salary"] + " City= " + dr["City"]);
            //        }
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

            //===========================================================================

            //ExecuteNonQuery();

            //string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            ////string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            //SqlConnection con = null;

            //Insert Data into Employee_tbl
            //try
            //{
            //    using (con = new SqlConnection(cs))
            //    {
            //        Console.Write("Enter Name : ");
            //        string name = Console.ReadLine();

            //        Console.Write("Enter Gender : ");
            //        string gender = Console.ReadLine();

            //        Console.Write("Enter Age : ");
            //        string age =Console.ReadLine();

            //        Console.Write("Enter Salary : ");
            //        string salary = Console.ReadLine();

            //        Console.Write("Enter City : ");
            //        string city = Console.ReadLine();

            //        string query = "Insert into Employee_tbl values(@name, @gender, @age, @salary, @city)";
            //        //string query = "spGetEmployees";
            //        //string query = "SELECT * FROM Employee_tbl";

            //        SqlCommand cmd = new SqlCommand(query, con);

            //        cmd.Parameters.AddWithValue("@name", name);
            //        cmd.Parameters.AddWithValue("@gender", gender);
            //        cmd.Parameters.AddWithValue("@age", age);
            //        cmd.Parameters.AddWithValue("@salary", salary);
            //        cmd.Parameters.AddWithValue("@city", city);

            //        //cmd.CommandType = CommandType.StoredProcedure;
            //        con.Open();
            //        int a = cmd.ExecuteNonQuery();

            //        if (a > 0)
            //        {
            //            Console.WriteLine("Data Inserted Successfully");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Data Not Inserted");
            //        }

            //        //SqlDataReader dr = cmd.ExecuteReader();
            //        //while (dr.Read())
            //        //{
            //        //    Console.WriteLine("Id = " + dr["Id"] + " Name= " + dr["Name"] + " Gender= " + dr["Gender"] + " Age= " + dr["Age"] + " Salary= " + dr["Salary"] + " City= " + dr["City"]);
            //        //}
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


            //===========================================================================

            //Update Data of Employee_tbl

            //string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            ////string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            //SqlConnection con = null;

            //try
            //{
            //    using (con = new SqlConnection(cs))
            //    {
            //        Console.WriteLine("Enter Id to Update Data : ");
            //        string id = Console.ReadLine();
            //        Console.WriteLine("Enter Name :");
            //        string name = Console.ReadLine();

            //        Console.WriteLine("Enter Gender : ");
            //        string gender = Console.ReadLine();

            //        Console.WriteLine("Enter Age : ");
            //        string age = Console.ReadLine();

            //        Console.WriteLine("Enter Salary : ");
            //        string salary = Console.ReadLine();

            //        Console.WriteLine("Enter City : ");
            //        string city = Console.ReadLine();

            //        //string query = "Insert into Employee_tbl values(@name, @gender, @age, @salary, @city)";
            //        string query = "Update Employee_tbl set name=@name, gender=@gender, age=@age, salary=@salary, city=@city where id=@id";
            //        //string query = "spGetEmployees";
            //        //string query = "SELECT * FROM Employee_tbl";

            //        SqlCommand cmd = new SqlCommand(query, con);
            //        cmd.Parameters.AddWithValue("@id", id);
            //        cmd.Parameters.AddWithValue("@name", name);
            //        cmd.Parameters.AddWithValue("@gender", gender);
            //        cmd.Parameters.AddWithValue("@age", age);
            //        cmd.Parameters.AddWithValue("@salary", salary);
            //        cmd.Parameters.AddWithValue("@city", city);

            //        //cmd.CommandType = CommandType.StoredProcedure;
            //        con.Open();
            //        int a = cmd.ExecuteNonQuery();

            //        if (a > 0)
            //        {
            //            Console.WriteLine("Data has been Updated Successfully");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Data Updation Failed.....");
            //        }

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

            //====================================================================================
            //Delete Data of Employee_tbl`

            //string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            ////string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            //SqlConnection con = null;

            //try
            //{
            //    using (con = new SqlConnection(cs))
            //    {
            //        Console.WriteLine("Enter Id : ");
            //        string id = Console.ReadLine();


            //        string query = "Delete From Employee_tbl where id=@id";

            //        SqlCommand cmd = new SqlCommand(query, con);
            //        cmd.Parameters.AddWithValue("@id", id);

            //        con.Open();
            //        int a = cmd.ExecuteNonQuery();

            //        if (a > 0)
            //        {
            //            Console.WriteLine("Data has been Deleted Successfully");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Data Delation Failed.....");
            //        }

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

            //====================================================================================
            //ExecuteScalar();

            string cs = "Data Source=DESKTOP-AQ7F5FJ\\SQLEXPRESS;Initial Catalog=ADO_DB;Integrated Security=True;";
            //string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            SqlConnection con = null;

            try
            {
                using (con = new SqlConnection(cs))
                {
                    string query = "select max(salary) from Employee_tbl";
                    SqlCommand cmd = new SqlCommand(query, con);
                    
                    con.Open();
                    int a = (int)cmd.ExecuteScalar();
                    Console.WriteLine(a);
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
