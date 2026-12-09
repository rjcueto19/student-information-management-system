
Imports MySqlConnector

Public Class FrmViewProfile

    Private studentID As String
    Private connectionString As String

    Public Sub New(id As String, dbConnection As String)

        InitializeComponent()

        studentID = id
        connectionString = dbConnection

    End Sub

    Private Sub FrmViewProfile_Load(
        sender As Object, e As EventArgs
    ) Handles MyBase.Load

        LoadStudentProfile()

    End Sub

    Private Sub LoadStudentProfile()

        Try

            Using conn As New MySqlConnection(connectionString)

                conn.Open()

                Dim sql As String =
                    "SELECT * FROM students WHERE student_id = @id"

                Dim recordID As Integer = 0

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@id", studentID)

                    Using reader = cmd.ExecuteReader()

                        If reader.Read() Then

                            recordID = Convert.ToInt32(reader("id"))

                            lblName.Text =
                                reader("student_name").ToString()

                            lblStudentId.Text =
                                "Student ID: " & reader("student_id").ToString()

                            lblProgram.Text =
                                reader("degree_program").ToString() & " Student"

                            lblProgram.Text =
                                reader("degree_program").ToString()

                            lblAge.Text =
                                reader("age").ToString()

                            lblGender.Text =
                                reader("gender").ToString()

                            Dim year As Integer =
                                Convert.ToInt32(reader("year_level"))

                            lblYearLevel.Text = GetYearLevel(year)

                        Else

                            MessageBox.Show("Student not found.")
                            Me.Close()
                            Return

                        End If

                    End Using

                End Using

                ' LOAD STUDENT COURSES

                Dim courseSQL As String =
                    "SELECT course_name FROM student_courses " &
                    "WHERE student_record_id = @recordID"

                Using courseCmd As New MySqlCommand(courseSQL, conn)

                    courseCmd.Parameters.AddWithValue("@recordID", recordID)

                    Using courseReader = courseCmd.ExecuteReader()

                        lstCourses.Items.Clear()

                        While courseReader.Read()

                            lstCourses.Items.Add(
                                "• " & courseReader("course_name").ToString())

                        End While

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Error loading profile: " & ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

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

    Private Sub btnClose_Click(
        sender As Object, e As EventArgs
    ) Handles btnClose.Click

        Me.Close()

    End Sub


End Class
