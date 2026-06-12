Public Class TriageCalculator
    Public Shared Function CalculateTriageLevel(Vitals As VitalSign, SelectedSymptom As List(Of String)) As String
        Dim Score As Integer = Vitals.GetRiskScore()

        Dim criticalSymptom As String() = {"Chest pain", "Difficult Breathing", "Severe Bleeding", "Lost of consciousness", "Stroke Symptom", "Seizure"}

        If SelectedSymptom IsNot Nothing Then
            For Each symptom In SelectedSymptom
                If criticalSymptom.Contains(symptom) Then
                    Score += 3
                    Exit For
                End If
            Next
        End If

        If Score >= 7 Then
            Return "Critical"
        ElseIf Score >= 4 Then
            Return "Urgent"
        ElseIf Score >= 2 Then
            Return "Semi Urgent"
        Else
            Return "Non-Urgent"
        End If
    End Function

    Public Shared Function CalculateEstimatedWaitTime(triageLevel As String, queuePosition As Integer) As Integer
        Dim waitTime As Integer
        Select Case triageLevel
            Case "Critical"
                waitTime = 0
            Case "Urgent"
                waitTime = 15
            Case "Semi Urgent"
                waitTime = 30
            Case "Non-Urgent"
                waitTime = 60
            Case Else
                waitTime = 90
        End Select
        Return waitTime * queuePosition
    End Function
End Class
