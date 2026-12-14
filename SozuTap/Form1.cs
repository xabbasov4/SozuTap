namespace SozuTap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] siyahi = { "tələbə", "karandaş", "divar", "vərəq", "telefon" };
        string soz = "";
        string[] xana;
        int haqq = 3;
        private void Form1_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int sira = rnd.Next(0, siyahi.Length);
            soz = siyahi[sira];
            xana = new string[soz.Length];
            for (int k = 0; k < soz.Length; k++)
            {
                xana[k] = "_";
            }
            label2.Text = "Qalan can: " + haqq;
            Goster();
        }
        void Goster()
        {
            string metn = "";
            for (int k = 0; k < xana.Length; k++)
            {
                metn = metn + xana[k] + " ";
            }
            label1.Text = metn;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Hərf daxil edin", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string simvol = textBox1.Text.ToLower();
                textBox1.Clear();
                bool var = false;
                for (int k = 0; k < soz.Length; k++)
                {
                    if (soz.Substring(k, 1) == simvol)
                    {
                        xana[k] = simvol;
                        var = true;
                    }
                }
                if (var == false)
                {
                    haqq--;
                    label2.Text = "Qalan can: " + haqq;
                }
                Goster();
                bool bitdi = true;
                for (int k = 0; k < xana.Length; k++)
                {
                    if (xana[k] == "_")
                    {
                        bitdi = false;
                    }
                }
                if (bitdi == true)
                {
                    MessageBox.Show("Doğru tapıldı! Söz: " + soz, "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    button1.Enabled = false;
                    textBox1.Enabled = false;
                }
                else if (haqq == 0)
                {
                    MessageBox.Show("Uduzdunuz! Söz: " + soz, "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    button1.Enabled = false;
                    textBox1.Enabled = false;
                }
            }
        }
    }
}