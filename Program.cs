using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
namespace CslContacts
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;User Id=sa;Password=123456;";
        
        static void PrintAllContacts()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select * from Contacts";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while(reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void PrintAllContactsWithFirstName(string FirstName)
        {
            SqlConnection connection = new SqlConnection(connectionString);

            string query = "select * from Contacts where FirstName = @FirstName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void PrintAllContactsWithFirstNameAndCountry(string FirstName, int CountryID)
        {
            SqlConnection connection = new SqlConnection(connectionString);

            string query = "select * from Contacts where FirstName = @FirstName and CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void SearchContactsStartsWith(string StartsWith)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select * from Contacts where FirstName like '' + @StartsWith + '%'";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StartsWith", StartsWith);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception Ex) 
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
        }

        static void SearchContactsEndsWith(string EndsWith)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select * from Contacts where FirstName like '%' + @EndsWith + ''";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EndsWith", EndsWith);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
        }

        static void SearchContactsContains(string Contains)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select * from Contacts where FirstName like '%' + @Contains + '%'";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Contains", Contains);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];

                    Console.WriteLine($"Contact ID: {contactID}");
                    Console.WriteLine($"FirstName: {firstName}");
                    Console.WriteLine($"LastName: {lastName}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine($"Phone: {phone}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"Country ID: {countryID}");
                    Console.WriteLine();
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
        }

        static string GetFirstName(int ContactID)
        {
            string FirstName = "";
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select FirstName from Contacts where ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if(result != null)
                {
                    FirstName = result.ToString();
                }
                else
                {
                    FirstName = "";
                }
                connection.Close();
            }
            catch(Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
            return  FirstName;
        }

        public struct stContact
        {
            public int  ID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
            public int CountryID { get; set; }
        }

        static bool FindContactByID(int ContactID, ref stContact ContactInfo)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "select * from Contacts where ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    IsFound = true;

                    ContactInfo.ID = (int)reader["ContactID"];
                    ContactInfo.FirstName = (string)reader["FirstName"];
                    ContactInfo.LastName = (string)reader["LastName"];
                    ContactInfo.Phone = (string)reader["Phone"];
                    ContactInfo.Email = (string)reader["Email"];
                    ContactInfo.Address = (string)reader["Address"];
                    ContactInfo.CountryID = (int)reader["CountryID"];

                }
                else 
                {
                    IsFound = false;
                }
                reader.Close();
                connection.Close();

            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
            return IsFound;
        }

        static void AddContact(ref stContact ContactInfo)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"insert into Contacts (FirstName, LastName, Email,
            Phone, Address, CountryID)
            Values (@FirstName, @LastName, @Email, @Phone, @Address, @CountryID)";

            SqlCommand command = new SqlCommand( query, connection);
            command.Parameters.AddWithValue("@FirstName", ContactInfo.FirstName);
            command.Parameters.AddWithValue("@LastName", ContactInfo.LastName);
            command.Parameters.AddWithValue("@Email", ContactInfo.Email);
            command.Parameters.AddWithValue("@Phone", ContactInfo.Phone);
            command.Parameters.AddWithValue("@Address", ContactInfo.Address);
            command.Parameters.AddWithValue("@CountryID", ContactInfo.CountryID);
            try
            {
                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                if(rowsAffected > 0)
                {
                    Console.WriteLine("Contact inserted successfully !");
                }
                else
                {
                    Console.WriteLine("insertion failed");
                }
                connection.Close();
            }
            catch(Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
        }

        static void AddContactAndGetID(ref stContact ContactInfo)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"insert into Contacts (FirstName, LastName, Email,
            Phone, Address, CountryID)
            Values (@FirstName, @LastName, @Email, @Phone, @Address, @CountryID)
            select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", ContactInfo.FirstName);
            command.Parameters.AddWithValue("@LastName", ContactInfo.LastName);
            command.Parameters.AddWithValue("@Email", ContactInfo.Email);
            command.Parameters.AddWithValue("@Phone", ContactInfo.Phone);
            command.Parameters.AddWithValue("@Address", ContactInfo.Address);
            command.Parameters.AddWithValue("@CountryID", ContactInfo.CountryID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                int rowsAffected = command.ExecuteNonQuery();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    Console.WriteLine($"Newly inserted ID: {InsertedID}");
                }
                else
                {
                    Console.WriteLine("failed to retreive the inserted ID");
                }
                connection.Close();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);
            }
        }

        static void UpdateContact(int ContactID, stContact ContactInfo)
        {
            SqlConnection connection = new SqlConnection(connectionString);

            string query = @"Update Contacts
                            set FirstName = @FirstName,
                                LastName = @LastName,
                                Email = @Email,
                                Phone = @Phone,
                                Address = @Address,
                                CountryID = @CountryID
                                where ContactID = @ContactID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ContactID", ContactID);
            command.Parameters.AddWithValue("@FirstName", ContactInfo.FirstName);
            command.Parameters.AddWithValue("@LastName", ContactInfo.LastName);
            command.Parameters.AddWithValue("@Email", ContactInfo.Email);
            command.Parameters.AddWithValue("@Phone", ContactInfo.Phone);
            command.Parameters.AddWithValue("@Address", ContactInfo.Address);
            command.Parameters.AddWithValue("@CountryID", ContactInfo.CountryID);

            try 
            {
                connection.Open();
                int AffectedRows = command.ExecuteNonQuery();
                if(AffectedRows > 0)
                {
                    Console.WriteLine("Record Updated Successfully!\n");
                }
                else
                {
                    Console.WriteLine("Updating failed\n");
                }
                connection.Close();
            }
            catch(Exception E)
            {
                Console.WriteLine("Error: " + E.Message);
            }
        }

        static void DeleteContact(int ContactID)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"delete Contacts where ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);
            try
            {
                connection.Open();
                int AffectedRows = command.ExecuteNonQuery();
                if(AffectedRows > 0)
                {
                    Console.WriteLine("Record Deleted Successully.");
                }
                else
                {
                    Console.WriteLine("Deleting Failed.");
                }
                connection.Close();
            }
            catch(Exception E)
            {
                Console.WriteLine(E.Message);
            }
        }

        static void DeleteContacts(string ContactIDs)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"delete Contacts where ContactID in (" + ContactIDs + ")";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                int AffectedRows = command.ExecuteNonQuery();
                if(AffectedRows > 0)
                {
                    Console.WriteLine("Contacts Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Deleting Failed.");
                }
            }
            catch(Exception E)
            {
                Console.WriteLine(E.Message);
            }
        }
        static void Main(string[] args) 
        {
            //PrintAllContacts();
            //PrintAllContactsWithFirstName("Jane");
            //PrintAllContactsWithFirstNameAndCountry("Jane", 1);
            //Console.WriteLine("-------------Contacts starting with J");
            //SearchContactsStartsWith("J");
            //Console.WriteLine("-------------Contacts ending with hn");
            //SearchContactsEndsWith("hn");
            //Console.WriteLine("-------------Contacts containg  o");
            //SearchContactsContains("o");

            //stContact Contact = new stContact();
            //if(FindContactByID(1, ref Contact))
            //{
                //Console.WriteLine($"\nID: {Contact.ID}");
                //Console.WriteLine($"Name: {Contact.FirstName} {Contact.LastName}");
            //}
            //stContact ContactToAdd = new stContact();
            stContact NewContact = new stContact
            {
                FirstName = "Mohammed",
                LastName = "AbuHadhood",
                Email = "medabouhadhood@gmail.com",
                Phone = "826565479",
                Address = "St Med El Khames Strandfort Germany",
                CountryID = 3,
            };
            //ContactToAdd.FirstName = "Mohammed";
            //ContactToAdd.LastName = "AbuHadhood";
            //ContactToAdd.Email = "medabouhadhood@gmail.com";
            //ContactToAdd.Phone = "826565479";
            //ContactToAdd.Address = "St Med El Khames Strandfort Germany";
            //ContactToAdd.CountryID = 3;

            //AddContact(ref ContactToAdd);
            //UpdateContact(1, NewContact);
            //DeleteContact(1008);
            DeleteContacts("2,5,6");
            
            Console.ReadKey();
        }
    }
}
