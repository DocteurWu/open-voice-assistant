using System.Threading.Tasks;
using HeyClicky.Core.Billing;

namespace HeyClicky.App.Billing;

public interface IPaywallCardHost
{
	Task<string?> StartCheckoutAsync(string plan, string interval, string surface, PaywallSource source);

	Task<string?> OpenPortalAsync();

	void Close(PaywallCloseKind kind);

	void ContentResized();

	void ContentResizedKeepingTop()
	{
		ContentResized();
	}

	Task<string?> StartCreditResetAsync(string surface, PaywallSource source)
	{
		return Task.FromResult<string>(null);
	}

	void EmailForMoreUsage(string email)
	{
	}

	void OpenLink(string url)
	{
	}

	bool ShowCreditResetCard()
	{
		return false;
	}

	Task<string?> StartCreditResetFromCardAsync(string source)
	{
		return Task.FromResult<string>(null);
	}
}
