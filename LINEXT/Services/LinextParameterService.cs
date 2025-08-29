using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using LINEXT.Models;

namespace LINEXT.Services
{
    public class LinextParameterService
    {
        private readonly string _connectionString;
        private readonly ParameterParser _parser;

        public LinextParameterService(string connectionString)
        {
            _connectionString = connectionString;
            _parser = new ParameterParser();
        }

        public List<LinextParameter> GetParameters()
        {
            var parameters = new List<LinextParameter>();

            using (OracleConnection conn = new OracleConnection(_connectionString))
            {
                conn.Open();
                using (OracleCommand cmd = new OracleCommand("SELECT MACHINE_ID, PARAMETER_GROUP, PARAMETER_NAME, PARAMETER_VALUE, PARAMETER_TYPE FROM LINEXT_PARAMETERS WHERE IS_ACTIVE = 1", conn))
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var rawValue = reader["PARAMETER_VALUE"].ToString();
                        var type = reader["PARAMETER_TYPE"].ToString();

                        parameters.Add(new LinextParameter
                        {
                            MachineId = reader["MACHINE_ID"].ToString(),
                            ParameterGroup = reader["PARAMETER_GROUP"].ToString(),
                            ParameterName = reader["PARAMETER_NAME"].ToString(),
                            ParameterValueRaw = rawValue,
                            ParameterType = type,
                            ParsedValue = _parser.Parse(rawValue, type)
                        });
                    }
                }
            }

            return parameters;
        }
    }
}
