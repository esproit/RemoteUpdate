using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SqlIntegration
{
    public partial class SqlExecuter : Form
    {
        public SqlExecuter()
        {
            InitializeComponent();
        }
        private readonly string _connectionString = "Data Source=185.95.0.211,7581;Initial Catalog=_TestShopproMainAdmin;Persist Security Info=True;User ID=enes;Password=y4frE1x980kS;TrustServerCertificate=True;";

        private async void SqlRun_Click(object sender, EventArgs e)
        {
            String queryDB = TxtQuery.Text;

            try
            {
                StringBuilder result = await Task.Run(() => DeployToServers(queryDB));
                TxtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
            }




        }

        private StringBuilder DeployToServers( string queryDB)
        {
            string query = "SELECT distinct MemberDatabaseInfo.MemberCode,ConnectionString FROM MemberDatabaseInfo inner join ScheduledTasks on ScheduledTasks.MemberCode=MemberDatabaseInfo.MemberCode ";


            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(query, con);
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            StringBuilder sb = new StringBuilder();
            String MemberCode = "";
            queryDB = queryDB.Replace("GO", "");
            for (int i = 0; i < dt.Rows.Count; i++)
            {


                String strDB = dt.Rows[i]["ConnectionString"].ToString();
                MemberCode = dt.Rows[i]["MemberCode"].ToString();
                using (SqlConnection conn = new SqlConnection(strDB))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmdd = new SqlCommand(queryDB, conn))
                        {
                            cmdd.CommandTimeout = 180;
                            cmdd.ExecuteNonQuery();
                            sb.Append( "Başarılı: " + MemberCode + Environment.NewLine);
                        }
                    }
                    catch (Exception ex)
                    {

                        sb.Append("Hata: " + MemberCode +" "+ex.Message+ Environment.NewLine);
                    }
                    finally
                    {
                        if (conn != null && conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            }
            return sb;
        }

        private void ClearForm_Click(object sender, EventArgs e)
        {
            TxtQuery.Clear();
        }
    }
}
