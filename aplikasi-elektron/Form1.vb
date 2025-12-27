Imports System.Net.Http
Imports Newtonsoft.Json

Public Class Form1
    Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim client As New HttpClient()
        Dim response = Await client.GetStringAsync("http://localhost:3000/api/buku")
        MessageBox.Show(response)
    End Sub
End Class
