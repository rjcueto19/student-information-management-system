
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmViewProfile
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmViewProfile))
        Panel1 = New Panel()
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lblName = New Label()
        lblStudentId = New Label()
        lblProgram = New Label()
        lblAge = New Label()
        lblGender = New Label()
        lblYearLevel = New Label()
        lblPersonalInfo = New Label()
        lblCourses = New Label()
        lstCourses = New ListBox()
        btnClose = New Button()
        Label2 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New Size(362, 120)
        Panel1.TabIndex = 0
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
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Gold
        Label3.Location = New Point(104, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(223, 32)
        Label3.TabIndex = 0
        Label3.Text = "STUDENT PROFILE"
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
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(45), CByte(45), CByte(45))
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(25, 145)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(110, 110)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblName.ForeColor = Color.Black
        lblName.Location = New Point(142, 172)
        lblName.Name = "lblName"
        lblName.Size = New Size(104, 20)
        lblName.TabIndex = 2
        lblName.Text = "Student Name"
        ' 
        ' lblStudentId
        ' 
        lblStudentId.AutoSize = True
        lblStudentId.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStudentId.ForeColor = Color.Green
        lblStudentId.Location = New Point(147, 202)
        lblStudentId.Name = "lblStudentId"
        lblStudentId.Size = New Size(71, 17)
        lblStudentId.TabIndex = 3
        lblStudentId.Text = "Student ID:"
        ' 
        ' lblProgram
        ' 
        lblProgram.AutoSize = True
        lblProgram.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblProgram.ForeColor = Color.Black
        lblProgram.Location = New Point(27, 361)
        lblProgram.Name = "lblProgram"
        lblProgram.Size = New Size(109, 17)
        lblProgram.TabIndex = 5
        lblProgram.Text = "Degree Program:"
        ' 
        ' lblAge
        ' 
        lblAge.AutoSize = True
        lblAge.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAge.ForeColor = Color.Black
        lblAge.Location = New Point(29, 403)
        lblAge.Name = "lblAge"
        lblAge.Size = New Size(34, 17)
        lblAge.TabIndex = 6
        lblAge.Text = "Age:"
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblGender.ForeColor = Color.Black
        lblGender.Location = New Point(179, 361)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(54, 17)
        lblGender.TabIndex = 7
        lblGender.Text = "Gender:"
        ' 
        ' lblYearLevel
        ' 
        lblYearLevel.AutoSize = True
        lblYearLevel.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblYearLevel.ForeColor = Color.Black
        lblYearLevel.Location = New Point(181, 402)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(69, 17)
        lblYearLevel.TabIndex = 8
        lblYearLevel.Text = "Year Level:"
        ' 
        ' lblPersonalInfo
        ' 
        lblPersonalInfo.AutoSize = True
        lblPersonalInfo.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblPersonalInfo.ForeColor = Color.Gold
        lblPersonalInfo.Location = New Point(25, 300)
        lblPersonalInfo.Name = "lblPersonalInfo"
        lblPersonalInfo.Size = New Size(230, 30)
        lblPersonalInfo.TabIndex = 4
        lblPersonalInfo.Text = "Personal Information"
        ' 
        ' lblCourses
        ' 
        lblCourses.AutoSize = True
        lblCourses.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblCourses.ForeColor = Color.Gold
        lblCourses.Location = New Point(25, 447)
        lblCourses.Name = "lblCourses"
        lblCourses.Size = New Size(185, 30)
        lblCourses.TabIndex = 9
        lblCourses.Text = "Enrolled Courses"
        ' 
        ' lstCourses
        ' 
        lstCourses.BackColor = Color.White
        lstCourses.BorderStyle = BorderStyle.None
        lstCourses.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstCourses.ForeColor = Color.Black
        lstCourses.Location = New Point(29, 480)
        lstCourses.Name = "lstCourses"
        lstCourses.Size = New Size(325, 119)
        lstCourses.TabIndex = 10
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.White
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.ForeColor = Color.Black
        btnClose.Location = New Point(244, 612)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(110, 22)
        btnClose.TabIndex = 11
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(25, 337)
        Label2.Name = "Label2"
        Label2.Size = New Size(80, 21)
        Label2.TabIndex = 12
        Label2.Text = "Program:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ActiveCaptionText
        Label4.Location = New Point(27, 382)
        Label4.Name = "Label4"
        Label4.Size = New Size(44, 21)
        Label4.TabIndex = 13
        Label4.Text = "Age:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ActiveCaptionText
        Label5.Location = New Point(179, 340)
        Label5.Name = "Label5"
        Label5.Size = New Size(70, 21)
        Label5.TabIndex = 14
        Label5.Text = "Gender:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ActiveCaptionText
        Label6.Location = New Point(179, 382)
        Label6.Name = "Label6"
        Label6.Size = New Size(91, 21)
        Label6.TabIndex = 15
        Label6.Text = "Year Level:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ActiveCaptionText
        Label7.Location = New Point(141, 151)
        Label7.Name = "Label7"
        Label7.Size = New Size(124, 21)
        Label7.TabIndex = 16
        Label7.Text = "Student Name:"
        ' 
        ' FrmViewProfile
        ' 
        BackColor = Color.White
        ClientSize = New Size(362, 639)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        Controls.Add(lblName)
        Controls.Add(lblStudentId)
        Controls.Add(lblPersonalInfo)
        Controls.Add(lblProgram)
        Controls.Add(lblAge)
        Controls.Add(lblGender)
        Controls.Add(lblYearLevel)
        Controls.Add(lblCourses)
        Controls.Add(lstCourses)
        Controls.Add(btnClose)
        ForeColor = SystemColors.ButtonFace
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FrmViewProfile"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Profile"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox1 As PictureBox

    Friend WithEvents lblName As Label
    Friend WithEvents lblStudentId As Label
    Friend WithEvents lblProgram As Label
    Friend WithEvents lblAge As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblYearLevel As Label

    Friend WithEvents lblPersonalInfo As Label
    Friend WithEvents lblCourses As Label

    Friend WithEvents lstCourses As ListBox
    Friend WithEvents btnClose As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox2 As PictureBox

End Class
