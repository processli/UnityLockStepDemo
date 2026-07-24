using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDatabase.Common
{
    class Function
    {
        /// <summary>
        /// 把SQL参数和SQL语句进行合并
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="bindArgs">SQL参数</param>
        /// <returns>完整的SQL语句</returns>
        /// <remarks>
        /// 警告：该方法直接把参数拼接进SQL字符串，存在SQL注入风险，不应再使用。
        /// 请使用MySqlDatabase中基于MySqlParameter的参数化查询。
        /// </remarks>
        [Obsolete("Unsafe: concatenates arguments into SQL and is vulnerable to SQL injection. Use parameterized queries instead.")]
        public static string CompleteArgsToSql(string sql, string[] bindArgs)
        {
            for (int i = 0; i < bindArgs.Length; i++)
            {
                int index = sql.IndexOf("?");
                sql = sql.Insert(index, bindArgs[i]).Remove(index + bindArgs[i].Length, 1);
            }

            return sql;
        }
    }
}
