using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class PlanChangingSurface : NotchSurface
{
	private readonly Grid view;

	public override FrameworkElement View => view;

	public PlanChangingSurface(NotchLiveEvent.PlanChanging e)
	{
		Grid tile = CardParts.IconTile("\ue946", 15.0, DS.Hex(2450411u));
		StackPanel lines = CardParts.TwoLines(Strings.Notch.YourPlanChangesOn(e.StartsOn), Strings.Notch.VoiceAndAgentsWill);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 11.0
		};
		GelActionButton gelActionButton = new GelActionButton(Strings.Common.GotIt, null, GelAppearance.SecondaryWhite, 30.0, 14.0);
		gelActionButton.Click += delegate
		{
			if (base.Host.Actions is AppHost appHost)
			{
				appHost.DismissPlanChangingNotice();
			}
			else
			{
				base.Host.Services.Presenter.DismissLiveEvent(typeof(NotchLiveEvent.PlanChanging));
			}
		};
		stackPanel.Children.Add(gelActionButton);
		if (e.CanSwitchNow)
		{
			GelActionButton switchNow = new GelActionButton(Strings.Common.SwitchNow, null, GelAppearance.PrimaryBlue, 30.0, 14.0).Tip(Strings.Notch.MoveToTheMonthly);
			switchNow.Click += async delegate
			{
				if (base.Host.Actions is AppHost appHost)
				{
					switchNow.IsEnabledGel = false;
					if (!(await appHost.SwitchToCreditsFromPlanChangingNoticeAsync()))
					{
						switchNow.IsEnabledGel = true;
					}
				}
			};
			stackPanel.Children.Add(switchNow);
		}
		view = CardParts.HeadsUpRow(tile, lines, stackPanel, null);
	}
}
