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
    public class MyImage
    {
        private byte[] myfile;
        private string typeImage;
        private int tailleFichier;
        private int tailleOffset;
        private int largeur;
        private int hauteur;
        private Pixel[,] pixels;
        //private int nbBits;


        public MyImage(byte[] myfile)
        {
            this.myfile = myfile;
            this.hauteur = Convertir_Endian_To_Int(myfile, 22, 25);
            this.largeur = Convertir_Endian_To_Int(myfile, 18, 21);
            this.tailleOffset = Convertir_Endian_To_Int(myfile, 10, 13);
            this.tailleFichier = Convertir_Endian_To_Int(myfile, 14, 17);
            this.typeImage = "BM";

            this.pixels = new Pixel[hauteur, largeur];
            CreerMatricePixels();

        }
        public MyImage(byte[] myfile, int largeur1, int hauteur1)
        {
            this.myfile = myfile;
            this.largeur = largeur1;
            this.hauteur = hauteur1;

        }

        public void From_Image_To_File(int sortie)
        {
            File.WriteAllBytes(sortie + ".bmp", myfile);
        }
        public int Convertir_Endian_To_Int(byte[] tab, int debut, int fin)
        {
            int val = 0;
            int k = 0;
            for (int i = debut; i <= fin; i++)
            {
                val += tab[i] * (int)Math.Pow(256, k);
                k++;
            }
            return val;

        }

        public byte[] Convertir_Int_To_Endian(int val)
        {
            byte[] tab = new byte[4];
            
            for (int i = tab.Length - 1; i >=0 ; i--)
            {
                tab[i] = (byte)(val / ((int)(Math.Pow(256, i))));
                val = val % ((int)(Math.Pow(256, i)));
            }

            return tab;

        }

        public int Hauteur
        {
            get { return this.hauteur; }
            set { this.hauteur = value; }
        }

        public int Largeur
        {

            get { return this.largeur; }
            set { this.largeur = value; }
        }

        public int Offset
        {
            get { return this.tailleOffset; }
            set { this.tailleOffset = value; }
        }

        public int TailleFichier
        {
            get { return this.tailleFichier; }
            set { this.tailleFichier = value; }
        }

        public void CreerMatricePixels() // on crée une matrice à partir des pixels de la classe PIXEL
        {
            int lignes = this.hauteur - 1;
            int colonnes = 0;

            pixels = new Pixel[this.hauteur, this.largeur];

            for (int i = this.Offset; i < this.Offset + this.largeur * this.hauteur * 3; i = i + 3)
            {
                pixels[lignes, colonnes] = new Pixel(myfile[i + 2], myfile[i + 1], myfile[i]);
                colonnes++;
                if (this.largeur == colonnes)
                {
                    lignes--;
                    colonnes = 0;

                }

            }
        }

        public void SauvegardePixels()

        {
            int k = Offset;
            for (int i = this.hauteur - 1; i >= 0; i--)
            {
                for (int j = 0; j < this.largeur; j++)
                {

                    if (pixels[i, j]!= null)
                    {
                        myfile[k] = pixels[i, j].B;
                        myfile[k + 1] = pixels[i, j].G;
                        myfile[k + 2] = pixels[i, j].R;
                        k = k + 3;
                    }
                }


            }

        }


        public void MettreEnGris()
        {
            for (int i = 0; i < hauteur; i++)
            {
                for (int j = 0; j < largeur; j++)
                {
                    pixels[i, j].MettrePixelGris();
                }
            }
        }

        public void Créeruneimage(int largeur1, int hauteur1)
        {
            int Offset = 54;
            myfile = new byte[largeur1 * hauteur1 * 3 + Offset + 14];
            myfile[0] = 66;
            myfile[1] = 77;
            byte[] taille = new byte[4];
            taille = Convertir_Int_To_Endian(largeur1 * hauteur1 * 3 + 54);
            int k = 0;
            for (int i = 2; i <= 5; i++)
            {
                myfile[i] = taille[k];
                k++;
            }
            byte[] offset = new byte[4];
            offset = Convertir_Int_To_Endian(54);
            int l = 0;
            for(int i = 6; i < 10; i++)
            {
                myfile[i] = 0;
            }
            for (int i = 10; i <= 13; i++)
            {
                myfile[i] = offset[l];
                l++;
            }

            byte[] tailleheader = new byte[4];
            tailleheader = Convertir_Int_To_Endian(40);
            int m = 0;
            for (int i = 14; i <= 17; i++)
            {
                myfile[i] = tailleheader[m];
                m++;
            }
            byte[] largeur2 = new byte[4];
            largeur2 = Convertir_Int_To_Endian(largeur1);
            int g = 0;
            for (int i = 18; i <= 21; i++)
            {
                myfile[i] = largeur2[g];
                
                g++;
            }

            byte[] hauteur2 = new byte[4];
            hauteur2 = Convertir_Int_To_Endian(hauteur1);
            int q = 0;
            for (int i = 22; i <= 25; i++)
            {
                myfile[i] = hauteur2[q];
                q++;
            }


            for (int i = 26; i < 28; i++)
            {
                myfile[i] = 0;
            }
            myfile[28] = 24;
            myfile[29] = 0;
            for (int i = 30; i < 34; i++)
            {
                myfile[i] = 0;
            }

            byte[] imageSize = new byte[4];
            imageSize = Convertir_Int_To_Endian(hauteur1 * largeur1 * 3);
            for (int i = 34; i <= 37; i++)
            {
                myfile[i] = imageSize[i - 34];
            }

            for (int i = 38; i < 54; i++)
            {
                myfile[i] = 0;
            }


            for (int i = 54; i < myfile.Length; i++)
            {
                myfile[i] = 0;
            }




        }


        public void Aggrandir(int coef)
        {
            int nouvelleHauteur = this.largeur * coef;
            int nouvelleLargeur = this.hauteur * coef;

            Pixel[,] nouveauxPixels = new Pixel[nouvelleLargeur, nouvelleHauteur];

            for (int i = 0; i < nouvelleLargeur; i++)
            {
                for (int j = 0; j < nouvelleHauteur; j++)
                {
                    int x = i / coef;
                    int y = j / coef;

                    //Console.WriteLine("i, j = " + i + ", " + j + " --- x, y = " + x + ", " + y);
                    
                    Pixel nouveauPixel = new Pixel(pixels[x,y].red, pixels[x,y].green, pixels[x,y].blue);
                    
                    nouveauxPixels[i, j] = nouveauPixel;

                }
            }

            this.largeur = nouvelleLargeur;
            this.hauteur = nouvelleHauteur;
            this.pixels = nouveauxPixels;
            this.tailleFichier = nouvelleLargeur * nouvelleHauteur * 3 + Offset;
            //Créeruneimage(nouvelleLargeur,nouvelleHauteur);

        }
        
        public void Rotation(double angle)
        {
            double angle1 = angle * Math.PI / 180;
            //Pixel[,] nouveauxPixels = new Pixel[largeur, hauteur];
            for (int i = 0; i < hauteur; i++)
            {
                for (int j = 0; j < largeur; j++)
                {
                    int x = (int)((i - largeur / 2) * Math.Cos(angle1) - (j - hauteur / 2) * Math.Sin(angle1) + largeur / 2);
                    int y = (int)((i - largeur / 2) * Math.Sin(angle1) + (j - hauteur / 2) * Math.Cos(angle1) + hauteur / 2);

                    if (x >= 0 && x < largeur && y >= 0 && y < hauteur)
                    {
                        this.pixels[i, j] = pixels[x, y];
                    }
                    else
                    {
                        Console.WriteLine($"Erreur: pixel en dehors de l'image > {x}, {y}");
                        this.pixels[i, j] = new Pixel(0, 0, 0);
                    }
                }
            }

           // this.pixels = nouveauxPixels;
        }

        public byte[] AllByte => myfile;

       

    }






}