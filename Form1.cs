using PizzaProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace PizzaProject
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }

        string UpdadeToppingList()
        {
            string sTopping = "";
            if (tomchkBox.Checked)
            {
                sTopping += " Tomatoes";
            }
            if (mshrchkBox.Checked)
            {
                sTopping += ", Mushrooms";
            }
            if (chschkBox.Checked)
            {
                sTopping += ", Extra Chees";
            }
            if (onchkBox.Checked)
            {
                sTopping += ", Onion";
            }
            if (olvschkBox.Checked)
            {
                sTopping += ", Olives";
            }
            if (grnpepchkBox.Checked)
            {
                sTopping += ", Green Pepper";
            }
            if (sTopping.StartsWith(","))
            {
                sTopping = sTopping.Substring(1, sTopping.Length - 1).Trim();
            }
            if (sTopping == "")
            {
                sTopping = " No Topping";
            }

            return sTopping;
        }
        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (thnrdBtn.Checked == true)
            {
                crslab.Text = "Thin Crust";
                return;
            }
            if (thkrdBtn.Checked == true)
            {
                crslab.Text = "Thick Crust";
                return;
            }



        }
        float CalculateToppingTotalPrice()
        {
            float Total = 0;
            if (tomchkBox.Checked)
            {
                Total += Convert.ToSingle(tomchkBox.Tag);
            }
            if (mshrchkBox.Checked)
            {
                Total += Convert.ToSingle(mshrchkBox.Tag);
            }
            if (chschkBox.Checked)
            {
                Total += Convert.ToSingle(chschkBox.Tag);
            }
            if (onchkBox.Checked)
            {
                Total += Convert.ToSingle(onchkBox.Tag);
            }
            if (olvschkBox.Checked)
            {
                Total += Convert.ToSingle(olvschkBox.Tag);
            }
            if (grnpepchkBox.Checked)
            {
                Total += Convert.ToSingle(grnpepchkBox.Tag);
            }
            return Total;
        }
        float GetTotalPriceSize()
        {
            float Total = 0;
            if (smlradBtn.Checked)
            {
                Total = Convert.ToSingle(smlradBtn.Tag);
            }
            if (mdrdBtn.Checked)
            {
                Total = Convert.ToSingle(mdrdBtn.Tag);
            }
            if (lrgrdBtn.Checked)
            {
                Total = Convert.ToSingle(lrgrdBtn.Tag);
            }
            return Total;
        }
        float GetTotalPriceCrust()
        {
            float Total = 0;
            if (thnrdBtn.Checked)
            {
                Total = Convert.ToSingle(thnrdBtn.Tag);
            }
            if (thkrdBtn.Checked)
            {
                Total = Convert.ToSingle(thkrdBtn.Tag);
            }
            return Total;
        }
        float TotalPrice()
        {
            return GetTotalPriceSize() + CalculateToppingTotalPrice() + GetTotalPriceCrust();
        }
        void UpdateTotalPrice()
        {
            topriclabel.Text = "$" + Convert.ToString(TotalPrice() * (float)(numericUpDown1.Value));
        }

        void _UpdateSize()
        {
            UpdateTotalPrice();
            if (smlradBtn.Checked)
            {
                sizlab.Text = "Small";
                return;
            }
            if (mdrdBtn.Checked)
            {
                sizlab.Text = "Meduim";
                return;
            }
            if (lrgrdBtn.Checked)
            {
                sizlab.Text = "Larg";
                return;
            }
        }
        private void tomchkBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();
        }
        private void chschkBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();
        }
        private void mshrchkBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();

        }
        private void onchkBox_CheckedChanged(object sender, EventArgs e)
        {

            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();

        }
        private void olvschkBox_CheckedChanged(object sender, EventArgs e)
        {

            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();

        }
        private void grnpepchkBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            tptxtlab.Text = UpdadeToppingList();


        }

        private void smlrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateSize();

        }

        private void mdrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateSize();

        }

        private void lrgrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateSize();
        }

        private void thnrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void thkrdBtn_CheckedChanged(object sender, EventArgs e)
        {

            UpdateCrust();
        }

        private void etrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            whrEtlab.Text = "Eat In";
        }

        private void tkrdBtn_CheckedChanged(object sender, EventArgs e)
        {
            whrEtlab.Text = "Take Out";

        }

        private void btnordpza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure ? ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.OK)
            {

                while (progressBar1.Value < progressBar1.Maximum)
                {
                    Thread.Sleep(50);
                    progressBar1.Value += 5;
                    label3.Text = (((float)progressBar1.Value / progressBar1.Maximum) * 100) + "%";
                    progressBar1.Refresh();
                    label3.Refresh();
                }
                topgrpBox.Enabled = false;
                sizgrpBox.Enabled = false;
                crsgrpBox.Enabled = false;
                whrEatgrpBox.Enabled = false;
                btnordpza.Enabled = false;
                numericUpDown1.Enabled = false;
                lblPacits.Enabled = false;
                lblDateOperator.Text = dateTimePicker1.Value.ToString();

                progressBar1.Value = 0;
                progressBar1.Maximum = 100;
                progressBar1.Minimum = 0;

            }


        }

        private void btnrstpza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure ? ", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                label3.Text = "0%";
                lblDateOperator.Text = "";

                sizlab.Text = "";
                crslab.Text = "";

                btnordpza.Enabled = true;

                sizgrpBox.Enabled = true;
                smlradBtn.Checked = false;
                mdrdBtn.Checked = false;
                lrgrdBtn.Checked = false;

                crsgrpBox.Enabled = true;
                thnrdBtn.Checked = false;
                thkrdBtn.Checked = false;

                topgrpBox.Enabled = true;
                foreach(Control control in topgrpBox.Controls)
                {
                    if (control is CheckBox)
                    {
                        ((CheckBox)control).Checked = false;
                    }
                }
                

                whrEatgrpBox.Enabled = true;
                etrdBtn.Checked = false;
                tkrdBtn.Checked = false;

                numericUpDown1.Enabled = true;
                numericUpDown1.Value = 1;
                lblPacits.Enabled = true;

            }

        }

        private void btnbaklogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void ColorButtonBack(object sender, EventArgs e)
        {
            btnbaklogin.BackColor = Color.DarkOliveGreen;
        }

        private void ChangePictureAdd(object sender, EventArgs e)
        {

        }
    }
}
