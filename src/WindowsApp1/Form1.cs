using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using AxDATABUILDERAXLibLB;
using DATABUILDERAXLibLB;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApp1.My;

namespace WindowsApp1;

[DesignerGenerated]
public class Form1 : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("AxDBDeviceManager1")]
	private AxDBDeviceManager _AxDBDeviceManager1;

	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer2")]
	private Timer _Timer2;

	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	private SettingClass settingClass1;

	private SystemSetDialog settingForm;

	public float TankTime1G;

	public float TankTime2G;

	public float TankTime3G;

	public float TankTime4G;

	public float TankTime5G;

	public float TankTime6G;

	public float TankTime1M;

	public float TankTime2M;

	public float TankTime3M;

	public float TankTime4M;

	public float TankTime5M;

	public float TankTime6M;

	private string LotNo1;

	private string LotNo2;

	private string LotNo3;

	private string LotNo4;

	private string LotNo5;

	private string LotNo6;

	private string Series1;

	private string CaseSize1;

	private string Std_Cap1;

	private string Tank1;

	private string Series2;

	private string CaseSize2;

	private string Std_Cap2;

	private string Tank2;

	private string Series3;

	private string CaseSize3;

	private string Std_Cap3;

	private string Tank3;

	private string Series4;

	private string CaseSize4;

	private string Std_Cap4;

	private string Tank4;

	private string Series5;

	private string CaseSize5;

	private string Std_Cap5;

	private string Tank5;

	private string Series6;

	private string CaseSize6;

	private string Std_Cap6;

	private string Tank6;

	private string Series;

	private string CaseSize;

	private string Std_Cap;

	private string Tank;

	private string[] pelletname;

	[field: AccessedThroughProperty("AxDBCommManager1")]
	internal virtual AxDBCommManager AxDBCommManager1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual AxDBDeviceManager AxDBDeviceManager1
	{
		[CompilerGenerated]
		get
		{
			return _AxDBDeviceManager1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = AxDBDeviceManager1_AfterRead;
			AxDBDeviceManager axDBDeviceManager = _AxDBDeviceManager1;
			if (axDBDeviceManager != null)
			{
				axDBDeviceManager.AfterRead -= value2;
			}
			_AxDBDeviceManager1 = value;
			axDBDeviceManager = _AxDBDeviceManager1;
			if (axDBDeviceManager != null)
			{
				axDBDeviceManager.AfterRead += value2;
			}
		}
	}

	[field: AccessedThroughProperty("AxDBTriggerManager1")]
	internal virtual AxDBTriggerManager AxDBTriggerManager1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button1_Click;
			Button button = _Button1;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button1 = value;
			button = _Button1;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Timer1")]
	internal virtual Timer Timer1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Timer Timer2
	{
		[CompilerGenerated]
		get
		{
			return _Timer2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Timer2_Tick;
			Timer timer = _Timer2;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Timer2 = value;
			timer = _Timer2;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Chart1")]
	internal virtual Chart Chart1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label3")]
	internal virtual Label Label3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label4")]
	internal virtual Label Label4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label5")]
	internal virtual Label Label5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label6")]
	internal virtual Label Label6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label7")]
	internal virtual Label Label7
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label8")]
	internal virtual Label Label8
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label9")]
	internal virtual Label Label9
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label10")]
	internal virtual Label Label10
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV1")]
	internal virtual TextBox TextBoxTargetV1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm1")]
	internal virtual TextBox TextBoxTerm1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN1")]
	internal virtual TextBox TextBoxPN1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo1")]
	internal virtual TextBox TextBoxLotNo1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV1")]
	internal virtual TextBox TextBoxMonitorV1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA1")]
	internal virtual TextBox TextBoxMonitorA1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM1")]
	internal virtual TextBox TextBoxTimeM1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label11")]
	internal virtual Label Label11
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label12")]
	internal virtual Label Label12
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label21")]
	internal virtual Label Label21
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label22")]
	internal virtual Label Label22
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label13")]
	internal virtual Label Label13
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label14")]
	internal virtual Label Label14
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label15")]
	internal virtual Label Label15
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label16")]
	internal virtual Label Label16
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label17")]
	internal virtual Label Label17
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label18")]
	internal virtual Label Label18
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label19")]
	internal virtual Label Label19
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label20")]
	internal virtual Label Label20
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label23")]
	internal virtual Label Label23
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label24")]
	internal virtual Label Label24
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label25")]
	internal virtual Label Label25
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label26")]
	internal virtual Label Label26
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label27")]
	internal virtual Label Label27
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label28")]
	internal virtual Label Label28
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label29")]
	internal virtual Label Label29
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label30")]
	internal virtual Label Label30
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus3")]
	internal virtual TextBox TextBoxStatus3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV3")]
	internal virtual TextBox TextBoxTargetV3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm3")]
	internal virtual TextBox TextBoxTerm3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN3")]
	internal virtual TextBox TextBoxPN3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo3")]
	internal virtual TextBox TextBoxLotNo3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV3")]
	internal virtual TextBox TextBoxMonitorV3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA3")]
	internal virtual TextBox TextBoxMonitorA3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA2")]
	internal virtual TextBox TextBoxMonitorA2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV2")]
	internal virtual TextBox TextBoxMonitorV2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN2")]
	internal virtual TextBox TextBoxPN2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo2")]
	internal virtual TextBox TextBoxLotNo2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm2")]
	internal virtual TextBox TextBoxTerm2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV2")]
	internal virtual TextBox TextBoxTargetV2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus2")]
	internal virtual TextBox TextBoxStatus2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label31")]
	internal virtual Label Label31
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label32")]
	internal virtual Label Label32
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label33")]
	internal virtual Label Label33
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label34")]
	internal virtual Label Label34
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label35")]
	internal virtual Label Label35
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label36")]
	internal virtual Label Label36
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label37")]
	internal virtual Label Label37
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label38")]
	internal virtual Label Label38
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label39")]
	internal virtual Label Label39
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label40")]
	internal virtual Label Label40
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus4")]
	internal virtual TextBox TextBoxStatus4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV4")]
	internal virtual TextBox TextBoxTargetV4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm4")]
	internal virtual TextBox TextBoxTerm4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN4")]
	internal virtual TextBox TextBoxPN4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo4")]
	internal virtual TextBox TextBoxLotNo4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV4")]
	internal virtual TextBox TextBoxMonitorV4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA4")]
	internal virtual TextBox TextBoxMonitorA4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label41")]
	internal virtual Label Label41
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label42")]
	internal virtual Label Label42
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label51")]
	internal virtual Label Label51
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label52")]
	internal virtual Label Label52
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA5")]
	internal virtual TextBox TextBoxMonitorA5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV5")]
	internal virtual TextBox TextBoxMonitorV5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo5")]
	internal virtual TextBox TextBoxLotNo5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN5")]
	internal virtual TextBox TextBoxPN5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm5")]
	internal virtual TextBox TextBoxTerm5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV5")]
	internal virtual TextBox TextBoxTargetV5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus5")]
	internal virtual TextBox TextBoxStatus5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label50")]
	internal virtual Label Label50
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label49")]
	internal virtual Label Label49
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label48")]
	internal virtual Label Label48
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label47")]
	internal virtual Label Label47
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label46")]
	internal virtual Label Label46
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label45")]
	internal virtual Label Label45
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label44")]
	internal virtual Label Label44
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label43")]
	internal virtual Label Label43
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorA6")]
	internal virtual TextBox TextBoxMonitorA6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxMonitorV6")]
	internal virtual TextBox TextBoxMonitorV6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxLotNo6")]
	internal virtual TextBox TextBoxLotNo6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxPN6")]
	internal virtual TextBox TextBoxPN6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTerm6")]
	internal virtual TextBox TextBoxTerm6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTargetV6")]
	internal virtual TextBox TextBoxTargetV6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus6")]
	internal virtual TextBox TextBoxStatus6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label60")]
	internal virtual Label Label60
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label59")]
	internal virtual Label Label59
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label58")]
	internal virtual Label Label58
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label57")]
	internal virtual Label Label57
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label56")]
	internal virtual Label Label56
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label55")]
	internal virtual Label Label55
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label54")]
	internal virtual Label Label54
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label53")]
	internal virtual Label Label53
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("ContextMenuStrip1")]
	internal virtual ContextMenuStrip ContextMenuStrip1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxStatus1")]
	internal virtual TextBox TextBoxStatus1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS1")]
	internal virtual TextBox TextBoxTimeS1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label61")]
	internal virtual Label Label61
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label62")]
	internal virtual Label Label62
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button2_Click;
			Button button = _Button2;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button2 = value;
			button = _Button2;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("TextBoxDT1")]
	internal virtual TextBox TextBoxDT1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label63")]
	internal virtual Label Label63
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxDT2")]
	internal virtual TextBox TextBoxDT2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label64")]
	internal virtual Label Label64
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label65")]
	internal virtual Label Label65
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label66")]
	internal virtual Label Label66
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label67")]
	internal virtual Label Label67
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label68")]
	internal virtual Label Label68
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxDT3")]
	internal virtual TextBox TextBoxDT3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxDT6")]
	internal virtual TextBox TextBoxDT6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxDT4")]
	internal virtual TextBox TextBoxDT4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxDT5")]
	internal virtual TextBox TextBoxDT5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg1")]
	internal virtual Label StartFlg1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg2")]
	internal virtual Label StartFlg2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg3")]
	internal virtual Label StartFlg3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg4")]
	internal virtual Label StartFlg4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg5")]
	internal virtual Label StartFlg5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("StartFlg6")]
	internal virtual Label StartFlg6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label69")]
	internal virtual Label Label69
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label70")]
	internal virtual Label Label70
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS2")]
	internal virtual TextBox TextBoxTimeS2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM2")]
	internal virtual TextBox TextBoxTimeM2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label71")]
	internal virtual Label Label71
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label72")]
	internal virtual Label Label72
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS3")]
	internal virtual TextBox TextBoxTimeS3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM3")]
	internal virtual TextBox TextBoxTimeM3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label73")]
	internal virtual Label Label73
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label74")]
	internal virtual Label Label74
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS4")]
	internal virtual TextBox TextBoxTimeS4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM4")]
	internal virtual TextBox TextBoxTimeM4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label75")]
	internal virtual Label Label75
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label76")]
	internal virtual Label Label76
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS5")]
	internal virtual TextBox TextBoxTimeS5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM5")]
	internal virtual TextBox TextBoxTimeM5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label77")]
	internal virtual Label Label77
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label78")]
	internal virtual Label Label78
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeS6")]
	internal virtual TextBox TextBoxTimeS6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TextBoxTimeM6")]
	internal virtual TextBox TextBoxTimeM6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("LabelMachineMode")]
	internal virtual Label LabelMachineMode
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Chart2")]
	internal virtual Chart Chart2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Chart3")]
	internal virtual Chart Chart3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Chart4")]
	internal virtual Chart Chart4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Chart5")]
	internal virtual Chart Chart5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Chart6")]
	internal virtual Chart Chart6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public Form1()
	{
		base.Load += Form1_Load;
		pelletname = new string[6] { "", "", "", "", "", "" };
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsApp1.Form1));
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title = new System.Windows.Forms.DataVisualization.Charting.Title();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series10 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title5 = new System.Windows.Forms.DataVisualization.Charting.Title();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series11 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Series series12 = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataVisualization.Charting.Title title6 = new System.Windows.Forms.DataVisualization.Charting.Title();
		this.AxDBCommManager1 = new AxDATABUILDERAXLibLB.AxDBCommManager();
		this.AxDBDeviceManager1 = new AxDATABUILDERAXLibLB.AxDBDeviceManager();
		this.AxDBTriggerManager1 = new AxDATABUILDERAXLibLB.AxDBTriggerManager();
		this.Button1 = new System.Windows.Forms.Button();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Timer2 = new System.Windows.Forms.Timer(this.components);
		this.Chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.TextBoxTargetV1 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm1 = new System.Windows.Forms.TextBox();
		this.TextBoxPN1 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo1 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV1 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorA1 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM1 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.TextBoxStatus3 = new System.Windows.Forms.TextBox();
		this.TextBoxTargetV3 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm3 = new System.Windows.Forms.TextBox();
		this.TextBoxPN3 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo3 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV3 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorA3 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorA2 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV2 = new System.Windows.Forms.TextBox();
		this.TextBoxPN2 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo2 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm2 = new System.Windows.Forms.TextBox();
		this.TextBoxTargetV2 = new System.Windows.Forms.TextBox();
		this.TextBoxStatus2 = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label40 = new System.Windows.Forms.Label();
		this.TextBoxStatus4 = new System.Windows.Forms.TextBox();
		this.TextBoxTargetV4 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm4 = new System.Windows.Forms.TextBox();
		this.TextBoxPN4 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo4 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV4 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorA4 = new System.Windows.Forms.TextBox();
		this.Label41 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.Label51 = new System.Windows.Forms.Label();
		this.Label52 = new System.Windows.Forms.Label();
		this.TextBoxMonitorA5 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV5 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo5 = new System.Windows.Forms.TextBox();
		this.TextBoxPN5 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm5 = new System.Windows.Forms.TextBox();
		this.TextBoxTargetV5 = new System.Windows.Forms.TextBox();
		this.TextBoxStatus5 = new System.Windows.Forms.TextBox();
		this.Label50 = new System.Windows.Forms.Label();
		this.Label49 = new System.Windows.Forms.Label();
		this.Label48 = new System.Windows.Forms.Label();
		this.Label47 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this.Label45 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.TextBoxMonitorA6 = new System.Windows.Forms.TextBox();
		this.TextBoxMonitorV6 = new System.Windows.Forms.TextBox();
		this.TextBoxLotNo6 = new System.Windows.Forms.TextBox();
		this.TextBoxPN6 = new System.Windows.Forms.TextBox();
		this.TextBoxTerm6 = new System.Windows.Forms.TextBox();
		this.TextBoxTargetV6 = new System.Windows.Forms.TextBox();
		this.TextBoxStatus6 = new System.Windows.Forms.TextBox();
		this.Label60 = new System.Windows.Forms.Label();
		this.Label59 = new System.Windows.Forms.Label();
		this.Label58 = new System.Windows.Forms.Label();
		this.Label57 = new System.Windows.Forms.Label();
		this.Label56 = new System.Windows.Forms.Label();
		this.Label55 = new System.Windows.Forms.Label();
		this.Label54 = new System.Windows.Forms.Label();
		this.Label53 = new System.Windows.Forms.Label();
		this.ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.TextBoxStatus1 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeS1 = new System.Windows.Forms.TextBox();
		this.Label61 = new System.Windows.Forms.Label();
		this.Label62 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.TextBoxDT1 = new System.Windows.Forms.TextBox();
		this.Label63 = new System.Windows.Forms.Label();
		this.TextBoxDT2 = new System.Windows.Forms.TextBox();
		this.Label64 = new System.Windows.Forms.Label();
		this.Label65 = new System.Windows.Forms.Label();
		this.Label66 = new System.Windows.Forms.Label();
		this.Label67 = new System.Windows.Forms.Label();
		this.Label68 = new System.Windows.Forms.Label();
		this.TextBoxDT3 = new System.Windows.Forms.TextBox();
		this.TextBoxDT6 = new System.Windows.Forms.TextBox();
		this.TextBoxDT4 = new System.Windows.Forms.TextBox();
		this.TextBoxDT5 = new System.Windows.Forms.TextBox();
		this.StartFlg1 = new System.Windows.Forms.Label();
		this.StartFlg2 = new System.Windows.Forms.Label();
		this.StartFlg3 = new System.Windows.Forms.Label();
		this.StartFlg4 = new System.Windows.Forms.Label();
		this.StartFlg5 = new System.Windows.Forms.Label();
		this.StartFlg6 = new System.Windows.Forms.Label();
		this.Label69 = new System.Windows.Forms.Label();
		this.Label70 = new System.Windows.Forms.Label();
		this.TextBoxTimeS2 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM2 = new System.Windows.Forms.TextBox();
		this.Label71 = new System.Windows.Forms.Label();
		this.Label72 = new System.Windows.Forms.Label();
		this.TextBoxTimeS3 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM3 = new System.Windows.Forms.TextBox();
		this.Label73 = new System.Windows.Forms.Label();
		this.Label74 = new System.Windows.Forms.Label();
		this.TextBoxTimeS4 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM4 = new System.Windows.Forms.TextBox();
		this.Label75 = new System.Windows.Forms.Label();
		this.Label76 = new System.Windows.Forms.Label();
		this.TextBoxTimeS5 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM5 = new System.Windows.Forms.TextBox();
		this.Label77 = new System.Windows.Forms.Label();
		this.Label78 = new System.Windows.Forms.Label();
		this.TextBoxTimeS6 = new System.Windows.Forms.TextBox();
		this.TextBoxTimeM6 = new System.Windows.Forms.TextBox();
		this.LabelMachineMode = new System.Windows.Forms.Label();
		this.Chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.Chart3 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.Chart4 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.Chart5 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.Chart6 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		((System.ComponentModel.ISupportInitialize)this.AxDBCommManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBDeviceManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBTriggerManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Chart6).BeginInit();
		base.SuspendLayout();
		this.AxDBCommManager1.Enabled = true;
		this.AxDBCommManager1.Location = new System.Drawing.Point(998, 587);
		this.AxDBCommManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBCommManager1.Name = "AxDBCommManager1";
		this.AxDBCommManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBCommManager1.OcxState");
		this.AxDBCommManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBCommManager1.TabIndex = 0;
		this.AxDBDeviceManager1.Enabled = true;
		this.AxDBDeviceManager1.Location = new System.Drawing.Point(1027, 587);
		this.AxDBDeviceManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBDeviceManager1.Name = "AxDBDeviceManager1";
		this.AxDBDeviceManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBDeviceManager1.OcxState");
		this.AxDBDeviceManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBDeviceManager1.TabIndex = 1;
		this.AxDBTriggerManager1.Enabled = true;
		this.AxDBTriggerManager1.Location = new System.Drawing.Point(1054, 587);
		this.AxDBTriggerManager1.Margin = new System.Windows.Forms.Padding(4);
		this.AxDBTriggerManager1.Name = "AxDBTriggerManager1";
		this.AxDBTriggerManager1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxDBTriggerManager1.OcxState");
		this.AxDBTriggerManager1.Size = new System.Drawing.Size(30, 30);
		this.AxDBTriggerManager1.TabIndex = 2;
		this.Button1.Font = new System.Drawing.Font("MS UI Gothic", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.Button1.Location = new System.Drawing.Point(17, 715);
		this.Button1.Margin = new System.Windows.Forms.Padding(4);
		this.Button1.Name = "Button1";
		this.Button1.Size = new System.Drawing.Size(179, 38);
		this.Button1.TabIndex = 4;
		this.Button1.Text = "Setting Panel";
		this.Button1.UseVisualStyleBackColor = true;
		this.Timer1.Interval = 1000;
		this.Timer2.Interval = 5000;
		this.Chart1.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea.AxisX.Interval = 2.5;
		chartArea.AxisX.IsLabelAutoFit = false;
		chartArea.AxisX.Maximum = 15.0;
		chartArea.AxisX.Minimum = 0.0;
		chartArea.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea.AxisX2.IsLabelAutoFit = false;
		chartArea.AxisX2.Maximum = 150.0;
		chartArea.AxisX2.Minimum = 0.0;
		chartArea.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea.AxisY.Interval = 30.0;
		chartArea.AxisY.IsLabelAutoFit = false;
		chartArea.AxisY.Maximum = 150.0;
		chartArea.AxisY.Minimum = 0.0;
		chartArea.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea.AxisY2.Interval = 5.0;
		chartArea.AxisY2.IsLabelAutoFit = false;
		chartArea.AxisY2.Maximum = 25.0;
		chartArea.AxisY2.Minimum = 0.0;
		chartArea.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea.InnerPlotPosition.Auto = false;
		chartArea.InnerPlotPosition.Height = 81.77267f;
		chartArea.InnerPlotPosition.Width = 82.03647f;
		chartArea.InnerPlotPosition.X = 10.09878f;
		chartArea.InnerPlotPosition.Y = 4.53178f;
		chartArea.Name = "ChartArea1";
		this.Chart1.ChartAreas.Add(chartArea);
		this.Chart1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend.Enabled = false;
		legend.Name = "Legend1";
		this.Chart1.Legends.Add(legend);
		this.Chart1.Location = new System.Drawing.Point(17, 10);
		this.Chart1.Margin = new System.Windows.Forms.Padding(4);
		this.Chart1.Name = "Chart1";
		this.Chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart1.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series.ChartArea = "ChartArea1";
		series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series.Legend = "Legend1";
		series.Name = "Series1";
		series2.ChartArea = "ChartArea1";
		series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series2.Legend = "Legend1";
		series2.Name = "Series2";
		series2.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart1.Series.Add(series);
		this.Chart1.Series.Add(series2);
		this.Chart1.Size = new System.Drawing.Size(468, 255);
		this.Chart1.TabIndex = 6;
		this.Chart1.Text = "Chart1";
		title.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title.Name = "Title1";
		title.Text = "No1 Charge Volt / Current Graph";
		this.Chart1.Titles.Add(title);
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label1.Location = new System.Drawing.Point(21, 39);
		this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(26, 15);
		this.Label1.TabIndex = 7;
		this.Label1.Text = "(V)";
		this.Label1.UseWaitCursor = true;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label2.Location = new System.Drawing.Point(453, 39);
		this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label2.Name = "Label2";
		this.Label2.Size = new System.Drawing.Size(26, 15);
		this.Label2.TabIndex = 8;
		this.Label2.Text = "(A)";
		this.Label2.UseWaitCursor = true;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label3.Location = new System.Drawing.Point(32, 271);
		this.Label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label3.Name = "Label3";
		this.Label3.Size = new System.Drawing.Size(48, 15);
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Status";
		this.Label3.UseWaitCursor = true;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label4.Location = new System.Drawing.Point(171, 272);
		this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label4.Name = "Label4";
		this.Label4.Size = new System.Drawing.Size(67, 15);
		this.Label4.TabIndex = 10;
		this.Label4.Text = "Target(V)";
		this.Label4.UseWaitCursor = true;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label5.Location = new System.Drawing.Point(333, 272);
		this.Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label5.Name = "Label5";
		this.Label5.Size = new System.Drawing.Size(61, 15);
		this.Label5.TabIndex = 11;
		this.Label5.Text = "Term(m)";
		this.Label5.UseWaitCursor = true;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label6.Location = new System.Drawing.Point(32, 295);
		this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label6.Name = "Label6";
		this.Label6.Size = new System.Drawing.Size(34, 15);
		this.Label6.TabIndex = 12;
		this.Label6.Text = "P/N";
		this.Label6.UseWaitCursor = true;
		this.Label7.AutoSize = true;
		this.Label7.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label7.Location = new System.Drawing.Point(263, 295);
		this.Label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label7.Name = "Label7";
		this.Label7.Size = new System.Drawing.Size(49, 15);
		this.Label7.TabIndex = 13;
		this.Label7.Text = "LotNo.";
		this.Label7.UseWaitCursor = true;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label8.Location = new System.Drawing.Point(31, 320);
		this.Label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label8.Name = "Label8";
		this.Label8.Size = new System.Drawing.Size(74, 15);
		this.Label8.TabIndex = 14;
		this.Label8.Text = "Monitor(V)";
		this.Label8.UseWaitCursor = true;
		this.Label9.AutoSize = true;
		this.Label9.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label9.Location = new System.Drawing.Point(188, 320);
		this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label9.Name = "Label9";
		this.Label9.Size = new System.Drawing.Size(74, 15);
		this.Label9.TabIndex = 15;
		this.Label9.Text = "Monitor(A)";
		this.Label9.UseWaitCursor = true;
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label10.Location = new System.Drawing.Point(335, 321);
		this.Label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label10.Name = "Label10";
		this.Label10.Size = new System.Drawing.Size(69, 15);
		this.Label10.TabIndex = 16;
		this.Label10.Text = "Time(m:s)";
		this.Label10.UseWaitCursor = true;
		this.TextBoxTargetV1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV1.Location = new System.Drawing.Point(245, 266);
		this.TextBoxTargetV1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV1.Name = "TextBoxTargetV1";
		this.TextBoxTargetV1.ReadOnly = true;
		this.TextBoxTargetV1.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV1.TabIndex = 18;
		this.TextBoxTargetV1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTerm1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm1.Location = new System.Drawing.Point(405, 266);
		this.TextBoxTerm1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm1.Name = "TextBoxTerm1";
		this.TextBoxTerm1.ReadOnly = true;
		this.TextBoxTerm1.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm1.TabIndex = 19;
		this.TextBoxTerm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxPN1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN1.Location = new System.Drawing.Point(87, 291);
		this.TextBoxPN1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN1.Name = "TextBoxPN1";
		this.TextBoxPN1.ReadOnly = true;
		this.TextBoxPN1.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN1.TabIndex = 20;
		this.TextBoxLotNo1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo1.Location = new System.Drawing.Point(324, 291);
		this.TextBoxLotNo1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo1.Name = "TextBoxLotNo1";
		this.TextBoxLotNo1.ReadOnly = true;
		this.TextBoxLotNo1.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo1.TabIndex = 21;
		this.TextBoxMonitorV1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV1.Location = new System.Drawing.Point(119, 316);
		this.TextBoxMonitorV1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV1.Name = "TextBoxMonitorV1";
		this.TextBoxMonitorV1.ReadOnly = true;
		this.TextBoxMonitorV1.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV1.TabIndex = 22;
		this.TextBoxMonitorV1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorA1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA1.Location = new System.Drawing.Point(271, 316);
		this.TextBoxMonitorA1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA1.Name = "TextBoxMonitorA1";
		this.TextBoxMonitorA1.ReadOnly = true;
		this.TextBoxMonitorA1.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA1.TabIndex = 23;
		this.TextBoxMonitorA1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTimeM1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM1.Location = new System.Drawing.Point(409, 316);
		this.TextBoxTimeM1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM1.Name = "TextBoxTimeM1";
		this.TextBoxTimeM1.ReadOnly = true;
		this.TextBoxTimeM1.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM1.TabIndex = 24;
		this.Label11.AutoSize = true;
		this.Label11.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label11.Location = new System.Drawing.Point(497, 39);
		this.Label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label11.Name = "Label11";
		this.Label11.Size = new System.Drawing.Size(26, 15);
		this.Label11.TabIndex = 26;
		this.Label11.Text = "(V)";
		this.Label11.UseWaitCursor = true;
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label12.Location = new System.Drawing.Point(929, 39);
		this.Label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label12.Name = "Label12";
		this.Label12.Size = new System.Drawing.Size(26, 15);
		this.Label12.TabIndex = 27;
		this.Label12.Text = "(A)";
		this.Label12.UseWaitCursor = true;
		this.Label21.AutoSize = true;
		this.Label21.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label21.Location = new System.Drawing.Point(973, 39);
		this.Label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label21.Name = "Label21";
		this.Label21.Size = new System.Drawing.Size(26, 15);
		this.Label21.TabIndex = 45;
		this.Label21.Text = "(V)";
		this.Label21.UseWaitCursor = true;
		this.Label22.AutoSize = true;
		this.Label22.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label22.Location = new System.Drawing.Point(1405, 39);
		this.Label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label22.Name = "Label22";
		this.Label22.Size = new System.Drawing.Size(26, 15);
		this.Label22.TabIndex = 46;
		this.Label22.Text = "(A)";
		this.Label22.UseWaitCursor = true;
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label13.Location = new System.Drawing.Point(508, 271);
		this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label13.Name = "Label13";
		this.Label13.Size = new System.Drawing.Size(48, 15);
		this.Label13.TabIndex = 28;
		this.Label13.Text = "Status";
		this.Label13.UseWaitCursor = true;
		this.Label14.AutoSize = true;
		this.Label14.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label14.Location = new System.Drawing.Point(647, 272);
		this.Label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label14.Name = "Label14";
		this.Label14.Size = new System.Drawing.Size(67, 15);
		this.Label14.TabIndex = 29;
		this.Label14.Text = "Target(V)";
		this.Label14.UseWaitCursor = true;
		this.Label15.AutoSize = true;
		this.Label15.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label15.Location = new System.Drawing.Point(809, 272);
		this.Label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label15.Name = "Label15";
		this.Label15.Size = new System.Drawing.Size(61, 15);
		this.Label15.TabIndex = 30;
		this.Label15.Text = "Term(m)";
		this.Label15.UseWaitCursor = true;
		this.Label16.AutoSize = true;
		this.Label16.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label16.Location = new System.Drawing.Point(508, 295);
		this.Label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label16.Name = "Label16";
		this.Label16.Size = new System.Drawing.Size(34, 15);
		this.Label16.TabIndex = 31;
		this.Label16.Text = "P/N";
		this.Label16.UseWaitCursor = true;
		this.Label17.AutoSize = true;
		this.Label17.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label17.Location = new System.Drawing.Point(739, 295);
		this.Label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label17.Name = "Label17";
		this.Label17.Size = new System.Drawing.Size(49, 15);
		this.Label17.TabIndex = 32;
		this.Label17.Text = "LotNo.";
		this.Label17.UseWaitCursor = true;
		this.Label18.AutoSize = true;
		this.Label18.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label18.Location = new System.Drawing.Point(507, 320);
		this.Label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label18.Name = "Label18";
		this.Label18.Size = new System.Drawing.Size(74, 15);
		this.Label18.TabIndex = 33;
		this.Label18.Text = "Monitor(V)";
		this.Label18.UseWaitCursor = true;
		this.Label19.AutoSize = true;
		this.Label19.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label19.Location = new System.Drawing.Point(664, 320);
		this.Label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label19.Name = "Label19";
		this.Label19.Size = new System.Drawing.Size(74, 15);
		this.Label19.TabIndex = 34;
		this.Label19.Text = "Monitor(A)";
		this.Label19.UseWaitCursor = true;
		this.Label20.AutoSize = true;
		this.Label20.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label20.Location = new System.Drawing.Point(817, 321);
		this.Label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label20.Name = "Label20";
		this.Label20.Size = new System.Drawing.Size(69, 15);
		this.Label20.TabIndex = 35;
		this.Label20.Text = "Time(m:s)";
		this.Label20.UseWaitCursor = true;
		this.Label23.AutoSize = true;
		this.Label23.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label23.Location = new System.Drawing.Point(984, 271);
		this.Label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label23.Name = "Label23";
		this.Label23.Size = new System.Drawing.Size(48, 15);
		this.Label23.TabIndex = 47;
		this.Label23.Text = "Status";
		this.Label23.UseWaitCursor = true;
		this.Label24.AutoSize = true;
		this.Label24.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label24.Location = new System.Drawing.Point(1123, 272);
		this.Label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label24.Name = "Label24";
		this.Label24.Size = new System.Drawing.Size(67, 15);
		this.Label24.TabIndex = 48;
		this.Label24.Text = "Target(V)";
		this.Label24.UseWaitCursor = true;
		this.Label25.AutoSize = true;
		this.Label25.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label25.Location = new System.Drawing.Point(1285, 272);
		this.Label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label25.Name = "Label25";
		this.Label25.Size = new System.Drawing.Size(61, 15);
		this.Label25.TabIndex = 49;
		this.Label25.Text = "Term(m)";
		this.Label25.UseWaitCursor = true;
		this.Label26.AutoSize = true;
		this.Label26.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label26.Location = new System.Drawing.Point(984, 295);
		this.Label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label26.Name = "Label26";
		this.Label26.Size = new System.Drawing.Size(34, 15);
		this.Label26.TabIndex = 50;
		this.Label26.Text = "P/N";
		this.Label26.UseWaitCursor = true;
		this.Label27.AutoSize = true;
		this.Label27.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label27.Location = new System.Drawing.Point(1215, 295);
		this.Label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label27.Name = "Label27";
		this.Label27.Size = new System.Drawing.Size(49, 15);
		this.Label27.TabIndex = 51;
		this.Label27.Text = "LotNo.";
		this.Label27.UseWaitCursor = true;
		this.Label28.AutoSize = true;
		this.Label28.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label28.Location = new System.Drawing.Point(983, 320);
		this.Label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label28.Name = "Label28";
		this.Label28.Size = new System.Drawing.Size(74, 15);
		this.Label28.TabIndex = 52;
		this.Label28.Text = "Monitor(V)";
		this.Label28.UseWaitCursor = true;
		this.Label29.AutoSize = true;
		this.Label29.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label29.Location = new System.Drawing.Point(1140, 320);
		this.Label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label29.Name = "Label29";
		this.Label29.Size = new System.Drawing.Size(74, 15);
		this.Label29.TabIndex = 53;
		this.Label29.Text = "Monitor(A)";
		this.Label29.UseWaitCursor = true;
		this.Label30.AutoSize = true;
		this.Label30.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label30.Location = new System.Drawing.Point(1293, 321);
		this.Label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label30.Name = "Label30";
		this.Label30.Size = new System.Drawing.Size(69, 15);
		this.Label30.TabIndex = 54;
		this.Label30.Text = "Time(m:s)";
		this.Label30.UseWaitCursor = true;
		this.TextBoxStatus3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus3.Location = new System.Drawing.Point(1039, 266);
		this.TextBoxStatus3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus3.Name = "TextBoxStatus3";
		this.TextBoxStatus3.ReadOnly = true;
		this.TextBoxStatus3.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus3.TabIndex = 55;
		this.TextBoxTargetV3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV3.Location = new System.Drawing.Point(1197, 266);
		this.TextBoxTargetV3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV3.Name = "TextBoxTargetV3";
		this.TextBoxTargetV3.ReadOnly = true;
		this.TextBoxTargetV3.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV3.TabIndex = 56;
		this.TextBoxTargetV3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTerm3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm3.Location = new System.Drawing.Point(1357, 266);
		this.TextBoxTerm3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm3.Name = "TextBoxTerm3";
		this.TextBoxTerm3.ReadOnly = true;
		this.TextBoxTerm3.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm3.TabIndex = 57;
		this.TextBoxTerm3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxPN3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN3.Location = new System.Drawing.Point(1039, 291);
		this.TextBoxPN3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN3.Name = "TextBoxPN3";
		this.TextBoxPN3.ReadOnly = true;
		this.TextBoxPN3.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN3.TabIndex = 58;
		this.TextBoxLotNo3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo3.Location = new System.Drawing.Point(1276, 291);
		this.TextBoxLotNo3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo3.Name = "TextBoxLotNo3";
		this.TextBoxLotNo3.ReadOnly = true;
		this.TextBoxLotNo3.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo3.TabIndex = 59;
		this.TextBoxMonitorV3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV3.Location = new System.Drawing.Point(1071, 316);
		this.TextBoxMonitorV3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV3.Name = "TextBoxMonitorV3";
		this.TextBoxMonitorV3.ReadOnly = true;
		this.TextBoxMonitorV3.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV3.TabIndex = 60;
		this.TextBoxMonitorV3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorA3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA3.Location = new System.Drawing.Point(1223, 316);
		this.TextBoxMonitorA3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA3.Name = "TextBoxMonitorA3";
		this.TextBoxMonitorA3.ReadOnly = true;
		this.TextBoxMonitorA3.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA3.TabIndex = 61;
		this.TextBoxMonitorA3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorA2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA2.Location = new System.Drawing.Point(747, 316);
		this.TextBoxMonitorA2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA2.Name = "TextBoxMonitorA2";
		this.TextBoxMonitorA2.ReadOnly = true;
		this.TextBoxMonitorA2.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA2.TabIndex = 42;
		this.TextBoxMonitorA2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorV2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV2.Location = new System.Drawing.Point(595, 316);
		this.TextBoxMonitorV2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV2.Name = "TextBoxMonitorV2";
		this.TextBoxMonitorV2.ReadOnly = true;
		this.TextBoxMonitorV2.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV2.TabIndex = 41;
		this.TextBoxMonitorV2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxPN2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN2.Location = new System.Drawing.Point(563, 291);
		this.TextBoxPN2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN2.Name = "TextBoxPN2";
		this.TextBoxPN2.ReadOnly = true;
		this.TextBoxPN2.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN2.TabIndex = 39;
		this.TextBoxLotNo2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo2.Location = new System.Drawing.Point(800, 291);
		this.TextBoxLotNo2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo2.Name = "TextBoxLotNo2";
		this.TextBoxLotNo2.ReadOnly = true;
		this.TextBoxLotNo2.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo2.TabIndex = 40;
		this.TextBoxTerm2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm2.Location = new System.Drawing.Point(881, 266);
		this.TextBoxTerm2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm2.Name = "TextBoxTerm2";
		this.TextBoxTerm2.ReadOnly = true;
		this.TextBoxTerm2.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm2.TabIndex = 38;
		this.TextBoxTerm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTargetV2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV2.Location = new System.Drawing.Point(721, 266);
		this.TextBoxTargetV2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV2.Name = "TextBoxTargetV2";
		this.TextBoxTargetV2.ReadOnly = true;
		this.TextBoxTargetV2.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV2.TabIndex = 37;
		this.TextBoxTargetV2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxStatus2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus2.Location = new System.Drawing.Point(563, 266);
		this.TextBoxStatus2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus2.Name = "TextBoxStatus2";
		this.TextBoxStatus2.ReadOnly = true;
		this.TextBoxStatus2.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus2.TabIndex = 36;
		this.Label31.AutoSize = true;
		this.Label31.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label31.Location = new System.Drawing.Point(21, 391);
		this.Label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label31.Name = "Label31";
		this.Label31.Size = new System.Drawing.Size(26, 15);
		this.Label31.TabIndex = 64;
		this.Label31.Text = "(V)";
		this.Label31.UseWaitCursor = true;
		this.Label32.AutoSize = true;
		this.Label32.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label32.Location = new System.Drawing.Point(453, 391);
		this.Label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label32.Name = "Label32";
		this.Label32.Size = new System.Drawing.Size(26, 15);
		this.Label32.TabIndex = 65;
		this.Label32.Text = "(A)";
		this.Label32.UseWaitCursor = true;
		this.Label33.AutoSize = true;
		this.Label33.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label33.Location = new System.Drawing.Point(32, 624);
		this.Label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label33.Name = "Label33";
		this.Label33.Size = new System.Drawing.Size(48, 15);
		this.Label33.TabIndex = 66;
		this.Label33.Text = "Status";
		this.Label33.UseWaitCursor = true;
		this.Label34.AutoSize = true;
		this.Label34.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label34.Location = new System.Drawing.Point(171, 625);
		this.Label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label34.Name = "Label34";
		this.Label34.Size = new System.Drawing.Size(67, 15);
		this.Label34.TabIndex = 67;
		this.Label34.Text = "Target(V)";
		this.Label34.UseWaitCursor = true;
		this.Label35.AutoSize = true;
		this.Label35.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label35.Location = new System.Drawing.Point(333, 625);
		this.Label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label35.Name = "Label35";
		this.Label35.Size = new System.Drawing.Size(61, 15);
		this.Label35.TabIndex = 68;
		this.Label35.Text = "Term(m)";
		this.Label35.UseWaitCursor = true;
		this.Label36.AutoSize = true;
		this.Label36.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label36.Location = new System.Drawing.Point(32, 648);
		this.Label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label36.Name = "Label36";
		this.Label36.Size = new System.Drawing.Size(34, 15);
		this.Label36.TabIndex = 69;
		this.Label36.Text = "P/N";
		this.Label36.UseWaitCursor = true;
		this.Label37.AutoSize = true;
		this.Label37.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label37.Location = new System.Drawing.Point(263, 648);
		this.Label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label37.Name = "Label37";
		this.Label37.Size = new System.Drawing.Size(49, 15);
		this.Label37.TabIndex = 70;
		this.Label37.Text = "LotNo.";
		this.Label37.UseWaitCursor = true;
		this.Label38.AutoSize = true;
		this.Label38.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label38.Location = new System.Drawing.Point(31, 672);
		this.Label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label38.Name = "Label38";
		this.Label38.Size = new System.Drawing.Size(74, 15);
		this.Label38.TabIndex = 71;
		this.Label38.Text = "Monitor(V)";
		this.Label38.UseWaitCursor = true;
		this.Label39.AutoSize = true;
		this.Label39.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label39.Location = new System.Drawing.Point(188, 672);
		this.Label39.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label39.Name = "Label39";
		this.Label39.Size = new System.Drawing.Size(74, 15);
		this.Label39.TabIndex = 72;
		this.Label39.Text = "Monitor(A)";
		this.Label39.UseWaitCursor = true;
		this.Label40.AutoSize = true;
		this.Label40.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label40.Location = new System.Drawing.Point(341, 674);
		this.Label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label40.Name = "Label40";
		this.Label40.Size = new System.Drawing.Size(69, 15);
		this.Label40.TabIndex = 73;
		this.Label40.Text = "Time(m:s)";
		this.Label40.UseWaitCursor = true;
		this.TextBoxStatus4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus4.Location = new System.Drawing.Point(87, 619);
		this.TextBoxStatus4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus4.Name = "TextBoxStatus4";
		this.TextBoxStatus4.ReadOnly = true;
		this.TextBoxStatus4.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus4.TabIndex = 74;
		this.TextBoxTargetV4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV4.Location = new System.Drawing.Point(245, 619);
		this.TextBoxTargetV4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV4.Name = "TextBoxTargetV4";
		this.TextBoxTargetV4.ReadOnly = true;
		this.TextBoxTargetV4.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV4.TabIndex = 75;
		this.TextBoxTargetV4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTerm4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm4.Location = new System.Drawing.Point(405, 619);
		this.TextBoxTerm4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm4.Name = "TextBoxTerm4";
		this.TextBoxTerm4.ReadOnly = true;
		this.TextBoxTerm4.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm4.TabIndex = 76;
		this.TextBoxTerm4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxPN4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN4.Location = new System.Drawing.Point(87, 644);
		this.TextBoxPN4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN4.Name = "TextBoxPN4";
		this.TextBoxPN4.ReadOnly = true;
		this.TextBoxPN4.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN4.TabIndex = 77;
		this.TextBoxLotNo4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo4.Location = new System.Drawing.Point(324, 644);
		this.TextBoxLotNo4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo4.Name = "TextBoxLotNo4";
		this.TextBoxLotNo4.ReadOnly = true;
		this.TextBoxLotNo4.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo4.TabIndex = 78;
		this.TextBoxMonitorV4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV4.Location = new System.Drawing.Point(119, 669);
		this.TextBoxMonitorV4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV4.Name = "TextBoxMonitorV4";
		this.TextBoxMonitorV4.ReadOnly = true;
		this.TextBoxMonitorV4.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV4.TabIndex = 79;
		this.TextBoxMonitorV4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorA4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA4.Location = new System.Drawing.Point(271, 669);
		this.TextBoxMonitorA4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA4.Name = "TextBoxMonitorA4";
		this.TextBoxMonitorA4.ReadOnly = true;
		this.TextBoxMonitorA4.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA4.TabIndex = 80;
		this.TextBoxMonitorA4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label41.AutoSize = true;
		this.Label41.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label41.Location = new System.Drawing.Point(497, 391);
		this.Label41.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label41.Name = "Label41";
		this.Label41.Size = new System.Drawing.Size(26, 15);
		this.Label41.TabIndex = 83;
		this.Label41.Text = "(V)";
		this.Label41.UseWaitCursor = true;
		this.Label42.AutoSize = true;
		this.Label42.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label42.Location = new System.Drawing.Point(929, 391);
		this.Label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label42.Name = "Label42";
		this.Label42.Size = new System.Drawing.Size(26, 15);
		this.Label42.TabIndex = 84;
		this.Label42.Text = "(A)";
		this.Label42.UseWaitCursor = true;
		this.Label51.AutoSize = true;
		this.Label51.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label51.Location = new System.Drawing.Point(973, 391);
		this.Label51.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label51.Name = "Label51";
		this.Label51.Size = new System.Drawing.Size(26, 15);
		this.Label51.TabIndex = 102;
		this.Label51.Text = "(V)";
		this.Label51.UseWaitCursor = true;
		this.Label52.AutoSize = true;
		this.Label52.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.Label52.Location = new System.Drawing.Point(1405, 391);
		this.Label52.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label52.Name = "Label52";
		this.Label52.Size = new System.Drawing.Size(26, 15);
		this.Label52.TabIndex = 103;
		this.Label52.Text = "(A)";
		this.Label52.UseWaitCursor = true;
		this.TextBoxMonitorA5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA5.Location = new System.Drawing.Point(744, 669);
		this.TextBoxMonitorA5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA5.Name = "TextBoxMonitorA5";
		this.TextBoxMonitorA5.ReadOnly = true;
		this.TextBoxMonitorA5.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA5.TabIndex = 118;
		this.TextBoxMonitorA5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorV5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV5.Location = new System.Drawing.Point(592, 669);
		this.TextBoxMonitorV5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV5.Name = "TextBoxMonitorV5";
		this.TextBoxMonitorV5.ReadOnly = true;
		this.TextBoxMonitorV5.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV5.TabIndex = 117;
		this.TextBoxMonitorV5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxLotNo5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo5.Location = new System.Drawing.Point(797, 644);
		this.TextBoxLotNo5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo5.Name = "TextBoxLotNo5";
		this.TextBoxLotNo5.ReadOnly = true;
		this.TextBoxLotNo5.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo5.TabIndex = 116;
		this.TextBoxPN5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN5.Location = new System.Drawing.Point(560, 644);
		this.TextBoxPN5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN5.Name = "TextBoxPN5";
		this.TextBoxPN5.ReadOnly = true;
		this.TextBoxPN5.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN5.TabIndex = 115;
		this.TextBoxTerm5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm5.Location = new System.Drawing.Point(879, 619);
		this.TextBoxTerm5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm5.Name = "TextBoxTerm5";
		this.TextBoxTerm5.ReadOnly = true;
		this.TextBoxTerm5.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm5.TabIndex = 114;
		this.TextBoxTerm5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTargetV5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV5.Location = new System.Drawing.Point(719, 619);
		this.TextBoxTargetV5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV5.Name = "TextBoxTargetV5";
		this.TextBoxTargetV5.ReadOnly = true;
		this.TextBoxTargetV5.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV5.TabIndex = 113;
		this.TextBoxTargetV5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxStatus5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus5.Location = new System.Drawing.Point(560, 619);
		this.TextBoxStatus5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus5.Name = "TextBoxStatus5";
		this.TextBoxStatus5.ReadOnly = true;
		this.TextBoxStatus5.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus5.TabIndex = 112;
		this.Label50.AutoSize = true;
		this.Label50.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label50.Location = new System.Drawing.Point(815, 674);
		this.Label50.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label50.Name = "Label50";
		this.Label50.Size = new System.Drawing.Size(69, 15);
		this.Label50.TabIndex = 111;
		this.Label50.Text = "Time(m:s)";
		this.Label50.UseWaitCursor = true;
		this.Label49.AutoSize = true;
		this.Label49.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label49.Location = new System.Drawing.Point(661, 672);
		this.Label49.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label49.Name = "Label49";
		this.Label49.Size = new System.Drawing.Size(74, 15);
		this.Label49.TabIndex = 110;
		this.Label49.Text = "Monitor(A)";
		this.Label49.UseWaitCursor = true;
		this.Label48.AutoSize = true;
		this.Label48.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label48.Location = new System.Drawing.Point(504, 672);
		this.Label48.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label48.Name = "Label48";
		this.Label48.Size = new System.Drawing.Size(74, 15);
		this.Label48.TabIndex = 109;
		this.Label48.Text = "Monitor(V)";
		this.Label48.UseWaitCursor = true;
		this.Label47.AutoSize = true;
		this.Label47.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label47.Location = new System.Drawing.Point(736, 648);
		this.Label47.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label47.Name = "Label47";
		this.Label47.Size = new System.Drawing.Size(49, 15);
		this.Label47.TabIndex = 108;
		this.Label47.Text = "LotNo.";
		this.Label47.UseWaitCursor = true;
		this.Label46.AutoSize = true;
		this.Label46.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label46.Location = new System.Drawing.Point(505, 648);
		this.Label46.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label46.Name = "Label46";
		this.Label46.Size = new System.Drawing.Size(34, 15);
		this.Label46.TabIndex = 107;
		this.Label46.Text = "P/N";
		this.Label46.UseWaitCursor = true;
		this.Label45.AutoSize = true;
		this.Label45.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label45.Location = new System.Drawing.Point(807, 625);
		this.Label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label45.Name = "Label45";
		this.Label45.Size = new System.Drawing.Size(61, 15);
		this.Label45.TabIndex = 106;
		this.Label45.Text = "Term(m)";
		this.Label45.UseWaitCursor = true;
		this.Label44.AutoSize = true;
		this.Label44.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label44.Location = new System.Drawing.Point(644, 625);
		this.Label44.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label44.Name = "Label44";
		this.Label44.Size = new System.Drawing.Size(67, 15);
		this.Label44.TabIndex = 105;
		this.Label44.Text = "Target(V)";
		this.Label44.UseWaitCursor = true;
		this.Label43.AutoSize = true;
		this.Label43.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label43.Location = new System.Drawing.Point(505, 624);
		this.Label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label43.Name = "Label43";
		this.Label43.Size = new System.Drawing.Size(48, 15);
		this.Label43.TabIndex = 104;
		this.Label43.Text = "Status";
		this.Label43.UseWaitCursor = true;
		this.TextBoxMonitorA6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorA6.Location = new System.Drawing.Point(1220, 669);
		this.TextBoxMonitorA6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorA6.Name = "TextBoxMonitorA6";
		this.TextBoxMonitorA6.ReadOnly = true;
		this.TextBoxMonitorA6.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorA6.TabIndex = 134;
		this.TextBoxMonitorA6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxMonitorV6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxMonitorV6.Location = new System.Drawing.Point(1068, 669);
		this.TextBoxMonitorV6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxMonitorV6.Name = "TextBoxMonitorV6";
		this.TextBoxMonitorV6.ReadOnly = true;
		this.TextBoxMonitorV6.Size = new System.Drawing.Size(59, 21);
		this.TextBoxMonitorV6.TabIndex = 133;
		this.TextBoxMonitorV6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxLotNo6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxLotNo6.Location = new System.Drawing.Point(1273, 644);
		this.TextBoxLotNo6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxLotNo6.Name = "TextBoxLotNo6";
		this.TextBoxLotNo6.ReadOnly = true;
		this.TextBoxLotNo6.Size = new System.Drawing.Size(155, 21);
		this.TextBoxLotNo6.TabIndex = 132;
		this.TextBoxPN6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxPN6.Location = new System.Drawing.Point(1036, 644);
		this.TextBoxPN6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxPN6.Name = "TextBoxPN6";
		this.TextBoxPN6.ReadOnly = true;
		this.TextBoxPN6.Size = new System.Drawing.Size(155, 21);
		this.TextBoxPN6.TabIndex = 131;
		this.TextBoxTerm6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTerm6.Location = new System.Drawing.Point(1355, 619);
		this.TextBoxTerm6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTerm6.Name = "TextBoxTerm6";
		this.TextBoxTerm6.ReadOnly = true;
		this.TextBoxTerm6.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTerm6.TabIndex = 130;
		this.TextBoxTerm6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxTargetV6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTargetV6.Location = new System.Drawing.Point(1195, 619);
		this.TextBoxTargetV6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTargetV6.Name = "TextBoxTargetV6";
		this.TextBoxTargetV6.ReadOnly = true;
		this.TextBoxTargetV6.Size = new System.Drawing.Size(73, 21);
		this.TextBoxTargetV6.TabIndex = 129;
		this.TextBoxTargetV6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TextBoxStatus6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus6.Location = new System.Drawing.Point(1036, 619);
		this.TextBoxStatus6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus6.Name = "TextBoxStatus6";
		this.TextBoxStatus6.ReadOnly = true;
		this.TextBoxStatus6.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus6.TabIndex = 128;
		this.Label60.AutoSize = true;
		this.Label60.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label60.Location = new System.Drawing.Point(1291, 674);
		this.Label60.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label60.Name = "Label60";
		this.Label60.Size = new System.Drawing.Size(69, 15);
		this.Label60.TabIndex = 127;
		this.Label60.Text = "Time(m:s)";
		this.Label60.UseWaitCursor = true;
		this.Label59.AutoSize = true;
		this.Label59.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label59.Location = new System.Drawing.Point(1137, 672);
		this.Label59.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label59.Name = "Label59";
		this.Label59.Size = new System.Drawing.Size(74, 15);
		this.Label59.TabIndex = 126;
		this.Label59.Text = "Monitor(A)";
		this.Label59.UseWaitCursor = true;
		this.Label58.AutoSize = true;
		this.Label58.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label58.Location = new System.Drawing.Point(980, 672);
		this.Label58.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label58.Name = "Label58";
		this.Label58.Size = new System.Drawing.Size(74, 15);
		this.Label58.TabIndex = 125;
		this.Label58.Text = "Monitor(V)";
		this.Label58.UseWaitCursor = true;
		this.Label57.AutoSize = true;
		this.Label57.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label57.Location = new System.Drawing.Point(1212, 648);
		this.Label57.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label57.Name = "Label57";
		this.Label57.Size = new System.Drawing.Size(49, 15);
		this.Label57.TabIndex = 124;
		this.Label57.Text = "LotNo.";
		this.Label57.UseWaitCursor = true;
		this.Label56.AutoSize = true;
		this.Label56.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label56.Location = new System.Drawing.Point(981, 648);
		this.Label56.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label56.Name = "Label56";
		this.Label56.Size = new System.Drawing.Size(34, 15);
		this.Label56.TabIndex = 123;
		this.Label56.Text = "P/N";
		this.Label56.UseWaitCursor = true;
		this.Label55.AutoSize = true;
		this.Label55.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label55.Location = new System.Drawing.Point(1283, 625);
		this.Label55.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label55.Name = "Label55";
		this.Label55.Size = new System.Drawing.Size(61, 15);
		this.Label55.TabIndex = 122;
		this.Label55.Text = "Term(m)";
		this.Label55.UseWaitCursor = true;
		this.Label54.AutoSize = true;
		this.Label54.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label54.Location = new System.Drawing.Point(1120, 625);
		this.Label54.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label54.Name = "Label54";
		this.Label54.Size = new System.Drawing.Size(67, 15);
		this.Label54.TabIndex = 121;
		this.Label54.Text = "Target(V)";
		this.Label54.UseWaitCursor = true;
		this.Label53.AutoSize = true;
		this.Label53.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label53.Location = new System.Drawing.Point(981, 624);
		this.Label53.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label53.Name = "Label53";
		this.Label53.Size = new System.Drawing.Size(48, 15);
		this.Label53.TabIndex = 120;
		this.Label53.Text = "Status";
		this.Label53.UseWaitCursor = true;
		this.ContextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.ContextMenuStrip1.Name = "ContextMenuStrip1";
		this.ContextMenuStrip1.Size = new System.Drawing.Size(61, 4);
		this.TextBoxStatus1.BackColor = System.Drawing.SystemColors.Window;
		this.TextBoxStatus1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxStatus1.Location = new System.Drawing.Point(87, 266);
		this.TextBoxStatus1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxStatus1.Name = "TextBoxStatus1";
		this.TextBoxStatus1.ReadOnly = true;
		this.TextBoxStatus1.Size = new System.Drawing.Size(73, 21);
		this.TextBoxStatus1.TabIndex = 138;
		this.TextBoxTimeS1.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS1.Location = new System.Drawing.Point(453, 316);
		this.TextBoxTimeS1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS1.Name = "TextBoxTimeS1";
		this.TextBoxTimeS1.ReadOnly = true;
		this.TextBoxTimeS1.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS1.TabIndex = 139;
		this.Label61.AutoSize = true;
		this.Label61.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label61.Location = new System.Drawing.Point(435, 324);
		this.Label61.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label61.Name = "Label61";
		this.Label61.Size = new System.Drawing.Size(18, 15);
		this.Label61.TabIndex = 140;
		this.Label61.Text = "m";
		this.Label61.UseWaitCursor = true;
		this.Label62.AutoSize = true;
		this.Label62.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label62.Location = new System.Drawing.Point(479, 324);
		this.Label62.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label62.Name = "Label62";
		this.Label62.Size = new System.Drawing.Size(14, 15);
		this.Label62.TabIndex = 141;
		this.Label62.Text = "s";
		this.Label62.UseWaitCursor = true;
		this.Button2.Font = new System.Drawing.Font("MS UI Gothic", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.Button2.Location = new System.Drawing.Point(204, 715);
		this.Button2.Margin = new System.Windows.Forms.Padding(4);
		this.Button2.Name = "Button2";
		this.Button2.Size = new System.Drawing.Size(179, 38);
		this.Button2.TabIndex = 142;
		this.Button2.Text = "QR Setting";
		this.Button2.UseVisualStyleBackColor = true;
		this.TextBoxDT1.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT1.Location = new System.Drawing.Point(143, 341);
		this.TextBoxDT1.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT1.Name = "TextBoxDT1";
		this.TextBoxDT1.ReadOnly = true;
		this.TextBoxDT1.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT1.TabIndex = 143;
		this.Label63.AutoSize = true;
		this.Label63.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label63.Location = new System.Drawing.Point(31, 344);
		this.Label63.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label63.Name = "Label63";
		this.Label63.Size = new System.Drawing.Size(99, 15);
		this.Label63.TabIndex = 144;
		this.Label63.Text = "StartDateTime";
		this.Label63.UseWaitCursor = true;
		this.TextBoxDT2.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT2.Location = new System.Drawing.Point(640, 341);
		this.TextBoxDT2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT2.Name = "TextBoxDT2";
		this.TextBoxDT2.ReadOnly = true;
		this.TextBoxDT2.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT2.TabIndex = 145;
		this.Label64.AutoSize = true;
		this.Label64.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label64.Location = new System.Drawing.Point(508, 345);
		this.Label64.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label64.Name = "Label64";
		this.Label64.Size = new System.Drawing.Size(99, 15);
		this.Label64.TabIndex = 146;
		this.Label64.Text = "StartDateTime";
		this.Label64.UseWaitCursor = true;
		this.Label65.AutoSize = true;
		this.Label65.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label65.Location = new System.Drawing.Point(984, 345);
		this.Label65.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label65.Name = "Label65";
		this.Label65.Size = new System.Drawing.Size(99, 15);
		this.Label65.TabIndex = 147;
		this.Label65.Text = "StartDateTime";
		this.Label65.UseWaitCursor = true;
		this.Label66.AutoSize = true;
		this.Label66.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label66.Location = new System.Drawing.Point(32, 695);
		this.Label66.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label66.Name = "Label66";
		this.Label66.Size = new System.Drawing.Size(99, 15);
		this.Label66.TabIndex = 148;
		this.Label66.Text = "StartDateTime";
		this.Label66.UseWaitCursor = true;
		this.Label67.AutoSize = true;
		this.Label67.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label67.Location = new System.Drawing.Point(504, 695);
		this.Label67.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label67.Name = "Label67";
		this.Label67.Size = new System.Drawing.Size(99, 15);
		this.Label67.TabIndex = 149;
		this.Label67.Text = "StartDateTime";
		this.Label67.UseWaitCursor = true;
		this.Label68.AutoSize = true;
		this.Label68.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label68.Location = new System.Drawing.Point(980, 695);
		this.Label68.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label68.Name = "Label68";
		this.Label68.Size = new System.Drawing.Size(99, 15);
		this.Label68.TabIndex = 150;
		this.Label68.Text = "StartDateTime";
		this.Label68.UseWaitCursor = true;
		this.TextBoxDT3.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT3.Location = new System.Drawing.Point(1097, 341);
		this.TextBoxDT3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT3.Name = "TextBoxDT3";
		this.TextBoxDT3.ReadOnly = true;
		this.TextBoxDT3.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT3.TabIndex = 151;
		this.TextBoxDT6.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT6.Location = new System.Drawing.Point(1093, 695);
		this.TextBoxDT6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT6.Name = "TextBoxDT6";
		this.TextBoxDT6.ReadOnly = true;
		this.TextBoxDT6.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT6.TabIndex = 152;
		this.TextBoxDT4.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT4.Location = new System.Drawing.Point(145, 695);
		this.TextBoxDT4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT4.Name = "TextBoxDT4";
		this.TextBoxDT4.ReadOnly = true;
		this.TextBoxDT4.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT4.TabIndex = 152;
		this.TextBoxDT5.Font = new System.Drawing.Font("MS UI Gothic", 6f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxDT5.Location = new System.Drawing.Point(617, 694);
		this.TextBoxDT5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxDT5.Name = "TextBoxDT5";
		this.TextBoxDT5.ReadOnly = true;
		this.TextBoxDT5.Size = new System.Drawing.Size(155, 17);
		this.TextBoxDT5.TabIndex = 153;
		this.StartFlg1.AutoSize = true;
		this.StartFlg1.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg1.Location = new System.Drawing.Point(415, 15);
		this.StartFlg1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg1.Name = "StartFlg1";
		this.StartFlg1.Size = new System.Drawing.Size(52, 15);
		this.StartFlg1.TabIndex = 154;
		this.StartFlg1.Text = "Disable";
		this.StartFlg1.UseWaitCursor = true;
		this.StartFlg2.AutoSize = true;
		this.StartFlg2.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg2.Location = new System.Drawing.Point(893, 15);
		this.StartFlg2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg2.Name = "StartFlg2";
		this.StartFlg2.Size = new System.Drawing.Size(52, 15);
		this.StartFlg2.TabIndex = 155;
		this.StartFlg2.Text = "Disable";
		this.StartFlg2.UseWaitCursor = true;
		this.StartFlg3.AutoSize = true;
		this.StartFlg3.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg3.Location = new System.Drawing.Point(1375, 15);
		this.StartFlg3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg3.Name = "StartFlg3";
		this.StartFlg3.Size = new System.Drawing.Size(52, 15);
		this.StartFlg3.TabIndex = 156;
		this.StartFlg3.Text = "Disable";
		this.StartFlg3.UseWaitCursor = true;
		this.StartFlg4.AutoSize = true;
		this.StartFlg4.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg4.Location = new System.Drawing.Point(419, 370);
		this.StartFlg4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg4.Name = "StartFlg4";
		this.StartFlg4.Size = new System.Drawing.Size(52, 15);
		this.StartFlg4.TabIndex = 157;
		this.StartFlg4.Text = "Disable";
		this.StartFlg4.UseWaitCursor = true;
		this.StartFlg5.AutoSize = true;
		this.StartFlg5.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg5.Location = new System.Drawing.Point(895, 369);
		this.StartFlg5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg5.Name = "StartFlg5";
		this.StartFlg5.Size = new System.Drawing.Size(52, 15);
		this.StartFlg5.TabIndex = 158;
		this.StartFlg5.Text = "Disable";
		this.StartFlg5.UseWaitCursor = true;
		this.StartFlg6.AutoSize = true;
		this.StartFlg6.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.StartFlg6.Location = new System.Drawing.Point(1369, 369);
		this.StartFlg6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.StartFlg6.Name = "StartFlg6";
		this.StartFlg6.Size = new System.Drawing.Size(52, 15);
		this.StartFlg6.TabIndex = 159;
		this.StartFlg6.Text = "Disable";
		this.StartFlg6.UseWaitCursor = true;
		this.Label69.AutoSize = true;
		this.Label69.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label69.Location = new System.Drawing.Point(961, 324);
		this.Label69.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label69.Name = "Label69";
		this.Label69.Size = new System.Drawing.Size(14, 15);
		this.Label69.TabIndex = 163;
		this.Label69.Text = "s";
		this.Label69.UseWaitCursor = true;
		this.Label70.AutoSize = true;
		this.Label70.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label70.Location = new System.Drawing.Point(917, 324);
		this.Label70.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label70.Name = "Label70";
		this.Label70.Size = new System.Drawing.Size(18, 15);
		this.Label70.TabIndex = 162;
		this.Label70.Text = "m";
		this.Label70.UseWaitCursor = true;
		this.TextBoxTimeS2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS2.Location = new System.Drawing.Point(936, 316);
		this.TextBoxTimeS2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS2.Name = "TextBoxTimeS2";
		this.TextBoxTimeS2.ReadOnly = true;
		this.TextBoxTimeS2.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS2.TabIndex = 161;
		this.TextBoxTimeM2.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM2.Location = new System.Drawing.Point(892, 316);
		this.TextBoxTimeM2.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM2.Name = "TextBoxTimeM2";
		this.TextBoxTimeM2.ReadOnly = true;
		this.TextBoxTimeM2.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM2.TabIndex = 160;
		this.Label71.AutoSize = true;
		this.Label71.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label71.Location = new System.Drawing.Point(1437, 324);
		this.Label71.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label71.Name = "Label71";
		this.Label71.Size = new System.Drawing.Size(14, 15);
		this.Label71.TabIndex = 167;
		this.Label71.Text = "s";
		this.Label71.UseWaitCursor = true;
		this.Label72.AutoSize = true;
		this.Label72.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label72.Location = new System.Drawing.Point(1393, 324);
		this.Label72.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label72.Name = "Label72";
		this.Label72.Size = new System.Drawing.Size(18, 15);
		this.Label72.TabIndex = 166;
		this.Label72.Text = "m";
		this.Label72.UseWaitCursor = true;
		this.TextBoxTimeS3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS3.Location = new System.Drawing.Point(1412, 316);
		this.TextBoxTimeS3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS3.Name = "TextBoxTimeS3";
		this.TextBoxTimeS3.ReadOnly = true;
		this.TextBoxTimeS3.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS3.TabIndex = 165;
		this.TextBoxTimeM3.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM3.Location = new System.Drawing.Point(1368, 316);
		this.TextBoxTimeM3.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM3.Name = "TextBoxTimeM3";
		this.TextBoxTimeM3.ReadOnly = true;
		this.TextBoxTimeM3.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM3.TabIndex = 164;
		this.Label73.AutoSize = true;
		this.Label73.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label73.Location = new System.Drawing.Point(487, 676);
		this.Label73.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label73.Name = "Label73";
		this.Label73.Size = new System.Drawing.Size(14, 15);
		this.Label73.TabIndex = 171;
		this.Label73.Text = "s";
		this.Label73.UseWaitCursor = true;
		this.Label74.AutoSize = true;
		this.Label74.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label74.Location = new System.Drawing.Point(443, 676);
		this.Label74.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label74.Name = "Label74";
		this.Label74.Size = new System.Drawing.Size(18, 15);
		this.Label74.TabIndex = 170;
		this.Label74.Text = "m";
		this.Label74.UseWaitCursor = true;
		this.TextBoxTimeS4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS4.Location = new System.Drawing.Point(461, 669);
		this.TextBoxTimeS4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS4.Name = "TextBoxTimeS4";
		this.TextBoxTimeS4.ReadOnly = true;
		this.TextBoxTimeS4.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS4.TabIndex = 169;
		this.TextBoxTimeM4.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM4.Location = new System.Drawing.Point(417, 669);
		this.TextBoxTimeM4.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM4.Name = "TextBoxTimeM4";
		this.TextBoxTimeM4.ReadOnly = true;
		this.TextBoxTimeM4.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM4.TabIndex = 168;
		this.Label75.AutoSize = true;
		this.Label75.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label75.Location = new System.Drawing.Point(961, 678);
		this.Label75.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label75.Name = "Label75";
		this.Label75.Size = new System.Drawing.Size(14, 15);
		this.Label75.TabIndex = 175;
		this.Label75.Text = "s";
		this.Label75.UseWaitCursor = true;
		this.Label76.AutoSize = true;
		this.Label76.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label76.Location = new System.Drawing.Point(917, 678);
		this.Label76.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label76.Name = "Label76";
		this.Label76.Size = new System.Drawing.Size(18, 15);
		this.Label76.TabIndex = 174;
		this.Label76.Text = "m";
		this.Label76.UseWaitCursor = true;
		this.TextBoxTimeS5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS5.Location = new System.Drawing.Point(936, 670);
		this.TextBoxTimeS5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS5.Name = "TextBoxTimeS5";
		this.TextBoxTimeS5.ReadOnly = true;
		this.TextBoxTimeS5.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS5.TabIndex = 173;
		this.TextBoxTimeM5.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM5.Location = new System.Drawing.Point(892, 670);
		this.TextBoxTimeM5.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM5.Name = "TextBoxTimeM5";
		this.TextBoxTimeM5.ReadOnly = true;
		this.TextBoxTimeM5.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM5.TabIndex = 172;
		this.Label77.AutoSize = true;
		this.Label77.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label77.Location = new System.Drawing.Point(1437, 678);
		this.Label77.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label77.Name = "Label77";
		this.Label77.Size = new System.Drawing.Size(14, 15);
		this.Label77.TabIndex = 179;
		this.Label77.Text = "s";
		this.Label77.UseWaitCursor = true;
		this.Label78.AutoSize = true;
		this.Label78.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Label78.Location = new System.Drawing.Point(1393, 678);
		this.Label78.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.Label78.Name = "Label78";
		this.Label78.Size = new System.Drawing.Size(18, 15);
		this.Label78.TabIndex = 178;
		this.Label78.Text = "m";
		this.Label78.UseWaitCursor = true;
		this.TextBoxTimeS6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeS6.Location = new System.Drawing.Point(1412, 670);
		this.TextBoxTimeS6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeS6.Name = "TextBoxTimeS6";
		this.TextBoxTimeS6.ReadOnly = true;
		this.TextBoxTimeS6.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeS6.TabIndex = 177;
		this.TextBoxTimeM6.Font = new System.Drawing.Font("MS UI Gothic", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.TextBoxTimeM6.Location = new System.Drawing.Point(1368, 670);
		this.TextBoxTimeM6.Margin = new System.Windows.Forms.Padding(4);
		this.TextBoxTimeM6.Name = "TextBoxTimeM6";
		this.TextBoxTimeM6.ReadOnly = true;
		this.TextBoxTimeM6.Size = new System.Drawing.Size(24, 21);
		this.TextBoxTimeM6.TabIndex = 176;
		this.LabelMachineMode.AutoSize = true;
		this.LabelMachineMode.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.LabelMachineMode.Font = new System.Drawing.Font("MS UI Gothic", 21.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.LabelMachineMode.Location = new System.Drawing.Point(1024, 724);
		this.LabelMachineMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.LabelMachineMode.Name = "LabelMachineMode";
		this.LabelMachineMode.Size = new System.Drawing.Size(267, 37);
		this.LabelMachineMode.TabIndex = 180;
		this.LabelMachineMode.Text = "MANUAL MODE";
		this.LabelMachineMode.UseWaitCursor = true;
		this.Chart2.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea2.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea2.AxisX.Interval = 2.5;
		chartArea2.AxisX.IsLabelAutoFit = false;
		chartArea2.AxisX.Maximum = 15.0;
		chartArea2.AxisX.Minimum = 0.0;
		chartArea2.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea2.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea2.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea2.AxisX2.IsLabelAutoFit = false;
		chartArea2.AxisX2.Maximum = 150.0;
		chartArea2.AxisX2.Minimum = 0.0;
		chartArea2.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea2.AxisY.Interval = 30.0;
		chartArea2.AxisY.IsLabelAutoFit = false;
		chartArea2.AxisY.Maximum = 150.0;
		chartArea2.AxisY.Minimum = 0.0;
		chartArea2.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea2.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea2.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea2.AxisY2.Interval = 5.0;
		chartArea2.AxisY2.IsLabelAutoFit = false;
		chartArea2.AxisY2.Maximum = 25.0;
		chartArea2.AxisY2.Minimum = 0.0;
		chartArea2.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea2.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea2.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea2.InnerPlotPosition.Auto = false;
		chartArea2.InnerPlotPosition.Height = 81.77267f;
		chartArea2.InnerPlotPosition.Width = 82.03647f;
		chartArea2.InnerPlotPosition.X = 10.09878f;
		chartArea2.InnerPlotPosition.Y = 4.53178f;
		chartArea2.Name = "ChartArea1";
		this.Chart2.ChartAreas.Add(chartArea2);
		this.Chart2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend2.Enabled = false;
		legend2.Name = "Legend1";
		this.Chart2.Legends.Add(legend2);
		this.Chart2.Location = new System.Drawing.Point(493, 10);
		this.Chart2.Margin = new System.Windows.Forms.Padding(4);
		this.Chart2.Name = "Chart2";
		this.Chart2.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart2.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series3.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series3.ChartArea = "ChartArea1";
		series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series3.Legend = "Legend1";
		series3.Name = "Series1";
		series4.ChartArea = "ChartArea1";
		series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series4.Legend = "Legend1";
		series4.Name = "Series2";
		series4.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart2.Series.Add(series3);
		this.Chart2.Series.Add(series4);
		this.Chart2.Size = new System.Drawing.Size(468, 255);
		this.Chart2.TabIndex = 181;
		this.Chart2.Text = "Chart2";
		title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title2.Name = "Title1";
		title2.Text = "No2 Charge Volt / Current Graph";
		this.Chart2.Titles.Add(title2);
		this.Chart3.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea3.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea3.AxisX.Interval = 2.5;
		chartArea3.AxisX.IsLabelAutoFit = false;
		chartArea3.AxisX.Maximum = 15.0;
		chartArea3.AxisX.Minimum = 0.0;
		chartArea3.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea3.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea3.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea3.AxisX2.IsLabelAutoFit = false;
		chartArea3.AxisX2.Maximum = 150.0;
		chartArea3.AxisX2.Minimum = 0.0;
		chartArea3.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea3.AxisY.Interval = 30.0;
		chartArea3.AxisY.IsLabelAutoFit = false;
		chartArea3.AxisY.Maximum = 150.0;
		chartArea3.AxisY.Minimum = 0.0;
		chartArea3.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea3.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea3.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea3.AxisY2.Interval = 5.0;
		chartArea3.AxisY2.IsLabelAutoFit = false;
		chartArea3.AxisY2.Maximum = 25.0;
		chartArea3.AxisY2.Minimum = 0.0;
		chartArea3.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea3.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea3.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea3.InnerPlotPosition.Auto = false;
		chartArea3.InnerPlotPosition.Height = 81.77267f;
		chartArea3.InnerPlotPosition.Width = 82.03647f;
		chartArea3.InnerPlotPosition.X = 10.09878f;
		chartArea3.InnerPlotPosition.Y = 4.53178f;
		chartArea3.Name = "ChartArea1";
		this.Chart3.ChartAreas.Add(chartArea3);
		this.Chart3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend3.Enabled = false;
		legend3.Name = "Legend1";
		this.Chart3.Legends.Add(legend3);
		this.Chart3.Location = new System.Drawing.Point(971, 10);
		this.Chart3.Margin = new System.Windows.Forms.Padding(4);
		this.Chart3.Name = "Chart3";
		this.Chart3.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart3.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series5.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series5.ChartArea = "ChartArea1";
		series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series5.Legend = "Legend1";
		series5.Name = "Series1";
		series6.ChartArea = "ChartArea1";
		series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series6.Legend = "Legend1";
		series6.Name = "Series2";
		series6.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart3.Series.Add(series5);
		this.Chart3.Series.Add(series6);
		this.Chart3.Size = new System.Drawing.Size(468, 255);
		this.Chart3.TabIndex = 182;
		this.Chart3.Text = "Chart3";
		title3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title3.Name = "Title1";
		title3.Text = "No3 Charge Volt / Current Graph";
		this.Chart3.Titles.Add(title3);
		this.Chart4.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea4.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea4.AxisX.Interval = 2.5;
		chartArea4.AxisX.IsLabelAutoFit = false;
		chartArea4.AxisX.Maximum = 15.0;
		chartArea4.AxisX.Minimum = 0.0;
		chartArea4.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea4.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea4.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea4.AxisX2.IsLabelAutoFit = false;
		chartArea4.AxisX2.Maximum = 150.0;
		chartArea4.AxisX2.Minimum = 0.0;
		chartArea4.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea4.AxisY.Interval = 30.0;
		chartArea4.AxisY.IsLabelAutoFit = false;
		chartArea4.AxisY.Maximum = 150.0;
		chartArea4.AxisY.Minimum = 0.0;
		chartArea4.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea4.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea4.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea4.AxisY2.Interval = 5.0;
		chartArea4.AxisY2.IsLabelAutoFit = false;
		chartArea4.AxisY2.Maximum = 25.0;
		chartArea4.AxisY2.Minimum = 0.0;
		chartArea4.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea4.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea4.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea4.InnerPlotPosition.Auto = false;
		chartArea4.InnerPlotPosition.Height = 81.77267f;
		chartArea4.InnerPlotPosition.Width = 82.03647f;
		chartArea4.InnerPlotPosition.X = 10.09878f;
		chartArea4.InnerPlotPosition.Y = 4.53178f;
		chartArea4.Name = "ChartArea1";
		this.Chart4.ChartAreas.Add(chartArea4);
		this.Chart4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend4.Enabled = false;
		legend4.Name = "Legend1";
		this.Chart4.Legends.Add(legend4);
		this.Chart4.Location = new System.Drawing.Point(17, 362);
		this.Chart4.Margin = new System.Windows.Forms.Padding(4);
		this.Chart4.Name = "Chart4";
		this.Chart4.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart4.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series7.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series7.ChartArea = "ChartArea1";
		series7.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series7.Legend = "Legend1";
		series7.Name = "Series1";
		series8.ChartArea = "ChartArea1";
		series8.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series8.Legend = "Legend1";
		series8.Name = "Series2";
		series8.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart4.Series.Add(series7);
		this.Chart4.Series.Add(series8);
		this.Chart4.Size = new System.Drawing.Size(468, 255);
		this.Chart4.TabIndex = 183;
		this.Chart4.Text = "Chart4";
		title4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title4.Name = "Title1";
		title4.Text = "No4 Charge Volt / Current Graph";
		this.Chart4.Titles.Add(title4);
		this.Chart5.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea5.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea5.AxisX.Interval = 2.5;
		chartArea5.AxisX.IsLabelAutoFit = false;
		chartArea5.AxisX.Maximum = 15.0;
		chartArea5.AxisX.Minimum = 0.0;
		chartArea5.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea5.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea5.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea5.AxisX2.IsLabelAutoFit = false;
		chartArea5.AxisX2.Maximum = 150.0;
		chartArea5.AxisX2.Minimum = 0.0;
		chartArea5.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea5.AxisY.Interval = 30.0;
		chartArea5.AxisY.IsLabelAutoFit = false;
		chartArea5.AxisY.Maximum = 150.0;
		chartArea5.AxisY.Minimum = 0.0;
		chartArea5.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea5.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea5.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea5.AxisY2.Interval = 5.0;
		chartArea5.AxisY2.IsLabelAutoFit = false;
		chartArea5.AxisY2.Maximum = 25.0;
		chartArea5.AxisY2.Minimum = 0.0;
		chartArea5.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea5.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea5.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea5.InnerPlotPosition.Auto = false;
		chartArea5.InnerPlotPosition.Height = 81.77267f;
		chartArea5.InnerPlotPosition.Width = 82.03647f;
		chartArea5.InnerPlotPosition.X = 10.09878f;
		chartArea5.InnerPlotPosition.Y = 4.53178f;
		chartArea5.Name = "ChartArea1";
		this.Chart5.ChartAreas.Add(chartArea5);
		this.Chart5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend5.Enabled = false;
		legend5.Name = "Legend1";
		this.Chart5.Legends.Add(legend5);
		this.Chart5.Location = new System.Drawing.Point(493, 362);
		this.Chart5.Margin = new System.Windows.Forms.Padding(4);
		this.Chart5.Name = "Chart5";
		this.Chart5.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart5.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series9.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series9.ChartArea = "ChartArea1";
		series9.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series9.Legend = "Legend1";
		series9.Name = "Series1";
		series10.ChartArea = "ChartArea1";
		series10.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series10.Legend = "Legend1";
		series10.Name = "Series2";
		series10.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart5.Series.Add(series9);
		this.Chart5.Series.Add(series10);
		this.Chart5.Size = new System.Drawing.Size(468, 255);
		this.Chart5.TabIndex = 184;
		this.Chart5.Text = "Chart5";
		title5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title5.Name = "Title1";
		title5.Text = "No5 Charge Volt / Current Graph";
		this.Chart5.Titles.Add(title5);
		this.Chart6.BackColor = System.Drawing.Color.LightSlateGray;
		chartArea6.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea6.AxisX.Interval = 2.5;
		chartArea6.AxisX.IsLabelAutoFit = false;
		chartArea6.AxisX.Maximum = 15.0;
		chartArea6.AxisX.Minimum = 0.0;
		chartArea6.AxisX.MinorTickMark.Interval = double.NaN;
		chartArea6.AxisX.MinorTickMark.IntervalOffset = double.NaN;
		chartArea6.AxisX.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.AxisX.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea6.AxisX2.IsLabelAutoFit = false;
		chartArea6.AxisX2.Maximum = 150.0;
		chartArea6.AxisX2.Minimum = 0.0;
		chartArea6.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea6.AxisY.Interval = 30.0;
		chartArea6.AxisY.IsLabelAutoFit = false;
		chartArea6.AxisY.Maximum = 150.0;
		chartArea6.AxisY.Minimum = 0.0;
		chartArea6.AxisY.MinorTickMark.Interval = double.NaN;
		chartArea6.AxisY.MinorTickMark.IntervalOffset = double.NaN;
		chartArea6.AxisY.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.AxisY.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
		chartArea6.AxisY2.Interval = 5.0;
		chartArea6.AxisY2.IsLabelAutoFit = false;
		chartArea6.AxisY2.Maximum = 25.0;
		chartArea6.AxisY2.Minimum = 0.0;
		chartArea6.AxisY2.MinorTickMark.Interval = double.NaN;
		chartArea6.AxisY2.MinorTickMark.IntervalOffset = double.NaN;
		chartArea6.AxisY2.MinorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.AxisY2.MinorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.NotSet;
		chartArea6.InnerPlotPosition.Auto = false;
		chartArea6.InnerPlotPosition.Height = 81.77267f;
		chartArea6.InnerPlotPosition.Width = 82.03647f;
		chartArea6.InnerPlotPosition.X = 10.09878f;
		chartArea6.InnerPlotPosition.Y = 4.53178f;
		chartArea6.Name = "ChartArea1";
		this.Chart6.ChartAreas.Add(chartArea6);
		this.Chart6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		legend6.Enabled = false;
		legend6.Name = "Legend1";
		this.Chart6.Legends.Add(legend6);
		this.Chart6.Location = new System.Drawing.Point(971, 362);
		this.Chart6.Margin = new System.Windows.Forms.Padding(4);
		this.Chart6.Name = "Chart6";
		this.Chart6.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
		this.Chart6.PaletteCustomColors = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Red,
			System.Drawing.Color.Blue
		};
		series11.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
		series11.ChartArea = "ChartArea1";
		series11.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series11.Legend = "Legend1";
		series11.Name = "Series1";
		series12.ChartArea = "ChartArea1";
		series12.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
		series12.Legend = "Legend1";
		series12.Name = "Series2";
		series12.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
		this.Chart6.Series.Add(series11);
		this.Chart6.Series.Add(series12);
		this.Chart6.Size = new System.Drawing.Size(468, 255);
		this.Chart6.TabIndex = 185;
		this.Chart6.Text = "Chart6";
		title6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		title6.Name = "Title1";
		title6.Text = "No6 Charge Volt / Current Graph";
		this.Chart6.Titles.Add(title6);
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1467, 768);
		base.Controls.Add(this.LabelMachineMode);
		base.Controls.Add(this.Label77);
		base.Controls.Add(this.Label78);
		base.Controls.Add(this.TextBoxTimeS6);
		base.Controls.Add(this.TextBoxTimeM6);
		base.Controls.Add(this.Label75);
		base.Controls.Add(this.Label76);
		base.Controls.Add(this.TextBoxTimeS5);
		base.Controls.Add(this.TextBoxTimeM5);
		base.Controls.Add(this.Label73);
		base.Controls.Add(this.Label74);
		base.Controls.Add(this.TextBoxTimeS4);
		base.Controls.Add(this.TextBoxTimeM4);
		base.Controls.Add(this.Label71);
		base.Controls.Add(this.Label72);
		base.Controls.Add(this.TextBoxTimeS3);
		base.Controls.Add(this.TextBoxTimeM3);
		base.Controls.Add(this.Label69);
		base.Controls.Add(this.Label70);
		base.Controls.Add(this.TextBoxTimeS2);
		base.Controls.Add(this.TextBoxTimeM2);
		base.Controls.Add(this.StartFlg6);
		base.Controls.Add(this.StartFlg5);
		base.Controls.Add(this.StartFlg4);
		base.Controls.Add(this.StartFlg3);
		base.Controls.Add(this.StartFlg2);
		base.Controls.Add(this.StartFlg1);
		base.Controls.Add(this.TextBoxDT5);
		base.Controls.Add(this.TextBoxDT4);
		base.Controls.Add(this.TextBoxDT6);
		base.Controls.Add(this.TextBoxDT3);
		base.Controls.Add(this.Label68);
		base.Controls.Add(this.Label67);
		base.Controls.Add(this.Label66);
		base.Controls.Add(this.Label65);
		base.Controls.Add(this.Label64);
		base.Controls.Add(this.TextBoxDT2);
		base.Controls.Add(this.Label63);
		base.Controls.Add(this.TextBoxDT1);
		base.Controls.Add(this.Button2);
		base.Controls.Add(this.Label62);
		base.Controls.Add(this.Label61);
		base.Controls.Add(this.TextBoxTimeS1);
		base.Controls.Add(this.TextBoxStatus1);
		base.Controls.Add(this.TextBoxMonitorA6);
		base.Controls.Add(this.TextBoxMonitorV6);
		base.Controls.Add(this.TextBoxLotNo6);
		base.Controls.Add(this.TextBoxPN6);
		base.Controls.Add(this.TextBoxTerm6);
		base.Controls.Add(this.TextBoxTargetV6);
		base.Controls.Add(this.TextBoxStatus6);
		base.Controls.Add(this.Label60);
		base.Controls.Add(this.Label59);
		base.Controls.Add(this.Label58);
		base.Controls.Add(this.Label57);
		base.Controls.Add(this.Label56);
		base.Controls.Add(this.Label55);
		base.Controls.Add(this.Label54);
		base.Controls.Add(this.Label53);
		base.Controls.Add(this.TextBoxMonitorA5);
		base.Controls.Add(this.TextBoxMonitorV5);
		base.Controls.Add(this.TextBoxLotNo5);
		base.Controls.Add(this.TextBoxPN5);
		base.Controls.Add(this.TextBoxTerm5);
		base.Controls.Add(this.TextBoxTargetV5);
		base.Controls.Add(this.TextBoxStatus5);
		base.Controls.Add(this.Label50);
		base.Controls.Add(this.Label49);
		base.Controls.Add(this.Label48);
		base.Controls.Add(this.Label47);
		base.Controls.Add(this.Label46);
		base.Controls.Add(this.Label45);
		base.Controls.Add(this.Label44);
		base.Controls.Add(this.Label43);
		base.Controls.Add(this.Label52);
		base.Controls.Add(this.Label51);
		base.Controls.Add(this.Label42);
		base.Controls.Add(this.Label41);
		base.Controls.Add(this.TextBoxMonitorA4);
		base.Controls.Add(this.TextBoxMonitorV4);
		base.Controls.Add(this.TextBoxLotNo4);
		base.Controls.Add(this.TextBoxPN4);
		base.Controls.Add(this.TextBoxTerm4);
		base.Controls.Add(this.TextBoxTargetV4);
		base.Controls.Add(this.TextBoxStatus4);
		base.Controls.Add(this.Label40);
		base.Controls.Add(this.Label39);
		base.Controls.Add(this.Label38);
		base.Controls.Add(this.Label37);
		base.Controls.Add(this.Label36);
		base.Controls.Add(this.Label35);
		base.Controls.Add(this.Label34);
		base.Controls.Add(this.Label33);
		base.Controls.Add(this.Label32);
		base.Controls.Add(this.Label31);
		base.Controls.Add(this.TextBoxMonitorA3);
		base.Controls.Add(this.TextBoxMonitorV3);
		base.Controls.Add(this.TextBoxLotNo3);
		base.Controls.Add(this.TextBoxPN3);
		base.Controls.Add(this.TextBoxTerm3);
		base.Controls.Add(this.TextBoxTargetV3);
		base.Controls.Add(this.TextBoxStatus3);
		base.Controls.Add(this.Label30);
		base.Controls.Add(this.Label29);
		base.Controls.Add(this.Label28);
		base.Controls.Add(this.Label27);
		base.Controls.Add(this.Label26);
		base.Controls.Add(this.Label25);
		base.Controls.Add(this.Label24);
		base.Controls.Add(this.Label23);
		base.Controls.Add(this.Label22);
		base.Controls.Add(this.Label21);
		base.Controls.Add(this.TextBoxMonitorA2);
		base.Controls.Add(this.TextBoxMonitorV2);
		base.Controls.Add(this.TextBoxLotNo2);
		base.Controls.Add(this.TextBoxPN2);
		base.Controls.Add(this.TextBoxTerm2);
		base.Controls.Add(this.TextBoxTargetV2);
		base.Controls.Add(this.TextBoxStatus2);
		base.Controls.Add(this.Label20);
		base.Controls.Add(this.Label19);
		base.Controls.Add(this.Label18);
		base.Controls.Add(this.Label17);
		base.Controls.Add(this.Label16);
		base.Controls.Add(this.Label15);
		base.Controls.Add(this.Label14);
		base.Controls.Add(this.Label13);
		base.Controls.Add(this.Label12);
		base.Controls.Add(this.Label11);
		base.Controls.Add(this.TextBoxTimeM1);
		base.Controls.Add(this.TextBoxMonitorA1);
		base.Controls.Add(this.TextBoxMonitorV1);
		base.Controls.Add(this.TextBoxLotNo1);
		base.Controls.Add(this.TextBoxPN1);
		base.Controls.Add(this.TextBoxTerm1);
		base.Controls.Add(this.TextBoxTargetV1);
		base.Controls.Add(this.Label10);
		base.Controls.Add(this.Label9);
		base.Controls.Add(this.Label8);
		base.Controls.Add(this.Label7);
		base.Controls.Add(this.Label6);
		base.Controls.Add(this.Label5);
		base.Controls.Add(this.Label4);
		base.Controls.Add(this.Label3);
		base.Controls.Add(this.Label2);
		base.Controls.Add(this.Label1);
		base.Controls.Add(this.Chart1);
		base.Controls.Add(this.Button1);
		base.Controls.Add(this.AxDBTriggerManager1);
		base.Controls.Add(this.AxDBDeviceManager1);
		base.Controls.Add(this.AxDBCommManager1);
		base.Controls.Add(this.Chart3);
		base.Controls.Add(this.Chart2);
		base.Controls.Add(this.Chart4);
		base.Controls.Add(this.Chart5);
		base.Controls.Add(this.Chart6);
		this.DoubleBuffered = true;
		base.KeyPreview = true;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "Form1";
		this.Text = resources.GetString("$this.Text");
		((System.ComponentModel.ISupportInitialize)this.AxDBCommManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBDeviceManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AxDBTriggerManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Chart6).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void Log_Create(string Msg, string Series, string Casesize, string Std_cap, string LotNo, string TankNo, string Datetime, bool check = true)
	{
		string actionLogDir = settingClass1.ActionLogDir;
		string text = "";
		DateTime now = DateTime.Now;
		text = ((Operators.CompareString(Series, "", TextCompare: false) != 0) ? (actionLogDir + Series + "\\" + Casesize + "\\" + Std_cap + "\\") : (actionLogDir + "Others\\"));
		if (check && !Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = text + LotNo + "_" + TankNo + "_" + Datetime + ".tmp";
		DateAndTime.Now.ToString("HH:mm");
		int num = 0;
		checked
		{
			do
			{
				try
				{
					StreamWriter streamWriter = ((!File.Exists(text2)) ? new StreamWriter(text2, append: false) : new StreamWriter(text2, append: true));
					string[] array = Msg.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					streamWriter.WriteLine(array[0]);
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					SettingClass.ActionLogSave("Log_Create:ファイル作成時エラー。fileName:" + text2);
					ProjectData.ClearProjectError();
					goto IL_0133;
				}
				break;
				IL_0133:
				num++;
			}
			while (num <= 2);
			DateTime now2 = DateTime.Now;
			Console.WriteLine(now2.Second - now.Second);
			Console.WriteLine(now2.Millisecond - now.Millisecond);
		}
	}

	private void Log_Edit(string Series, string Casesize, string Std_cap, string LotNo, string TankNo, string Datetime, string FinaVF, string FinaCF, string TotalCF)
	{
		string text = "";
		char[] array = new char[1];
		new DBValueConverterExClass();
		string actionLogDir = settingClass1.ActionLogDir;
		actionLogDir = ((Operators.CompareString(Series, "", TextCompare: false) != 0) ? (actionLogDir + Series + "\\" + Casesize + "\\" + Std_cap + "\\") : (actionLogDir + "Others\\"));
		actionLogDir = actionLogDir + LotNo + "_" + TankNo + "_" + Datetime + ".tmp";
		checked
		{
			if (File.Exists(actionLogDir))
			{
				string[] array2 = new string[0];
				int num = 0;
				int num2 = Strings.Len("Lot No,Product Name,Perllet Name,Date Time,PS_No,Target Volt,Patturm,Rising time,Keeping time,Retimes,Final voltage,Final current,Total current");
				try
				{
					FileStream fileStream = new FileStream(actionLogDir, FileMode.Open, FileAccess.Read);
					StreamReader streamReader = new StreamReader(fileStream, Encoding.GetEncoding("SHIFT-JIS"));
					streamReader.ReadLine();
					array[0] = ' ';
					while (array[0] != '\r')
					{
						streamReader.ReadBlock(array, 0, 1);
						if (array[0] != '\r')
						{
							text += Conversions.ToString(array[0]);
							num++;
						}
					}
					array2 = text.Split(new char[1] { ',' }, StringSplitOptions.None);
					streamReader.Close();
					fileStream.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					SettingClass.ActionLogSave("Log_Edit:ファイルRead時エラー。pathName:" + actionLogDir);
					ProjectData.ClearProjectError();
					return;
				}
				if (array2.Length < 13)
				{
					return;
				}
				array2[10] = Strings.Right("          " + FinaVF, 10);
				array2[11] = Strings.Right("          " + FinaCF, 10);
				array2[12] = Strings.Right("          " + TotalCF, 10);
				try
				{
					FileStream fileStream = new FileStream(actionLogDir, FileMode.Open, FileAccess.Write);
					StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.GetEncoding("SHIFT-JIS"));
					string text2 = "";
					int num3 = 0;
					int num4 = array2.Length - 2;
					for (num3 = 0; num3 <= num4; num3++)
					{
						text2 = text2 + array2[num3] + ",";
					}
					text2 += array2[num3];
					fileStream.Seek(num2 + 2, SeekOrigin.Begin);
					int num5 = num;
					for (num3 = 1; num3 <= num5; num3++)
					{
						array[0] = Conversions.ToChar(Strings.Mid(text2, num3, 1));
						streamWriter.Write(array);
					}
					streamWriter.Close();
					fileStream.Close();
					File.Move(actionLogDir, Path.ChangeExtension(actionLogDir, ".csv"));
					return;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					SettingClass.ActionLogSave("Log_Edit:ファイルWrite時エラー。pathName:" + actionLogDir);
					ProjectData.ClearProjectError();
					return;
				}
			}
			SettingClass.ActionLogSave("Log_Edit:パスが見つかまりませんでした。pathName:" + actionLogDir);
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		Anodize.Startup.QrMonitor.AttachMain(this);
		settingClass1 = new SettingClass();
		settingForm = new SystemSetDialog(ref settingClass1);
		Anodize.Startup.OfflineStartup.Connect(AxDBCommManager1, this);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		settingForm.ShowDialog();
		_ = 1;
	}

	private void AxDBDeviceManager1_AfterRead(object sender, EventArgs e)
	{
		if (Anodize.Startup.OfflineStartup.IsOffline(this)) return;
		DBValueConverterEx dBValueConverterEx = new DBValueConverterExClass();
		string pStrText = "";
		if (AxDBCommManager1.ReadDevice(DBPlcDevice.DKV8K_MR, "9006") == 1)
		{
			LabelMachineMode.Text = "MANUAL MODE";
		}
		else
		{
			LabelMachineMode.Text = "MES MODE";
		}
		AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_DM, "20", 2, out pStrText);
		int num = 0;
		checked
		{
			do
			{
				int valueRead = AxDBDeviceManager1.Devices[1927 + num].ValueRead;
				int valueRead2 = AxDBDeviceManager1.Devices[193 + 200 * num].ValueRead;
				int valueRead3 = AxDBDeviceManager1.Devices[191 + 200 * num].ValueRead;
				int valueRead4 = AxDBDeviceManager1.Devices[1919 + num].ValueRead;
				if (valueRead4 == 1)
				{
					int num2 = 10015 + 100 * num;
					AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, num2.ToString(), 1);
				}
				int valueRead5 = AxDBDeviceManager1.Devices[181 + 200 * num].ValueRead;
				int valueRead6 = AxDBDeviceManager1.Devices[182 + 200 * num].ValueRead;
				int valueRead7 = AxDBDeviceManager1.Devices[183 + 200 * num].ValueRead;
				int valueRead8 = AxDBDeviceManager1.Devices[184 + 200 * num].ValueRead;
				int valueRead9 = AxDBDeviceManager1.Devices[185 + 200 * num].ValueRead;
				int valueRead10 = AxDBDeviceManager1.Devices[186 + 200 * num].ValueRead;
				int valueRead11 = AxDBDeviceManager1.Devices[1601 + 50 * num].ValueRead;
				int valueRead12 = AxDBDeviceManager1.Devices[1602 + 50 * num].ValueRead;
				int valueRead13 = AxDBDeviceManager1.Devices[1431 + 4 * num].ValueRead;
				int valueRead14 = AxDBDeviceManager1.Devices[1432 + 4 * num].ValueRead;
				int valueRead15 = AxDBDeviceManager1.Devices[1433 + 4 * num].ValueRead;
				int valueRead16 = AxDBDeviceManager1.Devices[1434 + 4 * num].ValueRead;
				int valueRead17 = AxDBDeviceManager1.Devices[1217 + 10 * num].ValueRead;
				int valueRead18 = AxDBDeviceManager1.Devices[1219 + 10 * num].ValueRead;
				int valueRead19 = AxDBDeviceManager1.Devices[1913 + num].ValueRead;
				int valueRead20 = AxDBDeviceManager1.Devices[1501 + num * 4].ValueRead;
				int valueRead21 = AxDBDeviceManager1.Devices[1503 + num * 4].ValueRead;
				int valueRead22 = AxDBDeviceManager1.Devices[1627 + num * 50].ValueRead;
				int valueRead23 = AxDBDeviceManager1.Devices[1307 + num * 10].ValueRead;
				int valueRead24 = AxDBDeviceManager1.Devices[1308 + num * 10].ValueRead;
				int valueRead25 = AxDBDeviceManager1.Devices[1309 + num * 10].ValueRead;
				int valueRead26 = AxDBDeviceManager1.Devices[1310 + num * 10].ValueRead;
				int valueRead27 = AxDBDeviceManager1.Devices[1925].ValueRead;
				int valueRead28 = AxDBDeviceManager1.Devices[1901 + num].ValueRead;
				int valueRead29 = AxDBDeviceManager1.Devices[1 + num * 200].ValueRead;
				int valueRead30 = AxDBDeviceManager1.Devices[1907 + num].ValueRead;
				int valueRead31 = AxDBDeviceManager1.Devices[1631 + num * 50].ValueRead;
				int valueRead32 = AxDBDeviceManager1.Devices[1632 + num * 50].ValueRead;
				int valueRead33 = AxDBDeviceManager1.Devices[1633 + num * 50].ValueRead;
				int valueRead34 = AxDBDeviceManager1.Devices[1634 + num * 50].ValueRead;
				int valueRead35 = AxDBDeviceManager1.Devices[1635 + num * 50].ValueRead;
				int valueRead36 = AxDBDeviceManager1.Devices[1636 + num * 50].ValueRead;
				TextBox textBox = null;
				TextBox textBox2 = null;
				TextBox textBox3 = null;
				TextBox textBox4 = null;
				TextBox textBox5 = null;
				TextBox textBox6 = null;
				TextBox textBox7 = null;
				Chart chart = null;
				TextBox textBox8 = null;
				TextBox textBox9 = null;
				string text = null;
				TextBox textBox10 = null;
				Label label = null;
				string series = null;
				string casesize = null;
				string std_cap = null;
				dBValueConverterEx.WValueToFloat(valueRead5, valueRead6, out var fpValue);
				fpValue = (float)Math.Round(fpValue, 1, MidpointRounding.AwayFromZero);
				dBValueConverterEx.WValueToFloat(valueRead7, valueRead8, out var fpValue2);
				fpValue2 = (float)Math.Round(fpValue2, 1, MidpointRounding.AwayFromZero);
				dBValueConverterEx.WValueToFloat(valueRead9, valueRead10, out var fpValue3);
				fpValue3 = (float)Math.Round(fpValue3, 1, MidpointRounding.AwayFromZero);
				dBValueConverterEx.WValueToFloat(valueRead11, valueRead12, out var fpValue4);
				fpValue4 = (float)Math.Round(fpValue4, 2, MidpointRounding.AwayFromZero);
				dBValueConverterEx.WValueToFloat(valueRead13, valueRead14, out var fpValue5);
				if (fpValue5 < 0f)
				{
					fpValue5 = 0f;
				}
				dBValueConverterEx.WValueToFloat(valueRead15, valueRead16, out var fpValue6);
				if (fpValue6 < 0f)
				{
					fpValue6 = 0f;
				}
				float num3 = (float)((double)valueRead21 + (double)valueRead20 / 60.0);
				text = pelletname[num];
				switch (num)
				{
				case 0:
					textBox = TextBoxStatus1;
					textBox2 = TextBoxTargetV1;
					textBox7 = TextBoxTerm1;
					textBox3 = TextBoxMonitorV1;
					textBox4 = TextBoxMonitorA1;
					textBox5 = TextBoxTimeM1;
					textBox6 = TextBoxTimeS1;
					chart = Chart1;
					textBox8 = TextBoxLotNo1;
					textBox9 = TextBoxPN1;
					textBox10 = TextBoxDT1;
					label = StartFlg1;
					series = Series1;
					break;
				case 1:
					textBox = TextBoxStatus2;
					textBox2 = TextBoxTargetV2;
					textBox7 = TextBoxTerm2;
					textBox3 = TextBoxMonitorV2;
					textBox4 = TextBoxMonitorA2;
					textBox5 = TextBoxTimeM2;
					textBox6 = TextBoxTimeS2;
					chart = Chart2;
					textBox8 = TextBoxLotNo2;
					textBox9 = TextBoxPN2;
					textBox10 = TextBoxDT2;
					label = StartFlg2;
					break;
				case 2:
					textBox = TextBoxStatus3;
					textBox2 = TextBoxTargetV3;
					textBox7 = TextBoxTerm3;
					textBox3 = TextBoxMonitorV3;
					textBox4 = TextBoxMonitorA3;
					textBox5 = TextBoxTimeM3;
					textBox6 = TextBoxTimeS3;
					chart = Chart3;
					textBox8 = TextBoxLotNo3;
					textBox9 = TextBoxPN3;
					textBox10 = TextBoxDT3;
					label = StartFlg3;
					break;
				case 3:
					textBox = TextBoxStatus4;
					textBox2 = TextBoxTargetV4;
					textBox7 = TextBoxTerm4;
					textBox3 = TextBoxMonitorV4;
					textBox4 = TextBoxMonitorA4;
					textBox5 = TextBoxTimeM4;
					textBox6 = TextBoxTimeS4;
					chart = Chart4;
					textBox8 = TextBoxLotNo4;
					textBox9 = TextBoxPN4;
					textBox10 = TextBoxDT4;
					label = StartFlg4;
					break;
				case 4:
					textBox = TextBoxStatus5;
					textBox2 = TextBoxTargetV5;
					textBox7 = TextBoxTerm5;
					textBox3 = TextBoxMonitorV5;
					textBox4 = TextBoxMonitorA5;
					textBox5 = TextBoxTimeM5;
					textBox6 = TextBoxTimeS5;
					chart = Chart5;
					textBox8 = TextBoxLotNo5;
					textBox9 = TextBoxPN5;
					textBox10 = TextBoxDT5;
					label = StartFlg5;
					break;
				case 5:
					textBox = TextBoxStatus6;
					textBox2 = TextBoxTargetV6;
					textBox7 = TextBoxTerm6;
					textBox3 = TextBoxMonitorV6;
					textBox4 = TextBoxMonitorA6;
					textBox5 = TextBoxTimeM6;
					textBox6 = TextBoxTimeS6;
					chart = Chart6;
					textBox8 = TextBoxLotNo6;
					textBox9 = TextBoxPN6;
					textBox10 = TextBoxDT6;
					label = StartFlg6;
					break;
				}
				if (valueRead19 == 1)
				{
					chart.Series[0].Points.Clear();
					chart.Series[1].Points.Clear();
					int num4 = 10018 + 100 * num;
					AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, num4.ToString(), 1);
					AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, num4.ToString(), 0);
				}
				Axis axisX = chart.ChartAreas[0].AxisX;
				switch (valueRead22)
				{
				case 2:
					axisX.Maximum = 60.0;
					axisX.Interval = 10.0;
					break;
				case 4:
					axisX.Maximum = 120.0;
					axisX.Interval = 20.0;
					break;
				case 6:
					axisX.Maximum = 180.0;
					axisX.Interval = 30.0;
					break;
				}
				axisX = null;
				switch (valueRead)
				{
				case 10:
					textBox.Text = "Ready";
					break;
				case 11:
					textBox.Text = "charge";
					break;
				case 12:
					textBox.Text = "keep";
					break;
				case 13:
					textBox.Text = "discharge";
					break;
				case 14:
					textBox.Text = "finish";
					break;
				}
				textBox7.Text = fpValue.ToString("0.00");
				textBox2.Text = fpValue4.ToString("0.00");
				textBox3.Text = fpValue5.ToString("0.00");
				textBox4.Text = fpValue6.ToString("0.00");
				textBox5.Text = valueRead18.ToString();
				textBox6.Text = valueRead17.ToString();
				if (valueRead27 == 1)
				{
					if (valueRead28 == 0)
					{
						label.Text = "Disable";
					}
					else
					{
						label.Text = "Enable";
					}
					AxDBCommManager axDBCommManager = AxDBCommManager1;
					TextBox textBoxPN;
					string pStrText2 = (textBoxPN = TextBoxPN1).Text;
					axDBCommManager.ReadText(DBPlcDevice.DKV8K_EM, "1070", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager2 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo1).Text;
					axDBCommManager2.ReadText(DBPlcDevice.DKV8K_EM, "1130", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo1 = TextBoxLotNo1.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "1100", 11, out pelletname[0]);
					AxDBCommManager axDBCommManager3 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxPN2).Text;
					axDBCommManager3.ReadText(DBPlcDevice.DKV8K_EM, "1570", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager4 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo2).Text;
					axDBCommManager4.ReadText(DBPlcDevice.DKV8K_EM, "1630", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo2 = TextBoxLotNo2.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "1600", 11, out pelletname[1]);
					AxDBCommManager axDBCommManager5 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxPN3).Text;
					axDBCommManager5.ReadText(DBPlcDevice.DKV8K_EM, "2070", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager6 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo3).Text;
					axDBCommManager6.ReadText(DBPlcDevice.DKV8K_EM, "2130", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo3 = TextBoxLotNo3.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "2100", 11, out pelletname[2]);
					AxDBCommManager axDBCommManager7 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxPN4).Text;
					axDBCommManager7.ReadText(DBPlcDevice.DKV8K_EM, "2570", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager8 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo4).Text;
					axDBCommManager8.ReadText(DBPlcDevice.DKV8K_EM, "2630", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo4 = TextBoxLotNo4.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "2600", 11, out pelletname[3]);
					AxDBCommManager axDBCommManager9 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxPN5).Text;
					axDBCommManager9.ReadText(DBPlcDevice.DKV8K_EM, "3070", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager10 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo5).Text;
					axDBCommManager10.ReadText(DBPlcDevice.DKV8K_EM, "3130", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo5 = TextBoxLotNo5.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "3100", 11, out pelletname[4]);
					AxDBCommManager axDBCommManager11 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxPN6).Text;
					axDBCommManager11.ReadText(DBPlcDevice.DKV8K_EM, "3570", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					AxDBCommManager axDBCommManager12 = AxDBCommManager1;
					pStrText2 = (textBoxPN = TextBoxLotNo6).Text;
					axDBCommManager12.ReadText(DBPlcDevice.DKV8K_EM, "3630", 11, out pStrText2);
					textBoxPN.Text = pStrText2;
					LotNo6 = TextBoxLotNo6.Text;
					AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, "3600", 11, out pelletname[5]);
					if (Operators.CompareString(label.Text, "Enable", TextCompare: false) == 0)
					{
						string text2 = "";
						int num5 = 1010 + 500 * num;
						int num6 = 1030 + 500 * num;
						int num7 = 1050 + 500 * num;
						AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, num5.ToString(), 20, out Series);
						AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, num6.ToString(), 20, out CaseSize);
						AxDBCommManager1.ReadText(DBPlcDevice.DKV8K_EM, num7.ToString(), 20, out Std_Cap);
						switch (num)
						{
						case 0:
							Series1 = Series;
							CaseSize1 = CaseSize;
							Std_Cap1 = Std_Cap;
							break;
						case 1:
							Series2 = Series;
							CaseSize2 = CaseSize;
							Std_Cap2 = Std_Cap;
							break;
						case 2:
							Series3 = Series;
							CaseSize3 = CaseSize;
							Std_Cap3 = Std_Cap;
							break;
						case 3:
							Series4 = Series;
							CaseSize4 = CaseSize;
							Std_Cap4 = Std_Cap;
							break;
						case 4:
							Series5 = Series;
							CaseSize5 = CaseSize;
							Std_Cap5 = Std_Cap;
							break;
						case 5:
							Series6 = Series;
							CaseSize6 = CaseSize;
							Std_Cap6 = Std_Cap;
							break;
						}
						Tank = pStrText + "-" + Conversions.ToString(valueRead29);
						textBox10.Text = DateAndTime.Now.ToString("yyyyMMddHHmm");
						string text3 = DateAndTime.Now.ToString("HH:mm");
						string text4 = DateAndTime.Now.ToString("yyyy/MM/dd");
						text2 = "Lot No,Product Name,Perllet Name,Date Time,PS_No,Target Volt,Pattern,Rising time,Keeping time,Retimes,Final voltage,Final current,Total current";
						Log_Create(text2, Series, CaseSize, Std_Cap, textBox8.Text, Tank, textBox10.Text);
						text2 = textBox8.Text + "," + textBox9.Text + "," + text + "," + text4 + " " + text3 + "," + pStrText + "-" + Conversions.ToString(valueRead29) + "," + textBox2.Text + "," + valueRead3 + "," + textBox7.Text + "," + fpValue2 + "," + valueRead2 + ",          ,          ,          ";
						Log_Create(text2, Series, CaseSize, Std_Cap, textBox8.Text, Tank, textBox10.Text, check: false);
						AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, "9002", 0);
					}
				}
				switch (num)
				{
				case 0:
					series = Series1;
					casesize = CaseSize1;
					std_cap = Std_Cap1;
					break;
				case 1:
					series = Series2;
					casesize = CaseSize2;
					std_cap = Std_Cap2;
					break;
				case 2:
					series = Series3;
					casesize = CaseSize3;
					std_cap = Std_Cap3;
					break;
				case 3:
					series = Series4;
					casesize = CaseSize4;
					std_cap = Std_Cap4;
					break;
				case 4:
					series = Series5;
					casesize = CaseSize5;
					std_cap = Std_Cap5;
					break;
				case 5:
					series = Series6;
					casesize = CaseSize6;
					std_cap = Std_Cap6;
					break;
				}
				if (valueRead4 == 1)
				{
					dBValueConverterEx.WValueToFloat(valueRead25, valueRead26, out var fpValue7);
					dBValueConverterEx.WValueToFloat(valueRead23, valueRead24, out var fpValue8);
					chart.Series[0].Points.AddXY(num3, fpValue7);
					chart.Series[1].Points.AddXY(num3, fpValue8);
					float num8 = (float)Math.Round(num3, 2, MidpointRounding.AwayFromZero);
					Tank = pStrText + "-" + Conversions.ToString(valueRead29);
					string msg = "V/I " + num8 + "m," + fpValue7 + "," + fpValue8;
					Log_Create(msg, series, casesize, std_cap, textBox8.Text, Tank, textBox10.Text, check: false);
				}
				if (valueRead30 == 1)
				{
					Tank = pStrText + "-" + Conversions.ToString(valueRead29);
					dBValueConverterEx.WValueToFloat(valueRead33, valueRead34, out var fpValue9);
					fpValue9 = (float)Math.Round(fpValue9, 2, MidpointRounding.AwayFromZero);
					dBValueConverterEx.WValueToFloat(valueRead35, valueRead36, out var fpValue10);
					fpValue10 = (float)Math.Round(fpValue10, 2, MidpointRounding.AwayFromZero);
					dBValueConverterEx.WValueToFloat(valueRead31, valueRead32, out var fpValue11);
					fpValue11 = (float)Math.Round(fpValue11, 2, MidpointRounding.AwayFromZero);
					Log_Edit(series, casesize, std_cap, textBox8.Text, Tank, textBox10.Text, Conversions.ToString(fpValue9), Conversions.ToString(fpValue10), Conversions.ToString(fpValue11));
					int num9 = 10006 + 100 * num;
					AxDBCommManager1.WriteDevice(DBPlcDevice.DKV8K_MR, num9.ToString(), 0);
				}
				num++;
			}
			while (num <= 5);
		}
	}

	private void Timer2_Tick(object sender, EventArgs e)
	{
		Timer2.Enabled = false;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		if (Anodize.Startup.OfflineStartup.IsOffline(this)) return;
		MyProject.Forms.Form2.ShowDialog();
	}
}
