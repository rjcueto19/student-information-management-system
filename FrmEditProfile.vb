Imports MySqlConnector

Public Class FrmEditProfile

    Private ReadOnly connectionString As String
    Private originalStudentId As String
    Private studentRecordId As Integer

    Public Sub New(studentId As String, dbConnection As String)

        InitializeComponent()

        originalStudentId = studentId
        connectionString = dbConnection

    End Sub

    Private Sub FrmEditProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbProgram.Items.Clear()
        cmbProgram.Items.AddRange(New Object() {"BSIT", "BSENT", "BTLED"})

        LoadAvailableCourses()
        LoadStudent()

    End Sub

    Private Sub LoadAvailableCourses()

        Try

            Using conn As New MySqlConnection(connectionString)

                conn.Open()

                Dim sql As String =
                    "SELECT course_name FROM courses ORDER BY course_code"

                Using cmd As New MySqlCommand(sql, conn)

                    Using reader = cmd.ExecuteReader()

                        cmbCourse.Items.Clear()

                        While reader.Read()
                            cmbCourse.Items.Add(reader("course_name").ToString())
                        End While

                    End Using

                End Using

            End Using

            If cmbCourse.Items.Count > 0 Then
                cmbCourse.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Error Ngani: " & ex.Message)
        End Try

    End Sub

    Private Sub LoadStudent()

        Try

            Using conn As New MySqlConnection(connectionString)

                conn.Open()

                Dim sql As String =
                    "SELECT id, student_id, student_name, degree_program, age, gender, year_level " &
                    "FROM students WHERE student_id = @student_id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@student_id", originalStudentId)

                    Using reader = cmd.ExecuteReader()

                        If Not reader.Read() Then
                            MessageBox.Show("Walang ngani student na may Student ID na ito.")
                            Close()
                            Return
                        End If

                        studentRecordId = Convert.ToInt32(reader("id"))
                        txtStudentid.Text = reader("student_id").ToString()
                        txtName.Text = reader("student_name").ToString()
                        cmbProgram.Text = reader("degree_program").ToString()
                        txtAge.Text = reader("age").ToString()
                        cmbYearLevel.Text = GetYearLevel(Convert.ToInt32(reader("year_level")))

                        Select Case reader("gender").ToString()
                            Case "Male"
                                rdoMale.Checked = True
                            Case "Female"
                                rdoFemale.Checked = True
                            Case Else
                                rdoIntersex.Checked = True
                        End Select

                    End Using

                End Using

                Dim courseSql As String =
                    "SELECT course_name FROM student_courses WHERE student_record_id = @record_id"

                Using courseCmd As New MySqlCommand(courseSql, conn)

                    courseCmd.Parameters.AddWithValue("@record_id", studentRecordId)

                    Using courseReader = courseCmd.ExecuteReader()

                        listCourses.Items.Clear()

                        While courseReader.Read()
                            listCourses.Items.Add(courseReader("course_name").ToString())
                        End While

                    End Using

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Error ngani sa pag load ng student: " & ex.Message)
            Close()
        End Try

    End Sub

    Private Function GetYearLevel(year As Integer) As String

        Select Case year
            Case 1
                Return "1st Year"
            Case 2
                Return "2nd Year"
            Case 3
                Return "3rd Year"
            Case 4
                Return "4th Year"
            Case Else
                Return year.ToString() & "th Year"
        End Select

    End Function

    Private Sub btnAddCourse_Click(sender As Object, e As EventArgs) Handles btnAddCourse.Click

        If cmbCourse.SelectedIndex < 0 Then
            MessageBox.Show("Pumili ngani muna ng course.")
            Return
        End If

        Dim courseName As String = cmbCourse.SelectedItem.ToString()

        If Not listCourses.Items.Contains(courseName) Then
            listCourses.Items.Add(courseName)
        Else
            MessageBox.Show("Naka-enroll na ngani ang course na ito.")
        End If

    End Sub

    Private Sub btnRemoveCourse_Click(sender As Object, e As EventArgs) Handles btnRemoveCourse.Click

        If listCourses.SelectedIndex < 0 Then
            MessageBox.Show("Pumili ngani muna ng course na aalisin.")
            Return
        End If
        If MessageBox.Show("Sure kaba na ireremove mo to?",
            "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            listCourses.Items.RemoveAt(listCourses.SelectedIndex)
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim age As Integer
        Dim yearLevel As Integer
        Dim gender As String = ""

        If String.IsNullOrWhiteSpace(txtStudentid.Text) OrElse
           String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show(" Need a valid Student ID and Name.")
            Return
        End If

        If Not Integer.TryParse(txtAge.Text, age) OrElse age < 0 Then
            MessageBox.Show("Enter a valid Age.")
            Return
        End If

        If cmbYearLevel.SelectedIndex < 0 Then
            MessageBox.Show("Choose a Year Level.")
            Return
        End If

        yearLevel = cmbYearLevel.SelectedIndex + 1

        If rdoMale.Checked Then
            gender = "Male"
        ElseIf rdoFemale.Checked Then
            gender = "Female"
        ElseIf rdoIntersex.Checked Then
            gender = "Intersex"
        Else
            MessageBox.Show("Choose a Gender.")
            Return
        End If

        Try

            Using conn As New MySqlConnection(connectionString)

                conn.Open()

                Using transaction = conn.BeginTransaction()

                    Dim sql As String =
                    "UPDATE students SET student_id = @student_id, " &
                    "student_name = @student_name, degree_program = @degree_program, " &
                    "age = @age, gender = @gender, year_level = @year_level " &
                    "WHERE id = @record_id"

                    Using cmd As New MySqlCommand(sql, conn)

                        cmd.Transaction = transaction

                        cmd.Parameters.AddWithValue("@student_id", txtStudentid.Text.Trim())
                        cmd.Parameters.AddWithValue("@student_name", txtName.Text.Trim())
                        cmd.Parameters.AddWithValue("@degree_program", cmbProgram.Text)
                        cmd.Parameters.AddWithValue("@age", age)
                        cmd.Parameters.AddWithValue("@gender", gender)
                        cmd.Parameters.AddWithValue("@year_level", yearLevel)
                        cmd.Parameters.AddWithValue("@record_id", studentRecordId)

                        cmd.ExecuteNonQuery()

                    End Using

                    Dim deleteCoursesSql As String =
                    "DELETE FROM student_courses WHERE student_record_id = @record_id"

                    Using deleteCoursesCmd As New MySqlCommand(deleteCoursesSql, conn)

                        deleteCoursesCmd.Transaction = transaction
                        deleteCoursesCmd.Parameters.AddWithValue("@record_id", studentRecordId)
                        deleteCoursesCmd.ExecuteNonQuery()

                    End Using

                    Dim insertCourseSql As String =
                    "INSERT INTO student_courses (student_record_id, course_name) " &
                    "VALUES (@record_id, @course_name)"

                    For Each course As Object In listCourses.Items

                        Using insertCourseCmd As New MySqlCommand(insertCourseSql, conn)

                            insertCourseCmd.Transaction = transaction
                            insertCourseCmd.Parameters.AddWithValue("@record_id", studentRecordId)
                            insertCourseCmd.Parameters.AddWithValue("@course_name", course.ToString())
                            insertCourseCmd.ExecuteNonQuery()

                        End Using

                    Next

                    transaction.Commit()

                End Using

            End Using

            MessageBox.Show("Successfully updated the student profile.")
            DialogResult = DialogResult.OK
            Close()

        Catch ex As Exception
            MessageBox.Show("Error saving student information: " & ex.Message)
        End Try

    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Close()
    End Sub

End Class
