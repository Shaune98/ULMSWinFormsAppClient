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
    public partial class FrmCourseEnrollment : Form
    {
        // Store enrollments to check for duplicates
        private List<Enrollment> enrollments = new List<Enrollment>();

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            // Fix 1: Empty field validation
            if (string.IsNullOrWhiteSpace(txtEnrollStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtEnrollStudentName.Text) ||
                cmbCourse.SelectedIndex == -1 ||
                cmbSemester.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields and select a course and semester.");
                return;
            }

            string studentId = txtEnrollStudentId.Text.Trim();
            string courseName = cmbCourse.Text;

            // Fix 2: Duplicate enrollment check
            foreach (Enrollment existing in enrollments)
            {
                if (existing.StudentId == studentId && existing.CourseName == courseName)
                {
                    MessageBox.Show("This student is already enrolled in this course.");
                    return;
                }
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = studentId,
                StudentName = txtEnrollStudentName.Text.Trim(),
                CourseName = courseName,
                Semester = cmbSemester.Text
            };

            enrollments.Add(enrollment);

            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmCourseEnrollment_Load(object sender, EventArgs e)
        {

        }
    }
}