Public Class RegistrationForm

    ' ── Clear all fields ──────────────────────────────────────────
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtFullName.Clear()
        txtStudentID.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        dtpDOB.Value = DateTime.Now
        cmbGender.SelectedIndex = -1
        cmbCourse.SelectedIndex = -1
        cmbYear.SelectedIndex = -1
        cmbSemester.SelectedIndex = -1
        cmbDepartment.SelectedIndex = -1
        lblStatus.Text = "Form cleared."
        lblStatus.ForeColor = Color.Gray
        txtFullName.Focus()
    End Sub

    ' ── Register button ───────────────────────────────────────────
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click

        ' Validate personal details
        If txtFullName.Text.Trim = "" Then
            MsgBox("Please enter Full Name.", MsgBoxStyle.Exclamation, "Missing Field")
            txtFullName.Focus()
            Return
        End If

        If txtStudentID.Text.Trim = "" Then
            MsgBox("Please enter Student ID.", MsgBoxStyle.Exclamation, "Missing Field")
            txtStudentID.Focus()
            Return
        End If

        If cmbGender.SelectedIndex = -1 Then
            MsgBox("Please select Gender.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbGender.Focus()
            Return
        End If

        If txtPhone.Text.Trim = "" Then
            MsgBox("Please enter Phone Number.", MsgBoxStyle.Exclamation, "Missing Field")
            txtPhone.Focus()
            Return
        End If

        If txtEmail.Text.Trim = "" Then
            MsgBox("Please enter Email Address.", MsgBoxStyle.Exclamation, "Missing Field")
            txtEmail.Focus()
            Return
        End If

        ' Validate academic details
        If cmbDepartment.SelectedIndex = -1 Then
            MsgBox("Please select Department.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbDepartment.Focus()
            Return
        End If

        If cmbCourse.SelectedIndex = -1 Then
            MsgBox("Please select Course.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbCourse.Focus()
            Return
        End If

        If cmbYear.SelectedIndex = -1 Then
            MsgBox("Please select Year of Study.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbYear.Focus()
            Return
        End If

        If cmbSemester.SelectedIndex = -1 Then
            MsgBox("Please select Semester.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbSemester.Focus()
            Return
        End If

        ' Show success summary
        Dim summary As String =
            "=============================" & vbNewLine &
            "   REGISTRATION SUCCESSFUL   " & vbNewLine &
            "=============================" & vbNewLine & vbNewLine &
            "PERSONAL DETAILS" & vbNewLine &
            "─────────────────────────────" & vbNewLine &
            "Full Name   : " & txtFullName.Text & vbNewLine &
            "Student ID  : " & txtStudentID.Text & vbNewLine &
            "Date of Birth: " & dtpDOB.Value.ToString("dd/MM/yyyy") & vbNewLine &
            "Gender      : " & cmbGender.SelectedItem.ToString() & vbNewLine &
            "Phone       : " & txtPhone.Text & vbNewLine &
            "Email       : " & txtEmail.Text & vbNewLine & vbNewLine &
            "ACADEMIC DETAILS" & vbNewLine &
            "─────────────────────────────" & vbNewLine &
            "Department  : " & cmbDepartment.SelectedItem.ToString() & vbNewLine &
            "Course      : " & cmbCourse.SelectedItem.ToString() & vbNewLine &
            "Year        : " & cmbYear.SelectedItem.ToString() & vbNewLine &
            "Semester    : " & cmbSemester.SelectedItem.ToString() & vbNewLine & vbNewLine &
            "Registration Date: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm")

        MsgBox(summary, MsgBoxStyle.Information, "Registration Complete")

        lblStatus.Text = "Student " & txtFullName.Text & " registered successfully!"
        lblStatus.ForeColor = Color.Green

    End Sub

    ' ── Exit button ───────────────────────────────────────────────
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim confirm = MsgBox("Are you sure you want to exit?",
                             MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Exit")
        If confirm = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' ── Form Load ─────────────────────────────────────────────────
    Private Sub RegistrationForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Gender options
        cmbGender.Items.AddRange({"Male", "Female", "Other"})

        ' Department options
        cmbDepartment.Items.AddRange({
            "Computer Science",
            "Business Administration",
            "Engineering",
            "Medicine",
            "Law",
            "Education",
            "Social Sciences"
        })

        ' Course options
        cmbCourse.Items.AddRange({
            "Bachelor of Science in Computer Science",
            "Bachelor of Business Administration",
            "Bachelor of Engineering",
            "Bachelor of Medicine",
            "Bachelor of Laws",
            "Bachelor of Education",
            "Diploma in ICT",
            "Diploma in Business"
        })

        ' Year of Study
        cmbYear.Items.AddRange({
            "Year 1",
            "Year 2",
            "Year 3",
            "Year 4"
        })

        ' Semester
        cmbSemester.Items.AddRange({
            "Semester 1",
            "Semester 2"
        })

        ' Set default date
        dtpDOB.MaxDate = DateTime.Now.AddYears(-16)
        dtpDOB.Value = DateTime.Now.AddYears(-20)

        lblStatus.Text = "Please fill in all details to register."
        lblStatus.ForeColor = Color.Gray
    End Sub

End Class
