using System.Collections.Generic;

namespace HeyClicky.Core.Proactive;

public sealed record ProactiveSuggestionSocial(int Count, IReadOnlyList<string> AvatarUrls);
