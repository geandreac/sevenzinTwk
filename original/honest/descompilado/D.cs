using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class D
{
	[StructLayout(LayoutKind.Auto)]
	private struct _0008
	{
		public GraphicsPath _0008;
	}

	public static class D
	{
		internal static class _0006
		{
			internal static class _0008
			{
				public struct _0003
				{
					public int _0008;

					public int _000E;

					public _0003(int _0008, int _000E)
					{
						this._0008 = _0008;
						this._000E = _000E;
					}
				}

				public struct _0006
				{
					public int _0008;

					public int _000E;

					public _0006(int _0008, int _000E)
					{
						this._0008 = _0008;
						this._000E = _000E;
					}
				}

				[StructLayout(LayoutKind.Sequential, Pack = 1)]
				public struct _0008
				{
					public byte _0008;

					public byte _000E;

					public byte _0006;

					public byte _0003;
				}

				public enum _000E
				{

				}

				[DllImport("user32.dll", EntryPoint = "UpdateLayeredWindow", ExactSpelling = true, SetLastError = true)]
				public static extern _000E _0008(IntPtr _0008, IntPtr _000E, ref _0006 _0006, ref _0003 _0003, IntPtr _0002, ref _0006 _0005, int _000F, ref _0008 _0008_2001, int _000E_2001);

				[DllImport("user32.dll", EntryPoint = "GetDC", ExactSpelling = true, SetLastError = true)]
				public static extern IntPtr _0008(IntPtr _0008);

				[DllImport("user32.dll", EntryPoint = "ReleaseDC", ExactSpelling = true)]
				public static extern int _0008(IntPtr _0008, IntPtr _000E);

				[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC", ExactSpelling = true, SetLastError = true)]
				public static extern IntPtr _000E(IntPtr _0008);

				[DllImport("gdi32.dll", EntryPoint = "DeleteDC", ExactSpelling = true, SetLastError = true)]
				public static extern _000E _0008(IntPtr _0008);

				[DllImport("gdi32.dll", EntryPoint = "SelectObject", ExactSpelling = true)]
				public static extern IntPtr _0008(IntPtr _0008, IntPtr _000E);

				[DllImport("gdi32.dll", EntryPoint = "DeleteObject", ExactSpelling = true, SetLastError = true)]
				public static extern _000E _000E(IntPtr _0008);
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			public static void _0008(Bitmap _0008, byte _000E, int _0006, int _0003, IntPtr _0002)
			{
				if (_0008.PixelFormat == PixelFormat.Format32bppArgb)
				{
					IntPtr intPtr = D._0006._0008._0008(IntPtr.Zero);
					IntPtr intPtr2 = D._0006._0008._000E(intPtr);
					IntPtr hbitmap = _0008.GetHbitmap(Color.FromArgb(0));
					IntPtr intPtr3 = D._0006._0008._0008(intPtr2, hbitmap);
					_0008._0003 obj = default(_0008._0003);
					obj._0008 = _0008.Width;
					obj._000E = _0008.Height;
					_0008._0006 obj2 = default(_0008._0006);
					obj2._0008 = _0006;
					obj2._000E = _0003;
					_0008._0006 obj3 = default(_0008._0006);
					obj3._0008 = 0;
					obj3._000E = 0;
					_0008._0008 obj4 = default(_0008._0008);
					obj4._0008 = 0;
					obj4._000E = 0;
					obj4._0006 = _000E;
					obj4._0003 = 1;
					D._0006._0008._0008(_0002, intPtr, ref obj2, ref obj, intPtr2, ref obj3, 0, ref obj4, 2);
					D._0006._0008._0008(intPtr2, intPtr3);
					D._0006._0008._000E(hbitmap);
					D._0006._0008._0008(intPtr2);
					D._0006._0008._0008(IntPtr.Zero, intPtr);
				}
			}
		}

		public struct _0008
		{
			public int _0008;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string _000E;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string _0006;

			public int _0003;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string _0002;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string _0005;
		}

		internal static class _000E
		{
			[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
			public static extern int _0008(IntPtr _0008, int _000E);

			[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
			public static extern int _0008(IntPtr _0008, int _000E, int _0006);

			[DllImport("user32.dll", EntryPoint = "ShowWindow")]
			public static extern bool _0008(IntPtr _0008, int _000E);
		}

		public struct DEVMODE
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			public short dmSpecVersion;

			public short dmDriverVersion;

			public short dmSize;

			public short dmDriverExtra;

			public int dmFields;

			public int dmPositionX;

			public int dmPositionY;

			public int dmDisplayOrientation;

			public int dmDisplayFixedOutput;

			public short dmColor;

			public short dmDuplex;

			public short dmYResolution;

			public short dmTTOption;

			public short dmCollate;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			public short dmLogPixels;

			public int dmBitsPerPel;

			public int dmPelsWidth;

			public int dmPelsHeight;

			public int dmDisplayFlags;

			public int dmDisplayFrequency;

			public int dmICMMethod;

			public int dmICMIntent;

			public int dmMediaType;

			public int dmDitherType;

			public int dmReserved1;

			public int dmReserved2;

			public int dmPanningWidth;

			public int dmPanningHeight;
		}

		public static bool _0008 = false;

		public static int _000E = 60;

		[DllImport("user32.dll", EntryPoint = "SendMessage")]
		public static extern int _0008(IntPtr _0008, int _000E, IntPtr _0006, IntPtr _0003);

		[DllImport("user32.dll", EntryPoint = "EnumDisplaySettings")]
		private static extern bool _0008(string _0008, int _000E, ref DEVMODE _0006);

		[DllImport("user32.dll", EntryPoint = "EnumDisplayDevices")]
		private static extern bool _0008(string _0008, uint _000E, ref _0008 _0006, uint _0003);

		public static int _0008()
		{
			if (D._0008)
			{
				return D._000E;
			}
			_0008 structure = default(_0008);
			structure._0008 = Marshal.SizeOf(structure);
			DEVMODE dEVMODE = default(DEVMODE);
			dEVMODE.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
			uint num = 0u;
			int num2 = 1;
			for (; _0008(null, num, ref structure, 0u); num++)
			{
				if (_0008(structure._000E, -1, ref dEVMODE))
				{
					int dmDisplayFrequency = dEVMODE.dmDisplayFrequency;
					if (dmDisplayFrequency > num2)
					{
						num2 = dmDisplayFrequency;
					}
				}
			}
			return num2;
		}

		public static int[] _0008()
		{
			List<int> list = new List<int>();
			_0008 structure = default(_0008);
			structure._0008 = Marshal.SizeOf(structure);
			DEVMODE dEVMODE = default(DEVMODE);
			dEVMODE.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
			for (uint num = 0u; _0008(null, num, ref structure, 0u); num++)
			{
				if (_0008(structure._000E, -1, ref dEVMODE))
				{
					list.Add(dEVMODE.dmDisplayFrequency);
				}
			}
			return list.ToArray();
		}
	}

	public static int _0008()
	{
		return D._0008();
	}

	public static GraphicsPath _0008(Rectangle _0008, int _000E)
	{
		return global::D._0008(_0008, new Padding(_000E));
	}

	public static GraphicsPath _0008(RectangleF _0008, Padding _000E)
	{
		_0008 obj = default(_0008);
		obj._0008 = new GraphicsPath();
		float num = _000E.Top * 2;
		global::D._0008(_0008.X, _0008.Y, num, 180f, 90f, ref obj);
		float num2 = _000E.Left * 2;
		global::D._0008(_0008.Right - num2, _0008.Y, num2, 270f, 90f, ref obj);
		float num3 = _000E.Bottom * 2;
		global::D._0008(_0008.Right - num3, _0008.Bottom - num3, num3, 0f, 90f, ref obj);
		float num4 = _000E.Right * 2;
		global::D._0008(_0008.X, _0008.Bottom - num4, num4, 90f, 90f, ref obj);
		obj._0008.CloseFigure();
		return obj._0008;
	}

	internal static void _0008(float _0008, float _000E, float _0006, float _0003, float _0002, ref _0008 _0005)
	{
		if (_0006 > 0f)
		{
			RectangleF rect = new RectangleF(_0008, _000E, _0006, _0006);
			_0005._0008.AddArc(rect, _0003, _0002);
		}
		else
		{
			float num = 1E-06f;
			RectangleF rect2 = new RectangleF(_0008, _000E, num, num);
			_0005._0008.AddArc(rect2, _0003, _0002);
		}
	}
}
