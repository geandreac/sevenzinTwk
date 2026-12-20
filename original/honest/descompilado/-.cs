using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

internal sealed class _0002 : DeriveBytes
{
	private byte[] m__0008;

	private byte[] _000E;

	private int _0006;

	private readonly _0005_2007 _0003 = new _0005_2007();

	private readonly byte[] m__0002;

	public _0002(byte[] _0008, byte[] _000E, int _0006)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588430412));
		}
		if (_000E == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588430417));
		}
		if (_0006 < 1)
		{
			throw new ArgumentException(_0006_001A._0008(588430438));
		}
		this.m__0008 = (byte[])_0008.Clone();
		this._000E = (byte[])_000E.Clone();
		this._0006 = _0006;
		m__0002 = new byte[_0003._0008()];
	}

	private void _0008(byte[] _0008, int _000E, byte[] _0006, byte[] _0003, int _0002)
	{
		if (_0008 != null)
		{
			this._0003._0008(_0008, 0, _0008.Length);
		}
		this._0003._0008(_0006, 0, _0006.Length);
		this._0003._0008(this.m__0002, 0);
		Buffer.BlockCopy(this.m__0002, 0, _0003, _0002, this.m__0002.Length);
		for (int i = 1; i < _000E; i++)
		{
			this._0003._0008(this.m__0002, 0, this.m__0002.Length);
			this._0003._0008(this.m__0002, 0);
			for (int j = 0; j < this.m__0002.Length; j++)
			{
				_0003[_0002 + j] ^= this.m__0002[j];
			}
		}
	}

	public override byte[] GetBytes(int _0008)
	{
		int num = _0003._0008();
		int num2 = (_0008 + num - 1) / num;
		byte[] array = new byte[4];
		byte[] array2 = new byte[num2 * num];
		int num3 = 0;
		_0003._0008(this.m__0008);
		for (int i = 1; i <= num2; i++)
		{
			int num4 = 3;
			while (++array[num4] == 0)
			{
				num4--;
			}
			this._0008(_000E, _0006, array, array2, num3);
			num3 += num;
		}
		if (_0008 < array2.Length)
		{
			byte[] array3 = new byte[_0008];
			Buffer.BlockCopy(array2, 0, array3, 0, _0008);
			array2 = array3;
		}
		return array2;
	}

	public override void Reset()
	{
		throw new NotSupportedException();
	}
}
internal sealed class _0003
{
	private byte m__0008;

	private int _000E;

	private _0008_2004 _0006;

	public byte _0008()
	{
		return this.m__0008;
	}

	public void _0008(byte _0008)
	{
		this.m__0008 = _0008;
	}

	public int _0008()
	{
		return _000E;
	}

	public void _0008(int _0008)
	{
		_000E = _0008;
	}

	public _0008_2004 _0008()
	{
		return _0006;
	}

	public void _0008(_0008_2004 _0008)
	{
		_0006 = _0008;
	}
}
internal abstract class _0005
{
	private readonly int m__0008;

	private Type _000E;

	protected _0005(int _0008)
	{
		this.m__0008 = _0008;
	}

	public abstract object _0005_2008_2006_2000_0008();

	public abstract void _0005_2008_2006_2000_0008(object _0008);

	public int _0008()
	{
		return this.m__0008;
	}

	public abstract _0005 _0005_2008_2006_2000_0008(_0005 _0008);

	public abstract _0005 _0005_2008_2006_2000_0008();

	public Type _0008()
	{
		return _000E;
	}

	public void _0008(Type _0008)
	{
		_000E = _0008;
	}

	public static _0005 _0008(object _0008, Type _000E)
	{
		if (_0008 is _0005 result)
		{
			return result;
		}
		if (_000E == null)
		{
			if (_0008 == null)
			{
				return new _0008_200A();
			}
			_000E = _0008.GetType();
		}
		_000E = _0003_2002._000E(_000E);
		_0005 obj;
		switch (_0003_2002._0008(_000E))
		{
		case 10:
			obj = new _0008_2005();
			break;
		case 8:
			obj = new _0005_2009();
			break;
		case 22:
			obj = new _000F_2007();
			break;
		case 15:
			obj = new _0008_2001_2000();
			break;
		case 6:
			obj = new _0006_2001_2000();
			break;
		case 14:
			obj = new _0006_200B();
			break;
		case 3:
			obj = new _000F_2008();
			break;
		case 16:
			obj = new _0008_2006();
			break;
		case 13:
			obj = new _000E_2009();
			break;
		case 1:
			obj = new _000F();
			break;
		case 26:
			obj = new _0006_2008();
			break;
		case 12:
			obj = new _0002_2001_2000();
			break;
		case 17:
			obj = new _000E_2003();
			break;
		case 0:
			obj = new _0005_2003();
			break;
		case 20:
			obj = new _0003_2006();
			break;
		case 7:
			obj = new _0008_200A();
			if (_0008 != null && _0008.GetType() != _0003_2002._0008)
			{
				obj._0008(_0008.GetType());
			}
			break;
		case 9:
			obj = new _0005_2001();
			break;
		case 19:
		{
			Enum @enum = ((_0008 != null) ? ((Enum)Enum.ToObject(_000E, _0008)) : ((!_000E.IsNested || !_000E.DeclaringType.ContainsGenericParameters) ? ((Enum)Activator.CreateInstance(_000E)) : ((Enum)Enum.Parse(_000E, _0006_001A._0008(588430790)))));
			return new _0008_0003(@enum);
		}
		case 5:
		{
			_0008_200A obj3 = new _0008_200A();
			((_0005)obj3)._0008(_000E);
			obj = obj3;
			break;
		}
		case 25:
			if (_0008 == null)
			{
				if (_000E != _0003_2002._0002)
				{
					_0008 = Activator.CreateInstance(_000E);
				}
			}
			else if (_0008.GetType() != _000E)
			{
				try
				{
					_0008 = Convert.ChangeType(_0008, _000E);
				}
				catch
				{
				}
			}
			return new _0006_2005(_0008);
		default:
			obj = new _0008_200A();
			break;
		}
		if (_0008 != null)
		{
			obj._0005_2008_2006_2000_0008(_0008);
		}
		return obj;
	}
}
internal static class _0006
{
	private sealed class _0008
	{
		public bool? _0008;

