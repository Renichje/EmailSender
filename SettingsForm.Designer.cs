namespace EmailSender
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.label2 = new System.Windows.Forms.Label();
            this.filterDateTextbox = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.filtersTextBox = new System.Windows.Forms.TextBox();
            this.TextsFile = new System.Windows.Forms.TextBox();
            this.ObjectsFile = new System.Windows.Forms.TextBox();
            this.buttonLoadFilters = new System.Windows.Forms.Button();
            this.emailFile = new System.Windows.Forms.TextBox();
            this.btnLoadBodies = new System.Windows.Forms.Button();
            this.btnLoadEmails = new System.Windows.Forms.Button();
            this.btnLoadSubjects = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(318, 23);
            this.label2.TabIndex = 9;
            this.label2.Text = "Показывать письма не старше:";
            // 
            // filterDateTextbox
            // 
            this.filterDateTextbox.BackColor = System.Drawing.Color.DarkGray;
            this.filterDateTextbox.ForeColor = System.Drawing.Color.Black;
            this.filterDateTextbox.Location = new System.Drawing.Point(327, 6);
            this.filterDateTextbox.Margin = new System.Windows.Forms.Padding(4);
            this.filterDateTextbox.Name = "filterDateTextbox";
            this.filterDateTextbox.Size = new System.Drawing.Size(159, 31);
            this.filterDateTextbox.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.filtersTextBox);
            this.panel1.Controls.Add(this.TextsFile);
            this.panel1.Controls.Add(this.ObjectsFile);
            this.panel1.Controls.Add(this.buttonLoadFilters);
            this.panel1.Controls.Add(this.emailFile);
            this.panel1.Controls.Add(this.btnLoadBodies);
            this.panel1.Controls.Add(this.btnLoadEmails);
            this.panel1.Controls.Add(this.btnLoadSubjects);
            this.panel1.Location = new System.Drawing.Point(13, 45);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(587, 195);
            this.panel1.TabIndex = 11;
            // 
            // filtersTextBox
            // 
            this.filtersTextBox.BackColor = System.Drawing.Color.DarkGray;
            this.filtersTextBox.ForeColor = System.Drawing.Color.Black;
            this.filtersTextBox.Location = new System.Drawing.Point(273, 154);
            this.filtersTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.filtersTextBox.Name = "filtersTextBox";
            this.filtersTextBox.Size = new System.Drawing.Size(308, 31);
            this.filtersTextBox.TabIndex = 3;
            this.filtersTextBox.TextChanged += new System.EventHandler(this.filtersTextBox_TextChanged);
            // 
            // TextsFile
            // 
            this.TextsFile.BackColor = System.Drawing.Color.DarkGray;
            this.TextsFile.ForeColor = System.Drawing.Color.Black;
            this.TextsFile.Location = new System.Drawing.Point(273, 107);
            this.TextsFile.Margin = new System.Windows.Forms.Padding(4);
            this.TextsFile.Name = "TextsFile";
            this.TextsFile.Size = new System.Drawing.Size(308, 31);
            this.TextsFile.TabIndex = 3;
            this.TextsFile.TextChanged += new System.EventHandler(this.TextsFile_TextChanged);
            // 
            // ObjectsFile
            // 
            this.ObjectsFile.BackColor = System.Drawing.Color.DarkGray;
            this.ObjectsFile.ForeColor = System.Drawing.Color.Black;
            this.ObjectsFile.Location = new System.Drawing.Point(273, 59);
            this.ObjectsFile.Margin = new System.Windows.Forms.Padding(4);
            this.ObjectsFile.Name = "ObjectsFile";
            this.ObjectsFile.Size = new System.Drawing.Size(308, 31);
            this.ObjectsFile.TabIndex = 3;
            this.ObjectsFile.TextChanged += new System.EventHandler(this.ObjectsFile_TextChanged);
            // 
            // buttonLoadFilters
            // 
            this.buttonLoadFilters.BackColor = System.Drawing.Color.DarkGray;
            this.buttonLoadFilters.Font = new System.Drawing.Font("Consolas", 12F);
            this.buttonLoadFilters.ForeColor = System.Drawing.Color.Black;
            this.buttonLoadFilters.Location = new System.Drawing.Point(4, 146);
            this.buttonLoadFilters.Margin = new System.Windows.Forms.Padding(4);
            this.buttonLoadFilters.Name = "buttonLoadFilters";
            this.buttonLoadFilters.Size = new System.Drawing.Size(261, 43);
            this.buttonLoadFilters.TabIndex = 2;
            this.buttonLoadFilters.Text = "Загрузить фильтры";
            this.buttonLoadFilters.UseVisualStyleBackColor = false;
            this.buttonLoadFilters.Click += new System.EventHandler(this.buttonLoadFilters_Click);
            // 
            // emailFile
            // 
            this.emailFile.BackColor = System.Drawing.Color.DarkGray;
            this.emailFile.ForeColor = System.Drawing.Color.Black;
            this.emailFile.Location = new System.Drawing.Point(273, 12);
            this.emailFile.Margin = new System.Windows.Forms.Padding(4);
            this.emailFile.Name = "emailFile";
            this.emailFile.Size = new System.Drawing.Size(308, 31);
            this.emailFile.TabIndex = 3;
            this.emailFile.TextChanged += new System.EventHandler(this.emailFile_TextChanged);
            // 
            // btnLoadBodies
            // 
            this.btnLoadBodies.BackColor = System.Drawing.Color.DarkGray;
            this.btnLoadBodies.Font = new System.Drawing.Font("Consolas", 12F);
            this.btnLoadBodies.ForeColor = System.Drawing.Color.Black;
            this.btnLoadBodies.Location = new System.Drawing.Point(4, 99);
            this.btnLoadBodies.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoadBodies.Name = "btnLoadBodies";
            this.btnLoadBodies.Size = new System.Drawing.Size(261, 43);
            this.btnLoadBodies.TabIndex = 2;
            this.btnLoadBodies.Text = "Загрузить тексты писем";
            this.btnLoadBodies.UseVisualStyleBackColor = false;
            this.btnLoadBodies.Click += new System.EventHandler(this.btnLoadBodies_Click);
            // 
            // btnLoadEmails
            // 
            this.btnLoadEmails.BackColor = System.Drawing.Color.DarkGray;
            this.btnLoadEmails.Font = new System.Drawing.Font("Consolas", 12F);
            this.btnLoadEmails.ForeColor = System.Drawing.Color.Black;
            this.btnLoadEmails.Location = new System.Drawing.Point(4, 4);
            this.btnLoadEmails.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoadEmails.Name = "btnLoadEmails";
            this.btnLoadEmails.Size = new System.Drawing.Size(261, 43);
            this.btnLoadEmails.TabIndex = 0;
            this.btnLoadEmails.Text = "Загрузить список почт";
            this.btnLoadEmails.UseVisualStyleBackColor = false;
            this.btnLoadEmails.Click += new System.EventHandler(this.btnLoadEmails_Click);
            // 
            // btnLoadSubjects
            // 
            this.btnLoadSubjects.BackColor = System.Drawing.Color.DarkGray;
            this.btnLoadSubjects.Font = new System.Drawing.Font("Consolas", 12F);
            this.btnLoadSubjects.ForeColor = System.Drawing.Color.Black;
            this.btnLoadSubjects.Location = new System.Drawing.Point(4, 52);
            this.btnLoadSubjects.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoadSubjects.Name = "btnLoadSubjects";
            this.btnLoadSubjects.Size = new System.Drawing.Size(261, 43);
            this.btnLoadSubjects.TabIndex = 1;
            this.btnLoadSubjects.Text = "Загрузить темы писем";
            this.btnLoadSubjects.UseVisualStyleBackColor = false;
            this.btnLoadSubjects.Click += new System.EventHandler(this.btnLoadSubjects_Click);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(610, 272);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.filterDateTextbox);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Consolas", 12F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SettingsForm";
            this.Text = "SettingsForm";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox filterDateTextbox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox TextsFile;
        private System.Windows.Forms.TextBox ObjectsFile;
        private System.Windows.Forms.TextBox emailFile;
        private System.Windows.Forms.Button btnLoadBodies;
        private System.Windows.Forms.Button btnLoadEmails;
        private System.Windows.Forms.Button btnLoadSubjects;
        private System.Windows.Forms.TextBox filtersTextBox;
        private System.Windows.Forms.Button buttonLoadFilters;
    }
}