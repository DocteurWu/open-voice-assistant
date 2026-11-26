using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Proactive;

public sealed class ProactiveAgentsClient
{
	private readonly WorkerClient worker;

	public ProactiveAgentsClient(WorkerClient worker)
	{
		this.worker = worker;
	}

	public async Task<ProactiveJobStatus> StartJobAsync(ProactiveRequestInputs inputs, DateTimeOffset now, CancellationToken ct = default(CancellationToken))
	{
		string json = BuildRequestBody(inputs, now).ToJsonString();
		try
		{
			return ParseJob((await worker.SendRawAsync(HttpMethod.Post, "/proactive-agents/jobs", Json(json), authenticated: true, ct, TimeSpan.FromSeconds(30L)).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new InvalidOperationException(Strings.Agents.SignInToGet), inputs.CheckReason, now);
		}
		catch (WorkerHttpException ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			int status = ex.Status;
			return ((status == 429 || status == 503) ? 1 : 0) != 0;
		}).Invoke())
		{
			throw new InvalidOperationException(ErrorMessage(ex.Body) ?? Strings.Agents.TheSuggestionRequestFailed(ex.Status));
		}
		catch (WorkerHttpException ex2)
		{
			throw new InvalidOperationException(Strings.Agents.TheSuggestionRequestFailed(ex2.Status));
		}
	}

	public async Task<ProactiveJobStatus> PollJobAsync(string jobId, ProactiveCheckReason reason, DateTimeOffset now, CancellationToken ct = default(CancellationToken))
	{
		return ParseJob((await worker.SendRawAsync(HttpMethod.Get, "/proactive-agents/jobs/" + Uri.EscapeDataString(jobId), null, authenticated: true, ct, TimeSpan.FromSeconds(20L)).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new InvalidOperationException(Strings.Agents.SignedOut), reason, now);
	}

	public async Task ReportResolutionAsync(IReadOnlyList<int> suggestionIds, string status, string? denyReason = null)
	{
		if (suggestionIds.Count == 0)
		{
			return;
		}
		JsonObject jsonObject = new JsonObject
		{
			["suggestion_ids"] = new JsonArray(((IEnumerable<int>)suggestionIds).Select((Func<int, JsonNode>)((int i) => i)).ToArray()),
			["status"] = status
		};
		if (denyReason != null)
		{
			jsonObject["deny_reason"] = denyReason;
		}
		try
		{
			WorkerClient workerClient = worker;
			HttpMethod post = HttpMethod.Post;
			ByteArrayContent body = Json(jsonObject.ToJsonString());
			TimeSpan? timeout = TimeSpan.FromSeconds(20L);
			await workerClient.SendRawAsync(post, "/proactive-agents/resolution", body, authenticated: true, default(CancellationToken), timeout).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Log.Info("Proactive", "resolution " + status + " not recorded: " + ex.Message);
		}
	}

	public async Task<IReadOnlyDictionary<int, string>?> FetchStatusesAsync(IReadOnlyList<int> suggestionIds, CancellationToken ct = default(CancellationToken))
	{
		if (suggestionIds.Count == 0)
		{
			return null;
		}
		try
		{
			JsonObject jsonObject = new JsonObject { ["suggestion_ids"] = new JsonArray(((IEnumerable<int>)suggestionIds).Select((Func<int, JsonNode>)((int i) => i)).ToArray()) };
			byte[] array = await worker.SendRawAsync(HttpMethod.Post, "/proactive-agents/suggestions/statuses", Json(jsonObject.ToJsonString()), authenticated: true, ct, TimeSpan.FromSeconds(15L)).ConfigureAwait(continueOnCapturedContext: false);
			if (array == null || !(JsonNode.Parse(array)?["statuses"] is JsonObject jsonObject2))
			{
				return null;
			}
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (var (s, jsonNode2) in jsonObject2)
			{
				if (int.TryParse(s, out var result))
				{
					string text2 = jsonNode2?.GetValue<string>();
					if (text2 != null)
					{
						dictionary[result] = text2;
					}
				}
			}
			return dictionary;
		}
		catch (Exception ex)
		{
			Log.Info("Proactive", "status sync: " + ex.Message);
			return null;
		}
	}

	public async Task<bool> ClaimMorningInvitationAsync(IReadOnlyList<int> suggestionIds, CancellationToken ct = default(CancellationToken))
	{
		if (suggestionIds.Count == 0)
		{
			return true;
		}
		try
		{
			JsonObject jsonObject = new JsonObject { ["suggestion_ids"] = new JsonArray(((IEnumerable<int>)suggestionIds).Select((Func<int, JsonNode>)((int i) => i)).ToArray()) };
			byte[] array = await worker.SendRawAsync(HttpMethod.Post, "/proactive-agents/invitation-claim", Json(jsonObject.ToJsonString()), authenticated: true, ct, TimeSpan.FromSeconds(10L)).ConfigureAwait(continueOnCapturedContext: false);
			int result;
			if (array != null)
			{
				JsonNode? jsonNode = JsonNode.Parse(array);
				result = ((jsonNode == null || jsonNode["granted"]?.GetValue<bool>() != false) ? 1 : 0);
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public static JsonObject BuildRequestBody(ProactiveRequestInputs inputs, DateTimeOffset now)
	{
		JsonObject jsonObject = new JsonObject
		{
			["connected_integrations"] = new JsonArray(((IEnumerable<string>)inputs.ConnectedIntegrationNames).Select((Func<string, JsonNode>)((string n) => n)).ToArray()),
			["check_reason"] = inputs.CheckReason.Wire(),
			["recent_agent_suggestions"] = new JsonArray(((IEnumerable<ProactiveHistoryEntry>)ProactiveHistory.WireEntries(inputs.RecentSuggestions, now)).Select((Func<ProactiveHistoryEntry, JsonNode>)delegate(ProactiveHistoryEntry e)
			{
				JsonObject jsonObject2 = new JsonObject
				{
					["title"] = e.Title,
					["description"] = e.Description ?? "",
					["status"] = e.WireStatus,
					["hours_ago"] = Math.Max(0.0, (now - e.DecidedAt).TotalHours)
				};
				if (e.DenyReason != null)
				{
					jsonObject2["deny_reason"] = e.DenyReason;
				}
				return jsonObject2;
			}).ToArray()),
			["local_day"] = LocalDay(now),
			["jobs"] = true,
			["reports_suggestion_views"] = true
		};
		if (inputs.ResearchOnlyForGoodMorning)
		{
			jsonObject["research_only"] = true;
		}
		if (inputs.ResearchOnlyForGoodMorning || inputs.ReadsForMorningPaper)
		{
			jsonObject["brief_style"] = "good_morning";
		}
		if (inputs.ExistingRoutines.Count > 0)
		{
			jsonObject["routines"] = new JsonArray(inputs.ExistingRoutines.Select<(string, int), JsonNode>(((string Title, int EveryMinutes) r) => new JsonObject
			{
				["title"] = r.Title,
				["every_minutes"] = r.EveryMinutes
			}).ToArray());
		}
		if (inputs.CheckReason == ProactiveCheckReason.Morning)
		{
			jsonObject["supports_morning_notch"] = true;
		}
		if (inputs.AutonomousCards)
		{
			jsonObject["autonomous_cards"] = true;
		}
		if (inputs.BrowserConnected)
		{
			jsonObject["browser_connected"] = true;
		}
		else if (inputs.BrowserAvailable)
		{
			jsonObject["browser_available"] = true;
		}
		string reuseResearch = inputs.ReuseResearch;
		if (reuseResearch != null)
		{
			jsonObject["reuse_research"] = reuseResearch;
		}
		if (inputs.Clickys.Count > 0)
		{
			jsonObject["clickys"] = new JsonArray(((IEnumerable<ProactiveClickyDescriptor>)inputs.Clickys).Select((Func<ProactiveClickyDescriptor, JsonNode>)((ProactiveClickyDescriptor c) => new JsonObject
			{
				["slug"] = c.Slug,
				["name"] = c.Name,
				["role"] = c.Role,
				["description"] = c.Description,
				["routines"] = new JsonArray(c.Routines.Select<(string, int), JsonNode>(((string Title, int EveryMinutes) r) => new JsonObject
				{
					["title"] = r.Title,
					["every_minutes"] = r.EveryMinutes
				}).ToArray()),
				["thread_ids"] = new JsonArray(((IEnumerable<string>)c.ThreadIds).Select((Func<string, JsonNode>)((string t) => t)).ToArray())
			})).ToArray());
		}
		if (inputs.CustomConnectors.Count > 0)
		{
			jsonObject["custom_connectors"] = new JsonArray(inputs.CustomConnectors.Select<(string, string), JsonNode>(((string Name, string Description) c) => new JsonObject
			{
				["name"] = c.Name,
				["description"] = c.Description
			}).ToArray());
		}
		JsonArray jsonArray = SuggestionsFeedbackForRequest(inputs.SuggestionsFeedback, now);
		if (jsonArray != null)
		{
			jsonObject["suggestions_feedback"] = jsonArray;
		}
		return jsonObject;
	}

	public static JsonArray? SuggestionsFeedbackForRequest(IReadOnlyList<SuggestionsFeedbackEntry> entries, DateTimeOffset now)
	{
		if (entries.Count == 0)
		{
			return null;
		}
		string today = LocalDay(now);
		return new JsonArray(((IEnumerable<SuggestionsFeedbackEntry>)entries).Select((Func<SuggestionsFeedbackEntry, JsonNode>)delegate(SuggestionsFeedbackEntry entry)
		{
			JsonObject jsonObject = new JsonObject
			{
				["rating"] = entry.Rating.Wire(),
				["days_ago"] = Math.Max(0, (int)((now - entry.RatedAt).TotalSeconds / 86400.0))
			};
			string comment = entry.Comment;
			if (comment != null)
			{
				jsonObject["comment"] = comment;
			}
			if (entry.LocalDay == today)
			{
				jsonObject["is_today"] = true;
			}
			return jsonObject;
		}).ToArray());
	}

	public static string LocalDay(DateTimeOffset now)
	{
		return now.LocalDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	public static ProactiveJobStatus ParseJob(byte[] bytes, ProactiveCheckReason reason, DateTimeOffset now)
	{
		JsonObject o = (JsonNode.Parse(bytes) as JsonObject) ?? throw new InvalidOperationException(Strings.Agents.TheSuggestionServiceReturned);
		ProactiveJobState state = o["status"]?.GetValue<string>() switch
		{
			"running" => ProactiveJobState.Running, 
			"succeeded" => ProactiveJobState.Succeeded, 
			"failed" => ProactiveJobState.Failed, 
			_ => ProactiveJobState.Queued, 
		};
		IReadOnlyList<ProactiveSuggestionCard> cards = null;
		if (o["suggested_agents"] is JsonArray agents)
		{
			cards = ParseCards(agents, reason, now);
		}
		string text = o["break_until"]?.GetValue<string>();
		DateTimeOffset result;
		DateTimeOffset? breakUntil = ((text != null && DateTimeOffset.TryParse(text, out result)) ? new DateTimeOffset?(result) : ((DateTimeOffset?)null));
		double value;
		return new ProactiveJobStatus(o["job_id"]?.GetValue<string>() ?? "", state, cards, o["error"]?.GetValue<string>(), breakUntil)
		{
			CuratedEvidence = Str("curated_evidence"),
			MorningHeadline = Str("morning_headline"),
			MorningHeadlineLine = Str("morning_headline_line"),
			CardLifetimeHours = ((o["card_lifetime_hours"] is JsonValue jsonValue && jsonValue.TryGetValue<double>(out value)) ? new double?(value) : ((double?)null))
		};
		string? Str(string key)
		{
			if (!(o[key] is JsonValue jsonValue2) || !jsonValue2.TryGetValue<string>(out string value2))
			{
				return null;
			}
			return value2;
		}
	}

	public static IReadOnlyList<ProactiveSuggestionCard> ParseCards(JsonArray agents, ProactiveCheckReason reason, DateTimeOffset now)
	{
		List<ProactiveSuggestionCard> list = new List<ProactiveSuggestionCard>();
		bool value7 = default(bool);
		foreach (JsonObject item in agents.OfType<JsonObject>())
		{
			JsonObject a = item;
			string text = Str("title");
			string text2 = Str("description");
			string text3 = Str("agent_prompt");
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
			{
				continue;
			}
			ProactiveNewClicky newClicky = ((a["new_clicky"] is JsonObject jsonObject) ? new ProactiveNewClicky(jsonObject["name"]?.GetValue<string>() ?? "", jsonObject["role"]?.GetValue<string>() ?? "", jsonObject["description"]?.GetValue<string>() ?? "") : null);
			int value;
			ProactiveRoutine routine = ((a["routine"] is JsonObject jsonObject2 && jsonObject2["every_minutes"] is JsonValue jsonValue && jsonValue.TryGetValue<int>(out value)) ? new ProactiveRoutine(value, jsonObject2["title"]?.GetValue<string>() ?? "") : null);
			int value2;
			int? serverSuggestionId = ((a["suggestion_id"] is JsonValue jsonValue2 && jsonValue2.TryGetValue<int>(out value2)) ? new int?(value2) : ((int?)null));
			ProactiveSuggestionCard obj = new ProactiveSuggestionCard
			{
				Title = text,
				Description = text2,
				AgentPrompt = text3,
				CheckReason = reason,
				ServerSuggestionId = serverSuggestionId
			};
			string text4 = Str("clicky_slug");
			obj.ClickySlug = ((text4 != null && text4.Length > 0) ? text4 : null);
			obj.NewClicky = newClicky;
			obj.Routine = routine;
			string text5 = Str("integration");
			obj.IntegrationName = ((text5 != null && text5.Length > 0) ? text5 : null);
			obj.CreatedAt = now;
			obj.FinishesOnItsOwn = ((a["finishes_on_its_own"] is JsonValue jsonValue3 && jsonValue3.TryGetValue<bool>(out var value3)) ? new bool?(value3) : ((bool?)null));
			obj.Outcome = NonEmpty(Str("outcome"));
			object plan;
			string value8;
			if (!(a["plan"] is JsonArray source))
			{
				plan = null;
			}
			else
			{
				List<string> list2 = (from v in source.OfType<JsonValue>()
					select (!v.TryGetValue<string>(out value8)) ? "" : value8.Trim() into step
					where step.Length > 0
					select step).ToList();
				plan = ((list2 != null && list2.Count > 0) ? list2 : null);
			}
			obj.Plan = (IReadOnlyList<string>?)plan;
			obj.Result = NonEmpty(Str("result"));
			obj.ResultWhere = NonEmpty(Str("result_where"));
			obj.Minutes = ((a["minutes"] is JsonValue jsonValue4 && jsonValue4.TryGetValue<int>(out var value4)) ? new int?(value4) : ((a["minutes"] is JsonValue jsonValue5 && jsonValue5.TryGetValue<double>(out var value5)) ? new int?((int)Math.Round(value5)) : ((int?)null)));
			object reads;
			if (!(a["reads"] is JsonArray source2))
			{
				reads = null;
			}
			else
			{
				List<ProactiveSuggestionRead> list3 = (from r in source2.OfType<JsonObject>().Select(ParseRead)
					where (object)r != null
					select r).Cast<ProactiveSuggestionRead>().ToList();
				reads = ((list3 != null && list3.Count > 0) ? list3 : null);
			}
			obj.Reads = (IReadOnlyList<ProactiveSuggestionRead>?)reads;
			obj.Gets = NonEmpty(Str("gets"));
			obj.ResultKind = NonEmpty(Str("result_kind"));
			obj.Social = ((a["social"] is JsonObject jsonObject3 && jsonObject3["count"] is JsonValue jsonValue6 && jsonValue6.TryGetValue<int>(out var value6) && value6 > 0) ? new ProactiveSuggestionSocial(value6, (jsonObject3["avatar_urls"] is JsonArray source3) ? (from u in source3.OfType<JsonValue>()
				select (!u.TryGetValue<string>(out value8)) ? "" : value8 into u
				where u.Length > 0
				select u).ToList() : new List<string>()) : null);
			obj.Sketch = NonEmpty(Str("sketch"));
			obj.Drawing = NonEmpty(Str("drawing"));
			obj.NeedsBrowser = ((a["needs_browser"] is JsonValue jsonValue7 && jsonValue7.TryGetValue<bool>(out value7) && value7) ? new bool?(true) : ((bool?)null));
			list.Add(obj);
			string? Str(string k)
			{
				if (!(a[k] is JsonValue jsonValue8) || !jsonValue8.TryGetValue<string>(out value8))
				{
					return null;
				}
				return value8.Trim();
			}
		}
		return list;
	}

	private static string? NonEmpty(string? text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private static ProactiveSuggestionRead? ParseRead(JsonObject o)
	{
		string text = Str("label");
		if (text == null)
		{
			return null;
		}
		return new ProactiveSuggestionRead(text, Str("app"), Str("site"));
		string? Str(string k)
		{
			if (!(o[k] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value) || value.Trim().Length <= 0)
			{
				return null;
			}
			return value.Trim();
		}
	}

	private static ByteArrayContent Json(string json)
	{
		ByteArrayContent byteArrayContent = new ByteArrayContent(Encoding.UTF8.GetBytes(json));
		byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		return byteArrayContent;
	}

	private static string? ErrorMessage(string body)
	{
		try
		{
			return JsonNode.Parse(body)?["error"]?.GetValue<string>();
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
