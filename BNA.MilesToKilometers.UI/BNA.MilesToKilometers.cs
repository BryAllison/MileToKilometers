namespace BNA.MilesToKilometers.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Exits the application
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clears txtMiles and Calculated lblKm 
            txtMiles.Text = string.Empty;
            lblKm.Text = string.Empty;
            txtMiles.Focus();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                //Declaring variables
                double dblMiles;
                double dblKm;

                // Gets input value from txtMiles
                dblMiles = Convert.ToDouble(txtMiles.Text);

                // Formula to calculate miles to km
                dblKm = dblMiles * 1.61;

                // Displays calculated conversion to lblKm
                lblKm.Text = dblKm.ToString();



            }
            catch (FormatException)
            {
                MessageBox.Show("Enter a valid number for miles.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void txtMiles_TextChanged(object sender, EventArgs e)
        {
            // Clears calculated value of lblKm when text is changed

            lblKm.Text = string.Empty;
           
        }
    }
}
