using System;
using System.Collections.Generic;
using HeyClicky.Agents.Backend;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Billing;

public sealed class FeatureLimitCard : StackPanel
{
	public sealed record Offer(bool IsCustomConnector, int Limit, AgentIntegration? BlockedApp, IReadOnlyList<AgentIntegration> ConnectedApps, PaywallSource Source)
	{
		public string Kind
		{
			get
			{
				if (!IsCustomConnector)
				{
					return "app_limit";
				}
				return "custom_connector";
			}
		}
	}

	public FeatureLimitCard(Offer offer, PaywallPalette pal, Action onClose, Action onUpgrade)
	{
		base.Orientation = Orientation.Vertical;
		base.Spacing = 0.0;
		GelIconButton gelIconButton = PaywallV3Parts.CloseButton(pal, delegate
		{
			ClickyAnalytics.TrackPaywallFeatureLimit("dismissed", offer.Kind, offer.Source.WireName());
			onClose();
		});
		gelIconButton.HorizontalAlignment = HorizontalAlignment.Right;
		gelIconButton.VerticalAlignment = VerticalAlignment.Top;
		gelIconButton.Tip(Strings.Common.Close);
		Grid grid = new Grid
		{
			Height = 146.0
		};
		grid.Children.Add(Illustration(offer, pal));
		grid.Children.Add(gelIconButton);
		base.Children.Add(grid);
		string text = (offer.IsCustomConnector ? Strings.Integrations.BringYourOwnConnectors : Strings.Integrations.UhOhYouveHit);
		object obj;
		if (!offer.IsCustomConnector)
		{
			AgentIntegration blockedApp = offer.BlockedApp;
			obj = (((object)blockedApp != null) ? Strings.Integrations.FreeConnectsAppsUpgradeApp(offer.Limit, blockedApp.DisplayName, "100+") : Strings.Integrations.FreeConnectsAppsUpgrade(offer.Limit, "100+"));
		}
		else
		{
			obj = Strings.Integrations.AddAnyMcpServer;
		}
		string text2 = (string)obj;
		TextBlock textBlock = Ui.Text(text, 20.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true);
		textBlock.TextAlignment = TextAlignment.Center;
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.Margin = new Thickness(12.0, 18.0, 12.0, 0.0);
		base.Children.Add(textBlock);
		TextBlock textBlock2 = Ui.Text(text2, 13.0, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0);
		textBlock2.TextAlignment = TextAlignment.Center;
		textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock2.Margin = new Thickness(12.0, 8.0, 12.0, 0.0);
		base.Children.Add(textBlock2);
		GelButton gelButton = Button(Strings.Common.NotNow, GelAppearance.SecondaryWhite);
		gelButton.Click += delegate
		{
			ClickyAnalytics.TrackPaywallFeatureLimit("dismissed", offer.Kind, offer.Source.WireName());
			onClose();
		};
		GelButton gelButton2 = Button(Strings.Common.UpgradeHeyclicky, GelAppearance.PrimaryBlue);
		gelButton2.Click += delegate
		{
			ClickyAnalytics.TrackPaywallFeatureLimit("upgrade_pressed", offer.Kind, offer.Source.WireName());
			onUpgrade();
		};
		FrameworkElement frameworkElement = PaywallSmallWindowParts.ButtonRow(gelButton, gelButton2);
		frameworkElement.Margin = new Thickness(0.0, 24.0, 0.0, 0.0);
		base.Children.Add(frameworkElement);
		static GelButton Button(string title, GelAppearance appearance)
		{
			return new GelButton(title, appearance, GelButton.Sizing.Normal, 100.0, null, 14.0, 44.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
		}
	}

	private static FrameworkElement Illustration(Offer offer, PaywallPalette pal)
	{
		Grid obj = new Grid
		{
			Width = 240.0,
			Height = 132.0,
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Ellipse item = new Ellipse
		{
			Width = 200.0,
			Height = 200.0,
			Fill = new RadialGradientBrush
			{
				GradientStops = 
				{
					new GradientStop
					{
						Color = WithAlpha(pal.Accent, 0.22),
						Offset = 0.04
					},
					new GradientStop
					{
						Color = WithAlpha(pal.Accent, 0.0),
						Offset = 0.96
					}
				}
			},
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, -34.0, 0.0, -34.0),
			IsHitTestVisible = false
		};
		obj.Children.Add(item);
		obj.Children.Add(Placed(SideTile(offer, 0), -64.0, 10.0, -11.0));
		obj.Children.Add(Placed(SideTile(offer, 1), 64.0, 10.0, 10.0));
		Grid grid = new Grid();
		UIElementCollection children = grid.Children;
		AgentIntegration blockedApp = offer.BlockedApp;
		children.Add(((object)blockedApp != null && !offer.IsCustomConnector) ? LogoTile(blockedApp, 80.0) : PaywallPaperParts.PaperChip(PaywallPaperGlyph.Plug, 80.0, 0.0));
		FrameworkElement frameworkElement = LockBadge();
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Right;
		frameworkElement.VerticalAlignment = VerticalAlignment.Bottom;
		frameworkElement.Margin = new Thickness(0.0, 0.0, -9.0, -9.0);
		grid.Children.Add(frameworkElement);
		obj.Children.Add(Placed(grid, 0.0, 0.0, -2.0));
		obj.IsHitTestVisible = false;
		return obj;
	}

	private static FrameworkElement SideTile(Offer offer, int index)
	{
		if (!offer.IsCustomConnector && offer.ConnectedApps.Count > index)
		{
			FrameworkElement frameworkElement = LogoTile(offer.ConnectedApps[index], 58.0);
			frameworkElement.Opacity = 0.9;
			return frameworkElement;
		}
		return PaywallPaperParts.PaperChip((!offer.IsCustomConnector) ? ((index == 0) ? PaywallPaperGlyph.Mail : PaywallPaperGlyph.Apps) : ((index == 0) ? PaywallPaperGlyph.Wrench : PaywallPaperGlyph.Apps), 58.0, 0.0);
	}

	private static FrameworkElement LogoTile(AgentIntegration app, double size)
	{
		FrameworkElement frameworkElement = IntegrationLogos.Artwork(app.PrimaryToolkitSlug, app.DisplayName, size * 0.56, size * 0.4, app.LogoUrl);
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		return new Grid
		{
			Width = size,
			Height = size,
			Children = 
			{
				(UIElement)new ShadowLayer(size * 0.24, DS.Black(0.14), 6.0, 3.0),
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(size * 0.24),
					Background = Ui.Brush(DS.Hex(16777215u)),
					BorderBrush = Ui.Brush(DS.Black(0.08)),
					BorderThickness = new Thickness(1.0),
					Child = frameworkElement
				}
			}
		};
	}

