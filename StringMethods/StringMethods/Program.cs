using System.Runtime.CompilerServices;

namespace StringMethods
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Task1
            //string sentence = "Bu gun Remzi muellimin kefi kokdur.";
            //Console.WriteLine(sentence.Length);
            #endregion

            #region Task2
            //string str = "milli aviasiya akademiyasi";
            //Console.WriteLine(str.ToUpper());
            #endregion

            #region Task3
            //string str = "AKADEMIYA";
            //Console.WriteLine(str.ToLower());
            #endregion

            #region Task4
            //string str = "Milli Aviasiya Akademiyasi";
            //Console.WriteLine(str.Contains("salam"));
            #endregion

            #region Task5
            //Console.Write("Cümleni daxil ele: ");
            //string cumle = Console.ReadLine();

            //Console.Write("Sozu daxil ele: ");
            //string soz = Console.ReadLine();
            //int indeks = cumle.IndexOf(soz);

            //Console.WriteLine(indeks);

            #endregion

            #region Task6
            //string sentence = "  Sabahin xeyir aa gozell  ";
            //Console.WriteLine(sentence.Trim());
            #endregion

            #region Task7
            //Console.Write("Cümleni daxil ele: ");
            //string cumle = Console.ReadLine();

            //Console.Write("Start indexi daxil ele:");
            //int startIndex = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Uzunlugu daxil ele:");
            //int length = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(cumle.Substring(startIndex,length));
            #endregion

            #region Task8
            //string str = "Esqdir mehrabi uca goylerin";
            //Console.WriteLine(str.Replace(" ", "-"));
            #endregion

            #region Task9

            //Console.Write("Cumle daxil edin;");
            //string cumle = Console.ReadLine();
            //string[] massiv = cumle.Split(',');

            //Console.WriteLine("Massiv elementleri:");
            //foreach (string element in massiv)
            //{
            //    Console.WriteLine(element.Trim());
            //}
            #endregion

            #region Task10
            Console.Write("Cumleni daxil edin:");
            string sentence = Console.ReadLine();
            string first = sentence.Substring(0, 1).ToUpper();
            string last = sentence.Substring(1);

            string netice = first + last;

            Console.WriteLine("Result: " + netice);
            #endregion
        }
    }
}


//Task1
//Verilmiş string-in uzunluğunu tapın
//İstifadəçidən bir mətn alın. Length istifadə edərək neçə simvoldan ibarət olduğunu ekrana çıxarın.

//Task2
//Mətnin böyük hərflərə çevrilməsi
//Verilmiş string-i ToUpper() ilə böyük hərflərə çevirin.

//Task3
//Kiçik hərflərə çevrilməsi
//Verilmiş string-i ToLower() ilə tam kiçik hərflərə çevirin.

//Task4
//Mətndə müəyyən sözün olub-olmadığını yoxlayın
//Bir mətn və bir söz alın. Contains() istifadə edərək söz mətnin içində varsa TRUE, yoxdursa FALSE yazdırın.

//Task5
//Sözün hansı indekstdə başladığını tapın
//İstifadəçidən bir cümlə və bir söz alın. IndexOf() ilə sözün cümlədə haradan başladığını tapın. Tapılmırsa –1 qaytarın.


//6.Cümlənin əvvəlindəki və sonundakı boşluqları silin
//Verilən string-in əvvəlində və sonunda boşluqlar var. Trim() istifadə edərək təmizləyin.


//7.Cümlədən bir hissə kəsin
//İstifadəçidən bir mətn, start index və uzunluq alın. Substring() ilə həmin hissəni çıxarın.

//8.Cümlədəki bütün boşluqları - ilə əvəz edin
//Bir cümlədə olan bütün boşluqları Replace(" ", "-") istifadə edərək dəyişin.

//9.Vergülə görə ayırın
//İstifadəçidən vergüllərlə ayrılmış string alın. Split(",") istifadə edərək massivə çevirin. Massivin elementlərini ekrana çıxarın.

//10.İlk hərfi böyüdün
//İstifadəçidən bir söz alın. Substring() və ToUpper() istifadə edərək sözün ilk hərfini böyük edin, qalanını olduğu kimi saxlayın.