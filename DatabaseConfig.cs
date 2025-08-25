using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace Project
{
    public static class DatabaseConfig
    {
       public static string ConnectionString = "Data Source=MALAK; Initial Catalog = CompanyDB_ADO; Integrated Security = True; Trust Server Certificate = True; ";
    }

}
