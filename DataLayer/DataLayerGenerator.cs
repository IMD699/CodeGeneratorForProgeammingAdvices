using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;



/*
 
 string FirstName, string LastName,
            string Email, string Phone, string Address, 
            DateTime DateOfBirth, int CountryID,string ImagePath
 
 */
namespace ConsoleApp4.DataLayer
{
    class clsColumns
    {

        
        public string Name;
        public string DataType;
        public bool IsPK = false;
        public bool IsNull = false;

        public static string GetFunctionDifinetion(List <clsColumns> columns)
        {
            
            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].IsPK == false)
                {
                    m += columns[i].DataType + " " + columns[i].Name + ",";
                }
                
            }
            return m.Substring(0 , m.Length-1);
        }
        public static string GetFunctionDifinetionWithPK(List<clsColumns> columns)
        {

            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {

                    m += columns[i].DataType + " " + columns[i].Name + ",";
                

            }
            return m.Substring(0, m.Length - 1);
        }
        public static string GetFunctionDifinetionWithRef(List<clsColumns> columns)
        {
            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].IsPK == false)
                {
                    m +="ref " + columns[i].DataType + " " + columns[i].Name + ",";
                }
                else
                {
                    m += columns[i].DataType + " " + columns[i].Name + ",";
                }
            }
            return m.Substring(0, m.Length - 1);
        
    }
        public static string GetFunctionDifinetionWithoutDataType(List<clsColumns> columns)
        {
            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].IsPK == false)
                {
                    m += columns[i].Name + ",";
                }

            }

            return m.Substring(0, m.Length - 1);
        }
        public static string GetFunctionDifinetionWithAt(List<clsColumns> columns)
        {
            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if(columns[i].IsPK == false)
                {
                    m += "@" + columns[i].Name + ",";
                }
                
            }

            return m.Substring(0, m.Length - 1);
        }
        public static string GetPK(List<clsColumns> columns)
        {
            string S = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].IsPK)
                {
                    S += columns[i].Name;
                }
            }
            return S;
        }
        public static string Command(List<clsColumns> columns)
        {
            string S = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].IsPK == false)
                {
                    if (columns[i].IsNull == true)
                    {
                        S += "if(" + columns[i].Name + "!=null) \n"
                            + $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", {columns[i].Name});" + "\n"

                        + "else \n" + $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", System.DBNull.Value);" + "\n";
                    }
                    else
                    {
                        S += $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", {columns[i].Name});" + "\n";
                    }

                }
            }
            return S;
        }
        public static string CheckDataType(string DataType)
        {
            if (DataType == "string")
                return $@"""""";
            if (DataType == "DateTime")
                return "DateTime.Today";
            if (DataType == "char")
                return "''";
            if (DataType == "bool")
                return "false";


            return "-1";
          
        }
        public static string GetRecordInfo(List<clsColumns> columns)
        {
            string m = "";
            for (int i = 0; i < columns.Count; i++)
            {
               
                if (!columns[i].IsNull && !columns[i].IsPK)
                {
                    m += $@"{columns[i].Name} = ({columns[i].DataType})reader[""{columns[i].Name}""];" + "\n";
                }
                else if (columns[i].IsNull && !columns[i].IsPK)
                {
                    m += $@"if (reader[""{columns[i].Name}""] != DBNull.Value) {{ {columns[i].Name} = ({columns[i].DataType})reader[""{columns[i].Name}""]; }} else {{ {columns[i].Name} = {CheckDataType(columns[i].DataType)}; }}" + "\n";
                }
            }
            return m;
        }
        public static string CommandWithPK(List<clsColumns> columns)
        {
            string S = "";
            for (int i = 0; i < columns.Count; i++)
            {
                if (true)
                {
                    if (columns[i].IsNull == true)
                    {
                        S += "if(" +  columns[i].Name + "!=null) \n"
                            + $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", {columns[i].Name});" + "\n"

                        + "else \n" + $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", System.DBNull.Value);" + "\n";
                    }
                    else
                    {
                        S += $@"command.Parameters.AddWithValue(""@{columns[i].Name}"", {columns[i].Name});" + "\n";
                    }

                }
            }
            return S;
        }
        public static string GetUpdateQuery(List<clsColumns> columns , string TableName)
        {
            string S = $@"Update {TableName} set ";
            for (int i = 0; i < columns.Count; i++) {
                if (!columns[i].IsPK)
                S += $@"{columns[i].Name} = @{columns[i].Name},";
            }
            S = S.Substring(0 , S.Length - 1);
            S += $@" where {GetPK(columns)} = @{GetPK(columns)}";
            return S;
        }
    }

    internal class DataLayerGenerator
    {
        public string tableName { get; set; }
        public string tableSingleName { get; set; }
        public List<clsColumns> columns;
        public string databaseName { get; set; }
        public string userID { get; set; }
        public string password { get; set; }

       
        public DataLayerGenerator(string tableName , string tableSingleName , List<clsColumns> columns, string databaseName , string userID  , string password)
        {
            this.tableName = tableName;
            this.tableSingleName = tableSingleName;
            this.columns = columns;
            this.databaseName = databaseName;
            this.userID = userID;
            this.password = password;
        }
        public void GetDataLayer()
        {
            Console.WriteLine("using System;" + "\n" + "using System.Data;" + "\n" + "using System.Data.SqlClient;" + "\n" + "\n" +
                $@"namespace {tableName}DataAccessLayer" + "\n" + "{" + "\n" + $@"   public class cls{tableSingleName}DataAccess" + "\n" + "{" );
            Console.WriteLine(AddFunction());
            Console.WriteLine(UpdateFunction());
            Console.WriteLine(DeleteFunction());
            Console.WriteLine(GetFunction());
            Console.WriteLine(SearchFunction());
            Console.WriteLine(GetInfoByID());
            Console.WriteLine("}" + "\n" + "}");
        }
        
        private string AddFunction( )
        {
            return $@"
public static int AddNew{this.tableSingleName}({clsColumns.GetFunctionDifinetion(this.columns)})
{"{"}
 int {clsColumns.GetPK(columns)} = -1;
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @""INSERT INTO {this.tableName} ({clsColumns.GetFunctionDifinetionWithoutDataType(this.columns)})
                             VALUES ({clsColumns.GetFunctionDifinetionWithAt(this.columns)});
                             SELECT SCOPE_IDENTITY();"";
SqlCommand command = new SqlCommand(query, connection); 
              {clsColumns.Command(this.columns)}

            try
            {{
                connection.Open();

                object result = command.ExecuteScalar();
            

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {{
                    {clsColumns.GetPK(this.columns)} = insertedID;
                }}
            }}

            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
               
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


            return {clsColumns.GetPK(this.columns)};
        }}


                ";
        }


        private string UpdateFunction()
        {
            return $@" 
public static bool Update{this.tableSingleName}(int {clsColumns.GetPK(this.columns)} ,{clsColumns.GetFunctionDifinetion(this.columns)})
{"{"}
 int rowsAffected = 0;
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @""{clsColumns.GetUpdateQuery(this.columns , this.tableName)}"";
SqlCommand command = new SqlCommand(query, connection); 
              {clsColumns.CommandWithPK(this.columns)}

            try
            {{
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            


            }}

            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
               return false;
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


             return (rowsAffected > 0);;
        }}


                ";
        }



        private string GetFunction()
        {
            return $@"
public static DataTable GetAll{this.tableName}()
{"{"}
  DataTable dt = new DataTable();
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @""SELECT * FROM {this.tableName};
                             SELECT SCOPE_IDENTITY();"";
SqlCommand command = new SqlCommand(query, connection); 
              

            try
            {{
                connection.Open();

                 SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {{
                    dt.Load(reader);
                }}

                reader.Close();

            }}

            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
               
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


            return dt;
        }}


                ";
        }


        private string DeleteFunction()
        {
            return $@"
public static bool Delete{this.tableSingleName}(int {clsColumns.GetPK(this.columns)})
{"{"}
  int rowsAffected = 0;
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @""Delete {this.tableName} where {clsColumns.GetPK(this.columns)} = @{clsColumns.GetPK(this.columns)}"";
                             
SqlCommand command = new SqlCommand(query, connection); 
              

            command.Parameters.AddWithValue(""@{clsColumns.GetPK(this.columns)}"", {clsColumns.GetPK(this.columns)});

            try
            {{
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
}}
            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
               
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


            return (rowsAffected > 0);
        }}


                ";
        }


        private string SearchFunction()
        {
            return $@" 
public static bool Is{this.tableSingleName}Exist(int {clsColumns.GetPK(this.columns)})
{"{"}
  bool isFound = false;
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = ""SELECT Found=1 FROM {this.tableName} WHERE {clsColumns.GetPK(this.columns)} = @{clsColumns.GetPK(this.columns)}"";
                             
SqlCommand command = new SqlCommand(query, connection); 
              

            command.Parameters.AddWithValue(""@{clsColumns.GetPK(this.columns)}"", {clsColumns.GetPK(this.columns)});

            try
            {{
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
}}
            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
                 isFound = false;
               
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


            return isFound;
        }}


                ";
        }

        private string GetInfoByID()
        {
            return $@" 
public static bool Get{tableSingleName}InfoByID({clsColumns.GetFunctionDifinetionWithRef(columns)})
{"{"}
  bool isFound = false;
string ConnectionString = ""Server=.;Database={this.databaseName};User Id={this.userID};Password={this.password};"";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = ""SELECT * FROM {this.tableName} WHERE {clsColumns.GetPK(this.columns)} = @{clsColumns.GetPK(this.columns)}"";
                             
SqlCommand command = new SqlCommand(query, connection); 
              

            command.Parameters.AddWithValue(""@{clsColumns.GetPK(this.columns)}"", {clsColumns.GetPK(this.columns)});

            try
            {{
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
if(reader.Read()){{
                isFound = true;
                {clsColumns.GetRecordInfo(columns)}
                
}}
else{{
isFound = false;
}}
reader.Close();
}}
            catch (Exception ex)
            {{
                //Console.WriteLine(""Error: "" + ex.Message);
                 isFound = false;
               
            }}

            finally 
            {{ 
                connection.Close(); 
            }}


            return isFound;
        }}


                ";
        }

    }
}
