using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OgrenciBilgi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ogrenci ogr1 = new Ogrenci("Mert Aksoy", 50, 80, 60);
            Ogrenci ogr2 = new Ogrenci("Elif Demirer", 100, 70, 55);
            Ogrenci ogr3 = new Ogrenci("Can Yalçın", 45, 95, 85);
            Ogrenci ogr4 = new Ogrenci("Zeynep Kara", 75, 85, 50);
            Ogrenci ogr5 = new Ogrenci("Burak Şahin", 90, 40, 20);

            Ogrenci[] ogrArrays= new Ogrenci[] { ogr1, ogr2, ogr3, ogr4, ogr5 };
            Ogrenci.Yazdır(ogrArrays);
            Ogrenci.OrtalamaBul(ogrArrays);
            Ogrenci.KaldimiGeçtimi(ogrArrays);
           
        }
    }
    class Ogrenci
    {
       public static int toplamMat = 0, toplamTurk = 0, toplamIng = 0, ortMat = 0, ortTurk = 0, ortIng = 0;


        public Ogrenci(string ad_soyad, int ogrmat, int ogrturk, int ogring )
        {
            this.Ad_Soyad = ad_soyad;
            this.OgrMat = ogrmat;
            this.OgrTurk = ogrturk;
            this.Ogrİng = ogring;
        }

        public string Ad_Soyad { get; set; }
        public int OgrMat {  get; set; }
        public int OgrTurk {  get; set; }
        public int Ogrİng{  get; set; }

        public static void Yazdır(Ogrenci[] a)
        {
            foreach(Ogrenci o in a)
            {
                Console.WriteLine(o.Ad_Soyad + " isimli öğrencinin; Mat Notu:"+ o.OgrMat + ", Türkçe Notu:" + o.OgrTurk + ", İngilizce Notu:" + o.Ogrİng );
            }
            Console.WriteLine("////////////////////////////////////////////////////");
        }

        public static void OrtalamaBul(Ogrenci[] b)
        {
            foreach (Ogrenci o in b)
            {
                toplamMat = toplamMat + o.OgrMat;
                toplamTurk = toplamTurk + o.OgrTurk;
                toplamIng = toplamIng + o.Ogrİng;
            }
            ortMat = toplamMat / b.Length;
            ortTurk=toplamTurk / b.Length;
            ortIng=toplamIng / b.Length;

            Console.WriteLine("Mat dersinin ortalaması:" + ortMat + ", Turkçe dersinin ortalaması:" + ortTurk + " , İngilizce dersinin ortalaması: " + ortIng);
            Console.WriteLine("////////////////////////////////////////////////////");
        }

        public static void KaldimiGeçtimi(Ogrenci[] c)
        {
            foreach (Ogrenci o in c)
            {
                if (o.OgrMat < ortMat)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.OgrMat + " mat notuyla, " + ortMat + " ortalamasının altında kaldığı için Matematik dersinden kalmıştır.");
                else if (o.OgrMat >= ortMat)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.OgrMat + " mat notuyla, " + ortMat + " ortalamasını geçtiği için matematik dersini geçmiştir.");
            }
            Console.WriteLine("////////////////////////////////////////////////////");
            foreach (var o in c)
            {
                if (o.OgrTurk < ortTurk)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.OgrTurk + " türkçe notuyla, " + ortTurk + " ortalamasının altında kaldığı için türkçe dersinden kalmıştır.");
                else if (o.OgrTurk >= ortTurk)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.OgrTurk + " türkçe notuyla, " + ortTurk + " ortalamasını geçtiği için türkçe dersini geçmiştir.");
            }
            Console.WriteLine("////////////////////////////////////////////////////");
            foreach (var o in c)
            {
                if (o.Ogrİng < ortIng)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.Ogrİng + " ingilizce notuyla, " + ortIng+ " ortalamasının altında kaldığı için ingilizce dersinden kalmıştır.");
                else if (o.Ogrİng >= ortIng)
                    Console.WriteLine(o.Ad_Soyad + " isimli öğrenci " + o.Ogrİng+ " ingilizce notuyla, " + ortIng + " ortalamasını geçtiği için İngilizce dersini geçmiştir.");
            }
            Console.WriteLine("////////////////////////////////////////////////////");

        }




        //public int OgrOrt {  get; set; }

        //mat,türkçe, ingilizce 
        //5 öğrenci olacak
        //öğrencilerin her bir dersteki notları verilecek  ++++++
        //herbir dersin genel ortalaması bulunacak 
        //ortalamaya göre kalan ve geçenleri listelesin

    }
}
