using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using INSTA.DAL;
using System.Data;
using System.Data.SqlClient;
using MobileService.Models;
using System.Net;

namespace MobileService.Service
{
    public class SqlDataAccess
    {
        
       
        public static DataSet ExecuteQuery(string Query)
        {
            
            //SHOW_RUNTIMEGRID            
            DBUtility objutility = new DBUtility();
            objutility.AddParameters("@Text", DBUtilDBType.Varchar, DBUtilDirection.In, 5000, Query);
            DataSet ds = objutility.Execute_StoreProc_DataSet("SHOW_RUNTIMEGRID");
            return ds;
        }
     
        
      
    }
}