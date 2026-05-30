Imports System.Drawing.Drawing2D
Imports System.ComponentModel
Imports System.Windows.Forms

Public Class RoundedPanel
    Inherits Panel

    Public Property BorderRadius As Integer = 20
    Public Property BorderColor As Color = Color.LightGray
    Public Property BorderSize As Integer = 1

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Using path As New GraphicsPath()
            Dim d As Integer = BorderRadius * 2
            path.AddArc(New Rectangle(0, 0, d, d), 180, 90)
            path.AddArc(New Rectangle(Width - d - 1, 0, d, d), 270, 90)
            path.AddArc(New Rectangle(Width - d - 1, Height - d - 1, d, d), 0, 90)
            path.AddArc(New Rectangle(0, Height - d - 1, d, d), 90, 90)
            path.CloseAllFigures()

            Me.Region = New Region(path)

            If BorderSize > 0 Then
                Using pen As New Pen(BorderColor, BorderSize)
                    pen.Alignment = PenAlignment.Inset
                    e.Graphics.DrawPath(pen, path)
                End Using
            End If
        End Using
    End Sub
End Class