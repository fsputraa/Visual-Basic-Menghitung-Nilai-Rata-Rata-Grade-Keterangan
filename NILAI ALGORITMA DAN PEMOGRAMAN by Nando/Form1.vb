Public Class Form1
    Dim TULISAN As Integer
    Dim GERAK As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NIM.Text = "2021210069"
        NAMA.Text = "FERNANDO SAPUTRA"
        LV.Columns.Add("NIM", 70, HorizontalAlignment.Center)
        LV.Columns.Add("NAMA", 130, HorizontalAlignment.Center)
        LV.Columns.Add("JUMLAH", 80, HorizontalAlignment.Center)
        LV.Columns.Add("RATA - RATA", 80, HorizontalAlignment.Center)
        LV.Columns.Add("GRADE", 80, HorizontalAlignment.Center)
        LV.Columns.Add("KETERANGAN", 100, HorizontalAlignment.Center)
        GERAK = NAMAA.Text
        LV.View = View.Details
        LV.GridLines = True
        LV.FullRowSelect = True
    End Sub
    Private Sub NIM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NIM.KeyPress
        If e.KeyChar = Chr(13) Then NAMA.Focus()
    End Sub
    Private Sub NAMA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NAMA.KeyPress
        If e.KeyChar = Chr(13) Then NO1.Focus()
    End Sub
    Private Sub NO1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NO1.KeyPress
        If e.KeyChar = Chr(13) Then NO2.Focus()
    End Sub
    Private Sub NO1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NO1.TextChanged
        JUMLAH.Text = Val(NO1.Text) + Val(NO2.Text) + Val(NO3.Text)
        RATARATA.Text = FormatNumber((JUMLAH.Text) / 3)
    End Sub
    Private Sub NO2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NO2.KeyPress
        If e.KeyChar = Chr(13) Then NO3.Focus()
    End Sub
    Private Sub NO2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NO2.TextChanged
        JUMLAH.Text = Val(NO1.Text) + Val(NO2.Text) + Val(NO3.Text)
        RATARATA.Text = FormatNumber((JUMLAH.Text) / 3)
    End Sub
    Private Sub NO3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NO3.KeyPress
        If e.KeyChar = Chr(13) Then btnTAMPILKAN.Focus()
    End Sub
    Private Sub NO3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NO3.TextChanged
        JUMLAH.Text = Val(NO1.Text) + Val(NO2.Text) + Val(NO3.Text)
        RATARATA.Text = FormatNumber((JUMLAH.Text) / 3)
    End Sub
    Private Sub RATARATA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RATARATA.TextChanged
        If RATARATA.Text >= 90 Then
            GRADE.Text = "A"
        ElseIf RATARATA.Text >= 70 Then
            GRADE.Text = "B"
        ElseIf RATARATA.Text >= 60 Then
            GRADE.Text = "C"
        ElseIf RATARATA.Text <= 60 Then
            GRADE.Text = "D"
        End If

        If RATARATA.Text >= 65 Then
            KETERANGAN.Text = "LULUS"
        Else
            KETERANGAN.Text = "TIDAK LULUS"
        End If
    End Sub
    Private Sub btnTAMPILKAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTAMPILKAN.Click
        Dim TAMPILKAN As New ListViewItem
        TAMPILKAN.Text = NIM.Text
        TAMPILKAN.SubItems.Add(NAMA.Text)
        TAMPILKAN.SubItems.Add(JUMLAH.Text)
        TAMPILKAN.SubItems.Add(RATARATA.Text)
        TAMPILKAN.SubItems.Add(GRADE.Text)
        TAMPILKAN.SubItems.Add(KETERANGAN.Text)
        LV.Items.Add(TAMPILKAN)
        Call DELETE()
    End Sub
    Private Sub btnHPSDATA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHPSDATA.Click
        LV.Items.Clear()
    End Sub
    Private Sub btnHPSPILIHAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHPSPILIHAN.Click
        LV.Items.Remove(LV.SelectedItems(0))
    End Sub
    Private Sub btnKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "TERIMA KASIH YA!!! '-'")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Sub DELETE()
        NIM.Text = ""
        NAMA.Text = ""
        JUMLAH.Text = ""
        NO1.Text = ""
        NO2.Text = ""
        NO3.Text = ""
        NIM.Focus()
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        NAMAA.Text = TULISAN
        GERAK = Microsoft.VisualBasic.Right(GERAK, Len(GERAK) - 1) & Microsoft.VisualBasic.Left(GERAK, 1)
        NAMAA.Text = GERAK
    End Sub
End Class
