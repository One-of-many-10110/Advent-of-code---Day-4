Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine($"The final total of all solutions is {FindShortestSolutions(GetInput())}.")
    End Sub

    Function FindShortestSolutions(Line As String) As Integer
        Dim CharCount As Integer, Positions As String()
        CharCount = CountUniqueChars(Line)
        For i As Integer = CharCount To Line.Length
            Positions = CheckLength(DivideLine(Line, i), i - 1)
            If Positions(0) <> "-1" Then
                Return i
            End If
        Next
        Return 0
    End Function

    Function CheckLength(SplitLine As List(Of String), CurrentLen As Integer) As String()
        Dim Positions(CurrentLen) As String
        For Each Segment As String In SplitLine
            For C As Integer = 0 To CurrentLen
                Try
                    If Segment(C) <> "?" Then
                        If Positions(C) = Nothing Then
                            Positions(C) = Segment(C)
                        ElseIf Positions(C) <> Segment(C) Then
                            Return {"-1"}
                        End If
                    End If
                Catch Ex As Exception
                End Try
            Next
        Next
        Return Positions
    End Function

    Function DivideLine(Line As String, Len As Integer) As List(Of String)
        Dim Out As New List(Of String)
        For I As Integer = 1 To Line.Length Step Len
            Out.Add(Mid(Line, I, Len))
        Next
        Return Out
    End Function

    Function CountUniqueChars(Line As String) As Integer
        Dim Found As New List(Of String), Count As Integer
        For Each Character As Char In Line
            If Character <> "?" And Not Found.Contains(Character) Then
                Count += 1
                Found.Add(Character)
            End If
        Next
        If Count = 0 Then Count += 1
        Return Count
    End Function

    Function GetInput() As String
        Return Replace(IO.File.ReadAllText(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "../../../", "Input.txt")), Environment.NewLine, "")
    End Function
End Module