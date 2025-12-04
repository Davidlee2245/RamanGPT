using System;
using System.Globalization;
using System.Text;

namespace MS.Internal
{
	// Token: 0x0200003B RID: 59
	internal class AvTraceBuilder
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0002FD8E File Offset: 0x0002E38E
		public AvTraceBuilder()
		{
			this._sb = new StringBuilder();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0002FDA1 File Offset: 0x0002E3A1
		public AvTraceBuilder(string message)
		{
			this._sb = new StringBuilder(message);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0002FDB5 File Offset: 0x0002E3B5
		public void Append(string message)
		{
			this._sb.Append(message);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0002FDC4 File Offset: 0x0002E3C4
		public void AppendFormat(string message, params object[] args)
		{
			object[] array = new object[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				string text = args[i] as string;
				array[i] = ((text != null) ? text : AvTrace.ToStringHelper(args[i]));
			}
			this._sb.AppendFormat(CultureInfo.InvariantCulture, message, array);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0002FE15 File Offset: 0x0002E415
		public void AppendFormat(string message, object arg1)
		{
			this._sb.AppendFormat(CultureInfo.InvariantCulture, message, new object[]
			{
				AvTrace.ToStringHelper(arg1)
			});
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0002FE38 File Offset: 0x0002E438
		public void AppendFormat(string message, object arg1, object arg2)
		{
			this._sb.AppendFormat(CultureInfo.InvariantCulture, message, new object[]
			{
				AvTrace.ToStringHelper(arg1),
				AvTrace.ToStringHelper(arg2)
			});
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0002FE64 File Offset: 0x0002E464
		public void AppendFormat(string message, string arg1)
		{
			this._sb.AppendFormat(CultureInfo.InvariantCulture, message, new object[]
			{
				AvTrace.AntiFormat(arg1)
			});
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0002FE87 File Offset: 0x0002E487
		public void AppendFormat(string message, string arg1, string arg2)
		{
			this._sb.AppendFormat(CultureInfo.InvariantCulture, message, new object[]
			{
				AvTrace.AntiFormat(arg1),
				AvTrace.AntiFormat(arg2)
			});
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0002FEB3 File Offset: 0x0002E4B3
		public override string ToString()
		{
			return this._sb.ToString();
		}

		// Token: 0x04000864 RID: 2148
		private StringBuilder _sb;
	}
}
