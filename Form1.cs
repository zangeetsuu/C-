using System.Xml.Serialization;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int[] tab;
        Random rnd = new Random();
        
        public Form1()
        {

            InitializeComponent();
        }
        private void generuj(object sender, EventArgs e)
        {

            int ilosc = (int)iloscL.Value;
            tab = new int[ilosc];
            for (int i = 0; i < ilosc; i++)
            {
                
                tab[i] = rnd.Next(0,100);
            }
            l1.Text = "Przed sortowaniem: " + string.Join(",", tab);


        }
        private void sortuj(object sender, EventArgs e)
        {

            for (int i = 0; i < tab.Length - 1; i++)
            {
                for (int j = 0; j < tab.Length - 1; j++)
                {
                    if (tab[j] > tab[j+1])
                    {
                        int temp = tab[j];
                        tab[j] = tab[j+1];
                        tab[j + 1] = temp;
                    }
                }
            }
            lb2.Text = "Po sortowaniu: " + string.Join(",", tab);
        }
    }
}