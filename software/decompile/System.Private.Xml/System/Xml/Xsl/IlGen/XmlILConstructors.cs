using System;
using System.Diagnostics;
using System.Reflection;
using System.Security;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000553 RID: 1363
	internal static class XmlILConstructors
	{
		// Token: 0x06003764 RID: 14180 RVA: 0x0017BE48 File Offset: 0x0017AA48
		private static ConstructorInfo GetConstructor(Type className)
		{
			return className.GetConstructor(Array.Empty<Type>());
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x0017BE64 File Offset: 0x0017AA64
		private static ConstructorInfo GetConstructor(Type className, params Type[] args)
		{
			return className.GetConstructor(args);
		}

		// Token: 0x04001E26 RID: 7718
		public static readonly ConstructorInfo DecFromParts = XmlILConstructors.GetConstructor(typeof(decimal), new Type[]
		{
			typeof(int),
			typeof(int),
			typeof(int),
			typeof(bool),
			typeof(byte)
		});

		// Token: 0x04001E27 RID: 7719
		public static readonly ConstructorInfo DecFromInt32 = XmlILConstructors.GetConstructor(typeof(decimal), new Type[]
		{
			typeof(int)
		});

		// Token: 0x04001E28 RID: 7720
		public static readonly ConstructorInfo DecFromInt64 = XmlILConstructors.GetConstructor(typeof(decimal), new Type[]
		{
			typeof(long)
		});

		// Token: 0x04001E29 RID: 7721
		public static readonly ConstructorInfo Debuggable = XmlILConstructors.GetConstructor(typeof(DebuggableAttribute), new Type[]
		{
			typeof(DebuggableAttribute.DebuggingModes)
		});

		// Token: 0x04001E2A RID: 7722
		public static readonly ConstructorInfo NonUserCode = XmlILConstructors.GetConstructor(typeof(DebuggerNonUserCodeAttribute));

		// Token: 0x04001E2B RID: 7723
		public static readonly ConstructorInfo QName = XmlILConstructors.GetConstructor(typeof(XmlQualifiedName), new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001E2C RID: 7724
		public static readonly ConstructorInfo StepThrough = XmlILConstructors.GetConstructor(typeof(DebuggerStepThroughAttribute));

		// Token: 0x04001E2D RID: 7725
		public static readonly ConstructorInfo Transparent = XmlILConstructors.GetConstructor(typeof(SecurityTransparentAttribute));
	}
}
