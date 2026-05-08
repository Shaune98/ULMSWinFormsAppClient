using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // Fix 1: Empty field validation
            if (string.IsNullOrWhiteSpace(txtMarkStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtMarkStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtSubject1.Text) ||
                string.IsNullOrWhiteSpace(txtSubject2.Text) ||
                string.IsNullOrWhiteSpace(txtSubject3.Text))
            {
                MessageBox.Show("Please fill in all fields before calculating.");
                return;
            }

            // Fix 2: Safe number conversion using double.TryParse
            double sub1, sub2, sub3;

            if (!double.TryParse(txtSubject1.Text, out sub1) ||
                !double.TryParse(txtSubject2.Text, out sub2) ||
                !double.TryParse(txtSubject3.Text, out sub3))
            {
                MessageBox.Show("Marks must be valid numbers.");
                return;
            }

            // Fix 3: Mark range validation (0 to 100)
            if (sub1 < 0 || sub1 > 100 ||
                sub2 < 0 || sub2 > 100 ||
                sub3 < 0 || sub3 > 100)
            {
                MessageBox.Show("Each mark must be between 0 and 100.");
                return;
            }

            MarkRecord record = new MarkRecord();
            record.StudentId = txtMarkStudentId.Text.Trim();
            record.StudentName = txtMarkStudentName.Text.Trim();
            record.Subject1 = sub1;
            record.Subject2 = sub2;
            record.Subject3 = sub3;

            // Fix 4: Correct average formula with brackets
            record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3;

            if (record.Average >= 50)
            {
                record.ResultStatus = "PASS";
            }
            else
            {
                record.ResultStatus = "FAIL";
            }

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + Math.Round(record.Average, 2) + Environment.NewLine +
                "Final Result: " + record.ResultStatus;
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmMarksCapture_Load(object sender, EventArgs e)
        {

        }
    }
}