using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace FixFlow
{
    // Starter repository: SQL belongs here, never inside a Form.
    public class CustomerRepository
    {
        public int Add(Customer customer)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Customers (FullName, Phone, Email, Address)
                                    VALUES (@name, @phone, @email, @address);
                                    SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("@name", customer.FullName);
            command.Parameters.AddWithValue("@phone", customer.Phone);
            command.Parameters.AddWithValue("@email", (object?)customer.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@address", (object?)customer.Address ?? DBNull.Value);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<Customer> GetAll()
        {
            var items = new List<Customer>();
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT CustomerID, FullName, Phone, Email, Address FROM Customers ORDER BY FullName;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var customer = new Customer(reader.GetString(1), reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4));
                customer.CustomerID = reader.GetInt32(0);
                items.Add(customer);
            }
            return items;
        }
    }
}
