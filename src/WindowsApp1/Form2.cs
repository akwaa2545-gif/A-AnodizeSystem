using System;
using Anodize.Startup;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AxDATABUILDERAXLibLB;
using DATABUILDERAXLibLB;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApp1;

[DesignerGenerated]
public class Form2 : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	public string pattern;

	private string burcode_readerbuff;

	[field: AccessedThroughProperty("LabelForm2Ms")]
	internal virtual Label LabelForm2Ms
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("AxDBTriggerManager1")]
	internal virtual AxDBTriggerManager AxDBTriggerManager1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("AxDBDeviceManager1")]
	internal virtual AxDBDeviceManager AxDBDeviceManager1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("AxDBCommManager1")]
	internal virtual AxDBCommManager AxDBCommManager1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Timer1_Tick;
			Timer timer = _Timer1;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Timer1 = value;
			timer = _Timer1;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	public Form2()
	{
		base.Load += Form2_Load;
		base.KeyPress += Form1_KeyPress;
		pattern = pattern;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsApp1.Form2));
		this.LabelForm2Ms = new System.Windows.Forms.Label();
		this.AxDBTriggerManager1 = new AxDATABUILDERAXLibLB.AxDBTriggerManager();
		this.AxDBDeviceManager1 = new AxDATABUILDERAXLibLB.AxDBDeviceManager();
		this.AxDBCommManager1 = new AxDATABUILDERAXLibLB.AxDBCommManager();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		((System.ComponentModel.ISupportInitialize)this.AxDBTriggerManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBDeviceManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBCommManager1).BeginInit();
		base.SuspendLayout();
		this.LabelForm2Ms.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.LabelForm2Ms.AutoSize = true;
		this.LabelForm2Ms.Font = new System.Drawing.Font("MS UI Gothic", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.LabelForm2Ms.Location = new System.Drawing.Point(221, 192);
		this.LabelForm2Ms.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.LabelForm2Ms.Name = "LabelForm2Ms";
		this.LabelForm2Ms.Size = new System.Drawing.Size(290, 34);
		this.LabelForm2Ms.TabIndex = 9;
		this.LabelForm2Ms.Text = "Please QR reading!!";
		this.AxDBTriggerManager1.Enabled = true;
		this.AxDBTriggerManager1.Location = new System.Drawing.Point(554, 332);
		this.AxDBTriggerManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBTriggerManager1.Name = "AxDBTriggerManager1";
		this.AxDBTriggerManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBTriggerManager1.OcxState");
		this.AxDBTriggerManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBTriggerManager1.TabIndex = 18;
		this.AxDBDeviceManager1.Enabled = true;
		this.AxDBDeviceManager1.Location = new System.Drawing.Point(527, 332);
		this.AxDBDeviceManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBDeviceManager1.Name = "AxDBDeviceManager1";
		this.AxDBDeviceManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBDeviceManager1.OcxState");
		this.AxDBDeviceManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBDeviceManager1.TabIndex = 17;
		this.AxDBCommManager1.Enabled = true;
		this.AxDBCommManager1.Location = new System.Drawing.Point(498, 332);
		this.AxDBCommManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBCommManager1.Name = "AxDBCommManager1";
		this.AxDBCommManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBCommManager1.OcxState");
		this.AxDBCommManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBCommManager1.TabIndex = 16;
		this.Timer1.Interval = 1000;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(773, 445);
		base.Controls.Add(this.AxDBTriggerManager1);
		base.Controls.Add(this.AxDBDeviceManager1);
		base.Controls.Add(this.AxDBCommManager1);
		base.Controls.Add(this.LabelForm2Ms);
		base.KeyPreview = true;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "Form2";
		this.Text = "Form2";
		((System.ComponentModel.ISupportInitialize)this.AxDBTriggerManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBDeviceManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBCommManager1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Form2_Load(object sender, EventArgs e)
	{
		QrMonitor.AttachScanner(this);
		AxDBCommManager1.Connect();
		if (AxDBCommManager1.ReadDevice(DBPlcDevice.DKV8K_MR, "9006") == 1)
		{
			LabelForm2Ms.Text = "Please QR reading!!";
		}
		else
		{
			LabelForm2Ms.Text = "MES Enable Alarm";
			AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, "9024", 1);
		}
		AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, "9024", 0);
	}

	private void Form1_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			ProcessScannerKey(e);
		}
		catch (Exception error)
		{
			QrScanner.Failed(this, AxDBCommManager1, burcode_readerbuff, error);
			throw;
		}
	}

	private void ProcessScannerKey(KeyPressEventArgs e)
	{
#if KEEP_TIME
		if (QrScanner.Gate(AxDBCommManager1, DBPlcDevice.DKV8K_MR, "9006", this, e, ref burcode_readerbuff) != 1)
#else
		if (QrScanner.Gate(AxDBCommManager1, DBPlcDevice.DKV8K_MR, "9006", this, e, burcode_readerbuff) != 1)
#endif
		{
			return;
		}
		Timer1.Enabled = false;
		string text = Conversions.ToString(e.KeyChar);
		checked
		{
			if (Operators.CompareString(text, "\r", TextCompare: false) == 0)
			{
				string[] array = burcode_readerbuff.Split(new char[1] { ',' }, StringSplitOptions.None);
				// รับ 42 หรือ 43 ช่อง; ช่องที่ 43 เป็นข้อมูลเพิ่มเติมท้ายสแกนและไม่ส่งไป PLC
				if (array.Length == 42 || array.Length == 43)
				{
#if KEEP_TIME
					// ตรวจช่อง Keep Time ก่อนเริ่มส่งข้อมูล เพื่อไม่ให้ส่งสูตรงานเพียงบางส่วน
					if (!QrScanner.ValidateKeepTime(array[27]))
#else
					if (!ScannerField28Text.IsValid(array[27]))
#endif
					{
						QrScanner.RejectText(this, AxDBCommManager1);
#if KEEP_TIME
						LabelForm2Ms.Text = "Field 28 Keep Time requires a non-negative number, e.g. 10.00.";
#else
						LabelForm2Ms.Text = "Field 28 must contain at most 21 printable ASCII characters.";
#endif
						burcode_readerbuff = "";
						Timer1.Enabled = true;
						return;
					}
					QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_MR, "9003", 1, this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "10", 11, array[0], this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "30", 11, array[1], this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "50", 11, array[2], this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "130", 11, array[3], this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "70", 11, array[4], this);
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "100", 11, array[5], this);
					if (Operators.CompareString(array[6], "", TextCompare: false) != 0)
					{
						float result;
						if (Versioned.IsNumeric(array[6]))
						{
							result = Conversions.ToSingle(array[6]);
						}
						if (float.TryParse(array[6], out result))
						{
							((IDBValueConverterEx)new DBValueConverterExClass()).FloatToWValue(result, out int plValueL, out int plValueH);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "160", plValueL, this);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "161", plValueH, this);
						}
						else
						{
							ReportNumericWarning("Single.TryParse(buffs(6):" + array[6]);
						}
					}
					if (Operators.CompareString(array[7], "", TextCompare: false) != 0)
					{
						float result2;
						if (Versioned.IsNumeric(array[7]))
						{
							result2 = Conversions.ToSingle(array[7]);
						}
						if (float.TryParse(array[7], out result2))
						{
							((IDBValueConverterEx)new DBValueConverterExClass()).FloatToWValue(result2, out int plValueL2, out int plValueH2);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "162", plValueL2, this);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "163", plValueH2, this);
						}
						else
						{
							ReportNumericWarning("Single.TryParse(buffs(7):" + array[7]);
						}
					}
					if (Operators.CompareString(array[9], "", TextCompare: false) != 0)
					{
						float result3;
						if (Versioned.IsNumeric(array[9]))
						{
							result3 = Conversions.ToSingle(array[9]);
						}
						if (float.TryParse(array[9], out result3))
						{
							((IDBValueConverterEx)new DBValueConverterExClass()).FloatToWValue(result3, out int plValueL3, out int plValueH3);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "170", plValueL3, this);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "171", plValueH3, this);
						}
						else
						{
							ReportNumericWarning("Single.TryParse(buffs(9):" + array[9]);
						}
					}
					if (Operators.CompareString(array[10], "", TextCompare: false) != 0)
					{
						float result4;
						if (Versioned.IsNumeric(array[10]))
						{
							result4 = Conversions.ToSingle(array[10]);
						}
						if (float.TryParse(array[10], out result4))
						{
							((IDBValueConverterEx)new DBValueConverterExClass()).FloatToWValue(result4, out int plValueL4, out int plValueH4);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "172", plValueL4, this);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "173", plValueH4, this);
						}
						else
						{
							ReportNumericWarning("Single.TryParse(buffs(10):" + array[10]);
						}
					}
					DBValueConverterEx dBValueConverterEx = new DBValueConverterExClass();
					int num = 0;
					do
					{
						float result5 = 0f;
						if (Versioned.IsNumeric(array[12 + num]))
						{
							result5 = Conversions.ToSingle(array[12 + num]);
						}
						if (float.TryParse(array[12 + num], out result5))
						{
							dBValueConverterEx.FloatToWValue(result5, out var plValueL5, out var plValueH5);
							int num2 = 200 + num * 2;
							int num3 = 201 + num * 2;
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, num2.ToString(), plValueL5, this);
							QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, num3.ToString(), plValueH5, this);
						}
						else
						{
							ReportNumericWarning("Single.TryParse buffs(" + (12 + num) + "):" + array[12 + num]);
						}
						num++;
					}
					while (num <= 14);
