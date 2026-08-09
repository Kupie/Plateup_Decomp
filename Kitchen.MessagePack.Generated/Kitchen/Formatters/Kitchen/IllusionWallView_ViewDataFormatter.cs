using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000070 RID: 112
	public sealed class IllusionWallView_ViewDataFormatter : IMessagePackFormatter<IllusionWallView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000147 RID: 327 RVA: 0x0000E28A File Offset: 0x0000C48A
		public void Serialize(ref MessagePackWriter writer, IllusionWallView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<ValueTuple<Vector3, Vector3>>>().Serialize(ref writer, value.IllusionWalls, options);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000E2AC File Offset: 0x0000C4AC
		public IllusionWallView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			IllusionWallView.ViewData viewData = default(IllusionWallView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.IllusionWalls = resolver.GetFormatterWithVerify<List<ValueTuple<Vector3, Vector3>>>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
