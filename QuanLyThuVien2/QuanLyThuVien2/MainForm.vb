Imports System.Data.SqlClient

Public Class MainForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LibraryShop;Trusted_Connection=True;")
    Dim selectedBookID As Integer = -1

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBooks()
    End Sub

    ' Load dữ liệu sách vào DataGridView
    Private Sub LoadBooks()
        Try
            Dim query As String = "SELECT * FROM Books"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvBooks.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    ' Khi chọn sách trong DataGridView
    Private Sub dgvBooks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvBooks.Rows(e.RowIndex)
            selectedBookID = row.Cells("BookID").Value
            txtTitle.Text = row.Cells("Title").Value.ToString()
            txtAuthor.Text = row.Cells("Author").Value.ToString()
            txtYear.Text = row.Cells("Year").Value.ToString()
            txtQuantity.Text = row.Cells("Quantity").Value.ToString()
        End If
    End Sub

    ' Thêm sách
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            conn.Open()
            Dim query As String = "INSERT INTO Books (Title, Author, Year, Quantity) VALUES (@title, @author, 
@year, @quantity)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@title", txtTitle.Text)
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
            cmd.Parameters.AddWithValue("@year", CInt(txtYear.Text))
            cmd.Parameters.AddWithValue("@quantity", CInt(txtQuantity.Text))
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Thêm sách thành công!")
            LoadBooks()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Sửa sách
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedBookID = -1 Then
            MessageBox.Show("Vui lòng chọn sách cần sửa.")
            Exit Sub
        End If
        Try
            conn.Open()
            Dim query As String = "UPDATE Books SET Title=@title, Author=@author, Year=@year, Quantity=@quantity
 WHERE BookID=@id"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@title", txtTitle.Text)
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
            cmd.Parameters.AddWithValue("@year", CInt(txtYear.Text))
            cmd.Parameters.AddWithValue("@quantity", CInt(txtQuantity.Text))
            cmd.Parameters.AddWithValue("@id", selectedBookID)
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Cập nhật sách thành công!")
            LoadBooks()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Xoá sách
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedBookID = -1 Then
            MessageBox.Show("Vui lòng chọn sách cần xoá.")
            Exit Sub
        End If
        Try
            conn.Open()
            Dim query As String = "DELETE FROM Books WHERE BookID=@id"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", selectedBookID)
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Xoá sách thành công!")
            LoadBooks()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        LoginForm.Show()
    End Sub

End Class
