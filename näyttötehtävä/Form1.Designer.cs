namespace näyttötehtävä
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
            this.Calendar = new System.Windows.Forms.MonthCalendar();
            this.txtbox = new System.Windows.Forms.TextBox();
            this.Save = new System.Windows.Forms.Button();
            this.Date = new System.Windows.Forms.Label();
            this.List1 = new System.Windows.Forms.ListBox();
            this.Delete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Calendar
            // 
            this.Calendar.Location = new System.Drawing.Point(111, 18);
            this.Calendar.Name = "Calendar";
            this.Calendar.TabIndex = 0;
            this.Calendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.Calendar_DateChanged);
            // 
            // txtbox
            // 
            this.txtbox.Location = new System.Drawing.Point(111, 192);
            this.txtbox.Name = "txtbox";
            this.txtbox.Size = new System.Drawing.Size(347, 26);
            this.txtbox.TabIndex = 1;
            this.txtbox.TextChanged += new System.EventHandler(this.txtbox_TextChanged);
            // 
            // Save
            // 
            this.Save.Location = new System.Drawing.Point(111, 224);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(91, 26);
            this.Save.TabIndex = 2;
            this.Save.Text = "Tallenna";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // Date
            // 
            this.Date.AutoSize = true;
            this.Date.Location = new System.Drawing.Point(305, 230);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(46, 20);
            this.Date.TabIndex = 3;
            this.Date.Text = "päivä";
            this.Date.Click += new System.EventHandler(this.Date_Click);
            // 
            // List1
            // 
            this.List1.FormattingEnabled = true;
            this.List1.ItemHeight = 20;
            this.List1.Location = new System.Drawing.Point(116, 257);
            this.List1.Name = "List1";
            this.List1.Size = new System.Drawing.Size(342, 124);
            this.List1.TabIndex = 4;
            this.List1.SelectedIndexChanged += new System.EventHandler(this.List1_SelectedIndexChanged);
            // 
            // Delete
            // 
            this.Delete.Location = new System.Drawing.Point(208, 224);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(91, 26);
            this.Delete.TabIndex = 5;
            this.Delete.Text = "Poista";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(787, 534);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.List1);
            this.Controls.Add(this.Date);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.txtbox);
            this.Controls.Add(this.Calendar);
            this.Name = "Form1";
            this.Text = "cal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MonthCalendar Calendar;
        private System.Windows.Forms.TextBox txtbox;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Label Date;
        private System.Windows.Forms.ListBox List1;
        private System.Windows.Forms.Button Delete;
    }
}

