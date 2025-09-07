
Imports System.Data.SqlClient

Public Class LoginForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LibraryShop;Trusted_Connection=True;")

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Try
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM Users WHERE Username=@username AND Password=@password"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                Dim count As Integer = CInt(cmd.ExecuteScalar())
                conn.Close()

                If count > 0 Then
                    MessageBox.Show("Đăng nhập thành công!")
                    Me.Hide()
                    MainForm.Show()
                Else
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu.")
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
                conn.Close()
            End Try
        End Sub

        Private Sub btnRegisterForm_Click(sender As Object, e As EventArgs) Handles btnRegisterForm.Click
            Me.Hide()
            RegisterForm.Show()
        End Sub
    End Class

    