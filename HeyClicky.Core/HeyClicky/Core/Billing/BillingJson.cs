using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace HeyClicky.Core.Billing;

public static class BillingJson
{
	public static string? Str(JsonObject o, string key)
	{
		if (!(o[key] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value) || value.Length <= 0)
		{
			return null;
		}
		return value;
	}

	public static bool Bool(JsonObject o, string key)
	{
		bool value = default(bool);
		return o[key] is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value;
	}

	public static long Long(JsonObject o, string key)
	{
		if (!(o[key] is JsonValue jsonValue))
		{
			return 0L;
		}
		if (!jsonValue.TryGetValue<long>(out var value))
		{
			if (!jsonValue.TryGetValue<double>(out var value2))
			{
				return 0L;
			}
			return (long)value2;
		}
		return value;
	}

	public static IEnumerable<JsonObject> Objects(JsonObject o, string key)
	{
		if (!(o[key] is JsonArray source))
		{
			return Array.Empty<JsonObject>();
		}
		return source.OfType<JsonObject>();
	}
}