#if KEEP_TIME
					// ช่องที่ 28 ส่งค่า Keep Time แบบ Float สองคำที่ E230-E231 ก่อนปิดสัญญาณ M9003
					QrScanner.WriteKeepTime(AxDBCommManager1, array[27], this);
#else
					// ช่องที่ 28 เป็นข้อความ ใช้บัฟเฟอร์ 11 คำ เริ่ม E230; ช่องว่างล้างบัฟเฟอร์เดิม
					QrScanner.WriteText(AxDBCommManager1, DBPlcDevice.DKV8K_EM, "230", 11, array[27], this);
#endif
					QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_MR, "9003", 0, this);
				}
				else
				{
					int num4 = 1;
					do
					{
						string strNo = Conversions.ToString(num4);
						QrScanner.WriteDevice(AxDBCommManager1, DBPlcDevice.DKV8K_EM, strNo, 0, this);
						num4++;
					}
					while (num4 <= 200);
				}
				burcode_readerbuff = "";
				Close();
				return;
			}
			else
			{
				burcode_readerbuff += text;
				QrMonitor.Preview(this, burcode_readerbuff);
			}
			Timer1.Enabled = true;
		}
	}

	private void ReportNumericWarning(string message)
	{
		if (QrScanner.NumericWarning(message, this)) SettingClass.ActionLogSave(message);
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		QrScanner.Timeout(this, burcode_readerbuff);
		Timer1.Enabled = false;
		burcode_readerbuff = "";
	}
}
