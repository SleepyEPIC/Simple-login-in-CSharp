namespace Project
{
    public partial class LoginForm : Form
    {
        TCMSContext ctxObj = new TCMSContext();

        //Enum variable to check what login page the user should be faced with
        public enum loginType
        {
            Admin,
            Secretary,
            Failed,
            Empty
        }

        //Hardcoded admin login info
        string adminUsername = "admin";
        string adminPassword = "admin";

        public LoginForm()
        {
            InitializeComponent();
        }

        private loginType getLoginType(string username, string password)
        {
            if (username == "" || password == "") { return loginType.Empty; }

            if (username == adminUsername && password == adminPassword) { return loginType.Admin; }

            if (ctxObj.Secretaries.Any(n => n.Username == username && n.Password == password)) { return loginType.Secretary; }

            return loginType.Failed;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loginType loginVar = getLoginType(usernameTxtbox.Text, passwordTxtbox.Text);

            switch (loginVar)
            {
                case loginType.Admin:
                    this.Hide();
                    MessageBox.Show("Admin login successful", "Login Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    new AdminTabs(this).Show();
                    break;

                case loginType.Secretary:
                    this.Hide();
                    MessageBox.Show("Secretary login successful", "Login Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    new SecertaryForm(this).Show();
                    break;

                case loginType.Failed:
                    MessageBox.Show("Wrong login information, try again", "Login Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                default:
                    MessageBox.Show("A field was left empty, try again", "Login Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        // Keep this method: the designer file wires it to the Load event
        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}