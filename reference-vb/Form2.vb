
' นำเข้าชนิดข้อมูลจาก System.ComponentModel; ไฟล์นี้ยังไม่ได้เรียกใช้โดยตรง
Imports System.ComponentModel

' ฟอร์มรับข้อมูล QR/บาร์โค้ดจากสแกนเนอร์ที่ส่งอักขระเหมือนแป้นพิมพ์
Public Class Form2

    ' ประกาศตัวแปร pattern โดยกำหนดค่าจากตัวเองตามโค้ดเดิม; ไม่ได้ใช้ในขั้นตอนรับสแกนด้านล่าง
    Public pattern As String = pattern

    ' ทำงานเมื่อเปิดฟอร์ม: เชื่อมต่อ PLC และตรวจสถานะที่อนุญาตให้รับ QR
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' เริ่มการเชื่อมต่อกับ PLC ผ่าน AxDBCommManager1
        AxDBCommManager1.Connect() '通信開始

        ' อ่านบิต M9006; ค่า 1 หมายถึง MES ถูกปิดและอนุญาตให้รับ QR ตามเงื่อนไขนี้
        If AxDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9006") = 1 Then 'MESが無効か確認

            ' แสดงข้อความให้ผู้ใช้งานสแกน QR
            LabelForm2Ms.Text = "Please QR reading!!"

        ' กรณี M9006 ไม่เท่ากับ 1: แสดงข้อความเตือน MES
        Else

            ' แสดงข้อความเตือนเมื่อเงื่อนไข M9006 ไม่อนุญาตให้รับ QR
            LabelForm2Ms.Text = "MES Enable Alarm"
            ' ตั้งบิตแจ้งเตือน M9024 เป็น 1
            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9024", 1)

        ' จบเงื่อนไข If ของบล็อกนี้
        End If
        ' รีเซ็ต M9024 เป็น 0 หลังตรวจสถานะ; บรรทัดนี้ทำงานทั้งสองกรณี
        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9024", 0)
    ' จบเมธอดจัดการเหตุการณ์นี้
    End Sub

    ' บัฟเฟอร์สะสมอักขระที่สแกนเข้ามาจนกว่าจะได้รับ Enter/CR
    Private burcode_readerbuff As String
    ' รับอักขระจากเหตุการณ์ KeyPress ของฟอร์มทีละตัว; ชื่อเมธอดเป็น Form1_KeyPress แต่ อยู่ใน Form2
    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress

        ' ตรวจ M9006 ทุกครั้งที่รับอักขระ; ประมวลผลต่อเฉพาะเมื่อมีค่า 1
        If AxDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9006") = 1 Then　'MESが無効か確認


            ' ตรวจว่ามีฟอร์มที่กำลังใช้งานอยู่หรือไม่
            If (Form1.ActiveForm Is Nothing) Then

                ' เมื่อไม่มีฟอร์มที่กำลังใช้งาน ให้หยุดเธรดนี้ 5 วินาที; รอบนี้ไม่สะสมอักขระ
                Threading.Thread.Sleep(5000)

            ' กรณีมีฟอร์มที่กำลังใช้งาน: รับและประมวลผลอักขระ
            Else
                ' หยุดตัวจับเวลาก่อนประมวลผลอักขระ เพื่อไม่ให้บัฟเฟอร์ถูกล้างระหว่างขั้นตอนนี้
                Timer1.Enabled = False

                ' นำอักขระล่าสุดจาก e.KeyChar มาเก็บเป็นข้อความ
                Dim buff As String = e.KeyChar

                'Dim buffread As String

                ' Enter/CR เป็นสัญญาณจบสแกนและเริ่มตรวจข้อมูล; ไม่ใช่การประมวลผลทันทีทุกครั้งที่เจอจุลภาค
                If buff = vbCr Then

                    ' แบ่งข้อมูลด้วยจุลภาคทุกตัว โดยเก็บช่องว่างระหว่างจุลภาคและท้ายข้อความไว้; ไม่รองรับจุลภาคในเครื่องหมายคำพูด
                    Dim buffs() As String = burcode_readerbuff.Split(New Char() {","c}, StringSplitOptions.None) '文字列カンマで区切る
                    ' นับจำนวนช่องข้อมูลหลังแบ่งข้อความ; ช่องว่างก็นับเป็นหนึ่งช่อง
                    Dim buffscount As Integer = buffs.Length '配列要素数取得

                    ' รับ 42 หรือ 43 ช่องข้อมูล (จุลภาค 41 หรือ 42 ตัว); ช่องเพิ่มเติมท้ายข้อมูลไม่เปลี่ยนตำแหน่งเขียน PLC เดิม
                    If buffscount = 42 OrElse buffscount = 43 Then

                        ' ตรวจช่องที่ 28 ก่อนเขียน PLC: ข้อความ ASCII ที่พิมพ์ได้ ไม่เกิน 21 ตัวอักษร
                        If Not IsValidField28Text(buffs(27)) Then
                            LabelForm2Ms.Text = "Field 28 must contain at most 21 printable ASCII characters."
                            burcode_readerbuff = ""
                            Timer1.Enabled = True
                            Return
                        End If

                        ' ตั้ง M9003 เป็น 1 เพื่อแจ้งเริ่มส่งข้อมูลสแกนไปยัง PLC
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9003", 1) '読み取り開始ﾌﾗｸﾞON

                        ' ส่งช่องที่ 1 buffs(0): Series ไปยัง E10 โดยระบุความยาว 11 ตามคำสั่ง WriteText
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "10", 11, buffs(0)) 'series
                        ' ส่งช่องที่ 2 buffs(1): Case Size ไปยัง E30 โดยระบุความยาว 11
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "30", 11, buffs(1)) 'CaseSize
                        ' ส่งช่องที่ 3 buffs(2): รหัสแรงดัน ไปยัง E50 โดยระบุความยาว 11
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "50", 11, buffs(2)) 'Volt
                        ' ส่งช่องที่ 4 buffs(3): Lot No. ไปยัง E130 โดยระบุความยาว 11
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "130", 11, buffs(3)) 'Lot No
                        ' ส่งช่องที่ 5 buffs(4): Product Name ไปยัง E70 โดยระบุความยาว 11
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "70", 11, buffs(4)) 'Product Name
                        ' ส่งช่องที่ 6 buffs(5): Pellet Name ไปยัง E100 โดยระบุความยาว 11
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "100", 11, buffs(5)) 'Pellet Name

                        ' ถ้าช่องที่ 7 buffs(6) ว่าง จะข้ามการเขียนค่าแรงดัน Anodize ครั้งที่ 1 และคงค่าเดิมใน PLC
                        If buffs(6) = "" Then

                        ' กรณีช่องข้อมูลไม่ว่าง: แปลงตัวเลขและเขียนค่าไป PLC
                        Else
                            'PLC側単精動浮動小数型に合わせるための演算
                            ' ประกาศตัวแปลงเลขทศนิยม Single เป็นคำข้อมูลต่ำ/สูงของ PLC สำหรับแรงดันครั้งที่ 1
                            Dim CV1 As DATABUILDERAXLibLB.DBValueConverterEx
                            ' ประกาศตัวแปรแรงดันครั้งที่ 1 ชนิด Single
                            Dim Volt1 As Single
                            ' ประกาศตัวแปรรับคำข้อมูลต่ำ (L) และสูง (H) ของแรงดันครั้งที่ 1
                            Dim Volt1L, Volt1H As Long
                            ' แปลงช่องที่ 7 เป็น Single; ถ้าข้อมูลแปลงไม่ได้ CSng จะเกิดข้อผิดพลาดโดยไม่มี TryParse ในไฟล์นี้
                            Volt1 = CSng(buffs(6))

                            ' สร้างตัวแปลงข้อมูลของ PLC สำหรับแรงดันครั้งที่ 1
                            CV1 = New DATABUILDERAXLibLB.DBValueConverterEx
                            ' แยกค่า Single ของช่องที่ 7 เป็นคำข้อมูลต่ำและสูง
                            CV1.FloatToWValue(buffs(6), Volt1L, Volt1H)

                            ' เขียนคำข้อมูลต่ำของแรงดัน Anodize ครั้งที่ 1 ไปยัง E160
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "160", Volt1L) '1st Anodize L
                            ' เขียนคำข้อมูลสูงของแรงดัน Anodize ครั้งที่ 1 ไปยัง E161
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "161", Volt1H) '1st Anodize H

                        ' จบเงื่อนไข If ของบล็อกนี้
                        End If

                        ' ถ้าช่องที่ 8 buffs(7) ว่าง จะข้ามการเขียนอัตราการเพิ่มแรงดันครั้งที่ 1 และคงค่าเดิมใน PLC
                        If buffs(7) = "" Then

                        ' กรณีช่องข้อมูลไม่ว่าง: แปลงตัวเลขและเขียนค่าไป PLC
                        Else

                            ' ประกาศตัวแปลงข้อมูลสำหรับอัตราการเพิ่มแรงดันครั้งที่ 1
                            Dim CS1 As DATABUILDERAXLibLB.DBValueConverterEx
                            ' ประกาศตัวแปรอัตราการเพิ่มแรงดันครั้งที่ 1 ชนิด Single
                            Dim Speed1 As Single
                            ' ประกาศตัวแปรรับคำข้อมูลต่ำและสูงของอัตราการเพิ่มแรงดันครั้งที่ 1
                            Dim Speed1L, Speed1H As Long

                            ' แปลงช่องที่ 8 เป็น Single; ค่าที่แปลงไม่ได้จะเกิดข้อผิดพลาด
                            Speed1 = CSng(buffs(7))

                            ' สร้างตัวแปลงข้อมูลของ PLC สำหรับอัตราการเพิ่มแรงดันครั้งที่ 1
                            CS1 = New DATABUILDERAXLibLB.DBValueConverterEx
                            ' แยกค่า Single ของช่องที่ 8 เป็นคำข้อมูลต่ำและสูง
                            CS1.FloatToWValue(buffs(7), Speed1L, Speed1H)

                            ' เขียนคำข้อมูลต่ำของอัตราการเพิ่มแรงดันครั้งที่ 1 ไปยัง E162
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "162", Speed1L)   'V/Speed L
                            ' เขียนคำข้อมูลสูงของอัตราการเพิ่มแรงดันครั้งที่ 1 ไปยัง E163
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "163", Speed1H)   'V/Speed H

                        ' จบเงื่อนไข If ของบล็อกนี้
                        End If

                        ' ถ้าช่องที่ 10 buffs(9) ว่าง จะข้ามการเขียนแรงดัน Anodize ครั้งที่ 2 และคงค่าเดิมใน PLC
                        If buffs(9) = "" Then

                        ' กรณีช่องข้อมูลไม่ว่าง: แปลงตัวเลขและเขียนค่าไป PLC
                        Else

                            ' ประกาศตัวแปลงข้อมูลสำหรับแรงดัน Anodize ครั้งที่ 2
                            Dim CV2 As DATABUILDERAXLibLB.DBValueConverterEx
                            ' ประกาศตัวแปรแรงดันครั้งที่ 2 ชนิด Single
                            Dim Volt2 As Single
                            ' ประกาศตัวแปรรับคำข้อมูลต่ำและสูงของแรงดันครั้งที่ 2
                            Dim Volt2L, Volt2H As Long
                            ' แปลงช่องที่ 10 เป็น Single; ค่าที่แปลงไม่ได้จะเกิดข้อผิดพลาด
                            Volt2 = CSng(buffs(9))

                            ' สร้างตัวแปลงข้อมูลของ PLC สำหรับแรงดันครั้งที่ 2
                            CV2 = New DATABUILDERAXLibLB.DBValueConverterEx
                            ' แยกค่า Single ของช่องที่ 10 เป็นคำข้อมูลต่ำและสูง
                            CV2.FloatToWValue(buffs(9), Volt2L, Volt2H)

                            ' เขียนคำข้อมูลต่ำของแรงดัน Anodize ครั้งที่ 2 ไปยัง E170
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "170", Volt2L) '2nd Anodize L
                            ' เขียนคำข้อมูลสูงของแรงดัน Anodize ครั้งที่ 2 ไปยัง E171
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "171", Volt2H) '2nd Anodize H

                        ' จบเงื่อนไข If ของบล็อกนี้
                        End If

                        ' ถ้าช่องที่ 11 buffs(10) ว่าง จะข้ามการเขียนอัตราการเพิ่มแรงดันครั้งที่ 2 และคงค่าเดิมใน PLC
                        If buffs(10) = "" Then

                        ' กรณีช่องข้อมูลไม่ว่าง: แปลงตัวเลขและเขียนค่าไป PLC
                        Else
                            ' ประกาศตัวแปลงข้อมูลสำหรับอัตราการเพิ่มแรงดันครั้งที่ 2
                            Dim CS2 As DATABUILDERAXLibLB.DBValueConverterEx
                            ' ประกาศตัวแปรอัตราการเพิ่มแรงดันครั้งที่ 2 ชนิด Single
                            Dim Speed2 As Single
                            ' ประกาศตัวแปรรับคำข้อมูลต่ำและสูงของอัตราการเพิ่มแรงดันครั้งที่ 2
                            Dim Speed2L, Speed2H As Long

                            ' แปลงช่องที่ 11 เป็น Single; ค่าที่แปลงไม่ได้จะเกิดข้อผิดพลาด
                            Speed2 = CSng(buffs(10))

                            ' สร้างตัวแปลงข้อมูลของ PLC สำหรับอัตราการเพิ่มแรงดันครั้งที่ 2
                            CS2 = New DATABUILDERAXLibLB.DBValueConverterEx
                            ' แยกค่า Single ของช่องที่ 11 เป็นคำข้อมูลต่ำและสูง
                            CS2.FloatToWValue(buffs(10), Speed2L, Speed2H)

                            ' เขียนคำข้อมูลต่ำของอัตราการเพิ่มแรงดันครั้งที่ 2 ไปยัง E172
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "172", Speed2L)   'V/Speed L
                            ' เขียนคำข้อมูลสูงของอัตราการเพิ่มแรงดันครั้งที่ 2 ไปยัง E173
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "173", Speed2H)   'V/Speed H

                        ' จบเงื่อนไข If ของบล็อกนี้
                        End If

                        'ReAno1
                        ' ประกาศตัวแปลงข้อมูลที่ใช้ร่วมกันสำหรับแรงดัน Re-Anodize ทั้ง 15 ค่า
                        Dim RAC As DATABUILDERAXLibLB.DBValueConverterEx
                        ' ประกาศค่าแรงดัน Re-Anodize 1 ถึง 15 ชนิด Single
                        Dim RA1, RA2, RA3, RA4, RA5, RA6, RA7, RA8, RA9, RA10, RA11, RA12, RA13, RA14, RA15 As Single
                        ' ประกาศตัวแปรรับคำข้อมูลต่ำและสูงของ Re-Anodize 1 ถึง 8
                        Dim RA1L, RA1H, RA2L, RA2H, RA3L, RA3H, RA4L, RA4H, RA5L, RA5H, RA6L, RA6H, RA7L, RA7H, RA8L, RA8H As Long
                        ' ประกาศตัวแปรรับคำข้อมูลต่ำและสูงของ Re-Anodize 9 ถึง 15
                        Dim RA9H, RA9L, RA10H, RA10L, RA11H, RA11L, RA12H, RA12L, RA13H, RA13L, RA14H, RA14L, RA15H, RA15L As Long

                        ' แปลงช่องที่ 13 buffs(12) เป็นแรงดัน Re-Anodize 1; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA1 = CSng(buffs(12))
                        ' สร้างตัวแปลงข้อมูลของ PLC สำหรับ Re-Anodize ทั้ง 15 ค่า
                        RAC = New DATABUILDERAXLibLB.DBValueConverterEx
                        ' แยกค่า Single จาก buffs(12) สำหรับ Re-Anodize 1 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(12), RA1L, RA1H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 1 ไปยัง E200
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "200", RA1L) 'ReAno1(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 1 ไปยัง E201
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "201", RA1H) 'ReAno1(V)

                        'ReAno2
                        ' แปลงช่องที่ 14 buffs(13) เป็นแรงดัน Re-Anodize 2; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA2 = CSng(buffs(13))
                        ' แยกค่า Single จาก buffs(13) สำหรับ Re-Anodize 2 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(13), RA2L, RA2H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 2 ไปยัง E202
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "202", RA2L) 'ReAno2(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 2 ไปยัง E203
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "203", RA2H) 'ReAno2(V)

                        'ReAno3
                        ' แปลงช่องที่ 15 buffs(14) เป็นแรงดัน Re-Anodize 3; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA3 = CSng(buffs(14))
                        ' แยกค่า Single จาก buffs(14) สำหรับ Re-Anodize 3 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(14), RA3L, RA3H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 3 ไปยัง E204
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "204", RA3L) 'ReAno3(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 3 ไปยัง E205
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "205", RA3H) 'ReAno3(V)

                        'ReAno4
                        ' แปลงช่องที่ 16 buffs(15) เป็นแรงดัน Re-Anodize 4; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA4 = CSng(buffs(15))
                        ' แยกค่า Single จาก buffs(15) สำหรับ Re-Anodize 4 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(15), RA4L, RA4H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 4 ไปยัง E206
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "206", RA4L) 'ReAno4(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 4 ไปยัง E207
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "207", RA4H) 'ReAno4(V)

                        'ReAno5
                        ' แปลงช่องที่ 17 buffs(16) เป็นแรงดัน Re-Anodize 5; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA5 = CSng(buffs(16))
                        ' แยกค่า Single จาก buffs(16) สำหรับ Re-Anodize 5 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(16), RA5L, RA5H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 5 ไปยัง E208
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "208", RA5L) 'ReAno5(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 5 ไปยัง E209
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "209", RA5H) 'ReAno5(V)

                        'ReAno6
                        ' แปลงช่องที่ 18 buffs(17) เป็นแรงดัน Re-Anodize 6; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA6 = CSng(buffs(17))
                        ' แยกค่า Single จาก buffs(17) สำหรับ Re-Anodize 6 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(17), RA6L, RA6H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 6 ไปยัง E210
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "210", RA6L) 'ReAno6(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 6 ไปยัง E211
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "211", RA6H) 'ReAno6(V)

                        'ReAno7
                        ' แปลงช่องที่ 19 buffs(18) เป็นแรงดัน Re-Anodize 7; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA7 = CSng(buffs(18))
                        ' แยกค่า Single จาก buffs(18) สำหรับ Re-Anodize 7 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(18), RA7L, RA7H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 7 ไปยัง E212
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "212", RA7L) 'ReAno7(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 7 ไปยัง E213
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "213", RA7H) 'ReAno7(V)

                        'ReAno8
                        ' แปลงช่องที่ 20 buffs(19) เป็นแรงดัน Re-Anodize 8; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA8 = CSng(buffs(19))
                        ' แยกค่า Single จาก buffs(19) สำหรับ Re-Anodize 8 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(19), RA8L, RA8H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 8 ไปยัง E214
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "214", RA8L) 'ReAno8(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 8 ไปยัง E215
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "215", RA8H) 'ReAno8(V)

                        'ReAno9
                        ' แปลงช่องที่ 21 buffs(20) เป็นแรงดัน Re-Anodize 9; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA9 = CSng(buffs(20))
                        ' แยกค่า Single จาก buffs(20) สำหรับ Re-Anodize 9 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(20), RA9L, RA9H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 9 ไปยัง E216
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "216", RA9L) 'ReAno9(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 9 ไปยัง E217
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "217", RA9H) 'ReAno9(V)

                        'ReAno10
                        ' แปลงช่องที่ 22 buffs(21) เป็นแรงดัน Re-Anodize 10; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA10 = CSng(buffs(21))
                        ' แยกค่า Single จาก buffs(21) สำหรับ Re-Anodize 10 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(21), RA10L, RA10H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 10 ไปยัง E218
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "218", RA10L) 'ReAno10(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 10 ไปยัง E219
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "219", RA10H) 'ReAno10(V)

                        'ReAno11
                        ' แปลงช่องที่ 23 buffs(22) เป็นแรงดัน Re-Anodize 11; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA11 = CSng(buffs(22))
                        ' แยกค่า Single จาก buffs(22) สำหรับ Re-Anodize 11 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(22), RA11L, RA11H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 11 ไปยัง E220
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "220", RA11L) 'ReAno11(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 11 ไปยัง E221
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "221", RA11H) 'ReAno11(V)

                        'ReAno12
                        ' แปลงช่องที่ 24 buffs(23) เป็นแรงดัน Re-Anodize 12; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA12 = CSng(buffs(23))
                        ' แยกค่า Single จาก buffs(23) สำหรับ Re-Anodize 12 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(23), RA12L, RA12H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 12 ไปยัง E222
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "222", RA12L) 'ReAno12(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 12 ไปยัง E223
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "223", RA12H) 'ReAno12(V)

                        'ReAno13
                        ' แปลงช่องที่ 25 buffs(24) เป็นแรงดัน Re-Anodize 13; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA13 = CSng(buffs(24))
                        ' แยกค่า Single จาก buffs(24) สำหรับ Re-Anodize 13 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(24), RA13L, RA13H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 13 ไปยัง E224
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "224", RA13L) 'ReAno13(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 13 ไปยัง E225
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "225", RA13H) 'ReAno13(V)

                        'ReAno14
                        ' แปลงช่องที่ 26 buffs(25) เป็นแรงดัน Re-Anodize 14; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA14 = CSng(buffs(25))
                        ' แยกค่า Single จาก buffs(25) สำหรับ Re-Anodize 14 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(25), RA14L, RA14H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 14 ไปยัง E226
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "226", RA14L) 'ReAno14(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 14 ไปยัง E227
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "227", RA14H) 'ReAno14(V)

                        'ReAno15
                        ' แปลงช่องที่ 27 buffs(26) เป็นแรงดัน Re-Anodize 15; ไม่มีเงื่อนไขข้ามช่องว่างหรือ TryParse
                        RA15 = CSng(buffs(26))
                        ' แยกค่า Single จาก buffs(26) สำหรับ Re-Anodize 15 เป็นคำข้อมูลต่ำและสูง
                        RAC.FloatToWValue(buffs(26), RA15L, RA15H)
                        ' เขียนคำข้อมูลต่ำของแรงดัน Re-Anodize 15 ไปยัง E228
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "228", RA15L) 'ReAno15(V)
                        ' เขียนคำข้อมูลสูงของแรงดัน Re-Anodize 15 ไปยัง E229
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "229", RA15H) 'ReAno15(V)

                        ' ส่งข้อความช่องที่ 28 ไป E230-E240 ด้วยความยาว 11 คำ; ข้อความว่างล้างข้อมูลเดิม
                        AxDBCommManager1.WriteText(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, "230", 11, buffs(27))

                        ' ตั้ง M9003 กลับเป็น 0 หลังเขียนข้อมูลครบตามขั้นตอน
                        AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_M, "9003", 0) '読み取り開始ﾌﾗｸﾞOFF



                    ' กรณีจำนวนช่องน้อยกว่า 42 หรือมากกว่า 43: ไม่รับข้อมูลและล้าง E1-E200
                    Else

                        'ｷｰﾎﾞｰﾄﾞ入力がされたとき規定数要素がなかった場合設定値ｸﾘｱする
                        ' ประกาศข้อความสำหรับหมายเลขตำแหน่ง E ที่จะล้าง
                        Dim strcount As String
                        ' ประกาศตัวนับตำแหน่งที่จะล้าง
                        Dim i As Integer

                        ' เมื่อจำนวนช่องไม่ใช่ 42 หรือ 43 ให้วนล้าง E1 ถึง E200 เท่านั้น; ไม่รวม E0 และ E201 ถึง E229
                        For i = 1 To 200 'E0-E200までｸﾘｱ

                            ' แปลงหมายเลขตำแหน่งปัจจุบันเป็นข้อความสำหรับส่งให้ WriteDevice
                            strcount = CStr(i)
                            ' เขียนค่า 0 ลงตำแหน่ง E ปัจจุบัน เพื่อล้างค่าตั้ง
                            AxDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKV7KXYM_E, strcount, 0) 'Eの対象ﾃﾞﾊﾞｲｽをｸﾘｱ

                        ' ไปตำแหน่ง E ถัดไปจนล้างครบ E1-E200
                        Next

                    ' จบเงื่อนไข If ของบล็อกนี้
                    End If
                    ' ปิดหน้าต่างรับ QR หลังได้รับ Enter ทั้งกรณีจำนวนช่องถูกต้องและกรณีล้างค่าแล้ว
                    Me.Close()
                ' กรณีอักขระยังไม่ใช่ Enter/CR: สะสมข้อมูลต่อ
                Else

                    ' หากยังไม่ใช่ Enter ให้ต่ออักขระล่าสุดท้ายบัฟเฟอร์ รวมทั้งจุลภาค
                    burcode_readerbuff &= buff

                ' จบเงื่อนไข If ของบล็อกนี้
                End If

                ' เปิดตัวจับเวลาอีกครั้งหลังประมวลผลอักขระ; Interval ตั้งไว้ 1000 มิลลิวินาทีใน Form2.Designer.vb
                Timer1.Enabled = True

            ' จบเงื่อนไข If ของบล็อกนี้
            End If
        ' กรณี M9006 ไม่เท่ากับ 1: ไม่สะสมอักขระและไม่ส่งข้อมูล QR ไป PLC
        Else
            'MES有効のときQR読み取りﾃﾞｰﾀはPLCに送らない
        ' จบเงื่อนไข If ของบล็อกนี้
        End If



    ' จบเมธอดจัดการเหตุการณ์นี้
    End Sub

    ' ทำงานเมื่อไม่มีอักขระใหม่จนตัวจับเวลาครบช่วง 1 วินาที
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        ' หยุดตัวจับเวลาเพื่อไม่ให้ล้างบัฟเฟอร์ซ้ำต่อเนื่อง
        Timer1.Enabled = False

        ' ล้างข้อความที่สแกนค้างไว้ เพื่อเริ่มสะสมสแกนชุดใหม่
        burcode_readerbuff = ""

    ' จบเมธอดจัดการเหตุการณ์นี้
    End Sub

    ' ตรวจข้อความช่องที่ 28 ให้ใช้รูปแบบเดียวกันทั้งไดรเวอร์เดิมและไดรเวอร์แบบไม่ใช้ไลบรารี
    Private Shared Function IsValidField28Text(value As String) As Boolean
        If value Is Nothing OrElse value.Length > 21 Then Return False
        For Each character As Char In value
            If AscW(character) < 32 OrElse AscW(character) > 126 Then Return False
        Next
        Return True
    End Function

' จบคลาส Form2
End Class
