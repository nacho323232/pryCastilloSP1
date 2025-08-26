namespace pryCastilloSP1
{
    partial class frmPrincipal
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
            lblBienvenido = new Label();
            lblLogo = new Label();
            SuspendLayout();
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.Font = new Font("Segoe UI", 26F);
            lblBienvenido.Location = new Point(307, 127);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(191, 47);
            lblBienvenido.TabIndex = 0;
            lblBienvenido.Text = "Bienvenido";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Brown;
            lblLogo.Font = new Font("Segoe UI", 26F);
            lblLogo.Location = new Point(288, 200);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(226, 47);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "Sintepart SRL";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblLogo);
            Controls.Add(lblBienvenido);
            Name = "frmPrincipal";
            Text = "Principal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenido;
        private Label lblLogo;
    }
}