Imports System.Text


Public NotInheritable Class StatReportBuilder
    Private Sub New()
    End Sub

    Public Structure StatRow
        Public Name As String
        Public Value As String
    End Structure

    ''' <summary>
    ''' สร้างรายการพารามิเตอร์แบบเดียวกับใน PDF (หนึ่งคอลัมน์ต่อ CH)
    ''' </summary>
    Public Shared Function BuildStatReport(dllDir As String,
                                           resource As String,
                                           channel As String,
                                           Optional units As Boonton5000.PwrSnsrUnitsEnum = Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm,
                                           Optional freqHz As Single = 3.5E+9F,
                                           Optional average As Integer = 16,
                                           Optional ccdfTraceCount As Integer = 200) As List(Of StatRow)

        ' ให้ Loader เห็น DLL และเปิด session
        BoontonRTP5000.UseDllFolder(dllDir)
        Dim vi As Integer = 0
        Dim rc As Integer
        Dim rows As New List(Of StatRow)

        ' helpers -----------------------
        Dim UnitLabel As String = If(units = Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm, "dB", "dB") ' ตารางตัวอย่างโชว์ dB
        Dim fmtPwr As Func(Of Boonton5000.PwrSnsrCondCodeEnum, Double, String) =
            Function(cc, v)
                Select Case cc
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeNormal : Return $"{v:0.###} {UnitLabel}"
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeUnderrange : Return "-Low- " & UnitLabel
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeOverrange : Return "-High- " & UnitLabel
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeError : Return "-Err- " & UnitLabel
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeMeasurementStopped : Return "-- " & UnitLabel
                    Case Else : Return "-- " & UnitLabel
                End Select
            End Function

        Dim fmtPct As Func(Of Boonton5000.PwrSnsrCondCodeEnum, Double, String) =
            Function(cc, v)
                Select Case cc
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeNormal : Return $"{v:0.###} %"
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeUnderrange : Return "-Low- %"
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeOverrange : Return "-High- %"
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeError : Return "-Err- %"
                    Case Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeMeasurementStopped : Return "-- %"
                    Case Else : Return "-- %"
                End Select
            End Function

        Try
            ' ---------- Session / Channel minimum setup ----------
            rc = BoontonRTP5000.PwrSnsr_init(resource, vi) : MustOK(rc, vi, "init")
            rc = BoontonRTP5000.PwrSnsr_SetTimeOut(vi, 7000) : MustOK(rc, vi, "SetTimeOut")
            rc = BoontonRTP5000.PwrSnsr_SetFetchLatency(vi, 50) : MustOK(rc, vi, "SetFetchLatency")
            rc = BoontonRTP5000.PwrSnsr_SetUnits(vi, channel, units) : MustOK(rc, vi, "SetUnits")
            rc = BoontonRTP5000.PwrSnsr_SetFrequency(vi, channel, freqHz) : MustOK(rc, vi, "SetFrequency")
            rc = BoontonRTP5000.PwrSnsr_SetAverage(vi, channel, average) : MustOK(rc, vi, "SetAverage")
            rc = BoontonRTP5000.PwrSnsr_SetCCDFTraceCount(vi, channel, ccdfTraceCount) : MustOK(rc, vi, "SetCCDFTraceCount")

            'Set Tringger

            rc = BoontonRTP5000.PwrSnsr_SetTrigLevel(vi, 0) : MustOK(rc, vi, "SetTriggerLevel")
            rc = BoontonRTP5000.PwrSnsr_SetTrigMode(vi, Boonton5000.PwrSnsrTriggerModeEnum.PwrSnsrTriggerModeAuto) : MustOK(rc, vi, "PwrSnsr_SetTrigMode")
            rc = BoontonRTP5000.PwrSnsr_SetTrigSource(vi, Boonton5000.PwrSnsrTriggerSourceEnum.PwrSnsrTriggerSourceChannel1) : MustOK(rc, vi, "PwrSnsr_SetTrigSource")
            rc = BoontonRTP5000.PwrSnsr_SetTrigSlope(vi, Boonton5000.PwrSnsrTriggerSlopeEnum.PwrSnsrTriggerSlopePositive) : MustOK(rc, vi, "PwrSnsr_SetTrigSlope")

            'Config Statis
            rc = BoontonRTP5000.PwrSnsr_SetHorizontalOffset(vi, channel, 0) : MustOK(rc, vi, "PwrSnsr_SetHorizontalOffset")
            rc = BoontonRTP5000.PwrSnsr_SetHorizontalScale(vi, channel, 2) : MustOK(rc, vi, "PwrSnsr_SetHorizontalScale")
            rc = BoontonRTP5000.PwrSnsr_SetTermCount(vi, channel, 4096000000.0) : MustOK(rc, vi, "PwrSnsr_SetTermCount")
            rc = BoontonRTP5000.PwrSnsr_SetPercentPosition(vi, channel, 0.1) : MustOK(rc, vi, "PwrSnsr_SetPercentPosition")

            ' reset & capture คร่าว ๆ เพื่อให้มีข้อมูลสถิติ
            rc = BoontonRTP5000.PwrSnsr_InitiateAquisition(vi) : MustOK(rc, vi, "PwrSnsr_InitiateAquisition")
            rc = BoontonRTP5000.PwrSnsr_StatModeReset(vi, channel) : MustOK(rc, vi, "StatModeReset")
            rc = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 1) : MustOK(rc, vi, "SetCapture(ON)")
            Threading.Thread.Sleep(1200)
            ' rc = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 0) : MustOK(rc, vi, "SetCapture(OFF)")

            ' ---------- Summary array ----------
            Dim Pavg, Ppeak, Pmin, PkToAvg, CursorPwr, CursorPct, SampleCount, SecondsRun As Double
            Dim cPavg, cPpeak, cPmin, cPkToAvg, cCurPwr, cCurPct, cSamp, cTime As Boonton5000.PwrSnsrCondCodeEnum

            rc = BoontonRTP5000.PwrSnsr_FetchStatMeasurementArray(
                    vi, channel,
                    Pavg, cPavg,
                    Ppeak, cPpeak,
                    Pmin, cPmin,
                    PkToAvg, cPkToAvg,
                    CursorPwr, cCurPwr,
                    CursorPct, cCurPct,
                    SampleCount, cSamp,
                    SecondsRun, cTime) : MustOK(rc, vi, "FetchStatMeasurementArray")

            ' ---------- CCDF: Power @ Percent ----------
            Dim percents() As Double = {10, 1, 0.1, 0.01, 0.001, 0.0001}
            For Each p In percents
                Dim cc As Boonton5000.PwrSnsrCondCodeEnum
                Dim val As Double
                rc = BoontonRTP5000.PwrSnsr_FetchCCDFPower(vi, channel, p, cc, val) : MustOK(rc, vi, $"FetchCCDFPower({p}%)")
                rows.Add(New StatRow With {.Name = If(p >= 1, $"{p:0.#}%", $"{p:0.####}%"), .Value = fmtPwr(cc, val)})
            Next

            ' ---------- Pct at 0 dB ----------
            Dim ccPct0 As Boonton5000.PwrSnsrCondCodeEnum, valPct0 As Double
            rc = BoontonRTP5000.PwrSnsr_FetchCCDFPercent(vi, channel, 0.0, ccPct0, valPct0) : MustOK(rc, vi, "FetchCCDFPercent(0 dB)")
            rows.Add(New StatRow With {.Name = "Pct at 0dB", .Value = fmtPct(ccPct0, valPct0)})

            ' ---------- Cursor Pct / Cursor Pwr ----------
            Dim ccCurPct2 As Boonton5000.PwrSnsrCondCodeEnum, vCurPct2 As Double
            rc = BoontonRTP5000.PwrSnsr_FetchCursorPercent(vi, channel, ccCurPct2, vCurPct2) : MustOK(rc, vi, "FetchCursorPercent")
            rows.Add(New StatRow With {.Name = "Cursor Pct", .Value = fmtPct(ccCurPct2, vCurPct2)})

            Dim ccCurPwr2 As Boonton5000.PwrSnsrCondCodeEnum, vCurPwr2 As Double
            rc = BoontonRTP5000.PwrSnsr_FetchCursorPower(vi, channel, ccCurPwr2, vCurPwr2) : MustOK(rc, vi, "FetchCursorPower")
            rows.Add(New StatRow With {.Name = "Cursor Pwr", .Value = fmtPwr(ccCurPwr2, vCurPwr2)})

            ' ---------- Average / Max / Min ----------
            rows.Add(New StatRow With {.Name = "Average", .Value = fmtPwr(cPavg, Pavg)})
            rows.Add(New StatRow With {.Name = "Max", .Value = fmtPwr(cPpeak, Ppeak)})
            rows.Add(New StatRow With {.Name = "Min", .Value = fmtPwr(cPmin, Pmin)})

            ' ---------- Peak/Avg (dB) ----------
            rows.Add(New StatRow With {.Name = "Peak/Avg", .Value = fmtPwr(cPkToAvg, PkToAvg)})

            ' ---------- Dynamic Rng (Max - Min) ----------
            Dim dynStr As String = "-- dB"
            If cPpeak = Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeNormal AndAlso cPmin = Boonton5000.PwrSnsrCondCodeEnum.PwrSnsrCondCodeNormal Then
                dynStr = $"{(Ppeak - Pmin):0.###} dB"
            End If
            rows.Add(New StatRow With {.Name = "Dynamic Rng", .Value = dynStr})

            Return rows

        Finally
            If vi <> 0 Then BoontonRTP5000.PwrSnsr_close(vi)

        End Try
    End Function

    ' ---------- error helper ----------
    Private Shared Sub MustOK(rc As Integer, vi As Integer, ctx As String)
        If rc = 0 Then Return
        Dim code As Integer = 0
        Dim sb As New StringBuilder(1024)
        Dim rc2 = BoontonRTP5000.PwrSnsr_GetError(vi, code, sb.Capacity, sb)
        Dim msg = If(rc2 = 0, $"[{code}] {sb}", $"rc={rc} (GetError rc={rc2})")
        Throw New InvalidOperationException($"{ctx} failed: {msg}")
    End Sub
End Class
