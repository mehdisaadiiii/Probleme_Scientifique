using System;
namespace ProblèmeScientifiqueS4
{
    public class Pixel
    {
        public byte red;
        public byte green;
        public byte blue;

        public Pixel(byte red, byte green, byte blue)
        {
            this.red = red;
            this.green = green;
            this.blue = blue;
        }

        public byte R
        {
            get { return red; }
            set { red = value; }
        }

        public byte G
        {
            get { return green; }
            set { green = value; }
        }
        public byte B
        {
            get { return blue; }
            set { blue = value; }
        }

        public static implicit operator byte(Pixel v)
        {
            throw new NotImplementedException();
        }

        public void MettrePixelGris()
        {
            int moyenne = (red + green + blue) / 3;
            red = green = blue = Convert.ToByte(moyenne);
        }

    }
}