using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B5 RID: 181
	public sealed class PlayerView_ViewDataFormatter : IMessagePackFormatter<PlayerView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000216 RID: 534 RVA: 0x00011F1C File Offset: 0x0001011C
		public void Serialize(ref MessagePackWriter writer, PlayerView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(8);
			resolver.GetFormatterWithVerify<CInputData>().Serialize(ref writer, value.Inputs, options);
			writer.Write(value.Speed);
			writer.Write(value.IsPaused);
			writer.Write(value.IsHolding);
			writer.Write(value.IsInteracting);
			writer.Write(value.Process);
			writer.Write(value.InputSource);
			writer.Write(value.PlayerID);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00011F9C File Offset: 0x0001019C
		public PlayerView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerView.ViewData viewData = default(PlayerView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Inputs = resolver.GetFormatterWithVerify<CInputData>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Speed = reader.ReadSingle();
					break;
				case 2:
					viewData.IsPaused = reader.ReadBoolean();
					break;
				case 3:
					viewData.IsHolding = reader.ReadBoolean();
					break;
				case 4:
					viewData.IsInteracting = reader.ReadBoolean();
					break;
				case 5:
					viewData.Process = reader.ReadInt32();
					break;
				case 6:
					viewData.InputSource = reader.ReadInt32();
					break;
				case 7:
					viewData.PlayerID = reader.ReadInt32();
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
