<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmStudents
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStudents))
        dgvStudents = New DataGridView()
        btnCloseButton = New Button()
        btnRefreshButton = New Button()
        Button1 = New Button()
        btnDeleteButton = New Button()
        Label1 = New Label()
        txtSearch = New TextBox()
        btnSearch = New Button()
        Label4 = New Label()
        Label5 = New Label()
        Panel3 = New Panel()
        PictureBox2 = New PictureBox()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvStudents
        ' 
        DataGridViewCellStyle1.BackColor = Color.White
        DataGridViewCellStyle1.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dgvStudents.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvStudents.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Cursor = Cursors.SizeWE
        dgvStudents.Location = New Point(25, 175)
        dgvStudents.Name = "dgvStudents"
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        dgvStudents.RowsDefaultCellStyle = DataGridViewCellStyle3
        dgvStudents.Size = New Size(683, 177)
        dgvStudents.TabIndex = 0
        ' 
        ' btnCloseButton
        ' 
        btnCloseButton.BackColor = SystemColors.ControlDarkDark
        btnCloseButton.FlatStyle = FlatStyle.Popup
        btnCloseButton.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCloseButton.Location = New Point(652, 357)
        btnCloseButton.Margin = New Padding(3, 2, 3, 2)
        btnCloseButton.Name = "btnCloseButton"
        btnCloseButton.Size = New Size(52, 22)
        btnCloseButton.TabIndex = 28
        btnCloseButton.Text = "Close"
        btnCloseButton.UseVisualStyleBackColor = False
        ' 
        ' btnRefreshButton
        ' 
        btnRefreshButton.BackColor = SystemColors.ButtonShadow
        btnRefreshButton.FlatStyle = FlatStyle.Popup
        btnRefreshButton.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRefreshButton.Location = New Point(584, 357)
        btnRefreshButton.Margin = New Padding(3, 2, 3, 2)
        btnRefreshButton.Name = "btnRefreshButton"
        btnRefreshButton.Size = New Size(63, 22)
        btnRefreshButton.TabIndex = 29
        btnRefreshButton.Text = "Refresh"
        btnRefreshButton.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Green
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(445, 357)
        Button1.Margin = New Padding(3, 2, 3, 2)
        Button1.Name = "Button1"
        Button1.Size = New Size(58, 22)
        Button1.TabIndex = 30
        Button1.Text = "Update"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteButton
        ' 
        btnDeleteButton.BackColor = Color.Maroon
        btnDeleteButton.FlatStyle = FlatStyle.Popup
        btnDeleteButton.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDeleteButton.ForeColor = Color.Gold
        btnDeleteButton.Location = New Point(510, 357)
        btnDeleteButton.Margin = New Padding(3, 2, 3, 2)
        btnDeleteButton.Name = "btnDeleteButton"
        btnDeleteButton.Size = New Size(67, 22)
        btnDeleteButton.TabIndex = 31
        btnDeleteButton.Text = "Delete"
        btnDeleteButton.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Maroon
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Gold
        Label1.Location = New Point(25, 122)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 21)
        Label1.TabIndex = 32
        Label1.Text = "Students Record:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(25, 146)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Enter Student ID or Name"
        txtSearch.Size = New Size(588, 23)
        txtSearch.TabIndex = 33
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.DeepSkyBlue
        btnSearch.FlatStyle = FlatStyle.Popup
        btnSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearch.Location = New Point(614, 146)
        btnSearch.Margin = New Padding(3, 2, 3, 2)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(94, 24)
        btnSearch.TabIndex = 34
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Gold
        Label4.Location = New Point(116, 31)
        Label4.Name = "Label4"
        Label4.Size = New Size(428, 32)
        Label4.TabIndex = 0
        Label4.Text = "STUDENTS RECORDS INFORMATION"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(121, 63)
        Label5.Name = "Label5"
        Label5.Size = New Size(181, 17)
        Label5.TabIndex = 1
        Label5.Text = "PUP STUDENT INFORMATION"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.DarkRed
        Panel3.Controls.Add(PictureBox2)
        Panel3.Controls.Add(txtSearch)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label5)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(800, 400)
        Panel3.TabIndex = 36
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(45), CByte(45), CByte(45))
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(37, 18)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(68, 77)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' FrmStudents
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 393)
        Controls.Add(btnSearch)
        Controls.Add(Label1)
        Controls.Add(btnDeleteButton)
        Controls.Add(Button1)
        Controls.Add(btnRefreshButton)
        Controls.Add(btnCloseButton)
        Controls.Add(dgvStudents)
        Controls.Add(Panel3)
        Name = "FrmStudents"
        Text = "Form2"
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents btnCloseButton As Button
    Friend WithEvents btnRefreshButton As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnDeleteButton As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PictureBox2 As PictureBox
End Class
