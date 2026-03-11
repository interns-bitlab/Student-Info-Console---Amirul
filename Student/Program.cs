using System;
using System.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=Myrole\\SQLEXPRESS01;Database=StudentDb;Integrated Security=True;";

        do
        {
            Console.WriteLine("Welcome to Student Info");
            Console.WriteLine("Please Select the Option Below : ");
            Console.WriteLine("1.Register Student");
            Console.WriteLine("2.View Student");
            Console.WriteLine("3.Edit Student");
            Console.WriteLine("4.Delete Student");
            Console.WriteLine("5.Exit");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Console.WriteLine("Enter Student Name : ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter Student Age : ");
                    int age = int.Parse(Console.ReadLine());

                    using (SqlConnection con = new SqlConnection(connectionString))  //wajib untuk bukak sql connection  
                    {
                        con.Open();  //bukak connection
                        string query = "INSERT INTO Students (Name, Age) VALUES (@Name, @Age)"; //query sql
                        SqlCommand cmd = new SqlCommand(query, con); //assign sql command dengan variable baru (bawak query and connection)
                        cmd.Parameters.AddWithValue("@Name", name);//assign database variable & parameter variable
                        cmd.Parameters.AddWithValue("@Age", age);//parameter variable
                        cmd.ExecuteNonQuery();//execute the query
                        Console.WriteLine("Student Registered Successfully!");
                    }
                    break;

                case "2":
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT * FROM Students";
                        SqlCommand cmd = new SqlCommand(query, con);
                        SqlDataReader reader = cmd.ExecuteReader();

                        Console.WriteLine("\nID\tName\tAge");
                        Console.WriteLine("------------------------");
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["Id"]}\t{reader["Name"]}\t{reader["Age"]}");
                        }

                        Console.WriteLine("------------------------");
                    }
                    break;

                case "3":
                    Console.WriteLine("Enter Student ID to Edit : ");
                    int editId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter New Name : ");
                    string newName = Console.ReadLine();
                    Console.WriteLine("Enter New Age : ");
                    int newAge = int.Parse(Console.ReadLine());

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "UPDATE Students SET Name=@Name, Age=@Age WHERE Id=@Id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Name", newName);
                        cmd.Parameters.AddWithValue("@Age", newAge);
                        cmd.Parameters.AddWithValue("@Id", editId);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Student Updated Successfully!");
                    }
                    break;

                case "4":
                    Console.WriteLine("Enter Student ID to Delete : ");
                    int deleteId = int.Parse(Console.ReadLine());

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM Students WHERE Id=@Id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Id", deleteId);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Student Deleted Successfully!");
                    }
                    break;

                case "5":
                    Console.WriteLine("Are you sure you want to Exit? (Y/N)");
                    string ans = Console.ReadLine();
                    if (ans == "Y" || ans == "y")
                        return;
                    break;

                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }

        } while (true);
    }
}