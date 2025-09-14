using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_baslangıc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region YazdırmaKomuları

            //     Console.WriteLine("*****YEMEK MENÜLERİ*****");
            //Console.WriteLine();
            //Console.WriteLine("1-ANA YEMEKLER");
            //Console.WriteLine("2-İçecekler");
            //Console.WriteLine("3-Soğuk yemekler");
            //Console.WriteLine("4-Ara yemekler");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine();
            //Console.WriteLine("*****YEMEK MENÜLERİ*****");

            //Console.Read();

            #endregion

            #region Değişkenler

            //string name;
            //name = "yağmur";
            //Console.Write(name);

            //string customerName;
            //string customerSurname;
            //string customerPhone;
            //string customerEmail, district, city;

            //customerName = "Yağmur";
            //customerSurname = "Ilgaz";
            //customerPhone = " 0541 600 50 50";
            //customerEmail = "deneme@gmail.com";
            //district = "keçiören";
            //city = "ankara";
            //Console.WriteLine("****Müşteri Bilgileri****");
            //    Console.WriteLine();
            //    Console.WriteLine("---------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("E-posta: " + customerEmail);
            //Console.WriteLine("İlçe = " + district + "/" + city);
            //Console.WriteLine("---------------------------");

            //customerName = "Alemdar";
            //customerSurname = "İkiz";
            //customerPhone = " 0541 444 44 44";
            //customerEmail = "Alemdarhan06@gmail.com";
            //district = "Keçiören";
            //city = "Ankara";
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("E-posta: " + customerEmail);
            //Console.WriteLine("İlçe = " + district + "/" + city);
            //            Console.WriteLine("---------------------------");
            //Console.ReadLine();






            #endregion

            #region Int Değişkenler

            //int
            //int number = 24;
            //console.WriteLine(number);

            int işkembePrice = 200;
            int mercimekPrice = 130;
            int yaylaPrice = 100;
            int kellePaçaPrice = 250;
            int siyahKarışıkPrice = 300;
            int waterPrice = 15;
            int cokePrice = 60;

            Console.WriteLine("-----*****MENÜ FİYATLARI *****-----");
            Console.WriteLine();
            Console.WriteLine("--İşkembe Çorbacısı: " + işkembePrice + " TL");
            Console.WriteLine("--Mercimek Çorbası: " + mercimekPrice + " TL");
            Console.WriteLine("--Kelle Paça Çorbası: " + kellePaçaPrice + " TL");
            Console.WriteLine("--Su: " + waterPrice + " TL");
            Console.WriteLine("--Kola: " + cokePrice + " TL");
            Console.WriteLine();
            Console.WriteLine("-----*****MENÜ FİYATLARI *****-----");
            Console.WriteLine();

            int işkembeCaunt;
            int mercimekCaunt;
            int kellePaçaCaunt;
            int waterCaunt;
            int cokeCaunt;

            int totalişkembePrice = 0;
            int totalmercimekprice = 0;
            int totalkellePaçaprice = 0;
            int totalwaterprice = 0;
            int totalcokeprice = 0;

            işkembeCaunt = 2;
            mercimekCaunt = 1;
            kellePaçaCaunt = 2;
            waterCaunt = 4;
            cokeCaunt = 1;

            totalişkembePrice = işkembePrice * işkembeCaunt;
            totalmercimekprice = mercimekPrice * mercimekCaunt;
            totalkellePaçaprice = kellePaçaPrice * kellePaçaCaunt;
            totalwaterprice = waterPrice * waterCaunt;
            totalcokeprice = cokePrice * cokeCaunt;

            Console.WriteLine("işkembe tutarı: " + totalişkembePrice + " TL");
            Console.WriteLine("Mercimek tutarı " + totalmercimekprice + " TL");
            Console.WriteLine("kellePaça tutarı " + totalkellePaçaprice + " TL");
            Console.WriteLine("Su tutarı " + totalwaterprice + " TL");
            Console.WriteLine("Kola tutarı " + totalcokeprice + " TL");
            Console.WriteLine();
            int totalPrice = totalişkembePrice + totalmercimekprice + totalkellePaçaprice + totalwaterprice + totalcokeprice;
            Console.WriteLine("Toplam Tutar: " + totalPrice + " TL");





            #endregion



            Console.ReadLine();
        }



    }
}




//YAZDIRMA KOMUTLARI