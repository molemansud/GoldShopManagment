<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.RoundedPanel29 = New GBMS.RoundedPanel()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.Button14 = New System.Windows.Forms.Button()
        Me.RoundedPanel30 = New GBMS.RoundedPanel()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.RoundedPanel29.SuspendLayout()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel12.SuspendLayout()
        Me.RoundedPanel30.SuspendLayout()
        Me.SuspendLayout()
        '
        'RoundedPanel29
        '
        Me.RoundedPanel29.BorderColor = System.Drawing.Color.Gray
        Me.RoundedPanel29.BorderRadius = 20
        Me.RoundedPanel29.BorderSize = 2
        Me.RoundedPanel29.Controls.Add(Me.dgv)
        Me.RoundedPanel29.Controls.Add(Me.Panel12)
        Me.RoundedPanel29.Controls.Add(Me.RoundedPanel30)
        Me.RoundedPanel29.Location = New System.Drawing.Point(167, 24)
        Me.RoundedPanel29.Name = "RoundedPanel29"
        Me.RoundedPanel29.Size = New System.Drawing.Size(794, 520)
        Me.RoundedPanel29.TabIndex = 21
        '
        'dgv
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgv.Location = New System.Drawing.Point(0, 150)
        Me.dgv.Name = "dgv"
        Me.dgv.RowHeadersWidth = 51
        Me.dgv.RowTemplate.Height = 26
        Me.dgv.Size = New System.Drawing.Size(791, 370)
        Me.dgv.TabIndex = 3
        '
        'Panel12
        '
        Me.Panel12.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Panel12.Controls.Add(Me.Button14)
        Me.Panel12.Location = New System.Drawing.Point(3, 70)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(990, 74)
        Me.Panel12.TabIndex = 2
        '
        'Button14
        '
        Me.Button14.BackColor = System.Drawing.Color.DarkGreen
        Me.Button14.FlatAppearance.BorderSize = 0
        Me.Button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button14.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button14.ForeColor = System.Drawing.Color.White
        Me.Button14.Location = New System.Drawing.Point(291, 9)
        Me.Button14.Margin = New System.Windows.Forms.Padding(2)
        Me.Button14.Name = "Button14"
        Me.Button14.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button14.Size = New System.Drawing.Size(165, 51)
        Me.Button14.TabIndex = 22
        Me.Button14.Text = "Search"
        Me.Button14.UseVisualStyleBackColor = False
        '
        'RoundedPanel30
        '
        Me.RoundedPanel30.BackColor = System.Drawing.Color.DarkGreen
        Me.RoundedPanel30.BorderColor = System.Drawing.Color.LightGray
        Me.RoundedPanel30.BorderRadius = 20
        Me.RoundedPanel30.BorderSize = 1
        Me.RoundedPanel30.Controls.Add(Me.Label59)
        Me.RoundedPanel30.Location = New System.Drawing.Point(-24, -10)
        Me.RoundedPanel30.Name = "RoundedPanel30"
        Me.RoundedPanel30.Size = New System.Drawing.Size(1045, 84)
        Me.RoundedPanel30.TabIndex = 1
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label59.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label59.Location = New System.Drawing.Point(58, 27)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(340, 41)
        Me.Label59.TabIndex = 7
        Me.Label59.Text = "Current Stock Overview"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1129, 568)
        Me.Controls.Add(Me.RoundedPanel29)
        Me.Name = "Form3"
        Me.Text = "Text"
        Me.RoundedPanel29.ResumeLayout(False)
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel12.ResumeLayout(False)
        Me.RoundedPanel30.ResumeLayout(False)
        Me.RoundedPanel30.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RoundedPanel29 As RoundedPanel
    Friend WithEvents dgv As DataGridView
    Friend WithEvents Panel12 As Panel
    Friend WithEvents RoundedPanel30 As RoundedPanel
    Friend WithEvents Label59 As Label
    Friend WithEvents Button14 As Button
End Class
