using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices.JavaScript;

namespace MyNike
{
    internal class DBhelper
    {
        //连接字符串
        public static string connstr = "server=.;database=SalesControl;uid=sa;pwd=123456;TrustServerCertificate=True";
        //连接对象
        public static SqlConnection conn = null;
        //定义数据适配器
        public static SqlDataAdapter adp = null;
        //连接数据库
        public static void OpenConn()
        {
            if (conn == null)
            {
                conn = new SqlConnection(connstr);
                conn.Open();
            }
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
            if (conn.State == System.Data.ConnectionState.Broken)
            {
                conn.Close();
            }
        }
        //将SQL语句传入adapter对象
        public static void PrepareSql(string sql)
        {
            OpenConn();
            adp = new SqlDataAdapter(sql, conn);
        }
        //执行存储过程
        public static void PrepareProc(string sql)
        {
            OpenConn();
            adp = new SqlDataAdapter(sql, conn);
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        }
        //设置SQL语句参数
        public static void SetParameter(string parameterName, object parameterValue)
        {
            parameterName = "@" + parameterName.Trim();
            if (parameterValue == null)
            {
                parameterValue = DBNull.Value;
            }
            adp.SelectCommand.Parameters.Add(new SqlParameter(parameterName,parameterValue));
        }
        //设置输出参数(非字符串类型)
        public static void SetOutParameter(string parameterName,SqlDbType dbType)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName,dbType);
            sqlParameter.Direction = ParameterDirection.Output;//参数方向：输出
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输出参数(字符串类型)
        public static void SetOutParameter(string parameterName, SqlDbType dbType,int Size)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.Output;//参数方向：输出
            sqlParameter.Size = Size;//字符串长度
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输入输出参数(非字符串类型)
        public static void SetInOutParameter(string parameterName, object parameterValue, SqlDbType dbType)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.InputOutput;//参数方向：输入输出
            sqlParameter.Value = parameterValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输入输出参数(字符串类型)
        public static void SetInOutParameter(string parameterName, object parameterValue, SqlDbType dbType, int Size)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.InputOutput;//参数方向：输入输出
            sqlParameter.Size = Size;//字符串长度
            sqlParameter.Value = parameterValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置返回值参数
        public static void SetReturnParameter(string parameterName)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter();
            sqlParameter.ParameterName = parameterName;
            sqlParameter.Direction = ParameterDirection.ReturnValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //获取输出参数的值
        public static object GetParameter(string parameterName)
        {
            parameterName = "@" + parameterName.Trim();
            return adp.SelectCommand.Parameters[parameterName].Value;
        }
        //执行SQL语句
        //非查询
        public static int ExecNonQuery()
        {
            int count = adp.SelectCommand.ExecuteNonQuery();
            conn.Close();
            return count;
        }
        //查询
        public static DataTable ExecQuery()
        {
            DataTable dt = new DataTable();
            adp.Fill(dt);
            conn.Close();
            return dt;
        }
        //查询返回一行一行数据（连接式）
        public static SqlDataReader ExecDataReader()
        {
            return adp.SelectCommand.ExecuteReader(CommandBehavior.CloseConnection);
        }
        //查询表格中第一行第一列数据
        public static object ExecSclar()
        {
            object obj = adp.SelectCommand.ExecuteScalar();
            conn.Close();
            return obj;
        }
    }
}
