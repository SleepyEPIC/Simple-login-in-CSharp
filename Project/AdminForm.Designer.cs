namespace Project
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            nameTxtbox = new TextBox();
            button1 = new Button();
            addressTxtbox = new TextBox();
            label2 = new Label();
            usernameTxtbox = new TextBox();
            label3 = new Label();
            passwordTxtbox = new TextBox();
            label4 = new Label();
            button2 = new Button();
            idTxtbox = new TextBox();
            label5 = new Label();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 81);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // nameTxtbox
            // 
            nameTxtbox.Location = new Point(105, 77);
            nameTxtbox.Margin = new Padding(3, 4, 3, 4);
            nameTxtbox.Name = "nameTxtbox";
            nameTxtbox.Size = new Size(154, 27);
            nameTxtbox.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(105, 244);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(154, 31);
            button1.TabIndex = 2;
            button1.Text = "Add Secretary";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // addressTxtbox
            // 
            addressTxtbox.Location = new Point(105, 116);
            addressTxtbox.Margin = new Padding(3, 4, 3, 4);
            addressTxtbox.Name = "addressTxtbox";
            addressTxtbox.Size = new Size(154, 27);
            addressTxtbox.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 120);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 3;
            label2.Text = "Address";
            // 
            // usernameTxtbox
            // 
            usernameTxtbox.Location = new Point(105, 155);
            usernameTxtbox.Margin = new Padding(3, 4, 3, 4);
            usernameTxtbox.Name = "usernameTxtbox";
            usernameTxtbox.Size = new Size(154, 27);
            usernameTxtbox.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 159);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 5;
            label3.Text = "Username";
            // 
            // passwordTxtbox
            // 
            passwordTxtbox.Location = new Point(105, 193);
            passwordTxtbox.Margin = new Padding(3, 4, 3, 4);
            passwordTxtbox.Name = "passwordTxtbox";
            passwordTxtbox.Size = new Size(154, 27);
            passwordTxtbox.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 197);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 7;
            label4.Text = "Password";
            // 
            // button2
            // 
            button2.Location = new Point(105, 283);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(154, 31);
            button2.TabIndex = 9;
            button2.Text = "Update Secretary";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // idTxtbox
            // 
            idTxtbox.Location = new Point(105, 39);
            idTxtbox.Margin = new Padding(3, 4, 3, 4);
            idTxtbox.Name = "idTxtbox";
            idTxtbox.Size = new Size(154, 27);
            idTxtbox.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 43);
            label5.Name = "label5";
            label5.Size = new Size(24, 20);
            label5.TabIndex = 10;
            label5.Text = "ID";
            // 
            // button3
            // 
            button3.Location = new Point(105, 321);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(154, 31);
            button3.TabIndex = 12;
            button3.Text = "Show All Secretaries";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(279, 39);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(611, 313);
            dataGridView1.TabIndex = 13;
            // 
            // button4
            // 
            button4.Location = new Point(13, 244);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(86, 70);
            button4.TabIndex = 14;
            button4.Text = "LOG OUT";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 379);
            Controls.Add(button4);
            Controls.Add(dataGridView1);
            Controls.Add(button3);
            Controls.Add(idTxtbox);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(passwordTxtbox);
            Controls.Add(label4);
            Controls.Add(usernameTxtbox);
            Controls.Add(label3);
            Controls.Add(addressTxtbox);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(nameTxtbox);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminForm";
            Text = "Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nameTxtbox;
        private Button button1;
        private TextBox addressTxtbox;
        private Label label2;
        private TextBox usernameTxtbox;
        private Label label3;
        private TextBox passwordTxtbox;
        private Label label4;
        private Button button2;
        private TextBox idTxtbox;
        private Label label5;
        private Button button3;
        private DataGridView dataGridView1;
        private Button button4;
    }
}