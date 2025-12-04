using System;

namespace System.Windows.Media
{
	// Token: 0x0200067C RID: 1660
	public sealed class MediaScriptCommandEventArgs : EventArgs
	{
		// Token: 0x0600423E RID: 16958 RVA: 0x00167FD1 File Offset: 0x001665D1
		internal MediaScriptCommandEventArgs(string parameterType, string parameterValue)
		{
			if (parameterType == null)
			{
				throw new ArgumentNullException("parameterType");
			}
			if (parameterValue == null)
			{
				throw new ArgumentNullException("parameterValue");
			}
			this._parameterType = parameterType;
			this._parameterValue = parameterValue;
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x00168003 File Offset: 0x00166603
		public string ParameterType
		{
			get
			{
				return this._parameterType;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06004240 RID: 16960 RVA: 0x0016800B File Offset: 0x0016660B
		public string ParameterValue
		{
			get
			{
				return this._parameterValue;
			}
		}

		// Token: 0x040029D2 RID: 10706
		private string _parameterType;

		// Token: 0x040029D3 RID: 10707
		private string _parameterValue;
	}
}
