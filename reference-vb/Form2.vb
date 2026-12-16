Imports System.ComponentModel

Public Class Form2

    Public pattern As String = pattern

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AxDBCommManager1.Connect() '通信開始

        If AxDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9006") = 1 Then 'MESが無効か確認

            LabelForm2Ms.Text = "Please QR reading!!"

        Else

            LabelForm2Ms.Text = "MES Enable Alarm"
            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9024", 1)

        End If
        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9024", 0)
    End Sub

    Private burcode_readerbuff As String
    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress

        If AxDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9006") = 1 Then　'MESが無効か確認


            If (Form1.ActiveForm Is Nothing) Then

                Threading.Thread.Sleep(5000)

            Else
                Timer1.Enabled = False

                Dim buff As String = e.KeyChar

                'Dim buffread As String

                If buff = vbCr Then

                    Dim buffs() As String = burcode_readerbuff.Split(New Char() {","c}, StringSplitOptions.None) '文字列カンマで区切る
                    Dim buffscount As Integer = buffs.Length '配列要素数取得

                    If buffscount = 42 Then

                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9003", 1) '読み取り開始ﾌﾗｸﾞON

                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "10", 11, buffs(0)) 'series
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "30", 11, buffs(1)) 'CaseSize
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "50", 11, buffs(2)) 'Volt
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "130", 11, buffs(3)) 'Lot No
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "70", 11, buffs(4)) 'Product Name
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "100", 11, buffs(5)) 'Pellet Name

                        If buffs(6) = "" Then

                        Else
                            'PLC側単精動浮動小数型に合わせるための演算
                            Dim CV1 As DATABUILDERAXLibLB.DBValueConverterEx
                            Dim Volt1 As Single
                            Dim Volt1L, Volt1H As Long
                            Volt1 = CSng(buffs(6))

                            CV1 = New DATABUILDERAXLibLB.DBValueConverterEx
                            CV1.FloatToWValue(buffs(6), Volt1L, Volt1H)

                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "160", Volt1L) '1st Anodize L
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "161", Volt1H) '1st Anodize H

                        End If

                        If buffs(7) = "" Then

                        Else

                            Dim CS1 As DATABUILDERAXLibLB.DBValueConverterEx
                            Dim Speed1 As Single
                            Dim Speed1L, Speed1H As Long

                            Speed1 = CSng(buffs(7))

                            CS1 = New DATABUILDERAXLibLB.DBValueConverterEx
                            CS1.FloatToWValue(buffs(7), Speed1L, Speed1H)

                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "162", Speed1L)   'V/Speed L
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "163", Speed1H)   'V/Speed H

                        End If

                        If buffs(9) = "" Then

                        Else

                            Dim CV2 As DATABUILDERAXLibLB.DBValueConverterEx
                            Dim Volt2 As Single
                            Dim Volt2L, Volt2H As Long
                            Volt2 = CSng(buffs(9))

                            CV2 = New DATABUILDERAXLibLB.DBValueConverterEx
                            CV2.FloatToWValue(buffs(9), Volt2L, Volt2H)

                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "170", Volt2L) '2nd Anodize L
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "171", Volt2H) '2nd Anodize H

                        End If

                        If buffs(10) = "" Then

                        Else
                            Dim CS2 As DATABUILDERAXLibLB.DBValueConverterEx
                            Dim Speed2 As Single
                            Dim Speed2L, Speed2H As Long

                            Speed2 = CSng(buffs(10))

                            CS2 = New DATABUILDERAXLibLB.DBValueConverterEx
                            CS2.FloatToWValue(buffs(10), Speed2L, Speed2H)

                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "172", Speed2L)   'V/Speed L
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "173", Speed2H)   'V/Speed H

                        End If

                        'ReAno1
                        Dim RAC As DATABUILDERAXLibLB.DBValueConverterEx
                        Dim RA1, RA2, RA3, RA4, RA5, RA6, RA7, RA8, RA9, RA10, RA11, RA12, RA13, RA14, RA15 As Single
                        Dim RA1L, RA1H, RA2L, RA2H, RA3L, RA3H, RA4L, RA4H, RA5L, RA5H, RA6L, RA6H, RA7L, RA7H, RA8L, RA8H As Long
                        Dim RA9H, RA9L, RA10H, RA10L, RA11H, RA11L, RA12H, RA12L, RA13H, RA13L, RA14H, RA14L, RA15H, RA15L As Long

                        RA1 = CSng(buffs(12))
                        RAC = New DATABUILDERAXLibLB.DBValueConverterEx
                        RAC.FloatToWValue(buffs(12), RA1L, RA1H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "200", RA1L) 'ReAno1(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "201", RA1H) 'ReAno1(V)

                        'ReAno2
                        RA2 = CSng(buffs(13))
                        RAC.FloatToWValue(buffs(13), RA2L, RA2H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "202", RA2L) 'ReAno2(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "203", RA2H) 'ReAno2(V)

                        'ReAno3
                        RA3 = CSng(buffs(14))
                        RAC.FloatToWValue(buffs(14), RA3L, RA3H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "204", RA3L) 'ReAno3(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "205", RA3H) 'ReAno3(V)

                        'ReAno4
                        RA4 = CSng(buffs(15))
                        RAC.FloatToWValue(buffs(15), RA4L, RA4H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "206", RA4L) 'ReAno4(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "207", RA4H) 'ReAno4(V)

                        'ReAno5
                        RA5 = CSng(buffs(16))
                        RAC.FloatToWValue(buffs(16), RA5L, RA5H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "208", RA5L) 'ReAno5(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "209", RA5H) 'ReAno5(V)

                        'ReAno6
                        RA6 = CSng(buffs(17))
                        RAC.FloatToWValue(buffs(17), RA6L, RA6H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "210", RA6L) 'ReAno6(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "211", RA6H) 'ReAno6(V)

                        'ReAno7
                        RA7 = CSng(buffs(18))
                        RAC.FloatToWValue(buffs(18), RA7L, RA7H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "212", RA7L) 'ReAno7(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "213", RA7H) 'ReAno7(V)

                        'ReAno8
                        RA8 = CSng(buffs(19))
                        RAC.FloatToWValue(buffs(19), RA8L, RA8H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "214", RA8L) 'ReAno8(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "215", RA8H) 'ReAno8(V)

                        'ReAno9
                        RA9 = CSng(buffs(20))
                        RAC.FloatToWValue(buffs(20), RA9L, RA9H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "216", RA9L) 'ReAno9(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "217", RA9H) 'ReAno9(V)

                        'ReAno10
                        RA10 = CSng(buffs(21))
                        RAC.FloatToWValue(buffs(21), RA10L, RA10H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "218", RA10L) 'ReAno10(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "219", RA10H) 'ReAno10(V)

                        'ReAno11
                        RA11 = CSng(buffs(22))
                        RAC.FloatToWValue(buffs(22), RA11L, RA11H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "220", RA11L) 'ReAno11(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "221", RA11H) 'ReAno11(V)

                        'ReAno12
                        RA12 = CSng(buffs(23))
                        RAC.FloatToWValue(buffs(23), RA12L, RA12H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "222", RA12L) 'ReAno12(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "223", RA12H) 'ReAno12(V)

                        'ReAno13
                        RA13 = CSng(buffs(24))
                        RAC.FloatToWValue(buffs(24), RA13L, RA13H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "224", RA13L) 'ReAno13(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "225", RA13H) 'ReAno13(V)

                        'ReAno14
                        RA14 = CSng(buffs(25))
                        RAC.FloatToWValue(buffs(25), RA14L, RA14H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "226", RA14L) 'ReAno14(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "227", RA14H) 'ReAno14(V)

                        'ReAno15
                        RA15 = CSng(buffs(26))
                        RAC.FloatToWValue(buffs(26), RA15L, RA15H)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "228", RA15L) 'ReAno15(V)
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "229", RA15H) 'ReAno15(V)

                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9003", 0) '読み取り開始ﾌﾗｸﾞOFF



                    Else

                        'ｷｰﾎﾞｰﾄﾞ入力がされたとき規定数要素がなかった場合設定値ｸﾘｱする
                        Dim strcount As String
                        Dim i As Integer

                        For i = 1 To 200 'E0-E200までｸﾘｱ

                            strcount = CStr(i)
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, strcount, 0) 'Eの対象ﾃﾞﾊﾞｲｽをｸﾘｱ

                        Next

                    End If
                    Me.Close()
                Else

                    burcode_readerbuff &= buff

                End If

                Timer1.Enabled = True

            End If
        Else
            'MES有効のときQR読み取りﾃﾞｰﾀはPLCに送らない
        End If



    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Timer1.Enabled = False

        burcode_readerbuff = ""

    End Sub

End Class
