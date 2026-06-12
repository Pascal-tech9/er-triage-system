Imports System.Reflection.Emit
Imports System.Runtime

Public Class Form1
    Dim newPatient As New Patient()
    Dim SelectedSymptom As New List(Of String)

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub BtnClassify_Click(sender As Object, e As EventArgs) Handles BtnClassify.Click
        Dim CurrentVitals As New VitalSign()
        
        If IsNumeric(TxtHeartrate.Text) Then CurrentVitals.HeartRate = Val(TxtHeartrate.Text)
        If IsNumeric(TxtBoxSystolic.Text) Then CurrentVitals.BloodPressureSystolic = Val(TxtBoxSystolic.Text)
        If IsNumeric(TxtDiastolic.Text) Then CurrentVitals.BloodPressureDiastolic = Val(TxtDiastolic.Text)
        If IsNumeric(TxtTemprature.Text) Then CurrentVitals.Temprature = Val(TxtTemprature.Text)
        If IsNumeric(Txt02saturation.Text) Then CurrentVitals.OxygenSaturation = Val(Txt02saturation.Text)
        If IsNumeric(NumPainLevel.Text) Then CurrentVitals.PainLevel = Val(NumPainLevel.Text)

        Dim Level As String = TriageCalculator.CalculateTriageLevel(CurrentVitals, SelectedSymptom)
        Dim Position As Integer = 5
        Dim EstimatedTime As Integer = TriageCalculator.CalculateEstimatedWaitTime(Level, Position)

        MsgBox("Triage Level: " & Level & vbCrLf & "Estimated Wait Time: " & EstimatedTime & " minutes", MsgBoxStyle.Information, "Triage Result")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BtnOverview.Click
        ShowMainPanel(Overview, BtnOverview)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles BtnStart1.Click
        ShowMainPanel(Overview, BtnStart1)
    End Sub

    Private Sub ShowMainPanel(targetPanel As Panel, targetButton As Button)
        Overview.Visible = False
        Registration.Visible = False
        Clinical.Visible = False
        Risk.Visible = False
        Queue.Visible = False
        Reports.Visible = False

        BtnOverview.BackColor = Color.Transparent
        BtnPatient.BackColor = Color.Transparent
        BtnClinic.BackColor = Color.Transparent
        BtnRisk.BackColor = Color.Transparent
        BtnQueue.BackColor = Color.Transparent
        BtnReports.BackColor = Color.Transparent
        BtnStart1.BackColor = Color.Transparent

        targetPanel.Visible = True
        targetPanel.BringToFront()
        targetButton.BackColor = Color.ForestGreen
        targetButton.ForeColor = Color.WhiteSmoke
    End Sub

    Private Sub BtnPatient_Click(sender As Object, e As EventArgs) Handles BtnPatient.Click
        ShowMainPanel(Registration, BtnPatient)
    End Sub

    Private Sub BtnClinic_Click(sender As Object, e As EventArgs) Handles BtnClinic.Click
        ShowMainPanel(Clinical, BtnClinic)
    End Sub

    Private Sub BtnRisk_Click(sender As Object, e As EventArgs) Handles BtnRisk.Click
        ShowMainPanel(Risk, BtnRisk)
    End Sub

    Private Sub BtnQueue_Click(sender As Object, e As EventArgs) Handles BtnQueue.Click
        ShowMainPanel(Queue, BtnQueue)
    End Sub

    Private Sub BtnReports_Click(sender As Object, e As EventArgs) Handles BtnReports.Click
        ShowMainPanel(Reports, BtnReports)
    End Sub

    Private Sub Btnstart2_Click(sender As Object, e As EventArgs) Handles Btnstart2.Click
        ShowMainPanel(Registration, Btnstart2)
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
    End Sub

    Private Sub TxtPatientName_TextChanged(sender As Object, e As EventArgs) Handles TxtPatientName.TextChanged
        newPatient.FullName = TxtPatientName.Text
    End Sub

    Private Sub TxtID_TextChanged(sender As Object, e As EventArgs) Handles TxtID.TextChanged
        newPatient.PatientId = TxtID.Text
    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint
    End Sub

    Private Sub TXTKinName_TextChanged(sender As Object, e As EventArgs) Handles TXTKinName.TextChanged
        newPatient.kinName = TXTKinName.Text
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Btn2clinical.Click
        Registration.Visible = False
        ShowMainPanel(Clinical, Btn2clinical)
    End Sub

    Private Sub AddSymptom(symptom As String)
        If Not SelectedSymptom.Contains(symptom) Then SelectedSymptom.Add(symptom)
    End Sub

    Private Sub RemoveSymptom(symptom As String)
        If SelectedSymptom.Contains(symptom) Then SelectedSymptom.Remove(symptom)
    End Sub

    Private Sub CheckBoxSeizure_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxSeizure.CheckedChanged
        If CheckBoxSeizure.Checked Then AddSymptom("Seizure") Else RemoveSymptom("Seizure")
    End Sub

    Private Sub CheckBoxPoisoning_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxPoisoning.CheckedChanged
        If CheckBoxPoisoning.Checked Then AddSymptom("Poisoning") Else RemoveSymptom("Poisoning")
    End Sub

    Private Sub Clinical_Paint(sender As Object, e As PaintEventArgs) Handles Clinical.Paint
    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles Txt02saturation.TextChanged
    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs) Handles Panel7.Paint
    End Sub

    Private Sub CheckBoxChestPain_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxChestPain.CheckedChanged
        If CheckBoxChestPain.Checked Then AddSymptom("Chest Pain") Else RemoveSymptom("Chest Pain")
    End Sub

    Private Sub CheckBoxSevereBleeding_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxSevereBleeding.CheckedChanged
        If CheckBoxSevereBleeding.Checked Then AddSymptom("Severe Bleeding") Else RemoveSymptom("Severe Bleeding")
    End Sub

    Private Sub CheckBoxFever_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxFever.CheckedChanged
        If CheckBoxFever.Checked Then AddSymptom("Fever") Else RemoveSymptom("Fever")
    End Sub

    Private Sub CheckBoxDizziness_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxDizziness.CheckedChanged
        If CheckBoxDizziness.Checked Then AddSymptom("Dizziness") Else RemoveSymptom("Dizziness")
    End Sub

    Private Sub CheckBoxBurns_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBurns.CheckedChanged
        If CheckBoxBurns.Checked Then AddSymptom("Burns") Else RemoveSymptom("Burns")
    End Sub

    Private Sub CheckBoxdifficultBreathing_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxdifficultBreathing.CheckedChanged
        If CheckBoxdifficultBreathing.Checked Then AddSymptom("Difficult Breathing") Else RemoveSymptom("Difficult Breathing")
    End Sub

    Private Sub CheckBoxUnconsiousness_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxUnconsiousness.CheckedChanged
        If CheckBoxUnconsiousness.Checked Then AddSymptom("Unconsciousness") Else RemoveSymptom("Unconsciousness")
    End Sub

    Private Sub chbSeverepain_CheckedChanged(sender As Object, e As EventArgs) Handles chbSeverepain.CheckedChanged
        If chbSeverepain.Checked Then AddSymptom("Severe pain") Else RemoveSymptom("Severe pain")
    End Sub

    Private Sub CheckBoxVomiting_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxVomiting.CheckedChanged
        If CheckBoxVomiting.Checked Then AddSymptom("Vomiting") Else RemoveSymptom("Vomiting")
    End Sub

    Private Sub CheckBoxTrauma_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxTrauma.CheckedChanged
        If CheckBoxTrauma.Checked Then AddSymptom("Trauma") Else RemoveSymptom("Trauma")
    End Sub

    Private Sub Risk_Paint(sender As Object, e As PaintEventArgs) Handles Risk.Paint
    End Sub

    Private Sub Label32_Click(sender As Object, e As EventArgs) Handles Label32.Click
    End Sub

    Private Sub Label39_Click(sender As Object, e As EventArgs) Handles Label39.Click
    End Sub

    Private Sub Label37_Click(sender As Object, e As EventArgs) Handles Label37.Click
    End Sub

    Private Sub Label41_Click(sender As Object, e As EventArgs) Handles Label41.Click
    End Sub

    Private Sub Label44_Click(sender As Object, e As EventArgs) Handles Label44.Click
    End Sub

    Private Sub Label65_Click(sender As Object, e As EventArgs) Handles Label65.Click
    End Sub

    Private Sub DtpDOB_ValueChanged(sender As Object, e As EventArgs) Handles DtpDOB.ValueChanged
        Dim BirthDate As DateTime = DtpDOB.Value
        newPatient.Age = DateTime.Now.Year - BirthDate.Year
        If DateTime.Now < BirthDate.AddYears(newPatient.Age) Then newPatient.Age -= 1
    End Sub

    Private Sub mTxtPhonePatientNum_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs)
        newPatient.PhoneNumber = mTxtPhonePatientNum.Text
    End Sub

    Private Sub CBRelationship_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBRelationship.SelectedIndexChanged
        newPatient.KinRelationship = CBRelationship.Text
    End Sub

    Private Sub mTxtCONTACTNum_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs) Handles mTxtCONTACTNum.MaskInputRejected
        newPatient.kinContactNumber = mTxtCONTACTNum.Text
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TxtAddress.TextChanged
        newPatient.KinAdress = TxtAddress.Text
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBInsuranceProvider.SelectedIndexChanged
        newPatient.InsuranceProvider = CBInsuranceProvider.Text
    End Sub

    Private Sub DtpArrivalTime_ValueChanged(sender As Object, e As EventArgs) Handles DtpArrivalTime.ValueChanged
        newPatient.ArrivalTime = DtpArrivalTime.Value
    End Sub

    Private Sub BtnAmbulance_Click(sender As Object, e As EventArgs) Handles BtnAmbulance.Click
        newPatient.ArrivalMethod = "Ambulance"
    End Sub

    Private Sub BtnWalkIn_Click(sender As Object, e As EventArgs) Handles BtnWalkIn.Click
        newPatient.ArrivalMethod = "Walk-In"
    End Sub

    Private Sub BtnRefferal_Click(sender As Object, e As EventArgs) Handles BtnRefferal.Click
        newPatient.ArrivalMethod = "Referral"
    End Sub

    Private Sub RBACCPerson_CheckedChanged(sender As Object, e As EventArgs) Handles RBACCPerson.CheckedChanged
        newPatient.Accompanying = "Yes"
    End Sub

    Private Sub RBMale_CheckedChanged(sender As Object, e As EventArgs) Handles RBMale.CheckedChanged
        If RBMale.Checked Then newPatient.Gender = "Male"
    End Sub

    Private Sub RBFemale_CheckedChanged(sender As Object, e As EventArgs) Handles RBFemale.CheckedChanged
        If RBFemale.Checked Then newPatient.Gender = "Female"
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TxtPatientDescription.TextChanged
        newPatient.ChiefComplaint = TxtPatientDescription.Text
    End Sub

    Private Sub TxtHeartrate_TextChanged(sender As Object, e As EventArgs) Handles TxtHeartrate.TextChanged
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Try
            DataGridView.DataSource = DatabaseManager.GetPatientQueue
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        BackColor = Color.Green
    End Sub
End Class
