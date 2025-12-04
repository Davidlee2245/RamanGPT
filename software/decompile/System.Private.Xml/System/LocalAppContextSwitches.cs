using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200006C RID: 108
	internal static class LocalAppContextSwitches
	{
		// Token: 0x06000354 RID: 852 RVA: 0x0007AB87 File Offset: 0x00079787
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int cachedSwitchValue)
		{
			return cachedSwitchValue >= 0 && (cachedSwitchValue > 0 || LocalAppContextSwitches.GetCachedSwitchValueInternal(switchName, ref cachedSwitchValue));
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0007ABA0 File Offset: 0x000797A0
		private static bool GetCachedSwitchValueInternal(string switchName, ref int cachedSwitchValue)
		{
			bool switchDefaultValue;
			if (!AppContext.TryGetSwitch(switchName, out switchDefaultValue))
			{
				switchDefaultValue = LocalAppContextSwitches.GetSwitchDefaultValue(switchName);
			}
			bool flag;
			AppContext.TryGetSwitch("TestSwitch.LocalAppContext.DisableCaching", out flag);
			if (!flag)
			{
				cachedSwitchValue = (switchDefaultValue ? 1 : -1);
			}
			return switchDefaultValue;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0007ABDA File Offset: 0x000797DA
		private static bool GetSwitchDefaultValue(string switchName)
		{
			return switchName == "Switch.System.Runtime.Serialization.SerializationGuard" || switchName == "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization";
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0007ABFB File Offset: 0x000797FB
		public static bool DontThrowOnInvalidSurrogatePairs
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContextSwitches.GetCachedSwitchValue("Switch.System.Xml.DontThrowOnInvalidSurrogatePairs", ref LocalAppContextSwitches.s_dontThrowOnInvalidSurrogatePairs);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0007AC0C File Offset: 0x0007980C
		public static bool IgnoreEmptyKeySequences
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContextSwitches.GetCachedSwitchValue("Switch.System.Xml.IgnoreEmptyKeySequencess", ref LocalAppContextSwitches.s_ignoreEmptyKeySequences);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0007AC1D File Offset: 0x0007981D
		public static bool IgnoreKindInUtcTimeSerialization
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContextSwitches.GetCachedSwitchValue("Switch.System.Xml.IgnoreKindInUtcTimeSerialization", ref LocalAppContextSwitches.s_ignoreKindInUtcTimeSerialization);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0007AC2E File Offset: 0x0007982E
		public static bool LimitXPathComplexity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContextSwitches.GetCachedSwitchValue("Switch.System.Xml.LimitXPathComplexity", ref LocalAppContextSwitches.s_limitXPathComplexity);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0007AC3F File Offset: 0x0007983F
		public static bool AllowDefaultResolver
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContextSwitches.GetCachedSwitchValue("Switch.System.Xml.AllowDefaultResolver", ref LocalAppContextSwitches.s_allowDefaultResolver);
			}
		}

		// Token: 0x04000178 RID: 376
		private static int s_dontThrowOnInvalidSurrogatePairs;

		// Token: 0x04000179 RID: 377
		private static int s_ignoreEmptyKeySequences;

		// Token: 0x0400017A RID: 378
		private static int s_ignoreKindInUtcTimeSerialization;

		// Token: 0x0400017B RID: 379
		private static int s_limitXPathComplexity;

		// Token: 0x0400017C RID: 380
		private static int s_allowDefaultResolver;
	}
}
