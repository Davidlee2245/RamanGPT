using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xaml;

namespace System.Windows.Diagnostics
{
	// Token: 0x02000574 RID: 1396
	internal static class XamlSourceInfoHelper
	{
		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600384F RID: 14415 RVA: 0x00149FD2 File Offset: 0x001485D2
		internal static bool IsXamlSourceInfoEnabled
		{
			get
			{
				return XamlSourceInfoHelper.s_sourceInfoTable != null;
			}
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x00149FDC File Offset: 0x001485DC
		static XamlSourceInfoHelper()
		{
			XamlSourceInfoHelper.InitializeEnableXamlSourceInfo(null);
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x00149FEE File Offset: 0x001485EE
		private static void InitializeEnableXamlSourceInfo(string value)
		{
			if (VisualDiagnostics.IsEnabled && VisualDiagnostics.IsEnvironmentVariableSet(value, "ENABLE_XAML_DIAGNOSTICS_SOURCE_INFO") && XamlSourceInfoHelper.InitializeXamlObjectEventArgs())
			{
				XamlSourceInfoHelper.s_sourceInfoTable = new ConditionalWeakTable<object, XamlSourceInfo>();
				return;
			}
			XamlSourceInfoHelper.s_sourceInfoTable = null;
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x0014A01C File Offset: 0x0014861C
		private static bool InitializeXamlObjectEventArgs()
		{
			Type typeFromHandle = typeof(XamlObjectEventArgs);
			XamlSourceInfoHelper.s_sourceBamlUriProperty = typeFromHandle.GetProperty("SourceBamlUri", BindingFlags.Instance | BindingFlags.Public);
			XamlSourceInfoHelper.s_elementLineNumberProperty = typeFromHandle.GetProperty("ElementLineNumber", BindingFlags.Instance | BindingFlags.Public);
			XamlSourceInfoHelper.s_elementLinePositionProperty = typeFromHandle.GetProperty("ElementLinePosition", BindingFlags.Instance | BindingFlags.Public);
			return !(XamlSourceInfoHelper.s_sourceBamlUriProperty == null) && !(XamlSourceInfoHelper.s_sourceBamlUriProperty.PropertyType != typeof(Uri)) && !(XamlSourceInfoHelper.s_elementLineNumberProperty == null) && !(XamlSourceInfoHelper.s_elementLineNumberProperty.PropertyType != typeof(int)) && !(XamlSourceInfoHelper.s_elementLinePositionProperty == null) && !(XamlSourceInfoHelper.s_elementLinePositionProperty.PropertyType != typeof(int));
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x0014A0E4 File Offset: 0x001486E4
		internal static void SetXamlSourceInfo(object obj, XamlObjectEventArgs args, Uri overrideSourceUri)
		{
			if (XamlSourceInfoHelper.s_sourceInfoTable != null && args != null)
			{
				Uri sourceUri = overrideSourceUri ?? ((Uri)XamlSourceInfoHelper.s_sourceBamlUriProperty.GetValue(args));
				int elementLineNumber = (int)XamlSourceInfoHelper.s_elementLineNumberProperty.GetValue(args);
				int elementLinePosition = (int)XamlSourceInfoHelper.s_elementLinePositionProperty.GetValue(args);
				XamlSourceInfoHelper.SetXamlSourceInfo(obj, sourceUri, elementLineNumber, elementLinePosition);
			}
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x0014A13C File Offset: 0x0014873C
		internal static void SetXamlSourceInfo(object obj, Uri sourceUri, int elementLineNumber, int elementLinePosition)
		{
			if (XamlSourceInfoHelper.s_sourceInfoTable != null && obj != null && (elementLineNumber != 0 || elementLinePosition != 0))
			{
				if (obj is string || obj.GetType().IsValueType)
				{
					return;
				}
				object obj2 = XamlSourceInfoHelper.s_lock;
				lock (obj2)
				{
					XamlSourceInfoHelper.s_sourceInfoTable.Remove(obj);
					XamlSourceInfoHelper.s_sourceInfoTable.Add(obj, new XamlSourceInfo(sourceUri, elementLineNumber, elementLinePosition));
				}
			}
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x0014A1BC File Offset: 0x001487BC
		internal static XamlSourceInfo GetXamlSourceInfo(object obj)
		{
			XamlSourceInfo result = null;
			if (XamlSourceInfoHelper.s_sourceInfoTable != null && obj != null && XamlSourceInfoHelper.s_sourceInfoTable.TryGetValue(obj, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0400245E RID: 9310
		public const string XamlSourceInfoEnvironmentVariable = "ENABLE_XAML_DIAGNOSTICS_SOURCE_INFO";

		// Token: 0x0400245F RID: 9311
		private static ConditionalWeakTable<object, XamlSourceInfo> s_sourceInfoTable;

		// Token: 0x04002460 RID: 9312
		private static object s_lock = new object();

		// Token: 0x04002461 RID: 9313
		private static PropertyInfo s_sourceBamlUriProperty;

		// Token: 0x04002462 RID: 9314
		private static PropertyInfo s_elementLineNumberProperty;

		// Token: 0x04002463 RID: 9315
		private static PropertyInfo s_elementLinePositionProperty;
	}
}
