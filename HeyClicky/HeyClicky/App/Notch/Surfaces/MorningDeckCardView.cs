using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Dock;
using HeyClicky.App.Proactive;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Browser;
using HeyClicky.Core.Proactive;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class MorningDeckCardView : Grid
{
	private readonly MorningDeckRolodex rolodex;

	private readonly Border dim;

	private bool hovered;

	private bool interactive = true;

	private double placeScale = 1.0;

	private MorningDeck.Placement place;

	public ProactiveSuggestionCard Card { get; }

	public int Index { get; }

	public MorningDeckCardView(ProactiveSuggestionCard card, int index, MorningDeckRolodex rolodex)
	{
		MorningDeckCardView morningDeckCardView = this;
		Card = card;
		Index = index;
		this.rolodex = rolodex;
		base.Width = 260.0;
		base.Height = 140.0;
		base.HorizontalAlignment = HorizontalAlignment.Center;
		base.VerticalAlignment = VerticalAlignment.Center;
		base.Children.Add(new ShadowLayer(12.0, DS.Black(0.45), 12.0, 6.0));
		Grid grid = new Grid
		{
			Background = Ui.Brush(DS.Hex(16119285u)),
			CornerRadius = new CornerRadius(12.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(27.0)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(TitleBar(card));
		Grid grid2 = new Grid
		{
			Padding = new Thickness(12.0, 9.0, 12.0, 9.0)
		};
		grid2.Children.Add(CardDots());
		grid2.Children.Add(new SuggestionCardDrawnBody(card, 14.0, 0.95, 15.0, titleShrinksToFit: true));
		Grid.SetRow(grid2, 1);
		grid.Children.Add(grid2);
		Ui.ClipRounded(grid, 12.0);
		base.Children.Add(grid);
		base.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(12.0),
			BorderBrush = Ui.Brush(DS.Black(0.1)),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		});
		dim = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(Colors.Black),
			Opacity = 0.0,
			IsHitTestVisible = false
		};
		base.Children.Add(dim);
		base.CenterPoint = new Vector3(130f, 70f, 0f);
		base.Background = Ui.Transparent;
		base.PointerEntered += delegate
		{
			morningDeckCardView.SetHovered(on: true);
		};
		base.PointerExited += delegate
		{
			morningDeckCardView.SetHovered(on: false);
		};
		base.Tapped += delegate
		{
			if (morningDeckCardView.interactive)
			{
				rolodex.Tapped(morningDeckCardView);
			}
		};
		base.ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
		AutomationProperties.SetName(this, card.Title);
	}

	private static FrameworkElement TitleBar(ProactiveSuggestionCard card)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0,
			Padding = new Thickness(11.0, 0.0, 11.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		string wanted = card.IntegrationName?.Trim().ToLowerInvariant();
		IReadOnlyList<AgentIntegrationInfo> source = ProactiveCoordinator.Current?.Integrations ?? Array.Empty<AgentIntegrationInfo>();
		AgentIntegrationInfo agentIntegrationInfo = (string.IsNullOrEmpty(wanted) ? null : (source.FirstOrDefault((AgentIntegrationInfo integration) => integration.DisplayName.ToLowerInvariant() == wanted) ?? source.FirstOrDefault((AgentIntegrationInfo integration) => integration.Id.ToLowerInvariant() == wanted)));
		string text = null;
		FrameworkElement frameworkElement;
		if ((object)agentIntegrationInfo != null)
		{
			frameworkElement = IntegrationLogos.Artwork(agentIntegrationInfo.PrimaryToolkitSlug, agentIntegrationInfo.DisplayName, 14.0, 8.0, agentIntegrationInfo.LogoUrl);
		}
		else
		{
			FrameworkElement frameworkElement2 = ChromeIcon.Make(14.0);
			if ((object)frameworkElement2 != null)
			{
				frameworkElement = frameworkElement2;
				text = ClickyBrowserBridge.Shared.SetupBrowserName;
			}
			else
			{
				FrameworkElement frameworkElement3 = ArcSymbols.Make("globe", 9.0, DS.Hex(5987163u));
				frameworkElement3.HorizontalAlignment = HorizontalAlignment.Center;
				frameworkElement3.VerticalAlignment = VerticalAlignment.Center;
				frameworkElement = new Grid
				{
					Children = { (UIElement)frameworkElement3 }
				};
			}
		}
		FrameworkElement frameworkElement4 = frameworkElement;
		double width = (frameworkElement.Height = 14.0);
		frameworkElement4.Width = width;
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		FrameworkElement element = frameworkElement;
		string integrationName = card.IntegrationName;
		AutomationProperties.SetName(element, (integrationName != null && integrationName.Length > 0) ? integrationName : ((!string.IsNullOrEmpty(text)) ? text : Strings.Notch.OnTheWeb));
		stackPanel.Children.Add(frameworkElement);
		string text2 = SuggestionCardWords.TimeLabel(card);
		if (text2 != null)
		{
			Color color = DS.Black(0.6);
			TextBlock textBlock = Icons.Glyph(((object)card.Routine == null) ? "\ue823" : "\ue8ee", 9.5, color);
			textBlock.FontWeight = FontWeights.SemiBold;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			TextBlock textBlock2 = Ui.Text(text2, 11.5, FontWeights.Medium, color, TextAlignment.Left, 1);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 3.0,
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)textBlock,
					(UIElement)textBlock2
				}
			});
		}
		return new Grid
		{
			Background = Ui.Brush(DS.Hex(14869218u)),
			Children = { (UIElement)stackPanel }
		};
	}

	private static FrameworkElement CardDots()
	{
		Canvas canvas = new Canvas
		{
			IsHitTestVisible = false,
			Margin = new Thickness(-12.0, -9.0, -12.0, -9.0)
		};
		for (double num = 17.0; num < 113.0; num += 34.0)
		{
			for (double num2 = 17.0; num2 < 260.0; num2 += 34.0)
			{
				Ellipse ellipse = new Ellipse
				{
					Width = 2.2,
					Height = 2.2,
					Fill = Ui.Brush(DS.Black(0.13))
				};
				Canvas.SetLeft(ellipse, num2 - 1.1);
				Canvas.SetTop(ellipse, num - 1.1);
				canvas.Children.Add(ellipse);
			}
		}
		return canvas;
	}

	private void SetHovered(bool on)
	{
		if (hovered != on)
		{
			hovered = on;
			ApplyScale(new SwiftSpring(0.3, 0.7));
		}
	}

	private void ApplyScale(SwiftSpring? spring)
	{
		float num = (float)(placeScale * ((hovered && !Anim.ReduceMotion) ? 1.03 : 1.0));
		if (spring.HasValue)
		{
			SwiftSpring valueOrDefault = spring.GetValueOrDefault();
			if (!Anim.Instant)
			{
				Anim.ScaleSpring(this, num, valueOrDefault);
				return;
			}
		}
		base.Scale = new Vector3(num, num, 1f);
	}

	public void Place(MorningDeck.Placement next, SwiftSpring? spring, bool isFront, bool animated = true)
	{
		place = next;
		placeScale = next.Scale;
		Canvas.SetZIndex(this, next.Z);
		interactive = next.Opacity > 0.0;
		base.IsHitTestVisible = interactive;
		AutomationProperties.SetHelpText(this, isFront ? Strings.Notch.OpensTodaysIdeasWithThisOne : Strings.Notch.BringsThisCardToTheFront);
		Vector3 vector = new Vector3((float)next.X, (float)next.Y, 0f);
		float num = (float)next.Opacity;
		float num2 = (float)Math.Max(0.0, 0.0 - next.Brightness);
		if (!spring.HasValue || Anim.Instant)
		{
			if (!spring.HasValue && animated && Anim.ReduceMotion && !Anim.Instant)
			{
				CubicBezierEasingFunction ease = Easing.EaseInOut(Ui.Compositor);
				MorningDeckMotion.To(this, "Translation", vector, 0.25, ease);
				MorningDeckMotion.To(this, "Rotation", (float)next.Degrees, 0.25, ease);
				MorningDeckMotion.To(this, "Opacity", num, 0.25, ease);
				MorningDeckMotion.To(dim, "Opacity", num2, 0.25, ease);
				MorningDeckMotion.ScaleTo(this, (float)next.Scale, 0.25, ease);
			}
			else
			{
				base.Translation = vector;
				base.Rotation = (float)next.Degrees;
				base.Opacity = num;
				dim.Opacity = num2;
				ApplyScale(null);
			}
		}
		else
		{
			SwiftSpring value = spring.Value;
			Compositor compositor = Ui.Compositor;
			Anim.TranslationSpring(this, vector, value);
			StartAnimation(Target(value.Scalar(compositor, (float)next.Degrees), "Rotation"));
			Anim.OpacitySpring(this, num, value);
			Anim.OpacitySpring(dim, num2, value);
			ApplyScale(value);
		}
	}

	private static CompositionAnimation Target(CompositionAnimation a, string target)
	{
		a.Target = target;
		return a;
	}
}
