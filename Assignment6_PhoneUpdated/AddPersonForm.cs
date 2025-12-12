using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Assignment6_PhoneUpdated
{
    public partial class AddPersonForm : Form
    {
        public string PersonName { get; private set; }
        public string PersonPhone { get; private set; }

        private System.Windows.Forms.TextBox txtPhone;

        public AddPersonForm()
        {
            InitializeComponent();

            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtPhone.Location = new System.Drawing.Point(100, 50); // Adjust location as needed
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(200, 23); // Adjust size as needed
            this.Controls.Add(this.txtPhone);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required");
                return;
            }

            PersonName = txtName.Text.Trim();
            PersonPhone = txtPhone.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}