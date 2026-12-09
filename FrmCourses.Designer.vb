<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCourses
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCourses))
        txtSearch = New TextBox()
        btnSearch = New Button()
        dgvCourses = New DataGridView()
        btnRefreshCourses = New Button()
        btnDeleteCourses = New Button()
        btnUpdateCourses = New Button()
        btnAddCourses = New Button()
        btnCancelCourses = New Button()
        PictureBox2 = New PictureBox()
        Label4 = New Label()
        Label5 = New Label()
        Label1 = New Label()
        CType(dgvCourses, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(41, 125)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(503, 23)
        txtSearch.TabIndex = 0
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.SkyBlue
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearch.Location = New Point(545, 124)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(70, 24)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgvCourses
        ' 
        dgvCourses.BackgroundColor = SystemColors.Control
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvCourses.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvCourses.DefaultCellStyle = DataGridViewCellStyle2
        dgvCourses.Location = New Point(41, 152)
        dgvCourses.Name = "dgvCourses"
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvCourses.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvCourses.Size = New Size(574, 259)
        dgvCourses.TabIndex = 2
        ' 
        ' btnRefreshCourses
        ' 
        btnRefreshCourses.BackColor = Color.Silver
        btnRefreshCourses.FlatStyle = FlatStyle.Flat
        btnRefreshCourses.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRefreshCourses.Location = New Point(473, 417)
        btnRefreshCourses.Name = "btnRefreshCourses"
        btnRefreshCourses.Size = New Size(68, 23)
        btnRefreshCourses.TabIndex = 3
        btnRefreshCourses.Text = "REFRESH"
        btnRefreshCourses.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteCourses
        ' 
        btnDeleteCourses.FlatStyle = FlatStyle.Flat
        btnDeleteCourses.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDeleteCourses.ForeColor = Color.Gold
        btnDeleteCourses.Location = New Point(399, 417)
        btnDeleteCourses.Name = "btnDeleteCourses"
        btnDeleteCourses.Size = New Size(68, 23)
        btnDeleteCourses.TabIndex = 4
        btnDeleteCourses.Text = "DELETE"
        btnDeleteCourses.UseVisualStyleBackColor = True
        ' 
        ' btnUpdateCourses
        ' 
        btnUpdateCourses.BackColor = Color.Coral
        btnUpdateCourses.FlatStyle = FlatStyle.Flat
        btnUpdateCourses.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdateCourses.Location = New Point(325, 417)
        btnUpdateCourses.Name = "btnUpdateCourses"
        btnUpdateCourses.Size = New Size(68, 23)
        btnUpdateCourses.TabIndex = 5
        btnUpdateCourses.Text = "UPDATE"
        btnUpdateCourses.UseVisualStyleBackColor = False
        ' 
        ' btnAddCourses
        ' 
        btnAddCourses.BackColor = Color.Green
        btnAddCourses.FlatStyle = FlatStyle.Flat
        btnAddCourses.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddCourses.Location = New Point(251, 417)
        btnAddCourses.Name = "btnAddCourses"
        btnAddCourses.Size = New Size(68, 23)
        btnAddCourses.TabIndex = 6
        btnAddCourses.Text = "ADD"
        btnAddCourses.UseVisualStyleBackColor = False
        ' 
        ' btnCancelCourses
        ' 
        btnCancelCourses.BackColor = Color.DarkGray
        btnCancelCourses.FlatStyle = FlatStyle.Flat
        btnCancelCourses.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCancelCourses.Location = New Point(547, 417)
        btnCancelCourses.Name = "btnCancelCourses"
        btnCancelCourses.Size = New Size(68, 23)
        btnCancelCourses.TabIndex = 7
        btnCancelCourses.Text = "CANCEL"
        btnCancelCourses.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(45), CByte(45), CByte(45))
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(37, 9)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(68, 77)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Gold
        Label4.Location = New Point(116, 22)
        Label4.Name = "Label4"
        Label4.Size = New Size(360, 32)
        Label4.TabIndex = 8
        Label4.Text = "MANAGE STUDENTS COURSES"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(121, 54)
        Label5.Name = "Label5"
        Label5.Size = New Size(181, 17)
        Label5.TabIndex = 9
        Label5.Text = "PUP STUDENT INFORMATION"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Maroon
        Label1.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Gold
        Label1.Location = New Point(39, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(144, 21)
        Label1.TabIndex = 33
        Label1.Text = "Students Courses:"
        ' 
        ' FrmCourses
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Maroon
        ClientSize = New Size(663, 450)
        Controls.Add(Label1)
        Controls.Add(PictureBox2)
        Controls.Add(Label4)
        Controls.Add(Label5)
        Controls.Add(btnCancelCourses)
        Controls.Add(btnAddCourses)
        Controls.Add(btnUpdateCourses)
        Controls.Add(btnDeleteCourses)
        Controls.Add(btnRefreshCourses)
        Controls.Add(dgvCourses)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Name = "FrmCourses"
        Text = "Form2"
        CType(dgvCourses, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvCourses As DataGridView
    Friend WithEvents btnRefreshCourses As Button
    Friend WithEvents btnDeleteCourses As Button
    Friend WithEvents btnUpdateCourses As Button
    Friend WithEvents btnAddCourses As Button
    Friend WithEvents btnCancelCourses As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
End Class
