using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AD RID: 173
	public sealed class PlayerHoldingSubview_ViewDataFormatter : IMessagePackFormatter<PlayerHoldingSubview.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00011774 File Offset: 0x0000F974
		public void Serialize(ref MessagePackWriter writer, PlayerHoldingSubview.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			writer.Write(value.IsReadyToInteract);
			writer.Write(value.IsInteracting);
			writer.Write(value.HeldItemID);
			writer.Write(value.UsingToolID);
			writer.Write(value.IsHolding);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000117C4 File Offset: 0x0000F9C4
		public PlayerHoldingSubview.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PlayerHoldingSubview.ViewData viewData = default(PlayerHoldingSubview.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.IsReadyToInteract = reader.ReadBoolean();
					break;
				case 1:
					viewData.IsInteracting = reader.ReadBoolean();
					break;
				case 2:
					viewData.HeldItemID = reader.ReadInt32();
					break;
				case 3:
					viewData.UsingToolID = reader.ReadInt32();
					break;
				case 4:
					viewData.IsHolding = reader.ReadBoolean();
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
