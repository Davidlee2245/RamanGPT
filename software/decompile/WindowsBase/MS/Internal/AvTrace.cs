using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x02000039 RID: 57
	internal class AvTrace
	{
		// Token: 0x0600032F RID: 815 RVA: 0x0002F7AB File Offset: 0x0002DDAB
		public AvTrace(GetTraceSourceDelegate getTraceSourceDelegate, ClearTraceSourceDelegate clearTraceSourceDelegate)
		{
			this._getTraceSourceDelegate = getTraceSourceDelegate;
			this._clearTraceSourceDelegate = clearTraceSourceDelegate;
			PresentationTraceSources.TraceRefresh += this.Refresh;
			this.Initialize();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0002F7D8 File Offset: 0x0002DDD8
		public void Refresh()
		{
			AvTrace._enabledInRegistry = null;
			this.Initialize();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0002F7EB File Offset: 0x0002DDEB
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0002F7F3 File Offset: 0x0002DDF3
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0002F7FB File Offset: 0x0002DDFB
		public bool SuppressGeneratedParameters
		{
			get
			{
				return this._suppressGeneratedParameters;
			}
			set
			{
				this._suppressGeneratedParameters = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0002F804 File Offset: 0x0002DE04
		public bool IsEnabledOverride
		{
			get
			{
				return this._traceSource != null;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0002F80F File Offset: 0x0002DE0F
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0002F818 File Offset: 0x0002DE18
		public bool EnabledByDebugger
		{
			get
			{
				return this._enabledByDebugger;
			}
			set
			{
				this._enabledByDebugger = value;
				if (this._enabledByDebugger)
				{
					if (!this.IsEnabled && AvTrace.IsDebuggerAttached())
					{
						this._isEnabled = true;
						return;
					}
				}
				else if (this.IsEnabled && !AvTrace.IsWpfTracingEnabledInRegistry() && !AvTrace._hasBeenRefreshed)
				{
					this._isEnabled = false;
				}
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0002F868 File Offset: 0x0002DE68
		public static void OnRefresh()
		{
			AvTrace._hasBeenRefreshed = true;
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000338 RID: 824 RVA: 0x0002F870 File Offset: 0x0002DE70
		// (remove) Token: 0x06000339 RID: 825 RVA: 0x0002F8A8 File Offset: 0x0002DEA8
		public event AvTraceEventHandler TraceExtraMessages;

		// Token: 0x0600033A RID: 826 RVA: 0x0002F8E0 File Offset: 0x0002DEE0
		private void Initialize()
		{
			if (AvTrace.ShouldCreateTraceSources())
			{
				this._traceSource = this._getTraceSourceDelegate();
				this._isEnabled = (AvTrace.IsWpfTracingEnabledInRegistry() || AvTrace._hasBeenRefreshed || this._enabledByDebugger);
				return;
			}
			this._clearTraceSourceDelegate();
			this._traceSource = null;
			this._isEnabled = false;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0002F93C File Offset: 0x0002DF3C
		private static bool ShouldCreateTraceSources()
		{
			return AvTrace.IsWpfTracingEnabledInRegistry() || AvTrace.IsDebuggerAttached() || AvTrace._hasBeenRefreshed;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0002F958 File Offset: 0x0002DF58
		[FriendAccessAllowed]
		internal static bool IsWpfTracingEnabledInRegistry()
		{
			if (AvTrace._enabledInRegistry == null)
			{
				bool value = false;
				object obj = SecurityHelper.ReadRegistryValue(Registry.CurrentUser, "Software\\Microsoft\\Tracing\\WPF", "ManagedTracing");
				if (obj is int && (int)obj == 1)
				{
					value = true;
				}
				AvTrace._enabledInRegistry = new bool?(value);
			}
			return AvTrace._enabledInRegistry.Value;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0002F9B0 File Offset: 0x0002DFB0
		internal static bool IsDebuggerAttached()
		{
			return Debugger.IsAttached || SafeNativeMethods.IsDebuggerPresent();
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0002F9C0 File Offset: 0x0002DFC0
		public string Trace(TraceEventType type, int eventId, string message, string[] labels, object[] parameters)
		{
			if (this._traceSource == null || !this._traceSource.Switch.ShouldTrace(type))
			{
				return null;
			}
			AvTraceBuilder avTraceBuilder = new AvTraceBuilder(AvTrace.AntiFormat(message));
			ArrayList arrayList = new ArrayList();
			int num = 0;
			if (parameters != null && labels != null && labels.Length != 0)
			{
				int num2 = 1;
				int num3 = 0;
				while (num2 < labels.Length && num3 < parameters.Length)
				{
					avTraceBuilder.Append(string.Concat(new string[]
					{
						"; {",
						num++.ToString(),
						"}='{",
						num++.ToString(),
						"}'"
					}));
					if (parameters[num3] == null)
					{
						parameters[num3] = "<null>";
					}
					else if (!this.SuppressGeneratedParameters && parameters[num3].GetType() != typeof(string) && !(parameters[num3] is ValueType) && !(parameters[num3] is Type) && !(parameters[num3] is DependencyProperty))
					{
						avTraceBuilder.Append(string.Concat(new string[]
						{
							"; ",
							labels[num2].ToString(),
							".HashCode='",
							AvTrace.GetHashCodeHelper(parameters[num3]).ToString(),
							"'"
						}));
						avTraceBuilder.Append(string.Concat(new string[]
						{
							"; ",
							labels[num2].ToString(),
							".Type='",
							AvTrace.GetTypeHelper(parameters[num3]).ToString(),
							"'"
						}));
					}
					arrayList.Add(labels[num2]);
					arrayList.Add(parameters[num3]);
					num2++;
					num3++;
				}
				if (this.TraceExtraMessages != null && num3 < parameters.Length)
				{
					this.TraceExtraMessages(avTraceBuilder, parameters, num3);
				}
			}
			string text = avTraceBuilder.ToString();
			this._traceSource.TraceEvent(type, eventId, text, arrayList.ToArray());
			if (AvTrace.IsDebuggerAttached())
			{
				this._traceSource.Flush();
			}
			return text;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0002FBEF File Offset: 0x0002E1EF
		public void TraceStartStop(int eventID, string message, string[] labels, object[] parameters)
		{
			this.Trace(TraceEventType.Start, eventID, message, labels, parameters);
			this._traceSource.TraceEvent(TraceEventType.Stop, eventID);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0002FC14 File Offset: 0x0002E214
		public static string ToStringHelper(object value)
		{
			if (value == null)
			{
				return "<null>";
			}
			string s;
			try
			{
				s = value.ToString();
			}
			catch
			{
				s = "<unprintable>";
			}
			return AvTrace.AntiFormat(s);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0002FC54 File Offset: 0x0002E254
		public static string AntiFormat(string s)
		{
			int i = s.IndexOfAny(AvTrace.FormatChars);
			if (i < 0)
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = s.Length - 1;
			while (i >= 0)
			{
				if (i < num2 && s[i] == s[i + 1])
				{
					i = s.IndexOfAny(AvTrace.FormatChars, i + 2);
				}
				else
				{
					stringBuilder.Append(s.Substring(num, i - num + 1));
					stringBuilder.Append(s[i]);
					num = i + 1;
					i = s.IndexOfAny(AvTrace.FormatChars, num);
				}
			}
			if (num <= num2)
			{
				stringBuilder.Append(s.Substring(num));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0002FCFB File Offset: 0x0002E2FB
		public static string TypeName(object value)
		{
			if (value == null)
			{
				return "<null>";
			}
			return value.GetType().Name;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0002FD14 File Offset: 0x0002E314
		public static int GetHashCodeHelper(object value)
		{
			int result;
			try
			{
				result = ((value != null) ? value.GetHashCode() : 0);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalApplicationException(ex))
				{
					throw;
				}
				result = 0;
			}
			return result;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0002FD50 File Offset: 0x0002E350
		public static Type GetTypeHelper(object value)
		{
			if (value == null)
			{
				return typeof(ValueType);
			}
			return value.GetType();
		}

		// Token: 0x0400085B RID: 2139
		private bool _isEnabled;

		// Token: 0x0400085C RID: 2140
		private bool _enabledByDebugger;

		// Token: 0x0400085D RID: 2141
		private bool _suppressGeneratedParameters;

		// Token: 0x0400085E RID: 2142
		private static bool _hasBeenRefreshed = false;

		// Token: 0x0400085F RID: 2143
		private GetTraceSourceDelegate _getTraceSourceDelegate;

		// Token: 0x04000860 RID: 2144
		private ClearTraceSourceDelegate _clearTraceSourceDelegate;

		// Token: 0x04000861 RID: 2145
		private TraceSource _traceSource;

		// Token: 0x04000862 RID: 2146
		private static bool? _enabledInRegistry = null;

		// Token: 0x04000863 RID: 2147
		private static char[] FormatChars = new char[]
		{
			'{',
			'}'
		};
	}
}
