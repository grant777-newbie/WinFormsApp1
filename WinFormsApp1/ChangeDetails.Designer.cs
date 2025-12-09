namespace WinFormsApp1
{
    partial class ChangeDetails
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
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            btnChange = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // textBoxUsername
            // 
            textBoxUsername.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(262, 101);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "New Username...";
            textBoxUsername.Size = new Size(233, 36);
            textBoxUsername.TabIndex = 1;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(262, 165);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "New Password...";
            textBoxPassword.Size = new Size(233, 36);
            textBoxPassword.TabIndex = 2;
            // 
            // btnChange
            // 
            btnChange.Location = new Point(173, 256);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(115, 55);
            btnChange.TabIndex = 3;
            btnChange.Text = "Change";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(451, 256);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 55);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ChangeDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnChange);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Name = "ChangeDetails";
            Text = "ChangeDetails";
            Load += ChangeDetails_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private Button btnChange;
        private Button btnCancel;
    }
}