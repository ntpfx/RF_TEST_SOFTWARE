Public Class ClassFreq
    Private _noTotalLinks As Integer
    Private _linkNumber As Integer
    Private _bw As Integer
    Private _rfmNo As Integer
    Private _freqsFromFile As Boolean
    Private _oduNo As Integer
    Private _omt As Boolean = False
    Private _trr As Boolean = False

    Private _txLow As Integer = -1
    Private _txHigh As Integer = -1
    Private _rxLow As Integer = -1
    Private _rxHigh As Integer = -1

    Private _fMin As Integer = -1
    Private _fMax As Integer = -1

    Private _stepTx As Integer = 0
    Private _stepRx As Integer = 0

    Private _txFreq As Double = -1
    Private _rxFreq As Double = -1


    Public Sub New(noTotalLinks As Integer, linkNumber As Integer, bw As Integer, rfmNo As Integer, freqsFromFile As Boolean, oduNo As Integer)
        _noTotalLinks = noTotalLinks
        _linkNumber = linkNumber
        _bw = bw
        _rfmNo = rfmNo
        _freqsFromFile = freqsFromFile
        _oduNo = oduNo
    End Sub

    Public Property TxLow As Integer
        Get
            Return _txLow
        End Get
        Set(value As Integer)
            _txLow = value
        End Set
    End Property

    Public Property TxHigh As Integer
        Get
            Return _txHigh
        End Get
        Set(value As Integer)
            _txHigh = value
        End Set
    End Property

    Public Property RxLow As Integer
        Get
            Return _rxLow
        End Get
        Set(value As Integer)
            _rxLow = value
        End Set
    End Property

    Public Property RxHigh As Integer
        Get
            Return _rxHigh
        End Get
        Set(value As Integer)
            _rxHigh = value
        End Set
    End Property

    Public Property FMin As Integer
        Get
            Return _fMin
        End Get
        Set(value As Integer)
            _fMin = value
        End Set
    End Property

    Public Property FMax As Integer
        Get
            Return _fMax
        End Get
        Set(value As Integer)
            _fMax = value
        End Set
    End Property

    Private Function TxLowIntersect() As Integer
        Return Math.Max(TxLow, FMin)
    End Function

    Private Function RxLowIntersect() As Integer
        Return Math.Max(RxLow, FMin)
    End Function

    Private Function TxHighIntersect() As Integer
        Return Math.Min(TxHigh, FMax)
    End Function

    Private Function RxHighIntersect() As Integer
        Return Math.Min(RxHigh, FMax)
    End Function

    Private Function TxLowIntersectBW() As Integer
        Return TxLowIntersect() + _bw / 2
    End Function

    Private Function RxLowIntersectBW() As Integer
        Return RxLowIntersect() + _bw / 2
    End Function

    Private Function TxHighIntersectBW() As Integer
        Return TxHighIntersect() - _bw / 2
    End Function

    Private Function RxHighIntersectBW() As Integer
        Return RxHighIntersect() - _bw / 2
    End Function

    Public Function FrequencyWidth() As Integer
        Return Math.Min(Math.Abs(TxHighIntersect() - TxLowIntersect()), Math.Abs(RxHighIntersect() - RxLowIntersect()))
    End Function

    Public Function CalculateStep() As Boolean
        If TxLowIntersectBW() > TxHighIntersectBW() Or RxLowIntersectBW() > RxHighIntersectBW() Then
            Return False
        Else
            If _noTotalLinks <= 1 Then
                _stepRx = 0
                _stepTx = 0
            Else
                _stepRx = (RxHighIntersectBW() - RxLowIntersectBW()) / (_noTotalLinks - 1)
                _stepTx = (TxHighIntersectBW() - TxLowIntersectBW()) / (_noTotalLinks - 1)
            End If
            Console.WriteLine(_stepRx)
            Console.WriteLine(_stepTx)
            Return True
        End If
    End Function

    Public Function GetTxFreq() As String
        If _freqsFromFile Then
            Return _txFreq.ToString("F1")
        End If
        Dim retFreq As Integer
        If _trr And _oduNo = 1 Then
            Select Case _linkNumber
                Case 1
                    retFreq = TxHighIntersectBW()
                Case _noTotalLinks
                    retFreq = TxLowIntersectBW()
                Case Else
                    retFreq = TxHighIntersectBW() - _stepTx * (_linkNumber - 1)
            End Select
        ElseIf _trr And _oduNo = 2 Then
            Select Case _linkNumber
                Case 1
                    retFreq = TxLowIntersectBW()
                Case _noTotalLinks
                    retFreq = TxHighIntersectBW()
                Case Else
                    retFreq = TxLowIntersectBW() + _stepTx * (_linkNumber - 1)
            End Select
        ElseIf _rfmNo = 1 Or _omt Then
            Select Case _linkNumber
                Case 1
                    retFreq = TxLowIntersectBW()
                Case _noTotalLinks
                    retFreq = TxHighIntersectBW()
                Case Else
                    retFreq = TxLowIntersectBW() + _stepTx * (_linkNumber - 1)
            End Select
        Else
            Select Case _linkNumber
                Case 1
                    retFreq = TxHighIntersectBW()
                Case _noTotalLinks
                    retFreq = TxLowIntersectBW()
                Case Else
                    retFreq = TxHighIntersectBW() - _stepTx * (_linkNumber - 1)
            End Select
        End If

        Return (retFreq / 1000.0).ToString("F1")
    End Function

    Public Function GetRxFreq() As String
        If _freqsFromFile Then
            Return _rxFreq.ToString("F1")
        End If
        Dim retFreq As Integer
        If _trr And _oduNo = 1 Then
            Select Case _linkNumber
                Case 1
                    retFreq = RxLowIntersectBW()
                Case _noTotalLinks
                    retFreq = RxHighIntersectBW()
                Case Else
                    retFreq = RxLowIntersectBW() + _stepRx * (_linkNumber - 1)
            End Select
        ElseIf _trr And _oduNo = 2 Then
            Select Case _linkNumber
                Case 1
                    retFreq = RxHighIntersectBW()
                Case _noTotalLinks
                    retFreq = RxLowIntersectBW()
                Case Else
                    retFreq = RxHighIntersectBW() - _stepRx * (_linkNumber - 1)
            End Select
        ElseIf _rfmNo = 1 Or _omt Then
            Select Case _linkNumber
                Case 1
                    retFreq = RxLowIntersectBW()
                Case _noTotalLinks
                    retFreq = RxHighIntersectBW()
                Case Else
                    retFreq = RxLowIntersectBW() + _stepRx * (_linkNumber - 1)
            End Select
        Else
            Select Case _linkNumber
                Case 1
                    retFreq = RxHighIntersectBW()
                Case _noTotalLinks
                    retFreq = RxLowIntersectBW()
                Case Else
                    retFreq = RxHighIntersectBW() - _stepRx * (_linkNumber - 1)
            End Select
        End If

        Return (retFreq / 1000.0).ToString("F1")
    End Function

    Public Property TxFreq As Integer
        Get
            Return _txFreq
        End Get
        Set(value As Integer)
            _txFreq = value
        End Set
    End Property

    Public Property RxFreq As Integer
        Get
            Return _rxFreq
        End Get
        Set(value As Integer)
            _rxFreq = value
        End Set
    End Property

    Public Property Omt As Boolean
        Get
            Return _omt
        End Get
        Set(value As Boolean)
            _omt = value
        End Set
    End Property

    Public Property Trr As Boolean
        Get
            Return _trr
        End Get
        Set(value As Boolean)
            _trr = value
        End Set
    End Property

    Public Property Bw As Integer
        Get
            Return _bw
        End Get
        Set(value As Integer)
            _bw = value
        End Set
    End Property

    Public Sub LimitRangeForXT()
        Dim range = (_txHigh - _txLow) / 2
        If _oduNo = 1 Then
            _txLow += range
            _rxHigh -= range
        Else
            _txHigh -= range
            _rxLow += range
        End If

    End Sub
End Class