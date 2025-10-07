namespace AppDoubleList
{
    public partial class Form1 : Form
    {
        private DoubleList MyList;
        public Form1()
        {
            InitializeComponent();
            MyList = new DoubleList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            if (txtData.Text == "") 
            {
                MessageBox.Show("Enter data");
                    return;
            }

            int data;
            data = int.Parse(txtData.Text);

            if (MyList.Exists(data))
            {
                MessageBox.Show("The data already exists in the list");
                return;
            }
            txtData.Clear();
            txtData.Focus();
            Node n = new Node(data);
            MyList.Add(n);
            txtList.Text = MyList.ToString();

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (txtData.Text == "")
            {
                MessageBox.Show("Enter data");
                return;
            }

            int data;
            data = int.Parse(txtData.Text);

            if (!MyList.Exists(data))
            {
                MessageBox.Show("The data don´t exists in the list");
                return;
            }
            MyList.Remove(data);
            txtList.Text = MyList.ToString();
            txtData.Clear();
            txtData.Focus();

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string datas = MyList.Show();
            MessageBox.Show(datas, "List Countain");
        }

        private void btnReverseShow_Click(object sender, EventArgs e)
        {
            string datas = MyList.ReverseShow();
            MessageBox.Show(datas, "List Countain");
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            int count = MyList.Count();
            MessageBox.Show($"The list countain {count} elements ");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            MyList.Clear();
            txtList.Text = MyList.ToString();
        }
       
    }
}
