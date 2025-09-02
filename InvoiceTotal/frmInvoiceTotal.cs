using System.Text;

namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        int numberOfInvoices = 0;
        decimal totalOfInvoices = 0m;
        decimal avgOfInvoices = 0m;

        decimal largestAmt = 0;
        decimal smallestAmt = 0;

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal subtotal = Convert.ToDecimal(txtEnterSubtotal.Text);
            decimal discountPct = .25m;
            decimal discountAmt = Math.Round((subtotal * discountPct), 2);
            decimal invoiceTotal = Math.Round((subtotal - discountAmt), 2);

            txtSubtotal.Text = subtotal.ToString("c");
            txtDiscountPct.Text = discountPct.ToString("p1");
            txtDiscountAmt.Text = discountAmt.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            numberOfInvoices++;
            totalOfInvoices += invoiceTotal;
            avgOfInvoices = totalOfInvoices / numberOfInvoices;
            largestAmt = Math.Max(largestAmt, invoiceTotal);
            if (smallestAmt == 0)
            {
                smallestAmt = invoiceTotal;
            }
            smallestAmt = Math.Min(smallestAmt, invoiceTotal);

            txtNumberOfInvoices.Text = numberOfInvoices.ToString();
            txtTotalOfInvoices.Text = totalOfInvoices.ToString("c");
            txtAverageOfInvoices.Text = avgOfInvoices.ToString("c");
            txtLargestInvoice.Text = largestAmt.ToString("c");
            txtSmallestInvoice.Text = smallestAmt.ToString("c");

            txtEnterSubtotal.Text = "";
            txtEnterSubtotal.Focus();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            numberOfInvoices = 0;
            totalOfInvoices = 0;
            avgOfInvoices = 0;
            largestAmt = 0;
            smallestAmt = 0;

            txtNumberOfInvoices.Text = "";
            txtTotalOfInvoices.Text = "";
            txtAverageOfInvoices.Text = "";
            txtLargestInvoice.Text = "";
            txtSmallestInvoice.Text = "";

            txtEnterSubtotal.Focus();
        }
    }
}