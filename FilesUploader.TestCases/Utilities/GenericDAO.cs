using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FilesUploader.DAO;

namespace FilesUploader.TestCases.Utilities
{
    /// <summary>
    /// DAO for generic purposes
    /// to delete/insert data from/to tables
    /// </summary>
    class GenericDAO : DAO.DAO
    {
        public new List<string[]> Select(string query, Dictionary<string, object> sqlParams)
        {
            return base.Select(query, sqlParams);
        }

        public new int InsertUpdateRow(string query, Dictionary<string, object> sqlParams)
        {
            return base.InsertUpdateRow(query, sqlParams);
        }

        public new int CreateTable(string query, Dictionary<string, object> sqlParams)
        {
            return base.CreateTable(query, sqlParams);
        }

        internal object Select(string v)
        {
            throw new NotImplementedException();
        }
    }
}
