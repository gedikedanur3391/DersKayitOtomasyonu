using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DersKayitOtomasyonu
{
    public class VeritabaniBaglantisi
    {
        private string baglantiAdresi =
    @"Data Source=.\SQLEXPRESS;Initial Catalog=DersKayitOtomasyonu;Integrated Security=True";

        public SqlConnection BaglantiGetir()
        {
            return new SqlConnection(baglantiAdresi);
        }

        public bool BaglantiTestEt()
        {
            using (SqlConnection baglanti = BaglantiGetir())
            {
                try
                {
                    baglanti.Open();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
