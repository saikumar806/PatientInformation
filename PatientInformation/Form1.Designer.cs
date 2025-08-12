namespace PatientInformation
{
    partial class Form1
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
            this.lblID = new System.Windows.Forms.Label();
            this.txtPid = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtPName = new System.Windows.Forms.TextBox();
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.lblpid = new System.Windows.Forms.Label();
            this.laname = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(187, 43);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(98, 16);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Enter Patient ID";
            // 
            // txtPid
            // 
            this.txtPid.Location = new System.Drawing.Point(372, 36);
            this.txtPid.Name = "txtPid";
            this.txtPid.Size = new System.Drawing.Size(100, 22);
            this.txtPid.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(187, 121);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(122, 16);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Enter Patient Name";
            // 
            // txtPName
            // 
            this.txtPName.Location = new System.Drawing.Point(372, 121);
            this.txtPName.Name = "txtPName";
            this.txtPName.Size = new System.Drawing.Size(100, 22);
            this.txtPName.TabIndex = 3;
            // 
            // btnAccept
            // 
            this.btnAccept.Location = new System.Drawing.Point(234, 179);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(94, 50);
            this.btnAccept.TabIndex = 4;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnDisplay
            // 
            this.btnDisplay.Location = new System.Drawing.Point(378, 179);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(94, 50);
            this.btnDisplay.TabIndex = 5;
            this.btnDisplay.Text = "Display";
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // lblpid
            // 
            this.lblpid.AutoSize = true;
            this.lblpid.Location = new System.Drawing.Point(274, 283);
            this.lblpid.Name = "lblpid";
            this.lblpid.Size = new System.Drawing.Size(0, 16);
            this.lblpid.TabIndex = 6;
            // 
            // laname
            // 
            this.laname.AutoSize = true;
            this.laname.Location = new System.Drawing.Point(284, 378);
            this.laname.Name = "laname";
            this.laname.Size = new System.Drawing.Size(0, 16);
            this.laname.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.laname);
            this.Controls.Add(this.lblpid);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.txtPName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtPid);
            this.Controls.Add(this.lblID);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtPid;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPName;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.Label lblpid;
        private System.Windows.Forms.Label laname;
    }
}