		internal void _0008()
		{
			global::_0008 obj = new global::_0008(_0006_001A._0008(588429938), _0006_001A._0008(588429623), MessageBoxButtons.YesNo)
			{
				BackColor = Color.White
			};
			this._0008 = obj.ShowDialog() == DialogResult.Yes;
		}

		internal void _000E()
		{
			global::_0008 obj = new global::_0008(_0006_001A._0008(588429779), _0006_001A._0008(588429623))
			{
				BackColor = Color.White
			};
			this._0008 = obj.ShowDialog() == DialogResult.OK;
		}
	}

	private sealed class _000E
	{
		public ThreadStart _0008;

		public Exception _000E;

		internal void _0008()
		{
			try
			{
				this._0008();
			}
			catch (Exception ex)
			{
				_000E = ex;
			}
		}
	}

	private static bool _0008(bool _0008)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _000E(bool _0008)
	{
		return true;
	}

	private static void _0008(ThreadStart _0008)
	{
		_000E obj = new _000E();
		obj._0008 = _0008;
		obj._000E = null;
		Thread thread = new Thread(obj._0008);
		thread.SetApartmentState(ApartmentState.STA);
		thread.IsBackground = true;
		thread.Start();
		thread.Join();
		if (obj._000E != null)
		{
			throw obj._000E;
		}
	}

	private static void _0008()
	{
		try
		{
			Application.EnableVisualStyles();
			Application.DoEvents();
		}
		catch
		{
		}
	}

	public static bool _0008()
	{
		return _0008(_0008: false);
	}

	public static void _000E()
	{
		_0008(_0008: true);
	}

	public static void _0006()
	{
		bool flag = true;
		DateTime dateTime = default(DateTime);
		DateTime dateTime2 = default(DateTime);
		string text = null;
		string text2 = null;
		dateTime = DateTime.Parse(_0006_001A._0008(588429425), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
		dateTime2 = DateTime.UtcNow;
		int num;
		if (dateTime2 > dateTime || dateTime2 < dateTime.AddDays(-21.0))
		{
			text = typeof(_0006).Assembly.GetName().Name;
			text2 = string.Format(_0006_001A._0008(588429342), text);
			if (flag)
			{
				throw new Exception(text2);
			}
			_0008();
			Application.Run(new global::_0008(text2, _0006_001A._0008(588431128)));
			num = 0;
		}
		else if (!global::_000E._0008())
		{
			num = (_000E(flag) ? 1 : 0);
		}
		else if (!global::_000E._0008(_0006_001A._0008(588431166)))
		{
			try
			{
				_0008();
				global::_0008 obj = new global::_0008(_0006_001A._0008(588431331), _0006_001A._0008(588429623));
				obj.BackColor = Color.White;
				obj.ShowDialog();
			}
			catch
			{
			}
			if (flag)
			{
				throw new Exception(_0006_001A._0008(588431058));
			}
			num = 0;
		}
		else
		{
			num = 1;
		}
	}
}
internal sealed class _0008 : Form
{
	public _0008(string _0008, string _000E)
		: this(_0008, _000E, MessageBoxButtons.OK)
	{
	}

	public _0008(string _0008, string _000E, MessageBoxButtons _0006)
		: this(_0008, _000E, _0006_001A._0008(588430147), _0006)
	{
	}

	public _0008(string _0008, string _000E, string _0006, MessageBoxButtons _0003)
	{
		Label label = new Label();
		PictureBox pictureBox = new PictureBox();
		SuspendLayout();
		pictureBox.Image = global::_0008._0008(_0006);
		pictureBox.Location = new Point(8, 8);
		pictureBox.Size = new Size(48, 48);
		pictureBox.TabStop = false;
		label.Location = new Point(64, 24);
		label.Size = new Size(310, 114);
		label.Text = _0008;
		switch (_0003)
		{
		case MessageBoxButtons.OK:
			this._0008();
			break;
		case MessageBoxButtons.YesNo:
			this._000E();
			break;
		}
		AutoScaleBaseSize = new Size(5, 13);
		base.ClientSize = new Size(388, 197);
		base.Controls.AddRange(new Control[2] { label, pictureBox });
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		Text = _000E;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.TopMost = true;
		ResumeLayout(performLayout: false);
	}

