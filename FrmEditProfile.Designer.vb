<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEditProfile
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEditProfile))
        Panel1 = New Panel()
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        Label1 = New Label()
        StudentIdInputLabel = New Label()
        txtStudentid = New TextBox()
        Label2 = New Label()
        txtName = New TextBox()
        Label4 = New Label()
        cmbProgram = New ComboBox()
        Label5 = New Label()
        txtAge = New TextBox()
        Label6 = New Label()
        cmbYearLevel = New ComboBox()
        Label7 = New Label()
        rdoMale = New RadioButton()
        rdoFemale = New RadioButton()
        rdoIntersex = New RadioButton()
        Label8 = New Label()
        Label9 = New Label()
        cmbCourse = New ComboBox()
        listCourses = New ListBox()
        btnAddCourse = New Button()
        btnRemoveCourse = New Button()
        Button1 = New Button()
        Button2 = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkRed
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(392, 120)
        Panel1.TabIndex = 1
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(45), CByte(45), CByte(45))
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(11, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(87, 88)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Gold
        Label3.Location = New Point(104, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(283, 32)
        Label3.TabIndex = 0
        Label3.Text = "EDIT STUDENT PROFILE"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(109, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(181, 17)
        Label1.TabIndex = 1
        Label1.Text = "PUP STUDENT INFORMATION"
        ' 
        ' StudentIdInputLabel
        ' 
        StudentIdInputLabel.AutoSize = True
        StudentIdInputLabel.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        StudentIdInputLabel.Location = New Point(0, 127)
        StudentIdInputLabel.Name = "StudentIdInputLabel"
        StudentIdInputLabel.Size = New Size(71, 15)
        StudentIdInputLabel.TabIndex = 14
        StudentIdInputLabel.Text = "Student ID:"
        ' 
        ' txtStudentid
        ' 
        txtStudentid.Location = New Point(4, 144)
        txtStudentid.Name = "txtStudentid"
        txtStudentid.ReadOnly = True
        txtStudentid.Size = New Size(370, 23)
        txtStudentid.TabIndex = 15
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(4, 180)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 15)
        Label2.TabIndex = 16
        Label2.Text = "Student Name:"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(4, 198)
        txtName.Name = "txtName"
        txtName.Size = New Size(370, 23)
        txtName.TabIndex = 17
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(4, 227)
        Label4.Name = "Label4"
        Label4.Size = New Size(58, 15)
        Label4.TabIndex = 18
        Label4.Text = "Program:"
        ' 
        ' cmbProgram
        ' 
        cmbProgram.FormattingEnabled = True
        cmbProgram.Location = New Point(8, 247)
        cmbProgram.Name = "cmbProgram"
        cmbProgram.Size = New Size(363, 23)
        cmbProgram.TabIndex = 19
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(4, 278)
        Label5.Name = "Label5"
        Label5.Size = New Size(32, 15)
        Label5.TabIndex = 20
        Label5.Text = "Age:"
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(42, 273)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(87, 23)
        txtAge.TabIndex = 21
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(135, 278)
        Label6.Name = "Label6"
        Label6.Size = New Size(67, 15)
        Label6.TabIndex = 22
        Label6.Text = "Year Level:"
        ' 
        ' cmbYearLevel
        ' 
        cmbYearLevel.FormattingEnabled = True
        cmbYearLevel.Items.AddRange(New Object() {"1st Year", "2nd Year", "3rd Year", "4th Year"})
        cmbYearLevel.Location = New Point(208, 275)
        cmbYearLevel.Name = "cmbYearLevel"
        cmbYearLevel.Size = New Size(161, 23)
        cmbYearLevel.TabIndex = 23
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(8, 314)
        Label7.Name = "Label7"
        Label7.Size = New Size(52, 15)
        Label7.TabIndex = 24
        Label7.Text = "Gender:"
        ' 
        ' rdoMale
        ' 
        rdoMale.AutoSize = True
        rdoMale.Location = New Point(62, 314)
        rdoMale.Name = "rdoMale"
        rdoMale.Size = New Size(51, 19)
        rdoMale.TabIndex = 25
        rdoMale.TabStop = True
        rdoMale.Text = "Male"
        rdoMale.UseVisualStyleBackColor = True
        ' 
        ' rdoFemale
        ' 
        rdoFemale.AutoSize = True
        rdoFemale.Location = New Point(119, 314)
        rdoFemale.Name = "rdoFemale"
        rdoFemale.Size = New Size(63, 19)
        rdoFemale.TabIndex = 26
        rdoFemale.TabStop = True
        rdoFemale.Text = "Female"
        rdoFemale.UseVisualStyleBackColor = True
        ' 
        ' rdoIntersex
        ' 
        rdoIntersex.AutoSize = True
        rdoIntersex.Location = New Point(185, 314)
        rdoIntersex.Name = "rdoIntersex"
        rdoIntersex.Size = New Size(65, 19)
        rdoIntersex.TabIndex = 27
        rdoIntersex.TabStop = True
        rdoIntersex.Text = "Intersex"
        rdoIntersex.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(8, 386)
        Label8.Name = "Label8"
        Label8.Size = New Size(93, 15)
        Label8.TabIndex = 28
        Label8.Text = "Enroled Course:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(7, 340)
        Label9.Name = "Label9"
        Label9.Size = New Size(91, 15)
        Label9.TabIndex = 29
        Label9.Text = "Select Courses:"
        ' 
        ' cmbCourse
        ' 
        cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCourse.FormattingEnabled = True
        cmbCourse.Location = New Point(7, 358)
        cmbCourse.Name = "cmbCourse"
        cmbCourse.Size = New Size(351, 23)
        cmbCourse.TabIndex = 30
        ' 
        ' listCourses
        ' 
        listCourses.FormattingEnabled = True
        listCourses.Location = New Point(7, 405)
        listCourses.Name = "listCourses"
        listCourses.Size = New Size(355, 64)
        listCourses.TabIndex = 31
        ' 
        ' btnAddCourse
        ' 
        btnAddCourse.BackColor = Color.Green
        btnAddCourse.FlatStyle = FlatStyle.Popup
        btnAddCourse.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddCourse.ForeColor = Color.Black
        btnAddCourse.Location = New Point(7, 475)
        btnAddCourse.Name = "btnAddCourse"
        btnAddCourse.Size = New Size(54, 26)
        btnAddCourse.TabIndex = 32
        btnAddCourse.Text = "Add"
        btnAddCourse.UseVisualStyleBackColor = False
        ' 
        ' btnRemoveCourse
        ' 
        btnRemoveCourse.BackColor = Color.Red
        btnRemoveCourse.FlatStyle = FlatStyle.Popup
        btnRemoveCourse.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRemoveCourse.Location = New Point(67, 475)
        btnRemoveCourse.Name = "btnRemoveCourse"
        btnRemoveCourse.Size = New Size(67, 26)
        btnRemoveCourse.TabIndex = 33
        btnRemoveCourse.Text = "Remove"
        btnRemoveCourse.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Location = New Point(208, 511)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 30)
        Button1.TabIndex = 30
        Button1.Text = "Save Changes"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Location = New Point(307, 511)
        Button2.Name = "Button2"
        Button2.Size = New Size(61, 30)
        Button2.TabIndex = 31
        Button2.Text = "Cancel"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' FrmEditProfile
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(392, 549)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(btnRemoveCourse)
        Controls.Add(btnAddCourse)
        Controls.Add(listCourses)
        Controls.Add(cmbCourse)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(rdoIntersex)
        Controls.Add(rdoFemale)
        Controls.Add(rdoMale)
        Controls.Add(Label7)
        Controls.Add(cmbYearLevel)
        Controls.Add(Label6)
        Controls.Add(txtAge)
        Controls.Add(Label5)
        Controls.Add(cmbProgram)
        Controls.Add(Label4)
        Controls.Add(txtName)
        Controls.Add(Label2)
        Controls.Add(txtStudentid)
        Controls.Add(StudentIdInputLabel)
        Controls.Add(Panel1)
        Name = "FrmEditProfile"
        Text = "Form2"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents StudentIdInputLabel As Label
    Private txtStudentid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbProgram As ComboBox
    Friend WithEvents Label5 As Label
    Private txtAge As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbYearLevel As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents rdoMale As RadioButton
    Friend WithEvents rdoFemale As RadioButton
    Friend WithEvents rdoIntersex As RadioButton
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbCourse As ComboBox
    Friend WithEvents listCourses As ListBox
    Friend WithEvents btnAddCourse As Button
    Friend WithEvents btnRemoveCourse As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
End Class
