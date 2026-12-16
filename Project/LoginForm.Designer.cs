namespace Project
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            usernameTxtbox = new TextBox();
            passwordTxtbox = new TextBox();
            label2 = new Label();
            loginBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(106, 105);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // usernameTxtbox
            // 
            usernameTxtbox.Location = new Point(172, 102);
            usernameTxtbox.Name = "usernameTxtbox";
            usernameTxtbox.Size = new Size(202, 23);
            usernameTxtbox.TabIndex = 2;
            // 
            // passwordTxtbox
            // 
            passwordTxtbox.Location = new Point(172, 145);
            passwordTxtbox.Name = "passwordTxtbox";
            passwordTxtbox.PasswordChar = '*';
            passwordTxtbox.Size = new Size(202, 23);
            passwordTxtbox.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 148);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // loginBtn
            // 
            loginBtn.Location = new Point(224, 186);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(88, 34);
            loginBtn.TabIndex = 5;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += button1_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 279);
            Controls.Add(loginBtn);
            Controls.Add(passwordTxtbox);
            Controls.Add(label2);
            Controls.Add(usernameTxtbox);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "Login Page";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox usernameTxtbox;
        private TextBox passwordTxtbox;
        private Label label2;
        private Button loginBtn;
    }
}
