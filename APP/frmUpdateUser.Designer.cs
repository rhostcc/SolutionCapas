namespace APP
{
    partial class frmUpdateUser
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
            btnUpdate = new Button();
            cboxActive = new ComboBox();
            label3 = new Label();
            txtPasswd = new TextBox();
            label2 = new Label();
            txtEmail = new TextBox();
            label1 = new Label();
            label4 = new Label();
            txtId = new TextBox();
            SuspendLayout();
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(244, 148);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Actualizar";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // cboxActive
            // 
            cboxActive.FormattingEnabled = true;
            cboxActive.Location = new Point(99, 114);
            cboxActive.Name = "cboxActive";
            cboxActive.Size = new Size(239, 28);
            cboxActive.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 117);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 4;
            label3.Text = "Estado";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPasswd
            // 
            txtPasswd.Location = new Point(99, 81);
            txtPasswd.Name = "txtPasswd";
            txtPasswd.Size = new Size(239, 27);
            txtPasswd.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 84);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 5;
            label2.Text = "Contraseña";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(99, 48);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(239, 27);
            txtEmail.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 51);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 6;
            label1.Text = "Correo";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(71, 18);
            label4.Name = "label4";
            label4.Size = new Size(22, 20);
            label4.TabIndex = 6;
            label4.Text = "Id";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(99, 15);
            txtId.Name = "txtId";
            txtId.Size = new Size(239, 27);
            txtId.TabIndex = 8;
            // 
            // frmUpdateUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(352, 187);
            Controls.Add(btnUpdate);
            Controls.Add(cboxActive);
            Controls.Add(label3);
            Controls.Add(txtPasswd);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            Name = "frmUpdateUser";
            Text = "frmUpdateUser";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdate;
        private ComboBox cboxActive;
        private Label label3;
        private TextBox txtPasswd;
        private Label label2;
        private TextBox txtEmail;
        private Label label1;
        private Label label4;
        private TextBox txtId;
    }
}