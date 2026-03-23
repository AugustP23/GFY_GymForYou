using System.Security.Cryptography;
using System.Text;

namespace GFY_GymForYou.UtilityTools
{
    public class HashTool
    {
        public static string Md5Hash(string inputPassword)
        {
            using MD5 md5Hash = MD5.Create();
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(inputPassword));
            StringBuilder sBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
    }
}
