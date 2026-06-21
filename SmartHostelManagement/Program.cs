
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace SmartHostelManagement
{
    class Program
    {
        static string cs = "data source=.; database=SmartHostelDB; integrated security=true";

        static void Main(String[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== WELCOME TO SMART HOSTEL =====");
                Console.WriteLine("1. New Admission");
                Console.WriteLine("2. Mark Fee Paid");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Show Active Students");
                Console.WriteLine("5. Show Unpaid Students");
                Console.WriteLine("6. Soft Delete");
                Console.WriteLine("7. Vacated Student (Hard Delete)");
                Console.WriteLine("8. Show Rooms");
                Console.WriteLine("9. Recently Joined Students");
                Console.WriteLine("10. Show Available Rooms");
                Console.WriteLine("11. Students in a Room");
                Console.WriteLine("12. Search Student by Aadhaar");
                Console.WriteLine("13. Total Active Students Count");
                Console.WriteLine("14. Show All Students Table");
                Console.WriteLine("15. Show All Rooms Table");
                Console.WriteLine("16. Exit");
                Console.Write("Please choose your choice in Menu: ");

                switch (Console.ReadLine())
                {
                    case "1": InsertStudent(); break;
                    case "2": UpdateFee(); break;
                    case "3": SearchStudent(); break;
                    case "4": ShowTable("Students", "IsActive=1"); break;
                    case "5": ShowUnpaidStudents(); break;
                    case "6": SoftDelete(); break;
                    case "7": HardDelete(); break;
                    case "8": ShowRooms(); break;
                    case "9": ShowRecentlyJoined(); break;
                    case "10": ShowAvailableRooms(); break;
                    case "11": StudentsInRoom(); break;
                    case "12": SearchByAadhaar(); break;
                    case "13": TotalActiveStudents(); break;
                    case "14": ShowTable("Students", null); break;
                    case "15": ShowTable("Rooms", null); break;
                    case "16": return;
                }

                Console.WriteLine("\nPress ENTER TO GO BACK MENU.....");
                Console.ReadLine();
            }
        }

  
        static bool Confirm(string msg)
        {
            Console.Write(msg + " (yes/no): ");
            return Console.ReadLine().ToLower() == "yes";
        }

        static void ShowTable(string table, string condition = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string q = "SELECT * FROM " + table;
                    if (!string.IsNullOrEmpty(condition))
                        q += " WHERE " + condition;

                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        Console.WriteLine("No records found.");
                        return;
                    }

                    Console.WriteLine("\n================ " + table.ToUpper() + " TABLE ================\n");

                    // Print column headers
                    foreach (DataColumn col in dt.Columns)
                    {
                        Console.Write("{0,-18}", col.ColumnName);
                    }
                    Console.WriteLine();

                    Console.WriteLine(new string('-', dt.Columns.Count * 18));

                    // Print rows
                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn col in dt.Columns)
                        {
                            Console.Write("{0,-18}", row[col]);
                        }
                        Console.WriteLine();
                    }

                    Console.WriteLine("\n===============================================================\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error displaying table: " + ex.Message);
            }
        }

        static void AskDisplay(string table)
        {
            Console.Write("Show updated table? (yes/no): ");
            if (Console.ReadLine().ToLower() == "yes")
                ShowTable(table, null);
        }

        // ---------------- VALIDATIONS ----------------
        static string ValidMobile()
        {
            while (true)
            {
                Console.Write("Mobile: ");
                string m = Console.ReadLine();
                if (Regex.IsMatch(m, "^[6-9][0-9]{9}$")) return m;
                Console.WriteLine("Invalid Mobile!");
            }
        }

        static string ValidAadhar()
        {
            while (true)
            {
                Console.Write("Aadhar: ");
                string a = Console.ReadLine();
                if (Regex.IsMatch(a, "^[0-9]{12}$")) return a;
                Console.WriteLine("Invalid Aadhar!");
            }
        }

        static string GenerateCode()
        {
            return "STU" + new Random().Next(1000, 9999);
        }

     


        // ---------------- DISPLAY ----------------
        static void ShowRooms()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"
        SELECT r.RoomNo, r.Capacity,
               COUNT(s.StuCode) AS Occupied
        FROM Rooms r
        LEFT JOIN Students s 
            ON r.RoomCode = s.RoomCode AND s.IsActive = 1
        GROUP BY r.RoomNo, r.Capacity";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow r in dt.Rows)
                {
                    Console.WriteLine(
                        $"Room: {r["RoomNo"]}  Capacity: {r["Capacity"]}  Occupied: {r["Occupied"]}");
                }
            }
        }


        // getting all the available rooms
        //----------------------------------------------------------------------
        static void ShowAvailableRooms()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"
        SELECT r.RoomNo, r.Capacity,
               COUNT(s.StuCode) AS Occupied
        FROM Rooms r
        LEFT JOIN Students s 
            ON r.RoomCode = s.RoomCode AND s.IsActive = 1
        GROUP BY r.RoomNo, r.Capacity
        HAVING COUNT(s.StuCode) < r.Capacity";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow r in dt.Rows)
                    Console.WriteLine($"Room {r["RoomNo"]} Available");
            }
        }


        

        // getting how many students are there in a room
        //----------------------------------------------------------------
        static void StudentsInRoom()
        {
            Console.Write("Enter Room No: ");
            int no = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT s.StuCode,s.FullName,s.MobileNo
                     FROM Students s
                     JOIN Rooms r ON s.RoomCode = r.RoomCode
                     WHERE r.RoomNo=@n AND s.IsActive=1";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@n", no);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                    Console.WriteLine("No students in this room.");
                else
                    foreach (DataRow r in dt.Rows)
                        Console.WriteLine($"{r[0]}  {r[1]}  {r[2]}");
            }

            Console.ReadLine();
        }


        static bool IsRoomAvailable(string roomCode)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"
        SELECT r.Capacity, COUNT(s.StuCode) AS Total
        FROM Rooms r
        LEFT JOIN Students s 
            ON r.RoomCode = s.RoomCode AND s.IsActive = 1
        WHERE r.RoomCode = @room
        GROUP BY r.Capacity";

                SqlCommand cm = new SqlCommand(q, con);
                cm.Parameters.AddWithValue("@room", roomCode);

                con.Open();
                SqlDataReader dr = cm.ExecuteReader();

                if (dr.Read())
                {
                    int capacity = Convert.ToInt32(dr["Capacity"]);
                    int total = Convert.ToInt32(dr["Total"]);
                    return total < capacity;
                }
            }
            return false;
        }






        // Get room code by by number
        //------------------------------------------------------------
        static string GetRoomCodeByNumber(int roomNo)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cm = new SqlCommand(
                    "SELECT RoomCode FROM Rooms WHERE RoomNo=@n", con);
                cm.Parameters.AddWithValue("@n", roomNo);
                con.Open();
                object r = cm.ExecuteScalar();
                return r == null ? null : r.ToString();
            }
        }

        // for getting room prices
        //---------------------------------------------------------

        static decimal GetRoomPrice(string roomCode)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cm = new SqlCommand(
                    "SELECT DefaultPrice FROM Rooms WHERE RoomCode=@c", con);
                cm.Parameters.AddWithValue("@c", roomCode);
                con.Open();
                return Convert.ToDecimal(cm.ExecuteScalar());
            }
        }

       

        // for getting unpaid student data
        //-----------------------------------------------------
        static void ShowUnpaidStudents()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = "SELECT * FROM Students WHERE PaidStatus=0 AND IsActive=1";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    Console.WriteLine("Everyone has paid the fee");
                }
                else
                {
                    Console.WriteLine("Total Unpaid Students are: " + dt.Rows.Count);
                    Console.WriteLine("------------------------------------");

                    foreach (DataRow r in dt.Rows)
                    {
                        foreach (DataColumn c in dt.Columns)
                            Console.Write(r[c] + "\t");
                        Console.WriteLine();
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }

        // getting recently joined students data
        //------------------------------------------------------------------------
        static void ShowRecentlyJoined()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT * FROM Students
                     WHERE CAST(AdmissionDate AS DATE) = CAST(GETDATE() AS DATE)
                     AND IsActive = 1";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    Console.WriteLine("No students joined today.");
                }
                else
                {
                    Console.WriteLine("Recently Joined Students (Today): " + dt.Rows.Count);
                    Console.WriteLine("------------------------------------------------");

                    foreach (DataRow r in dt.Rows)
                    {
                        foreach (DataColumn c in dt.Columns)
                            Console.Write(r[c] + "\t");
                        Console.WriteLine();
                    }
                }
            }

            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }
      

        // getting for total active students
        //---------------------------------------------------------------
        static void TotalActiveStudents()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cm = new SqlCommand(
                    "SELECT COUNT(*) FROM Students WHERE IsActive=1", con);
                con.Open();
                Console.WriteLine("Total Active Students: " + cm.ExecuteScalar());
            }

            Console.ReadLine();
        }

        // get students by adhar
        //--------------------------------------------------------

        static void SearchByAadhaar()
        {
            Console.Write("Enter Aadhaar: ");
            string ad = Console.ReadLine();

            ShowTable("Students", $"AadharNo='{ad}'");
        }


        // ---------------- INSERT ----------------

        static void InsertStudent()
        {
            Console.WriteLine("---- NEW ADMISSION ----");
            ShowRooms();

            if (!Confirm("Do you like the rooms"))
            {
                Console.WriteLine("Thank you for visiting us!");
                return;
            }

            string roomCode;
            int roomNo;

            while (true)
            {
                Console.Write("Enter Room Number you prefer: ");
                if (!int.TryParse(Console.ReadLine(), out roomNo))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }

                roomCode = GetRoomCodeByNumber(roomNo);

                if (roomCode == null)
                {
                    Console.WriteLine("Invalid room number! Try again.");
                    continue;
                }

                if (!IsRoomAvailable(roomCode))
                {
                    Console.WriteLine("Room is FULL. Choose another room.");
                    continue;
                }

                break;
            }

            decimal price = GetRoomPrice(roomCode);
            Console.WriteLine("Room Price: " + price);

            if (!Confirm("Are you ok with this room price"))
                return;

            Console.Write("Name: ");
            string name = Console.ReadLine();

            string mobile = ValidMobile();
            string aadhar = ValidAadhar();

            Console.Write("Address: ");
            string addr = Console.ReadLine();

            if (!Confirm("Confirm join")) return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    // Double check capacity INSIDE transaction
                    SqlCommand check = new SqlCommand(@"
                    SELECT r.Capacity, ISNULL(COUNT(s.StuCode),0) AS Total
                    FROM Rooms r
                    LEFT JOIN Students s 
                        ON r.RoomCode = s.RoomCode AND s.IsActive = 1
                    WHERE r.RoomCode = @room
                    GROUP BY r.Capacity", con, tr);

                    check.Parameters.AddWithValue("@room", roomCode);
                    SqlDataReader dr = check.ExecuteReader();

                    if (!dr.Read())
                    {
                        Console.WriteLine("Room not found!");
                        tr.Rollback();
                        return;
                    }

                    int cap = Convert.ToInt32(dr["Capacity"]);
                    int tot = Convert.ToInt32(dr["Total"]);
                    dr.Close();

                    if (tot >= cap)
                    {
                        Console.WriteLine("Room is FULL. Try another room.");
                        tr.Rollback();
                        return;
                    }

                    // Insert student
                    SqlCommand insert = new SqlCommand(@"
                INSERT INTO Students
                (StuCode,FullName,MobileNo,AadharNo,Residence,RoomCode,FeeAmount,PaidStatus,FeeMonth,FeeYear)
                VALUES(@c,@n,@m,@a,@r,@room,@f,0,DATENAME(MONTH,GETDATE()),YEAR(GETDATE()))", con, tr);

                    insert.Parameters.AddWithValue("@c", GenerateCode());
                    insert.Parameters.AddWithValue("@n", name);
                    insert.Parameters.AddWithValue("@m", mobile);
                    insert.Parameters.AddWithValue("@a", aadhar);
                    insert.Parameters.AddWithValue("@r", addr);
                    insert.Parameters.AddWithValue("@room", roomCode);
                    insert.Parameters.AddWithValue("@f", price);

                    insert.ExecuteNonQuery();

                  
                    tr.Commit();
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }

            Console.WriteLine("Student Inserted Successfully!");
            AskDisplay("Students");
        }
        // ---------------- UPDATE ----------------
        static void UpdateFee()
        {
            Console.Write("StuCode: ");
            string id = Console.ReadLine();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cm = new SqlCommand(
                    "UPDATE Students SET PaidStatus=1 WHERE StuCode=@i", con);
                cm.Parameters.AddWithValue("@i", id);
                con.Open();
                int r = cm.ExecuteNonQuery();
                Console.WriteLine(r > 0 ? "Updated" : "Invalid ID");
            }

            AskDisplay("Students");
        }

        // ---------------- SEARCH ----------------
        static void SearchStudent()
        {
            Console.Write("StuCode: ");
            string id = Console.ReadLine();
            ShowTable("Students", "StuCode='" + id + "'");
        }

        // ---------------- DELETE ----------------
        static void SoftDelete()
        {
            Console.Write("StuCode: ");
            string id = Console.ReadLine();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cm = new SqlCommand(
                    "UPDATE Students SET IsActive=0 WHERE StuCode=@i", con);
                cm.Parameters.AddWithValue("@i", id);
                con.Open();
                cm.ExecuteNonQuery();
            }

            AskDisplay("Students");
        }

        static void HardDelete()
        {
            Console.Write("StuCode: ");
            string id = Console.ReadLine();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"DELETE FROM Students 
                     WHERE StuCode=@i AND IsActive=1";

                SqlCommand cm = new SqlCommand(q, con);
                cm.Parameters.AddWithValue("@i", id);

                con.Open();
                int rows = cm.ExecuteNonQuery();

                if (rows > 0)
                    Console.WriteLine("Student vacated. Room is now available.");
                else
                    Console.WriteLine("Student not found or already deleted.");
            }

            AskDisplay("Students");
        }


    }
}