	private static FrameworkElement LockBadge()
	{
		return new Grid
		{
			Width = 28.0,
			Height = 28.0,
			Children = 
			{
				(UIElement)new ShadowLayer(14.0, DS.Black(0.18), 3.0, 1.5),
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(14.0),
					Background = new LinearGradientBrush
					{
						StartPoint = new Point(0f, 0f),
						EndPoint = new Point(0f, 1f),
						GradientStops = 
						{
							new GradientStop
							{
								Color = DS.Hex(15594751u),
								Offset = 0.0
							},
							new GradientStop
							{
								Color = DS.Hex(14084095u),
								Offset = 0.18
							},
							new GradientStop
							{
								Color = DS.Hex(10668031u),
								Offset = 0.5
							},
							new GradientStop
							{
								Color = DS.Hex(10079224u),
								Offset = 0.8
							},
							new GradientStop
							{
								Color = DS.Hex(10670839u),
								Offset = 1.0
							}
						}
					},
					BorderBrush = Ui.Brush(DS.Hex(2234520u, 0.55)),
					BorderThickness = new Thickness(1.0),
					Child = Icons.PathIcon("F0 M7 11V8a5 5 0 0 1 10 0v3h1.5v10h-13V11zM9.5 11h5V8a2.5 2.5 0 0 0-5 0z", 13.0, DS.Hex(1518925u))
				}
			}
		};
	}

	private static FrameworkElement Placed(FrameworkElement element, double x, double y, double degrees)
	{
		element.HorizontalAlignment = HorizontalAlignment.Center;
		element.VerticalAlignment = VerticalAlignment.Center;
		element.RenderTransformOrigin = new Point(0.5, 0.5);
		element.RenderTransform = new CompositeTransform
		{
			Rotation = degrees,
			TranslateX = x,
			TranslateY = y
		};
		return element;
	}

	private static Color WithAlpha(Color color, double alpha)
	{
		return Color.FromArgb((byte)Math.Round(alpha * 255.0), color.R, color.G, color.B);
	}
}
