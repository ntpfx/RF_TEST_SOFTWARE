' ========================================
' TestSequence.vb - Simple version
' ========================================

Public Class TestSequence
    Public Property SequenceName As String
    Public Property Steps As New List(Of TestStep)

    Public Sub New(name As String)
        Me.SequenceName = name
    End Sub

    Public Sub AddStep(sstep As TestStep)
        Steps.Add(sstep)
    End Sub
End Class
