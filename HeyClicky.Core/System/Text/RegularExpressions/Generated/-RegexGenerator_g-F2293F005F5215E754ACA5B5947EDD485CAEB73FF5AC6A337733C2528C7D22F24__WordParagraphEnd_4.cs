using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.15.2218")]
[SkipLocalsInit]
internal sealed class _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__WordParagraphEnd_4 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				if (TryFindNextPossibleStartingPosition(inputSpan))
				{
					int num = runtextpos;
					Capture(0, num, runtextpos = num + 6);
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 6)
				{
					int num2 = inputSpan.Slice(num).IndexOfAny(_003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_indexOfString_D474EFD1CA39D108A6187B4741FD0C789626191596A3DE21E8493678667EC153);
					if (num2 >= 0)
					{
						runtextpos = num + num2;
						return true;
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__WordParagraphEnd_4 Instance = new _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__WordParagraphEnd_4();

	private _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__WordParagraphEnd_4()
	{
		pattern = "</w:p>";
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 1;
	}
}
