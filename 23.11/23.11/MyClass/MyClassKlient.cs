using MySql.Data.MySqlClient;
using Mysqlx;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _23._11
{
    internal class MyClassKlient
    {
        static public DataTable dtKlient = new DataTable();


        static public void ViewStudent(string gender, string poisk,  string sort)
        {
            try
            {
                string sql = "select " +
                    "client.id_client," +
                    "client.pol," +
                    "client.name," +
                    "client.familiy," +
                    "client.otchectvo," +
                    "client.dRogdenie," +
                    "client.tel," +
                    "client.email," +
                    "client.dRegistrazii, " +
                    "(select max(nachalo_okazaniy_yslygi) from client_servis where client_servis.id_client = client.id_client) as lastVizit," +
                    "(select count(*) from client_servis where client_servis.id_client = client.id_client) as СVizit " +
                                
                    "from client ";

                sql = sql + "where 1 = 1 ";
                if (gender != "Все")
                {
                   sql= sql +
                         " and client.pol = '" + gender + "'";

                }
                if(poisk != "")
                {
                    sql = sql +
                        " and (client.familiy LIKE '%"+poisk+"%'" +
                        " OR client.tel LIKE '%" + poisk + "%'" +
                        " OR client.email LIKE '%" + poisk + "%')";
                }
              
                if (sort == "По фамилии")
                {
                    sql = sql +
                        " ORDER BY client.familiy ASC ";
                }
                else if (sort == "Дате последнего посещения")
                {
                    sql = sql +
                        " ORDER BY lastVizit DESC ";
                }
                else if (sort == "По количеству посещений")
                {
                    sql = sql +
                        " ORDER BY СVizit DESC ";
                }
                else if (sort == "Сброс")
                {
                    sql = sql +
                        " ORDER BY client.id_client ASC ";
                }

                    // MessageBox.Show(sql);  показывает запрос
                    MyClassConnection.myCommand.CommandText = sql;

                dtKlient.Clear();
                MyClassConnection.myDataAdapter.Fill(dtKlient);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Ошибка при выводе данных" + ex.Message);
            }
        }
       

        static public string ViewAll()
        {
            try
            {
                MyClassConnection.myCommand.CommandText = "select count(*) id_client from client";

                object r = MyClassConnection.myCommand.ExecuteScalar();
                if (Convert.ToInt32(r) == 0)
                {
                    return "0";
                }
                else
                {
                    return r.ToString();
                }
            }
            catch
            {
                return "Ошибка при подсчете данных";
            }
        }

        public static void ViewBirdesdser()
        {
            try
            {
                // 
                string sql = "SELECT " +
                     " client.id_client, " +
                    " client.pol," +
                    " client.name," +
                    " client.familiy, " +
                    " client.otchectvo, " +
                    " client.dRogdenie, " +
                    " client.tel, " +
                    " client.email, " +
                    " client.dRegistrazii, " +
                    "(select max(nachalo_okazaniy_yslygi) from client_servis where client_servis.id_client = client.id_client) as lastVizit," +
                    "(select count(*) from client_servis where client_servis.id_client = client.id_client) as СVizit " +

                    "from client ";

                //
                sql = sql +
                    "WHERE EXTRACT(MONTH FROM client.dRogdenie ) =EXTRACT(MONTH FROM CURDATE())";
                //
                sql = sql +
                       " ORDER BY client.dRogdenie ASC ";
                //
                MyClassConnection.myCommand.CommandText = sql;
                dtKlient.Clear();
                MyClassConnection.myDataAdapter.Fill(dtKlient);
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        public static int UpdateClient(string id, string fam, string name, string otch, string email, string tel, DateTime dr, string pol,string photo)
        {
            try
            {
                string sql = "UPDATE client SET familiy='" + fam + "', name='" + name + "', otchectvo='" + otch + "', " +
                             "email='" + email + "', tel='" + tel + "', dRogdenie='" + dr.ToString("yyyy-MM-dd") + "', " +
                             "pol='" + pol + "', foto=@photo WHERE id_client = '" + id + "'";

                MyClassConnection.myCommand.CommandText = sql;
                MyClassConnection.myCommand.Parameters.Clear();
                MyClassConnection.myCommand.Parameters.AddWithValue("@photo", photo);

                return MyClassConnection.myCommand.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); return 0; }
        }

        public static int ChekVizit(string idKlient)
        {
            try
            {
                MyClassConnection.myCommand.CommandText =
                    " SELECT COUNT(*) FROM client_servis WHERE id_client=  '" + idKlient + "'";

                object result = MyClassConnection.myCommand.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при проверки посещения: " + ex.Message);
                return -1;
            }
        }

        public static int DeleteClient(string idKlient)
        {
            try
            {
                MyClassConnection.myCommand.CommandText =
                    " DELETE FROM client WHERE id_client = '" + idKlient + "'";
                int result = MyClassConnection.myCommand.ExecuteNonQuery();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении данных: " + ex.Message);
                return 0;
            }
        }

        public static int AddClient(string fam, string name, string otch, string email, string tel, DateTime dr, string pol, string photo)
        {
            try
            {
                // Генерируем SQL. Обратите внимание: id не указываем, если в базе стоит AUTO_INCREMENT.
                // Если AUTO_INCREMENT нет, то нужно сначала получить MAX(id)+1 (см. ниже).
                string sql = "INSERT INTO client (familiy, name, otchectvo, email, tel, dRogdenie, pol, foto) " +
                             "VALUES ('" + fam + "', '" + name + "', '" + otch + "', '" + email + "', '" + tel + "', '" + dr.ToString("yyyy-MM-dd") + "', '" + pol + "', @photo)";

                MyClassConnection.myCommand.CommandText = sql;
                MyClassConnection.myCommand.Parameters.Clear();
                MyClassConnection.myCommand.Parameters.AddWithValue("@photo", photo); // это что , так не учитили


                return MyClassConnection.myCommand.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); return 0; }
        }

        public static DataTable GetClient(string id)
        {
            DataTable dt = new DataTable();

            try
            {
                MyClassConnection.myCommand.CommandText = " SELECT * FROM" +
                                                    "  client WHERE id_client = '"+id+"'";   
                MyClassConnection.myDataAdapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения файла" + ex.Message);
            }
            return dt;
        }

        public static DataTable GetVizit(string id)
        {
            DataTable dt = new DataTable();

            try
            {
                string sql =
                    " SELECT " +
                    " (SELECT client.familiy FROM client WHERE client.id_client = client_servis.id_client) AS familiya,  " +
                    " client_servis.nachalo_okazaniy_yslygi AS ser, " +
                    " (SELECT servis.name FROM servis WHERE servis.id_servis = client_servis.id_servis) AS cl  " +
                    " FROM client_servis " +
                    " WHERE client_servis.id_client = '" + id + "' " +
                    "ORDER BY client_servis.nachalo_okazaniy_yslygi DESC";

                MyClassConnection.myCommand.CommandText= sql;
                MyClassConnection.myDataAdapter.Fill(dt);

            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка загрущки посещений " + ex.Message);
            }
            return dt;
        }
    }
 }
