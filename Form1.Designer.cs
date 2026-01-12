namespace PasswordManager
{
    partial class Form1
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
            RegisterItemButton = new Button();
            ItemEditButton = new Button();
            CategorySelectComboBox = new ComboBox();
            CategoryItemsListBox = new ListBox();
            LoginIdTextBox = new TextBox();
            MailAddressTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            NoteTextBox = new TextBox();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // RegisterItemButton
            // 
            RegisterItemButton.Location = new Point(28, 33);
            RegisterItemButton.Name = "RegisterItemButton";
            RegisterItemButton.Size = new Size(161, 34);
            RegisterItemButton.TabIndex = 0;
            RegisterItemButton.Text = "パスワードの登録";
            RegisterItemButton.UseVisualStyleBackColor = true;
            // 
            // ItemEditButton
            // 
            ItemEditButton.Location = new Point(15, 335);
            ItemEditButton.Name = "ItemEditButton";
            ItemEditButton.Size = new Size(161, 34);
            ItemEditButton.TabIndex = 1;
            ItemEditButton.Text = "編集";
            ItemEditButton.UseVisualStyleBackColor = true;
            // 
            // CategorySelectComboBox
            // 
            CategorySelectComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            CategorySelectComboBox.FormattingEnabled = true;
            CategorySelectComboBox.Location = new Point(28, 107);
            CategorySelectComboBox.Name = "CategorySelectComboBox";
            CategorySelectComboBox.Size = new Size(161, 23);
            CategorySelectComboBox.TabIndex = 2;
            // 
            // CategoryItemsListBox
            // 
            CategoryItemsListBox.FormattingEnabled = true;
            CategoryItemsListBox.Location = new Point(28, 162);
            CategoryItemsListBox.Name = "CategoryItemsListBox";
            CategoryItemsListBox.Size = new Size(171, 394);
            CategoryItemsListBox.TabIndex = 3;
            // 
            // LoginIdTextBox
            // 
            LoginIdTextBox.Location = new Point(15, 54);
            LoginIdTextBox.Name = "LoginIdTextBox";
            LoginIdTextBox.ReadOnly = true;
            LoginIdTextBox.Size = new Size(158, 23);
            LoginIdTextBox.TabIndex = 4;
            LoginIdTextBox.TextChanged += textBox1_TextChanged;
            // 
            // MailAddressTextBox
            // 
            MailAddressTextBox.Location = new Point(15, 133);
            MailAddressTextBox.Name = "MailAddressTextBox";
            MailAddressTextBox.Size = new Size(158, 23);
            MailAddressTextBox.TabIndex = 5;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(15, 212);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(158, 23);
            PasswordTextBox.TabIndex = 6;
            // 
            // NoteTextBox
            // 
            NoteTextBox.Location = new Point(15, 291);
            NoteTextBox.Name = "NoteTextBox";
            NoteTextBox.Size = new Size(158, 23);
            NoteTextBox.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(LoginIdTextBox);
            groupBox1.Controls.Add(ItemEditButton);
            groupBox1.Controls.Add(NoteTextBox);
            groupBox1.Controls.Add(MailAddressTextBox);
            groupBox1.Controls.Add(PasswordTextBox);
            groupBox1.Location = new Point(235, 162);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(195, 394);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "該当なし";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 273);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 14;
            label6.Text = "【 その他 】";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 194);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 13;
            label5.Text = "【 パスワード 】";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 115);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 12;
            label4.Text = "【 メールアドレス 】";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 36);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 11;
            label3.Text = "【 ログインID 】";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 89);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 9;
            label1.Text = "■ カテゴリ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 144);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 10;
            label2.Text = "■ パスワード一覧";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 574);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(CategoryItemsListBox);
            Controls.Add(CategorySelectComboBox);
            Controls.Add(RegisterItemButton);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button RegisterItemButton;
        private Button ItemEditButton;
        private ComboBox CategorySelectComboBox;
        private ListBox CategoryItemsListBox;
        private TextBox LoginIdTextBox;
        private TextBox MailAddressTextBox;
        private TextBox PasswordTextBox;
        private TextBox NoteTextBox;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
    }
}
