using System;
using System.IO;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Browser;

public sealed class ChromiumBrowserRegistrationException : IOException
{
	public string BrowserName { get; }

	public string KeyPath { get; }

	public ChromiumBrowserRegistrationException(string browserName, string keyPath, Exception inner)
	{
		BrowserName = browserName;
		KeyPath = keyPath;
		base._002Ector(Strings.Chrome.HeyclickyCouldntWriteToSRegistry(browserName, keyPath), inner);
	}
}
