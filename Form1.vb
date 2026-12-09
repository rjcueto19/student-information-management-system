Imports System.Text
Imports MySqlConnector
Public Class Form1
    Dim connString As String =
    "Server=localhost;Port=3307;Database=student_information_system;Uid=root;Pwd=Cueto@123;"

    Dim DEG_PROGS() As String = {"BSIT", "BSENT", "BTLED"}
    Private selectedStudentRecordID As Integer = 0

    Dim StudentId As String
    Dim StudentName As String
    Dim StudentAge As Integer
    Dim StudentDegProg As String
    Dim StudentYrLvl As Integer
    Dim SelectedCourse As String
    Dim ResultText As String
    Dim SelectedGender As String

    Private Sub StudentIdTextBox_TextChanged(sender As Object, e As EventArgs) Handles StudentIdTextBox.TextChanged
        ' StudentIdTextBox is declared WithEvents in Designer

        StudentId = StudentIdTextBox.Text
    End Sub

    Private Sub NameTextBox_TextChanged(sender As Object, e As EventArgs) Handles NameTextBox.TextChanged
        ' NameTextBox is declared WithEvents in Designer

        StudentName = NameTextBox.Text
    End Sub

    'Private Sub DegProgComboBox_KeyDown(sender As Object, e As KeyEventArgs) Handles DegProgComboBox.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        e.SuppressKeyPress = True
    '        Me.SelectNextControl(ActiveControl, True, True, True, True)
    '    End If
    'End Sub

    Private Sub DegProgComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DegProgComboBox.SelectedIndexChanged
        ' DegProgComboBox is declared WithEvents in Designer

        If DegProgComboBox.SelectedValue IsNot Nothing Then
            StudentDegProg = DegProgComboBox.SelectedValue.ToString
        End If
    End Sub

    Private Sub AgeTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles AgeTextBox.KeyPress
        ' AgeTextBox is declared WithEvents in Designer

        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub AgeTextBox_TextChanged(sender As Object, e As EventArgs) Handles AgeTextBox.TextChanged
        ' AgeTextBox is declared WithEvents in Designer

        If Not String.IsNullOrEmpty(AgeTextBox.Text) Then
            StudentAge = AgeTextBox.Text
        End If
    End Sub

    Private Sub YrLvlTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles YrLvlTextBox.KeyPress
        ' YrLvlTextBox is declared WithEvents in Designer

        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub YrLvlTextBox_TextChanged(sender As Object, e As EventArgs) Handles YrLvlTextBox.TextChanged
        ' YrLvlTextBox is declared WithEvents in Designer

        If Not String.IsNullOrEmpty(YrLvlTextBox.Text) Then
            StudentYrLvl = YrLvlTextBox.Text
        End If
    End Sub

    Private Sub ShowButton_Click(sender As Object, e As EventArgs) Handles ShowButton.Click
        ' ShowButton is declared WithEvents in Designer

        If MaleRadio.Checked Then
            SelectedGender = "Male"
        ElseIf FemaleRadio.Checked Then
            SelectedGender = "Female"
        ElseIf IntersexRadio.Checked Then
            SelectedGender = "Intersex"
        Else
            SelectedGender = ""
        End If

        StudentDegProg = DegProgComboBox.SelectedItem

        If TermsAndConditions.Checked Then
            ResultText = "ID: " & StudentId & Environment.NewLine &
            "Name: " & StudentName & Environment.NewLine &
            "Degree Program: " & StudentDegProg & Environment.NewLine &
            "Age: " & StudentAge & Environment.NewLine &
            "Gender: " & SelectedGender & Environment.NewLine &
            "Year Level: " & StudentYrLvl & Environment.NewLine &
            "Courses:" & Environment.NewLine

            Dim BulletedCourses = CourseList.Items.Cast(Of Object)().Select(Function(item) vbTab & "• " & item.ToString())

            ResultText &= String.Join(Environment.NewLine, BulletedCourses)
        Else
            ResultText = "User must agree to terms and conditions"
        End If


        OutputLabel.Text = ResultText
    End Sub

    Private Sub FormClearButton_Click(sender As Object, e As EventArgs) Handles FormClearButton.Click
        ' FormClearButton is declared WithEvents in Designer

        StudentIdTextBox.Text = ""
        NameTextBox.Text = ""
        StudentDegProg = DegProgComboBox.SelectedItem
        AgeTextBox.Text = "0"
        YrLvlTextBox.Text = "0"
        CourseList.Items.Clear()
        ResultText = "Click show or press Alt + s to view form result"
        OutputLabel.Text = ResultText
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' MyBase.Load is handled by designer

        DegProgComboBox.Items.AddRange(DEG_PROGS)
        DegProgComboBox.SelectedIndex = 0
        StudentDegProg = DegProgComboBox.SelectedItem
        LoadCoursesToComboBox()
        AgeTextBox.Text = "0"
        YrLvlTextBox.Text = "0"
        StudentIdTextBox.Focus()
        CourseSelect.SelectedIndex = 0
        CourseList.Items.Clear()
        ResultText = "Click show or press Alt + s to view form result"
        OutputLabel.Text = ResultText
        MaleRadio.Checked = True
        FemaleRadio.Checked = False
        IntersexRadio.Checked = False
        SelectedGender = "Male"
    End Sub

    Public Sub New()
        ' InitializeComponent() creates WithEvents controls


        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        StudentIdTextBox.TabIndex = 0
        NameTextBox.TabIndex = 1
        DegProgComboBox.TabIndex = 2
        AgeTextBox.TabIndex = 3
        YrLvlTextBox.TabIndex = 4
        ShowButton.TabIndex = 5
        FormClearButton.TabIndex = 6

        StudentIdInputLabel.TabStop = False
        NameInputLabel.TabStop = False
        DegProgInputLabel.TabStop = False
        AgeInputLabel.TabStop = False
        YrLvlInputLabel.TabStop = False
        OutputGroupBox.TabStop = False
        OutputLabel.TabStop = False

    End Sub

    Private Sub AddCourseButton_Click(sender As Object, e As EventArgs) Handles AddCourseButton.Click
        ' AddCourseButton is declared WithEvents in Designer

        SelectedCourse = CourseSelect.SelectedItem

        If Not CourseList.Items.Contains(SelectedCourse) Then
            CourseList.Items.Add(SelectedCourse)
        End If
    End Sub

    Private Sub RemoveCourseButton_Click(sender As Object, e As EventArgs) Handles RemoveCourseButton.Click
        ' RemoveCourseButton is declared WithEvents in Designer

        If CourseSelect.SelectedIndex <> -1 Then
            CourseList.Items.RemoveAt(CourseList.SelectedIndex)

        Else
            MessageBox.Show("Please Select a course to Remove")

        End If

    End Sub

    Private Sub btnSaveButton_Click(sender As Object, e As EventArgs) Handles btnSaveButton.Click
        ' btnSaveButton is declared WithEvents in Designer

        If StudentIdTextBox.Text = "" OrElse NameTextBox.Text = "" Then
            MessageBox.Show("Please complete student information.")
            Return
        End If

        If Not TermsAndConditions.Checked Then
            MessageBox.Show("Please agree to the terms and conditions.")
            Return
        End If

        Dim gender = ""

        If MaleRadio.Checked Then
            gender = "Male"
        ElseIf FemaleRadio.Checked Then
            gender = "Female"
        ElseIf IntersexRadio.Checked Then
            gender = "Intersex"
        End If

        Using conn As New MySqlConnection(connString)

            Try
                conn.Open()

                Using transaction = conn.BeginTransaction

                    Try
                        Dim sql =
                        "INSERT INTO students " &
                        "(student_id, student_name, degree_program, age, gender, year_level) " &
                        "VALUES (@id, @name, @program, @age, @gender, @year)"

                        Dim studentRecordId As Long

                        Using cmd As New MySqlCommand(sql, conn, transaction)

                            cmd.Parameters.AddWithValue("@id", StudentIdTextBox.Text)
                            cmd.Parameters.AddWithValue("@name", NameTextBox.Text)
                            cmd.Parameters.AddWithValue("@program", DegProgComboBox.Text)
                            cmd.Parameters.AddWithValue("@age", Integer.Parse(AgeTextBox.Text))
                            cmd.Parameters.AddWithValue("@gender", gender)
                            cmd.Parameters.AddWithValue("@year", Integer.Parse(YrLvlTextBox.Text))

                            cmd.ExecuteNonQuery()

                        End Using

                        Using cmd As New MySqlCommand(
                        "SELECT LAST_INSERT_ID()", conn, transaction)

                            studentRecordId = Convert.ToInt64(cmd.ExecuteScalar)

                        End Using

                        For Each course In CourseList.Items

                            Using cmd As New MySqlCommand(
                            "INSERT INTO student_courses (student_record_id, course_name) VALUES (@student, @course)",
                            conn, transaction)

                                cmd.Parameters.AddWithValue("@student", studentRecordId)
                                cmd.Parameters.AddWithValue("@course", course.ToString)

                                cmd.ExecuteNonQuery()

                            End Using

                        Next

                        transaction.Commit()

                        MessageBox.Show("Student successfully saved!")

                    Catch ex As Exception

                        transaction.Rollback()
                        Throw

                    End Try

                End Using

            Catch ex As Exception

                MessageBox.Show("Database Error: " & ex.Message)

            End Try

        End Using

    End Sub
    Private Sub btnViewStudents_Click(sender As Object, e As EventArgs) Handles btnViewStudents.Click

        Dim frm As New FrmStudents
        frm.ShowDialog()

    End Sub

    Private Sub ViewProfileToolStripMenuItem_Click(
    sender As Object, e As EventArgs) Handles ViewProfilrToolStripMenuItem.Click

        If String.IsNullOrWhiteSpace(StudentId) Then
            MessageBox.Show("Please select a student first.")
            Return
        End If

        Dim frm As New FrmViewProfile(
        StudentId, connString)

        frm.ShowDialog()

    End Sub

    Private Sub EditProfileToolStripMenuItem1_Click(
        sender As Object, e As EventArgs) Handles EditProfileToolStripMenuItem.Click

        If String.IsNullOrWhiteSpace(StudentId) Then
            MessageBox.Show("Please enter a Student ID.")
            StudentIdTextBox.Focus
            Return
        End If

        Dim frm As New FrmEditProfile(StudentId, connString)
        frm.ShowDialog

    End Sub

    Private Sub btnManageCourses_Click(sender As Object, e As EventArgs) Handles btnManageCourses.Click
        Using frm As New FrmCourses()
            frm.ShowDialog()
        End Using

        LoadCoursesToComboBox()
    End Sub

    Private Sub LoadCoursesToComboBox()
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "SELECT course_name FROM courses ORDER BY course_name"

                Using cmd As New MySqlCommand(sql, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()

                        CourseSelect.Items.Clear()

                        While reader.Read()
                            CourseSelect.Items.Add(
                                reader("course_name").ToString())
                        End While

                    End Using
                End Using

                If CourseSelect.Items.Count > 0 Then
                    CourseSelect.SelectedIndex = 0
                End If

            Catch ex As Exception
                MessageBox.Show("Course Load Error: " & ex.Message)
            End Try
        End Using
    End Sub


End Class
