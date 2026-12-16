using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Text;
using System.Windows.Forms.Design;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApp1.My;

namespace WindowsApp1;

public class SettingClass
{
	private string settingFilePath;

	private const string settingFileName = "Setting.txt";

	private string _actionLogDir;

	[Editor(typeof(FolderNameEditor), typeof(UITypeEditor))]
	[Category("1.FolderSetting")]
	[Description("Action log folder")]
	public string ActionLogDir
	{
		get
		{
			return _actionLogDir;
		}
		set
		{
			if (Operators.CompareString(Strings.Right(value, 1), "\\", TextCompare: false) != 0)
			{
				value += "\\";
			}
			_actionLogDir = value;
		}
	}

	public SettingClass()
	{
		_actionLogDir = "C:\\A-AnoSysData\\";
		settingFilePath = MyProject.Application.Info.DirectoryPath + "\\";
		Load();
	}

	public void Load()
	{
		if (File.Exists(settingFilePath + "Setting.txt"))
		{
			StreamReader streamReader = new StreamReader(settingFilePath + "Setting.txt", Encoding.GetEncoding("SHIFT-JIS"));
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			_ = new string[checked(text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length - 1 + 1)][];
		}
	}

	public void Save()
	{
		if (!Directory.Exists(settingFilePath))
		{
			Directory.CreateDirectory(settingFilePath);
		}
		StreamWriter streamWriter = new StreamWriter(settingFilePath + "Setting.txt", append: false, Encoding.GetEncoding("SHIFT-JIS"));
		streamWriter.Write("Action log folder;" + ActionLogDir.ToString() + "\r\n");
		streamWriter.Close();
	}

	public static void ActionLogSave(string msg)
	{
		string text = MyProject.Application.Info.DirectoryPath + "\\LOG\\";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string path = text + DateAndTime.Now.ToString("yyyyMMdd") + ".LOG";
		string text2 = DateAndTime.Now.ToString("HH:mm:ss.fff");
		int num = 0;
		checked
		{
			do
			{
				try
				{
					StreamWriter streamWriter = ((!File.Exists(path)) ? new StreamWriter(path, append: false) : new StreamWriter(path, append: true));
					string[] array = msg.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					int num2 = array.Length - 1;
					for (int i = 0; i <= num2; i++)
					{
						streamWriter.WriteLine(text2 + "," + array[i]);
					}
					streamWriter.Close();
					break;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				num++;
			}
			while (num <= 2);
		}
	}

	public void LogDel()
	{
		try
		{
			FileDel(ActionLogDir, 60);
			_ = MyProject.Computer.FileSystem.GetParentPath(ActionLogDir) + "\\";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void FileDel(string path, int agoDays)
	{
		agoDays = checked(-1 * agoDays);
		if (!Directory.Exists(path))
		{
			return;
		}
		FileInfo[] files = new DirectoryInfo(path).GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			DateTime lastWriteTime = fileInfo.LastWriteTime;
			if (DateAndTime.DateDiff("d", DateAndTime.Now, lastWriteTime) < agoDays)
			{
				File.Delete(fileInfo.FullName);
			}
		}
	}
}
