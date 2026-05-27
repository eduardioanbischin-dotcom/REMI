using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace REMI
{
    public enum Culoare
    {
        Galben,
        Negru,
        Rosu,
        Albastru
    }
    
   
    public class Piese
    {
       
        private int x = 50;
        private int y=50;
        private int Nr;
        public int getNr() { return Nr; }
        public void setNr(int nr) { Nr = nr; }
        private Culoare Culoare;
        public Culoare GetCuloare() { return Culoare; }
        public Piese() { Nr = 0; Culoare = Culoare.Galben; }
        public Piese(int nr, Culoare culoare)
        {
            this.Nr = nr;
            this.Culoare = culoare;
        }
        public void setx(int x) {  this.x = x; }
        public int getx() {return this.x;}
        public void sety(int  y) { this.y = y; }
        public int gety() {return y;}
      
        
        public PictureBox DeseneazaPiesa(Control c)
        {
             PictureBox pb= new PictureBox
            {
                Name = $"{getNr()}_{GetCuloare()}",
                Location = new Point(x, y),//max x=1450  y=740
                Size = new Size(29, 29),
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Image = Image.FromFile($"imagine/{getNr()}_{GetCuloare()}.png"),
                SizeMode = PictureBoxSizeMode.StretchImage
                
             };
            Form formParinte = c.FindForm();
            if (formParinte is RemiForm remiForm)
            {
                pb.MouseDown += remiForm.Piece_MouseDown;
                pb.MouseMove += remiForm.Piece_MouseMove;
                pb.MouseUp += remiForm.Piece_MouseUp;
                pb.Click += remiForm.Piesa_click;
            }
            c.Controls.Add(pb);
            return pb;
        }
        public int CalculeazaPuncte(List<Piese> formatie)
        {
             
            if (EsteInSet(formatie)) return 25; 
            bool are12 = false;
            bool are13 = false;
            foreach (Piese p in formatie)
            {
                if (p.getNr() == 12) are12 = true;
                if (p.getNr() == 13) are13 = true;
            }
            bool esteChintaMare = are12 && are13;
            if (esteChintaMare) { return 10; }
            else { return 5; } 
        }

        private bool EsteInSet(List<Piese> formatie)
        {

            if (formatie.Count < 3 || formatie.Count > 4) return false;

            int numarReferinta = -1;
            List<Culoare> culoriFolosite = new List<Culoare>();

            foreach (Piese p in formatie)
            {
                if (p.getNr() != 0) 
                {
                    if (numarReferinta == -1) numarReferinta = p.getNr();
                    else if (p.getNr() != numarReferinta) return false;

                    
                    foreach (Culoare c in culoriFolosite)
                    {
                        if (p.GetCuloare() == c) return false;
                    }
                    culoriFolosite.Add(p.GetCuloare());
                }
            }
            return true;
        }
        public int GetValoarePuncte()
        {
            if (Nr == 0) return 50; 
            if (Nr == 1) return 25; 
            if (Nr >= 10 && Nr <= 13) return 10;
            if (Nr >= 2 && Nr <= 9) return 5;
            return 0;
        }
        public Piese PiesaDinPictureBox(PictureBox pb)
        {
            int num;
            Culoare color;
            if (pb == null ) return null;
            String[] parts = pb.Name.Split('_');
            if (parts.Length < 2) return null;
            bool numOK = int.TryParse(parts[0], out num);
            bool colorOK = Enum.TryParse(parts[1], true, out color);
            if (!numOK || !colorOK) return null;
            return new Piese(num, color);
        }
    }
}





