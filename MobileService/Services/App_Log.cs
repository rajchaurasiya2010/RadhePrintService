using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using INSTA.DAL;

namespace MobileService.Services
{
    public class App_Log
    {
     
        public void Insert_Log(string Request, string Response, string UserName, string Type)
        {
            DBUtility objDBUtility = new DBUtility();
            if (Request !=null)
                objDBUtility.AddParameters("@Request ", DBUtilDBType.Varchar, DBUtilDirection.In, 8000, Request);
            if (Response != null)
                objDBUtility.AddParameters("@Response ", DBUtilDBType.Text, DBUtilDirection.In, 8000, Response);
            if (UserName != null)
                objDBUtility.AddParameters("@UserName ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, UserName);
            if (Type != null)
                objDBUtility.AddParameters("@Type ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, Type);
            objDBUtility.Execute_StoreProc("RIA_INSERT_APP_LOG");
        }
    }
}