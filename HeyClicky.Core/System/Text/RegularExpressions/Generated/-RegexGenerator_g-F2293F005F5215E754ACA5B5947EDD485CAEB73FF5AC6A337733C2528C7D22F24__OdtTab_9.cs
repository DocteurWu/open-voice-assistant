using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.15.2218")]
[SkipLocalsInit]
internal sealed class _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__OdtTab_9 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				while (TryFindNextPossibleStartingPosition(inputSpan) && !TryMatchAtCurrentPosition(inputSpan) && runtextpos != inputSpan.Length)
				{
					runtextpos++;
					if (_003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 11)
				{
					int num2 = inputSpan.Slice(num).IndexOfAny(_003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_indexOfString_B6E25B48D6C5403C779E1AB3ECB2F42DD6921933466E65DB70DC7CFC9AC507AD);
					if (num2 >= 0)
					{
						runtextpos = num + num2;
						return true;
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				if (!span.StartsWith("<text:tab"))
				{
					return false;
				}
				int i;
				for (i = 9; (uint)i < (uint)span.Length && char.IsWhiteSpace(span[i]); i++)
				{
				}
				span = span.Slice(i);
				num += i;
				if (!span.StartsWith("/>"))
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 2);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__OdtTab_9 Instance = new _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__OdtTab_9();

	private _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__OdtTab_9()
	{
		pattern = "<text:tab\\s*/>";
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EF2293F005F5215E754ACA5B5947EDD485CAEB73FF5AC6A337733C2528C7D22F24__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 1;
	}
}
