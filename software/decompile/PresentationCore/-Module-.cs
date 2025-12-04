using System;
using System.Reflection;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0008446C File Offset: 0x00082A6C
	static <Module>()
	{
		Type type = Assembly.GetExecutingAssembly().GetType("ModuleInitializer");
		bool flag = type != null;
		if (flag)
		{
			MethodInfo method = type.GetMethod("Initialize", BindingFlags.Static | BindingFlags.Public);
			bool flag2 = method != null;
			if (flag2)
			{
				try
				{
					method.Invoke(null, null);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
