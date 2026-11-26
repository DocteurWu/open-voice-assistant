using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace HeyClicky.Core.Proactive;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, PropertyNameCaseInsensitive = true, UseStringEnumConverter = true, WriteIndented = true)]
[JsonSerializable(typeof(SuggestionsLabSweep))]
[GeneratedCode("System.Text.Json.SourceGeneration", "9.0.15.2218")]
internal sealed class SuggestionsLabJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<ProactiveCheckReason>? _ProactiveCheckReason;

	private JsonTypeInfo<ProactiveNewClicky>? _ProactiveNewClicky;

	private JsonTypeInfo<ProactiveRoutine>? _ProactiveRoutine;

	private JsonTypeInfo<ProactiveSuggestionCard>? _ProactiveSuggestionCard;

	private JsonTypeInfo<ProactiveSuggestionRead>? _ProactiveSuggestionRead;

	private JsonTypeInfo<ProactiveSuggestionSocial>? _ProactiveSuggestionSocial;

	private JsonTypeInfo<SuggestionsLabSweep>? _SuggestionsLabSweep;

	private JsonTypeInfo<IReadOnlyList<ProactiveSuggestionCard>>? _IReadOnlyListProactiveSuggestionCard;

	private JsonTypeInfo<IReadOnlyList<ProactiveSuggestionRead>>? _IReadOnlyListProactiveSuggestionRead;

	private JsonTypeInfo<IReadOnlyList<string>>? _IReadOnlyListString;

	private JsonTypeInfo<DateTimeOffset>? _DateTimeOffset;

	private JsonTypeInfo<DateTimeOffset?>? _NullableDateTimeOffset;

	private JsonTypeInfo<Guid>? _Guid;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		WriteIndented = true
	};

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_role = JsonEncodedText.Encode("role");

	private static readonly JsonEncodedText PropName_description = JsonEncodedText.Encode("description");

	private static readonly JsonEncodedText PropName_every_minutes = JsonEncodedText.Encode("every_minutes");

	private static readonly JsonEncodedText PropName_title = JsonEncodedText.Encode("title");

	private static readonly JsonEncodedText PropName_clamped_interval_minutes = JsonEncodedText.Encode("clamped_interval_minutes");

	private static readonly JsonEncodedText PropName_cadence_label = JsonEncodedText.Encode("cadence_label");

	private static readonly JsonEncodedText PropName_cadence_spoken_label = JsonEncodedText.Encode("cadence_spoken_label");

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_agent_prompt = JsonEncodedText.Encode("agent_prompt");

	private static readonly JsonEncodedText PropName_check_reason = JsonEncodedText.Encode("check_reason");

	private static readonly JsonEncodedText PropName_server_suggestion_id = JsonEncodedText.Encode("server_suggestion_id");

	private static readonly JsonEncodedText PropName_clicky_slug = JsonEncodedText.Encode("clicky_slug");

	private static readonly JsonEncodedText PropName_new_clicky = JsonEncodedText.Encode("new_clicky");

	private static readonly JsonEncodedText PropName_routine = JsonEncodedText.Encode("routine");

	private static readonly JsonEncodedText PropName_integration_name = JsonEncodedText.Encode("integration_name");

	private static readonly JsonEncodedText PropName_created_at = JsonEncodedText.Encode("created_at");

	private static readonly JsonEncodedText PropName_viewed_at = JsonEncodedText.Encode("viewed_at");

	private static readonly JsonEncodedText PropName_glanced_at = JsonEncodedText.Encode("glanced_at");

	private static readonly JsonEncodedText PropName_finishes_on_its_own = JsonEncodedText.Encode("finishes_on_its_own");

	private static readonly JsonEncodedText PropName_outcome = JsonEncodedText.Encode("outcome");

	private static readonly JsonEncodedText PropName_plan = JsonEncodedText.Encode("plan");

	private static readonly JsonEncodedText PropName_result = JsonEncodedText.Encode("result");

	private static readonly JsonEncodedText PropName_result_where = JsonEncodedText.Encode("result_where");

	private static readonly JsonEncodedText PropName_minutes = JsonEncodedText.Encode("minutes");

	private static readonly JsonEncodedText PropName_reads = JsonEncodedText.Encode("reads");

	private static readonly JsonEncodedText PropName_gets = JsonEncodedText.Encode("gets");

	private static readonly JsonEncodedText PropName_result_kind = JsonEncodedText.Encode("result_kind");

	private static readonly JsonEncodedText PropName_social = JsonEncodedText.Encode("social");

	private static readonly JsonEncodedText PropName_sketch = JsonEncodedText.Encode("sketch");

	private static readonly JsonEncodedText PropName_drawing = JsonEncodedText.Encode("drawing");

	private static readonly JsonEncodedText PropName_needs_browser = JsonEncodedText.Encode("needs_browser");

	private static readonly JsonEncodedText PropName_expires_at = JsonEncodedText.Encode("expires_at");

	private static readonly JsonEncodedText PropName_label = JsonEncodedText.Encode("label");

	private static readonly JsonEncodedText PropName_app = JsonEncodedText.Encode("app");

	private static readonly JsonEncodedText PropName_site = JsonEncodedText.Encode("site");

	private static readonly JsonEncodedText PropName_count = JsonEncodedText.Encode("count");

	private static readonly JsonEncodedText PropName_avatar_urls = JsonEncodedText.Encode("avatar_urls");

	private static readonly JsonEncodedText PropName_user_id = JsonEncodedText.Encode("user_id");

	private static readonly JsonEncodedText PropName_job_id = JsonEncodedText.Encode("job_id");

	private static readonly JsonEncodedText PropName_saved_at = JsonEncodedText.Encode("saved_at");

	private static readonly JsonEncodedText PropName_duration_seconds = JsonEncodedText.Encode("duration_seconds");

	private static readonly JsonEncodedText PropName_cards = JsonEncodedText.Encode("cards");

	private static readonly JsonEncodedText PropName_morning_headline = JsonEncodedText.Encode("morning_headline");

	private static readonly JsonEncodedText PropName_morning_headline_line = JsonEncodedText.Encode("morning_headline_line");

	private static readonly JsonEncodedText PropName_curated_evidence = JsonEncodedText.Encode("curated_evidence");

	private static readonly JsonEncodedText PropName_has_research = JsonEncodedText.Encode("has_research");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)base.Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)base.Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)base.Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<ProactiveCheckReason> ProactiveCheckReason => _ProactiveCheckReason ?? (_ProactiveCheckReason = (JsonTypeInfo<ProactiveCheckReason>)base.Options.GetTypeInfo(typeof(ProactiveCheckReason)));

	public JsonTypeInfo<ProactiveNewClicky> ProactiveNewClicky => _ProactiveNewClicky ?? (_ProactiveNewClicky = (JsonTypeInfo<ProactiveNewClicky>)base.Options.GetTypeInfo(typeof(ProactiveNewClicky)));

	public JsonTypeInfo<ProactiveRoutine> ProactiveRoutine => _ProactiveRoutine ?? (_ProactiveRoutine = (JsonTypeInfo<ProactiveRoutine>)base.Options.GetTypeInfo(typeof(ProactiveRoutine)));

	public JsonTypeInfo<ProactiveSuggestionCard> ProactiveSuggestionCard => _ProactiveSuggestionCard ?? (_ProactiveSuggestionCard = (JsonTypeInfo<ProactiveSuggestionCard>)base.Options.GetTypeInfo(typeof(ProactiveSuggestionCard)));

	public JsonTypeInfo<ProactiveSuggestionRead> ProactiveSuggestionRead => _ProactiveSuggestionRead ?? (_ProactiveSuggestionRead = (JsonTypeInfo<ProactiveSuggestionRead>)base.Options.GetTypeInfo(typeof(ProactiveSuggestionRead)));

	public JsonTypeInfo<ProactiveSuggestionSocial> ProactiveSuggestionSocial => _ProactiveSuggestionSocial ?? (_ProactiveSuggestionSocial = (JsonTypeInfo<ProactiveSuggestionSocial>)base.Options.GetTypeInfo(typeof(ProactiveSuggestionSocial)));

	public JsonTypeInfo<SuggestionsLabSweep> SuggestionsLabSweep => _SuggestionsLabSweep ?? (_SuggestionsLabSweep = (JsonTypeInfo<SuggestionsLabSweep>)base.Options.GetTypeInfo(typeof(SuggestionsLabSweep)));

	public JsonTypeInfo<IReadOnlyList<ProactiveSuggestionCard>> IReadOnlyListProactiveSuggestionCard => _IReadOnlyListProactiveSuggestionCard ?? (_IReadOnlyListProactiveSuggestionCard = (JsonTypeInfo<IReadOnlyList<ProactiveSuggestionCard>>)base.Options.GetTypeInfo(typeof(IReadOnlyList<ProactiveSuggestionCard>)));

	public JsonTypeInfo<IReadOnlyList<ProactiveSuggestionRead>> IReadOnlyListProactiveSuggestionRead => _IReadOnlyListProactiveSuggestionRead ?? (_IReadOnlyListProactiveSuggestionRead = (JsonTypeInfo<IReadOnlyList<ProactiveSuggestionRead>>)base.Options.GetTypeInfo(typeof(IReadOnlyList<ProactiveSuggestionRead>)));

	public JsonTypeInfo<IReadOnlyList<string>> IReadOnlyListString => _IReadOnlyListString ?? (_IReadOnlyListString = (JsonTypeInfo<IReadOnlyList<string>>)base.Options.GetTypeInfo(typeof(IReadOnlyList<string>)));

	public JsonTypeInfo<DateTimeOffset> DateTimeOffset => _DateTimeOffset ?? (_DateTimeOffset = (JsonTypeInfo<DateTimeOffset>)base.Options.GetTypeInfo(typeof(DateTimeOffset)));

	public JsonTypeInfo<DateTimeOffset?> NullableDateTimeOffset => _NullableDateTimeOffset ?? (_NullableDateTimeOffset = (JsonTypeInfo<DateTimeOffset?>)base.Options.GetTypeInfo(typeof(DateTimeOffset?)));

	public JsonTypeInfo<Guid> Guid => _Guid ?? (_Guid = (JsonTypeInfo<Guid>)base.Options.GetTypeInfo(typeof(Guid)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)base.Options.GetTypeInfo(typeof(int?)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public static SuggestionsLabJsonContext Default { get; } = new SuggestionsLabJsonContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double?> Create_NullableDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<double>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ProactiveCheckReason> Create_ProactiveCheckReason(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveCheckReason> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(ProactiveCheckReason), new JsonStringEnumConverter<ProactiveCheckReason>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ProactiveCheckReason>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ProactiveNewClicky> Create_ProactiveNewClicky(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveNewClicky> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProactiveNewClicky> objectInfo = new JsonObjectInfoValues<ProactiveNewClicky>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ProactiveNewClicky((string)args[0], (string)args[1], (string)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProactiveNewClickyPropInit(options),
				ConstructorParameterMetadataInitializer = ProactiveNewClickyCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ProactiveNewClicky).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = ProactiveNewClickySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProactiveNewClickyPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveNewClicky),
			Converter = null,
			Getter = (object obj) => ((ProactiveNewClicky)obj).Name,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveNewClicky).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveNewClicky),
			Converter = null,
			Getter = (object obj) => ((ProactiveNewClicky)obj).Role,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Role",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveNewClicky).GetProperty("Role", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveNewClicky),
			Converter = null,
			Getter = (object obj) => ((ProactiveNewClicky)obj).Description,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Description",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveNewClicky).GetProperty("Description", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private void ProactiveNewClickySerializeHandler(Utf8JsonWriter writer, ProactiveNewClicky? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string role = value.Role;
		if (role != null)
		{
			writer.WriteString(PropName_role, role);
		}
		string description = value.Description;
		if (description != null)
		{
			writer.WriteString(PropName_description, description);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ProactiveNewClickyCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Role",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Description",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<ProactiveRoutine> Create_ProactiveRoutine(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveRoutine> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProactiveRoutine> objectInfo = new JsonObjectInfoValues<ProactiveRoutine>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ProactiveRoutine((int)args[0], (string)args[1]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProactiveRoutinePropInit(options),
				ConstructorParameterMetadataInitializer = ProactiveRoutineCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ProactiveRoutine).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(int),
					typeof(string)
				}, null),
				SerializeHandler = ProactiveRoutineSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProactiveRoutinePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveRoutine),
			Converter = null,
			Getter = (object obj) => ((ProactiveRoutine)obj).EveryMinutes,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EveryMinutes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveRoutine).GetProperty("EveryMinutes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveRoutine),
			Converter = null,
			Getter = (object obj) => ((ProactiveRoutine)obj).Title,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Title",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveRoutine).GetProperty("Title", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveRoutine),
			Converter = null,
			Getter = (object obj) => ((ProactiveRoutine)obj).ClampedIntervalMinutes,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClampedIntervalMinutes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveRoutine).GetProperty("ClampedIntervalMinutes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveRoutine),
			Converter = null,
			Getter = (object obj) => ((ProactiveRoutine)obj).CadenceLabel,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CadenceLabel",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveRoutine).GetProperty("CadenceLabel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveRoutine),
			Converter = null,
			Getter = (object obj) => ((ProactiveRoutine)obj).CadenceSpokenLabel,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CadenceSpokenLabel",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveRoutine).GetProperty("CadenceSpokenLabel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		return array;
	}

	private void ProactiveRoutineSerializeHandler(Utf8JsonWriter writer, ProactiveRoutine? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_every_minutes, value.EveryMinutes);
		string title = value.Title;
		if (title != null)
		{
			writer.WriteString(PropName_title, title);
		}
		writer.WriteNumber(PropName_clamped_interval_minutes, value.ClampedIntervalMinutes);
		string cadenceLabel = value.CadenceLabel;
		if (cadenceLabel != null)
		{
			writer.WriteString(PropName_cadence_label, cadenceLabel);
		}
		string cadenceSpokenLabel = value.CadenceSpokenLabel;
		if (cadenceSpokenLabel != null)
		{
			writer.WriteString(PropName_cadence_spoken_label, cadenceSpokenLabel);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ProactiveRoutineCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "EveryMinutes",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Title",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<ProactiveSuggestionCard> Create_ProactiveSuggestionCard(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveSuggestionCard> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProactiveSuggestionCard> objectInfo = new JsonObjectInfoValues<ProactiveSuggestionCard>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ProactiveSuggestionCard
				{
					Id = (Guid)args[0],
					Title = (string)args[1],
					Description = (string)args[2],
					AgentPrompt = (string)args[3],
					CheckReason = (ProactiveCheckReason)args[4],
					ServerSuggestionId = (int?)args[5],
					ClickySlug = (string)args[6],
					NewClicky = (ProactiveNewClicky)args[7],
					Routine = (ProactiveRoutine)args[8],
					IntegrationName = (string)args[9],
					CreatedAt = (DateTimeOffset)args[10],
					ViewedAt = (DateTimeOffset?)args[11],
					GlancedAt = (DateTimeOffset?)args[12],
					FinishesOnItsOwn = (bool?)args[13],
					Outcome = (string)args[14],
					Plan = (IReadOnlyList<string>)args[15],
					Result = (string)args[16],
					ResultWhere = (string)args[17],
					Minutes = (int?)args[18],
					Reads = (IReadOnlyList<ProactiveSuggestionRead>)args[19],
					Gets = (string)args[20],
					ResultKind = (string)args[21],
					Social = (ProactiveSuggestionSocial)args[22],
					Sketch = (string)args[23],
					Drawing = (string)args[24],
					NeedsBrowser = (bool?)args[25]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProactiveSuggestionCardPropInit(options),
				ConstructorParameterMetadataInitializer = ProactiveSuggestionCardCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = ProactiveSuggestionCardSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProactiveSuggestionCardPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[27];
		JsonPropertyInfoValues<Guid> propertyInfo = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Id,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Title,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Title",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Title", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Description,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Description",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Description", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).AgentPrompt,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AgentPrompt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("AgentPrompt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<ProactiveCheckReason> propertyInfo5 = new JsonPropertyInfoValues<ProactiveCheckReason>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).CheckReason,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CheckReason",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("CheckReason", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ProactiveCheckReason), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int?> propertyInfo6 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ServerSuggestionId,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ServerSuggestionId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ServerSuggestionId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ClickySlug,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClickySlug",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ClickySlug", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<ProactiveNewClicky> propertyInfo8 = new JsonPropertyInfoValues<ProactiveNewClicky>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).NewClicky,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NewClicky",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("NewClicky", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ProactiveNewClicky), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<ProactiveRoutine> propertyInfo9 = new JsonPropertyInfoValues<ProactiveRoutine>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Routine,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Routine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Routine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ProactiveRoutine), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).IntegrationName,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IntegrationName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("IntegrationName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<DateTimeOffset> propertyInfo11 = new JsonPropertyInfoValues<DateTimeOffset>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).CreatedAt,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CreatedAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("CreatedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo12 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ViewedAt,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewedAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ViewedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo13 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).GlancedAt,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlancedAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("GlancedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<bool?> propertyInfo14 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).FinishesOnItsOwn,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FinishesOnItsOwn",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("FinishesOnItsOwn", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Outcome,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Outcome",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Outcome", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo16 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Plan,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Plan",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Plan", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Result,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Result",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Result", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string> propertyInfo18 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ResultWhere,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResultWhere",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ResultWhere", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<int?> propertyInfo19 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Minutes,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minutes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Minutes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<IReadOnlyList<ProactiveSuggestionRead>> propertyInfo20 = new JsonPropertyInfoValues<IReadOnlyList<ProactiveSuggestionRead>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Reads,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reads",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Reads", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<ProactiveSuggestionRead>), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<string> propertyInfo21 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Gets,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Gets",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Gets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<string> propertyInfo22 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ResultKind,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResultKind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ResultKind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<ProactiveSuggestionSocial> propertyInfo23 = new JsonPropertyInfoValues<ProactiveSuggestionSocial>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Social,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Social",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Social", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ProactiveSuggestionSocial), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<string> propertyInfo24 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Sketch,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sketch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Sketch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<string> propertyInfo25 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).Drawing,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Drawing",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("Drawing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<bool?> propertyInfo26 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).NeedsBrowser,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NeedsBrowser",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("NeedsBrowser", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo27 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionCard),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionCard)obj).ExpiresAt,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExpiresAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionCard).GetProperty("ExpiresAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		return array;
	}

	private void ProactiveSuggestionCardSerializeHandler(Utf8JsonWriter writer, ProactiveSuggestionCard? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		string title = value.Title;
		if (title != null)
		{
			writer.WriteString(PropName_title, title);
		}
		string description = value.Description;
		if (description != null)
		{
			writer.WriteString(PropName_description, description);
		}
		string agentPrompt = value.AgentPrompt;
		if (agentPrompt != null)
		{
			writer.WriteString(PropName_agent_prompt, agentPrompt);
		}
		writer.WritePropertyName(PropName_check_reason);
		JsonSerializer.Serialize(writer, value.CheckReason, ProactiveCheckReason);
		int? serverSuggestionId = value.ServerSuggestionId;
		if (serverSuggestionId.HasValue)
		{
			writer.WritePropertyName(PropName_server_suggestion_id);
			JsonSerializer.Serialize(writer, serverSuggestionId, NullableInt32);
		}
		string clickySlug = value.ClickySlug;
		if (clickySlug != null)
		{
			writer.WriteString(PropName_clicky_slug, clickySlug);
		}
		ProactiveNewClicky newClicky = value.NewClicky;
		if ((object)newClicky != null)
		{
			writer.WritePropertyName(PropName_new_clicky);
			ProactiveNewClickySerializeHandler(writer, newClicky);
		}
		ProactiveRoutine routine = value.Routine;
		if ((object)routine != null)
		{
			writer.WritePropertyName(PropName_routine);
			ProactiveRoutineSerializeHandler(writer, routine);
		}
		string integrationName = value.IntegrationName;
		if (integrationName != null)
		{
			writer.WriteString(PropName_integration_name, integrationName);
		}
		writer.WriteString(PropName_created_at, value.CreatedAt);
		DateTimeOffset? viewedAt = value.ViewedAt;
		if (viewedAt.HasValue)
		{
			writer.WritePropertyName(PropName_viewed_at);
			JsonSerializer.Serialize(writer, viewedAt, NullableDateTimeOffset);
		}
		DateTimeOffset? glancedAt = value.GlancedAt;
		if (glancedAt.HasValue)
		{
			writer.WritePropertyName(PropName_glanced_at);
			JsonSerializer.Serialize(writer, glancedAt, NullableDateTimeOffset);
		}
		bool? finishesOnItsOwn = value.FinishesOnItsOwn;
		if (finishesOnItsOwn.HasValue)
		{
			writer.WritePropertyName(PropName_finishes_on_its_own);
			JsonSerializer.Serialize(writer, finishesOnItsOwn, NullableBoolean);
		}
		string outcome = value.Outcome;
		if (outcome != null)
		{
			writer.WriteString(PropName_outcome, outcome);
		}
		IReadOnlyList<string> plan = value.Plan;
		if (plan != null)
		{
			writer.WritePropertyName(PropName_plan);
			IReadOnlyListStringSerializeHandler(writer, plan);
		}
		string result = value.Result;
		if (result != null)
		{
			writer.WriteString(PropName_result, result);
		}
		string resultWhere = value.ResultWhere;
		if (resultWhere != null)
		{
			writer.WriteString(PropName_result_where, resultWhere);
		}
		int? minutes = value.Minutes;
		if (minutes.HasValue)
		{
			writer.WritePropertyName(PropName_minutes);
			JsonSerializer.Serialize(writer, minutes, NullableInt32);
		}
		IReadOnlyList<ProactiveSuggestionRead> reads = value.Reads;
		if (reads != null)
		{
			writer.WritePropertyName(PropName_reads);
			IReadOnlyListProactiveSuggestionReadSerializeHandler(writer, reads);
		}
		string gets = value.Gets;
		if (gets != null)
		{
			writer.WriteString(PropName_gets, gets);
		}
		string resultKind = value.ResultKind;
		if (resultKind != null)
		{
			writer.WriteString(PropName_result_kind, resultKind);
		}
		ProactiveSuggestionSocial social = value.Social;
		if ((object)social != null)
		{
			writer.WritePropertyName(PropName_social);
			ProactiveSuggestionSocialSerializeHandler(writer, social);
		}
		string sketch = value.Sketch;
		if (sketch != null)
		{
			writer.WriteString(PropName_sketch, sketch);
		}
		string drawing = value.Drawing;
		if (drawing != null)
		{
			writer.WriteString(PropName_drawing, drawing);
		}
		bool? needsBrowser = value.NeedsBrowser;
		if (needsBrowser.HasValue)
		{
			writer.WritePropertyName(PropName_needs_browser);
			JsonSerializer.Serialize(writer, needsBrowser, NullableBoolean);
		}
		DateTimeOffset? expiresAt = value.ExpiresAt;
		if (expiresAt.HasValue)
		{
			writer.WritePropertyName(PropName_expires_at);
			JsonSerializer.Serialize(writer, expiresAt, NullableDateTimeOffset);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ProactiveSuggestionCardCtorParamInit()
	{
		return new JsonParameterInfoValues[26]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(Guid),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Title",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Description",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AgentPrompt",
				ParameterType = typeof(string),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CheckReason",
				ParameterType = typeof(ProactiveCheckReason),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ServerSuggestionId",
				ParameterType = typeof(int?),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ClickySlug",
				ParameterType = typeof(string),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NewClicky",
				ParameterType = typeof(ProactiveNewClicky),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Routine",
				ParameterType = typeof(ProactiveRoutine),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "IntegrationName",
				ParameterType = typeof(string),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CreatedAt",
				ParameterType = typeof(DateTimeOffset),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewedAt",
				ParameterType = typeof(DateTimeOffset?),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlancedAt",
				ParameterType = typeof(DateTimeOffset?),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FinishesOnItsOwn",
				ParameterType = typeof(bool?),
				Position = 13,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Outcome",
				ParameterType = typeof(string),
				Position = 14,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Plan",
				ParameterType = typeof(IReadOnlyList<string>),
				Position = 15,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Result",
				ParameterType = typeof(string),
				Position = 16,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ResultWhere",
				ParameterType = typeof(string),
				Position = 17,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Minutes",
				ParameterType = typeof(int?),
				Position = 18,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Reads",
				ParameterType = typeof(IReadOnlyList<ProactiveSuggestionRead>),
				Position = 19,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Gets",
				ParameterType = typeof(string),
				Position = 20,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ResultKind",
				ParameterType = typeof(string),
				Position = 21,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Social",
				ParameterType = typeof(ProactiveSuggestionSocial),
				Position = 22,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Sketch",
				ParameterType = typeof(string),
				Position = 23,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Drawing",
				ParameterType = typeof(string),
				Position = 24,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NeedsBrowser",
				ParameterType = typeof(bool?),
				Position = 25,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<ProactiveSuggestionRead> Create_ProactiveSuggestionRead(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveSuggestionRead> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProactiveSuggestionRead> objectInfo = new JsonObjectInfoValues<ProactiveSuggestionRead>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ProactiveSuggestionRead((string)args[0], (string)args[1], (string)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProactiveSuggestionReadPropInit(options),
				ConstructorParameterMetadataInitializer = ProactiveSuggestionReadCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ProactiveSuggestionRead).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = ProactiveSuggestionReadSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProactiveSuggestionReadPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionRead),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionRead)obj).Label,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Label",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionRead).GetProperty("Label", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionRead),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionRead)obj).App,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "App",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionRead).GetProperty("App", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionRead),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionRead)obj).Site,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Site",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionRead).GetProperty("Site", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void ProactiveSuggestionReadSerializeHandler(Utf8JsonWriter writer, ProactiveSuggestionRead? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string label = value.Label;
		if (label != null)
		{
			writer.WriteString(PropName_label, label);
		}
		string app = value.App;
		if (app != null)
		{
			writer.WriteString(PropName_app, app);
		}
		string site = value.Site;
		if (site != null)
		{
			writer.WriteString(PropName_site, site);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ProactiveSuggestionReadCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "Label",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "App",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "Site",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<ProactiveSuggestionSocial> Create_ProactiveSuggestionSocial(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProactiveSuggestionSocial> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProactiveSuggestionSocial> objectInfo = new JsonObjectInfoValues<ProactiveSuggestionSocial>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ProactiveSuggestionSocial((int)args[0], (IReadOnlyList<string>)args[1]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProactiveSuggestionSocialPropInit(options),
				ConstructorParameterMetadataInitializer = ProactiveSuggestionSocialCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ProactiveSuggestionSocial).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(int),
					typeof(IReadOnlyList<string>)
				}, null),
				SerializeHandler = ProactiveSuggestionSocialSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProactiveSuggestionSocialPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionSocial),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionSocial)obj).Count,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionSocial).GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo2 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProactiveSuggestionSocial),
			Converter = null,
			Getter = (object obj) => ((ProactiveSuggestionSocial)obj).AvatarUrls,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AvatarUrls",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ProactiveSuggestionSocial).GetProperty("AvatarUrls", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private void ProactiveSuggestionSocialSerializeHandler(Utf8JsonWriter writer, ProactiveSuggestionSocial? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_count, value.Count);
		IReadOnlyList<string> avatarUrls = value.AvatarUrls;
		if (avatarUrls != null)
		{
			writer.WritePropertyName(PropName_avatar_urls);
			IReadOnlyListStringSerializeHandler(writer, avatarUrls);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ProactiveSuggestionSocialCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "Count",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "AvatarUrls",
				ParameterType = typeof(IReadOnlyList<string>),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<SuggestionsLabSweep> Create_SuggestionsLabSweep(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SuggestionsLabSweep> jsonTypeInfo))
		{
			JsonObjectInfoValues<SuggestionsLabSweep> objectInfo = new JsonObjectInfoValues<SuggestionsLabSweep>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SuggestionsLabSweep
				{
					Id = (Guid)args[0],
					UserId = (string)args[1],
					JobId = (string)args[2],
					SavedAt = (DateTimeOffset)args[3],
					DurationSeconds = (double?)args[4],
					Cards = (IReadOnlyList<ProactiveSuggestionCard>)args[5],
					MorningHeadline = (string)args[6],
					MorningHeadlineLine = (string)args[7],
					CuratedEvidence = (string)args[8]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => SuggestionsLabSweepPropInit(options),
				ConstructorParameterMetadataInitializer = SuggestionsLabSweepCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = SuggestionsLabSweepSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SuggestionsLabSweepPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<Guid> propertyInfo = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).Id,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).UserId,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UserId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("UserId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).JobId,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JobId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("JobId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<DateTimeOffset> propertyInfo4 = new JsonPropertyInfoValues<DateTimeOffset>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).SavedAt,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SavedAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("SavedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double?> propertyInfo5 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).DurationSeconds,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DurationSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("DurationSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<IReadOnlyList<ProactiveSuggestionCard>> propertyInfo6 = new JsonPropertyInfoValues<IReadOnlyList<ProactiveSuggestionCard>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).Cards,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cards",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("Cards", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<ProactiveSuggestionCard>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).MorningHeadline,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MorningHeadline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("MorningHeadline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).MorningHeadlineLine,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MorningHeadlineLine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("MorningHeadlineLine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).CuratedEvidence,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CuratedEvidence",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("CuratedEvidence", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SuggestionsLabSweep),
			Converter = null,
			Getter = (object obj) => ((SuggestionsLabSweep)obj).HasResearch,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasResearch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SuggestionsLabSweep).GetProperty("HasResearch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		return array;
	}

	private void SuggestionsLabSweepSerializeHandler(Utf8JsonWriter writer, SuggestionsLabSweep? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		string userId = value.UserId;
		if (userId != null)
		{
			writer.WriteString(PropName_user_id, userId);
		}
		string jobId = value.JobId;
		if (jobId != null)
		{
			writer.WriteString(PropName_job_id, jobId);
		}
		writer.WriteString(PropName_saved_at, value.SavedAt);
		double? durationSeconds = value.DurationSeconds;
		if (durationSeconds.HasValue)
		{
			writer.WritePropertyName(PropName_duration_seconds);
			JsonSerializer.Serialize(writer, durationSeconds, NullableDouble);
		}
		IReadOnlyList<ProactiveSuggestionCard> cards = value.Cards;
		if (cards != null)
		{
			writer.WritePropertyName(PropName_cards);
			IReadOnlyListProactiveSuggestionCardSerializeHandler(writer, cards);
		}
		string morningHeadline = value.MorningHeadline;
		if (morningHeadline != null)
		{
			writer.WriteString(PropName_morning_headline, morningHeadline);
		}
		string morningHeadlineLine = value.MorningHeadlineLine;
		if (morningHeadlineLine != null)
		{
			writer.WriteString(PropName_morning_headline_line, morningHeadlineLine);
		}
		string curatedEvidence = value.CuratedEvidence;
		if (curatedEvidence != null)
		{
			writer.WriteString(PropName_curated_evidence, curatedEvidence);
		}
		writer.WriteBoolean(PropName_has_research, value.HasResearch);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] SuggestionsLabSweepCtorParamInit()
	{
		return new JsonParameterInfoValues[9]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(Guid),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "UserId",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "JobId",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SavedAt",
				ParameterType = typeof(DateTimeOffset),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DurationSeconds",
				ParameterType = typeof(double?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Cards",
				ParameterType = typeof(IReadOnlyList<ProactiveSuggestionCard>),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MorningHeadline",
				ParameterType = typeof(string),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MorningHeadlineLine",
				ParameterType = typeof(string),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CuratedEvidence",
				ParameterType = typeof(string),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<IReadOnlyList<ProactiveSuggestionCard>> Create_IReadOnlyListProactiveSuggestionCard(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<ProactiveSuggestionCard>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<ProactiveSuggestionCard>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<ProactiveSuggestionCard>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListProactiveSuggestionCardSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<ProactiveSuggestionCard>, ProactiveSuggestionCard>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListProactiveSuggestionCardSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<ProactiveSuggestionCard>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (ProactiveSuggestionCard item in value)
		{
			ProactiveSuggestionCardSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<ProactiveSuggestionRead>> Create_IReadOnlyListProactiveSuggestionRead(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<ProactiveSuggestionRead>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<ProactiveSuggestionRead>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<ProactiveSuggestionRead>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListProactiveSuggestionReadSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<ProactiveSuggestionRead>, ProactiveSuggestionRead>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListProactiveSuggestionReadSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<ProactiveSuggestionRead>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (ProactiveSuggestionRead item in value)
		{
			ProactiveSuggestionReadSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<string>> Create_IReadOnlyListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<string>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<string>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListStringSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (string item in value)
		{
			writer.WriteStringValue(item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<DateTimeOffset> Create_DateTimeOffset(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTimeOffset> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset>(options, JsonMetadataServices.DateTimeOffsetConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateTimeOffset?> Create_NullableDateTimeOffset(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTimeOffset?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<DateTimeOffset>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Guid> Create_Guid(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Guid> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Guid>(options, JsonMetadataServices.GuidConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public SuggestionsLabJsonContext()
		: base(null)
	{
	}

	public SuggestionsLabJsonContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		base.Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(bool?))
		{
			return Create_NullableBoolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(ProactiveCheckReason))
		{
			return Create_ProactiveCheckReason(options);
		}
		if (type == typeof(ProactiveNewClicky))
		{
			return Create_ProactiveNewClicky(options);
		}
		if (type == typeof(ProactiveRoutine))
		{
			return Create_ProactiveRoutine(options);
		}
		if (type == typeof(ProactiveSuggestionCard))
		{
			return Create_ProactiveSuggestionCard(options);
		}
		if (type == typeof(ProactiveSuggestionRead))
		{
			return Create_ProactiveSuggestionRead(options);
		}
		if (type == typeof(ProactiveSuggestionSocial))
		{
			return Create_ProactiveSuggestionSocial(options);
		}
		if (type == typeof(SuggestionsLabSweep))
		{
			return Create_SuggestionsLabSweep(options);
		}
		if (type == typeof(IReadOnlyList<ProactiveSuggestionCard>))
		{
			return Create_IReadOnlyListProactiveSuggestionCard(options);
		}
		if (type == typeof(IReadOnlyList<ProactiveSuggestionRead>))
		{
			return Create_IReadOnlyListProactiveSuggestionRead(options);
		}
		if (type == typeof(IReadOnlyList<string>))
		{
			return Create_IReadOnlyListString(options);
		}
		if (type == typeof(DateTimeOffset))
		{
			return Create_DateTimeOffset(options);
		}
		if (type == typeof(DateTimeOffset?))
		{
			return Create_NullableDateTimeOffset(options);
		}
		if (type == typeof(Guid))
		{
			return Create_Guid(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		return null;
	}
}
