using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace REMI
{
    public class Deck
    {
       
        private List<Piese> cards;
        private Random rng = new Random();
        public List<Piese> getdeck() { return cards; }
        public Deck()
        {
           
            cards = new List<Piese>();
            foreach (Culoare culoare in Enum.GetValues(typeof(Culoare)))
            {
                
                for (int nr = 1; nr <= 13; nr++)
                {
                  
                    cards.Add(new Piese(nr, culoare));
                    cards.Add(new Piese(nr, culoare));
                }
                if(culoare == Culoare.Galben) { 
                    cards.Add(new Piese(0, culoare)); 
                    cards.Add(new Piese(0, culoare));
                }            
            }

        }

        public void Amesteca()
        {

            int n = cards.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Piese v = cards[k];
                cards[k] = cards[n];
                cards[n] = v;
            }
        }
       
        public Piese Draw()
        {
            if (cards.Count == 0) return null;
            Piese top = cards[0];
            cards.RemoveAt(0);
            return top;
        }


    }
}

