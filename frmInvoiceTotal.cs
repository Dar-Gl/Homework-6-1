namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string customerType = txtCustomerType.Text.Trim();
            decimal subtotal = Convert.ToDecimal(txtSubtotal.Text);

            decimal discountPercent = 0m;
            /*
            if (customerType == "R")
            {
                ...
            }
            else if (customerType == "C")
            {
                ...
            }
            else if (customerType == "T")
            {
                ...
            }
            else
            {
                ...
            }
            */
            // Step 5: switch statement (handles R, C, T but not r, c, t)
            switch (customerType)
            {
                case "R":
                    if (subtotal >= 500m)
                        discountPercent = .30m;
                    else if (subtotal >= 250m)
                        discountPercent = .25m;
                    else
                        discountPercent = 0m;
                    break;

                case "C":
                    discountPercent = .20m;
                    break;

                case "T":
                    if (subtotal >= 500m)
                        discountPercent = .50m;
                    else
                        discountPercent = .40m;
                    break;

                default:
                    discountPercent = .10m;
                    break;
            }

            decimal discountAmount = subtotal * discountPercent;
            decimal invoiceTotal = subtotal - discountAmount;

            txtDiscountPct.Text = discountPercent.ToString("p1");
            txtDiscountAmt.Text = discountAmount.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            txtCustomerType.Focus();
        }

        decimal discountAmount = subtotal * discountPercent;
            decimal invoiceTotal = subtotal - discountAmount;

            txtDiscountPct.Text = discountPercent.ToString("p1");
            txtDiscountAmt.Text = discountAmount.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            txtCustomerType.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}