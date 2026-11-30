using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Otomad.VegasScripts.OtomadHelper.V4 {

	[ToolboxBitmap(typeof(TrackBar))]
	public partial class IntegerTrackWithBox : UserControl { // 兼容说明：后期被更新成带小数的了，但由于为了兼容只能保留 Integer 的字样。
		public IntegerTrackWithBox() {
			InitializeComponent();
			Track.MouseClick += new MouseEventHandler(Track_MouseClick);
			Track.MouseDown += new MouseEventHandler(Track_MouseDown);
			Numeric.MouseWheel += AutoLayoutTracksGridForm.NumericUpDown_MouseWheel;
			doubleClickTimer.Tick += new EventHandler((sender, e) => {
				isWaitingDoubleClick = false;
				doubleClickTimer.Stop();
			});
			Layout += IntegerTrackWithBox_Layout;
		}

		private void IntegerTrackWithBox_Layout(object sender, LayoutEventArgs e) {
			if (Parent != null)
				Track.BackColor = Parent.BackColor; // 设计视图中用了会引发异常。
		}

		private void Track_Scroll(object sender, EventArgs e) {
			Numeric.Value = Track.Value;
		}

		private void Numeric_ValueChanged(object sender, EventArgs e) {
			Track.Value = (int)Numeric.Value;
			OnValueChanged(e);
		}

		[Description("指示数值控件的当前值。"), Category("Behavior"), DefaultValue(0)]
		public decimal Value {
			get { return Numeric.Value; }
			set {
				Track.Value = (int)value;
				Numeric.Value = value;
			}
		}

		[Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public double DoubleValue {
			get { return (double)Value; }
		}

		[Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public float FloatValue {
			get { return (float)Value; }
		}

		[Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public int IntValue {
			get { return (int)Value; }
		}

		[Description("指示数值控件的最小值。"), Category("Behavior"), DefaultValue(0)]
		public decimal Minimum {
			get { return Numeric.Minimum; }
			set {
				Track.Minimum = (int)value;
				Numeric.Minimum = value;
				UpdateTickFrequency();
			}
		}

		[Description("指示数值控件的最大值。"), Category("Behavior"), DefaultValue(100)]
		public decimal Maximum {
			get { return Numeric.Maximum; }
			set {
				Track.Maximum = (int)value;
				Numeric.Maximum = value;
				UpdateTickFrequency();
			}
		}

		private const int tickFrequency = 10;

		private void UpdateTickFrequency() {
			Track.TickFrequency = (Track.Maximum - Track.Minimum) / tickFrequency;
		}

		[Description("指示在跟踪条上的哪些位置显示刻度。"), Category("Appearance"), DefaultValue(typeof(TickStyle), "BottomRight")]
		public TickStyle TickStyle {
			get { return Track.TickStyle; }
			set { Track.TickStyle = value; }
		}

		[Description("数值选择控件的宽度。"), Category("Layout"), DefaultValue(75)]
		public int NumericUpDownWidth {
			get { return Numeric.Width; }
			set { Numeric.Width = value; }
		}

		private decimal defaultValue = 0;

		[Description("指示数值控件的默认值，当用户鼠标右键跟踪条时可以重置为默认值。"), Category("Behavior"), DefaultValue(0)]
		public decimal DefaultValue {
			get { return defaultValue; }
			set {
				if (value < Minimum || value > Maximum)
					throw new ArgumentOutOfRangeException("Value", "输入的默认值比最小值小或比最大值大。");
				defaultValue = value;
			}
		}

		[Description("指示要显示的小数位数。"), Category("Appearance"), DefaultValue(2)]
		public int DecimalPlace {
			get { return Numeric.DecimalPlaces; }
			set { Numeric.DecimalPlaces = value; }
		}

		[Description("指示轨道是否从右向左绘制。"), Category("Appearance"), DefaultValue(false)]
		public bool TrackRightToLeft {
			get { return Track.RightToLeft == RightToLeft.Yes; }
			set { Track.RightToLeft = value ? RightToLeft.Yes : RightToLeft.No; }
		}

		/// <summary>
		/// 右键/中键滑动条，可以重置其值。
		/// </summary>
		private void Track_MouseClick(object sender, MouseEventArgs e) {
			if ((e.Button == MouseButtons.Middle || e.Button == MouseButtons.Right) && e.Clicks == 1) ResetDefaultValue();
		}

		/// <summary>
		/// 双击滑动条，也可以重置其值。
		/// </summary>
		private void Track_MouseDown(object sender, MouseEventArgs e) {
			if (e.Button == MouseButtons.Left && e.Clicks == 1) {
				if (!isWaitingDoubleClick) {
					isWaitingDoubleClick = true;
					doubleClickTimer.Start();
				} else {
					doubleClickTimer.Stop();
					isWaitingDoubleClick = false;
					ResetDefaultValue();
				}
			}
		}

		private const int DOUBLE_CLICK_DURATION = 500;
		private readonly System.Windows.Forms.Timer doubleClickTimer = new System.Windows.Forms.Timer { Interval = DOUBLE_CLICK_DURATION };
		private bool isWaitingDoubleClick = false;

		private void ResetDefaultValue() {
			Value = DefaultValue;
		}

		/// <summary>
		/// 设定数值控件的当前值，并确保不受最大值或最小值限制的干扰。
		/// </summary>
		/// <param name="value">设定值</param>
		/// <param name="def">如果设定失败后的默认值，如果为 null 表示不改变。</param>
		public void SetValue(decimal value, decimal? def = null) {
			if (value < Minimum || value > Maximum) {
				if (def == null || def < Minimum || def > Maximum) return;
				Value = (decimal)def;
			} else Value = value;
		}

		// 自定义值改变事件。
		private EventHandler onValueChanged;
		[Description("在控件中的值更改时发生。"), Category("Action")]
		public event EventHandler ValueChanged {
			add {
				onValueChanged += value;
			}
			remove {
				onValueChanged -= value;
			}
		}
		protected virtual void OnValueChanged(EventArgs e) {
			if (onValueChanged != null) onValueChanged.Invoke(this, e);
		}

		/// <inheritdoc cref="TabPage.ToolTipText" />
		/// <remarks>
		/// 由于用户控件 (<see cref="UserControl" />) 的限制，无法使用外部的 <see cref="System.Windows.Forms.ToolTip.SetToolTip" /> 方法为此控件设置工具提示文本，请改用此属性来设置。
		/// </remarks>
		[Description("当鼠标悬停在此控件上时显示的文本。")]
		public string ToolTipText {
			get {
				return ToolTip.GetToolTip(this);
			}
			set {
				Control[] controls = { this, tableLayoutPanel, Track, Numeric };
				foreach (Control control in controls)
					ToolTip.SetToolTip(control, value);
			}
		}
	}
}
