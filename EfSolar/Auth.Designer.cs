namespace EfSolar
{
    partial class Auth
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
            button1 = new Button();
            button2 = new Button();
            loginText = new TextBox();
            pwdText = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(91, 237);
            button1.Name = "button1";
            button1.Size = new Size(201, 50);
            button1.TabIndex = 0;
            button1.Text = "Войти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(91, 304);
            button2.Name = "button2";
            button2.Size = new Size(201, 58);
            button2.TabIndex = 1;
            button2.Text = "Зайти как гость";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // loginText
            // 
            loginText.Location = new Point(124, 72);
            loginText.Name = "loginText";
            loginText.Size = new Size(125, 27);
            loginText.TabIndex = 2;
            loginText.Text = "94d5ous@gmail.com";
            // 
            // pwdText
            // 
            pwdText.Location = new Point(124, 150);
            pwdText.Name = "pwdText";
            pwdText.Size = new Size(125, 27);
            pwdText.TabIndex = 3;
            pwdText.Text = "uzWC67";
            // 
            // Auth
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 420);
            Controls.Add(pwdText);
            Controls.Add(loginText);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Auth";
            Text = "Авторизация";
            Load += Auth_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox loginText;
        private TextBox pwdText;
    }
}
