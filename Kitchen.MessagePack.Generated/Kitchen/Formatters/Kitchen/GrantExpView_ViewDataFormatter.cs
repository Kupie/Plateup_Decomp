using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000063 RID: 99
	public sealed class GrantExpView_ViewDataFormatter : IMessagePackFormatter<GrantExpView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00008E75 File Offset: 0x00007075
		public void Serialize(ref MessagePackWriter writer, GrantExpView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.Amount);
			writer.Write(value.ExpIdentifier);
			writer.Write(value.HeatDish);
			writer.Write(value.HeatLevel);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00008EB0 File Offset: 0x000070B0
		public GrantExpView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			GrantExpView.ViewData viewData = default(GrantExpView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Amount = reader.ReadInt32();
					break;
				case 1:
					viewData.ExpIdentifier = reader.ReadInt32();
					break;
				case 2:
					viewData.HeatDish = reader.ReadInt32();
					break;
				case 3:
					viewData.HeatLevel = reader.ReadInt32();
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
