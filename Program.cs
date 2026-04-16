using ConsoleApp4.BusinessLayer;
using ConsoleApp4.DataLayer;
using System;
using System.Collections.Generic;

namespace ConsoleApp4
{

    internal class Program
    {
        public static void MainMenu()
        {
            Console.WriteLine("       Welcome To My Code Generator        ");
            Console.WriteLine("\n\n       How Many Columns You Want?          ");
            int NumberOfColumns;
            int.TryParse(Console.ReadLine(), out NumberOfColumns);
            GetColumns(NumberOfColumns);

        }
        public static clsColumns Clmn(string Name, string DataType, bool isPK = false, bool isNull = false)
        {
            clsColumns Column = new clsColumns();
            Column.Name = Name;
            Column.DataType = DataType;
            Column.IsPK = isPK;
            Column.IsNull = isNull;
            return Column;
        }
        public static void GetColumns(int numberOfColumns)
        {
            List<clsColumns> columns = new List<clsColumns>();

            for (int i = 0; i < numberOfColumns; i++)
            {
                Console.WriteLine("Enter Column Name:");
                string name = Console.ReadLine();

                Console.WriteLine("Enter Data Type:");
                string dataType = Console.ReadLine();

                Console.WriteLine("Is Primary Key? (true/false):");
                bool isPK;
                while (!bool.TryParse(Console.ReadLine(), out isPK))
                    Console.WriteLine("Invalid input, enter true or false:");

                Console.WriteLine("Is Nullable? (true/false):");
                bool isNullable;
                while (!bool.TryParse(Console.ReadLine(), out isNullable))
                    Console.WriteLine("Invalid input, enter true or false:");


                columns.Add(Clmn(name, dataType, isPK, isNullable));
            }
            GetDataAndBusinessLayer(columns);

        }
        public static void GetDataAndBusinessLayer(List<clsColumns> Columns)
        {
            Console.WriteLine("Now Write Table Name");
            string TableName = Console.ReadLine();
            Console.WriteLine("Write TableSingle Name");
            string TableSingleName = Console.ReadLine();
            Console.WriteLine("Database Name");
            string DatabaseName = Console.ReadLine();
            Console.WriteLine("UserName");
            string UserName = Console.ReadLine();
            Console.WriteLine("Password");
            string Password = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("***********DataLayer************\n\n\n");
            DataLayerGenerator D = new DataLayerGenerator(TableName, TableSingleName, Columns, DatabaseName, UserName, Password);
            D.GetDataLayer();
            Console.WriteLine("Press any Key to show Business Layer: ");
            string X = Console.ReadLine();
            Console.WriteLine("\n\n\n***********BusinessLayer************\n\n\n);");
            BusinessLayerGenerator B = new BusinessLayerGenerator(TableName, TableSingleName, Columns);
            B.GetBusinessLayer();

        }
        static void Main(string[] args)
        {

            MainMenu();

            Console.ReadKey();
        }
    }
}
