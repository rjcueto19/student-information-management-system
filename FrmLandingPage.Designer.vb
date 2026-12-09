<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLandingPage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLandingPage))
        pnlHeader = New Panel()
        Label1 = New Label()
        lblUniversity = New Label()
        picLogo = New PictureBox()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        Label4 = New Label()
        Label2 = New Label()
        Panel2 = New Panel()
        Button3 = New Button()
        Button2 = New Button()
        btnGetStarted = New Button()
        Label3 = New Label()
        pnlHeader.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Maroon
        pnlHeader.Controls.Add(Label1)
        pnlHeader.Controls.Add(lblUniversity)
        pnlHeader.Location = New Point(133, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(751, 142)
        pnlHeader.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(39, 64)
        Label1.Name = "Label1"
        Label1.Size = New Size(544, 32)
        Label1.TabIndex = 2
        Label1.Text = "STUDENT INFORMATION MANAGEMENT SYSTEM" & vbCrLf
        ' 
        ' lblUniversity
        ' 
        lblUniversity.AutoSize = True
        lblUniversity.Font = New Font("Times New Roman", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUniversity.ForeColor = Color.Gold
        lblUniversity.Location = New Point(28, 22)
        lblUniversity.Name = "lblUniversity"
        lblUniversity.Size = New Size(597, 42)
        lblUniversity.TabIndex = 1
        lblUniversity.Text = "PULITIKNIK UNIBIRSITI OF PUP"
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.White
        picLogo.Image = CType(resources.GetObject("picLogo.Image"), Image)
        picLogo.Location = New Point(-4, 0)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(140, 142)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Silver
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-10, 142)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(449, 350)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Maroon
        Panel1.Controls.Add(Label4)
        Panel1.Location = New Point(-4, 488)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(884, 84)
        Panel1.TabIndex = 2
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Maroon
        Label4.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonFace
        Label4.Location = New Point(10, 31)
        Label4.Name = "Label4"
        Label4.Size = New Size(383, 18)
        Label4.TabIndex = 8
        Label4.Text = "©2026 Politiknik Unibirsiti of PUP. All Rights Reserved" & vbCrLf
        Label4.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Maroon
        Label2.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(109, 97)
        Label2.Name = "Label2"
        Label2.Size = New Size(256, 32)
        Label2.TabIndex = 4
        Label2.Text = "Manage students information, profiles, and " & vbCrLf & "enrolled courses in one system." & vbCrLf
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Maroon
        Panel2.Controls.Add(Button3)
        Panel2.Controls.Add(Button2)
        Panel2.Controls.Add(btnGetStarted)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(Label3)
        Panel2.Location = New Point(435, 142)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(449, 350)
        Panel2.TabIndex = 5
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.White
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.Gold
        Button3.Location = New Point(109, 271)
        Button3.Name = "Button3"
        Button3.Size = New Size(249, 46)
        Button3.TabIndex = 7
        Button3.Text = "EXIT APPLICATION"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.White
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.Gold
        Button2.Location = New Point(109, 219)
        Button2.Name = "Button2"
        Button2.Size = New Size(249, 46)
        Button2.TabIndex = 6
        Button2.Text = "ABOUT SYSTEM"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' btnGetStarted
        ' 
        btnGetStarted.FlatStyle = FlatStyle.Flat
        btnGetStarted.Font = New Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGetStarted.ForeColor = Color.Gold
        btnGetStarted.Location = New Point(109, 167)
        btnGetStarted.Name = "btnGetStarted"
        btnGetStarted.Size = New Size(249, 46)
        btnGetStarted.TabIndex = 5
        btnGetStarted.Text = "GET STARTED"
        btnGetStarted.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Gold
        Label3.Location = New Point(120, 51)
        Label3.Name = "Label3"
        Label3.Size = New Size(225, 88)
        Label3.TabIndex = 3
        Label3.Text = "WELCOME!" & vbCrLf & vbCrLf
        ' 
        ' FrmLandingPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(884, 561)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(picLogo)
        Controls.Add(pnlHeader)
        Controls.Add(PictureBox1)
        ForeColor = SystemColors.ActiveCaptionText
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FrmLandingPage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "PUP MANAGEMENT SYSTEM"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblUniversity As Label
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents btnGetStarted As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
End Class
