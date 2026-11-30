using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using MySQL.Data;


namespace mysqlconnect_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 参考サイト:https://hirahira.blog/csharp-mysql-connect/
            // 接続文字列
            // パスワードはなしなので、Pwdはなくてもよい。
            string mysql_con_string = "Server=localhost;Port=3306;Uid=root;Database=mysql";
           
            //実行したいSQL文・使用テーブル
            string table = "select * from help_topic";

            // 接続・SQL実行に必要なインスタンスを生成
            MySqlConnection sqlConnection =new MySqlConnection(mysql_con_string);
            MySqlCommand sqlCommand=new MySqlCommand(table,sqlConnection);

            // 接続開始
            sqlConnection.Open();

            // SQL文の実行
            MySqlDataReader reader=sqlCommand.ExecuteReader();

            // 1行ずつデータ出力し、表示
            while(reader.Read())
            {
                Console.WriteLine($"ID:{reader["help_topic_id"]}\t名前:{reader["name"]}\tURL:{reader["url"]}");
            }
        }
    }
}
