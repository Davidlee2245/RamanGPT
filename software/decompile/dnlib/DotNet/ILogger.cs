using System;

namespace dnlib.DotNet
{
	// Token: 0x020000BB RID: 187
	public interface ILogger
	{
		// Token: 0x0600083D RID: 2109
		void Log(object sender, LoggerEvent loggerEvent, string format, params object[] args);

		// Token: 0x0600083E RID: 2110
		bool IgnoresEvent(LoggerEvent loggerEvent);
	}
}
