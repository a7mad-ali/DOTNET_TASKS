using Azure;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ADO.NET_Day1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            List<Patient> patients = [];
            SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=HealthRecord;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("select * from Patient",conn);
            DataTable dt = new DataTable();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            SqlCommandBuilder sqlCommandBulider = new SqlCommandBuilder(adp);
            adp.InsertCommand = sqlCommandBulider.GetInsertCommand();
            adp.UpdateCommand = sqlCommandBulider.GetUpdateCommand();
            adp.DeleteCommand = sqlCommandBulider.GetDeleteCommand();
            Console.WriteLine(adp.InsertCommand.CommandText);
           // Console.WriteLine(adp.UpdateCommand.CommandText);
           // Console.WriteLine(adp.DeleteCommand.CommandText);

            adp.Fill(dt);
            //DataRow drNew = dt.NewRow();
            //drNew[1]= "21301254222";
            //drNew[2]= "22155552365";
            //drNew[3]= " omnia";
            //drNew[4]= 25;
            //drNew[5]= "sharkia";
            //drNew[6]= "021021521";
            //dt.Rows.Add(drNew);
            dt.Rows[3][3] = "samah";
                    
            foreach (DataRow dr in dt.Rows) 
            {
                Patient patient1 = new Patient()
                {

                    Nat_id = dr[1].ToString(),
                    umn = dr[2].ToString(),
                    name = dr[3].ToString(),
                    age = Convert.ToInt32(dr[4]),
                    address = dr[5].ToString(),
                    number = dr[6].ToString()



                };
                patients.Add(patient1);
               

            }
            foreach (DataRow dr in dt.Rows) { Console.WriteLine(dr.RowState); }
            dt.Rows[3].Delete();

            adp.Update(dt);


        }
        static void Main4(string[] args)
        {
            SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=HealthRecord;Integrated Security=True;Trust Server Certificate=True");
            string name = "mohamed";

            SqlCommand cmd = new SqlCommand("delete from patient where Patient_name=@n1", conn);
            SqlParameter p1 = new SqlParameter("@n1", name);
            
            cmd.Parameters.Add(p1);
           
            conn.Open();
            object z = cmd.ExecuteNonQuery();
            Console.WriteLine(z);
            conn.Close();


        }
        static void Main3(string[] args)
        {
            SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=HealthRecord;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("insertPatient", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlParameter p1 = new SqlParameter("@Nat_id", "125422521");
            SqlParameter p2 = new SqlParameter("umn", "1236587452");
            SqlParameter p3 = new SqlParameter("name", "mohamed");
            SqlParameter p4 = new SqlParameter("age", 27);
            SqlParameter p5 = new SqlParameter("address", "sendwa");
            SqlParameter p6 = new SqlParameter("number","0125455255");
            cmd.Parameters.Add(p1);
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);
            cmd.Parameters.Add(p4);
            cmd.Parameters.Add(p5);
            cmd.Parameters.Add(p6);
            conn.Open();
            object z =cmd.ExecuteNonQuery();
            Console.WriteLine(z);
            

            conn.Close();


        }
        static void Main2(string[] args)
        {
            SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=HealthRecord;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("insert into patient(national_id,umn, patient_name,patient_age," +
                "patient_address,phone_number) values ('12345678911','987654322','abdullah',25,'mit salsel','0101234566') select @@identity", conn);
            conn.Open();
            object b =cmd.ExecuteScalar();
            //int n =cmd.ExecuteNonQuery();
            Console.Write(b);
            conn.Close();


        }
        static void Main1(string[] args)
        {
            List<Patient> patientList = [];
            SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=HealthRecord;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("select * from Patient",conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                patientList.Add(new Patient()
                {
                    id =reader.GetInt32(0),
                    Nat_id = reader.GetString(1),
                    umn = reader.GetString(2),
                    name = reader.GetString(3),
                    age = reader.GetInt32(4),
                    address = reader.GetString(5),
                    number = reader.GetString(6)
                });
            }


            conn.Close();
            foreach (Patient item in patientList) { Console.WriteLine(item); }


        }
    }
}
