namespace EmailSender
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnSendEmails = new System.Windows.Forms.Button();
            this.btnCheckReplies = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.forwardToTextBox = new System.Windows.Forms.TextBox();
            this.recipientEmailTB = new System.Windows.Forms.TextBox();
            this.LogBox = new System.Windows.Forms.RichTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.настройкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSendEmails
            // 
            this.btnSendEmails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSendEmails.ForeColor = System.Drawing.Color.Black;
            this.btnSendEmails.Location = new System.Drawing.Point(27, 89);
            this.btnSendEmails.Margin = new System.Windows.Forms.Padding(4);
            this.btnSendEmails.Name = "btnSendEmails";
            this.btnSendEmails.Size = new System.Drawing.Size(260, 33);
            this.btnSendEmails.TabIndex = 3;
            this.btnSendEmails.Text = "Отправить письма";
            this.btnSendEmails.UseVisualStyleBackColor = false;
            this.btnSendEmails.Click += new System.EventHandler(this.btnSendEmails_Click);
            // 
            // btnCheckReplies
            // 
            this.btnCheckReplies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCheckReplies.ForeColor = System.Drawing.Color.Black;
            this.btnCheckReplies.Location = new System.Drawing.Point(295, 89);
            this.btnCheckReplies.Margin = new System.Windows.Forms.Padding(4);
            this.btnCheckReplies.Name = "btnCheckReplies";
            this.btnCheckReplies.Size = new System.Drawing.Size(260, 33);
            this.btnCheckReplies.TabIndex = 4;
            this.btnCheckReplies.Text = "Проверить ответы";
            this.btnCheckReplies.UseVisualStyleBackColor = false;
            this.btnCheckReplies.Click += new System.EventHandler(this.btnCheckReplies_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnSendEmails);
            this.panel2.Controls.Add(this.forwardToTextBox);
            this.panel2.Controls.Add(this.recipientEmailTB);
            this.panel2.Controls.Add(this.btnCheckReplies);
            this.panel2.Location = new System.Drawing.Point(12, 37);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(587, 139);
            this.panel2.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(97, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "Отправка на:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(86, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 23);
            this.label1.TabIndex = 8;
            this.label1.Text = "Пересылка на:";
            // 
            // forwardToTextBox
            // 
            this.forwardToTextBox.BackColor = System.Drawing.Color.DarkGray;
            this.forwardToTextBox.ForeColor = System.Drawing.Color.Black;
            this.forwardToTextBox.Location = new System.Drawing.Point(246, 47);
            this.forwardToTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.forwardToTextBox.Name = "forwardToTextBox";
            this.forwardToTextBox.Size = new System.Drawing.Size(309, 31);
            this.forwardToTextBox.TabIndex = 7;
            this.forwardToTextBox.TextChanged += new System.EventHandler(this.forwardToTextBox_TextChanged);
            // 
            // recipientEmailTB
            // 
            this.recipientEmailTB.BackColor = System.Drawing.Color.DarkGray;
            this.recipientEmailTB.ForeColor = System.Drawing.Color.Black;
            this.recipientEmailTB.Location = new System.Drawing.Point(246, 8);
            this.recipientEmailTB.Margin = new System.Windows.Forms.Padding(4);
            this.recipientEmailTB.Name = "recipientEmailTB";
            this.recipientEmailTB.Size = new System.Drawing.Size(309, 31);
            this.recipientEmailTB.TabIndex = 7;
            this.recipientEmailTB.TextChanged += new System.EventHandler(this.recipientEmailTB_TextChanged);
            // 
            // LogBox
            // 
            this.LogBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.LogBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LogBox.Location = new System.Drawing.Point(12, 183);
            this.LogBox.Name = "LogBox";
            this.LogBox.Size = new System.Drawing.Size(587, 270);
            this.LogBox.TabIndex = 7;
            this.LogBox.Text = "";
            this.LogBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LogBox_KeyPress);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.настройкиToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(615, 28);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // настройкиToolStripMenuItem
            // 
            this.настройкиToolStripMenuItem.BackColor = System.Drawing.SystemColors.Control;
            this.настройкиToolStripMenuItem.Name = "настройкиToolStripMenuItem";
            this.настройкиToolStripMenuItem.Size = new System.Drawing.Size(98, 24);
            this.настройкиToolStripMenuItem.Text = "Настройки";
            this.настройкиToolStripMenuItem.Click += new System.EventHandler(this.настройкиToolStripMenuItem_Click_1);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(615, 465);
            this.Controls.Add(this.LogBox);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Consolas", 12F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Почтовый Автомат";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSendEmails;
        private System.Windows.Forms.Button btnCheckReplies;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox recipientEmailTB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox LogBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox forwardToTextBox;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem настройкиToolStripMenuItem;
    }
}

