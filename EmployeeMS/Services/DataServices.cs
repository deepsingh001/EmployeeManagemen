using EmployeeMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web.Mvc;
using System.Drawing.Printing;
using System.Drawing;
using System.Web.UI.WebControls;

namespace EmployeeMS.Services
{
    public class DataServices
    {
        private readonly SqlConnection conn;

        public DataServices()
        {
           string connn = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            conn = new SqlConnection(connn);
        }

         public Admin GetAdminByCredentials(String name,string password)
        {
            Admin user = null;
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SP_Ragister",conn);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Action", "GetLogin");
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Password", password);
                //cmd.Parameters.AddWithValue("@Designation", Designation);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Admin
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Password = reader["Password"].ToString(),
                        Designation = reader["Designation"].ToString(),

                    };
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return user;
        }

        public bool AddUser(Ragistration modal)
        {
            //bool result = false;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SP_Ragister",conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                string generatedPassword = GenerateRandomPassword(6);

                cmd.Parameters.AddWithValue("@Action", "AddUser");

                cmd.Parameters.AddWithValue("@Id",Convert.ToInt32(modal.Id));
                cmd.Parameters.AddWithValue("@FullName",modal.FullName);
                cmd.Parameters.AddWithValue("@PhoneNumber", modal.PhoneNumber);
                cmd.Parameters.AddWithValue("@Age", modal.Age);
                cmd.Parameters.AddWithValue("@Gender", modal.Gender);
                cmd.Parameters.AddWithValue("@Email", modal.Email);
                cmd.Parameters.AddWithValue("@Password", generatedPassword);
                cmd.Parameters.AddWithValue("@Designation", modal.Designation);
                cmd.Parameters.AddWithValue("@Address", modal.Address);
                cmd.Parameters.AddWithValue("@Status", modal.status);


                int data = cmd.ExecuteNonQuery();
                //return data > 1;
                if (data > 0)
                {                  
                    SendPasswordToEmail(modal.Email, modal.FullName, generatedPassword, "Pending");
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return true;
        }

        public  void SendPasswordToEmail(string email, string username, string password, string status)
        {
            string subject = $"Account Status: {status}";
            string body = GetEmailTemplate(username, status, password);
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(email);
                mail.From = new MailAddress("deepwriting.001@gmail.com");
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential("deepwriting.001@gmail.com", "ymct sbcz dkkf gbre")
                };
                smtp.Send(mail);
                Console.WriteLine("Email sent to: " + email);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email Error: " + ex.Message);
            }
        }
        public string GetEmailTemplate(string fullName, string status, string password)
        {
            string message = $@"
        <html>
        <body style='font-family: Arial, sans-serif;'>
            <div style='max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee;'>
                <h2>Hello {fullName},</h2>
                <p>Your account status is currently: <strong>{status}</strong></p>";

            if (status == "Pending")
            {
                message += "<p>Our team will review your details and notify you once your account is approved.</p>";
            }
            else if (status == "Approved")
            {
                message += $@"
                    <p>Congratulations! Your account has been approved.</p>
                    <h4 style='color: red; font-weight: bold; font-size: 18px; font-family: Arial, sans-serif; margin-bottom: 10px;'>
                                 Login Credentials
                    </h4>
                    <p><strong>Your UserName:</strong> {fullName}</p>
                    <p><strong>Your Password:</strong> {password}</p>
                    <p>Please change your password after logging in.</p>";
            }
            else if (status == "Suspended")
            {
                message += "<p>We regret to inform you that your account has been suspended. Please contact support for details.</p>";
            }

            message += @"
                <br/><br/>
                <p>Regards,<br/>Support Team</p>
            </div>
        </body>
        </html>";

            return message;
        }

        private string GenerateRandomPassword(int length)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            Random rnd = new Random();
            return new string(Enumerable.Repeat(validChars, length)
                                  .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }

        public List<Ragistration> GetUsers()
        {
            List<Ragistration> UserList = new List<Ragistration>();

            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SP_Ragister", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GetUser");

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    Ragistration user = new Ragistration()
                    {
                        Id = Convert.ToInt32(rd["Id"]),
                        FullName = rd["FullName"].ToString(),
                        PhoneNumber = rd["PhoneNumber"].ToString(),
                        Age = Convert.ToInt32(rd["Age"]),
                        Gender = rd["Gender"].ToString(),
                        Email = rd["Email"].ToString(),
                        Password = rd["Password"].ToString(),
                        Designation = rd["Designation"].ToString(),
                        Address = rd["Address"].ToString(),
                        status = Convert.ToInt32(rd["Status"])

                };

                    UserList.Add(user);
                }

                rd.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return UserList;
        }
        public bool UpdateUserStatus(int id, int status)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SP_Ragister", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UpdateStatus");
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Status", status);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool soft_DeleteEmp(int Id)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SP_Ragister", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DeleteEmp");
                cmd.Parameters.AddWithValue("@Id", Id);

                int result =cmd.ExecuteNonQuery();
                return result >= 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
          
        }
    }
}
