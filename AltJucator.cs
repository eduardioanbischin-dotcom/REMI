using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace REMI
{
    public class Jucator 
    {
        private bool areATU= false;
        public bool setareATU() {  areATU = true; return areATU; }
        public bool getareATU() { return areATU; }
        private List<List<Piese>> formatie= new List<List<Piese>>();
        private int totalpuncte = 0;
        private bool PrimaFormatie = false;
        public bool getPrimaFormatie() { return PrimaFormatie; }
        private string Nume;
        private List<Piese> mana = new List<Piese>();
        public string getNume() { return Nume; }
        public void SetNume(string n)
        {
            this.Nume = n;
        }
        public List<List<Piese>> getformatie() { return formatie; }
        public List<Piese> getmana() { return mana; }
        public int gettotalpuncte() { return totalpuncte; }
        public void addpuncte(int p) { totalpuncte += p; }
        public int dublaformatie() { return totalpuncte * 2;  }
        public void setpunctaje(int p) { totalpuncte = p; }
        public void DrawFrom(Deck deck, int count = 15)
        {
            for (int i = 0; i < count; i++) 
            {
                Piese p = deck.Draw();
                if (p == null) break;
                p.setx(1350);
                p.sety(580);
                mana.Add(p);
                
            }

        }
        public bool setPrimaFormatie() {  PrimaFormatie = true; return PrimaFormatie; }
        public void punejos(Discard d, Piese p)
        {
             int START_X = 75;
            d.arunca(p);
            p.setx(START_X + d.getdis().Count * 30);
            p.sety(358);
            mana.Remove(p);
        }
    }
}


