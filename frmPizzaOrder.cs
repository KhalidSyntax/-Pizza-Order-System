using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class frmPizzaOrder: Form
    {
        public frmPizzaOrder()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
               lblSize.Text = "Small";
                return;
            }

            if (rbMedium.Checked)
            {
               lblSize.Text = "Medium";
                return;
            }

            if(rbLarge.Checked)
            {
               lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCurstType()
        {
            UpdateTotalPrice();

            if (rbThin.Checked)
            {
                lblCurst.Text = "Thin Curst";
                return;
            }

            if (rbThick.Checked)
            {
                lblCurst.Text = "Thick Curst";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";

            if (chkChees.Checked)
                sToppings = "Extra Chees";
            if (chkOnion.Checked)
                sToppings += ", Onion";
            if (chkMushrooms.Checked)
                sToppings += ", Mushrooms";
            if (chkOlives.Checked)
                sToppings += ", Olives";
            if (chkTomatoes.Checked)
                sToppings += ", Tomatoes";
            if (chkPepper.Checked)
                sToppings += ", Green Peppers";

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }

            if (sToppings == "")
            {
                lblToppings.Text = "No Toppings";
                return;
            }

            lblToppings.Text = sToppings;

        }

        void WhereToEat()
        {
            if (rbEatIn.Checked)
            {
                lblEat.Text = "Eat In";
                return;
            }

            if (rbTakeOut.Checked)
            {
                lblEat.Text = "Take Out";
                return;
            }
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);

            else if (rbMedium.Checked)
                return Convert.ToSingle(rbMedium.Tag);
            else
                return Convert.ToSingle(rbLarge.Tag);
        }

        float GetSelectedCrutPrice()
        {
            if (rbThin.Checked)
                return Convert.ToSingle(rbThin.Tag);
            else
                return Convert.ToSingle(rbThick.Tag);
        }

        float CalculateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chkChees.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkChees.Tag);
            if(chkOnion.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOnion.Tag);

            if (chkMushrooms.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);
            if (chkOlives.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOlives.Tag);

            if (chkTomatoes.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkTomatoes.Tag);
            if (chkPepper.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkPepper.Tag);

            return ToppingsTotalPrice;
        }

        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice() + GetSelectedCrutPrice() + CalculateToppingsPrice()) * (float)(numTotalNumber.Value);
        }

        void UpdateTotalPrice()
        {
            lblTotlePrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateCurstType();
            UpdateToppings();
            WhereToEat();
            UpdateTotalPrice();
        }

        void ResetForm()
        {
            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;

            rbMedium.Checked = true;
            rbThin.Checked = true;
            rbEatIn.Checked = true;
            btnOrder.Enabled = true;

            chkChees.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkTomatoes.Checked = false;
            chkMushrooms.Checked = false;
            chkPepper.Checked = false;

            numTotalNumber.Enabled = true;
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCurstType();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCurstType();
        }

        private void chkChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkPepper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void lblEat_Click(object sender, EventArgs e)
        {
            WhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            WhereToEat();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Confirm Order",
                "Confirm",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if(result==DialogResult.OK)
            {
                MessageBox.Show(
                    "Order Placed Successfully",
                    "Success",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);

                gbSize.Enabled = false;
                gbCrust.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;

                btnOrder.Enabled = false;
                numTotalNumber.Enabled = false;
            }
            else
                MessageBox.Show(
                    "Update your order",
                    "Update",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Exclamation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void frmPizzaOrder_Load(object sender, EventArgs e)
        {
            ResetForm();

            UpdateOrderSummary();
        }

        private void numTotalNumber_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}
