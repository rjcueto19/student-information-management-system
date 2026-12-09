<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        NameInputLabel = New Label()
        NameTextBox = New TextBox()
        OutputLabel = New Label()
        ShowButton = New Button()
        FormClearButton = New Button()
        AgeTextBox = New TextBox()
        AgeInputLabel = New Label()
        DegProgInputLabel = New Label()
        DegProgComboBox = New ComboBox()
        YrLvlInputLabel = New Label()
        YrLvlTextBox = New TextBox()
        StudentIdTextBox = New TextBox()
        StudentIdInputLabel = New Label()
        CourseList = New ListBox()
        Label1 = New Label()
        CourseSelect = New ComboBox()
        Label2 = New Label()
        AddCourseButton = New Button()
        RemoveCourseButton = New Button()
        Panel1 = New Panel()
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        OutputGroupBox = New GroupBox()
        GenderLabel = New Label()
        MaleRadio = New RadioButton()
        FemaleRadio = New RadioButton()
        IntersexRadio = New RadioButton()
        TermsAndConditions = New CheckBox()
        btnSaveButton = New Button()
        btnViewStudents = New Button()
        btnManageCourses = New Button()
        MenuStrip1 = New MenuStrip()
        ProfileToolStripMenuItem = New ToolStripMenuItem()
        ViewProfilrToolStripMenuItem = New ToolStripMenuItem()
        EditProfileToolStripMenuItem = New ToolStripMenuItem()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        OutputGroupBox.SuspendLayout()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' NameInputLabel
        ' 
        NameInputLabel.AutoSize = True
        NameInputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        NameInputLabel.Location = New Point(10, 168)
        NameInputLabel.Name = "NameInputLabel"
        NameInputLabel.Size = New Size(43, 15)
        NameInputLabel.TabIndex = 0
        NameInputLabel.Text = "Name:"
        ' 
        ' NameTextBox
        ' 
        NameTextBox.Location = New Point(10, 182)
        NameTextBox.Margin = New Padding(3, 2, 3, 2)
        NameTextBox.Name = "NameTextBox"
        NameTextBox.Size = New Size(290, 23)
        NameTextBox.TabIndex = 1
        ' 
        ' OutputLabel
        ' 
        OutputLabel.AutoSize = True
        OutputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        OutputLabel.Location = New Point(5, 17)
        OutputLabel.Name = "OutputLabel"
        OutputLabel.Size = New Size(247, 15)
        OutputLabel.TabIndex = 3
        OutputLabel.Text = "Click show or press Alt + s to view form result"
        ' 
        ' ShowButton
        ' 
        ShowButton.Location = New Point(565, 544)
        ShowButton.Margin = New Padding(3, 2, 3, 2)
        ShowButton.Name = "ShowButton"
        ShowButton.Size = New Size(82, 22)
        ShowButton.TabIndex = 4
        ShowButton.Text = "&Show"
        ShowButton.UseVisualStyleBackColor = True
        ' 
        ' FormClearButton
        ' 
        FormClearButton.Location = New Point(441, 544)
        FormClearButton.Margin = New Padding(3, 2, 3, 2)
        FormClearButton.Name = "FormClearButton"
        FormClearButton.Size = New Size(82, 22)
        FormClearButton.TabIndex = 5
        FormClearButton.Text = "&Clear Form"
        FormClearButton.UseVisualStyleBackColor = True
        ' 
        ' AgeTextBox
        ' 
        AgeTextBox.Location = New Point(52, 247)
        AgeTextBox.Margin = New Padding(3, 2, 3, 2)
        AgeTextBox.Name = "AgeTextBox"
        AgeTextBox.Size = New Size(75, 23)
        AgeTextBox.TabIndex = 6
        ' 
        ' AgeInputLabel
        ' 
        AgeInputLabel.AutoSize = True
        AgeInputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        AgeInputLabel.Location = New Point(10, 249)
        AgeInputLabel.Name = "AgeInputLabel"
        AgeInputLabel.Size = New Size(32, 15)
        AgeInputLabel.TabIndex = 7
        AgeInputLabel.Text = "Age:"
        ' 
        ' DegProgInputLabel
        ' 
        DegProgInputLabel.AutoSize = True
        DegProgInputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DegProgInputLabel.Location = New Point(10, 204)
        DegProgInputLabel.Name = "DegProgInputLabel"
        DegProgInputLabel.Size = New Size(103, 15)
        DegProgInputLabel.TabIndex = 8
        DegProgInputLabel.Text = "Degree Program:"
        ' 
        ' DegProgComboBox
        ' 
        DegProgComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        DegProgComboBox.FormattingEnabled = True
        DegProgComboBox.Location = New Point(10, 222)
        DegProgComboBox.Margin = New Padding(3, 2, 3, 2)
        DegProgComboBox.Name = "DegProgComboBox"
        DegProgComboBox.Size = New Size(290, 23)
        DegProgComboBox.TabIndex = 9
        ' 
        ' YrLvlInputLabel
        ' 
        YrLvlInputLabel.AutoSize = True
        YrLvlInputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        YrLvlInputLabel.Location = New Point(140, 249)
        YrLvlInputLabel.Name = "YrLvlInputLabel"
        YrLvlInputLabel.Size = New Size(67, 15)
        YrLvlInputLabel.TabIndex = 10
        YrLvlInputLabel.Text = "Year Level:"
        ' 
        ' YrLvlTextBox
        ' 
        YrLvlTextBox.Location = New Point(214, 247)
        YrLvlTextBox.Margin = New Padding(3, 2, 3, 2)
        YrLvlTextBox.Name = "YrLvlTextBox"
        YrLvlTextBox.Size = New Size(75, 23)
        YrLvlTextBox.TabIndex = 11
        ' 
        ' StudentIdTextBox
        ' 
        StudentIdTextBox.Location = New Point(10, 145)
        StudentIdTextBox.Margin = New Padding(3, 2, 3, 2)
        StudentIdTextBox.Name = "StudentIdTextBox"
        StudentIdTextBox.Size = New Size(290, 23)
        StudentIdTextBox.TabIndex = 12
        ' 
        ' StudentIdInputLabel
        ' 
        StudentIdInputLabel.AutoSize = True
        StudentIdInputLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        StudentIdInputLabel.Location = New Point(10, 128)
        StudentIdInputLabel.Name = "StudentIdInputLabel"
        StudentIdInputLabel.Size = New Size(71, 15)
        StudentIdInputLabel.TabIndex = 13
        StudentIdInputLabel.Text = "Student ID:"
        ' 
        ' CourseList
        ' 
        CourseList.FormattingEnabled = True
        CourseList.Location = New Point(10, 366)
        CourseList.Margin = New Padding(3, 2, 3, 2)
        CourseList.Name = "CourseList"
        CourseList.Size = New Size(638, 124)
        CourseList.TabIndex = 14
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(10, 302)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 15)
        Label1.TabIndex = 15
        Label1.Text = "Select Course:"
        ' 
        ' CourseSelect
        ' 
        CourseSelect.FormattingEnabled = True
        CourseSelect.Location = New Point(10, 320)
        CourseSelect.Margin = New Padding(3, 2, 3, 2)
        CourseSelect.Name = "CourseSelect"
        CourseSelect.Size = New Size(203, 23)
        CourseSelect.TabIndex = 16
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(10, 349)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 15)
        Label2.TabIndex = 17
        Label2.Text = "Courses"
        ' 
        ' AddCourseButton
        ' 
        AddCourseButton.Location = New Point(218, 320)
        AddCourseButton.Margin = New Padding(3, 2, 3, 2)
        AddCourseButton.Name = "AddCourseButton"
        AddCourseButton.Size = New Size(82, 22)
        AddCourseButton.TabIndex = 18
        AddCourseButton.Text = "&Add Course"
        AddCourseButton.UseVisualStyleBackColor = True
        ' 
        ' RemoveCourseButton
        ' 
        RemoveCourseButton.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RemoveCourseButton.Location = New Point(525, 493)
        RemoveCourseButton.Margin = New Padding(3, 2, 3, 2)
        RemoveCourseButton.Name = "RemoveCourseButton"
        RemoveCourseButton.Size = New Size(122, 22)
        RemoveCourseButton.TabIndex = 19
        RemoveCourseButton.Text = "&Remove Course"
        RemoveCourseButton.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkRed
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(Label3)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 24)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(699, 102)
        Panel1.TabIndex = 20
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(45), CByte(45), CByte(45))
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(0, 0)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(93, 102)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 22
        PictureBox2.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Gold
        Label3.Location = New Point(133, 26)
        Label3.Name = "Label3"
        Label3.Size = New Size(517, 37)
        Label3.TabIndex = 21
        Label3.Text = "PULITIKNIK UNIBIRSITI OF PUP"
        ' 
        ' OutputGroupBox
        ' 
        OutputGroupBox.Controls.Add(OutputLabel)
        OutputGroupBox.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        OutputGroupBox.Location = New Point(315, 150)
        OutputGroupBox.Margin = New Padding(3, 2, 3, 2)
        OutputGroupBox.Name = "OutputGroupBox"
        OutputGroupBox.Padding = New Padding(3, 2, 3, 2)
        OutputGroupBox.Size = New Size(334, 208)
        OutputGroupBox.TabIndex = 21
        OutputGroupBox.TabStop = False
        OutputGroupBox.Text = "Result"
        ' 
        ' GenderLabel
        ' 
        GenderLabel.AutoSize = True
        GenderLabel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GenderLabel.Location = New Point(10, 279)
        GenderLabel.Name = "GenderLabel"
        GenderLabel.Size = New Size(52, 15)
        GenderLabel.TabIndex = 22
        GenderLabel.Text = "Gender:"
        ' 
        ' MaleRadio
        ' 
        MaleRadio.AutoSize = True
        MaleRadio.Location = New Point(73, 278)
        MaleRadio.Margin = New Padding(3, 2, 3, 2)
        MaleRadio.Name = "MaleRadio"
        MaleRadio.Size = New Size(51, 19)
        MaleRadio.TabIndex = 23
        MaleRadio.TabStop = True
        MaleRadio.Text = "Male"
        MaleRadio.UseVisualStyleBackColor = True
        ' 
        ' FemaleRadio
        ' 
        FemaleRadio.AutoSize = True
        FemaleRadio.Location = New Point(133, 278)
        FemaleRadio.Margin = New Padding(3, 2, 3, 2)
        FemaleRadio.Name = "FemaleRadio"
        FemaleRadio.Size = New Size(63, 19)
        FemaleRadio.TabIndex = 24
        FemaleRadio.TabStop = True
        FemaleRadio.Text = "Female"
        FemaleRadio.UseVisualStyleBackColor = True
        ' 
        ' IntersexRadio
        ' 
        IntersexRadio.AutoSize = True
        IntersexRadio.Location = New Point(206, 278)
        IntersexRadio.Margin = New Padding(3, 2, 3, 2)
        IntersexRadio.Name = "IntersexRadio"
        IntersexRadio.Size = New Size(65, 19)
        IntersexRadio.TabIndex = 25
        IntersexRadio.TabStop = True
        IntersexRadio.Text = "Intersex"
        IntersexRadio.UseVisualStyleBackColor = True
        ' 
        ' TermsAndConditions
        ' 
        TermsAndConditions.AutoSize = True
        TermsAndConditions.Location = New Point(441, 522)
        TermsAndConditions.Margin = New Padding(3, 2, 3, 2)
        TermsAndConditions.Name = "TermsAndConditions"
        TermsAndConditions.Size = New Size(190, 19)
        TermsAndConditions.TabIndex = 26
        TermsAndConditions.Text = "Agree to Terms and Conditions"
        TermsAndConditions.UseVisualStyleBackColor = True
        ' 
        ' btnSaveButton
        ' 
        btnSaveButton.Location = New Point(10, 494)
        btnSaveButton.Margin = New Padding(3, 2, 3, 2)
        btnSaveButton.Name = "btnSaveButton"
        btnSaveButton.Size = New Size(117, 22)
        btnSaveButton.TabIndex = 27
        btnSaveButton.Text = "Save Students"
        btnSaveButton.UseVisualStyleBackColor = True
        ' 
        ' btnViewStudents
        ' 
        btnViewStudents.Location = New Point(133, 494)
        btnViewStudents.Margin = New Padding(3, 2, 3, 2)
        btnViewStudents.Name = "btnViewStudents"
        btnViewStudents.Size = New Size(99, 22)
        btnViewStudents.TabIndex = 28
        btnViewStudents.Text = "View Students"
        btnViewStudents.UseVisualStyleBackColor = True
        ' 
        ' btnManageCourses
        ' 
        btnManageCourses.Location = New Point(238, 494)
        btnManageCourses.Margin = New Padding(3, 2, 3, 2)
        btnManageCourses.Name = "btnManageCourses"
        btnManageCourses.Size = New Size(107, 22)
        btnManageCourses.TabIndex = 31
        btnManageCourses.Text = "Manage Courses"
        btnManageCourses.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {ProfileToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(699, 24)
        MenuStrip1.TabIndex = 32
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ProfileToolStripMenuItem
        ' 
        ProfileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ViewProfilrToolStripMenuItem, EditProfileToolStripMenuItem})
        ProfileToolStripMenuItem.Name = "ProfileToolStripMenuItem"
        ProfileToolStripMenuItem.Size = New Size(53, 20)
        ProfileToolStripMenuItem.Text = "Profile"
        ' 
        ' ViewProfilrToolStripMenuItem
        ' 
        ViewProfilrToolStripMenuItem.Name = "ViewProfilrToolStripMenuItem"
        ViewProfilrToolStripMenuItem.Size = New Size(180, 22)
        ViewProfilrToolStripMenuItem.Text = "View Profile"
        ' 
        ' EditProfileToolStripMenuItem
        ' 
        EditProfileToolStripMenuItem.Name = "EditProfileToolStripMenuItem"
        EditProfileToolStripMenuItem.Size = New Size(180, 22)
        EditProfileToolStripMenuItem.Text = "Edit Profile"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(699, 572)
        Controls.Add(btnManageCourses)
        Controls.Add(btnViewStudents)
        Controls.Add(btnSaveButton)
        Controls.Add(TermsAndConditions)
        Controls.Add(IntersexRadio)
        Controls.Add(FemaleRadio)
        Controls.Add(MaleRadio)
        Controls.Add(GenderLabel)
        Controls.Add(OutputGroupBox)
        Controls.Add(Panel1)
        Controls.Add(RemoveCourseButton)
        Controls.Add(AddCourseButton)
        Controls.Add(Label2)
        Controls.Add(CourseSelect)
        Controls.Add(Label1)
        Controls.Add(CourseList)
        Controls.Add(StudentIdInputLabel)
        Controls.Add(StudentIdTextBox)
        Controls.Add(YrLvlTextBox)
        Controls.Add(YrLvlInputLabel)
        Controls.Add(DegProgComboBox)
        Controls.Add(DegProgInputLabel)
        Controls.Add(AgeInputLabel)
        Controls.Add(AgeTextBox)
        Controls.Add(FormClearButton)
        Controls.Add(ShowButton)
        Controls.Add(NameTextBox)
        Controls.Add(NameInputLabel)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        OutputGroupBox.ResumeLayout(False)
        OutputGroupBox.PerformLayout()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents NameInputLabel As Label
    Friend WithEvents NameTextBox As TextBox
    Friend WithEvents OutputLabel As Label
    Friend WithEvents ShowButton As Button
    Friend WithEvents FormClearButton As Button
    Friend WithEvents AgeTextBox As TextBox
    Friend WithEvents AgeInputLabel As Label
    Friend WithEvents DegProgInputLabel As Label
    Friend WithEvents DegProgComboBox As ComboBox
    Friend WithEvents YrLvlInputLabel As Label
    Friend WithEvents YrLvlTextBox As TextBox
    Friend WithEvents StudentIdTextBox As TextBox
    Friend WithEvents StudentIdInputLabel As Label
    Friend WithEvents CourseList As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents CourseSelect As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents AddCourseButton As Button
    Friend WithEvents RemoveCourseButton As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents OutputGroupBox As GroupBox
    Friend WithEvents GenderLabel As Label
    Friend WithEvents MaleRadio As RadioButton
    Friend WithEvents FemaleRadio As RadioButton
    Friend WithEvents IntersexRadio As RadioButton
    Friend WithEvents TermsAndConditions As CheckBox
    Friend WithEvents btnSaveButton As Button
    Friend WithEvents btnViewStudents As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnManageCourses As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ProfileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewProfilrToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditProfileToolStripMenuItem As ToolStripMenuItem

End Class
