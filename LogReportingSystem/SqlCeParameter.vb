Friend Class SqlCeParameter
    Private v As String
    Private toArray As Byte()

    Public Sub New(v As String, toArray() As Byte)
        Me.v = v
        Me.toArray = toArray
    End Sub
End Class
