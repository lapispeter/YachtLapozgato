using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;


namespace YachtLapozgato
{
    public partial class Form1 : Form
    {
        private List<Yacht> yachtList = new List<Yacht>();
        private int actual = 0;

        public Form1()
        {
            InitializeComponent();

            yachtList = Storage.ReadContent();

            if (yachtList != null && yachtList.Count > 0)
            {
                FillFields(0);
            }
        }

        private void FillFields(int index)
        {
            Yacht y = yachtList[index];

            txtId.Text = y.Id;
            txtName.Text = y.Name;
            txtDate.Text = y.Date;
            txtCategory.Text = y.Category;
            txtAmount.Text = y.Amount;
            txtNote.Text = y.Note;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (actual <= 0)
                return;

            actual--;
            FillFields(actual);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (actual >= yachtList.Count - 1)
                return;

            actual++;
            FillFields(actual);
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
