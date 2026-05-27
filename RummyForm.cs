using REMI;
using REMI.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.Resources;
using System.Windows.Forms;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace REMI
{
    public class RemiForm : Form
    {
        private int FormatiisalvateY = 10;
        private Point lastValidLocation;
        private bool isDragging = false;
        private Point startPoint = new Point(0, 0);
        private PictureBox draggedPiece = null;
        private List<PictureBox> pieseSelectate = new List<PictureBox>();
        private List<List<Piese>> formatiisalvate = new List<List<Piese>>();
        Deck pachet = new Deck();
        Discard d = new Discard();
        private Button backButton;
        private Button primestebutton;
        private Button formatieButton;
        private Button deselectButton;
        private Button etalareButton;
        private Button lipestesButton;
        private Label titleLabel;
        private Label piesa_sus;
        private Label notificatiiLabel;
        private Label nume;
        private Label puncteLabel;
        private Panel gamePanel;
        private Jucator jucator1;
        private Jucator computer;
       
        ManagerActiuni manager = new ManagerActiuni();
        int nr_ultima_piesa;
        public RemiForm(Jucator jucator)
        {
            this.jucator1 = jucator;
            computer = new Jucator();
            computer.SetNume("Computer");
            Initializeaza();
            pachet.Amesteca();
             nr_ultima_piesa = pachet.getdeck()[pachet.getdeck().Count - 1].getNr();
            pachet.getdeck()[pachet.getdeck().Count - 1].setx(70);
            pachet.getdeck()[pachet.getdeck().Count - 1].sety(480);
            pachet.getdeck()[pachet.getdeck().Count - 1].DeseneazaPiesa(gamePanel);
            BlocheazaPiesa(GasestePiesaDupaNume(pachet.getdeck()[pachet.getdeck().Count - 1]));
            pachet.getdeck().RemoveAt(pachet.getdeck().Count - 1);
            StartGame();
         
        }
        void setformatiey(int nr=30)
        {
            FormatiisalvateY += nr;
        }
        
        void pune_jos(Jucator jucator, Piese p)
        {
            PictureBox pb_desters = GasestePiesaDupaNume(p);
            gamePanel.Controls.Remove(pb_desters);
            jucator.punejos(d, p);
            PictureBox pb = p.DeseneazaPiesa(gamePanel);
            BlocheazaPiesa(pb);
            if (pieseSelectate.Contains(GasestePiesaDupaNume(p)))
            {
                pieseSelectate.Remove(GasestePiesaDupaNume(p));
            }

            jucator.getmana().Remove(p);
        }
        public PictureBox GasestePiesaDupaNume(Piese piesa)
        {
            foreach (Control control in gamePanel.Controls)
            {

                if (control is PictureBox pb)
                {

                    if (pb.Name == $"{piesa.getNr()}_{piesa.GetCuloare()}")
                    {
                        return pb;
                    }
                }
            }
            return null;
        }
        public void BlocheazaPiesa(PictureBox pb)
        {

            pb.MouseDown -= Piece_MouseDown;
            pb.MouseMove -= Piece_MouseMove;
            pb.MouseUp -= Piece_MouseUp;


        }
        public void Piece_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                draggedPiece = (PictureBox)sender;
                startPoint = e.Location;
                lastValidLocation = draggedPiece.Location;
                draggedPiece.BringToFront();
            }
        }


        public void Piece_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && draggedPiece != null)
            {

                draggedPiece.Left += e.X - startPoint.X;
                draggedPiece.Top += e.Y - startPoint.Y;
            }
        }


        public void Piece_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                isDragging = false;

                if (draggedPiece.Location.X >= 100 && draggedPiece.Location.X <= 1400 &&
                       draggedPiece.Location.Y >= 330 && draggedPiece.Location.Y <= 400)
                {
                    if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.AruncaCarte)
                    {
                        ArataMesaj("Asteapta-ti tura.");

                    }
                    if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.TrageCarte)
                    {
                        Piese piesaGasita = null;
                        foreach (Piese p in jucator1.getmana())
                        {
                            if ($"{p.getNr()}_{p.GetCuloare()}" == draggedPiece.Name)
                            {
                                piesaGasita = p;
                                break;
                            }
                        }
                        pune_jos(jucator1, piesaGasita);
                        manager.setActiuneCurenta(ManagerActiuni.Actiuni.AruncaCarte);
                        ExecutaTuraAI(computer, pachet, d);
                       

                    }
                    if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.None)
                    {
                        if (jucator1.getmana().Count == 15)
                        {
                            Piese piesaDePusJos = null;
                            foreach (Piese p in jucator1.getmana())
                            {
                                if ($"{p.getNr()}_{p.GetCuloare()}" == draggedPiece.Name)
                                {
                                    piesaDePusJos = p;
                                    break;
                                }
                            }
                            if (piesaDePusJos != null)
                            {
                                pune_jos(jucator1, piesaDePusJos);
                            }
                            manager.setActiuneCurenta(ManagerActiuni.Actiuni.AruncaCarte);
                            ExecutaTuraAI(computer, pachet, d);
                        }
                        else
                        {
                            ArataMesaj("Trebuie sa tragi o carte mai intai.");
                        }
                    }

                }

                else if (draggedPiece.Location.X <= 94 || draggedPiece.Location.X >= 1390 || draggedPiece.Location.Y <= 555 || draggedPiece.Location.Y >= 700)
                {
                    draggedPiece.Location = lastValidLocation;

                }




                draggedPiece = null;
            }
        }
        public void Piesa_click(object sender, EventArgs e)
        {
            
            
                
           
            PictureBox pb = (PictureBox)sender;


            if (pb.Location.Y == 480)
            {
                if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.AruncaCarte)
                {
                    if (jucator1.getmana().Count == 3) {
                        bool piesagasita = false;
                        foreach(PictureBox pbb in pieseSelectate)
                        {
                            if (pbb == pb){
                                piesagasita = true;
                            }
                        }
                        if (piesagasita) { pieseSelectate.Remove(pb); }
                        else {  pieseSelectate.Add(pb);
                            formatieButton_Click(this, EventArgs.Empty);
                            etalareButton_Click(this, EventArgs.Empty);
                        } 
               
                        
                    }
                    
                }
            }



            if (pb.Location.Y < 330)
            {

                return;
            }


                if (pb.Location.Y > 350 && pb.Location.Y < 400)

                {
                    if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.AruncaCarte)
                    {
                    Piese p = new Piese().PiesaDinPictureBox(pb);
                    p.setx(pb.Left);
                    p.sety(pb.Top);

                    if (pieseSelectate.Count >= 2)
                        {
                            List<Piese> formatiePotentiala = new List<Piese>();
                            foreach (PictureBox pbSel in pieseSelectate)
                            {
                                formatiePotentiala.Add(new Piese().PiesaDinPictureBox(pbSel));
                            }
                            formatiePotentiala.Add(p);


                            if (EsteChinta(formatiePotentiala) || EsteSet(formatiePotentiala))
                                {
             
                                IaPiesaDinDiscard(p);
                            }
                            else
                            {
                                ArataMesaj("Piesa de pe discard nu formează o suită validă cu selecția ta!");
                            }
                        }
                        else
                        {
                            ArataMesaj("Selectează mai întâi restul pieselor din mână pentru a putea rupe pachetul!");
                        }
                        return;
                    }
                    else
                    {
                            ArataMesaj("Ai luat deja carte !");
                    }
                }

            if (pb.Location.Y > 550)
            {

                if (pieseSelectate.Contains(pb))
                {
                    pieseSelectate.Remove(pb);
                    pb.BorderStyle = BorderStyle.FixedSingle;
                }
                else
                {
                    pieseSelectate.Add(pb);
                    pb.BorderStyle = BorderStyle.Fixed3D;
                }
            }
        }
        private void ArataMesaj(string mesaj)
        {
            notificatiiLabel.Text = mesaj;


            Timer t = new Timer();
            t.Interval = 3000;
            t.Tick += (s, e) =>
            {
                notificatiiLabel.Text = "";
                t.Stop();

            };
            t.Start();
        }
        private void IaPiesaDinDiscard(Piese piesaAleasa)
        {

            int indexPiesa =-1;
            for (int i = 0; i < d.getdis().Count; i++)
            {
                Piese p = d.getdis()[i];
                if (p.getNr() == piesaAleasa.getNr() &&
                    p.GetCuloare() == piesaAleasa.GetCuloare() &&
                    Math.Abs(p.getx() - piesaAleasa.getx()) <= 5)
                {
                    indexPiesa = i;
                    break; 
                }
            }
            if (indexPiesa == -1)
            {
                ArataMesaj("Eroare la luarea piesei din discard!");
                return;
            }
            if (indexPiesa == 0)
            {
                ArataMesaj("Nu poți lua prima piesă !");
                return;
            }
            if (d.getdis().Count > 1)
            {

                if (!jucator1.getPrimaFormatie() && indexPiesa != d.getdis().Count - 1)
                {


                    ArataMesaj("Poți lua doar ultima piesă la prima etalare!");
                    return;
                }


                List<Piese> pieseDeLuat = d.getdis().GetRange(indexPiesa, d.getdis().Count - indexPiesa);
                foreach (Piese p in pieseDeLuat)
                {

                    PictureBox pbDiscard = null;
                    foreach (Control c in gamePanel.Controls)
                    {
                        if (c is PictureBox pb && pb.Name == $"{p.getNr()}_{p.GetCuloare()}" && pb.Top >= 340 && pb.Top <= 410 && pb.Left >= piesaAleasa.getx())
                        {


                            pbDiscard = pb;
                        }
                    }
                


                            if (pbDiscard != null)
                            {
                                gamePanel.Controls.Remove(pbDiscard);
                                
                            }
                        }
                    
                
                    foreach (Piese pi in pieseDeLuat)

                    {
                        pi.setx(1350);
                        pi.sety(580);
                        PictureBox pbmana = pi.DeseneazaPiesa(gamePanel);
                    jucator1.getmana().Add(pi);

                    if (pi.getNr() == piesaAleasa.getNr() && pi.GetCuloare() == piesaAleasa.GetCuloare())
                        {
                            pieseSelectate.Add(pbmana);
                            pbmana.BorderStyle = BorderStyle.Fixed3D;
                        }
                    }
                    d.getdis().RemoveRange(indexPiesa, d.getdis().Count - indexPiesa);
                    manager.setActiuneCurenta(ManagerActiuni.Actiuni.TrageCarte);
                        formatieButton_Click(this, EventArgs.Empty);
                        etalareButton_Click(this, EventArgs.Empty);
                    
                }
            } 
        



        private void Initializeaza()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RemiForm));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Text = "Remi - joc";
            this.ClientSize = new Size(1550, 900);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;
            piesa_sus = new Label
            {
                Text = "Piesa de pe pachet ",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.DarkGreen,
                AutoSize = true,
                Location = new Point(30, 480)
            };
            this.Controls.Add(piesa_sus);
            titleLabel = new Label
            {
                Text = "Remi",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 12)
            };
            this.Controls.Add(titleLabel);

            notificatiiLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(200, 530),
                Text = ""
            };
            this.Controls.Add(notificatiiLabel);

            backButton = new Button
            {
                Text = "înapoi",
                Size = new Size(80, 30),
                Location = new Point(this.ClientSize.Width - 96, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            backButton.Click += BackButton_Click;
            this.Controls.Add(backButton);
            primestebutton = new Button
            {
                Text = "Primeste piesa",
                Size = new Size(70, 80),
                Font = new Font("Segoe UI", 7F),
                Location = new Point(this.ClientSize.Width - 550, 500),
                BackColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            primestebutton.Click += primesteButton_Click;
            this.Controls.Add(primestebutton);

            formatieButton = new Button
            {
                Text = "Formatie",
                Size = new Size(70, 80),
                Font = new Font("Segoe UI", 7F),
                Location = new Point(this.ClientSize.Width - 450, 500),
                BackColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            formatieButton.Click += formatieButton_Click;
            this.Controls.Add(formatieButton);

            deselectButton = new Button
            {
                Text = "Deselecteaza",
                Size = new Size(70, 60),
                Font = new Font("Segoe UI", 7F),
                Location = new Point(this.ClientSize.Width - 370, 520),
                BackColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            deselectButton.Click += deselectButton_Click;
            this.Controls.Add(deselectButton);

            etalareButton = new Button
            {
                Text = "Etalare",
                Size = new Size(70, 80),
                Font = new Font("Segoe UI", 7F),
                Location = new Point(this.ClientSize.Width - 250, 500),
                BackColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            etalareButton.Click += etalareButton_Click;
            this.Controls.Add(etalareButton);

            lipestesButton= new Button
            {
                Text = "Lipeste",
                Size = new Size(70, 60),
                Font = new Font("Segoe UI", 7F),
                Location = new Point(this.ClientSize.Width - 150, 520),
                BackColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            lipestesButton.Click += lipesteButton_Click;
            this.Controls.Add(lipestesButton);

            nume = new Label
            {
                Text = "Nume jucator:",
                AutoSize = true,
                Location = new Point(100, 6),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            this.Controls.Add(nume);
            var placeholder = new Label
            {
                Text = jucator1.getNume(),
                AutoSize = true,
                Location = new Point(210, 6),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            this.Controls.Add(placeholder);

            puncteLabel = new Label
            {
                Text = "Puncte: 0",
                AutoSize = true,
                Location = new Point(100, 26),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            this.Controls.Add(puncteLabel);
            gamePanel = new Panel
            {

                Location = new Point(16, 56),
                Size = new Size(this.ClientSize.Width - 32, this.ClientSize.Height - 72),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = System.Drawing.Color.DarkGreen,

            };
            gamePanel.Paint += gamePanel_Paint;
            this.Controls.Add(gamePanel);
        }

        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {

            Graphics g = e.Graphics;
            int inaltimediscard = 50;
            int inaltime = 200;
            int racky = 550;
            int ydiscard = 350;
            int rackx = 100;
            int xdiscard = 100;
            int latime = 1300;
            int latimediscard = 1300;
            Rectangle rackArea = new Rectangle(rackx, racky, latime, inaltime);
            Rectangle discardArea = new Rectangle(xdiscard, ydiscard, latimediscard, inaltimediscard);
            using (SolidBrush brushRack = new SolidBrush(Color.SaddleBrown))
            {

                g.FillRectangle(brushRack, rackArea);
            }
            using (SolidBrush brushRack = new SolidBrush(Color.Green))
            {

                g.FillRectangle(brushRack, discardArea);
            }
            int grosime = 2;


            int liniey = racky + inaltime / 2 - (grosime / 2);


            Rectangle linieArea = new Rectangle(rackx, liniey, latime, grosime);


            using (SolidBrush brushLine = new SolidBrush(Color.Chocolate))
            {
                g.FillRectangle(brushLine, linieArea);
            }

            using (Pen penMargin = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(penMargin, rackArea);

            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {

            this.Close();
        }
        private void primesteButton_Click(object sender, EventArgs e)
        {
            
            if (manager.TrageCarte(jucator1, pachet, gamePanel) == 0)
            {
                
            }
            if (manager.TrageCarte(jucator1, pachet, gamePanel) == 1)
            {
                ArataMesaj("Trebuie sa arunci o carte.");
                
            }
            if (manager.TrageCarte(jucator1, pachet, gamePanel) == 2)
            {
                ArataMesaj("Ai tras deja carte,formeaza formatie sau pune jos.");
            }
        }

        private void formatieButton_Click(object sender, EventArgs e)
        {
            if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.TrageCarte)
            {



                if (pieseSelectate.Count < 3)
                {
                    ArataMesaj("Trebuie selectate minim 3 piese!");
                    return;
                }
                List<Piese> formatieCurenta = new List<Piese>();
                foreach (PictureBox pb in pieseSelectate)
                {
                    Piese p = new Piese().PiesaDinPictureBox(pb);
                    if (p != null)
                    {
                        formatieCurenta.Add(p);
                    }
                }


                if (formatieCurenta.Count != pieseSelectate.Count)
                {
                    ArataMesaj("Eroare la formarea formației!");
                    return;
                }
                if (EsteChinta(formatieCurenta) || EsteSet(formatieCurenta))
                {
                    formatiisalvate.Add(formatieCurenta);
                    foreach (PictureBox pb in pieseSelectate)
                    {

                        gamePanel.Controls.Remove(pb);
                    }
                    pieseSelectate.Clear();
                }
                else
                {
                    ArataMesaj("Formație invalidă!");
                }

            }
            else {                 ArataMesaj("Trebuie sa tragi o carte mai intai!");
            }
        }
        private void deselectButton_Click(object sender, EventArgs e)
        {
            foreach (PictureBox pb in pieseSelectate)
            {

                pb.BorderStyle = BorderStyle.FixedSingle;
            }


            pieseSelectate.Clear();
        }
        private void etalareButton_Click(object sender, EventArgs e)
        {
            if (manager.getActiuneCurenta() == ManagerActiuni.Actiuni.TrageCarte)
            {
                int puncte = 0;
                bool areChintaValidata = false;

              
                foreach (List<Piese> f in formatiisalvate)
                {
                    
                    foreach (Piese p in f)
                    {
                        if (p.getNr() == 1)
                        {
                            puncte += p.CalculeazaPuncte(f);
                            if (p.CalculeazaPuncte(f) == 5) { jucator1.addpuncte(20); }
                            if(p.CalculeazaPuncte(f)==10){ jucator1.addpuncte(15); }
                        }
                        else
                        {
                            puncte += p.GetValoarePuncte();
                        }
                    }

                    
                    if (EsteChinta(f))
                    {
                        areChintaValidata = true;
                    }
                }

            
               
               

               
                if (!jucator1.getPrimaFormatie())
                {
                   
                    if (puncte >= 45 && areChintaValidata)
                    {
                        jucator1.addpuncte(puncte);
                        jucator1.setPrimaFormatie();
                        UpdatePuncteDisplay();

                        
                        foreach (List<Piese> formatii in formatiisalvate)
                        {
                            List<Piese> formatieOrdonata = OrdoneazaVizualChinta(formatii);
                            jucator1.getformatie().Add(formatieOrdonata);
                            int curentx = 50;
                            foreach (Piese p in formatieOrdonata)
                            {
                                
                                Piese deSters = null;
                                foreach (Piese m in jucator1.getmana())
                                {
                                    if (m.getNr() == p.getNr() && m.GetCuloare() == p.GetCuloare()) { deSters = m; break; }
                                }
                                    if (deSters != null) jucator1.getmana().Remove(deSters);
                                
                                p.setx(curentx);
                                p.sety(FormatiisalvateY);
                                curentx += 30;
                                PictureBox pb = p.DeseneazaPiesa(gamePanel);
                                pb.BringToFront();
                                BlocheazaPiesa(pb);
                            }
                            setformatiey();
                        }
                        formatiisalvate.Clear();
                    }
                    else
                    {
                       
                        ArataMesaj("Ai nevoie de 45 de puncte si o chinta!");

                        
                        foreach (List<Piese> formatie in formatiisalvate)
                        {
                            foreach (Piese p in formatie)
                            {
                                p.setx(1350); p.sety(580);
                                p.DeseneazaPiesa(gamePanel);
                            }
                        }
                        formatiisalvate.Clear();
                    }
                }
                
                else 
                {
                    jucator1.addpuncte(puncte);
                    UpdatePuncteDisplay();
                    foreach (List<Piese> formatie in formatiisalvate)
                    {
                        List<Piese> formatieOrdonata = OrdoneazaVizualChinta(formatie);
                        jucator1.getformatie().Add(formatieOrdonata);

                        int startX = 50;
                        int currentY = FormatiisalvateY;
                        if (FormatiisalvateY > 300)
                        {
                            startX = 300;
                            currentY = FormatiisalvateY - 280;
                        }

                        int curentx = startX;
                        foreach (Piese p in formatieOrdonata)
                        {
                            Piese deSters = null;
                            foreach (Piese m in jucator1.getmana())
                            {
                                if (m.getNr() == p.getNr() && m.GetCuloare() == p.GetCuloare()) { deSters = m; break; }
                            }
                                if (deSters != null) jucator1.getmana().Remove(deSters);
                            
                            p.setx(curentx);
                            p.sety(currentY);
                            curentx += 30;
                            PictureBox pb = p.DeseneazaPiesa(gamePanel);
                            pb.BringToFront();
                            BlocheazaPiesa(pb);
                        }
                        setformatiey();
                    }
                    formatiisalvate.Clear();

                    
                    if (jucator1.getmana().Count == 1)
                    {
                        if (jucator1.getareATU()) { jucator1.addpuncte(50); }
                        if (nr_ultima_piesa == 0 || nr_ultima_piesa == 1) { jucator1.setpunctaje(jucator1.dublaformatie()); }
                        ArataMesaj("Joc terminat! " + jucator1.getNume() + ": " + jucator1.gettotalpuncte() + " puncte.");
                        primestebutton.Enabled = false; formatieButton.Enabled = false;
                        etalareButton.Enabled = false; lipestesButton.Enabled = false;
                    }
                }
            }
        }
        private void lipesteButton_Click(object sender, EventArgs e)
        {
            if (pieseSelectate.Count != 1)
            {
                ArataMesaj("Selectează o singură piesă pentru a o lipi!");
                return;
            }
            if(jucator1.getPrimaFormatie() == false)
            {
                ArataMesaj("Trebuie să etalezi prima dată!");
                return;
            }
            Piese piesaDeLipit = new Piese().PiesaDinPictureBox(pieseSelectate[0]);
            bool lipit = false;
            foreach (List<Piese> formatie in jucator1.getformatie())
            {
                List<Piese> formatieCuPiesa = new List<Piese>(formatie) { piesaDeLipit };
                if (EsteChinta(formatieCuPiesa) || EsteSet(formatieCuPiesa))
                {
                    int nouX;
                    formatie.Add(piesaDeLipit);
                    foreach(Piese p in jucator1.getmana())
                    {
                        if (p.getNr() == piesaDeLipit.getNr() && p.GetCuloare() == piesaDeLipit.GetCuloare())
                        {
                            jucator1.getmana().Remove(p);
                            break;
                        }
                    }
                    jucator1.addpuncte(piesaDeLipit.GetValoarePuncte());
                    if (EsteChinta(formatieCuPiesa))
                    {
                        if (piesaDeLipit.getNr() < formatie[0].getNr())
                        {
                            nouX =  20;
                            if (formatie[0].getx()==300)
                            {
                                nouX = 270;
                            }
                            if (piesaDeLipit.getNr()==1 && formatie[formatie.Count-1].getNr()==13)
                            {
                                nouX= 50 + (formatie.Count - 1) * 30;
                            }
                        }
                        else { nouX = 50 + (formatie.Count - 1) * 30; }
                        int nouY = 10 + (jucator1.getformatie().IndexOf(formatie) * 30);
                        gamePanel.Controls.Remove(pieseSelectate[0]);
                        piesaDeLipit.setx(nouX);
                        piesaDeLipit.sety(nouY);
                        PictureBox pb = piesaDeLipit.DeseneazaPiesa(gamePanel);
                        pb.BringToFront();
                        BlocheazaPiesa(pb);
                        pieseSelectate.Clear();
                        UpdatePuncteDisplay();
                        lipit = true;
                        if (jucator1.getmana().Count == 1)
                        {
                            if (jucator1.getareATU() == true) { jucator1.addpuncte(50); }
                            if (nr_ultima_piesa == 0 || nr_ultima_piesa == 1) { jucator1.setpunctaje(jucator1.dublaformatie()); }
                            ArataMesaj("Felicitări! Ai terminat jocul!" + jucator1.getNume() + " a obtinut " + jucator1.gettotalpuncte() + " puncte.");
                            primestebutton.Enabled = false;
                            formatieButton.Enabled = false;
                            deselectButton.Enabled = false;
                            etalareButton.Enabled = false;
                            lipestesButton.Enabled = false;
                        }
                        return;
                    }

                    else
                    {
                        nouX = 50 + (formatie.Count - 1) * 30;
                        int nouY = 10 + (jucator1.getformatie().IndexOf(formatie) * 30);

                        gamePanel.Controls.Remove(pieseSelectate[0]);
                        piesaDeLipit.setx(nouX);
                        piesaDeLipit.sety(nouY);
                        PictureBox pb = piesaDeLipit.DeseneazaPiesa(gamePanel);
                        BlocheazaPiesa(pb);
                        pieseSelectate.Clear();
                        UpdatePuncteDisplay();
                        lipit = true;
                        if (jucator1.getmana().Count == 1)
                        {
                            if (jucator1.getareATU() == true) { jucator1.addpuncte(50); }
                            if (nr_ultima_piesa == 0 || nr_ultima_piesa == 1) { jucator1.setpunctaje(jucator1.dublaformatie()); }
                            ArataMesaj("Felicitări! Ai terminat jocul!" + jucator1.getNume() + " a obtinut " + jucator1.gettotalpuncte() + " puncte.");
                            primestebutton.Enabled = false;
                            formatieButton.Enabled = false;
                            deselectButton.Enabled = false;
                            etalareButton.Enabled = false;
                            lipestesButton.Enabled = false;
                        }
                        return;
                    }
                }
            }
            if (!lipit)
            {
                ArataMesaj("Piesa nu poate fi lipită la nicio formație existentă!");
            }
        }

        private bool EsteChinta(List<Piese> piese)
        {
            if (piese.Count < 3) return false;


             List<Piese> pieseNormale = new List<Piese>();
            int nrJokeri = 0;
            foreach (Piese p in piese)
            {
                if (p.getNr() == 0) nrJokeri++;
                else pieseNormale.Add(p);
            }

            if (pieseNormale.Count == 0) return true;
            Culoare primaCuloare = pieseNormale[0].GetCuloare();
            foreach (Piese p in pieseNormale)
            {
                if (p.GetCuloare() != primaCuloare) return false;
            }
            bool are12sau13 = false;
            bool are1 = false;
            foreach (Piese p in pieseNormale)
            {
                if (p.getNr() == 1) are1 = true;
                if (p.getNr() == 12 || p.getNr() == 13) are12sau13 = true;
            }


            bool esteChintaMare = are1 && are12sau13;
            

         
            for (int i = 0; i < pieseNormale.Count - 1; i++)
            {
                for (int j = i + 1; j < pieseNormale.Count; j++)
                {
                    int valI = pieseNormale[i].getNr();
                    int valJ = pieseNormale[j].getNr();

                    if (esteChintaMare && valI == 1) valI = 14;
                    if (esteChintaMare && valJ == 1) valJ = 14;

                    if (valI > valJ)
                    {
                        Piese temp = pieseNormale[i];
                        pieseNormale[i] = pieseNormale[j];
                        pieseNormale[j] = temp;
                    }
                }
            }

            int goluri = 0;
            for (int i = 0; i < pieseNormale.Count - 1; i++)
            {
                int v1 = pieseNormale[i].getNr();
                int v2 = pieseNormale[i + 1].getNr();

                
                if (esteChintaMare && v1 == 1) v1 = 14;
                if (esteChintaMare && v2 == 1) v2 = 14;

                if (v1 == v2) return false;
                goluri += (v2 - v1 - 1);
            }

            return goluri <= nrJokeri;
        }


        private bool EsteSet(List<Piese> piese)
        {
           
            if (piese.Count < 3 || piese.Count > 4) return false;

            int numarReferinta = -1;
            List<Culoare> culoriFolosite = new List<Culoare>();

            foreach (Piese p in piese)
            {
                if (p.getNr() != 0) 
                {
                    
                    if (numarReferinta == -1)
                    {
                        numarReferinta = p.getNr();
                    }
                    else if (p.getNr() != numarReferinta)
                    {
                        return false; 
                    }

                    bool culoareDejaExistenta = false;
                    foreach (Culoare c in culoriFolosite)
                    {
                        if (c == p.GetCuloare())
                        {
                            culoareDejaExistenta = true;
                            break;
                        }
                    }

                    if (culoareDejaExistenta) return false; 

                    culoriFolosite.Add(p.GetCuloare());
                }
            }

       
            return true;
        }
     
        private List<Piese> OrdoneazaVizualChinta(List<Piese> piese)
        {
           
            if (EsteSet(piese))
            {
                for (int i = 0; i < piese.Count - 1; i++)
                {
                    for (int j = i + 1; j < piese.Count; j++)
                    {
                        if (piese[i].getNr() < piese[j].getNr())
                        {
                            Piese temp = piese[i];
                            piese[i] = piese[j];
                            piese[j] = temp;
                        }
                    }
                }
                return piese;
            }

            
            List<Piese> normale = new List<Piese>();
            List<Piese> jokeri = new List<Piese>();
            foreach (Piese p in piese)
            {
                if (p.getNr() == 0) jokeri.Add(p);
                else normale.Add(p);
            }

            if (normale.Count == 0) return piese;

            
            bool are12sau13 = false;
            bool are1 = false;
            foreach (Piese p in normale)
            {
                if (p.getNr() == 12 || p.getNr() == 13) are12sau13 = true;
                if (p.getNr() == 1) are1 = true;
            }
            bool esteChintaMare = are12sau13 && are1;

            
            for (int i = 0; i < normale.Count - 1; i++)
            {
                for (int j = i + 1; j < normale.Count; j++)
                {
                    int vali = normale[i].getNr();
                    int valj = normale[j].getNr();

                    
                    if (esteChintaMare && vali == 1) vali = 14;
                    if (esteChintaMare && valj == 1) valj = 14;

                    if (vali > valj)
                    {
                        Piese temp = normale[i];
                        normale[i] = normale[j];
                        normale[j] = temp;
                    }
                }
            }

            
            List<Piese> rezultat = new List<Piese>();
            int indexJoker = 0;

            rezultat.Add(normale[0]);
            for (int i = 0; i < normale.Count - 1; i++)
            {
                int valCurenta = normale[i].getNr();
                int valUrmatoare = normale[i + 1].getNr();

                if (esteChintaMare && valCurenta == 1) valCurenta = 14;
                if (esteChintaMare && valUrmatoare == 1) valUrmatoare = 14;

                
                while (valUrmatoare - valCurenta > 1 && indexJoker < jokeri.Count)
                {
                    rezultat.Add(jokeri[indexJoker]);
                    indexJoker++;
                    valCurenta++;
                }
                rezultat.Add(normale[i + 1]);
            }

            
            while (indexJoker < jokeri.Count)
            {
                rezultat.Add(jokeri[indexJoker]);
                indexJoker++;
            }

            return rezultat;
        }
        private int  verificaduble()
        {
            int duble = 0;
            for (int i = 0; i < jucator1.getmana().Count - 1; i++)
            {
                if (jucator1.getmana()[i].getNr() == jucator1.getmana()[i + 1].getNr() && jucator1.getmana()[i].GetCuloare() == jucator1.getmana()[i + 1].GetCuloare())
                {
                    duble++;

                }
            }
            return duble;
        }
        void ATU(Jucator jucator)
        {
            foreach (Piese p in jucator.getmana())
            {
                if (p.getNr() ==nr_ultima_piesa )
                {
                    jucator.setareATU();
                }
            }
        }
        public void ExecutaTuraAI(Jucator computer, Deck pachet, Discard discard)
        {
            
  
            computer.DrawFrom(pachet, 1);
            if (computer.getmana().Count > 0)
            {
                Piese piesaDeAruncat = computer.getmana()[0];
                computer.getmana().RemoveAt(0);
                discard.arunca(piesaDeAruncat); 
                int nouX = 75 + (discard.getdis().Count * 30);
                piesaDeAruncat.setx(nouX);
                piesaDeAruncat.sety(358);

                PictureBox pb = piesaDeAruncat.DeseneazaPiesa(gamePanel);
                pb.BringToFront();
                BlocheazaPiesa(pb);
            }
        }

        private void UpdatePuncteDisplay()
        {
            puncteLabel.Text = $"Puncte: {jucator1.gettotalpuncte()}"; 
        }
        private void StartGame()
        {
            

            void dealpiese(Jucator jucator)
            {
                foreach (Piese p in jucator.getmana())
                {
                    p.DeseneazaPiesa(gamePanel);
                }
            }
           void restartduble()
        {
            if (verificaduble() >= 3)
            {
                gamePanel.Controls.Clear();
jucator1.getmana().Clear();
                    computer.getmana().Clear();



                    pachet = new Deck();
                pachet.Amesteca();
                int nr_ultima_piesa = pachet.getdeck()[pachet.getdeck().Count - 1].getNr();
                pachet.getdeck()[pachet.getdeck().Count - 1].setx(70);
                pachet.getdeck()[pachet.getdeck().Count - 1].sety(480);
                pachet.getdeck()[pachet.getdeck().Count - 1].DeseneazaPiesa(gamePanel);
                BlocheazaPiesa(GasestePiesaDupaNume(pachet.getdeck()[pachet.getdeck().Count - 1]));
                pachet.getdeck().RemoveAt(pachet.getdeck().Count - 1);
                jucator1.DrawFrom(pachet);
                    computer.DrawFrom(pachet, 14);
                    dealpiese(jucator1);
                  
            }
        }
            


        jucator1.DrawFrom(pachet);
           computer.DrawFrom(pachet, 14);
            ATU(jucator1);
            dealpiese(jucator1);
           restartduble();

        }


    }
}