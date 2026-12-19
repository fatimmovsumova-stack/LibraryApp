
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Reflection;

namespace LibraryApp.DataAccess
{
    public abstract class BaseRepository<T> : IBaseRepository<T>
        where T : class, new()
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;

        protected abstract string TableName { get; }
        protected abstract string IdColumn { get; }

        private T Map(SqlDataReader reader)
        {
            T entity = new T();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);

                PropertyInfo property = typeof(T).GetProperty(columnName);

                if (property != null && !reader.IsDBNull(i))
                {
                    object value = reader.GetValue(i);

                    Type propertyType =
                        Nullable.GetUnderlyingType(property.PropertyType)
                        ?? property.PropertyType;

                    property.SetValue(
                        entity,
                        Convert.ChangeType(value, propertyType)
                    );
                }
            }

            return entity;
        }

        public List<T> GetAll()
        {
            List<T> result = new List<T>();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM " + TableName;

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(Map(reader));
                    }
                }
            }

            return result;
        }

        public T GetById(int id)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM " + TableName +
                               " WHERE " + IdColumn + " = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return Map(reader);
                    }
                }
            }

            return null;
        }

        public void Add(T entity)
        {
            PropertyInfo[] properties = typeof(T).GetProperties();

            List<PropertyInfo> insertProperties =
                new List<PropertyInfo>();

            foreach (PropertyInfo property in properties)
            {
                if (property.Name != IdColumn)
                {
                    insertProperties.Add(property);
                }
            }

            string columns = string.Join(",",
                insertProperties.ConvertAll(p => "[" + p.Name + "]"));

            string parameters = string.Join(",",
                insertProperties.ConvertAll(p => "@" + p.Name));

            string query = "INSERT INTO " + TableName +
                           " (" + columns + ") VALUES (" +
                           parameters + ")";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                foreach (PropertyInfo property in insertProperties)
                {
                    object value = property.GetValue(entity);

                    command.Parameters.AddWithValue(
                        "@" + property.Name,
                        value ?? DBNull.Value
                    );
                }

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(T entity)
        {
            PropertyInfo[] properties = typeof(T).GetProperties();

            List<PropertyInfo> updateProperties =
                new List<PropertyInfo>();

            object idValue = typeof(T).GetProperty(IdColumn)
                                      .GetValue(entity);

            foreach (PropertyInfo property in properties)
            {
                if (property.Name != IdColumn)
                {
                    updateProperties.Add(property);
                }
            }

            string setValues = string.Join(",",
                updateProperties.ConvertAll(
                    p => "[" + p.Name + "] = @" + p.Name));

            string query = "UPDATE " + TableName +
                           " SET " + setValues +
                           " WHERE " + IdColumn + " = @Id";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                foreach (PropertyInfo property in updateProperties)
                {
                    object value = property.GetValue(entity);

                    command.Parameters.AddWithValue(
                        "@" + property.Name,
                        value ?? DBNull.Value
                    );
                }

                command.Parameters.AddWithValue("@Id", idValue);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "DELETE FROM " + TableName +
                               " WHERE " + IdColumn + " = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

