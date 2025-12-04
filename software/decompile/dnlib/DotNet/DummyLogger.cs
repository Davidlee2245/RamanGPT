using System;
using System.Reflection;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet
{
	// Token: 0x020000BC RID: 188
	public sealed class DummyLogger : ILogger
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x00015966 File Offset: 0x00013B66
		private DummyLogger()
		{
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00015970 File Offset: 0x00013B70
		public DummyLogger(Type exceptionToThrow)
		{
			if (exceptionToThrow != null)
			{
				if (!exceptionToThrow.IsSubclassOf(typeof(Exception)))
				{
					throw new ArgumentException(string.Format("Not a System.Exception sub class: {0}", exceptionToThrow.GetType()));
				}
				this.ctor = exceptionToThrow.GetConstructor(new Type[]
				{
					typeof(string)
				});
				if (this.ctor == null)
				{
					throw new ArgumentException(string.Format("Exception type {0} doesn't have a public constructor that takes a string as the only argument", exceptionToThrow.GetType()));
				}
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000159EB File Offset: 0x00013BEB
		public void Log(object sender, LoggerEvent loggerEvent, string format, params object[] args)
		{
			if (loggerEvent == LoggerEvent.Error && this.ctor != null)
			{
				throw (Exception)this.ctor.Invoke(new object[]
				{
					string.Format(format, args)
				});
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00015A1A File Offset: 0x00013C1A
		public bool IgnoresEvent(LoggerEvent loggerEvent)
		{
			return this.ctor == null || loggerEvent > LoggerEvent.Error;
		}

		// Token: 0x040002AF RID: 687
		private ConstructorInfo ctor;

		// Token: 0x040002B0 RID: 688
		public static readonly DummyLogger NoThrowInstance = new DummyLogger();

		// Token: 0x040002B1 RID: 689
		public static readonly DummyLogger ThrowModuleWriterExceptionOnErrorInstance = new DummyLogger(typeof(ModuleWriterException));
	}
}
