using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using INSTA.DAL;
using MobileService.Models;
using MobileService.Service;

namespace MobileService.Services
{
    public class LoginService
    {
        public DataTable AuthenticateUser(Request_Login _login)
        {
            try
            {
                DBUtility objDBUtility = new DBUtility();
                DataSet ds;
                if (_login.UserName != null)
                {
                    objDBUtility.AddParameters("@username", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _login.UserName);
                }
                if (_login.Password != null)
                {
                    objDBUtility.AddParameters("@password", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _login.Password);
                }
                ds = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_VALIDATE_USER");

                return ds.Tables[0];
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }
        
    }
}