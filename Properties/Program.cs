using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;

namespace ProblèmeScientifiqueS4
{
    class Program
    {
        public static void Main(string[] args)
        {
            byte[] nouvelleimage = File.ReadAllBytes(@"lena.bmp");
            MyImage image = new MyImage(nouvelleimage);
            /*
            image.CreerMatricePixels();
            image.Aggrandir(2);
            image.SauvegardePixels();
            image.From_Image_To_File(8);*/

            
            image.Aggrandir(4);
            image.CreerMatricePixels();
            
            //image.Créeruneimage();
            image.SauvegardePixels();
            image.From_Image_To_File(1);

            //image.Créeruneimage(2048, 2048);


            

            /*
            byte[] imagecréation = new byte[320 * 120 * 3 + 54];



            MyImage image1 = new MyImage(imagecréation, 320, 120);

            image1.Créeruneimage(320,120);

            image1.CreerMatricePixels();
            image1.SauvegardePixels();

            image1.From_Image_To_File(18456789);
            */


        }
    }
}