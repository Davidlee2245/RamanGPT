using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;
using System.Xml.Xsl.Xslt;

namespace System.Xml.Xsl
{
	// Token: 0x020003DA RID: 986
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XslCompiledTransform
	{
		// Token: 0x060028A7 RID: 10407 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public XslCompiledTransform()
		{
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0013F62A File Offset: 0x0013E22A
		public XslCompiledTransform(bool enableDebug)
		{
			this._enableDebug = enableDebug;
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x0013F639 File Offset: 0x0013E239
		private void Reset()
		{
			this._compilerErrorColl = null;
			this._outputSettings = null;
			this._qil = null;
			this._command = null;
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x0013F657 File Offset: 0x0013E257
		[Nullable(2)]
		public XmlWriterSettings OutputSettings
		{
			[NullableContext(2)]
			get
			{
				return this._outputSettings;
			}
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x0013F65F File Offset: 0x0013E25F
		public void Load(XmlReader stylesheet)
		{
			this.Reset();
			this.LoadInternal(stylesheet, XsltSettings.Default, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0013F679 File Offset: 0x0013E279
		[NullableContext(2)]
		public void Load([Nullable(1)] XmlReader stylesheet, XsltSettings settings, XmlResolver stylesheetResolver)
		{
			this.Reset();
			this.LoadInternal(stylesheet, settings, stylesheetResolver);
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x0013F65F File Offset: 0x0013E25F
		public void Load(IXPathNavigable stylesheet)
		{
			this.Reset();
			this.LoadInternal(stylesheet, XsltSettings.Default, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x0013F679 File Offset: 0x0013E279
		[NullableContext(2)]
		public void Load([Nullable(1)] IXPathNavigable stylesheet, XsltSettings settings, XmlResolver stylesheetResolver)
		{
			this.Reset();
			this.LoadInternal(stylesheet, settings, stylesheetResolver);
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x0013F68B File Offset: 0x0013E28B
		public void Load(string stylesheetUri)
		{
			this.Reset();
			if (stylesheetUri == null)
			{
				throw new ArgumentNullException("stylesheetUri");
			}
			this.LoadInternal(stylesheetUri, XsltSettings.Default, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x0013F6B3 File Offset: 0x0013E2B3
		[NullableContext(2)]
		public void Load([Nullable(1)] string stylesheetUri, XsltSettings settings, XmlResolver stylesheetResolver)
		{
			this.Reset();
			if (stylesheetUri == null)
			{
				throw new ArgumentNullException("stylesheetUri");
			}
			this.LoadInternal(stylesheetUri, settings, stylesheetResolver);
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x0013F6D4 File Offset: 0x0013E2D4
		private CompilerErrorCollection LoadInternal(object stylesheet, XsltSettings settings, XmlResolver stylesheetResolver)
		{
			if (stylesheet == null)
			{
				throw new ArgumentNullException("stylesheet");
			}
			if (settings == null)
			{
				settings = XsltSettings.Default;
			}
			this.CompileXsltToQil(stylesheet, settings, stylesheetResolver);
			CompilerError firstError = this.GetFirstError();
			if (firstError != null)
			{
				throw new XslLoadException(firstError);
			}
			if (!settings.CheckOnly)
			{
				this.CompileQilToMsil(settings);
			}
			return this._compilerErrorColl;
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x0013F728 File Offset: 0x0013E328
		[MemberNotNull("_qil")]
		[MemberNotNull("_compilerErrorColl")]
		private void CompileXsltToQil(object stylesheet, XsltSettings settings, XmlResolver stylesheetResolver)
		{
			this._compilerErrorColl = new Compiler(settings, this._enableDebug, null).Compile(stylesheet, stylesheetResolver, out this._qil);
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0013F74C File Offset: 0x0013E34C
		private CompilerError GetFirstError()
		{
			foreach (object obj in this._compilerErrorColl)
			{
				CompilerError compilerError = (CompilerError)obj;
				if (!compilerError.IsWarning)
				{
					return compilerError;
				}
			}
			return null;
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0013F7B0 File Offset: 0x0013E3B0
		private void CompileQilToMsil(XsltSettings settings)
		{
			this._command = new XmlILGenerator().Generate(this._qil, null);
			this._outputSettings = this._command.StaticData.DefaultWriterSettings;
			this._qil = null;
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0013F7E8 File Offset: 0x0013E3E8
		public void Load(Type compiledStylesheet)
		{
			this.Reset();
			if (compiledStylesheet == null)
			{
				throw new ArgumentNullException("compiledStylesheet");
			}
			object[] customAttributes = compiledStylesheet.GetCustomAttributes(typeof(GeneratedCodeAttribute), false);
			GeneratedCodeAttribute generatedCodeAttribute = (customAttributes.Length != 0) ? ((GeneratedCodeAttribute)customAttributes[0]) : null;
			if (generatedCodeAttribute != null && generatedCodeAttribute.Tool == typeof(XslCompiledTransform).FullName)
			{
				if (XslCompiledTransform.s_version < Version.Parse(generatedCodeAttribute.Version))
				{
					throw new ArgumentException(SR.Format(SR.Xslt_IncompatibleCompiledStylesheetVersion, generatedCodeAttribute.Version, XslCompiledTransform.s_version), "compiledStylesheet");
				}
				FieldInfo field = compiledStylesheet.GetField("staticData", BindingFlags.Static | BindingFlags.NonPublic);
				FieldInfo field2 = compiledStylesheet.GetField("ebTypes", BindingFlags.Static | BindingFlags.NonPublic);
				if (field != null && field2 != null)
				{
					byte[] array = field.GetValue(null) as byte[];
					if (array != null)
					{
						MethodInfo method = compiledStylesheet.GetMethod("Execute", BindingFlags.Static | BindingFlags.NonPublic);
						Type[] earlyBoundTypes = (Type[])field2.GetValue(null);
						this.Load(method, array, earlyBoundTypes);
						return;
					}
				}
			}
			if (this._command == null)
			{
				throw new ArgumentException(SR.Format(SR.Xslt_NotCompiledStylesheet, compiledStylesheet.FullName), "compiledStylesheet");
			}
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0013F91C File Offset: 0x0013E51C
		public void Load(MethodInfo executeMethod, byte[] queryData, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] earlyBoundTypes)
		{
			this.Reset();
			if (executeMethod == null)
			{
				throw new ArgumentNullException("executeMethod");
			}
			if (queryData == null)
			{
				throw new ArgumentNullException("queryData");
			}
			DynamicMethod dynamicMethod = executeMethod as DynamicMethod;
			Delegate @delegate = (dynamicMethod != null) ? dynamicMethod.CreateDelegate(typeof(ExecuteDelegate)) : executeMethod.CreateDelegate(typeof(ExecuteDelegate));
			this._command = new XmlILCommand((ExecuteDelegate)@delegate, new XmlQueryStaticData(queryData, earlyBoundTypes));
			this._outputSettings = this._command.StaticData.DefaultWriterSettings;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0013F9B2 File Offset: 0x0013E5B2
		public void Transform(IXPathNavigable input, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.Transform(input, null, results, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0013F9C9 File Offset: 0x0013E5C9
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList arguments, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.Transform(input, arguments, results, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x0013F9E0 File Offset: 0x0013E5E0
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList arguments, TextWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
			{
				this.Transform(input, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
				xmlWriter.Close();
			}
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x0013FA34 File Offset: 0x0013E634
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList arguments, Stream results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
			{
				this.Transform(input, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
				xmlWriter.Close();
			}
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x0013FA88 File Offset: 0x0013E688
		public void Transform(XmlReader input, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.Transform(input, null, results, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x0013FA9F File Offset: 0x0013E69F
		public void Transform(XmlReader input, [Nullable(2)] XsltArgumentList arguments, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.Transform(input, arguments, results, XslCompiledTransform.CreateDefaultResolver());
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x0013FAB8 File Offset: 0x0013E6B8
		public void Transform(XmlReader input, [Nullable(2)] XsltArgumentList arguments, TextWriter results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
			{
				this.Transform(input, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
				xmlWriter.Close();
			}
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x0013FB0C File Offset: 0x0013E70C
		public void Transform(XmlReader input, [Nullable(2)] XsltArgumentList arguments, Stream results)
		{
			XslCompiledTransform.CheckArguments(input, results);
			using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
			{
				this.Transform(input, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
				xmlWriter.Close();
			}
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0013FB60 File Offset: 0x0013E760
		public void Transform(string inputUri, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(inputUri, results);
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				this.Transform(xmlReader, null, results, XslCompiledTransform.CreateDefaultResolver());
			}
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0013FBA8 File Offset: 0x0013E7A8
		public void Transform(string inputUri, [Nullable(2)] XsltArgumentList arguments, XmlWriter results)
		{
			XslCompiledTransform.CheckArguments(inputUri, results);
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				this.Transform(xmlReader, arguments, results, XslCompiledTransform.CreateDefaultResolver());
			}
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0013FBF0 File Offset: 0x0013E7F0
		public void Transform(string inputUri, [Nullable(2)] XsltArgumentList arguments, TextWriter results)
		{
			XslCompiledTransform.CheckArguments(inputUri, results);
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
				{
					this.Transform(xmlReader, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
					xmlWriter.Close();
				}
			}
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0013FC60 File Offset: 0x0013E860
		public void Transform(string inputUri, [Nullable(2)] XsltArgumentList arguments, Stream results)
		{
			XslCompiledTransform.CheckArguments(inputUri, results);
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(results, this.OutputSettings))
				{
					this.Transform(xmlReader, arguments, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
					xmlWriter.Close();
				}
			}
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0013FCD0 File Offset: 0x0013E8D0
		public void Transform(string inputUri, string resultsFile)
		{
			if (inputUri == null)
			{
				throw new ArgumentNullException("inputUri");
			}
			if (resultsFile == null)
			{
				throw new ArgumentNullException("resultsFile");
			}
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(resultsFile, this.OutputSettings))
				{
					this.Transform(xmlReader, null, xmlWriter, XslCompiledTransform.CreateDefaultResolver());
					xmlWriter.Close();
				}
			}
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x0013FD54 File Offset: 0x0013E954
		public void Transform(XmlReader input, [Nullable(2)] XsltArgumentList arguments, XmlWriter results, [Nullable(2)] XmlResolver documentResolver)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.CheckCommand();
			this._command.Execute(input, documentResolver, arguments, results);
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0013FD73 File Offset: 0x0013E973
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList arguments, XmlWriter results, [Nullable(2)] XmlResolver documentResolver)
		{
			XslCompiledTransform.CheckArguments(input, results);
			this.CheckCommand();
			this._command.Execute(input.CreateNavigator(), documentResolver, arguments, results);
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x0013FD97 File Offset: 0x0013E997
		private static void CheckArguments(object input, object results)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x0013FDB5 File Offset: 0x0013E9B5
		private static void CheckArguments(string inputUri, object results)
		{
			if (inputUri == null)
			{
				throw new ArgumentNullException("inputUri");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x0013FDD3 File Offset: 0x0013E9D3
		[MemberNotNull("_command")]
		private void CheckCommand()
		{
			if (this._command == null)
			{
				throw new InvalidOperationException(SR.Xslt_NoStylesheetLoaded);
			}
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x0013FDE8 File Offset: 0x0013E9E8
		private static XmlResolver CreateDefaultResolver()
		{
			if (LocalAppContextSwitches.AllowDefaultResolver)
			{
				return new XmlUrlResolver();
			}
			return XmlNullResolver.Singleton;
		}

		// Token: 0x0400167A RID: 5754
		private static readonly Version s_version = typeof(XslCompiledTransform).Assembly.GetName().Version;

		// Token: 0x0400167B RID: 5755
		private readonly bool _enableDebug;

		// Token: 0x0400167C RID: 5756
		private CompilerErrorCollection _compilerErrorColl;

		// Token: 0x0400167D RID: 5757
		private XmlWriterSettings _outputSettings;

		// Token: 0x0400167E RID: 5758
		private QilExpression _qil;

		// Token: 0x0400167F RID: 5759
		private XmlILCommand _command;
	}
}
