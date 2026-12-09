Imports MySqlConnector

Public Class FrmCourses

    Private connString As String =
        "Server=localhost;Port=3307;Database=student_information_system;Uid=root;Pwd=Cueto@123;"

    Private Sub LoadCourses()
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "SELECT id, course_code, course_name " &
                    "FROM courses ORDER BY course_code"

                Dim adapter As New MySqlDataAdapter(sql, conn)
                Dim table As New DataTable()

                adapter.Fill(table)
                dgvCourses.DataSource = table

                dgvCourses.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill

                dgvCourses.Columns("id").ReadOnly = True

            Catch ex As Exception
                MessageBox.Show("Load Error: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub btnAddCourses_Click(sender As Object, e As EventArgs) Handles btnAddCourses.Click
        Dim courseCode As String =
        InputBox("Enter course code:", "Add Course").Trim()

        If courseCode = "" Then Return

        Dim courseName As String =
        InputBox("Enter course name:", "Add Course").Trim()

        If courseName = "" Then Return

        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "INSERT INTO courses (course_code, course_name) " &
                    "VALUES (@code, @name)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@code", courseCode)
                    cmd.Parameters.AddWithValue("@name", courseName)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Course added successfully.")
                LoadCourses()

            Catch ex As Exception
                MessageBox.Show("Add Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdateCourses.Click

        If dgvCourses.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a course first.")
            Return
        End If

        Dim courseId As Integer =
            Convert.ToInt32(dgvCourses.CurrentRow.Cells("id").Value)

        Dim oldCode As String =
            dgvCourses.CurrentRow.Cells("course_code").Value.ToString()

        Dim oldName As String =
            dgvCourses.CurrentRow.Cells("course_name").Value.ToString()

        Dim newCode As String =
            InputBox("Enter course code:", "Update Course", oldCode).Trim()

        If newCode = "" Then Return

        Dim newName As String =
            InputBox("Enter course name:", "Update Course", oldName).Trim()

        If newName = "" Then Return

        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "UPDATE courses SET course_code = @code, " &
                    "course_name = @name WHERE id = @id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@code", newCode)
                    cmd.Parameters.AddWithValue("@name", newName)
                    cmd.Parameters.AddWithValue("@id", courseId)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Course updated successfully.")
                LoadCourses()

            Catch ex As Exception
                MessageBox.Show("Update Error: " & ex.Message)
            End Try
        End Using

    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDeleteCourses.Click

        If dgvCourses.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a course first.")
            Return
        End If

        Dim courseId As Integer =
            Convert.ToInt32(dgvCourses.CurrentRow.Cells("id").Value)

        Dim courseName As String =
            dgvCourses.CurrentRow.Cells("course_name").Value.ToString()

        Dim answer As DialogResult =
            MessageBox.Show(
                "Delete " & courseName & "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

        If answer = DialogResult.No Then Return

        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "DELETE FROM courses WHERE id = @id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", courseId)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Course deleted successfully.")
                LoadCourses()

            Catch ex As Exception
                MessageBox.Show("Delete Error: " & ex.Message)
            End Try
        End Using

    End Sub

    Private Sub btnRefresh_Click(
    sender As Object,
    e As EventArgs
) Handles btnRefreshCourses.Click

        txtSearch.Clear()
        LoadCourses()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()

                Dim sql As String =
                    "SELECT id, course_code, course_name FROM courses " &
                    "WHERE course_code LIKE @search " &
                    "OR course_name LIKE @search"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" & txtSearch.Text.Trim() & "%")

                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()

                    adapter.Fill(table)
                    dgvCourses.DataSource = table
                End Using

            Catch ex As Exception
                MessageBox.Show("Search Error: " & ex.Message)
            End Try
        End Using

    End Sub

    Private Sub btnCancelCourses_Click(sender As Object, e As EventArgs) Handles btnCancelCourses.Click
        Close()
    End Sub
End Class