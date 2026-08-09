using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000112 RID: 274
	public sealed class InputStateFormatter : IMessagePackFormatter<InputState>, IMessagePackFormatter
	{
		// Token: 0x0600032D RID: 813 RVA: 0x00015934 File Offset: 0x00013B34
		public void Serialize(ref MessagePackWriter writer, InputState value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(15);
			writer.WriteNil();
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.InteractAction, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.GrabAction, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.SecondaryAction1, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.SecondaryAction2, options);
			resolver.GetFormatterWithVerify<Vector2>().Serialize(ref writer, value.Movement, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.StopMoving, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuTrigger, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuUp, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuDown, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuLeft, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuRight, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuSelect, options);
			resolver.GetFormatterWithVerify<ButtonState>().Serialize(ref writer, value.MenuCancel, options);
			resolver.GetFormatterWithVerify<GameStateRequest>().Serialize(ref writer, value.Request, options);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00015A60 File Offset: 0x00013C60
		public InputState Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InputState inputState = default(InputState);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 1:
					inputState.InteractAction = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 2:
					inputState.GrabAction = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 3:
					inputState.SecondaryAction1 = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 4:
					inputState.SecondaryAction2 = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 5:
					inputState.Movement = resolver.GetFormatterWithVerify<Vector2>().Deserialize(ref reader, options);
					break;
				case 6:
					inputState.StopMoving = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 7:
					inputState.MenuTrigger = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 8:
					inputState.MenuUp = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 9:
					inputState.MenuDown = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 10:
					inputState.MenuLeft = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 11:
					inputState.MenuRight = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 12:
					inputState.MenuSelect = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 13:
					inputState.MenuCancel = resolver.GetFormatterWithVerify<ButtonState>().Deserialize(ref reader, options);
					break;
				case 14:
					inputState.Request = resolver.GetFormatterWithVerify<GameStateRequest>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return inputState;
		}
	}
}
