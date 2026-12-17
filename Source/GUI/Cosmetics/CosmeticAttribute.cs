using System;

namespace TorioClient.GUI.Cosmetics;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class CosmeticAttribute(int order) : Attribute()
{
	public int Order { get; } = order;
}
