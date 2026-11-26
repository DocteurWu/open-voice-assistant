using System.Collections.Generic;

namespace HeyClicky.Core.Billing;

public sealed record PaywallCardFeatures(string Heading, IReadOnlyList<string> Lines);
