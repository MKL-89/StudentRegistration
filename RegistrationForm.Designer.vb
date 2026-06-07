<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegistrationForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.pnlPersonal = New System.Windows.Forms.Panel()
        Me.lblPersonal = New System.Windows.Forms.Label()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.lblStudentID = New System.Windows.Forms.Label()
        Me.txtStudentID = New System.Windows.Forms.TextBox()
        Me.lblDOB = New System.Windows.Forms.Label()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.cmbGender = New System.Windows.Forms.ComboBox()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.pnlAcademic = New System.Windows.Forms.Panel()
        Me.lblAcademic = New System.Windows.Forms.Label()
        Me.lblDepartment = New System.Windows.Forms.Label()
        Me.cmbDepartment = New System.Windows.Forms.ComboBox()
        Me.lblCourse = New System.Windows.Forms.Label()
        Me.cmbCourse = New System.Windows.Forms.ComboBox()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.cmbYear = New System.Windows.Forms.ComboBox()
        Me.lblSemester = New System.Windows.Forms.Label()
        Me.cmbSemester = New System.Windows.Forms.ComboBox()
        Me.pnlButtons = New System.Windows.Forms.Panel()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlPersonal.SuspendLayout()
        Me.pnlAcademic.SuspendLayout()
        Me.pnlButtons.SuspendLayout()
        Me.SuspendLayout()

        '── FORM ──────────────────────────────────────────────────
        Me.ClientSize = New System.Drawing.Size(700, 720)
        Me.Text = "Student Registration System"
        Me.BackColor = System.Drawing.Color.FromArgb(240, 242, 248)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        '── HEADER PANEL ──────────────────────────────────────────
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 86, 219)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Height = 90
        Me.pnlHeader.Padding = New System.Windows.Forms.Padding(20, 10, 20, 10)

        Me.lblTitle.Text = "Student Registration System"
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 12)
        Me.lblTitle.Size = New System.Drawing.Size(500, 36)
        Me.lblTitle.AutoSize = False

        Me.lblSubtitle.Text = "University of Kenya  |  Academic Registration Portal"
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Italic)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255)
        Me.lblSubtitle.Location = New System.Drawing.Point(22, 52)
        Me.lblSubtitle.Size = New System.Drawing.Size(500, 22)
        Me.lblSubtitle.AutoSize = False

        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)

        '── PERSONAL DETAILS PANEL ────────────────────────────────
        Me.pnlPersonal.BackColor = System.Drawing.Color.White
        Me.pnlPersonal.Location = New System.Drawing.Point(20, 110)
        Me.pnlPersonal.Size = New System.Drawing.Size(660, 250)
        Me.pnlPersonal.Padding = New System.Windows.Forms.Padding(15)

        Me.lblPersonal.Text = "  Personal Details"
        Me.lblPersonal.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.lblPersonal.ForeColor = System.Drawing.Color.White
        Me.lblPersonal.BackColor = System.Drawing.Color.FromArgb(26, 86, 219)
        Me.lblPersonal.Location = New System.Drawing.Point(0, 0)
        Me.lblPersonal.Size = New System.Drawing.Size(660, 30)

        ' Full Name
        Me.lblFullName.Text = "Full Name *"
        Me.lblFullName.Location = New System.Drawing.Point(15, 45)
        Me.lblFullName.Size = New System.Drawing.Size(120, 22)
        Me.lblFullName.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.txtFullName.Location = New System.Drawing.Point(145, 42)
        Me.txtFullName.Size = New System.Drawing.Size(220, 26)
        Me.txtFullName.PlaceholderText = "Enter full name"

        ' Student ID
        Me.lblStudentID.Text = "Student ID *"
        Me.lblStudentID.Location = New System.Drawing.Point(380, 45)
        Me.lblStudentID.Size = New System.Drawing.Size(90, 22)
        Me.lblStudentID.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.txtStudentID.Location = New System.Drawing.Point(478, 42)
        Me.txtStudentID.Size = New System.Drawing.Size(165, 26)
        Me.txtStudentID.PlaceholderText = "e.g. CS/001/2026"

        ' Date of Birth
        Me.lblDOB.Text = "Date of Birth *"
        Me.lblDOB.Location = New System.Drawing.Point(15, 90)
        Me.lblDOB.Size = New System.Drawing.Size(120, 22)
        Me.lblDOB.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.dtpDOB.Location = New System.Drawing.Point(145, 87)
        Me.dtpDOB.Size = New System.Drawing.Size(220, 26)
        Me.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short

        ' Gender
        Me.lblGender.Text = "Gender *"
        Me.lblGender.Location = New System.Drawing.Point(380, 90)
        Me.lblGender.Size = New System.Drawing.Size(90, 22)
        Me.lblGender.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.cmbGender.Location = New System.Drawing.Point(478, 87)
        Me.cmbGender.Size = New System.Drawing.Size(165, 26)
        Me.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

        ' Phone
        Me.lblPhone.Text = "Phone Number *"
        Me.lblPhone.Location = New System.Drawing.Point(15, 135)
        Me.lblPhone.Size = New System.Drawing.Size(120, 22)
        Me.lblPhone.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.txtPhone.Location = New System.Drawing.Point(145, 132)
        Me.txtPhone.Size = New System.Drawing.Size(220, 26)
        Me.txtPhone.PlaceholderText = "e.g. 0712345678"

        ' Email
        Me.lblEmail.Text = "Email Address *"
        Me.lblEmail.Location = New System.Drawing.Point(380, 135)
        Me.lblEmail.Size = New System.Drawing.Size(100, 22)
        Me.lblEmail.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.txtEmail.Location = New System.Drawing.Point(478, 132)
        Me.txtEmail.Size = New System.Drawing.Size(165, 26)
        Me.txtEmail.PlaceholderText = "email@example.com"

        Me.pnlPersonal.Controls.Add(Me.lblPersonal)
        Me.pnlPersonal.Controls.Add(Me.lblFullName)
        Me.pnlPersonal.Controls.Add(Me.txtFullName)
        Me.pnlPersonal.Controls.Add(Me.lblStudentID)
        Me.pnlPersonal.Controls.Add(Me.txtStudentID)
        Me.pnlPersonal.Controls.Add(Me.lblDOB)
        Me.pnlPersonal.Controls.Add(Me.dtpDOB)
        Me.pnlPersonal.Controls.Add(Me.lblGender)
        Me.pnlPersonal.Controls.Add(Me.cmbGender)
        Me.pnlPersonal.Controls.Add(Me.lblPhone)
        Me.pnlPersonal.Controls.Add(Me.txtPhone)
        Me.pnlPersonal.Controls.Add(Me.lblEmail)
        Me.pnlPersonal.Controls.Add(Me.txtEmail)

        '── ACADEMIC DETAILS PANEL ────────────────────────────────
        Me.pnlAcademic.BackColor = System.Drawing.Color.White
        Me.pnlAcademic.Location = New System.Drawing.Point(20, 375)
        Me.pnlAcademic.Size = New System.Drawing.Size(660, 195)

        Me.lblAcademic.Text = "  Academic Details"
        Me.lblAcademic.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.lblAcademic.ForeColor = System.Drawing.Color.White
        Me.lblAcademic.BackColor = System.Drawing.Color.FromArgb(45, 106, 79)
        Me.lblAcademic.Location = New System.Drawing.Point(0, 0)
        Me.lblAcademic.Size = New System.Drawing.Size(660, 30)

        ' Department
        Me.lblDepartment.Text = "Department *"
        Me.lblDepartment.Location = New System.Drawing.Point(15, 50)
        Me.lblDepartment.Size = New System.Drawing.Size(120, 22)
        Me.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.cmbDepartment.Location = New System.Drawing.Point(145, 47)
        Me.cmbDepartment.Size = New System.Drawing.Size(220, 26)
        Me.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

        ' Course
        Me.lblCourse.Text = "Course *"
        Me.lblCourse.Location = New System.Drawing.Point(380, 50)
        Me.lblCourse.Size = New System.Drawing.Size(90, 22)
        Me.lblCourse.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.cmbCourse.Location = New System.Drawing.Point(478, 47)
        Me.cmbCourse.Size = New System.Drawing.Size(165, 26)
        Me.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

        ' Year
        Me.lblYear.Text = "Year of Study *"
        Me.lblYear.Location = New System.Drawing.Point(15, 100)
        Me.lblYear.Size = New System.Drawing.Size(120, 22)
        Me.lblYear.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.cmbYear.Location = New System.Drawing.Point(145, 97)
        Me.cmbYear.Size = New System.Drawing.Size(220, 26)
        Me.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

        ' Semester
        Me.lblSemester.Text = "Semester *"
        Me.lblSemester.Location = New System.Drawing.Point(380, 100)
        Me.lblSemester.Size = New System.Drawing.Size(90, 22)
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)

        Me.cmbSemester.Location = New System.Drawing.Point(478, 97)
        Me.cmbSemester.Size = New System.Drawing.Size(165, 26)
        Me.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

        Me.pnlAcademic.Controls.Add(Me.lblAcademic)
        Me.pnlAcademic.Controls.Add(Me.lblDepartment)
        Me.pnlAcademic.Controls.Add(Me.cmbDepartment)
        Me.pnlAcademic.Controls.Add(Me.lblCourse)
        Me.pnlAcademic.Controls.Add(Me.cmbCourse)
        Me.pnlAcademic.Controls.Add(Me.lblYear)
        Me.pnlAcademic.Controls.Add(Me.cmbYear)
        Me.pnlAcademic.Controls.Add(Me.lblSemester)
        Me.pnlAcademic.Controls.Add(Me.cmbSemester)

        '── BUTTONS PANEL ─────────────────────────────────────────
        Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 248)
        Me.pnlButtons.Location = New System.Drawing.Point(20, 585)
        Me.pnlButtons.Size = New System.Drawing.Size(660, 60)

        Me.btnRegister.Text = "REGISTER"
        Me.btnRegister.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.btnRegister.BackColor = System.Drawing.Color.FromArgb(26, 86, 219)
        Me.btnRegister.ForeColor = System.Drawing.Color.White
        Me.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegister.FlatAppearance.BorderSize = 0
        Me.btnRegister.Location = New System.Drawing.Point(0, 10)
        Me.btnRegister.Size = New System.Drawing.Size(200, 42)
        Me.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand

        Me.btnClear.Text = "CLEAR FORM"
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(107, 114, 128)
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.Location = New System.Drawing.Point(220, 10)
        Me.btnClear.Size = New System.Drawing.Size(200, 42)
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand

        Me.btnExit.Text = "EXIT"
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(239, 35, 60)
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.Location = New System.Drawing.Point(440, 10)
        Me.btnExit.Size = New System.Drawing.Size(200, 42)
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand

        Me.pnlButtons.Controls.Add(Me.btnRegister)
        Me.pnlButtons.Controls.Add(Me.btnClear)
        Me.pnlButtons.Controls.Add(Me.btnExit)

        '── STATUS LABEL ──────────────────────────────────────────
        Me.lblStatus.Text = "Please fill in all details to register."
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Italic)
        Me.lblStatus.ForeColor = System.Drawing.Color.Gray
        Me.lblStatus.Location = New System.Drawing.Point(20, 658)
        Me.lblStatus.Size = New System.Drawing.Size(660, 24)
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter

        '── ADD ALL TO FORM ───────────────────────────────────────
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlPersonal)
        Me.Controls.Add(Me.pnlAcademic)
        Me.Controls.Add(Me.pnlButtons)
        Me.Controls.Add(Me.lblStatus)

        Me.pnlHeader.ResumeLayout(False)
        Me.pnlPersonal.ResumeLayout(False)
        Me.pnlAcademic.ResumeLayout(False)
        Me.pnlButtons.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    '── CONTROL DECLARATIONS ──────────────────────────────────────
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents pnlPersonal As System.Windows.Forms.Panel
    Friend WithEvents lblPersonal As System.Windows.Forms.Label
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents txtFullName As System.Windows.Forms.TextBox
    Friend WithEvents lblStudentID As System.Windows.Forms.Label
    Friend WithEvents txtStudentID As System.Windows.Forms.TextBox
    Friend WithEvents lblDOB As System.Windows.Forms.Label
    Friend WithEvents dtpDOB As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblGender As System.Windows.Forms.Label
    Friend WithEvents cmbGender As System.Windows.Forms.ComboBox
    Friend WithEvents lblPhone As System.Windows.Forms.Label
    Friend WithEvents txtPhone As System.Windows.Forms.TextBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents pnlAcademic As System.Windows.Forms.Panel
    Friend WithEvents lblAcademic As System.Windows.Forms.Label
    Friend WithEvents lblDepartment As System.Windows.Forms.Label
    Friend WithEvents cmbDepartment As System.Windows.Forms.ComboBox
    Friend WithEvents lblCourse As System.Windows.Forms.Label
    Friend WithEvents cmbCourse As System.Windows.Forms.ComboBox
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents lblSemester As System.Windows.Forms.Label
    Friend WithEvents cmbSemester As System.Windows.Forms.ComboBox
    Friend WithEvents pnlButtons As System.Windows.Forms.Panel
    Friend WithEvents btnRegister As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label

End Class
