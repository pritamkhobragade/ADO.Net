using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DataTableADO_Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                DataTable employees = new DataTable("Employees");

                //DataColumn Id = new DataColumn("Id");
                //{
                //    Id.Caption = "Emp_Id";
                //    Id.DataType = typeof(int);
                //    Id.AllowDBNull = false;
                //}
                //;
                //employees.Columns.Add(Id);


                //create columns in the datatable
                DataColumn Id = new DataColumn("Id");
                Id.Caption = "Emp_Id";
                Id.DataType = typeof(int);
                //Id.DataType=System.Type.GetType("System.Int32");
                Id.AllowDBNull = false;
                Id.AutoIncrement = true;
                Id.AutoIncrementSeed = 101;
                Id.AutoIncrementStep = 1;
                employees.Columns.Add(Id);

                DataColumn name = new DataColumn("name");
                name.Caption = "Emp_Name";
                name.DataType = typeof(string);
                name.AllowDBNull = false;
                name.MaxLength = 50;
                name.DefaultValue = "N/A";
                name.Unique = true;
                employees.Columns.Add(name);

                DataColumn gender = new DataColumn("gender");
                gender.Caption = "Emp_gender";
                gender.DataType = typeof(string);
                gender.AllowDBNull = false;
                gender.MaxLength = 10;
                employees.Columns.Add(gender);

                employees.PrimaryKey = new DataColumn[] {Id};

                //add rows in the datatable
                DataRow row1 = employees.NewRow();
                //row1["Id"] = 101;
                row1["name"] = "Pritam";
                row1["gender"]= "Male";
                employees.Rows.Add(row1);

                employees.Rows.Add(null, "Nikhil", "Male");
                employees.Rows.Add(null, "swapnil", "Male");



                foreach (DataRow dr in employees.Rows)
                {
                    Console.WriteLine(dr["Id"] + " " + dr["name"] + " " + dr["gender"] + " " +
                        dr["salary"] + " " + dr["city"]);
                }

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadLine();


        }
    }
}
