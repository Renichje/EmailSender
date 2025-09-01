using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static EmailSender.MainForm;

namespace EmailSender
{
    public partial class SettingsForm: Form
    {
        private string openFileDialogFilter = "XLSX files (*.xlsx, *.xlsm, *.xltx, *.xltm)|*.xlsx;*.xlsm;*.xltx;*.xltm|" +
                        "CSV files (*.csv)|*.csv|" +
                        "All files (*.*)|*.*";
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void openFileDialogFilterDateTextbox_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("readMessages", "filterDate", filterDateTextbox.Text);
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            filterDateTextbox.Text = AppConfig.GetFilterDate();
            emailFile.Text = AppConfig.GetEmailsRoot();
            ObjectsFile.Text = AppConfig.GetSubjectRoot();
            TextsFile.Text = AppConfig.GetTextRoot();
            filtersTextBox.Text = AppConfig.GetFilterRoot();
        }

        private void btnLoadEmails_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = openFileDialogFilter;
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        emailFile.Text = openFileDialog.FileName;
                        //Logger(LogBox, $"Путь к файлу Email-аккаунтов сохранен!", typeMessage.defaultT);
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger(LogBox, $"Не удалось сохранить путь к файлу Email-аккаунтов: {ex}", typeMessage.error);
            }
        }

        private void btnLoadSubjects_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = openFileDialogFilter;
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ObjectsFile.Text = openFileDialog.FileName;
                        //Logger(LogBox, $"Путь к файлу тем писем сохранен!", typeMessage.defaultT);
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger(LogBox, $"Не удалось сохранить путь к файлу тем писем: {ex}", typeMessage.error);
            }
        }

        private void btnLoadBodies_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = openFileDialogFilter;
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        TextsFile.Text = openFileDialog.FileName;
                        //Logger(LogBox, $"Путь к файлу текстов писем сохранен!", typeMessage.defaultT);
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger(LogBox, $"Не удалось сохранить путь к файлу текстов писем: {ex}", typeMessage.error);
            }
        }
        private void emailFile_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "emailsRoot", emailFile.Text);
        }

        private void ObjectsFile_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "subjectRoot", ObjectsFile.Text);
        }

        private void TextsFile_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "textRoot", TextsFile.Text);
        }

        private void buttonLoadFilters_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = openFileDialogFilter;
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        filtersTextBox.Text = openFileDialog.FileName;
                        //Logger(LogBox, $"Путь к файлу текстов писем сохранен!", typeMessage.defaultT);
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger(LogBox, $"Не удалось сохранить путь к файлу текстов писем: {ex}", typeMessage.error);
            }
        }

        private void filtersTextBox_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "filterRoot", filtersTextBox.Text);
        }
    }
}
