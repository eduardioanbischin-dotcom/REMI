using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REMI
{
    public class ManagerActiuni
    {
        public enum Actiuni
        {
            None,
            TrageCarte,
            AruncaCarte,
            

        }

        private Actiuni actiuneCurenta = Actiuni.None;
        public Actiuni getActiuneCurenta()
        {
            return actiuneCurenta;
        }
        public void setActiuneCurenta(Actiuni act)
        {
            actiuneCurenta = act;
        }
        public int TrageCarte(Jucator jucator, Deck d, Control gamepanell)
        {
            if (actiuneCurenta == Actiuni.None)
            {
                if (jucator.getmana().Count == 15)
                {

                    return 1;
                }
                else
                {
                    jucator.DrawFrom(d, 1);
                    Piese piesaTrasa = jucator.getmana()[jucator.getmana().Count - 1];
                    piesaTrasa.DeseneazaPiesa(gamepanell);
                    actiuneCurenta = Actiuni.TrageCarte;
                    return 0;
                }
            }
            if (actiuneCurenta == Actiuni.TrageCarte) { return 2; }


            if (actiuneCurenta == Actiuni.AruncaCarte)
            {
                jucator.DrawFrom(d, 1);
                Piese piesaTrasa = jucator.getmana()[jucator.getmana().Count - 1];
                piesaTrasa.DeseneazaPiesa(gamepanell);
                actiuneCurenta = Actiuni.TrageCarte;
                return 0;
            }
           
            return -1;



        }
    }
}

