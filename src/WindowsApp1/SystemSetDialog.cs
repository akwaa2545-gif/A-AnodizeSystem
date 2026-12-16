using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApp1;

[DesignerGenerated]
public class SystemSetDialog : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[CompilerGenerated]
	[AccessedThroughProperty("PropertyGrid1")]
	private PropertyGrid _PropertyGrid1;

	[CompilerGenerated]
	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	private SettingClass settingData;

	internal virtual Button Cancel_Button
	{
		[CompilerGenerated]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			Button button = _Cancel_Button;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Cancel_Button = value;
			button = _Cancel_Button;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual PropertyGrid PropertyGrid1
	{
		[CompilerGenerated]
		get
		{
			return _PropertyGrid1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = PropertyGrid1_Click;
			PropertyGrid propertyGrid = _PropertyGrid1;
			if (propertyGrid != null)
			{
				propertyGrid.Click -= value2;
			}
			_PropertyGrid1 = value;
			propertyGrid = _PropertyGrid1;
			if (propertyGrid != null)
			{
				propertyGrid.Click += value2;
			}
		}
	}

	internal virtual Button OK_Button
	{
		[CompilerGenerated]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = OK_Button_Click;
			Button button = _OK_Button;
			if (button != null)
			{
				button.Click -= value2;
			}
			_OK_Button = value;
			button = _OK_Button;
			if (button != null)
			{
				button.Click += value2;
			}
		}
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
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.PropertyGrid1 = new System.Windows.Forms.PropertyGrid();
		this.OK_Button = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.Cancel_Button.Font = new System.Drawing.Font("MS UI Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 128);
		this.Cancel_Button.Location = new System.Drawing.Point(784, 695);
		this.Cancel_Button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.Cancel_Button.Name = "Cancel_Button";
		this.Cancel_Button.Size = new System.Drawing.Size(200, 75);
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Close";
		this.PropertyGrid1.Font = new System.Drawing.Font("MS UI Gothic", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
		this.PropertyGrid1.LineColor = System.Drawing.SystemColors.ControlDark;
		this.PropertyGrid1.Location = new System.Drawing.Point(16, 15);
		this.PropertyGrid1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.PropertyGrid1.Name = "PropertyGrid1";
		this.PropertyGrid1.Size = new System.Drawing.Size(968, 574);
		this.PropertyGrid1.TabIndex = 19;
		this.OK_Button.Font = new System.Drawing.Font("MS UI Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 128);
		this.OK_Button.Location = new System.Drawing.Point(566, 695);
		this.OK_Button.Margin = new System.Windows.Forms.Padding(4);
		this.OK_Button.Name = "OK_Button";
		this.OK_Button.Size = new System.Drawing.Size(200, 75);
		this.OK_Button.TabIndex = 20;
		this.OK_Button.Text = "SAVE";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1000, 785);
		base.Controls.Add(this.OK_Button);
		base.Controls.Add(this.Cancel_Button);
		base.Controls.Add(this.PropertyGrid1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SystemSetDialog";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Setting";
		base.ResumeLayout(false);
	}

	public SystemSetDialog(ref SettingClass setting)
	{
		base.FormClosing += SystemSetDialog_FormClosing;
		base.Load += Dialog1_Load;
		InitializeComponent();
		settingData = setting;
	}

	private void SystemSetDialog_FormClosing(object sender, FormClosingEventArgs e)
	{
		settingData.Load();
	}

	private void Dialog1_Load(object sender, EventArgs e)
	{
		base.AcceptButton = OK_Button;
		base.CancelButton = Cancel_Button;
		OK_Button.DialogResult = DialogResult.OK;
		Cancel_Button.DialogResult = DialogResult.Cancel;
		settingData.Save();
		PropertyGrid1.SelectedObject = settingData;
		PropertyGrid1.Visible = true;
		base.Height = 780;
		base.Top = 0;
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void PropertyGrid1_Click(object sender, EventArgs e)
	{
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		settingData.Save();
	}
}
