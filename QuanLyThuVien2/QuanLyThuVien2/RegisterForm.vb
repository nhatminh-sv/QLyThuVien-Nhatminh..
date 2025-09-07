
Imports System.Data.SqlClient

Public Class RegisterForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LibraryShop;Trusted_Connection=True;")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            If txtUsername.Text = "" Or txtPassword.Text = "" Then
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.")
                Exit Sub
            End If

            Try
                conn.Open()
                Dim query As String = "INSERT INTO Users (Username, Password) VALUES (@username, @password)"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                cmd.ExecuteNonQuery()
                conn.Close()
                MessageBox.Show("Đăng ký thành công!")
                Me.Hide()
                LoginForm.Show()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
                conn.Close()
            End Try
        End Sub

        ' Nút Back → quay lại LoginForm
        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            Me.Hide()
            LoginForm.Show()
        End Sub
    End Class


