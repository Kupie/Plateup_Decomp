using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000064 RID: 100
	public sealed class GroupSelectorView_ViewDataFormatter : IMessagePackFormatter<GroupSelectorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00008F6A File Offset: 0x0000716A
		public void Serialize(ref MessagePackWriter writer, GroupSelectorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<Bounds>().Serialize(ref writer, value.Bounds, options);
			writer.Write(value.Progress);
			writer.Write(value.IsActivated);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00008FA4 File Offset: 0x000071A4
		public GroupSelectorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GroupSelectorView.ViewData viewData = default(GroupSelectorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Bounds = resolver.GetFormatterWithVerify<Bounds>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Progress = reader.ReadSingle();
					break;
				case 2:
					viewData.IsActivated = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
