namespace APP
{
    partial class frmCreateUser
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
            txtEmail = new TextBox();
            label2 = new Label();
            txtPasswd = new TextBox();
            label3 = new Label();
            cboxActive = new ComboBox();
            btnInsert = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 12);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "Correo";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(134, 9);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(239, 27);
            txtEmail.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 45);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 0;
            label2.Text = "Contraseña";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPasswd
            // 
            txtPasswd.Location = new Point(134, 42);
            txtPasswd.Name = "txtPasswd";
            txtPasswd.Size = new Size(239, 27);
            txtPasswd.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 78);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 0;
            label3.Text = "Estado";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboxActive
            // 
            cboxActive.FormattingEnabled = true;
            cboxActive.Location = new Point(134, 75);
            cboxActive.Name = "cboxActive";
            cboxActive.Size = new Size(239, 28);
            cboxActive.TabIndex = 2;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(279, 109);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(94, 29);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Guardar";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // frmCreateUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 148);
            Controls.Add(btnInsert);
            Controls.Add(cboxActive);
            Controls.Add(label3);
            Controls.Add(txtPasswd);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            Name = "frmCreateUser";
            Text = "frmCreateUser";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private TextBox txtPasswd;
        private Label label3;
        private ComboBox cboxActive;
        private Button btnInsert;
    }
}