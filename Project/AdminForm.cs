using System.Data;

namespace Project
{
    public partial class AdminForm : Form
    {
        private readonly LoginForm loginForm;
        private bool loggingOut = false;
        TCMSContext contextObj = new TCMSContext();

        public AdminForm(LoginForm login)
        {
            InitializeComponent();
            loginForm = login;

            // Closing the admin window with the X exits the app (but not when logging out)
            this.FormClosed += (s, e) =>
            {
                if (!loggingOut) Application.Exit();
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var secOBJ = new Secretary
            {
                Name = nameTxtbox.Text,
                Address = addressTxtbox.Text,
                Username = usernameTxtbox.Text,
                Password = passwordTxtbox.Text
            };

            contextObj.Secretaries.Add(secOBJ);
            contextObj.SaveChanges();

            MessageBox.Show("Added a new secretary successfully.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //search done by id
            if (!int.TryParse(idTxtbox.Text, out int id))
            {
                MessageBox.Show("Please enter a valid numeric ID.");
                return;
            }

            Secretary? updatingObj = contextObj.Secretaries.FirstOrDefault(n => n.ID == id);
            if (updatingObj == null)
            {
                MessageBox.Show("No secretary found with that ID.");
                return;
            }

            if (nameTxtbox.Text != "") { updatingObj.Name = nameTxtbox.Text; }
            if (addressTxtbox.Text != "") { updatingObj.Address = addressTxtbox.Text; }
            if (usernameTxtbox.Text != "") { updatingObj.Username = usernameTxtbox.Text; }
            if (passwordTxtbox.Text != "") { updatingObj.Password = passwordTxtbox.Text; }

            contextObj.SaveChanges();
            MessageBox.Show($"Updated secretary #{updatingObj.ID} successfully.");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //add all secretaries to the var, show it on the datagrid
            var result = contextObj.Secretaries.ToList();
            dataGridView1.DataSource = result;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Logging out", "Login Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            loggingOut = true;
            loginForm.Show();
            this.Close();
        }
    }
}