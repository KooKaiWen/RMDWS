
using Microsoft.Data.SqlClient;
using RMDWSDesktop.Models;
using System;
using System.Windows.Forms;

namespace RMDWSDesktop.Services
{
    public class LoginService
    {

        public LoginModel AuthenticateUser(string connStr, string userID, string userPassword)
        {

            LoginModel loginModel;
            loginModel = new LoginModel();

            try
            {
                //MessageBox.Show(connStr);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT * FROM [User]";
                    sql += " " + $"WHERE UserID='{userID}' AND UserPassword='{userPassword}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {

                        //isValid = true;
                        //
                        if (!dr["UserID"].Equals(DBNull.Value))
                        {
                            loginModel.userID = dr["UserID"].ToString();
                        }

                        if (!dr["UserName"].Equals(DBNull.Value))
                        {
                            loginModel.userName = dr["UserName"].ToString();
                        }

                        if (!dr["UserType"].Equals(DBNull.Value))
                        {
                            loginModel.userType = dr["UserType"].ToString();
                        }


                        if (!dr["UserPassword"].Equals(DBNull.Value))
                        {
                            loginModel.userPassword = dr["UserPassword"].ToString();
                        }
                    }

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return loginModel;

        }
    }
}
