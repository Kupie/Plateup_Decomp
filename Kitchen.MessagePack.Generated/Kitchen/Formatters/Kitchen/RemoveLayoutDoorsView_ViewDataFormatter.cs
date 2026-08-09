using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BC RID: 188
	public sealed class RemoveLayoutDoorsView_ViewDataFormatter : IMessagePackFormatter<RemoveLayoutDoorsView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600022B RID: 555 RVA: 0x00012491 File Offset: 0x00010691
		public void Serialize(ref MessagePackWriter writer, RemoveLayoutDoorsView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<Vector3>>().Serialize(ref writer, value.DoorRemovers, options);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000124B4 File Offset: 0x000106B4
		public RemoveLayoutDoorsView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			RemoveLayoutDoorsView.ViewData viewData = default(RemoveLayoutDoorsView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.DoorRemovers = resolver.GetFormatterWithVerify<List<Vector3>>().Deserialize(ref reader, options);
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
