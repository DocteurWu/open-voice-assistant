using System;
using System.Collections.Generic;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionsTablePlanSlipPlacement(Guid Id, double Side, IReadOnlyDictionary<Guid, double> Pushes);
