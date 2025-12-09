using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ChangeDetails : Form
    {


        private void ChangeDetails_Load(object sender, EventArgs e)
        {

        }

        public string UserNameValue
        {
            get => textBoxUsername.Text;
            set => textBoxUsername.Text = value;


        }



        public string PasswordValue
        {
            get => textBoxPassword.Text;
            set => textBoxPassword.Text = value;
        }

        public ChangeDetails()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Details have been changed successfully.",
                        "Changed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;   // tells HomeMenu that it was changed
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;  
            this.Close();
        }
    }
}
