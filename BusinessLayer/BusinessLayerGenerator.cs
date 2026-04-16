using ConsoleApp4.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.BusinessLayer
{

        class clsMembers
        {

            public static string GetFunsDefsWithPK(List<clsColumns> members) {
                string s = "";
                for (int i = 0; i < members.Count; i++) {
                    s += "this." + members[i].Name + ",";
                }
                return s.Substring(0, s.Length - 1);
            }
            public static string GetFunsDefs(List<clsColumns> members)
            {
                string s = "";
                for (int i = 0; i < members.Count; i++)
                {
                    if (!members[i].IsPK)
                    s += "this." + members[i].Name + ",";
                }
                return s.Substring(0, s.Length - 1);
            }
        public static string SetContactInfo(List<clsColumns> members)
        {

            string s = "";
            for (int i = 0; i < members.Count; i++)
            {
                if (!members[i].IsPK)
                s += members[i].DataType + " " + members[i].Name + "=" + clsColumns.CheckDataType(members[i].DataType) + ";" + "    ";
            }
            return s;
        }
        public static string GetContactInfoRef(List<clsColumns> members)
        {
            string s = "";
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].IsPK)
                    s += members[i].Name + ",";
                else
                    s += "ref " + members[i].Name + ",";
            }
            return s.Substring(0, s.Length - 1);
        }
    }


        internal class BusinessLayerGenerator
        {
            public string tableSingleName { get; set; }
        public string tableName { get; set; }
            public List<clsColumns> members;
        

            public BusinessLayerGenerator(string TableName ,string TableSingleName , List<clsColumns> Members) { 
            
            tableSingleName = TableSingleName;
                members = Members;
            tableName = TableName;
            }
            public void GetBusinessLayer()
            {
            Console.WriteLine($@"using System;
using System.Data;
using {tableSingleName}sDataAccessLayer;

namespace {tableSingleName}sBusinessLayer{{");
            Console.WriteLine(GetMembersDef());
            Console.WriteLine(AddFunction());
            Console.WriteLine(UpdateFunction());
            Console.WriteLine(FindFunction());
            Console.WriteLine(SaveFunction());
            Console.WriteLine(GetAllFunction());
            Console.WriteLine(DeleteFunction());
            Console.WriteLine(IsExistFinction());
            Console.WriteLine("}" + "\n" + "}");
            
            }
            private string GetMembersDef()
            {
                string s = $@"public class cls{tableSingleName} {{" + "\n\n";
                s += "        public enum enMode { AddNew = 0, Update = 1 };\r\n        public enMode Mode = enMode.AddNew;\n\n";
                for (int i = 0; i < members.Count; i++)
                {
                    s += "public " + members[i].DataType + " " + members[i].Name + "{ set; get; }" + "\n";
                }
                
                s += "\n\n" + $@"public cls{tableSingleName}() {{";
            s += "\n";
                for (int i = 0; i < members.Count; i++)
                {
                    s += "this." + members[i].Name + " = " + clsColumns.CheckDataType(members[i].DataType) + ";" + "\n";

                }
                s += "Mode = enMode.AddNew; \n } \n\n";
                s += $@"public cls{tableSingleName}({clsColumns.GetFunctionDifinetionWithPK(members)}) {{";
            s += "\n";
                for (int i = 0; i < members.Count; i++)
                {
                    s += "this." + members[i].Name + " = " + members[i].Name + ";" + "\n";
                }
                return s + "Mode = enMode.Update;}\n\n";

            }

            private string AddFunction()
            {
            string s = "";
            s += $@"private bool _AddNew{tableSingleName}(){{";
            s += "\n";
                s+= $@"this.{clsColumns.GetPK(members)} = cls{tableSingleName}DataAccess.AddNew{tableSingleName}({clsMembers.GetFunsDefs(members)});";
            s += "\n" + $@"return (this.{clsColumns.GetPK(members)} != -1);}}" + "\n\n";
            return s;
            }

        private string UpdateFunction()
        {
            string s = "";
            s += $@"private bool _Update{tableSingleName}(){{";
            s += "\n";
            s += $@"return cls{tableSingleName}DataAccess.Update{tableSingleName}({clsMembers.GetFunsDefsWithPK(members)});";
            s += "\n" + "}";
            return s;
        }
        private string FindFunction()
        {
            string s = $@"public static cls{tableSingleName} Find(int {clsColumns.GetPK(members)}) {{" + "\n\n";
            s += $@"{clsMembers.SetContactInfo(members)}" + "\n";
            s += $@"if(cls{tableSingleName}DataAccess.Get{tableSingleName}InfoByID({clsMembers.GetContactInfoRef(members)}))" + "\n";
            s += $@"return new cls{tableSingleName} ({clsColumns.GetPK(members)},{clsColumns.GetFunctionDifinetionWithoutDataType(members)});" + "\n";
            s += "else" + "\n" + "return null;" + "\n" + "}";
            return s;
        }
         
        private string SaveFunction()
        {
            string s = "\n" +  $@"public bool Save(){{
            

            switch  (Mode)
            {{
                case enMode.AddNew:
                    if (_AddNew{tableSingleName}())
                    {{

                        Mode = enMode.Update;
                        return true;
                    }}
                    else
                    {{
                        return false;
                    }}

                case enMode.Update:

                    return _Update{tableSingleName}();

            }}




            return false;
        }}";
            return s;
        }
        private string GetAllFunction()
        {
            string s = $@" public static DataTable GetAll{tableName}()
        {{
            return cls{tableSingleName}DataAccess.GetAll{tableName}();

        }}";
            return s;
        }
        private string DeleteFunction()
        {
            string s = $@"public static bool Delete{tableSingleName}(int {clsColumns.GetPK(members)})
        {{
           return  cls{tableSingleName}DataAccess.Delete{tableSingleName}({clsColumns.GetPK(members)});
        }}";
            return s;
        }
        private string IsExistFinction()
        {
            string s = $@"        public static bool is{tableSingleName}Exist(int ID)
        {{
            return cls{tableSingleName}DataAccess.Is{tableSingleName}Exist(ID);
        }}";
            return s;
        }
        }
    }
