Imports System.Data.SqlClient
Imports System.Net
Imports AForge.Video
Imports AForge.Video.DirectShow
Imports ZXing

Public Class Form1
    Dim camera As VideoCaptureDevice
    Dim bitmap As Bitmap
    Dim listener As HttpListener = New HttpListener()
    Private Function ValidateUser(user As String, pass As String) As Boolean
        Dim query As String = "SELECT * FROM Users WHERE Username = @u AND PasswordHash = @p AND IsActive = 1"

        ' 2. تجهيز البارامترات
        Dim params As New List(Of SqlParameter)
        params.Add(New SqlParameter("@u", user))
        params.Add(New SqlParameter("@p", pass))

        ' 3. استدعاء دالة ExecuteSelect من الكلاس الجاهز عندك
        Dim resultTable As DataTable = DatabaseHelper.ExecuteSelect(query, params)

        ' 4. التحقق
        If resultTable.Rows.Count > 0 Then
            Return True ' الموظف موجود وكلمة المرور صحيحة
        Else
            Return False ' خطأ في البيانات
        End If
    End Function



    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        'If ValidateUser(txtUsername.Text, txtPassword.Text) Then
        '    ' إذا كانت صحيحة: نفتح المنظومة
        '    Form2.Show()
        '    Me.Hide()
        'Else
        '    ' إذا كانت خاطئة: نمنعه من الدخول
        '    MessageBox.Show("خطأ: اسم المستخدم أو كلمة المرور غير صحيحة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
        Form2.Show()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlQR.Visible = False
    End Sub


    Private Sub CaptureFrame(sender As Object, eventArgs As NewFrameEventArgs)

        bitmap = DirectCast(eventArgs.Frame.Clone(), Bitmap)
        PictureBox.Image = bitmap

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim devices As New FilterInfoCollection(FilterCategory.VideoInputDevice)

        camera = New VideoCaptureDevice(devices(0).MonikerString)
        AddHandler camera.NewFrame, AddressOf CaptureFrame
        camera.Start()

        Timer1.Interval = 300
        Timer1.Start()
    End Sub

    Private Sub btnOpenCamera_Click(sender As Object, e As EventArgs)
        Dim devices As New FilterInfoCollection(FilterCategory.VideoInputDevice)

        camera = New VideoCaptureDevice(devices(0).MonikerString)
        AddHandler camera.NewFrame, AddressOf CaptureFrame
        camera.Start()

        Timer1.Interval = 300
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If bitmap IsNot Nothing Then

            Dim reader As New BarcodeReader()
            Dim result = reader.Decode(bitmap)

            If result IsNot Nothing Then

                Dim qr As String = result.Text
                qr = qr.Replace("https://gold-system.local/", "")


                Timer1.Stop()
                camera.Stop()

                If AuthService.LoginByQR(qr) Then

                    Form2.Show()
                    Me.Hide()

                Else

                    MessageBox.Show("QR غير صحيح")

                    Timer1.Start()
                    camera.Start()

                End If

            End If

        End If

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        pnlQR.Visible = True
        Panel1.Visible = False
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ' وقف التايمر
            Timer1.Stop()

            ' وقف الكاميرا
            If camera IsNot Nothing AndAlso camera.IsRunning Then
                camera.SignalToStop()
                camera.WaitForStop()
                camera = Nothing
            End If

            ' تفريغ الصورة
            PictureBox.Image = Nothing

        Catch ex As Exception
            MessageBox.Show("خطأ في إيقاف الكاميرا: " & ex.Message)
        End Try
    End Sub
End Class