	private void _0008()
	{
		Button button = new Button
		{
			FlatStyle = FlatStyle.System,
			Location = new Point(169, 162),
			TabIndex = 0,
			Text = _0006_001A._0008(588430167),
			DialogResult = DialogResult.OK
		};
		button.Click += _0008;
		base.Controls.Add(button);
		base.AcceptButton = button;
		base.CancelButton = button;
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		Close();
	}

	private void _000E()
	{
		Button button = new Button
		{
			FlatStyle = FlatStyle.System,
			Location = new Point(124, 162),
			TabIndex = 1,
			Text = _0006_001A._0008(588430174),
			DialogResult = DialogResult.Yes
		};
		Button button2 = new Button
		{
			FlatStyle = FlatStyle.System,
			Location = new Point(214, 162),
			TabIndex = 0,
			Text = _0006_001A._0008(588430180),
			DialogResult = DialogResult.No
		};
		base.Controls.AddRange(new Control[2] { button, button2 });
		base.AcceptButton = button;
		base.CancelButton = button2;
	}

	private static Bitmap _0008(string _0008)
	{
		Stream manifestResourceStream = typeof(_0008).Assembly.GetManifestResourceStream(_0006_001A._0008(588430187) + _0008 + _0006_001A._0008(588430117));
		if (manifestResourceStream != null)
		{
			return new Bitmap(manifestResourceStream);
		}
		return null;
	}
}
internal static class _000E
{
	public static string _0008()
	{
		return _0006_001A._0008(588430122);
	}

	public static bool _0008()
	{
		try
		{
			OperatingSystem oSVersion = Environment.OSVersion;
			return oSVersion.Platform == PlatformID.Win32NT && oSVersion.Version >= new Version(6, 0);
		}
		catch
		{
			return false;
		}
	}

	public static bool _000E()
	{
		try
		{
			PlatformID platform = Environment.OSVersion.Platform;
			return (uint)platform <= 2u;
		}
		catch
		{
			return false;
		}
	}

	public static bool _0008(string _0008)
	{
		if (_000E() == null)
		{
			return _0006() == _0008;
		}
		return true;
	}

	private static string _000E()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_0006_001A._0008(588430276)) ?? Registry.LocalMachine.OpenSubKey(_0006_001A._0008(588430313));
			return registryKey?.GetValue(_0006_001A._0008(588430242)) as string;
		}
		catch
		{
			return null;
		}
	}

	private static string _0006()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_0006_001A._0008(588430257));
			return registryKey?.GetValue(_0006_001A._0008(588429931)) as string;
		}
		catch
		{
			return null;
		}
	}
}
internal sealed class _000F : _0005
{
	private new int m__0008;

	public _000F()
		: base(1)
	{
	}

	public _000F(int _0008)
		: this()
	{
		this.m__0008 = _0008;
	}

	public new int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	[SpecialName]
	public override object _0005_2008_2006_2000_0008()
	{
		return _0008();
	}

	[SpecialName]
	public override void _0005_2008_2006_2000_0008(object _0008)
	{
		int num7 = (int)((_0008 is ushort num) ? num : ((_0008 is uint num2) ? num2 : ((_0008 is long num3) ? num3 : ((_0008 is ulong num4) ? ((int)num4) : ((_0008 is float num5) ? ((int)num5) : ((!(_0008 is double num6)) ? Convert.ToInt32(_0008) : ((int)num6)))))));
		this._0008(num7);
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000F obj = new _000F();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		this._0008(_0008._0008() switch
		{
			15 => Convert.ToByte(((_0008_2001_2000)_0008)._0008()), 
			12 => ((_0002_2001_2000)_0008)._0008(), 
			26 => ((_0006_2008)_0008)._0008(), 
			1 => ((_000F)_0008)._0008(), 
			17 => ((_000E_2003)_0008)._0008(), 
			16 => ((_0008_2006)_0008)._0008(), 
			13 => Convert.ToInt32(((_000E_2009)_0008)._0008()), 
			19 => Convert.ToInt32(((_0008_0003)_0008)._0008()), 
			7 => Convert.ToInt32(((_0008_200A)_0008)._0008()), 
			0 => (int)((_0005_2003)_0008)._0008(), 
			20 => (int)(uint)((_0003_2006)_0008)._0008(), 
			22 => (int)((_000F_2007)_0008)._0008(), 
			8 => (int)((_0005_2009)_0008)._0008(), 
			14 => (int)((_0006_200B)_0008)._0008(), 
			3 => (int)((_000F_2008)_0008)._0008(), 
			_ => throw new ArgumentOutOfRangeException(), 
		});
		return this;
	}
}
