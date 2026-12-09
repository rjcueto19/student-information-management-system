
Imports MySqlConnector
Imports System.Drawing.Printing

Public Class FrmStudents
    Private WithEvents studentPrintDocument As New PrintDocument()

    Private printRowIndex As Integer = 0

    Dim connString As String =
        "Server=localhost;Port=3307;Database=student_information_system;Uid=root;Pwd=Cueto@123;"

    ' LOAD STUDENTS
    Private Sub LoadStudents()

        Using conn As New MySqlConnection(connString)

            Try
                conn.Open()

                Dim sql As String =
                    "SELECT id, student_id, student_name, degree_program, age, gender, year_level FROM students"

                Dim adapter As New MySqlDataAdapter(sql, conn)
                Dim table As New DataTable()

                adapter.Fill(table)

                dgvStudents.DataSource = table

                dgvStudents.Columns("id").ReadOnly = True
                dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            Catch ex As Exception

                MessageBox.Show("Load Error: " & ex.Message)

            End Try


        End Using


    End Sub

    ' FORM LOAD
    Private Sub FrmStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvStudents.SelectionMode = DataGridViewSelectionMode.CellSelect
        dgvStudents.MultiSelect = False
        dgvStudents.AllowUserToAddRows = False
        dgvStudents.ReadOnly = False
        dgvStudents.EditMode = DataGridViewEditMode.EditOnEnter
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadStudents()

    End Sub
    ' REFRESH BUTTON
    Private Sub RefreshButton_Click(sender As Object, e As EventArgs) Handles btnRefreshButton.Click

        txtSearch.Clear()

        LoadStudents()

    End Sub

    ' CLOSE BUTTON
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles btnCloseButton.Click

        Me.Close()

    End Sub

    ' UPDATE STUDENT BUTTON
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If dgvStudents.CurrentRow Is Nothing OrElse dgvStudents.CurrentRow.IsNewRow Then

            MessageBox.Show("Please select a student first.")
            Return

        End If

        Try

            dgvStudents.EndEdit()

            Dim row As DataGridViewRow = dgvStudents.CurrentRow
            Dim studentRecordId As Integer =
                Convert.ToInt32(row.Cells("id").Value)
            Dim studentId As String =
                Convert.ToString(row.Cells("student_id").Value)
            Dim studentName As String =
                Convert.ToString(row.Cells("student_name").Value)
            Dim degreeProgram As String =
                Convert.ToString(row.Cells("degree_program").Value)
            Dim gender As String =
                Convert.ToString(row.Cells("gender").Value)
            Dim age As Integer
            Dim yearLevel As Integer

            If String.IsNullOrWhiteSpace(studentId) OrElse
               String.IsNullOrWhiteSpace(studentName) Then

                MessageBox.Show("Student ID and Name are required.")
                Return

            End If

            If Not Integer.TryParse(Convert.ToString(row.Cells("age").Value), age) OrElse age < 0 Then

                MessageBox.Show("Please enter a valid Age.")
                Return

            End If

            If Not Integer.TryParse(Convert.ToString(row.Cells("year_level").Value), yearLevel) Then

                MessageBox.Show("Please enter a valid Year Level.")
                Return

            End If

            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim sql As String =
                    "UPDATE students SET " &
                    "student_id = @student_id, " &
                    "student_name = @student_name, " &
                    "degree_program = @degree_program, " &
                    "age = @age, " &
                    "gender = @gender, " &
                    "year_level = @year_level " &
                    "WHERE id = @id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@student_id", studentId)
                    cmd.Parameters.AddWithValue("@student_name", studentName)
                    cmd.Parameters.AddWithValue("@degree_program", degreeProgram)
                    cmd.Parameters.AddWithValue("@age", age)
                    cmd.Parameters.AddWithValue("@gender", gender)
                    cmd.Parameters.AddWithValue("@year_level", yearLevel)
                    cmd.Parameters.AddWithValue("@id", studentRecordId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Student information updated successfully!")

            LoadStudents()

        Catch ex As Exception

            MessageBox.Show("Error updating student: " & ex.Message)

        End Try

    End Sub


    Private Sub DeleteButton_Click(sender As Object, e As EventArgs) Handles btnDeleteButton.Click

        If dgvStudents.CurrentRow Is Nothing OrElse dgvStudents.CurrentRow.IsNewRow Then

            MessageBox.Show("Please select a student first.")
            Return

        End If

        Try

            Dim studentRecordId As Integer =
                Convert.ToInt32(dgvStudents.CurrentRow.Cells("id").Value)

            Dim studentName As String =
                Convert.ToString(dgvStudents.CurrentRow.Cells("student_name").Value)

            Dim answer As DialogResult = MessageBox.Show(
                "Are you sure you want to delete " & studentName & "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            )

            If answer = DialogResult.No Then Return

            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim sql As String =
                    "DELETE FROM students WHERE id = @id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@id", studentRecordId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Student successfully deleted!")

            LoadStudents()

        Catch ex As Exception

            MessageBox.Show("Delete Error: " & ex.Message)

        End Try

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchStudents()
    End Sub

    Private Sub SearchStudents()
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                "SELECT id, student_id, student_name, degree_program, age, gender, year_level " &
                "FROM students " &
                "WHERE student_id LIKE @search " &
                "OR student_name LIKE @search"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@search", "%" & txtSearch.Text.Trim() & "%")

                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()

                    adapter.Fill(table)

                    dgvStudents.DataSource = table

                    dgvStudents.Columns("id").ReadOnly = True

                    If table.Rows.Count = 0 Then
                        MessageBox.Show("No student found.", "Search Result",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If

                End Using

            Catch ex As Exception
                MessageBox.Show("Search Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SearchStudents()
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs)

    End Sub


End Class
