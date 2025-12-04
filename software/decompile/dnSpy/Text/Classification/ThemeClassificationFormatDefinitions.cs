using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C0 RID: 448
	internal static class ThemeClassificationFormatDefinitions
	{
		// Token: 0x0400053F RID: 1343
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("natural language")]
		private static ClassificationTypeDefinition NaturalLanguageClassificationTypeDefinition;

		// Token: 0x04000540 RID: 1344
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("formal language")]
		private static ClassificationTypeDefinition FormalLanguageClassificationTypeDefinition;

		// Token: 0x04000541 RID: 1345
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("literal")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LiteralClassificationTypeDefinition;

		// Token: 0x04000542 RID: 1346
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("identifier")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition IdentifierClassificationTypeDefinition;

		// Token: 0x04000543 RID: 1347
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("other")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition OtherClassificationTypeDefinition;

		// Token: 0x04000544 RID: 1348
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("whitespace")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition WhiteSpaceClassificationTypeDefinition;

		// Token: 0x04000545 RID: 1349
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("text")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TextClassificationTypeDefinition;

		// Token: 0x04000546 RID: 1350
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("operator")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition OperatorClassificationTypeDefinition;

		// Token: 0x04000547 RID: 1351
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("punctuation")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition PunctuationClassificationTypeDefinition;

		// Token: 0x04000548 RID: 1352
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("number")]
		[BaseDefinition("literal")]
		private static ClassificationTypeDefinition NumberClassificationTypeDefinition;

		// Token: 0x04000549 RID: 1353
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("comment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CommentClassificationTypeDefinition;

		// Token: 0x0400054A RID: 1354
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("keyword")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition KeywordClassificationTypeDefinition;

		// Token: 0x0400054B RID: 1355
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("string")]
		[BaseDefinition("literal")]
		private static ClassificationTypeDefinition StringClassificationTypeDefinition;

		// Token: 0x0400054C RID: 1356
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("string - verbatim")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition VerbatimStringClassificationTypeDefinition;

		// Token: 0x0400054D RID: 1357
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("character")]
		[BaseDefinition("literal")]
		private static ClassificationTypeDefinition CharClassificationTypeDefinition;

		// Token: 0x0400054E RID: 1358
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Namespace")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition NamespaceClassificationTypeDefinition;

		// Token: 0x0400054F RID: 1359
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("class name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TypeClassificationTypeDefinition;

		// Token: 0x04000550 RID: 1360
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SealedType")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SealedTypeClassificationTypeDefinition;

		// Token: 0x04000551 RID: 1361
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-StaticType")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition StaticTypeClassificationTypeDefinition;

		// Token: 0x04000552 RID: 1362
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("delegate name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DelegateClassificationTypeDefinition;

		// Token: 0x04000553 RID: 1363
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("enum name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition EnumClassificationTypeDefinition;

		// Token: 0x04000554 RID: 1364
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("interface name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InterfaceClassificationTypeDefinition;

		// Token: 0x04000555 RID: 1365
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("struct name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ValueTypeClassificationTypeDefinition;

		// Token: 0x04000556 RID: 1366
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("module name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ModuleClassificationTypeDefinition;

		// Token: 0x04000557 RID: 1367
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("type parameter name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TypeGenericParameterClassificationTypeDefinition;

		// Token: 0x04000558 RID: 1368
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-MethodGenericParameter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition MethodGenericParameterClassificationTypeDefinition;

		// Token: 0x04000559 RID: 1369
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InstanceMethod")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InstanceMethodClassificationTypeDefinition;

		// Token: 0x0400055A RID: 1370
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-StaticMethod")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition StaticMethodClassificationTypeDefinition;

		// Token: 0x0400055B RID: 1371
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ExtensionMethod")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ExtensionMethodClassificationTypeDefinition;

		// Token: 0x0400055C RID: 1372
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InstanceField")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InstanceFieldClassificationTypeDefinition;

		// Token: 0x0400055D RID: 1373
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-EnumField")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition EnumFieldClassificationTypeDefinition;

		// Token: 0x0400055E RID: 1374
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-LiteralField")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LiteralFieldClassificationTypeDefinition;

		// Token: 0x0400055F RID: 1375
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-StaticField")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition StaticFieldClassificationTypeDefinition;

		// Token: 0x04000560 RID: 1376
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InstanceEvent")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InstanceEventClassificationTypeDefinition;

		// Token: 0x04000561 RID: 1377
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-StaticEvent")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition StaticEventClassificationTypeDefinition;

		// Token: 0x04000562 RID: 1378
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InstanceProperty")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InstancePropertyClassificationTypeDefinition;

		// Token: 0x04000563 RID: 1379
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-StaticProperty")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition StaticPropertyClassificationTypeDefinition;

		// Token: 0x04000564 RID: 1380
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Local")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LocalClassificationTypeDefinition;

		// Token: 0x04000565 RID: 1381
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Parameter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ParameterClassificationTypeDefinition;

		// Token: 0x04000566 RID: 1382
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("preprocessor keyword")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition PreprocessorKeywordClassificationTypeDefinition;

		// Token: 0x04000567 RID: 1383
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("preprocessor text")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition PreprocessorTextClassificationTypeDefinition;

		// Token: 0x04000568 RID: 1384
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Label")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LabelClassificationTypeDefinition;

		// Token: 0x04000569 RID: 1385
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-OpCode")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition OpCodeClassificationTypeDefinition;

		// Token: 0x0400056A RID: 1386
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ILDirective")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ILDirectiveClassificationTypeDefinition;

		// Token: 0x0400056B RID: 1387
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ILModule")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ILModuleClassificationTypeDefinition;

		// Token: 0x0400056C RID: 1388
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("excluded code")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ExcludedCodeClassificationTypeDefinition;

		// Token: 0x0400056D RID: 1389
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - attribute name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentAttributeNameClassificationTypeDefinition;

		// Token: 0x0400056E RID: 1390
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - attribute quotes")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentAttributeQuotesClassificationTypeDefinition;

		// Token: 0x0400056F RID: 1391
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - attribute value")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentAttributeValueClassificationTypeDefinition;

		// Token: 0x04000570 RID: 1392
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - cdata section")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentCDataSectionClassificationTypeDefinition;

		// Token: 0x04000571 RID: 1393
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - comment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentCommentClassificationTypeDefinition;

		// Token: 0x04000572 RID: 1394
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - delimiter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentDelimiterClassificationTypeDefinition;

		// Token: 0x04000573 RID: 1395
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - entity reference")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentEntityReferenceClassificationTypeDefinition;

		// Token: 0x04000574 RID: 1396
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentNameClassificationTypeDefinition;

		// Token: 0x04000575 RID: 1397
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - processing instruction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentProcessingInstructionClassificationTypeDefinition;

		// Token: 0x04000576 RID: 1398
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml doc comment - text")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocCommentTextClassificationTypeDefinition;

		// Token: 0x04000577 RID: 1399
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - attribute name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralAttributeNameClassificationTypeDefinition;

		// Token: 0x04000578 RID: 1400
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - attribute quotes")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralAttributeQuotesClassificationTypeDefinition;

		// Token: 0x04000579 RID: 1401
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - attribute value")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralAttributeValueClassificationTypeDefinition;

		// Token: 0x0400057A RID: 1402
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - cdata section")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralCDataSectionClassificationTypeDefinition;

		// Token: 0x0400057B RID: 1403
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - comment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralCommentClassificationTypeDefinition;

		// Token: 0x0400057C RID: 1404
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - delimiter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralDelimiterClassificationTypeDefinition;

		// Token: 0x0400057D RID: 1405
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - embedded expression")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralEmbeddedExpressionClassificationTypeDefinition;

		// Token: 0x0400057E RID: 1406
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - entity reference")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralEntityReferenceClassificationTypeDefinition;

		// Token: 0x0400057F RID: 1407
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - name")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralNameClassificationTypeDefinition;

		// Token: 0x04000580 RID: 1408
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - processing instruction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralProcessingInstructionClassificationTypeDefinition;

		// Token: 0x04000581 RID: 1409
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("xml literal - text")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlLiteralTextClassificationTypeDefinition;

		// Token: 0x04000582 RID: 1410
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlAttribute")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlAttributeClassificationTypeDefinition;

		// Token: 0x04000583 RID: 1411
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlAttributeQuotes")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlAttributeQuotesClassificationTypeDefinition;

		// Token: 0x04000584 RID: 1412
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlAttributeValue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlAttributeValueClassificationTypeDefinition;

		// Token: 0x04000585 RID: 1413
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlCDataSection")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlCDataSectionClassificationTypeDefinition;

		// Token: 0x04000586 RID: 1414
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlComment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlCommentClassificationTypeDefinition;

		// Token: 0x04000587 RID: 1415
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlDelimiter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDelimiterClassificationTypeDefinition;

		// Token: 0x04000588 RID: 1416
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlKeyword")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlKeywordClassificationTypeDefinition;

		// Token: 0x04000589 RID: 1417
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlNameClassificationTypeDefinition;

		// Token: 0x0400058A RID: 1418
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlProcessingInstruction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlProcessingInstructionClassificationTypeDefinition;

		// Token: 0x0400058B RID: 1419
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlTextClassificationTypeDefinition;

		// Token: 0x0400058C RID: 1420
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlAttribute")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlAttributeClassificationTypeDefinition;

		// Token: 0x0400058D RID: 1421
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlAttributeQuotes")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlAttributeQuotesClassificationTypeDefinition;

		// Token: 0x0400058E RID: 1422
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlAttributeValue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlAttributeValueClassificationTypeDefinition;

		// Token: 0x0400058F RID: 1423
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlCDataSection")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlCDataSectionClassificationTypeDefinition;

		// Token: 0x04000590 RID: 1424
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlComment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlCommentClassificationTypeDefinition;

		// Token: 0x04000591 RID: 1425
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlDelimiter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlDelimiterClassificationTypeDefinition;

		// Token: 0x04000592 RID: 1426
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlKeyword")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlKeywordClassificationTypeDefinition;

		// Token: 0x04000593 RID: 1427
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlMarkupExtensionClass")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlMarkupExtensionClassClassificationTypeDefinition;

		// Token: 0x04000594 RID: 1428
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlMarkupExtensionParameterName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlMarkupExtensionParameterNameClassificationTypeDefinition;

		// Token: 0x04000595 RID: 1429
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlMarkupExtensionParameterValue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlMarkupExtensionParameterValueClassificationTypeDefinition;

		// Token: 0x04000596 RID: 1430
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlNameClassificationTypeDefinition;

		// Token: 0x04000597 RID: 1431
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlProcessingInstruction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlProcessingInstructionClassificationTypeDefinition;

		// Token: 0x04000598 RID: 1432
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XamlText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XamlTextClassificationTypeDefinition;

		// Token: 0x04000599 RID: 1433
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-XmlDocToolTipHeader")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition XmlDocToolTipHeaderClassificationTypeDefinition;

		// Token: 0x0400059A RID: 1434
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Assembly")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AssemblyClassificationTypeDefinition;

		// Token: 0x0400059B RID: 1435
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AssemblyExe")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AssemblyExeClassificationTypeDefinition;

		// Token: 0x0400059C RID: 1436
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AssemblyModule")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AssemblyModuleClassificationTypeDefinition;

		// Token: 0x0400059D RID: 1437
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DirectoryPart")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DirectoryPartClassificationTypeDefinition;

		// Token: 0x0400059E RID: 1438
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-FileNameNoExtension")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition FileNameNoExtensionClassificationTypeDefinition;

		// Token: 0x0400059F RID: 1439
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-FileExtension")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition FileExtensionClassificationTypeDefinition;

		// Token: 0x040005A0 RID: 1440
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Error")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ErrorClassificationTypeDefinition;

		// Token: 0x040005A1 RID: 1441
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ToStringEval")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ToStringEvalClassificationTypeDefinition;

		// Token: 0x040005A2 RID: 1442
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplPrompt1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplPrompt1ClassificationTypeDefinition;

		// Token: 0x040005A3 RID: 1443
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplPrompt2")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplPrompt2ClassificationTypeDefinition;

		// Token: 0x040005A4 RID: 1444
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplOutputText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplOutputTextClassificationTypeDefinition;

		// Token: 0x040005A5 RID: 1445
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplScriptOutputText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplScriptOutputTextClassificationTypeDefinition;

		// Token: 0x040005A6 RID: 1446
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Black")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlackClassificationTypeDefinition;

		// Token: 0x040005A7 RID: 1447
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Blue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlueClassificationTypeDefinition;

		// Token: 0x040005A8 RID: 1448
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Cyan")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CyanClassificationTypeDefinition;

		// Token: 0x040005A9 RID: 1449
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkBlue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkBlueClassificationTypeDefinition;

		// Token: 0x040005AA RID: 1450
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkCyan")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkCyanClassificationTypeDefinition;

		// Token: 0x040005AB RID: 1451
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkGray")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkGrayClassificationTypeDefinition;

		// Token: 0x040005AC RID: 1452
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkGreen")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkGreenClassificationTypeDefinition;

		// Token: 0x040005AD RID: 1453
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkMagenta")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkMagentaClassificationTypeDefinition;

		// Token: 0x040005AE RID: 1454
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkRed")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkRedClassificationTypeDefinition;

		// Token: 0x040005AF RID: 1455
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DarkYellow")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DarkYellowClassificationTypeDefinition;

		// Token: 0x040005B0 RID: 1456
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Gray")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition GrayClassificationTypeDefinition;

		// Token: 0x040005B1 RID: 1457
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Green")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition GreenClassificationTypeDefinition;

		// Token: 0x040005B2 RID: 1458
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Magenta")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition MagentaClassificationTypeDefinition;

		// Token: 0x040005B3 RID: 1459
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Red")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition RedClassificationTypeDefinition;

		// Token: 0x040005B4 RID: 1460
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-White")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition WhiteClassificationTypeDefinition;

		// Token: 0x040005B5 RID: 1461
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-Yellow")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition YellowClassificationTypeDefinition;

		// Token: 0x040005B6 RID: 1462
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvBlack")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvBlackClassificationTypeDefinition;

		// Token: 0x040005B7 RID: 1463
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvBlue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvBlueClassificationTypeDefinition;

		// Token: 0x040005B8 RID: 1464
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvCyan")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvCyanClassificationTypeDefinition;

		// Token: 0x040005B9 RID: 1465
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkBlue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkBlueClassificationTypeDefinition;

		// Token: 0x040005BA RID: 1466
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkCyan")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkCyanClassificationTypeDefinition;

		// Token: 0x040005BB RID: 1467
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkGray")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkGrayClassificationTypeDefinition;

		// Token: 0x040005BC RID: 1468
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkGreen")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkGreenClassificationTypeDefinition;

		// Token: 0x040005BD RID: 1469
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkMagenta")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkMagentaClassificationTypeDefinition;

		// Token: 0x040005BE RID: 1470
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkRed")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkRedClassificationTypeDefinition;

		// Token: 0x040005BF RID: 1471
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvDarkYellow")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvDarkYellowClassificationTypeDefinition;

		// Token: 0x040005C0 RID: 1472
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvGray")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvGrayClassificationTypeDefinition;

		// Token: 0x040005C1 RID: 1473
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvGreen")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvGreenClassificationTypeDefinition;

		// Token: 0x040005C2 RID: 1474
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvMagenta")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvMagentaClassificationTypeDefinition;

		// Token: 0x040005C3 RID: 1475
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvRed")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvRedClassificationTypeDefinition;

		// Token: 0x040005C4 RID: 1476
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvWhite")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvWhiteClassificationTypeDefinition;

		// Token: 0x040005C5 RID: 1477
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InvYellow")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InvYellowClassificationTypeDefinition;

		// Token: 0x040005C6 RID: 1478
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogExceptionHandled")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogExceptionHandledClassificationTypeDefinition;

		// Token: 0x040005C7 RID: 1479
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogExceptionUnhandled")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogExceptionUnhandledClassificationTypeDefinition;

		// Token: 0x040005C8 RID: 1480
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogStepFiltering")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogStepFilteringClassificationTypeDefinition;

		// Token: 0x040005C9 RID: 1481
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogLoadModule")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogLoadModuleClassificationTypeDefinition;

		// Token: 0x040005CA RID: 1482
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogUnloadModule")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogUnloadModuleClassificationTypeDefinition;

		// Token: 0x040005CB RID: 1483
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogExitProcess")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogExitProcessClassificationTypeDefinition;

		// Token: 0x040005CC RID: 1484
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogExitThread")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogExitThreadClassificationTypeDefinition;

		// Token: 0x040005CD RID: 1485
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogProgramOutput")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogProgramOutputClassificationTypeDefinition;

		// Token: 0x040005CE RID: 1486
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogMDA")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogMDAClassificationTypeDefinition;

		// Token: 0x040005CF RID: 1487
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogTimestamp")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogTimestampClassificationTypeDefinition;

		// Token: 0x040005D0 RID: 1488
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogTrace")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogTraceClassificationTypeDefinition;

		// Token: 0x040005D1 RID: 1489
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugLogExtensionMessage")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugLogExtensionMessageClassificationTypeDefinition;

		// Token: 0x040005D2 RID: 1490
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("line number")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LineNumberClassificationTypeDefinition;

		// Token: 0x040005D3 RID: 1491
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplLineNumberInput1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplLineNumberInput1ClassificationTypeDefinition;

		// Token: 0x040005D4 RID: 1492
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplLineNumberInput2")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplLineNumberInput2ClassificationTypeDefinition;

		// Token: 0x040005D5 RID: 1493
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ReplLineNumberOutput")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ReplLineNumberOutputClassificationTypeDefinition;

		// Token: 0x040005D6 RID: 1494
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-VisibleWhitespace")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition VisibleWhitespaceClassificationTypeDefinition;

		// Token: 0x040005D7 RID: 1495
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedTextClassificationTypeDefinition;

		// Token: 0x040005D8 RID: 1496
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-InactiveSelectedText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition InactiveSelectedTextClassificationTypeDefinition;

		// Token: 0x040005D9 RID: 1497
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HighlightedReference")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HighlightedReferenceClassificationTypeDefinition;

		// Token: 0x040005DA RID: 1498
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HighlightedWrittenReference")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HighlightedWrittenReferenceClassificationTypeDefinition;

		// Token: 0x040005DB RID: 1499
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HighlightedDefinition")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HighlightedDefinitionClassificationTypeDefinition;

		// Token: 0x040005DC RID: 1500
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CurrentStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CurrentStatementClassificationTypeDefinition;

		// Token: 0x040005DD RID: 1501
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CurrentStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CurrentStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005DE RID: 1502
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CallReturn")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CallReturnClassificationTypeDefinition;

		// Token: 0x040005DF RID: 1503
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CallReturnMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CallReturnMarkerClassificationTypeDefinition;

		// Token: 0x040005E0 RID: 1504
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ActiveStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ActiveStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E1 RID: 1505
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointStatementClassificationTypeDefinition;

		// Token: 0x040005E2 RID: 1506
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E3 RID: 1507
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E4 RID: 1508
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E5 RID: 1509
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointStatementClassificationTypeDefinition;

		// Token: 0x040005E6 RID: 1510
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E7 RID: 1511
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005E8 RID: 1512
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledAdvancedBreakpointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledAdvancedBreakpointStatementClassificationTypeDefinition;

		// Token: 0x040005E9 RID: 1513
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledAdvancedBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledAdvancedBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005EA RID: 1514
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedDisabledAdvancedBreakpointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedDisabledAdvancedBreakpointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005EB RID: 1515
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointWarningStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointWarningStatementClassificationTypeDefinition;

		// Token: 0x040005EC RID: 1516
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005ED RID: 1517
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedBreakpointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedBreakpointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005EE RID: 1518
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointErrorStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointErrorStatementClassificationTypeDefinition;

		// Token: 0x040005EF RID: 1519
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BreakpointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BreakpointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F0 RID: 1520
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedBreakpointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedBreakpointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F1 RID: 1521
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointWarningStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointWarningStatementClassificationTypeDefinition;

		// Token: 0x040005F2 RID: 1522
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F3 RID: 1523
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedBreakpointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedBreakpointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F4 RID: 1524
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointErrorStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointErrorStatementClassificationTypeDefinition;

		// Token: 0x040005F5 RID: 1525
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedBreakpointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedBreakpointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F6 RID: 1526
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedBreakpointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedBreakpointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F7 RID: 1527
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointStatementClassificationTypeDefinition;

		// Token: 0x040005F8 RID: 1528
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005F9 RID: 1529
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005FA RID: 1530
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledTracepointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledTracepointStatementClassificationTypeDefinition;

		// Token: 0x040005FB RID: 1531
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005FC RID: 1532
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedDisabledTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedDisabledTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005FD RID: 1533
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointStatementClassificationTypeDefinition;

		// Token: 0x040005FE RID: 1534
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x040005FF RID: 1535
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000600 RID: 1536
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledAdvancedTracepointStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledAdvancedTracepointStatementClassificationTypeDefinition;

		// Token: 0x04000601 RID: 1537
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DisabledAdvancedTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DisabledAdvancedTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000602 RID: 1538
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedDisabledAdvancedTracepointStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedDisabledAdvancedTracepointStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000603 RID: 1539
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointWarningStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointWarningStatementClassificationTypeDefinition;

		// Token: 0x04000604 RID: 1540
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000605 RID: 1541
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedTracepointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedTracepointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000606 RID: 1542
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointErrorStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointErrorStatementClassificationTypeDefinition;

		// Token: 0x04000607 RID: 1543
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-TracepointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition TracepointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000608 RID: 1544
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedTracepointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedTracepointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x04000609 RID: 1545
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointWarningStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointWarningStatementClassificationTypeDefinition;

		// Token: 0x0400060A RID: 1546
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x0400060B RID: 1547
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedTracepointWarningStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedTracepointWarningStatementMarkerClassificationTypeDefinition;

		// Token: 0x0400060C RID: 1548
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointErrorStatement")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointErrorStatementClassificationTypeDefinition;

		// Token: 0x0400060D RID: 1549
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AdvancedTracepointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AdvancedTracepointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x0400060E RID: 1550
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SelectedAdvancedTracepointErrorStatementMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SelectedAdvancedTracepointErrorStatementMarkerClassificationTypeDefinition;

		// Token: 0x0400060F RID: 1551
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BookmarkName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BookmarkNameClassificationTypeDefinition;

		// Token: 0x04000610 RID: 1552
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ActiveBookmarkName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ActiveBookmarkNameClassificationTypeDefinition;

		// Token: 0x04000611 RID: 1553
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CurrentLine")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CurrentLineClassificationTypeDefinition;

		// Token: 0x04000612 RID: 1554
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CurrentLineNoFocus")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CurrentLineNoFocusClassificationTypeDefinition;

		// Token: 0x04000613 RID: 1555
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexTextClassificationTypeDefinition;

		// Token: 0x04000614 RID: 1556
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexOffset")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexOffsetClassificationTypeDefinition;

		// Token: 0x04000615 RID: 1557
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexByte0")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexByte0ClassificationTypeDefinition;

		// Token: 0x04000616 RID: 1558
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexByte1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexByte1ClassificationTypeDefinition;

		// Token: 0x04000617 RID: 1559
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexByteError")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexByteErrorClassificationTypeDefinition;

		// Token: 0x04000618 RID: 1560
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexAscii")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexAsciiClassificationTypeDefinition;

		// Token: 0x04000619 RID: 1561
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCaret")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCaretClassificationTypeDefinition;

		// Token: 0x0400061A RID: 1562
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexInactiveCaret")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexInactiveCaretClassificationTypeDefinition;

		// Token: 0x0400061B RID: 1563
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexSelection")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexSelectionClassificationTypeDefinition;

		// Token: 0x0400061C RID: 1564
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-GlyphMargin")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition GlyphMarginClassificationTypeDefinition;

		// Token: 0x0400061D RID: 1565
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("brace matching")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BraceMatchingClassificationTypeDefinition;

		// Token: 0x0400061E RID: 1566
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-LineSeparator")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition LineSeparatorClassificationTypeDefinition;

		// Token: 0x0400061F RID: 1567
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-FindMatchHighlightMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition FindMatchHighlightMarkerClassificationTypeDefinition;

		// Token: 0x04000620 RID: 1568
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureNamespace")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureNamespaceClassificationTypeDefinition;

		// Token: 0x04000621 RID: 1569
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureType")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureTypeClassificationTypeDefinition;

		// Token: 0x04000622 RID: 1570
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureModule")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureModuleClassificationTypeDefinition;

		// Token: 0x04000623 RID: 1571
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureValueType")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureValueTypeClassificationTypeDefinition;

		// Token: 0x04000624 RID: 1572
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureInterface")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureInterfaceClassificationTypeDefinition;

		// Token: 0x04000625 RID: 1573
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureMethod")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureMethodClassificationTypeDefinition;

		// Token: 0x04000626 RID: 1574
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureAccessor")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureAccessorClassificationTypeDefinition;

		// Token: 0x04000627 RID: 1575
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureAnonymousMethod")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureAnonymousMethodClassificationTypeDefinition;

		// Token: 0x04000628 RID: 1576
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureConstructor")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureConstructorClassificationTypeDefinition;

		// Token: 0x04000629 RID: 1577
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureDestructor")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureDestructorClassificationTypeDefinition;

		// Token: 0x0400062A RID: 1578
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureOperator")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureOperatorClassificationTypeDefinition;

		// Token: 0x0400062B RID: 1579
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureConditional")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureConditionalClassificationTypeDefinition;

		// Token: 0x0400062C RID: 1580
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureLoop")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureLoopClassificationTypeDefinition;

		// Token: 0x0400062D RID: 1581
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureProperty")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructurePropertyClassificationTypeDefinition;

		// Token: 0x0400062E RID: 1582
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureEvent")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureEventClassificationTypeDefinition;

		// Token: 0x0400062F RID: 1583
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureTry")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureTryClassificationTypeDefinition;

		// Token: 0x04000630 RID: 1584
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureCatch")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureCatchClassificationTypeDefinition;

		// Token: 0x04000631 RID: 1585
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureFilter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureFilterClassificationTypeDefinition;

		// Token: 0x04000632 RID: 1586
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureFinally")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureFinallyClassificationTypeDefinition;

		// Token: 0x04000633 RID: 1587
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureFault")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureFaultClassificationTypeDefinition;

		// Token: 0x04000634 RID: 1588
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureLock")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureLockClassificationTypeDefinition;

		// Token: 0x04000635 RID: 1589
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureUsing")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureUsingClassificationTypeDefinition;

		// Token: 0x04000636 RID: 1590
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureFixed")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureFixedClassificationTypeDefinition;

		// Token: 0x04000637 RID: 1591
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureSwitch")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureSwitchClassificationTypeDefinition;

		// Token: 0x04000638 RID: 1592
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureCase")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureCaseClassificationTypeDefinition;

		// Token: 0x04000639 RID: 1593
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureLocalFunction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureLocalFunctionClassificationTypeDefinition;

		// Token: 0x0400063A RID: 1594
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureOther")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureOtherClassificationTypeDefinition;

		// Token: 0x0400063B RID: 1595
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureXml")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureXmlClassificationTypeDefinition;

		// Token: 0x0400063C RID: 1596
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-BlockStructureXaml")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition BlockStructureXamlClassificationTypeDefinition;

		// Token: 0x0400063D RID: 1597
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CompletionMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CompletionMatchHighlightClassificationTypeDefinition;

		// Token: 0x0400063E RID: 1598
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-CompletionSuffix")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition CompletionSuffixClassificationTypeDefinition;

		// Token: 0x0400063F RID: 1599
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("sighelp-documentation")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SignatureHelpDocumentationClassificationTypeDefinition;

		// Token: 0x04000640 RID: 1600
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("currentParam")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SignatureHelpCurrentParameterClassificationTypeDefinition;

		// Token: 0x04000641 RID: 1601
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SignatureHelpParameter")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SignatureHelpParameterClassificationTypeDefinition;

		// Token: 0x04000642 RID: 1602
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-SignatureHelpParameterDocumentation")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition SignatureHelpParameterDocumentationClassificationTypeDefinition;

		// Token: 0x04000643 RID: 1603
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("url")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition UrlClassificationTypeDefinition;

		// Token: 0x04000644 RID: 1604
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeDosHeader")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeDosHeaderClassificationTypeDefinition;

		// Token: 0x04000645 RID: 1605
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeFileHeader")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeFileHeaderClassificationTypeDefinition;

		// Token: 0x04000646 RID: 1606
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeOptionalHeader32")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeOptionalHeader32ClassificationTypeDefinition;

		// Token: 0x04000647 RID: 1607
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeOptionalHeader64")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeOptionalHeader64ClassificationTypeDefinition;

		// Token: 0x04000648 RID: 1608
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeSection")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeSectionClassificationTypeDefinition;

		// Token: 0x04000649 RID: 1609
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexPeSectionName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexPeSectionNameClassificationTypeDefinition;

		// Token: 0x0400064A RID: 1610
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCor20Header")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCor20HeaderClassificationTypeDefinition;

		// Token: 0x0400064B RID: 1611
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexStorageSignature")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexStorageSignatureClassificationTypeDefinition;

		// Token: 0x0400064C RID: 1612
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexStorageHeader")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexStorageHeaderClassificationTypeDefinition;

		// Token: 0x0400064D RID: 1613
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexStorageStream")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexStorageStreamClassificationTypeDefinition;

		// Token: 0x0400064E RID: 1614
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexStorageStreamName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexStorageStreamNameClassificationTypeDefinition;

		// Token: 0x0400064F RID: 1615
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexStorageStreamNameInvalid")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexStorageStreamNameInvalidClassificationTypeDefinition;

		// Token: 0x04000650 RID: 1616
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexTablesStream")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexTablesStreamClassificationTypeDefinition;

		// Token: 0x04000651 RID: 1617
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexTableName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexTableNameClassificationTypeDefinition;

		// Token: 0x04000652 RID: 1618
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DocumentListMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DocumentListMatchHighlightClassificationTypeDefinition;

		// Token: 0x04000653 RID: 1619
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-GacMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition GacMatchHighlightClassificationTypeDefinition;

		// Token: 0x04000654 RID: 1620
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AppSettingsTreeViewNodeMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AppSettingsTreeViewNodeMatchHighlightClassificationTypeDefinition;

		// Token: 0x04000655 RID: 1621
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AppSettingsTextMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AppSettingsTextMatchHighlightClassificationTypeDefinition;

		// Token: 0x04000656 RID: 1622
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCurrentLine")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCurrentLineClassificationTypeDefinition;

		// Token: 0x04000657 RID: 1623
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCurrentLineNoFocus")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCurrentLineNoFocusClassificationTypeDefinition;

		// Token: 0x04000658 RID: 1624
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexInactiveSelectedText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexInactiveSelectedTextClassificationTypeDefinition;

		// Token: 0x04000659 RID: 1625
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexColumnLine0")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexColumnLine0ClassificationTypeDefinition;

		// Token: 0x0400065A RID: 1626
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexColumnLine1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexColumnLine1ClassificationTypeDefinition;

		// Token: 0x0400065B RID: 1627
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexColumnLineGroup0")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexColumnLineGroup0ClassificationTypeDefinition;

		// Token: 0x0400065C RID: 1628
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexColumnLineGroup1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexColumnLineGroup1ClassificationTypeDefinition;

		// Token: 0x0400065D RID: 1629
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexHighlightedValuesColumn")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexHighlightedValuesColumnClassificationTypeDefinition;

		// Token: 0x0400065E RID: 1630
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexHighlightedAsciiColumn")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexHighlightedAsciiColumnClassificationTypeDefinition;

		// Token: 0x0400065F RID: 1631
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexGlyphMargin")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexGlyphMarginClassificationTypeDefinition;

		// Token: 0x04000660 RID: 1632
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCurrentValueCell")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCurrentValueCellClassificationTypeDefinition;

		// Token: 0x04000661 RID: 1633
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexCurrentAsciiCell")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexCurrentAsciiCellClassificationTypeDefinition;

		// Token: 0x04000662 RID: 1634
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-OutputWindowText")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition OutputWindowTextClassificationTypeDefinition;

		// Token: 0x04000663 RID: 1635
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexFindMatchHighlightMarker")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexFindMatchHighlightMarkerClassificationTypeDefinition;

		// Token: 0x04000664 RID: 1636
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexToolTipServiceField0")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexToolTipServiceField0ClassificationTypeDefinition;

		// Token: 0x04000665 RID: 1637
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexToolTipServiceField1")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexToolTipServiceField1ClassificationTypeDefinition;

		// Token: 0x04000666 RID: 1638
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-HexToolTipServiceCurrentField")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition HexToolTipServiceCurrentFieldClassificationTypeDefinition;

		// Token: 0x04000667 RID: 1639
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-ListFindMatchHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition ListFindMatchHighlightClassificationTypeDefinition;

		// Token: 0x04000668 RID: 1640
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebuggerValueChangedHighlight")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebuggerValueChangedHighlightClassificationTypeDefinition;

		// Token: 0x04000669 RID: 1641
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugExceptionName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugExceptionNameClassificationTypeDefinition;

		// Token: 0x0400066A RID: 1642
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugStowedExceptionName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugStowedExceptionNameClassificationTypeDefinition;

		// Token: 0x0400066B RID: 1643
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugReturnValueName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugReturnValueNameClassificationTypeDefinition;

		// Token: 0x0400066C RID: 1644
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugVariableName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugVariableNameClassificationTypeDefinition;

		// Token: 0x0400066D RID: 1645
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugObjectIdName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugObjectIdNameClassificationTypeDefinition;

		// Token: 0x0400066E RID: 1646
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebuggerDisplayAttributeEval")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebuggerDisplayAttributeEvalClassificationTypeDefinition;

		// Token: 0x0400066F RID: 1647
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebuggerNoStringQuotesEval")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebuggerNoStringQuotesEvalClassificationTypeDefinition;

		// Token: 0x04000670 RID: 1648
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-DebugViewPropertyName")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition DebugViewPropertyNameClassificationTypeDefinition;

		// Token: 0x04000671 RID: 1649
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmComment")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmCommentClassificationTypeDefinition;

		// Token: 0x04000672 RID: 1650
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmDirective")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmDirectiveClassificationTypeDefinition;

		// Token: 0x04000673 RID: 1651
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmPrefix")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmPrefixClassificationTypeDefinition;

		// Token: 0x04000674 RID: 1652
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmMnemonic")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmMnemonicClassificationTypeDefinition;

		// Token: 0x04000675 RID: 1653
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmKeyword")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmKeywordClassificationTypeDefinition;

		// Token: 0x04000676 RID: 1654
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmOperator")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmOperatorClassificationTypeDefinition;

		// Token: 0x04000677 RID: 1655
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmPunctuation")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmPunctuationClassificationTypeDefinition;

		// Token: 0x04000678 RID: 1656
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmNumber")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmNumberClassificationTypeDefinition;

		// Token: 0x04000679 RID: 1657
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmRegister")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmRegisterClassificationTypeDefinition;

		// Token: 0x0400067A RID: 1658
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmSelectorValue")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmSelectorValueClassificationTypeDefinition;

		// Token: 0x0400067B RID: 1659
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmLabelAddress")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmLabelAddressClassificationTypeDefinition;

		// Token: 0x0400067C RID: 1660
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmFunctionAddress")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmFunctionAddressClassificationTypeDefinition;

		// Token: 0x0400067D RID: 1661
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmLabel")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmLabelClassificationTypeDefinition;

		// Token: 0x0400067E RID: 1662
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmFunction")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmFunctionClassificationTypeDefinition;

		// Token: 0x0400067F RID: 1663
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmData")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmDataClassificationTypeDefinition;

		// Token: 0x04000680 RID: 1664
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmAddress")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmAddressClassificationTypeDefinition;

		// Token: 0x04000681 RID: 1665
		[Export(typeof(ClassificationTypeDefinition))]
		[Name("Theme-AsmHexBytes")]
		[BaseDefinition("formal language")]
		private static ClassificationTypeDefinition AsmHexBytesClassificationTypeDefinition;

		// Token: 0x02000849 RID: 2121
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "text")]
		[Name("text")]
		[UserVisible(true)]
		[Order(Before = "Low Priority")]
		private sealed class Text : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DE7 RID: 15847 RVA: 0x000EDDCE File Offset: 0x000EBFCE
			private Text() : base(TextColor.Text)
			{
			}
		}

		// Token: 0x0200084A RID: 2122
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "operator")]
		[Name("Operator")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Preprocessor Keyword")]
		private sealed class Operator : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DE8 RID: 15848 RVA: 0x000EDDD7 File Offset: 0x000EBFD7
			private Operator() : base(TextColor.Operator)
			{
			}
		}

		// Token: 0x0200084B RID: 2123
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "punctuation")]
		[Name("punctuation")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class Punctuation : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DE9 RID: 15849 RVA: 0x000EDDE0 File Offset: 0x000EBFE0
			private Punctuation() : base(TextColor.Punctuation)
			{
			}
		}

		// Token: 0x0200084C RID: 2124
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "number")]
		[Name("Number")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Operator")]
		private sealed class Number : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DEA RID: 15850 RVA: 0x000EDDE9 File Offset: 0x000EBFE9
			private Number() : base(TextColor.Number)
			{
			}
		}

		// Token: 0x0200084D RID: 2125
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "comment")]
		[Name("Comment")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Excluded Code")]
		private sealed class Comment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DEB RID: 15851 RVA: 0x000EDDF2 File Offset: 0x000EBFF2
			private Comment() : base(TextColor.Comment)
			{
			}
		}

		// Token: 0x0200084E RID: 2126
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "keyword")]
		[Name("Keyword")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Literal")]
		private sealed class Keyword : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DEC RID: 15852 RVA: 0x000EDDFB File Offset: 0x000EBFFB
			private Keyword() : base(TextColor.Keyword)
			{
			}
		}

		// Token: 0x0200084F RID: 2127
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "string")]
		[Name("String")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority")]
		private sealed class String : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DED RID: 15853 RVA: 0x000EDE04 File Offset: 0x000EC004
			private String() : base(TextColor.String)
			{
			}
		}

		// Token: 0x02000850 RID: 2128
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "string - verbatim")]
		[Name("string - verbatim")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class VerbatimString : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DEE RID: 15854 RVA: 0x000EDE0D File Offset: 0x000EC00D
			private VerbatimString() : base(TextColor.VerbatimString)
			{
			}
		}

		// Token: 0x02000851 RID: 2129
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "character")]
		[Name("character")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class Char : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DEF RID: 15855 RVA: 0x000EDE16 File Offset: 0x000EC016
			private Char() : base(TextColor.Char)
			{
			}
		}

		// Token: 0x02000852 RID: 2130
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Namespace")]
		[Name("Namespace")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Namespace : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF0 RID: 15856 RVA: 0x000EDE1F File Offset: 0x000EC01F
			private Namespace() : base(TextColor.Namespace)
			{
			}
		}

		// Token: 0x02000853 RID: 2131
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "class name")]
		[Name("class name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Type : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF1 RID: 15857 RVA: 0x000EDE29 File Offset: 0x000EC029
			private Type() : base(TextColor.Type)
			{
			}
		}

		// Token: 0x02000854 RID: 2132
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SealedType")]
		[Name("SealedType")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class SealedType : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF2 RID: 15858 RVA: 0x000EDE33 File Offset: 0x000EC033
			private SealedType() : base(TextColor.SealedType)
			{
			}
		}

		// Token: 0x02000855 RID: 2133
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-StaticType")]
		[Name("StaticType")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class StaticType : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF3 RID: 15859 RVA: 0x000EDE3D File Offset: 0x000EC03D
			private StaticType() : base(TextColor.StaticType)
			{
			}
		}

		// Token: 0x02000856 RID: 2134
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "delegate name")]
		[Name("delegate name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Delegate : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF4 RID: 15860 RVA: 0x000EDE47 File Offset: 0x000EC047
			private Delegate() : base(TextColor.Delegate)
			{
			}
		}

		// Token: 0x02000857 RID: 2135
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "enum name")]
		[Name("enum name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Enum : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF5 RID: 15861 RVA: 0x000EDE51 File Offset: 0x000EC051
			private Enum() : base(TextColor.Enum)
			{
			}
		}

		// Token: 0x02000858 RID: 2136
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "interface name")]
		[Name("interface name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Interface : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF6 RID: 15862 RVA: 0x000EDE5B File Offset: 0x000EC05B
			private Interface() : base(TextColor.Interface)
			{
			}
		}

		// Token: 0x02000859 RID: 2137
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "struct name")]
		[Name("struct name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class ValueType : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF7 RID: 15863 RVA: 0x000EDE65 File Offset: 0x000EC065
			private ValueType() : base(TextColor.ValueType)
			{
			}
		}

		// Token: 0x0200085A RID: 2138
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "module name")]
		[Name("module name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Module : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF8 RID: 15864 RVA: 0x000EDE6F File Offset: 0x000EC06F
			private Module() : base(TextColor.Module)
			{
			}
		}

		// Token: 0x0200085B RID: 2139
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "type parameter name")]
		[Name("type parameter name")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class TypeGenericParameter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DF9 RID: 15865 RVA: 0x000EDE79 File Offset: 0x000EC079
			private TypeGenericParameter() : base(TextColor.TypeGenericParameter)
			{
			}
		}

		// Token: 0x0200085C RID: 2140
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-MethodGenericParameter")]
		[Name("MethodGenericParameter")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class MethodGenericParameter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFA RID: 15866 RVA: 0x000EDE83 File Offset: 0x000EC083
			private MethodGenericParameter() : base(TextColor.MethodGenericParameter)
			{
			}
		}

		// Token: 0x0200085D RID: 2141
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InstanceMethod")]
		[Name("InstanceMethod")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class InstanceMethod : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFB RID: 15867 RVA: 0x000EDE8D File Offset: 0x000EC08D
			private InstanceMethod() : base(TextColor.InstanceMethod)
			{
			}
		}

		// Token: 0x0200085E RID: 2142
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-StaticMethod")]
		[Name("StaticMethod")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class StaticMethod : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFC RID: 15868 RVA: 0x000EDE97 File Offset: 0x000EC097
			private StaticMethod() : base(TextColor.StaticMethod)
			{
			}
		}

		// Token: 0x0200085F RID: 2143
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ExtensionMethod")]
		[Name("ExtensionMethod")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class ExtensionMethod : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFD RID: 15869 RVA: 0x000EDEA1 File Offset: 0x000EC0A1
			private ExtensionMethod() : base(TextColor.ExtensionMethod)
			{
			}
		}

		// Token: 0x02000860 RID: 2144
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InstanceField")]
		[Name("InstanceField")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class InstanceField : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFE RID: 15870 RVA: 0x000EDEAB File Offset: 0x000EC0AB
			private InstanceField() : base(TextColor.InstanceField)
			{
			}
		}

		// Token: 0x02000861 RID: 2145
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-EnumField")]
		[Name("EnumField")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class EnumField : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003DFF RID: 15871 RVA: 0x000EDEB5 File Offset: 0x000EC0B5
			private EnumField() : base(TextColor.EnumField)
			{
			}
		}

		// Token: 0x02000862 RID: 2146
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-LiteralField")]
		[Name("LiteralField")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class LiteralField : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E00 RID: 15872 RVA: 0x000EDEBF File Offset: 0x000EC0BF
			private LiteralField() : base(TextColor.LiteralField)
			{
			}
		}

		// Token: 0x02000863 RID: 2147
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-StaticField")]
		[Name("StaticField")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class StaticField : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E01 RID: 15873 RVA: 0x000EDEC9 File Offset: 0x000EC0C9
			private StaticField() : base(TextColor.StaticField)
			{
			}
		}

		// Token: 0x02000864 RID: 2148
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InstanceEvent")]
		[Name("InstanceEvent")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class InstanceEvent : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E02 RID: 15874 RVA: 0x000EDED3 File Offset: 0x000EC0D3
			private InstanceEvent() : base(TextColor.InstanceEvent)
			{
			}
		}

		// Token: 0x02000865 RID: 2149
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-StaticEvent")]
		[Name("StaticEvent")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class StaticEvent : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E03 RID: 15875 RVA: 0x000EDEDD File Offset: 0x000EC0DD
			private StaticEvent() : base(TextColor.StaticEvent)
			{
			}
		}

		// Token: 0x02000866 RID: 2150
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InstanceProperty")]
		[Name("InstanceProperty")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class InstanceProperty : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E04 RID: 15876 RVA: 0x000EDEE7 File Offset: 0x000EC0E7
			private InstanceProperty() : base(TextColor.InstanceProperty)
			{
			}
		}

		// Token: 0x02000867 RID: 2151
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-StaticProperty")]
		[Name("StaticProperty")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class StaticProperty : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E05 RID: 15877 RVA: 0x000EDEF1 File Offset: 0x000EC0F1
			private StaticProperty() : base(TextColor.StaticProperty)
			{
			}
		}

		// Token: 0x02000868 RID: 2152
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Local")]
		[Name("Local")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Local : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E06 RID: 15878 RVA: 0x000EDEFB File Offset: 0x000EC0FB
			private Local() : base(TextColor.Local)
			{
			}
		}

		// Token: 0x02000869 RID: 2153
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Parameter")]
		[Name("Parameter")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Parameter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E07 RID: 15879 RVA: 0x000EDF05 File Offset: 0x000EC105
			private Parameter() : base(TextColor.Parameter)
			{
			}
		}

		// Token: 0x0200086A RID: 2154
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "preprocessor keyword")]
		[Name("Preprocessor Keyword")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "String")]
		private sealed class PreprocessorKeyword : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E08 RID: 15880 RVA: 0x000EDF0F File Offset: 0x000EC10F
			private PreprocessorKeyword() : base(TextColor.PreprocessorKeyword)
			{
			}
		}

		// Token: 0x0200086B RID: 2155
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "preprocessor text")]
		[Name("preprocessor text")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class PreprocessorText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E09 RID: 15881 RVA: 0x000EDF19 File Offset: 0x000EC119
			private PreprocessorText() : base(TextColor.PreprocessorText)
			{
			}
		}

		// Token: 0x0200086C RID: 2156
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Label")]
		[Name("Label")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class Label : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0A RID: 15882 RVA: 0x000EDF23 File Offset: 0x000EC123
			private Label() : base(TextColor.Label)
			{
			}
		}

		// Token: 0x0200086D RID: 2157
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-OpCode")]
		[Name("OpCode")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class OpCode : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0B RID: 15883 RVA: 0x000EDF2D File Offset: 0x000EC12D
			private OpCode() : base(TextColor.OpCode)
			{
			}
		}

		// Token: 0x0200086E RID: 2158
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ILDirective")]
		[Name("ILDirective")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class ILDirective : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0C RID: 15884 RVA: 0x000EDF37 File Offset: 0x000EC137
			private ILDirective() : base(TextColor.ILDirective)
			{
			}
		}

		// Token: 0x0200086F RID: 2159
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ILModule")]
		[Name("ILModule")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class ILModule : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0D RID: 15885 RVA: 0x000EDF41 File Offset: 0x000EC141
			private ILModule() : base(TextColor.ILModule)
			{
			}
		}

		// Token: 0x02000870 RID: 2160
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "excluded code")]
		[Name("Excluded Code")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Identifier")]
		private sealed class ExcludedCode : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0E RID: 15886 RVA: 0x000EDF4B File Offset: 0x000EC14B
			private ExcludedCode() : base(TextColor.ExcludedCode)
			{
			}
		}

		// Token: 0x02000871 RID: 2161
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - attribute name")]
		[Name("xml doc comment - attribute name")]
		[UserVisible(true)]
		[Order(After = "Default Priority", Before = "High Priority")]
		private sealed class XmlDocCommentAttributeName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E0F RID: 15887 RVA: 0x000EDF55 File Offset: 0x000EC155
			private XmlDocCommentAttributeName() : base(TextColor.XmlDocCommentAttributeName)
			{
			}
		}

		// Token: 0x02000872 RID: 2162
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - attribute quotes")]
		[Name("xml doc comment - attribute quotes")]
		[UserVisible(true)]
		[Order(After = "Default Priority", Before = "High Priority")]
		private sealed class XmlDocCommentAttributeQuotes : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E10 RID: 15888 RVA: 0x000EDF5F File Offset: 0x000EC15F
			private XmlDocCommentAttributeQuotes() : base(TextColor.XmlDocCommentAttributeQuotes)
			{
			}
		}

		// Token: 0x02000873 RID: 2163
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - attribute value")]
		[Name("xml doc comment - attribute value")]
		[UserVisible(true)]
		[Order(After = "Default Priority", Before = "High Priority")]
		private sealed class XmlDocCommentAttributeValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E11 RID: 15889 RVA: 0x000EDF69 File Offset: 0x000EC169
			private XmlDocCommentAttributeValue() : base(TextColor.XmlDocCommentAttributeValue)
			{
			}
		}

		// Token: 0x02000874 RID: 2164
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - cdata section")]
		[Name("xml doc comment - cdata section")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentCDataSection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E12 RID: 15890 RVA: 0x000EDF73 File Offset: 0x000EC173
			private XmlDocCommentCDataSection() : base(TextColor.XmlDocCommentCDataSection)
			{
			}
		}

		// Token: 0x02000875 RID: 2165
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - comment")]
		[Name("xml doc comment - comment")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentComment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E13 RID: 15891 RVA: 0x000EDF7D File Offset: 0x000EC17D
			private XmlDocCommentComment() : base(TextColor.XmlDocCommentComment)
			{
			}
		}

		// Token: 0x02000876 RID: 2166
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - delimiter")]
		[Name("xml doc comment - delimiter")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentDelimiter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E14 RID: 15892 RVA: 0x000EDF87 File Offset: 0x000EC187
			private XmlDocCommentDelimiter() : base(TextColor.XmlDocCommentDelimiter)
			{
			}
		}

		// Token: 0x02000877 RID: 2167
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - entity reference")]
		[Name("xml doc comment - entity reference")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentEntityReference : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E15 RID: 15893 RVA: 0x000EDF91 File Offset: 0x000EC191
			private XmlDocCommentEntityReference() : base(TextColor.XmlDocCommentEntityReference)
			{
			}
		}

		// Token: 0x02000878 RID: 2168
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - name")]
		[Name("xml doc comment - name")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E16 RID: 15894 RVA: 0x000EDF9B File Offset: 0x000EC19B
			private XmlDocCommentName() : base(TextColor.XmlDocCommentName)
			{
			}
		}

		// Token: 0x02000879 RID: 2169
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - processing instruction")]
		[Name("xml doc comment - processing instruction")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlDocCommentProcessingInstruction : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E17 RID: 15895 RVA: 0x000EDFA5 File Offset: 0x000EC1A5
			private XmlDocCommentProcessingInstruction() : base(TextColor.XmlDocCommentProcessingInstruction)
			{
			}
		}

		// Token: 0x0200087A RID: 2170
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml doc comment - text")]
		[Name("xml doc comment - text")]
		[UserVisible(true)]
		[Order(After = "Default Priority", Before = "High Priority")]
		private sealed class XmlDocCommentText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E18 RID: 15896 RVA: 0x000EDFAF File Offset: 0x000EC1AF
			private XmlDocCommentText() : base(TextColor.XmlDocCommentText)
			{
			}
		}

		// Token: 0x0200087B RID: 2171
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - attribute name")]
		[Name("xml literal - attribute name")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralAttributeName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E19 RID: 15897 RVA: 0x000EDFB9 File Offset: 0x000EC1B9
			private XmlLiteralAttributeName() : base(TextColor.XmlLiteralAttributeName)
			{
			}
		}

		// Token: 0x0200087C RID: 2172
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - attribute quotes")]
		[Name("xml literal - attribute quotes")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralAttributeQuotes : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1A RID: 15898 RVA: 0x000EDFC3 File Offset: 0x000EC1C3
			private XmlLiteralAttributeQuotes() : base(TextColor.XmlLiteralAttributeQuotes)
			{
			}
		}

		// Token: 0x0200087D RID: 2173
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - attribute value")]
		[Name("xml literal - attribute value")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralAttributeValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1B RID: 15899 RVA: 0x000EDFCD File Offset: 0x000EC1CD
			private XmlLiteralAttributeValue() : base(TextColor.XmlLiteralAttributeValue)
			{
			}
		}

		// Token: 0x0200087E RID: 2174
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - cdata section")]
		[Name("xml literal - cdata section")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralCDataSection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1C RID: 15900 RVA: 0x000EDFD7 File Offset: 0x000EC1D7
			private XmlLiteralCDataSection() : base(TextColor.XmlLiteralCDataSection)
			{
			}
		}

		// Token: 0x0200087F RID: 2175
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - comment")]
		[Name("xml literal - comment")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralComment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1D RID: 15901 RVA: 0x000EDFE1 File Offset: 0x000EC1E1
			private XmlLiteralComment() : base(TextColor.XmlLiteralComment)
			{
			}
		}

		// Token: 0x02000880 RID: 2176
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - delimiter")]
		[Name("xml literal - delimiter")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralDelimiter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1E RID: 15902 RVA: 0x000EDFEB File Offset: 0x000EC1EB
			private XmlLiteralDelimiter() : base(TextColor.XmlLiteralDelimiter)
			{
			}
		}

		// Token: 0x02000881 RID: 2177
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - embedded expression")]
		[Name("xml literal - embedded expression")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralEmbeddedExpression : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E1F RID: 15903 RVA: 0x000EDFF5 File Offset: 0x000EC1F5
			private XmlLiteralEmbeddedExpression() : base(TextColor.XmlLiteralEmbeddedExpression)
			{
			}
		}

		// Token: 0x02000882 RID: 2178
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - entity reference")]
		[Name("xml literal - entity reference")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralEntityReference : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E20 RID: 15904 RVA: 0x000EDFFF File Offset: 0x000EC1FF
			private XmlLiteralEntityReference() : base(TextColor.XmlLiteralEntityReference)
			{
			}
		}

		// Token: 0x02000883 RID: 2179
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - name")]
		[Name("xml literal - name")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E21 RID: 15905 RVA: 0x000EE009 File Offset: 0x000EC209
			private XmlLiteralName() : base(TextColor.XmlLiteralName)
			{
			}
		}

		// Token: 0x02000884 RID: 2180
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - processing instruction")]
		[Name("xml literal - processing instruction")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralProcessingInstruction : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E22 RID: 15906 RVA: 0x000EE013 File Offset: 0x000EC213
			private XmlLiteralProcessingInstruction() : base(TextColor.XmlLiteralProcessingInstruction)
			{
			}
		}

		// Token: 0x02000885 RID: 2181
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "xml literal - text")]
		[Name("xml literal - text")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Formal Language Priority")]
		private sealed class XmlLiteralText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E23 RID: 15907 RVA: 0x000EE01D File Offset: 0x000EC21D
			private XmlLiteralText() : base(TextColor.XmlLiteralText)
			{
			}
		}

		// Token: 0x02000886 RID: 2182
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlAttribute")]
		[Name("XmlAttribute")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlAttribute : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E24 RID: 15908 RVA: 0x000EE027 File Offset: 0x000EC227
			private XmlAttribute() : base(TextColor.XmlAttribute)
			{
			}
		}

		// Token: 0x02000887 RID: 2183
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlAttributeQuotes")]
		[Name("XmlAttributeQuotes")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlAttributeQuotes : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E25 RID: 15909 RVA: 0x000EE031 File Offset: 0x000EC231
			private XmlAttributeQuotes() : base(TextColor.XmlAttributeQuotes)
			{
			}
		}

		// Token: 0x02000888 RID: 2184
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlAttributeValue")]
		[Name("XmlAttributeValue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlAttributeValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E26 RID: 15910 RVA: 0x000EE03B File Offset: 0x000EC23B
			private XmlAttributeValue() : base(TextColor.XmlAttributeValue)
			{
			}
		}

		// Token: 0x02000889 RID: 2185
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlCDataSection")]
		[Name("XmlCDataSection")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlCDataSection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E27 RID: 15911 RVA: 0x000EE045 File Offset: 0x000EC245
			private XmlCDataSection() : base(TextColor.XmlCDataSection)
			{
			}
		}

		// Token: 0x0200088A RID: 2186
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlComment")]
		[Name("XmlComment")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlComment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E28 RID: 15912 RVA: 0x000EE04F File Offset: 0x000EC24F
			private XmlComment() : base(TextColor.XmlComment)
			{
			}
		}

		// Token: 0x0200088B RID: 2187
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlDelimiter")]
		[Name("XmlDelimiter")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlDelimiter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E29 RID: 15913 RVA: 0x000EE059 File Offset: 0x000EC259
			private XmlDelimiter() : base(TextColor.XmlDelimiter)
			{
			}
		}

		// Token: 0x0200088C RID: 2188
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlKeyword")]
		[Name("XmlKeyword")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlKeyword : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2A RID: 15914 RVA: 0x000EE063 File Offset: 0x000EC263
			private XmlKeyword() : base(TextColor.XmlKeyword)
			{
			}
		}

		// Token: 0x0200088D RID: 2189
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlName")]
		[Name("XmlName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2B RID: 15915 RVA: 0x000EE06D File Offset: 0x000EC26D
			private XmlName() : base(TextColor.XmlName)
			{
			}
		}

		// Token: 0x0200088E RID: 2190
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlProcessingInstruction")]
		[Name("XmlProcessingInstruction")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlProcessingInstruction : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2C RID: 15916 RVA: 0x000EE077 File Offset: 0x000EC277
			private XmlProcessingInstruction() : base(TextColor.XmlProcessingInstruction)
			{
			}
		}

		// Token: 0x0200088F RID: 2191
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlText")]
		[Name("XmlText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2D RID: 15917 RVA: 0x000EE081 File Offset: 0x000EC281
			private XmlText() : base(TextColor.XmlText)
			{
			}
		}

		// Token: 0x02000890 RID: 2192
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlAttribute")]
		[Name("XamlAttribute")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlAttribute : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2E RID: 15918 RVA: 0x000EE08B File Offset: 0x000EC28B
			private XamlAttribute() : base(TextColor.XamlAttribute)
			{
			}
		}

		// Token: 0x02000891 RID: 2193
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlAttributeQuotes")]
		[Name("XamlAttributeQuotes")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlAttributeQuotes : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E2F RID: 15919 RVA: 0x000EE095 File Offset: 0x000EC295
			private XamlAttributeQuotes() : base(TextColor.XamlAttributeQuotes)
			{
			}
		}

		// Token: 0x02000892 RID: 2194
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlAttributeValue")]
		[Name("XamlAttributeValue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlAttributeValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E30 RID: 15920 RVA: 0x000EE09F File Offset: 0x000EC29F
			private XamlAttributeValue() : base(TextColor.XamlAttributeValue)
			{
			}
		}

		// Token: 0x02000893 RID: 2195
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlCDataSection")]
		[Name("XamlCDataSection")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlCDataSection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E31 RID: 15921 RVA: 0x000EE0A9 File Offset: 0x000EC2A9
			private XamlCDataSection() : base(TextColor.XamlCDataSection)
			{
			}
		}

		// Token: 0x02000894 RID: 2196
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlComment")]
		[Name("XamlComment")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlComment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E32 RID: 15922 RVA: 0x000EE0B3 File Offset: 0x000EC2B3
			private XamlComment() : base(TextColor.XamlComment)
			{
			}
		}

		// Token: 0x02000895 RID: 2197
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlDelimiter")]
		[Name("XamlDelimiter")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlDelimiter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E33 RID: 15923 RVA: 0x000EE0BD File Offset: 0x000EC2BD
			private XamlDelimiter() : base(TextColor.XamlDelimiter)
			{
			}
		}

		// Token: 0x02000896 RID: 2198
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlKeyword")]
		[Name("XamlKeyword")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlKeyword : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E34 RID: 15924 RVA: 0x000EE0C7 File Offset: 0x000EC2C7
			private XamlKeyword() : base(TextColor.XamlKeyword)
			{
			}
		}

		// Token: 0x02000897 RID: 2199
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlMarkupExtensionClass")]
		[Name("XamlMarkupExtensionClass")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlMarkupExtensionClass : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E35 RID: 15925 RVA: 0x000EE0D1 File Offset: 0x000EC2D1
			private XamlMarkupExtensionClass() : base(TextColor.XamlMarkupExtensionClass)
			{
			}
		}

		// Token: 0x02000898 RID: 2200
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlMarkupExtensionParameterName")]
		[Name("XamlMarkupExtensionParameterName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlMarkupExtensionParameterName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E36 RID: 15926 RVA: 0x000EE0DB File Offset: 0x000EC2DB
			private XamlMarkupExtensionParameterName() : base(TextColor.XamlMarkupExtensionParameterName)
			{
			}
		}

		// Token: 0x02000899 RID: 2201
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlMarkupExtensionParameterValue")]
		[Name("XamlMarkupExtensionParameterValue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlMarkupExtensionParameterValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E37 RID: 15927 RVA: 0x000EE0E5 File Offset: 0x000EC2E5
			private XamlMarkupExtensionParameterValue() : base(TextColor.XamlMarkupExtensionParameterValue)
			{
			}
		}

		// Token: 0x0200089A RID: 2202
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlName")]
		[Name("XamlName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E38 RID: 15928 RVA: 0x000EE0EF File Offset: 0x000EC2EF
			private XamlName() : base(TextColor.XamlName)
			{
			}
		}

		// Token: 0x0200089B RID: 2203
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlProcessingInstruction")]
		[Name("XamlProcessingInstruction")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlProcessingInstruction : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E39 RID: 15929 RVA: 0x000EE0F9 File Offset: 0x000EC2F9
			private XamlProcessingInstruction() : base(TextColor.XamlProcessingInstruction)
			{
			}
		}

		// Token: 0x0200089C RID: 2204
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XamlText")]
		[Name("XamlText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XamlText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3A RID: 15930 RVA: 0x000EE103 File Offset: 0x000EC303
			private XamlText() : base(TextColor.XamlText)
			{
			}
		}

		// Token: 0x0200089D RID: 2205
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-XmlDocToolTipHeader")]
		[Name("XmlDocToolTipHeader")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class XmlDocToolTipHeader : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3B RID: 15931 RVA: 0x000EE10D File Offset: 0x000EC30D
			private XmlDocToolTipHeader() : base(TextColor.XmlDocToolTipHeader)
			{
			}
		}

		// Token: 0x0200089E RID: 2206
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Assembly")]
		[Name("Assembly")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Assembly : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3C RID: 15932 RVA: 0x000EE117 File Offset: 0x000EC317
			private Assembly() : base(TextColor.Assembly)
			{
			}
		}

		// Token: 0x0200089F RID: 2207
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AssemblyExe")]
		[Name("AssemblyExe")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AssemblyExe : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3D RID: 15933 RVA: 0x000EE121 File Offset: 0x000EC321
			private AssemblyExe() : base(TextColor.AssemblyExe)
			{
			}
		}

		// Token: 0x020008A0 RID: 2208
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AssemblyModule")]
		[Name("AssemblyModule")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AssemblyModule : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3E RID: 15934 RVA: 0x000EE12B File Offset: 0x000EC32B
			private AssemblyModule() : base(TextColor.AssemblyModule)
			{
			}
		}

		// Token: 0x020008A1 RID: 2209
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DirectoryPart")]
		[Name("DirectoryPart")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DirectoryPart : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E3F RID: 15935 RVA: 0x000EE135 File Offset: 0x000EC335
			private DirectoryPart() : base(TextColor.DirectoryPart)
			{
			}
		}

		// Token: 0x020008A2 RID: 2210
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-FileNameNoExtension")]
		[Name("FileNameNoExtension")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class FileNameNoExtension : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E40 RID: 15936 RVA: 0x000EE13F File Offset: 0x000EC33F
			private FileNameNoExtension() : base(TextColor.FileNameNoExtension)
			{
			}
		}

		// Token: 0x020008A3 RID: 2211
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-FileExtension")]
		[Name("FileExtension")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class FileExtension : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E41 RID: 15937 RVA: 0x000EE149 File Offset: 0x000EC349
			private FileExtension() : base(TextColor.FileExtension)
			{
			}
		}

		// Token: 0x020008A4 RID: 2212
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Error")]
		[Name("Error")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class Error : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E42 RID: 15938 RVA: 0x000EE153 File Offset: 0x000EC353
			private Error() : base(TextColor.Error)
			{
			}
		}

		// Token: 0x020008A5 RID: 2213
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ToStringEval")]
		[Name("ToStringEval")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ToStringEval : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E43 RID: 15939 RVA: 0x000EE15D File Offset: 0x000EC35D
			private ToStringEval() : base(TextColor.ToStringEval)
			{
			}
		}

		// Token: 0x020008A6 RID: 2214
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplPrompt1")]
		[Name("ReplPrompt1")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplPrompt1 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E44 RID: 15940 RVA: 0x000EE167 File Offset: 0x000EC367
			private ReplPrompt1() : base(TextColor.ReplPrompt1)
			{
			}
		}

		// Token: 0x020008A7 RID: 2215
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplPrompt2")]
		[Name("ReplPrompt2")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplPrompt2 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E45 RID: 15941 RVA: 0x000EE171 File Offset: 0x000EC371
			private ReplPrompt2() : base(TextColor.ReplPrompt2)
			{
			}
		}

		// Token: 0x020008A8 RID: 2216
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplOutputText")]
		[Name("ReplOutputText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplOutputText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E46 RID: 15942 RVA: 0x000EE17B File Offset: 0x000EC37B
			private ReplOutputText() : base(TextColor.ReplOutputText)
			{
			}
		}

		// Token: 0x020008A9 RID: 2217
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplScriptOutputText")]
		[Name("ReplScriptOutputText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplScriptOutputText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E47 RID: 15943 RVA: 0x000EE185 File Offset: 0x000EC385
			private ReplScriptOutputText() : base(TextColor.ReplScriptOutputText)
			{
			}
		}

		// Token: 0x020008AA RID: 2218
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Black")]
		[Name("Black")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Black : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E48 RID: 15944 RVA: 0x000EE18F File Offset: 0x000EC38F
			private Black() : base(TextColor.Black)
			{
			}
		}

		// Token: 0x020008AB RID: 2219
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Blue")]
		[Name("Blue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Blue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E49 RID: 15945 RVA: 0x000EE199 File Offset: 0x000EC399
			private Blue() : base(TextColor.Blue)
			{
			}
		}

		// Token: 0x020008AC RID: 2220
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Cyan")]
		[Name("Cyan")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Cyan : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4A RID: 15946 RVA: 0x000EE1A3 File Offset: 0x000EC3A3
			private Cyan() : base(TextColor.Cyan)
			{
			}
		}

		// Token: 0x020008AD RID: 2221
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkBlue")]
		[Name("DarkBlue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkBlue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4B RID: 15947 RVA: 0x000EE1AD File Offset: 0x000EC3AD
			private DarkBlue() : base(TextColor.DarkBlue)
			{
			}
		}

		// Token: 0x020008AE RID: 2222
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkCyan")]
		[Name("DarkCyan")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkCyan : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4C RID: 15948 RVA: 0x000EE1B7 File Offset: 0x000EC3B7
			private DarkCyan() : base(TextColor.DarkCyan)
			{
			}
		}

		// Token: 0x020008AF RID: 2223
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkGray")]
		[Name("DarkGray")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkGray : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4D RID: 15949 RVA: 0x000EE1C1 File Offset: 0x000EC3C1
			private DarkGray() : base(TextColor.DarkGray)
			{
			}
		}

		// Token: 0x020008B0 RID: 2224
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkGreen")]
		[Name("DarkGreen")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkGreen : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4E RID: 15950 RVA: 0x000EE1CB File Offset: 0x000EC3CB
			private DarkGreen() : base(TextColor.DarkGreen)
			{
			}
		}

		// Token: 0x020008B1 RID: 2225
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkMagenta")]
		[Name("DarkMagenta")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkMagenta : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E4F RID: 15951 RVA: 0x000EE1D5 File Offset: 0x000EC3D5
			private DarkMagenta() : base(TextColor.DarkMagenta)
			{
			}
		}

		// Token: 0x020008B2 RID: 2226
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkRed")]
		[Name("DarkRed")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkRed : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E50 RID: 15952 RVA: 0x000EE1DF File Offset: 0x000EC3DF
			private DarkRed() : base(TextColor.DarkRed)
			{
			}
		}

		// Token: 0x020008B3 RID: 2227
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DarkYellow")]
		[Name("DarkYellow")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DarkYellow : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E51 RID: 15953 RVA: 0x000EE1E9 File Offset: 0x000EC3E9
			private DarkYellow() : base(TextColor.DarkYellow)
			{
			}
		}

		// Token: 0x020008B4 RID: 2228
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Gray")]
		[Name("Gray")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Gray : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E52 RID: 15954 RVA: 0x000EE1F3 File Offset: 0x000EC3F3
			private Gray() : base(TextColor.Gray)
			{
			}
		}

		// Token: 0x020008B5 RID: 2229
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Green")]
		[Name("Green")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Green : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E53 RID: 15955 RVA: 0x000EE1FD File Offset: 0x000EC3FD
			private Green() : base(TextColor.Green)
			{
			}
		}

		// Token: 0x020008B6 RID: 2230
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Magenta")]
		[Name("Magenta")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Magenta : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E54 RID: 15956 RVA: 0x000EE207 File Offset: 0x000EC407
			private Magenta() : base(TextColor.Magenta)
			{
			}
		}

		// Token: 0x020008B7 RID: 2231
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Red")]
		[Name("Red")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Red : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E55 RID: 15957 RVA: 0x000EE211 File Offset: 0x000EC411
			private Red() : base(TextColor.Red)
			{
			}
		}

		// Token: 0x020008B8 RID: 2232
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-White")]
		[Name("White")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class White : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E56 RID: 15958 RVA: 0x000EE21B File Offset: 0x000EC41B
			private White() : base(TextColor.White)
			{
			}
		}

		// Token: 0x020008B9 RID: 2233
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-Yellow")]
		[Name("Yellow")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Yellow : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E57 RID: 15959 RVA: 0x000EE225 File Offset: 0x000EC425
			private Yellow() : base(TextColor.Yellow)
			{
			}
		}

		// Token: 0x020008BA RID: 2234
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvBlack")]
		[Name("InvBlack")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvBlack : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E58 RID: 15960 RVA: 0x000EE22F File Offset: 0x000EC42F
			private InvBlack() : base(TextColor.InvBlack)
			{
			}
		}

		// Token: 0x020008BB RID: 2235
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvBlue")]
		[Name("InvBlue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvBlue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E59 RID: 15961 RVA: 0x000EE239 File Offset: 0x000EC439
			private InvBlue() : base(TextColor.InvBlue)
			{
			}
		}

		// Token: 0x020008BC RID: 2236
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvCyan")]
		[Name("InvCyan")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvCyan : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5A RID: 15962 RVA: 0x000EE243 File Offset: 0x000EC443
			private InvCyan() : base(TextColor.InvCyan)
			{
			}
		}

		// Token: 0x020008BD RID: 2237
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkBlue")]
		[Name("InvDarkBlue")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkBlue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5B RID: 15963 RVA: 0x000EE24D File Offset: 0x000EC44D
			private InvDarkBlue() : base(TextColor.InvDarkBlue)
			{
			}
		}

		// Token: 0x020008BE RID: 2238
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkCyan")]
		[Name("InvDarkCyan")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkCyan : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5C RID: 15964 RVA: 0x000EE257 File Offset: 0x000EC457
			private InvDarkCyan() : base(TextColor.InvDarkCyan)
			{
			}
		}

		// Token: 0x020008BF RID: 2239
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkGray")]
		[Name("InvDarkGray")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkGray : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5D RID: 15965 RVA: 0x000EE261 File Offset: 0x000EC461
			private InvDarkGray() : base(TextColor.InvDarkGray)
			{
			}
		}

		// Token: 0x020008C0 RID: 2240
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkGreen")]
		[Name("InvDarkGreen")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkGreen : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5E RID: 15966 RVA: 0x000EE26B File Offset: 0x000EC46B
			private InvDarkGreen() : base(TextColor.InvDarkGreen)
			{
			}
		}

		// Token: 0x020008C1 RID: 2241
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkMagenta")]
		[Name("InvDarkMagenta")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkMagenta : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E5F RID: 15967 RVA: 0x000EE275 File Offset: 0x000EC475
			private InvDarkMagenta() : base(TextColor.InvDarkMagenta)
			{
			}
		}

		// Token: 0x020008C2 RID: 2242
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkRed")]
		[Name("InvDarkRed")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkRed : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E60 RID: 15968 RVA: 0x000EE27F File Offset: 0x000EC47F
			private InvDarkRed() : base(TextColor.InvDarkRed)
			{
			}
		}

		// Token: 0x020008C3 RID: 2243
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvDarkYellow")]
		[Name("InvDarkYellow")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvDarkYellow : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E61 RID: 15969 RVA: 0x000EE289 File Offset: 0x000EC489
			private InvDarkYellow() : base(TextColor.InvDarkYellow)
			{
			}
		}

		// Token: 0x020008C4 RID: 2244
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvGray")]
		[Name("InvGray")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvGray : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E62 RID: 15970 RVA: 0x000EE293 File Offset: 0x000EC493
			private InvGray() : base(TextColor.InvGray)
			{
			}
		}

		// Token: 0x020008C5 RID: 2245
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvGreen")]
		[Name("InvGreen")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvGreen : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E63 RID: 15971 RVA: 0x000EE29D File Offset: 0x000EC49D
			private InvGreen() : base(TextColor.InvGreen)
			{
			}
		}

		// Token: 0x020008C6 RID: 2246
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvMagenta")]
		[Name("InvMagenta")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvMagenta : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E64 RID: 15972 RVA: 0x000EE2A7 File Offset: 0x000EC4A7
			private InvMagenta() : base(TextColor.InvMagenta)
			{
			}
		}

		// Token: 0x020008C7 RID: 2247
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvRed")]
		[Name("InvRed")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvRed : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E65 RID: 15973 RVA: 0x000EE2B1 File Offset: 0x000EC4B1
			private InvRed() : base(TextColor.InvRed)
			{
			}
		}

		// Token: 0x020008C8 RID: 2248
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvWhite")]
		[Name("InvWhite")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvWhite : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E66 RID: 15974 RVA: 0x000EE2BB File Offset: 0x000EC4BB
			private InvWhite() : base(TextColor.InvWhite)
			{
			}
		}

		// Token: 0x020008C9 RID: 2249
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InvYellow")]
		[Name("InvYellow")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InvYellow : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E67 RID: 15975 RVA: 0x000EE2C5 File Offset: 0x000EC4C5
			private InvYellow() : base(TextColor.InvYellow)
			{
			}
		}

		// Token: 0x020008CA RID: 2250
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogExceptionHandled")]
		[Name("DebugLogExceptionHandled")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogExceptionHandled : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E68 RID: 15976 RVA: 0x000EE2D2 File Offset: 0x000EC4D2
			private DebugLogExceptionHandled() : base(TextColor.DebugLogExceptionHandled)
			{
			}
		}

		// Token: 0x020008CB RID: 2251
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogExceptionUnhandled")]
		[Name("DebugLogExceptionUnhandled")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogExceptionUnhandled : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E69 RID: 15977 RVA: 0x000EE2DF File Offset: 0x000EC4DF
			private DebugLogExceptionUnhandled() : base(TextColor.DebugLogExceptionUnhandled)
			{
			}
		}

		// Token: 0x020008CC RID: 2252
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogStepFiltering")]
		[Name("DebugLogStepFiltering")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogStepFiltering : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6A RID: 15978 RVA: 0x000EE2EC File Offset: 0x000EC4EC
			private DebugLogStepFiltering() : base(TextColor.DebugLogStepFiltering)
			{
			}
		}

		// Token: 0x020008CD RID: 2253
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogLoadModule")]
		[Name("DebugLogLoadModule")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogLoadModule : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6B RID: 15979 RVA: 0x000EE2F9 File Offset: 0x000EC4F9
			private DebugLogLoadModule() : base(TextColor.DebugLogLoadModule)
			{
			}
		}

		// Token: 0x020008CE RID: 2254
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogUnloadModule")]
		[Name("DebugLogUnloadModule")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogUnloadModule : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6C RID: 15980 RVA: 0x000EE306 File Offset: 0x000EC506
			private DebugLogUnloadModule() : base(TextColor.DebugLogUnloadModule)
			{
			}
		}

		// Token: 0x020008CF RID: 2255
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogExitProcess")]
		[Name("DebugLogExitProcess")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogExitProcess : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6D RID: 15981 RVA: 0x000EE313 File Offset: 0x000EC513
			private DebugLogExitProcess() : base(TextColor.DebugLogExitProcess)
			{
			}
		}

		// Token: 0x020008D0 RID: 2256
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogExitThread")]
		[Name("DebugLogExitThread")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogExitThread : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6E RID: 15982 RVA: 0x000EE320 File Offset: 0x000EC520
			private DebugLogExitThread() : base(TextColor.DebugLogExitThread)
			{
			}
		}

		// Token: 0x020008D1 RID: 2257
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogProgramOutput")]
		[Name("DebugLogProgramOutput")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogProgramOutput : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E6F RID: 15983 RVA: 0x000EE32D File Offset: 0x000EC52D
			private DebugLogProgramOutput() : base(TextColor.DebugLogProgramOutput)
			{
			}
		}

		// Token: 0x020008D2 RID: 2258
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogMDA")]
		[Name("DebugLogMDA")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogMDA : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E70 RID: 15984 RVA: 0x000EE33A File Offset: 0x000EC53A
			private DebugLogMDA() : base(TextColor.DebugLogMDA)
			{
			}
		}

		// Token: 0x020008D3 RID: 2259
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogTimestamp")]
		[Name("DebugLogTimestamp")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogTimestamp : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E71 RID: 15985 RVA: 0x000EE347 File Offset: 0x000EC547
			private DebugLogTimestamp() : base(TextColor.DebugLogTimestamp)
			{
			}
		}

		// Token: 0x020008D4 RID: 2260
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogTrace")]
		[Name("DebugLogTrace")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogTrace : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E72 RID: 15986 RVA: 0x000EE354 File Offset: 0x000EC554
			private DebugLogTrace() : base(TextColor.DebugLogTrace)
			{
			}
		}

		// Token: 0x020008D5 RID: 2261
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugLogExtensionMessage")]
		[Name("DebugLogExtensionMessage")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DebugLogExtensionMessage : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E73 RID: 15987 RVA: 0x000EE361 File Offset: 0x000EC561
			private DebugLogExtensionMessage() : base(TextColor.DebugLogExtensionMessage)
			{
			}
		}

		// Token: 0x020008D6 RID: 2262
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "line number")]
		[Name("Line Number")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class LineNumber : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E74 RID: 15988 RVA: 0x000EE36E File Offset: 0x000EC56E
			private LineNumber() : base(TextColor.LineNumber)
			{
			}
		}

		// Token: 0x020008D7 RID: 2263
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplLineNumberInput1")]
		[Name("ReplLineNumberInput1")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplLineNumberInput1 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E75 RID: 15989 RVA: 0x000EE37B File Offset: 0x000EC57B
			private ReplLineNumberInput1() : base(TextColor.ReplLineNumberInput1)
			{
			}
		}

		// Token: 0x020008D8 RID: 2264
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplLineNumberInput2")]
		[Name("ReplLineNumberInput2")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplLineNumberInput2 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E76 RID: 15990 RVA: 0x000EE388 File Offset: 0x000EC588
			private ReplLineNumberInput2() : base(TextColor.ReplLineNumberInput2)
			{
			}
		}

		// Token: 0x020008D9 RID: 2265
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ReplLineNumberOutput")]
		[Name("ReplLineNumberOutput")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ReplLineNumberOutput : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E77 RID: 15991 RVA: 0x000EE395 File Offset: 0x000EC595
			private ReplLineNumberOutput() : base(TextColor.ReplLineNumberOutput)
			{
			}
		}

		// Token: 0x020008DA RID: 2266
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-VisibleWhitespace")]
		[Name("VisibleWhitespace")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class VisibleWhitespace : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E78 RID: 15992 RVA: 0x000EE3A2 File Offset: 0x000EC5A2
			private VisibleWhitespace() : base(TextColor.VisibleWhitespace)
			{
			}
		}

		// Token: 0x020008DB RID: 2267
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedText")]
		[Name("Selected Text")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E79 RID: 15993 RVA: 0x000EE3AF File Offset: 0x000EC5AF
			private SelectedText() : base(TextColor.SelectedText)
			{
			}
		}

		// Token: 0x020008DC RID: 2268
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-InactiveSelectedText")]
		[Name("Inactive Selected Text")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class InactiveSelectedText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E7A RID: 15994 RVA: 0x000EE3BC File Offset: 0x000EC5BC
			private InactiveSelectedText() : base(TextColor.InactiveSelectedText)
			{
			}
		}

		// Token: 0x020008DD RID: 2269
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HighlightedReference")]
		[Name("MarkerFormatDefinition/HighlightedReference")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HighlightedReference : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E7B RID: 15995 RVA: 0x000EE3C9 File Offset: 0x000EC5C9
			private HighlightedReference() : base(TextColor.HighlightedReference)
			{
				base.ZOrder = 0;
			}
		}

		// Token: 0x020008DE RID: 2270
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HighlightedWrittenReference")]
		[Name("MarkerFormatDefinition/HighlightedWrittenReference")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HighlightedWrittenReference : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E7C RID: 15996 RVA: 0x000EE3DD File Offset: 0x000EC5DD
			private HighlightedWrittenReference() : base(TextColor.HighlightedWrittenReference)
			{
				base.ZOrder = 0;
			}
		}

		// Token: 0x020008DF RID: 2271
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HighlightedDefinition")]
		[Name("MarkerFormatDefinition/HighlightedDefinition")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HighlightedDefinition : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E7D RID: 15997 RVA: 0x000EE3F1 File Offset: 0x000EC5F1
			private HighlightedDefinition() : base(TextColor.HighlightedDefinition)
			{
				base.ZOrder = 0;
			}
		}

		// Token: 0x020008E0 RID: 2272
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CurrentStatement")]
		[Name("CurrentStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class CurrentStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E7E RID: 15998 RVA: 0x000EE405 File Offset: 0x000EC605
			private CurrentStatement() : base(TextColor.CurrentStatement)
			{
			}
		}

		// Token: 0x020008E1 RID: 2273
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CurrentStatementMarker")]
		[Name("CurrentStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class CurrentStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E7F RID: 15999 RVA: 0x000EE412 File Offset: 0x000EC612
			private CurrentStatementMarker() : base(TextColor.CurrentStatementMarker)
			{
			}
		}

		// Token: 0x020008E2 RID: 2274
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CallReturn")]
		[Name("CallReturn")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class CallReturn : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E80 RID: 16000 RVA: 0x000EE41F File Offset: 0x000EC61F
			private CallReturn() : base(TextColor.CallReturn)
			{
			}
		}

		// Token: 0x020008E3 RID: 2275
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CallReturnMarker")]
		[Name("CallReturnMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class CallReturnMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E81 RID: 16001 RVA: 0x000EE42C File Offset: 0x000EC62C
			private CallReturnMarker() : base(TextColor.CallReturnMarker)
			{
			}
		}

		// Token: 0x020008E4 RID: 2276
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ActiveStatementMarker")]
		[Name("ActiveStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ActiveStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E82 RID: 16002 RVA: 0x000EE439 File Offset: 0x000EC639
			private ActiveStatementMarker() : base(TextColor.ActiveStatementMarker)
			{
				base.ZOrder = -1000;
			}
		}

		// Token: 0x020008E5 RID: 2277
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointStatement")]
		[Name("BreakpointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class BreakpointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E83 RID: 16003 RVA: 0x000EE451 File Offset: 0x000EC651
			private BreakpointStatement() : base(TextColor.BreakpointStatement)
			{
			}
		}

		// Token: 0x020008E6 RID: 2278
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointStatementMarker")]
		[Name("BreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E84 RID: 16004 RVA: 0x000EE45E File Offset: 0x000EC65E
			private BreakpointStatementMarker() : base(TextColor.BreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008E7 RID: 2279
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedBreakpointStatementMarker")]
		[Name("SelectedBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E85 RID: 16005 RVA: 0x000EE46B File Offset: 0x000EC66B
			private SelectedBreakpointStatementMarker() : base(TextColor.SelectedBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008E8 RID: 2280
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledBreakpointStatementMarker")]
		[Name("DisabledBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DisabledBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E86 RID: 16006 RVA: 0x000EE478 File Offset: 0x000EC678
			private DisabledBreakpointStatementMarker() : base(TextColor.DisabledBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008E9 RID: 2281
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointStatement")]
		[Name("AdvancedBreakpointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedBreakpointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E87 RID: 16007 RVA: 0x000EE485 File Offset: 0x000EC685
			private AdvancedBreakpointStatement() : base(TextColor.AdvancedBreakpointStatement)
			{
			}
		}

		// Token: 0x020008EA RID: 2282
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointStatementMarker")]
		[Name("AdvancedBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E88 RID: 16008 RVA: 0x000EE492 File Offset: 0x000EC692
			private AdvancedBreakpointStatementMarker() : base(TextColor.AdvancedBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008EB RID: 2283
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedBreakpointStatementMarker")]
		[Name("SelectedAdvancedBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E89 RID: 16009 RVA: 0x000EE49F File Offset: 0x000EC69F
			private SelectedAdvancedBreakpointStatementMarker() : base(TextColor.SelectedAdvancedBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008EC RID: 2284
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledAdvancedBreakpointStatement")]
		[Name("DisabledAdvancedBreakpointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class DisabledAdvancedBreakpointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E8A RID: 16010 RVA: 0x000EE4AC File Offset: 0x000EC6AC
			private DisabledAdvancedBreakpointStatement() : base(TextColor.DisabledAdvancedBreakpointStatement)
			{
			}
		}

		// Token: 0x020008ED RID: 2285
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledAdvancedBreakpointStatementMarker")]
		[Name("DisabledAdvancedBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DisabledAdvancedBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E8B RID: 16011 RVA: 0x000EE4B9 File Offset: 0x000EC6B9
			private DisabledAdvancedBreakpointStatementMarker() : base(TextColor.DisabledAdvancedBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008EE RID: 2286
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedDisabledAdvancedBreakpointStatementMarker")]
		[Name("SelectedDisabledAdvancedBreakpointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedDisabledAdvancedBreakpointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E8C RID: 16012 RVA: 0x000EE4C6 File Offset: 0x000EC6C6
			private SelectedDisabledAdvancedBreakpointStatementMarker() : base(TextColor.SelectedDisabledAdvancedBreakpointStatementMarker)
			{
			}
		}

		// Token: 0x020008EF RID: 2287
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointWarningStatement")]
		[Name("BreakpointWarningStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class BreakpointWarningStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E8D RID: 16013 RVA: 0x000EE4D3 File Offset: 0x000EC6D3
			private BreakpointWarningStatement() : base(TextColor.BreakpointWarningStatement)
			{
			}
		}

		// Token: 0x020008F0 RID: 2288
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointWarningStatementMarker")]
		[Name("BreakpointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BreakpointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E8E RID: 16014 RVA: 0x000EE4E0 File Offset: 0x000EC6E0
			private BreakpointWarningStatementMarker() : base(TextColor.BreakpointWarningStatementMarker)
			{
			}
		}

		// Token: 0x020008F1 RID: 2289
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedBreakpointWarningStatementMarker")]
		[Name("SelectedBreakpointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedBreakpointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E8F RID: 16015 RVA: 0x000EE4ED File Offset: 0x000EC6ED
			private SelectedBreakpointWarningStatementMarker() : base(TextColor.SelectedBreakpointWarningStatementMarker)
			{
			}
		}

		// Token: 0x020008F2 RID: 2290
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointErrorStatement")]
		[Name("BreakpointErrorStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class BreakpointErrorStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E90 RID: 16016 RVA: 0x000EE4FA File Offset: 0x000EC6FA
			private BreakpointErrorStatement() : base(TextColor.BreakpointErrorStatement)
			{
			}
		}

		// Token: 0x020008F3 RID: 2291
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BreakpointErrorStatementMarker")]
		[Name("BreakpointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BreakpointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E91 RID: 16017 RVA: 0x000EE507 File Offset: 0x000EC707
			private BreakpointErrorStatementMarker() : base(TextColor.BreakpointErrorStatementMarker)
			{
			}
		}

		// Token: 0x020008F4 RID: 2292
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedBreakpointErrorStatementMarker")]
		[Name("SelectedBreakpointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedBreakpointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E92 RID: 16018 RVA: 0x000EE514 File Offset: 0x000EC714
			private SelectedBreakpointErrorStatementMarker() : base(TextColor.SelectedBreakpointErrorStatementMarker)
			{
			}
		}

		// Token: 0x020008F5 RID: 2293
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointWarningStatement")]
		[Name("AdvancedBreakpointWarningStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedBreakpointWarningStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E93 RID: 16019 RVA: 0x000EE521 File Offset: 0x000EC721
			private AdvancedBreakpointWarningStatement() : base(TextColor.AdvancedBreakpointWarningStatement)
			{
			}
		}

		// Token: 0x020008F6 RID: 2294
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointWarningStatementMarker")]
		[Name("AdvancedBreakpointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedBreakpointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E94 RID: 16020 RVA: 0x000EE52E File Offset: 0x000EC72E
			private AdvancedBreakpointWarningStatementMarker() : base(TextColor.AdvancedBreakpointWarningStatementMarker)
			{
			}
		}

		// Token: 0x020008F7 RID: 2295
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedBreakpointWarningStatementMarker")]
		[Name("SelectedAdvancedBreakpointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedBreakpointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E95 RID: 16021 RVA: 0x000EE53B File Offset: 0x000EC73B
			private SelectedAdvancedBreakpointWarningStatementMarker() : base(TextColor.SelectedAdvancedBreakpointWarningStatementMarker)
			{
			}
		}

		// Token: 0x020008F8 RID: 2296
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointErrorStatement")]
		[Name("AdvancedBreakpointErrorStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedBreakpointErrorStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E96 RID: 16022 RVA: 0x000EE548 File Offset: 0x000EC748
			private AdvancedBreakpointErrorStatement() : base(TextColor.AdvancedBreakpointErrorStatement)
			{
			}
		}

		// Token: 0x020008F9 RID: 2297
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedBreakpointErrorStatementMarker")]
		[Name("AdvancedBreakpointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedBreakpointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E97 RID: 16023 RVA: 0x000EE555 File Offset: 0x000EC755
			private AdvancedBreakpointErrorStatementMarker() : base(TextColor.AdvancedBreakpointErrorStatementMarker)
			{
			}
		}

		// Token: 0x020008FA RID: 2298
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedBreakpointErrorStatementMarker")]
		[Name("SelectedAdvancedBreakpointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedBreakpointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E98 RID: 16024 RVA: 0x000EE562 File Offset: 0x000EC762
			private SelectedAdvancedBreakpointErrorStatementMarker() : base(TextColor.SelectedAdvancedBreakpointErrorStatementMarker)
			{
			}
		}

		// Token: 0x020008FB RID: 2299
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointStatement")]
		[Name("TracepointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class TracepointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E99 RID: 16025 RVA: 0x000EE56F File Offset: 0x000EC76F
			private TracepointStatement() : base(TextColor.TracepointStatement)
			{
			}
		}

		// Token: 0x020008FC RID: 2300
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointStatementMarker")]
		[Name("TracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class TracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E9A RID: 16026 RVA: 0x000EE57C File Offset: 0x000EC77C
			private TracepointStatementMarker() : base(TextColor.TracepointStatementMarker)
			{
			}
		}

		// Token: 0x020008FD RID: 2301
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedTracepointStatementMarker")]
		[Name("SelectedTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E9B RID: 16027 RVA: 0x000EE589 File Offset: 0x000EC789
			private SelectedTracepointStatementMarker() : base(TextColor.SelectedTracepointStatementMarker)
			{
			}
		}

		// Token: 0x020008FE RID: 2302
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledTracepointStatement")]
		[Name("DisabledTracepointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class DisabledTracepointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E9C RID: 16028 RVA: 0x000EE596 File Offset: 0x000EC796
			private DisabledTracepointStatement() : base(TextColor.DisabledTracepointStatement)
			{
			}
		}

		// Token: 0x020008FF RID: 2303
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledTracepointStatementMarker")]
		[Name("DisabledTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DisabledTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E9D RID: 16029 RVA: 0x000EE5A3 File Offset: 0x000EC7A3
			private DisabledTracepointStatementMarker() : base(TextColor.DisabledTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000900 RID: 2304
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedDisabledTracepointStatementMarker")]
		[Name("SelectedDisabledTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedDisabledTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003E9E RID: 16030 RVA: 0x000EE5B0 File Offset: 0x000EC7B0
			private SelectedDisabledTracepointStatementMarker() : base(TextColor.SelectedDisabledTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000901 RID: 2305
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointStatement")]
		[Name("AdvancedTracepointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedTracepointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003E9F RID: 16031 RVA: 0x000EE5BD File Offset: 0x000EC7BD
			private AdvancedTracepointStatement() : base(TextColor.AdvancedTracepointStatement)
			{
			}
		}

		// Token: 0x02000902 RID: 2306
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointStatementMarker")]
		[Name("AdvancedTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA0 RID: 16032 RVA: 0x000EE5CA File Offset: 0x000EC7CA
			private AdvancedTracepointStatementMarker() : base(TextColor.AdvancedTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000903 RID: 2307
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedTracepointStatementMarker")]
		[Name("SelectedAdvancedTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA1 RID: 16033 RVA: 0x000EE5D7 File Offset: 0x000EC7D7
			private SelectedAdvancedTracepointStatementMarker() : base(TextColor.SelectedAdvancedTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000904 RID: 2308
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledAdvancedTracepointStatement")]
		[Name("DisabledAdvancedTracepointStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class DisabledAdvancedTracepointStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EA2 RID: 16034 RVA: 0x000EE5E4 File Offset: 0x000EC7E4
			private DisabledAdvancedTracepointStatement() : base(TextColor.DisabledAdvancedTracepointStatement)
			{
			}
		}

		// Token: 0x02000905 RID: 2309
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DisabledAdvancedTracepointStatementMarker")]
		[Name("DisabledAdvancedTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class DisabledAdvancedTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA3 RID: 16035 RVA: 0x000EE5F1 File Offset: 0x000EC7F1
			private DisabledAdvancedTracepointStatementMarker() : base(TextColor.DisabledAdvancedTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000906 RID: 2310
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedDisabledAdvancedTracepointStatementMarker")]
		[Name("SelectedDisabledAdvancedTracepointStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedDisabledAdvancedTracepointStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA4 RID: 16036 RVA: 0x000EE5FE File Offset: 0x000EC7FE
			private SelectedDisabledAdvancedTracepointStatementMarker() : base(TextColor.SelectedDisabledAdvancedTracepointStatementMarker)
			{
			}
		}

		// Token: 0x02000907 RID: 2311
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointWarningStatement")]
		[Name("TracepointWarningStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class TracepointWarningStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EA5 RID: 16037 RVA: 0x000EE60B File Offset: 0x000EC80B
			private TracepointWarningStatement() : base(TextColor.TracepointWarningStatement)
			{
			}
		}

		// Token: 0x02000908 RID: 2312
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointWarningStatementMarker")]
		[Name("TracepointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class TracepointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA6 RID: 16038 RVA: 0x000EE618 File Offset: 0x000EC818
			private TracepointWarningStatementMarker() : base(TextColor.TracepointWarningStatementMarker)
			{
			}
		}

		// Token: 0x02000909 RID: 2313
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedTracepointWarningStatementMarker")]
		[Name("SelectedTracepointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedTracepointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA7 RID: 16039 RVA: 0x000EE625 File Offset: 0x000EC825
			private SelectedTracepointWarningStatementMarker() : base(TextColor.SelectedTracepointWarningStatementMarker)
			{
			}
		}

		// Token: 0x0200090A RID: 2314
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointErrorStatement")]
		[Name("TracepointErrorStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class TracepointErrorStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EA8 RID: 16040 RVA: 0x000EE632 File Offset: 0x000EC832
			private TracepointErrorStatement() : base(TextColor.TracepointErrorStatement)
			{
			}
		}

		// Token: 0x0200090B RID: 2315
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-TracepointErrorStatementMarker")]
		[Name("TracepointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class TracepointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EA9 RID: 16041 RVA: 0x000EE63F File Offset: 0x000EC83F
			private TracepointErrorStatementMarker() : base(TextColor.TracepointErrorStatementMarker)
			{
			}
		}

		// Token: 0x0200090C RID: 2316
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedTracepointErrorStatementMarker")]
		[Name("SelectedTracepointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedTracepointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EAA RID: 16042 RVA: 0x000EE64C File Offset: 0x000EC84C
			private SelectedTracepointErrorStatementMarker() : base(TextColor.SelectedTracepointErrorStatementMarker)
			{
			}
		}

		// Token: 0x0200090D RID: 2317
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointWarningStatement")]
		[Name("AdvancedTracepointWarningStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedTracepointWarningStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EAB RID: 16043 RVA: 0x000EE659 File Offset: 0x000EC859
			private AdvancedTracepointWarningStatement() : base(TextColor.AdvancedTracepointWarningStatement)
			{
			}
		}

		// Token: 0x0200090E RID: 2318
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointWarningStatementMarker")]
		[Name("AdvancedTracepointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedTracepointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EAC RID: 16044 RVA: 0x000EE666 File Offset: 0x000EC866
			private AdvancedTracepointWarningStatementMarker() : base(TextColor.AdvancedTracepointWarningStatementMarker)
			{
			}
		}

		// Token: 0x0200090F RID: 2319
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedTracepointWarningStatementMarker")]
		[Name("SelectedAdvancedTracepointWarningStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedTracepointWarningStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EAD RID: 16045 RVA: 0x000EE673 File Offset: 0x000EC873
			private SelectedAdvancedTracepointWarningStatementMarker() : base(TextColor.SelectedAdvancedTracepointWarningStatementMarker)
			{
			}
		}

		// Token: 0x02000910 RID: 2320
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointErrorStatement")]
		[Name("AdvancedTracepointErrorStatement")]
		[UserVisible(true)]
		[Order(After = "String")]
		private sealed class AdvancedTracepointErrorStatement : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EAE RID: 16046 RVA: 0x000EE680 File Offset: 0x000EC880
			private AdvancedTracepointErrorStatement() : base(TextColor.AdvancedTracepointErrorStatement)
			{
			}
		}

		// Token: 0x02000911 RID: 2321
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AdvancedTracepointErrorStatementMarker")]
		[Name("AdvancedTracepointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class AdvancedTracepointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EAF RID: 16047 RVA: 0x000EE68D File Offset: 0x000EC88D
			private AdvancedTracepointErrorStatementMarker() : base(TextColor.AdvancedTracepointErrorStatementMarker)
			{
			}
		}

		// Token: 0x02000912 RID: 2322
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SelectedAdvancedTracepointErrorStatementMarker")]
		[Name("SelectedAdvancedTracepointErrorStatementMarker")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class SelectedAdvancedTracepointErrorStatementMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EB0 RID: 16048 RVA: 0x000EE69A File Offset: 0x000EC89A
			private SelectedAdvancedTracepointErrorStatementMarker() : base(TextColor.SelectedAdvancedTracepointErrorStatementMarker)
			{
			}
		}

		// Token: 0x02000913 RID: 2323
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BookmarkName")]
		[Name("BookmarkName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BookmarkName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB1 RID: 16049 RVA: 0x000EE6A7 File Offset: 0x000EC8A7
			private BookmarkName() : base(TextColor.BookmarkName)
			{
			}
		}

		// Token: 0x02000914 RID: 2324
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ActiveBookmarkName")]
		[Name("ActiveBookmarkName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class ActiveBookmarkName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB2 RID: 16050 RVA: 0x000EE6B4 File Offset: 0x000EC8B4
			private ActiveBookmarkName() : base(TextColor.ActiveBookmarkName)
			{
			}
		}

		// Token: 0x02000915 RID: 2325
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CurrentLine")]
		[Name("CurrentLine")]
		[UserVisible(true)]
		[Order(Before = "Default Priority")]
		private sealed class CurrentLine : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB3 RID: 16051 RVA: 0x000EE6C1 File Offset: 0x000EC8C1
			private CurrentLine() : base(TextColor.CurrentLine)
			{
			}
		}

		// Token: 0x02000916 RID: 2326
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CurrentLineNoFocus")]
		[Name("CurrentLineNoFocus")]
		[UserVisible(true)]
		[Order(Before = "Default Priority")]
		private sealed class CurrentLineNoFocus : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB4 RID: 16052 RVA: 0x000EE6CE File Offset: 0x000EC8CE
			private CurrentLineNoFocus() : base(TextColor.CurrentLineNoFocus)
			{
			}
		}

		// Token: 0x02000917 RID: 2327
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexText")]
		[Name("HexText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB5 RID: 16053 RVA: 0x000EE6DB File Offset: 0x000EC8DB
			private HexText() : base(TextColor.HexText)
			{
			}
		}

		// Token: 0x02000918 RID: 2328
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexOffset")]
		[Name("HexOffset")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexOffset : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB6 RID: 16054 RVA: 0x000EE6E8 File Offset: 0x000EC8E8
			private HexOffset() : base(TextColor.HexOffset)
			{
			}
		}

		// Token: 0x02000919 RID: 2329
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexByte0")]
		[Name("HexByte0")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexByte0 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB7 RID: 16055 RVA: 0x000EE6F5 File Offset: 0x000EC8F5
			private HexByte0() : base(TextColor.HexByte0)
			{
			}
		}

		// Token: 0x0200091A RID: 2330
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexByte1")]
		[Name("HexByte1")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexByte1 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB8 RID: 16056 RVA: 0x000EE702 File Offset: 0x000EC902
			private HexByte1() : base(TextColor.HexByte1)
			{
			}
		}

		// Token: 0x0200091B RID: 2331
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexByteError")]
		[Name("HexByteError")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class HexByteError : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EB9 RID: 16057 RVA: 0x000EE70F File Offset: 0x000EC90F
			private HexByteError() : base(TextColor.HexByteError)
			{
			}
		}

		// Token: 0x0200091C RID: 2332
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexAscii")]
		[Name("HexAscii")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexAscii : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBA RID: 16058 RVA: 0x000EE71C File Offset: 0x000EC91C
			private HexAscii() : base(TextColor.HexAscii)
			{
			}
		}

		// Token: 0x0200091D RID: 2333
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCaret")]
		[Name("HexCaret")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexCaret : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBB RID: 16059 RVA: 0x000EE729 File Offset: 0x000EC929
			private HexCaret() : base(TextColor.HexCaret)
			{
			}
		}

		// Token: 0x0200091E RID: 2334
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexInactiveCaret")]
		[Name("HexInactiveCaret")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexInactiveCaret : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBC RID: 16060 RVA: 0x000EE736 File Offset: 0x000EC936
			private HexInactiveCaret() : base(TextColor.HexInactiveCaret)
			{
			}
		}

		// Token: 0x0200091F RID: 2335
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexSelection")]
		[Name("HexSelection")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexSelection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBD RID: 16061 RVA: 0x000EE743 File Offset: 0x000EC943
			private HexSelection() : base(TextColor.HexSelection)
			{
			}
		}

		// Token: 0x02000920 RID: 2336
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-GlyphMargin")]
		[Name("Indicator Margin")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class GlyphMargin : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBE RID: 16062 RVA: 0x000EE750 File Offset: 0x000EC950
			private GlyphMargin() : base(TextColor.GlyphMargin)
			{
			}
		}

		// Token: 0x02000921 RID: 2337
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "brace matching")]
		[Name("brace matching")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class BraceMatching : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EBF RID: 16063 RVA: 0x000EE75D File Offset: 0x000EC95D
			private BraceMatching() : base(TextColor.BraceMatching)
			{
			}
		}

		// Token: 0x02000922 RID: 2338
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-LineSeparator")]
		[Name("LineSeparator")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class LineSeparator : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EC0 RID: 16064 RVA: 0x000EE76A File Offset: 0x000EC96A
			private LineSeparator() : base(TextColor.LineSeparator)
			{
			}
		}

		// Token: 0x02000923 RID: 2339
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-FindMatchHighlightMarker")]
		[Name("FindMatchHighlightMarker")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class FindMatchHighlightMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC1 RID: 16065 RVA: 0x000EE777 File Offset: 0x000EC977
			private FindMatchHighlightMarker() : base(TextColor.FindMatchHighlightMarker)
			{
				base.ZOrder = 5000;
			}
		}

		// Token: 0x02000924 RID: 2340
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureNamespace")]
		[Name("BlockStructureNamespace")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureNamespace : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC2 RID: 16066 RVA: 0x000EE78F File Offset: 0x000EC98F
			private BlockStructureNamespace() : base(TextColor.BlockStructureNamespace)
			{
			}
		}

		// Token: 0x02000925 RID: 2341
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureType")]
		[Name("BlockStructureType")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureType : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC3 RID: 16067 RVA: 0x000EE79C File Offset: 0x000EC99C
			private BlockStructureType() : base(TextColor.BlockStructureType)
			{
			}
		}

		// Token: 0x02000926 RID: 2342
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureModule")]
		[Name("BlockStructureModule")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureModule : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC4 RID: 16068 RVA: 0x000EE7A9 File Offset: 0x000EC9A9
			private BlockStructureModule() : base(TextColor.BlockStructureModule)
			{
			}
		}

		// Token: 0x02000927 RID: 2343
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureValueType")]
		[Name("BlockStructureValueType")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureValueType : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC5 RID: 16069 RVA: 0x000EE7B6 File Offset: 0x000EC9B6
			private BlockStructureValueType() : base(TextColor.BlockStructureValueType)
			{
			}
		}

		// Token: 0x02000928 RID: 2344
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureInterface")]
		[Name("BlockStructureInterface")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureInterface : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC6 RID: 16070 RVA: 0x000EE7C3 File Offset: 0x000EC9C3
			private BlockStructureInterface() : base(TextColor.BlockStructureInterface)
			{
			}
		}

		// Token: 0x02000929 RID: 2345
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureMethod")]
		[Name("BlockStructureMethod")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureMethod : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC7 RID: 16071 RVA: 0x000EE7D0 File Offset: 0x000EC9D0
			private BlockStructureMethod() : base(TextColor.BlockStructureMethod)
			{
			}
		}

		// Token: 0x0200092A RID: 2346
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureAccessor")]
		[Name("BlockStructureAccessor")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureAccessor : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC8 RID: 16072 RVA: 0x000EE7DD File Offset: 0x000EC9DD
			private BlockStructureAccessor() : base(TextColor.BlockStructureAccessor)
			{
			}
		}

		// Token: 0x0200092B RID: 2347
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureAnonymousMethod")]
		[Name("BlockStructureAnonymousMethod")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureAnonymousMethod : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EC9 RID: 16073 RVA: 0x000EE7EA File Offset: 0x000EC9EA
			private BlockStructureAnonymousMethod() : base(TextColor.BlockStructureAnonymousMethod)
			{
			}
		}

		// Token: 0x0200092C RID: 2348
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureConstructor")]
		[Name("BlockStructureConstructor")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureConstructor : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECA RID: 16074 RVA: 0x000EE7F7 File Offset: 0x000EC9F7
			private BlockStructureConstructor() : base(TextColor.BlockStructureConstructor)
			{
			}
		}

		// Token: 0x0200092D RID: 2349
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureDestructor")]
		[Name("BlockStructureDestructor")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureDestructor : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECB RID: 16075 RVA: 0x000EE804 File Offset: 0x000ECA04
			private BlockStructureDestructor() : base(TextColor.BlockStructureDestructor)
			{
			}
		}

		// Token: 0x0200092E RID: 2350
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureOperator")]
		[Name("BlockStructureOperator")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureOperator : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECC RID: 16076 RVA: 0x000EE811 File Offset: 0x000ECA11
			private BlockStructureOperator() : base(TextColor.BlockStructureOperator)
			{
			}
		}

		// Token: 0x0200092F RID: 2351
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureConditional")]
		[Name("BlockStructureConditional")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureConditional : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECD RID: 16077 RVA: 0x000EE81E File Offset: 0x000ECA1E
			private BlockStructureConditional() : base(TextColor.BlockStructureConditional)
			{
			}
		}

		// Token: 0x02000930 RID: 2352
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureLoop")]
		[Name("BlockStructureLoop")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureLoop : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECE RID: 16078 RVA: 0x000EE82B File Offset: 0x000ECA2B
			private BlockStructureLoop() : base(TextColor.BlockStructureLoop)
			{
			}
		}

		// Token: 0x02000931 RID: 2353
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureProperty")]
		[Name("BlockStructureProperty")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureProperty : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ECF RID: 16079 RVA: 0x000EE838 File Offset: 0x000ECA38
			private BlockStructureProperty() : base(TextColor.BlockStructureProperty)
			{
			}
		}

		// Token: 0x02000932 RID: 2354
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureEvent")]
		[Name("BlockStructureEvent")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureEvent : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED0 RID: 16080 RVA: 0x000EE845 File Offset: 0x000ECA45
			private BlockStructureEvent() : base(TextColor.BlockStructureEvent)
			{
			}
		}

		// Token: 0x02000933 RID: 2355
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureTry")]
		[Name("BlockStructureTry")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureTry : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED1 RID: 16081 RVA: 0x000EE852 File Offset: 0x000ECA52
			private BlockStructureTry() : base(TextColor.BlockStructureTry)
			{
			}
		}

		// Token: 0x02000934 RID: 2356
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureCatch")]
		[Name("BlockStructureCatch")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureCatch : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED2 RID: 16082 RVA: 0x000EE85F File Offset: 0x000ECA5F
			private BlockStructureCatch() : base(TextColor.BlockStructureCatch)
			{
			}
		}

		// Token: 0x02000935 RID: 2357
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureFilter")]
		[Name("BlockStructureFilter")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureFilter : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED3 RID: 16083 RVA: 0x000EE86C File Offset: 0x000ECA6C
			private BlockStructureFilter() : base(TextColor.BlockStructureFilter)
			{
			}
		}

		// Token: 0x02000936 RID: 2358
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureFinally")]
		[Name("BlockStructureFinally")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureFinally : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED4 RID: 16084 RVA: 0x000EE879 File Offset: 0x000ECA79
			private BlockStructureFinally() : base(TextColor.BlockStructureFinally)
			{
			}
		}

		// Token: 0x02000937 RID: 2359
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureFault")]
		[Name("BlockStructureFault")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureFault : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED5 RID: 16085 RVA: 0x000EE886 File Offset: 0x000ECA86
			private BlockStructureFault() : base(TextColor.BlockStructureFault)
			{
			}
		}

		// Token: 0x02000938 RID: 2360
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureLock")]
		[Name("BlockStructureLock")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureLock : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED6 RID: 16086 RVA: 0x000EE893 File Offset: 0x000ECA93
			private BlockStructureLock() : base(TextColor.BlockStructureLock)
			{
			}
		}

		// Token: 0x02000939 RID: 2361
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureUsing")]
		[Name("BlockStructureUsing")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureUsing : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED7 RID: 16087 RVA: 0x000EE8A0 File Offset: 0x000ECAA0
			private BlockStructureUsing() : base(TextColor.BlockStructureUsing)
			{
			}
		}

		// Token: 0x0200093A RID: 2362
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureFixed")]
		[Name("BlockStructureFixed")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureFixed : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED8 RID: 16088 RVA: 0x000EE8AD File Offset: 0x000ECAAD
			private BlockStructureFixed() : base(TextColor.BlockStructureFixed)
			{
			}
		}

		// Token: 0x0200093B RID: 2363
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureSwitch")]
		[Name("BlockStructureSwitch")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureSwitch : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003ED9 RID: 16089 RVA: 0x000EE8BA File Offset: 0x000ECABA
			private BlockStructureSwitch() : base(TextColor.BlockStructureSwitch)
			{
			}
		}

		// Token: 0x0200093C RID: 2364
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureCase")]
		[Name("BlockStructureCase")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureCase : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EDA RID: 16090 RVA: 0x000EE8C7 File Offset: 0x000ECAC7
			private BlockStructureCase() : base(TextColor.BlockStructureCase)
			{
			}
		}

		// Token: 0x0200093D RID: 2365
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureLocalFunction")]
		[Name("BlockStructureLocalFunction")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureLocalFunction : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EDB RID: 16091 RVA: 0x000EE8D4 File Offset: 0x000ECAD4
			private BlockStructureLocalFunction() : base(TextColor.BlockStructureLocalFunction)
			{
			}
		}

		// Token: 0x0200093E RID: 2366
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureOther")]
		[Name("BlockStructureOther")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureOther : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EDC RID: 16092 RVA: 0x000EE8E1 File Offset: 0x000ECAE1
			private BlockStructureOther() : base(TextColor.BlockStructureOther)
			{
			}
		}

		// Token: 0x0200093F RID: 2367
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureXml")]
		[Name("BlockStructureXml")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureXml : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EDD RID: 16093 RVA: 0x000EE8EE File Offset: 0x000ECAEE
			private BlockStructureXml() : base(TextColor.BlockStructureXml)
			{
			}
		}

		// Token: 0x02000940 RID: 2368
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-BlockStructureXaml")]
		[Name("BlockStructureXaml")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class BlockStructureXaml : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EDE RID: 16094 RVA: 0x000EE8FB File Offset: 0x000ECAFB
			private BlockStructureXaml() : base(TextColor.BlockStructureXaml)
			{
			}
		}

		// Token: 0x02000941 RID: 2369
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CompletionMatchHighlight")]
		[Name("CompletionMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class CompletionMatchHighlight : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EDF RID: 16095 RVA: 0x000EE908 File Offset: 0x000ECB08
			private CompletionMatchHighlight() : base(TextColor.CompletionMatchHighlight)
			{
			}
		}

		// Token: 0x02000942 RID: 2370
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-CompletionSuffix")]
		[Name("CompletionSuffix")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class CompletionSuffix : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE0 RID: 16096 RVA: 0x000EE915 File Offset: 0x000ECB15
			private CompletionSuffix() : base(TextColor.CompletionSuffix)
			{
			}
		}

		// Token: 0x02000943 RID: 2371
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "sighelp-documentation")]
		[Name("SigHelpDocumentationFormat")]
		[UserVisible(true)]
		[Order(Before = "Default Priority", After = "Low Priority")]
		private sealed class SignatureHelpDocumentation : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE1 RID: 16097 RVA: 0x000EE922 File Offset: 0x000ECB22
			private SignatureHelpDocumentation() : base(TextColor.SignatureHelpDocumentation)
			{
			}
		}

		// Token: 0x02000944 RID: 2372
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "currentParam")]
		[Name("CurrentParameterFormat")]
		[UserVisible(true)]
		[Order(Before = "Default Priority", After = "Low Priority")]
		private sealed class SignatureHelpCurrentParameter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE2 RID: 16098 RVA: 0x000EE92F File Offset: 0x000ECB2F
			private SignatureHelpCurrentParameter() : base(TextColor.SignatureHelpCurrentParameter)
			{
			}
		}

		// Token: 0x02000945 RID: 2373
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SignatureHelpParameter")]
		[Name("SignatureHelpParameter")]
		[UserVisible(true)]
		[Order(Before = "Default Priority", After = "Low Priority")]
		private sealed class SignatureHelpParameter : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE3 RID: 16099 RVA: 0x000EE93C File Offset: 0x000ECB3C
			private SignatureHelpParameter() : base(TextColor.SignatureHelpParameter)
			{
			}
		}

		// Token: 0x02000946 RID: 2374
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-SignatureHelpParameterDocumentation")]
		[Name("SignatureHelpParameterDocumentation")]
		[UserVisible(true)]
		[Order(Before = "Default Priority", After = "Low Priority")]
		private sealed class SignatureHelpParameterDocumentation : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE4 RID: 16100 RVA: 0x000EE949 File Offset: 0x000ECB49
			private SignatureHelpParameterDocumentation() : base(TextColor.SignatureHelpParameterDocumentation)
			{
			}
		}

		// Token: 0x02000947 RID: 2375
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "url")]
		[Name("urlformat")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class Url : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE5 RID: 16101 RVA: 0x000EE956 File Offset: 0x000ECB56
			private Url() : base(TextColor.Url)
			{
				base.TextDecorations = System.Windows.TextDecorations.Underline;
			}
		}

		// Token: 0x02000948 RID: 2376
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeDosHeader")]
		[Name("HexPeDosHeader")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeDosHeader : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE6 RID: 16102 RVA: 0x000EE96E File Offset: 0x000ECB6E
			private HexPeDosHeader() : base(TextColor.HexPeDosHeader)
			{
			}
		}

		// Token: 0x02000949 RID: 2377
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeFileHeader")]
		[Name("HexPeFileHeader")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeFileHeader : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE7 RID: 16103 RVA: 0x000EE97B File Offset: 0x000ECB7B
			private HexPeFileHeader() : base(TextColor.HexPeFileHeader)
			{
			}
		}

		// Token: 0x0200094A RID: 2378
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeOptionalHeader32")]
		[Name("HexPeOptionalHeader32")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeOptionalHeader32 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE8 RID: 16104 RVA: 0x000EE988 File Offset: 0x000ECB88
			private HexPeOptionalHeader32() : base(TextColor.HexPeOptionalHeader32)
			{
			}
		}

		// Token: 0x0200094B RID: 2379
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeOptionalHeader64")]
		[Name("HexPeOptionalHeader64")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeOptionalHeader64 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EE9 RID: 16105 RVA: 0x000EE995 File Offset: 0x000ECB95
			private HexPeOptionalHeader64() : base(TextColor.HexPeOptionalHeader64)
			{
			}
		}

		// Token: 0x0200094C RID: 2380
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeSection")]
		[Name("HexPeSection")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeSection : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EEA RID: 16106 RVA: 0x000EE9A2 File Offset: 0x000ECBA2
			private HexPeSection() : base(TextColor.HexPeSection)
			{
			}
		}

		// Token: 0x0200094D RID: 2381
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexPeSectionName")]
		[Name("HexPeSectionName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexPeSectionName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EEB RID: 16107 RVA: 0x000EE9AF File Offset: 0x000ECBAF
			private HexPeSectionName() : base(TextColor.HexPeSectionName)
			{
			}
		}

		// Token: 0x0200094E RID: 2382
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCor20Header")]
		[Name("HexCor20Header")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexCor20Header : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EEC RID: 16108 RVA: 0x000EE9BC File Offset: 0x000ECBBC
			private HexCor20Header() : base(TextColor.HexCor20Header)
			{
			}
		}

		// Token: 0x0200094F RID: 2383
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexStorageSignature")]
		[Name("HexStorageSignature")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexStorageSignature : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EED RID: 16109 RVA: 0x000EE9C9 File Offset: 0x000ECBC9
			private HexStorageSignature() : base(TextColor.HexStorageSignature)
			{
			}
		}

		// Token: 0x02000950 RID: 2384
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexStorageHeader")]
		[Name("HexStorageHeader")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexStorageHeader : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EEE RID: 16110 RVA: 0x000EE9D6 File Offset: 0x000ECBD6
			private HexStorageHeader() : base(TextColor.HexStorageHeader)
			{
			}
		}

		// Token: 0x02000951 RID: 2385
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexStorageStream")]
		[Name("HexStorageStream")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexStorageStream : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EEF RID: 16111 RVA: 0x000EE9E3 File Offset: 0x000ECBE3
			private HexStorageStream() : base(TextColor.HexStorageStream)
			{
			}
		}

		// Token: 0x02000952 RID: 2386
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexStorageStreamName")]
		[Name("HexStorageStreamName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexStorageStreamName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF0 RID: 16112 RVA: 0x000EE9F0 File Offset: 0x000ECBF0
			private HexStorageStreamName() : base(TextColor.HexStorageStreamName)
			{
			}
		}

		// Token: 0x02000953 RID: 2387
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexStorageStreamNameInvalid")]
		[Name("HexStorageStreamNameInvalid")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexStorageStreamNameInvalid : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF1 RID: 16113 RVA: 0x000EE9FD File Offset: 0x000ECBFD
			private HexStorageStreamNameInvalid() : base(TextColor.HexStorageStreamNameInvalid)
			{
			}
		}

		// Token: 0x02000954 RID: 2388
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexTablesStream")]
		[Name("HexTablesStream")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexTablesStream : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF2 RID: 16114 RVA: 0x000EEA0A File Offset: 0x000ECC0A
			private HexTablesStream() : base(TextColor.HexTablesStream)
			{
			}
		}

		// Token: 0x02000955 RID: 2389
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexTableName")]
		[Name("HexTableName")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexTableName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF3 RID: 16115 RVA: 0x000EEA17 File Offset: 0x000ECC17
			private HexTableName() : base(TextColor.HexTableName)
			{
			}
		}

		// Token: 0x02000956 RID: 2390
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DocumentListMatchHighlight")]
		[Name("DocumentListMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class DocumentListMatchHighlight : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EF4 RID: 16116 RVA: 0x000EEA24 File Offset: 0x000ECC24
			private DocumentListMatchHighlight() : base(TextColor.DocumentListMatchHighlight)
			{
			}
		}

		// Token: 0x02000957 RID: 2391
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-GacMatchHighlight")]
		[Name("GacMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class GacMatchHighlight : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EF5 RID: 16117 RVA: 0x000EEA31 File Offset: 0x000ECC31
			private GacMatchHighlight() : base(TextColor.GacMatchHighlight)
			{
			}
		}

		// Token: 0x02000958 RID: 2392
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AppSettingsTreeViewNodeMatchHighlight")]
		[Name("AppSettingsTreeViewNodeMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class AppSettingsTreeViewNodeMatchHighlight : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EF6 RID: 16118 RVA: 0x000EEA3E File Offset: 0x000ECC3E
			private AppSettingsTreeViewNodeMatchHighlight() : base(TextColor.AppSettingsTreeViewNodeMatchHighlight)
			{
			}
		}

		// Token: 0x02000959 RID: 2393
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AppSettingsTextMatchHighlight")]
		[Name("AppSettingsTextMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class AppSettingsTextMatchHighlight : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003EF7 RID: 16119 RVA: 0x000EEA4B File Offset: 0x000ECC4B
			private AppSettingsTextMatchHighlight() : base(TextColor.AppSettingsTextMatchHighlight)
			{
			}
		}

		// Token: 0x0200095A RID: 2394
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCurrentLine")]
		[Name("HexCurrentLine")]
		[UserVisible(true)]
		[Order(Before = "Default Priority")]
		private sealed class HexCurrentLine : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF8 RID: 16120 RVA: 0x000EEA58 File Offset: 0x000ECC58
			private HexCurrentLine() : base(TextColor.HexCurrentLine)
			{
			}
		}

		// Token: 0x0200095B RID: 2395
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCurrentLineNoFocus")]
		[Name("HexCurrentLineNoFocus")]
		[UserVisible(true)]
		[Order(Before = "Default Priority")]
		private sealed class HexCurrentLineNoFocus : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EF9 RID: 16121 RVA: 0x000EEA65 File Offset: 0x000ECC65
			private HexCurrentLineNoFocus() : base(TextColor.HexCurrentLineNoFocus)
			{
			}
		}

		// Token: 0x0200095C RID: 2396
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexInactiveSelectedText")]
		[Name("HexInactiveSelectedText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexInactiveSelectedText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFA RID: 16122 RVA: 0x000EEA72 File Offset: 0x000ECC72
			private HexInactiveSelectedText() : base(TextColor.HexInactiveSelectedText)
			{
			}
		}

		// Token: 0x0200095D RID: 2397
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexColumnLine0")]
		[Name("HexColumnLine0")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexColumnLine0 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFB RID: 16123 RVA: 0x000EEA7F File Offset: 0x000ECC7F
			private HexColumnLine0() : base(TextColor.HexColumnLine0)
			{
			}
		}

		// Token: 0x0200095E RID: 2398
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexColumnLine1")]
		[Name("HexColumnLine1")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexColumnLine1 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFC RID: 16124 RVA: 0x000EEA8C File Offset: 0x000ECC8C
			private HexColumnLine1() : base(TextColor.HexColumnLine1)
			{
			}
		}

		// Token: 0x0200095F RID: 2399
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexColumnLineGroup0")]
		[Name("HexColumnLineGroup0")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexColumnLineGroup0 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFD RID: 16125 RVA: 0x000EEA99 File Offset: 0x000ECC99
			private HexColumnLineGroup0() : base(TextColor.HexColumnLineGroup0)
			{
			}
		}

		// Token: 0x02000960 RID: 2400
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexColumnLineGroup1")]
		[Name("HexColumnLineGroup1")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexColumnLineGroup1 : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFE RID: 16126 RVA: 0x000EEAA6 File Offset: 0x000ECCA6
			private HexColumnLineGroup1() : base(TextColor.HexColumnLineGroup1)
			{
			}
		}

		// Token: 0x02000961 RID: 2401
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexHighlightedValuesColumn")]
		[Name("HexHighlightedValuesColumn")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexHighlightedValuesColumn : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003EFF RID: 16127 RVA: 0x000EEAB3 File Offset: 0x000ECCB3
			private HexHighlightedValuesColumn() : base(TextColor.HexHighlightedValuesColumn)
			{
			}
		}

		// Token: 0x02000962 RID: 2402
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexHighlightedAsciiColumn")]
		[Name("HexHighlightedAsciiColumn")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexHighlightedAsciiColumn : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F00 RID: 16128 RVA: 0x000EEAC0 File Offset: 0x000ECCC0
			private HexHighlightedAsciiColumn() : base(TextColor.HexHighlightedAsciiColumn)
			{
			}
		}

		// Token: 0x02000963 RID: 2403
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexGlyphMargin")]
		[Name("HexGlyphMargin")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexGlyphMargin : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F01 RID: 16129 RVA: 0x000EEACD File Offset: 0x000ECCCD
			private HexGlyphMargin() : base(TextColor.HexGlyphMargin)
			{
			}
		}

		// Token: 0x02000964 RID: 2404
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCurrentValueCell")]
		[Name("HexCurrentValueCell")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexCurrentValueCell : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F02 RID: 16130 RVA: 0x000EEADA File Offset: 0x000ECCDA
			private HexCurrentValueCell() : base(TextColor.HexCurrentValueCell)
			{
				base.ZOrder = 0;
			}
		}

		// Token: 0x02000965 RID: 2405
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexCurrentAsciiCell")]
		[Name("HexCurrentAsciiCell")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class HexCurrentAsciiCell : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F03 RID: 16131 RVA: 0x000EEAEE File Offset: 0x000ECCEE
			private HexCurrentAsciiCell() : base(TextColor.HexCurrentAsciiCell)
			{
				base.ZOrder = 0;
			}
		}

		// Token: 0x02000966 RID: 2406
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-OutputWindowText")]
		[Name("OutputWindowText")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class OutputWindowText : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F04 RID: 16132 RVA: 0x000EEB02 File Offset: 0x000ECD02
			private OutputWindowText() : base(TextColor.OutputWindowText)
			{
			}
		}

		// Token: 0x02000967 RID: 2407
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexFindMatchHighlightMarker")]
		[Name("HexFindMatchHighlightMarker")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class HexFindMatchHighlightMarker : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F05 RID: 16133 RVA: 0x000EEB0F File Offset: 0x000ECD0F
			private HexFindMatchHighlightMarker() : base(TextColor.HexFindMatchHighlightMarker)
			{
				base.ZOrder = 5000;
			}
		}

		// Token: 0x02000968 RID: 2408
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexToolTipServiceField0")]
		[Name("HexToolTipServiceField0")]
		[UserVisible(true)]
		[Order(After = "High Priority", Before = "HexToolTipServiceCurrentField")]
		[Order(After = "HexFindMatchHighlightMarker", Before = "HexToolTipServiceField1")]
		private sealed class HexToolTipServiceField0 : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F06 RID: 16134 RVA: 0x000EEB27 File Offset: 0x000ECD27
			private HexToolTipServiceField0() : base(TextColor.HexToolTipServiceField0)
			{
				base.ZOrder = 6000;
			}
		}

		// Token: 0x02000969 RID: 2409
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexToolTipServiceField1")]
		[Name("HexToolTipServiceField1")]
		[UserVisible(true)]
		[Order(After = "High Priority", Before = "HexToolTipServiceCurrentField")]
		[Order(After = "HexToolTipServiceField0")]
		private sealed class HexToolTipServiceField1 : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F07 RID: 16135 RVA: 0x000EEB3F File Offset: 0x000ECD3F
			private HexToolTipServiceField1() : base(TextColor.HexToolTipServiceField1)
			{
				base.ZOrder = 6001;
			}
		}

		// Token: 0x0200096A RID: 2410
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-HexToolTipServiceCurrentField")]
		[Name("HexToolTipServiceCurrentField")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		[Order(After = "HexToolTipServiceField0")]
		[Order(After = "HexToolTipServiceField1")]
		private sealed class HexToolTipServiceCurrentField : ThemeMarkerFormatDefinition
		{
			// Token: 0x06003F08 RID: 16136 RVA: 0x000EEB57 File Offset: 0x000ECD57
			private HexToolTipServiceCurrentField() : base(TextColor.HexToolTipServiceCurrentField)
			{
				base.ZOrder = 7000;
			}
		}

		// Token: 0x0200096B RID: 2411
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-ListFindMatchHighlight")]
		[Name("ListFindMatchHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class ListFindMatchHighlight : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F09 RID: 16137 RVA: 0x000EEB6F File Offset: 0x000ECD6F
			private ListFindMatchHighlight() : base(TextColor.ListFindMatchHighlight)
			{
			}
		}

		// Token: 0x0200096C RID: 2412
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebuggerValueChangedHighlight")]
		[Name("DebuggerValueChangedHighlight")]
		[UserVisible(true)]
		[Order(After = "High Priority")]
		private sealed class DebuggerValueChangedHighlight : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0A RID: 16138 RVA: 0x000EEB7C File Offset: 0x000ECD7C
			private DebuggerValueChangedHighlight() : base(TextColor.DebuggerValueChangedHighlight)
			{
			}
		}

		// Token: 0x0200096D RID: 2413
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugExceptionName")]
		[Name("DebugExceptionName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugExceptionName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0B RID: 16139 RVA: 0x000EEB89 File Offset: 0x000ECD89
			private DebugExceptionName() : base(TextColor.DebugExceptionName)
			{
			}
		}

		// Token: 0x0200096E RID: 2414
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugStowedExceptionName")]
		[Name("DebugStowedExceptionName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugStowedExceptionName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0C RID: 16140 RVA: 0x000EEB96 File Offset: 0x000ECD96
			private DebugStowedExceptionName() : base(TextColor.DebugStowedExceptionName)
			{
			}
		}

		// Token: 0x0200096F RID: 2415
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugReturnValueName")]
		[Name("DebugReturnValueName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugReturnValueName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0D RID: 16141 RVA: 0x000EEBA3 File Offset: 0x000ECDA3
			private DebugReturnValueName() : base(TextColor.DebugReturnValueName)
			{
			}
		}

		// Token: 0x02000970 RID: 2416
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugVariableName")]
		[Name("DebugVariableName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugVariableName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0E RID: 16142 RVA: 0x000EEBB0 File Offset: 0x000ECDB0
			private DebugVariableName() : base(TextColor.DebugVariableName)
			{
			}
		}

		// Token: 0x02000971 RID: 2417
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugObjectIdName")]
		[Name("DebugObjectIdName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugObjectIdName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F0F RID: 16143 RVA: 0x000EEBBD File Offset: 0x000ECDBD
			private DebugObjectIdName() : base(TextColor.DebugObjectIdName)
			{
			}
		}

		// Token: 0x02000972 RID: 2418
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebuggerDisplayAttributeEval")]
		[Name("DebuggerDisplayAttributeEval")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebuggerDisplayAttributeEval : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F10 RID: 16144 RVA: 0x000EEBCA File Offset: 0x000ECDCA
			private DebuggerDisplayAttributeEval() : base(TextColor.DebuggerDisplayAttributeEval)
			{
			}
		}

		// Token: 0x02000973 RID: 2419
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebuggerNoStringQuotesEval")]
		[Name("DebuggerNoStringQuotesEval")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebuggerNoStringQuotesEval : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F11 RID: 16145 RVA: 0x000EEBD7 File Offset: 0x000ECDD7
			private DebuggerNoStringQuotesEval() : base(TextColor.DebuggerNoStringQuotesEval)
			{
			}
		}

		// Token: 0x02000974 RID: 2420
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-DebugViewPropertyName")]
		[Name("DebugViewPropertyName")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class DebugViewPropertyName : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F12 RID: 16146 RVA: 0x000EEBE4 File Offset: 0x000ECDE4
			private DebugViewPropertyName() : base(TextColor.DebugViewPropertyName)
			{
			}
		}

		// Token: 0x02000975 RID: 2421
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmComment")]
		[Name("AsmComment")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmComment : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F13 RID: 16147 RVA: 0x000EEBF1 File Offset: 0x000ECDF1
			private AsmComment() : base(TextColor.AsmComment)
			{
			}
		}

		// Token: 0x02000976 RID: 2422
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmDirective")]
		[Name("AsmDirective")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmDirective : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F14 RID: 16148 RVA: 0x000EEBFE File Offset: 0x000ECDFE
			private AsmDirective() : base(TextColor.AsmDirective)
			{
			}
		}

		// Token: 0x02000977 RID: 2423
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmPrefix")]
		[Name("AsmPrefix")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmPrefix : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F15 RID: 16149 RVA: 0x000EEC0B File Offset: 0x000ECE0B
			private AsmPrefix() : base(TextColor.AsmPrefix)
			{
			}
		}

		// Token: 0x02000978 RID: 2424
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmMnemonic")]
		[Name("AsmMnemonic")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmMnemonic : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F16 RID: 16150 RVA: 0x000EEC18 File Offset: 0x000ECE18
			private AsmMnemonic() : base(TextColor.AsmMnemonic)
			{
			}
		}

		// Token: 0x02000979 RID: 2425
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmKeyword")]
		[Name("AsmKeyword")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmKeyword : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F17 RID: 16151 RVA: 0x000EEC25 File Offset: 0x000ECE25
			private AsmKeyword() : base(TextColor.AsmKeyword)
			{
			}
		}

		// Token: 0x0200097A RID: 2426
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmOperator")]
		[Name("AsmOperator")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmOperator : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F18 RID: 16152 RVA: 0x000EEC32 File Offset: 0x000ECE32
			private AsmOperator() : base(TextColor.AsmOperator)
			{
			}
		}

		// Token: 0x0200097B RID: 2427
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmPunctuation")]
		[Name("AsmPunctuation")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmPunctuation : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F19 RID: 16153 RVA: 0x000EEC3F File Offset: 0x000ECE3F
			private AsmPunctuation() : base(TextColor.AsmPunctuation)
			{
			}
		}

		// Token: 0x0200097C RID: 2428
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmNumber")]
		[Name("AsmNumber")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmNumber : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1A RID: 16154 RVA: 0x000EEC4C File Offset: 0x000ECE4C
			private AsmNumber() : base(TextColor.AsmNumber)
			{
			}
		}

		// Token: 0x0200097D RID: 2429
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmRegister")]
		[Name("AsmRegister")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmRegister : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1B RID: 16155 RVA: 0x000EEC59 File Offset: 0x000ECE59
			private AsmRegister() : base(TextColor.AsmRegister)
			{
			}
		}

		// Token: 0x0200097E RID: 2430
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmSelectorValue")]
		[Name("AsmSelectorValue")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmSelectorValue : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1C RID: 16156 RVA: 0x000EEC66 File Offset: 0x000ECE66
			private AsmSelectorValue() : base(TextColor.AsmSelectorValue)
			{
			}
		}

		// Token: 0x0200097F RID: 2431
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmLabelAddress")]
		[Name("AsmLabelAddress")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmLabelAddress : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1D RID: 16157 RVA: 0x000EEC73 File Offset: 0x000ECE73
			private AsmLabelAddress() : base(TextColor.AsmLabelAddress)
			{
			}
		}

		// Token: 0x02000980 RID: 2432
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmFunctionAddress")]
		[Name("AsmFunctionAddress")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmFunctionAddress : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1E RID: 16158 RVA: 0x000EEC80 File Offset: 0x000ECE80
			private AsmFunctionAddress() : base(TextColor.AsmFunctionAddress)
			{
			}
		}

		// Token: 0x02000981 RID: 2433
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmLabel")]
		[Name("AsmLabel")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmLabel : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F1F RID: 16159 RVA: 0x000EEC8D File Offset: 0x000ECE8D
			private AsmLabel() : base(TextColor.AsmLabel)
			{
			}
		}

		// Token: 0x02000982 RID: 2434
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmFunction")]
		[Name("AsmFunction")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmFunction : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F20 RID: 16160 RVA: 0x000EEC9A File Offset: 0x000ECE9A
			private AsmFunction() : base(TextColor.AsmFunction)
			{
			}
		}

		// Token: 0x02000983 RID: 2435
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmData")]
		[Name("AsmData")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmData : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F21 RID: 16161 RVA: 0x000EECA7 File Offset: 0x000ECEA7
			private AsmData() : base(TextColor.AsmData)
			{
			}
		}

		// Token: 0x02000984 RID: 2436
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmAddress")]
		[Name("AsmAddress")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmAddress : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F22 RID: 16162 RVA: 0x000EECB4 File Offset: 0x000ECEB4
			private AsmAddress() : base(TextColor.AsmAddress)
			{
			}
		}

		// Token: 0x02000985 RID: 2437
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "Theme-AsmHexBytes")]
		[Name("AsmHexBytes")]
		[UserVisible(true)]
		[Order(After = "Identifier")]
		[Order(After = "Keyword")]
		private sealed class AsmHexBytes : ThemeClassificationFormatDefinition
		{
			// Token: 0x06003F23 RID: 16163 RVA: 0x000EECC1 File Offset: 0x000ECEC1
			private AsmHexBytes() : base(TextColor.AsmHexBytes)
			{
			}
		}

		// Token: 0x02000986 RID: 2438
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "----------------")]
		[Name("High Priority")]
		[UserVisible(false)]
		[Order(After = "Default Priority")]
		[Order(After = "String")]
		private sealed class PriorityHigh : ClassificationFormatDefinition
		{
		}

		// Token: 0x02000987 RID: 2439
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "----------------")]
		[Name("Default Priority")]
		[UserVisible(false)]
		[Order(After = "Low Priority", Before = "High Priority")]
		private sealed class PriorityDefault : ClassificationFormatDefinition
		{
		}

		// Token: 0x02000988 RID: 2440
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "----------------")]
		[Name("Low Priority")]
		[UserVisible(false)]
		[Order(Before = "Default Priority")]
		private sealed class PriorityLow : ClassificationFormatDefinition
		{
		}

		// Token: 0x02000989 RID: 2441
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "formal language")]
		[Name("Formal Language Priority")]
		[UserVisible(false)]
		[Order(After = "Natural Language Priority", Before = "High Priority")]
		private sealed class FormalLanguage : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200098A RID: 2442
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "natural language")]
		[Name("Natural Language Priority")]
		[UserVisible(false)]
		[Order(After = "Default Priority", Before = "Formal Language Priority")]
		private sealed class NaturalLanguage : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200098B RID: 2443
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "identifier")]
		[Name("Identifier")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Keyword")]
		private sealed class Identifier : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200098C RID: 2444
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "literal")]
		[Name("Literal")]
		[UserVisible(true)]
		[Order(After = "Natural Language Priority", Before = "Number")]
		private sealed class Literal : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200098D RID: 2445
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "other")]
		[Name("other")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class Other : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200098E RID: 2446
		[Export(typeof(EditorFormatDefinition))]
		[ClassificationType(ClassificationTypeNames = "whitespace")]
		[Name("whitespace")]
		[UserVisible(true)]
		[Order(After = "Default Priority")]
		private sealed class WhiteSpace : ClassificationFormatDefinition
		{
		}
	}
}
