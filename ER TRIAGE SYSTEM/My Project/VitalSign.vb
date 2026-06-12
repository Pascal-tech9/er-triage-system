Public Class VitalSign
    Public Property CustomSymptom As List(Of String)
    Public Property HeartRate As Integer = 0
    Public Property BloodPressureSystolic As Integer = 0
    Public Property BloodPressureDiastolic As Integer = 0
    Public Property Temprature As Decimal = 0
    Public Property OxygenSaturation As Decimal = 0
    Public Property PainLevel As Integer = 0

    Public Function IsAbnormal() As Boolean
        Return HeartRate < 60 Or HeartRate > 100 Or
            BloodPressureSystolic > 140 Or BloodPressureDiastolic > 60 Or BloodPressureDiastolic > 120 Or
            Temprature > 38 Or OxygenSaturation < 95
    End Function

    Public Function GetRiskScore() As Integer
        Dim Score As Integer = 0
        If HeartRate < 50 Or HeartRate > 120 Then Score += 2
        If BloodPressureSystolic < 90 Or BloodPressureSystolic > 180 Then Score += 2
        If OxygenSaturation < 90 Then Score += 3
        If PainLevel > 8 Then Score += 2
        Return Score
    End Function
End Class
