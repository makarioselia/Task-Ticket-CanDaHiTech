using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TicketManagement.Models;
using Microsoft.Extensions.Configuration;

namespace TicketManagement.DAL
{
    public class TicketDAL
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        // Constructor with IConfiguration dependency
        public TicketDAL(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _connectionString = _configuration.GetConnectionString("TicketDB");

            // Validate connection string
            if (string.IsNullOrEmpty(_connectionString))
            {
                // Try alternative method
                _connectionString = _configuration["ConnectionStrings:TicketDB"];

                if (string.IsNullOrEmpty(_connectionString))
                {
                    throw new InvalidOperationException(
                        "Connection string 'TicketDB' is not found in configuration. " +
                        "Please check your appsettings.json file.");
                }
            }
        }

        // Insert new ticket
        public int InsertTicket(CustomerTicket ticket)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertTicket", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FullName", ticket.FullName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MobileNumber", ticket.MobileNumber ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", ticket.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IssueTypeID", ticket.IssueTypeID);
                        cmd.Parameters.AddWithValue("@Description", ticket.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Priority", ticket.Priority ?? (object)DBNull.Value);

                        SqlParameter outputParam = new SqlParameter("@TicketID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        return Convert.ToInt32(outputParam.Value);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while inserting ticket: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting ticket: {ex.Message}", ex);
            }
        }

        // Update existing ticket
        public void UpdateTicket(CustomerTicket ticket)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateTicket", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@TicketID", ticket.TicketID);
                        cmd.Parameters.AddWithValue("@FullName", ticket.FullName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MobileNumber", ticket.MobileNumber ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", ticket.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IssueTypeID", ticket.IssueTypeID);
                        cmd.Parameters.AddWithValue("@Description", ticket.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Priority", ticket.Priority ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", ticket.Status ?? (object)DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while updating ticket: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating ticket: {ex.Message}", ex);
            }
        }

        // Get all tickets with optional filters
        public List<CustomerTicket> GetAllTickets(int? issueTypeId = null, string priority = null, string status = null)
        {
            List<CustomerTicket> tickets = new List<CustomerTicket>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetAllTickets", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (issueTypeId.HasValue)
                            cmd.Parameters.AddWithValue("@IssueTypeID", issueTypeId.Value);

                        if (!string.IsNullOrEmpty(priority))
                            cmd.Parameters.AddWithValue("@Priority", priority);

                        if (!string.IsNullOrEmpty(status))
                            cmd.Parameters.AddWithValue("@Status", status);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tickets.Add(MapTicketFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Log error (you can add logging here)
                Console.WriteLine($"Database error: {ex.Message}");
                throw;
            }

            return tickets;
        }

        // Get single ticket by ID
        public CustomerTicket GetTicketById(int ticketId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetTicketById", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TicketID", ticketId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapTicketFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                throw;
            }

            return null;
        }

        // Get all issue types for dropdown
        public List<IssueType> GetAllIssueTypes()
        {
            List<IssueType> issueTypes = new List<IssueType>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetAllIssueTypes", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                issueTypes.Add(new IssueType
                                {
                                    IssueTypeID = Convert.ToInt32(reader["IssueTypeID"]),
                                    IssueTypeName = reader["IssueTypeName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                throw;
            }

            return issueTypes;
        }

        // Get ticket counts by status
        public List<TicketStatusCount> GetTicketCountsByStatus()
        {
            List<TicketStatusCount> counts = new List<TicketStatusCount>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetTicketCountsByStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                counts.Add(new TicketStatusCount
                                {
                                    Status = reader["Status"].ToString(),
                                    TicketCount = Convert.ToInt32(reader["TicketCount"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                throw;
            }

            return counts;
        }

        // Helper method to map data reader to CustomerTicket object
        private CustomerTicket MapTicketFromReader(SqlDataReader reader)
        {
            return new CustomerTicket
            {
                TicketID = Convert.ToInt32(reader["TicketID"]),
                FullName = reader["FullName"].ToString(),
                MobileNumber = reader["MobileNumber"].ToString(),
                Email = reader["Email"].ToString(),
                IssueTypeID = Convert.ToInt32(reader["IssueTypeID"]),
                IssueTypeName = reader["IssueTypeName"].ToString(),
                Description = reader["Description"].ToString(),
                Priority = reader["Priority"].ToString(),
                Status = reader["Status"].ToString(),
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }
    }
}