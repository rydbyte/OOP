//         static string versleutel(string tekst, int verschuiving)
//         {

//             string result = "";
//             foreach (char letter in tekst)
//             {
//                 if (!char.IsLetter(letter))
//                 {
//                     result += letter;
//                     continue;
//                 }

//                 int toNumber = ((char.ToUpper(letter) - 'A' + verschuiving % 26 + 26) % 26) + 'A';

//                 if (char.IsLower(letter))
//                 {
//                     result += char.ToLower((char)toNumber);
//                 }
//                 else
//                 {
//                     result += (char)toNumber;
//                 }
//             }

//             return result;
//         }
//         static string ontsleutel(string tekst, int verschuiving)
//         {

//             string result = "";
//             foreach (char letter in tekst)
//             {
//                 if (!char.IsLetter(letter))
//                 {
//                     result += letter;
//                     continue;
//                 }

//                 int toNumber = ((char.ToUpper(letter) - 'A' - verschuiving % 26 + 26) % 26) + 'A';

//                 if (char.IsLower(letter))
//                 {
//                     result += char.ToLower((char)toNumber);
//                 }
//                 else
//                 {
//                     result += (char)toNumber;
//                 }
//             }

//             return result;   
//         }

//         static Dictionary<char, int> telLetter(string tekst)
// {
//         Dictionary<char, int> tellingen = [];
//         foreach (char teken in tekst.ToUpper())
//         {
//                 if (!char.IsLetter(teken)) continue;

//                 tellingen.TryAdd(teken, 0);
//                 tellingen[teken] ++;
//         }
//         return tellingen;
// }

// string tekst = "PPY RZPOP DZQEHLCP OPGPWZAPC OPYVE LWETUO YL ZGPC OP GPTWTRSPTO GLY KTUY NZOP. STU HPPE OLE PPY LLYGLWWPC RPPY SLLDE SPPQE PY PWVP QZFE KLW GTYOPY. OLLCZX EPDE STU KTUY TYGZPC, MPHLLCE STU HLNSEHZZCOPY YZZTE WPPDMLLC PY GPCECZFHE STU YZZTE OP RPRPGPYD OTP PPY RPMCFTVPC TYGZPCE. HTP OPKP EPVDE VLY WPKPY SPPQE OP QCPBFPYETPLYLWJDP MPRCPAPY. SPE HLNSEHZZCO GZZC OP GZWRPYOP ZAOCLNSE TD PYTRXL.";
// var letters = telLetter(tekst).OrderByDescending(x => x.Value);
// int verschuiving = letters.First().Key - 'E';
// Console.Write(ontsleutel(tekst, verschuiving));

// static char[] xorVesleutel(string tekst, string sleutel)
// {
//     int index = 0;
//     char[] chars = new char[tekst.Length];
//  foreach (char letter in tekst)
//  {
//     chars[index] = (char)(letter ^ sleutel[index % sleutel.Length]);
//     index ++;
//  }   
//  return chars;
// }

// char[] encrypted = xorVesleutel("HOI", "K");
// Console.WriteLine(string.Join(" ", xorVesleutel("HOI", "K").Select(c => ((int)c).ToString("X2"))));
// Console.WriteLine(new string (xorVesleutel(new string(encrypted),"K")));

using System.Security.Cryptography;
using System.Text;

List<string> woorden =
[
    "123456",
    "wachtwoord",
    "welkom",
    "welkom01",
    "qwerty",
    "ajax1900",
    "feyenoord1908",
    "psv1913",
    "zomer2025",
    "zomer2026",
    "winter2026",
    "password",
    "iloveyou",
    "geheim",
    "000000",
    "111111",
    "abc123",
    "voetbal",
    "nova2026",
    "beverwijk"
];

void kraakmd5(string hash)
{
    foreach(string password in woorden)
    {
        byte[] md5 = MD5.HashData(new UTF8Encoding().GetBytes(password));
        string newHash = BitConverter.ToString(md5).Replace("-", string.Empty).ToLower();
        if (newHash == hash)
        {
            Console.WriteLine($"password: {password}, hash: {hash}, length: {hash.Length}");
            break;
        }
    }
}
kraakmd5("9a82b13f539a2ad0cd10fc91038dae5d");