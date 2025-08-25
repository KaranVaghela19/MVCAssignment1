using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using MVCAssignment1.Models;
using System.Data;

namespace MVCAssignment1.Controllers
{
    public class HomeController : Controller
    {

        String str = ConfigurationManager.ConnectionStrings["myConn"].ConnectionString.ToString();
        public ActionResult Index()
        {
            ViewBag.CountryList = GetCountries()
           .Select(c => new SelectListItem
             {
                 Value = c.CountryId.ToString(),
                 Text = c.CountryName
             }).ToList();

            return View(new Customer());
           
        }

        public List<Country> GetCountries()
        {
            List<Country> list = new List<Country>();
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("SELECT CountryId, CountryName FROM Country", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new Country
                    {
                        CountryId = (int)rdr["CountryId"],
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }
            return list;
        }
        
        public JsonResult GetCities(int countryId)
        {
            List<City> list = new List<City>();
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("SELECT CityId, CityName FROM City WHERE CountryId=@CountryId", con);
                cmd.Parameters.AddWithValue("@CountryId", countryId);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new City
                    {
                        CityId = (int)rdr["CityId"],
                        CityName = rdr["CityName"].ToString(),
                        CountryId = countryId
                    });
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // Insert Customer
        [HttpPost]
        public ActionResult SaveCustomers(Customer customer)
        {
            if (ModelState.IsValid)
            {
                using(SqlConnection con = new SqlConnection(str))
                {
                    using (SqlCommand cmd = new SqlCommand("pc_SaveCustomers", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FirstnName", customer.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                        cmd.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                        cmd.Parameters.AddWithValue("@CountryId ", customer.CountryId);
                        cmd.Parameters.AddWithValue("@CityId", customer.CityId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    TempData["SuccessMessage"] = "Customer saved successfully!";
                    return RedirectToAction("Index");
                }
            }
            return View("Index");
        }

        // Search Customer
        public JsonResult SearchCustomers(int? Id, string FirstName, string LastName, int? CountryId, string CityIds)
        {
            List<object> list = new List<object>();
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("sp_SearchCustomers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", (object)Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CountryId", (object)CountryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CityIds", (object)CityIds ?? DBNull.Value);

                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new
                    {
                        id = (int)rdr["CustomerId"],   // key field MUST be "id" by default
                        CustomerId = (int)rdr["CustomerId"],
                        FullName = rdr["FullName"].ToString(),
                        CityName = rdr["CityName"].ToString(),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }

            int totalRecords = list.Count;
            int totalPages = 1;
            int currentPage = 1;

            var jsonData = new
            {
                total = totalPages,
                page = currentPage,
                records = totalRecords,
                rows = list
            };

            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }



        //Delete Customer
        [HttpPost]
        public JsonResult DeleteCustomer(int id)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteCustomer", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { success = true });
        }

        //Get Customer By ID
        public JsonResult GetCustomer(int id)
        {
            Customer customer = null;
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", id);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    customer = new Customer
                    {
                        CustomerId = (int)rdr["CustomerId"],
                        FirstName = rdr["FirstName"].ToString(),
                        LastName = rdr["LastName"].ToString(),
                        PhoneNumber = rdr["PhoneNumber"].ToString(),
                        CountryId = (int)rdr["CountryId"],
                        CityId = (int)rdr["CityId"]
                    };
                }
            }
            return Json(customer, JsonRequestBehavior.AllowGet);
        }

        //Update Customer
        [HttpPost]
        public JsonResult UpdateCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateCustomer", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                cmd.Parameters.AddWithValue("@CountryId", customer.CountryId);
                cmd.Parameters.AddWithValue("@CityId", customer.CityId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { success = true });
        }
        public JsonResult GetCountriesJson()
        {
            var countries = GetCountries()
                .Select(c => new { c.CountryId, c.CountryName }) // anonymous objects
                .ToList();

            return Json(countries, JsonRequestBehavior.AllowGet);
        }


    }
}
       
    