using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Assignment6_PhoneUpdated
{
    public partial class MainForm : Form
    {
        private readonly IPersonDataSource dataSource; // Data source interface

        public MainForm(IPersonDataSource ds)
        {
            InitializeComponent();
            dataSource = ds;

            // Load data
            personBindingSource.DataSource = dataSource.GetPeople();

            // Fix DataGridView
            dgvPeople.ReadOnly = true; // Make DataGridView read-only
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;

            dgvPeople.DataBindingComplete += (s, e) =>
            {
                if (dgvPeople.Columns.Contains("Id"))
                    dgvPeople.Columns["Id"].Visible = false;
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            personBindingSource.EndEdit();
            dataSource.SaveChanges();
            ApplyFilter();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var person = (Person)personBindingSource.Current; // Get current person
            if (person == null) return;

            dataSource.DeletePerson(person);
            dataSource.SaveChanges();
            ApplyFilter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddPersonForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK) // Ai helped write this couldn't figure it out myself
                {
                    var p = new Person
                    {
                        Name = dlg.PersonName,
                        Phone = dlg.PersonPhone
                    };

                    dataSource.AddPerson(p); // Filter as user types (W3schools helped me with this one)
                    dataSource.SaveChanges();
                    ApplyFilter();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) // Filter as user types
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string filter = txtSearch.Text?.Trim().ToLower() ?? "";
            personBindingSource.DataSource = dataSource.GetPeople(filter);
        }
    }
}