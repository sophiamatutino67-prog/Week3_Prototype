
using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class frmQueue : Form
    {
        public frmQueue()
        {
            InitializeComponent();
        }

        // ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter a name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return;
            }

            lstQueue.Items.Add(name);

            txtName.Clear();
            txtName.Focus();

            lblStatus.Text = "Successfully added " + name + " to the queue.";
        }

        // REMOVE BUTTON
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a name to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove the selected name?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string removedName = lstQueue.SelectedItem.ToString() ?? "Selected item";

                lstQueue.Items.Remove(lstQueue.SelectedItem);

                lblStatus.Text = removedName + " was removed from the queue.";
            }
            else
            {
                lblStatus.Text = "Removal cancelled.";
            }
        }

        // EXISTING DESIGNER EVENTS
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
