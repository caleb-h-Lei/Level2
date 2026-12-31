namespace WinFormsApp1
{
    public partial class Form1 : Form
    {// 第2章變數宣告、第5章陣列、第4章Random亂數物件
        Random rnd = new Random();
        string[] shops = new string[] { "丹丹漢堡", "摩斯漢堡", "麥當勞", "21Plus", "會員制餐廳", "八方雲集" };
        public Form1()
        {
            InitializeComponent();
        }
        string[] R = { "丹丹漢堡", "KFC", "麥當勞", "21Plus", "摩斯漢堡", "會員制餐廳" };
        Random Random = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            tmrRoll.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < shops.Length; i++)
            {
                lstShops.Items.Add(shops[i]);
            }

            lblResult.Text = "今天吃？";
            tmrRoll.Interval = 100;
            tmrRoll.Enabled = false;
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (lstShops.Items.Count > 0)
            {
                int index = rnd.Next(0, lstShops.Items.Count);
                lblResult.Text = lstShops.Items[index].ToString();
                lblResult.ForeColor = Color.Red;

            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (lstShops.Items.Count > 0)
            {
                tmrRoll.Enabled = true;
                lblResult.ForeColor = Color.Black;

            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            tmrRoll.Enabled = false;
            lblResult.ForeColor = Color.Red;

        }

        private void tmrRoll_Tick(object sender, EventArgs e)
        {
            Random r= new Random();
            lblResult.Text = R[r.Next(R.Length)];
        }
    }
}
