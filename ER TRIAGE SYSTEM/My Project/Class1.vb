Imports System.Collections.Generic
Imports System.Data.SqlClient

Public Class DatabaseManager
    Private Shared connectionString As String = "Server=localhost;Database=ER_Triage;Trusted_Connection=True;MultipleActiveResultSets=True"

    Public Shared Function SavePatient(patient As Patient, vitals As VitalSign, symptoms As List(Of String)) As Integer
        Dim patientID As Integer = 0

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using transaction As SqlTransaction = connection.BeginTransaction()
                Try
                    Dim patientQuery As String = "INSERT INTO Patients (FirstName, LastName, Age, Gender, PhoneNumber, IDNumber, ArrivalTime, ChiefComplaint, Status, RegistrationDate, KinName, KinPhoneNumber, Relationship, InsuranceProvider) VALUES (@FirstName, @LastName, @Age, @Gender, @Phone, @ID, @ArrivalTime, @Complaint, @Status, @RegDate, @KinName, @KinPhone, @Rel, @Ins); SELECT SCOPE_IDENTITY();"

                    Using cmd As New SqlCommand(patientQuery, connection, transaction)
                        cmd.Parameters.AddWithValue("@FirstName", patient.FullName)
                        cmd.Parameters.AddWithValue("@LastName", "")
                        cmd.Parameters.AddWithValue("@Age", patient.Age)
                        cmd.Parameters.AddWithValue("@Gender", If(patient.Gender, "Male"))
                        cmd.Parameters.AddWithValue("@Phone", If(String.IsNullOrEmpty(patient.PhoneNumber), DBNull.Value, patient.PhoneNumber))
                        cmd.Parameters.AddWithValue("@ID", If(String.IsNullOrEmpty(patient.PatientId), DBNull.Value, patient.PatientId))
                        cmd.Parameters.AddWithValue("@ArrivalTime", patient.ArrivalTime)
                        cmd.Parameters.AddWithValue("@Complaint", patient.ChiefComplaint)
                        cmd.Parameters.AddWithValue("@Status", "Waiting")
                        cmd.Parameters.AddWithValue("@RegDate", DateTime.Now)
                        cmd.Parameters.AddWithValue("@KinName", patient.kinName)
                        cmd.Parameters.AddWithValue("@KinPhone", patient.kinContactNumber)
                        cmd.Parameters.AddWithValue("@Rel", patient.KinRelationship)
                        cmd.Parameters.AddWithValue("@Ins", patient.InsuranceProvider)

                        patientID = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    Dim vitalsQuery As String = "INSERT INTO VitalSigns (PatientID, HeartRate, BloodPressureSystolic, BloodPressureDiastolic, Temperature, OxygenSaturation, PainLevel, RecordedTime) VALUES (@PatientID, @HR, @Systolic, @Diastolic, @Temp, @O2Sat, @Pain, @Time)"

                    Using cmd As New SqlCommand(vitalsQuery, connection, transaction)
                        cmd.Parameters.AddWithValue("@PatientID", patientID)
                        cmd.Parameters.AddWithValue("@HR", vitals.HeartRate)
                        cmd.Parameters.AddWithValue("@Systolic", vitals.BloodPressureSystolic)
                        cmd.Parameters.AddWithValue("@Diastolic", vitals.BloodPressureDiastolic)
                        cmd.Parameters.AddWithValue("@Temp", vitals.Temprature)
                        cmd.Parameters.AddWithValue("@O2Sat", vitals.OxygenSaturation)
                        cmd.Parameters.AddWithValue("@Pain", vitals.PainLevel)
                        cmd.Parameters.AddWithValue("@Time", DateTime.Now)
                        cmd.ExecuteNonQuery()
                    End Using

                    For Each symptom In symptoms
                        Dim symptomQuery As String = "INSERT INTO PatientSymptoms (PatientID, Symptom, RecordedTime) VALUES (@PatientID, @Symptom, @Time)"
                        Using cmd As New SqlCommand(symptomQuery, connection, transaction)
                            cmd.Parameters.AddWithValue("@PatientID", patientID)
                            cmd.Parameters.AddWithValue("@Symptom", symptom)
                            cmd.Parameters.AddWithValue("@Time", DateTime.Now)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    transaction.Commit()

                Catch ex As Exception
                    transaction.Rollback()
                    Throw New Exception("Database Error: " & ex.Message)
                End Try
            End Using
        End Using

        Return patientID
    End Function

    Public Shared Function GetPatientQueue() As DataTable
        Dim dt As New DataTable()
        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT p.PatientID, p.FirstName + ' ' + p.LastName AS Name, p.Age + ' / ' + p.Gender AS [Age/Gender], p.ChiefComplaint, p.Status, p.ArrivalTime FROM Patients p WHERE p.Status != 'Discharged' ORDER BY p.ArrivalTime ASC"
            Dim adapter As New SqlDataAdapter(query, connection)
            adapter.Fill(dt)
        End Using
        Return dt
    End Function
End Class
