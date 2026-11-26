using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.Ink;
using HeyClicky.App.Interop;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Browser;
using HeyClicky.Core.Proactive;
using HeyClicky.Drawing;
using HeyClicky.Drawing.Audio;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.Graphics;
using Windows.Storage;
using Windows.Storage.FileProperties;
using Windows.System;
using Windows.UI;
using Windows.UI.Text;

namespace HeyClicky.App.Proactive;

public sealed class SuggestionsTable
{
	internal sealed class CardView : Canvas
	{
		public readonly record struct Targets((double X, double Y) SlotCenter, Vector3 Translation, double Rotation, double Scale, float Opacity, int ZIndex, double RestingHeight, double SubtitleHeight, double Upward, bool TakesPointer, SuggestionsTablePhase Phase, bool IsLifted, bool IsDragged, bool ShowsSlip, bool SlipLeaving, double SlipSide, bool HeadingForTrash, double TrashAcross, double TrashDown, double CenterY, Rect HoldRect);

		private static readonly Color Paper = DS.Hex(16119285u);

		private readonly SuggestionsTable table;

		private readonly ISuggestionsTableHost host;

		private readonly ProactiveSuggestionCard card;

		private readonly SuggestionsTableLayout layout;

		private readonly double cardWidth;

		private readonly ulong seed;

		private readonly FacadeMotion slotMotion;

		private readonly FacadeMotion bounceMotion;

		private readonly FacadeMotion crumpleMotion;

		private readonly FacadeMotion stampMotion;

		private readonly Canvas bounceHost = new Canvas();

		private readonly Grid faceHost = new Grid();

		private readonly Canvas padLayer = new Canvas
		{
			IsHitTestVisible = false
		};

		private readonly Grid crumpleOuter = new Grid();

		private readonly Grid crumpleInner = new Grid();

		private readonly Canvas overlays = new Canvas
		{
			IsHitTestVisible = false
		};

		private readonly CardShadow shadow = new CardShadow(14.0);

		private readonly Grid subtitleHost = new Grid
		{
			VerticalAlignment = VerticalAlignment.Top
		};

		private readonly Line subtitleRule;

		private readonly FacadeMotion subtitleRuleMotion;

		private readonly Run lead;

		private readonly Run rest;

		private readonly SolidColorBrush leadBrush = new SolidColorBrush(DS.Hex(3356221u, 0.0));

		private readonly SolidColorBrush restBrush = new SolidColorBrush(DS.Hex(8027783u, 0.0));

		private readonly Grid footerHost = new Grid();

		private readonly Canvas footerLeaving = new Canvas
		{
			IsHitTestVisible = false
		};

		private FrameworkElement? footerContent;

		private StackPanel? answersRow;

		private readonly Image stamp = new Image
		{
			IsHitTestVisible = false,
			Opacity = 0.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 40.0, 18.0, 0.0)
		};

		private readonly CrumpleLayer crumple;

		private readonly FrameValue restingHeightValue;

		private readonly FrameValue subtitleValue;

		private readonly FrameValue upwardValue;

		private Targets targets;

		private bool hasTargets;

		private PlanSlipView? pad;

		private FacadeMotion? padMotion;

		private double padBuiltSide;

		private UIElement? circle;

		private UIElement? sparkles;

		private SuggestionsTablePhase? footerPhase;

		private string? stampWord;

		private bool subtitleShown;

		private FrameRun? crumpleRun;

		private FrameRun? flightRun;

		private FrameRun? subtitleRun;

		private bool isFlying;

		private TextBox? adjustBox;

		private TextBlock? talkHint;

		private bool isNahHovered;

		private Point? pressedAt;

		private bool dragging;

		private uint pointerId;

		private readonly List<(double Time, Point At)> samples = new List<(double, Point)>();

		public Rect Frame
		{
			get
			{
				double x = targets.SlotCenter.X + (double)targets.Translation.X - cardWidth / 2.0;
				double y = targets.SlotCenter.Y + (double)targets.Translation.Y - targets.RestingHeight / 2.0 - targets.Upward;
				return new Rect(x, y, cardWidth, targets.RestingHeight + targets.SubtitleHeight);
			}
		}

		public Rect? SlipFrame
		{
			get
			{
				if ((object)pad == null || !targets.ShowsSlip || pad.ActualHeight <= 0.0)
				{
					return null;
				}
				Rect frame = Frame;
				double num = frame.X + cardWidth / 2.0 + PadOut(targets.SlipSide);
				return new Rect(y: frame.Y + frame.Height / 2.0 - pad.ActualHeight / 2.0, x: num - layout.SlipWidth / 2.0, width: layout.SlipWidth, height: pad.ActualHeight);
			}
		}

		private double CurrentPush => targets.Translation.X - table.RestOffset(card.Id).X - ((table.liveDrag?.Id == card.Id) ? table.liveDrag.Value.Translation.X : 0f);

		public CardView(SuggestionsTable table, ISuggestionsTableHost host, ProactiveSuggestionCard card, SuggestionsTableLayout layout)
		{
			this.table = table;
			this.host = host;
			this.card = card;
			this.layout = layout;
			cardWidth = layout.CardWidth;
			seed = SuggestionsTablePaperBall.SeedFor(card.Id);
			this.StaysLeftToRight();
			base.Width = cardWidth;
			slotMotion = new FacadeMotion(this);
			bounceMotion = new FacadeMotion(bounceHost);
			crumpleMotion = new FacadeMotion(crumpleOuter);
			stampMotion = new FacadeMotion(stamp);
			base.Opacity = 0.0;
			bounceHost.Width = cardWidth;
			base.Children.Add(bounceHost);
			faceHost.Width = cardWidth;
			bounceHost.Children.Add(faceHost);
			faceHost.Children.Add(padLayer);
			faceHost.Children.Add(crumpleOuter);
			faceHost.Children.Add(overlays);
			crumple = new CrumpleLayer(seed);
			crumpleOuter.Children.Add(crumple.ShadowCaster);
			crumpleOuter.Children.Add(crumpleInner);
			crumpleInner.Children.Add(shadow);
			Grid item = BuildFace(out subtitleRule, out lead, out rest);
			subtitleRuleMotion = new FacadeMotion(subtitleRule);
			crumpleInner.Children.Add(item);
			crumpleInner.Children.Add(new Border
			{
				CornerRadius = new CornerRadius(14.0),
				BorderBrush = Ui.Brush(DS.Black(0.12)),
				BorderThickness = new Thickness(1.0),
				IsHitTestVisible = false
			});
			crumpleInner.Children.Add(stamp);
			crumpleInner.Children.Add(crumple.Overlay);
			crumpleInner.Background = Ui.Brush(Colors.Transparent);
			restingHeightValue = new FrameValue(layout.CardHeight, delegate
			{
				Relayout();
			});
			subtitleValue = new FrameValue(0.0, delegate
			{
				Relayout();
			});
			upwardValue = new FrameValue(0.0, delegate
			{
				Relayout();
			});
			Relayout();
			crumpleInner.PointerEntered += delegate
			{
				if (targets.TakesPointer)
				{
					Hover(hovering: true);
				}
			};
			crumpleInner.PointerExited += delegate(object _, PointerRoutedEventArgs e)
			{
				if (!PointerFrames.IsStale(e))
				{
					Hover(hovering: false);
				}
			};
			crumpleInner.PointerPressed += OnPressed;
			crumpleInner.PointerMoved += OnMoved;
			crumpleInner.PointerReleased += OnReleased;
			crumpleInner.PointerCaptureLost += delegate
			{
				EndPress(null);
			};
			AutomationProperties.SetName(this, card.Title);
		}

		private Grid BuildFace(out Line rule, out Run leadRun, out Run restRun)
		{
			Grid grid = new Grid
			{
				Background = Ui.Brush(Paper),
				CornerRadius = new CornerRadius(14.0)
			};
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grid.Children.Add(TitleBar());
			Grid grid2 = new Grid
			{
				Padding = new Thickness(16.0, 13.0, 16.0, 13.0)
			};
			Grid.SetRow(grid2, 1);
			FrameworkElement item = CardDots();
			Grid mainBack = new Grid
			{
				IsHitTestVisible = false,
				Children = { (UIElement)item }
			};
			Grid.SetRow(mainBack, 1);
			mainBack.SizeChanged += delegate(object _, SizeChangedEventArgs e)
			{
				mainBack.Clip = new RectangleGeometry
				{
					Rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height)
				};
			};
			grid.Children.Add(mainBack);
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star),
				MinHeight = 10.0
			});
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grid2.Children.Add(new SuggestionCardDrawnBody(card, 15.5, 1.0)
			{
				VerticalAlignment = VerticalAlignment.Top
			});
			(string Lead, string Remainder) tuple = SuggestionCardWords.SubtitleParts(card.Description);
			string item2 = tuple.Lead;
			string item3 = tuple.Remainder;
			leadRun = new Run
			{
				Text = item2,
				FontWeight = FontWeights.Medium,
				Foreground = leadBrush
			};
			restRun = new Run
			{
				Text = ((item3.Length == 0) ? "" : (" " + item3)),
				Foreground = restBrush
			};
			TextBlock textBlock = SubtitleBlock(TableTextMeasure.Shared.SubtitleLineHeight);
			textBlock.Inlines.Add(leadRun);
			textBlock.Inlines.Add(restRun);
			textBlock.Margin = new Thickness(0.0, 9.0, 0.0, 12.0);
			rule = new Line
			{
				X1 = 0.0,
				X2 = cardWidth - 32.0,
				Y1 = 0.5,
				Y2 = 0.5,
				Stroke = Ui.Brush(DS.Black(0.14)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 3.0, 3.0 },
				Opacity = 0.0,
				VerticalAlignment = VerticalAlignment.Top
			};
			Grid item4 = new Grid
			{
				Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top,
				Children = 
				{
					(UIElement)textBlock,
					(UIElement)rule
				}
			};
			subtitleHost.Children.Add(item4);
			subtitleHost.Height = 0.0;
			subtitleHost.SizeChanged += delegate(object _, SizeChangedEventArgs e)
			{
				subtitleHost.Clip = new RectangleGeometry
				{
					Rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height)
				};
			};
			Grid.SetRow(subtitleHost, 1);
			grid2.Children.Add(subtitleHost);
			Grid.SetRow(footerHost, 3);
			grid2.Children.Add(footerHost);
			Grid.SetRowSpan(footerLeaving, 4);
			grid2.Children.Add(footerLeaving);
			grid.Children.Add(grid2);
			ProactiveSuggestionSocial social = card.Social;
			if ((object)social != null)
			{
				FrameworkElement frameworkElement = SocialLine(social);
				Grid.SetRow(frameworkElement, 2);
				grid.Children.Add(frameworkElement);
			}
			return grid;
		}

		public static TextBlock TitleText(string text)
		{
			return Ui.Text(text, 15.5, FontWeights.SemiBold, DS.Hex(1908258u), TextAlignment.Left, 0, wrap: true);
		}

		public static TextBlock SubtitleBlock(double lineHeight)
		{
			return new TextBlock
			{
				FontSize = 12.5,
				FontFamily = DS.Fonts.For(12.5),
				TextWrapping = TextWrapping.WrapWholeWords,
				IsTextScaleFactorEnabled = false,
				LineHeight = lineHeight,
				LineStackingStrategy = LineStackingStrategy.BlockLineHeight
			};
		}

		private Grid TitleBar()
		{
			Grid obj = new Grid
			{
				Height = 32.0,
				Background = Ui.Brush(DS.Hex(14869218u)),
				Padding = new Thickness(12.0, 0.0, 12.0, 0.0)
			};
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 7.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel.Children.Add(WhereIcon());
			string text = SuggestionCardWords.TimeLabel(card);
			if (text != null)
			{
				Color color = DS.Black(0.6);
				TextBlock textBlock = Icons.Glyph(((object)card.Routine == null) ? "\ue823" : "\ue8ee", 10.0, color);
				textBlock.FontWeight = FontWeights.SemiBold;
				textBlock.VerticalAlignment = VerticalAlignment.Center;
				TextBlock textBlock2 = Ui.Text(text, 12.0, FontWeights.Medium, color, TextAlignment.Left, 1);
				textBlock2.VerticalAlignment = VerticalAlignment.Center;
				stackPanel.Children.Add(new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 4.0,
					VerticalAlignment = VerticalAlignment.Center,
					Children = 
					{
						(UIElement)textBlock,
						(UIElement)textBlock2
					}
				});
			}
			obj.Children.Add(stackPanel);
			return obj;
		}

		private FrameworkElement WhereIcon()
		{
			string wanted = card.IntegrationName?.Trim().ToLowerInvariant();
			if (!string.IsNullOrEmpty(wanted))
			{
				AgentIntegrationInfo agentIntegrationInfo = host.Integrations.FirstOrDefault((AgentIntegrationInfo i) => i.DisplayName.ToLowerInvariant() == wanted) ?? host.Integrations.FirstOrDefault((AgentIntegrationInfo i) => i.Id.ToLowerInvariant() == wanted);
				if ((object)agentIntegrationInfo != null)
				{
					FrameworkElement frameworkElement = IntegrationLogos.Artwork(agentIntegrationInfo.PrimaryToolkitSlug, agentIntegrationInfo.DisplayName, 15.0, 9.0, agentIntegrationInfo.LogoUrl);
					double width = (frameworkElement.Height = 15.0);
					frameworkElement.Width = width;
					frameworkElement.VerticalAlignment = VerticalAlignment.Center;
					return frameworkElement;
				}
			}
			FrameworkElement frameworkElement2 = WorkBrowserIcon.Image();
			if ((object)frameworkElement2 != null)
			{
				return frameworkElement2;
			}
			TextBlock textBlock = Icons.Glyph("\ue774", 10.0, DS.Hex(5987163u));
			textBlock.FontWeight = FontWeights.Bold;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			return textBlock;
		}

		private static FrameworkElement CardDots()
		{
			GeometryGroup geometryGroup = new GeometryGroup();
			for (double num = 17.0; num < 1000.0; num += 34.0)
			{
				geometryGroup.Children.Add(new LineGeometry
				{
					StartPoint = new Point(17.0, num),
					EndPoint = new Point(640.0, num)
				});
			}
			return new Path
			{
				Data = geometryGroup,
				Stroke = Ui.Brush(DS.Black(0.13)),
				StrokeThickness = 2.2,
				StrokeDashArray = new DoubleCollection { 0.0, 15.454545454545453 },
				StrokeDashCap = PenLineCap.Round,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				IsHitTestVisible = false,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, -0.0, 0.0, 0.0)
			};
		}

		private static FrameworkElement SocialLine(ProactiveSuggestionSocial social)
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 7.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			if (social.AvatarUrls.Count > 0)
			{
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = -6.0
				};
				foreach (string item in social.AvatarUrls.Take(3))
				{
					Grid grid = new Grid
					{
						Width = 18.0,
						Height = 18.0
					};
					grid.Children.Add(new Ellipse
					{
						Fill = Ui.Brush(DS.Hex(14343392u))
					});
					if (Uri.TryCreate(item, UriKind.Absolute, out Uri result) && result.Scheme == Uri.UriSchemeHttps)
					{
						BitmapImage bitmapImage = new BitmapImage
						{
							DecodePixelWidth = 36,
							DecodePixelType = DecodePixelType.Physical
						};
						bitmapImage.UriSource = result;
						grid.Children.Add(new Ellipse
						{
							Fill = new ImageBrush
							{
								ImageSource = bitmapImage,
								Stretch = Stretch.UniformToFill
							}
						});
					}
					grid.Children.Add(new Ellipse
					{
						Stroke = Ui.Brush(Paper),
						StrokeThickness = 1.5
					});
					stackPanel2.Children.Add(grid);
				}
				stackPanel.Children.Add(stackPanel2);
			}
			TextBlock textBlock = new TextBlock
			{
				FontSize = 11.0,
				FontFamily = DS.Fonts.For(11.0),
				IsTextScaleFactorEnabled = false,
				MaxLines = 1,
				TextTrimming = TextTrimming.CharacterEllipsis,
				VerticalAlignment = VerticalAlignment.Center
			};
			string text = Strings.Suggestions.RanAnAgentLikeThis(social.Count);
			Match match = Regex.Match(text, "\\d(?:[\\d.,'\u00a0\u202f٫٬]*\\d)?");
			SolidColorBrush foreground = Ui.Brush(DS.Hex(9080471u));
			if (match.Success)
			{
				if (match.Index > 0)
				{
					textBlock.Inlines.Add(new Run
					{
						Text = text.Substring(0, match.Index),
						Foreground = foreground
					});
				}
				textBlock.Inlines.Add(new Run
				{
					Text = match.Value,
					FontWeight = FontWeights.Bold,
					Foreground = Ui.Brush(DS.Hex(5922148u))
				});
				if (match.Index + match.Length < text.Length)
				{
					InlineCollection inlines = textBlock.Inlines;
					Run run = new Run();
					string text2 = text;
					int num = match.Index + match.Length;
					run.Text = text2.Substring(num, text2.Length - num);
					run.Foreground = foreground;
					inlines.Add(run);
				}
			}
			else
			{
				textBlock.Inlines.Add(new Run
				{
					Text = text,
					Foreground = foreground
				});
			}
			stackPanel.Children.Add(textBlock);
			Grid obj = new Grid
			{
				Height = 36.0,
				Padding = new Thickness(16.0, 0.0, 16.0, 0.0),
				Children = 
				{
					(UIElement)stackPanel,
					(UIElement)new Border
					{
						Height = 1.0,
						VerticalAlignment = VerticalAlignment.Top,
						Margin = new Thickness(-16.0, 0.0, -16.0, 0.0),
						Background = Ui.Brush(DS.Black(0.07))
					}
				}
			};
			AutomationProperties.SetName(obj, Strings.Suggestions.PeopleRanAnAgentLike(social.Count));
			return obj;
		}

		private void SetFooter(SuggestionsTablePhase phase, TableMotion motion)
		{
			bool flag = phase == SuggestionsTablePhase.Adjusting;
			bool flag2 = footerPhase == SuggestionsTablePhase.Adjusting;
			bool enabled = phase == SuggestionsTablePhase.Resting;
			SuggestionsTablePhase? suggestionsTablePhase = footerPhase;
			if (suggestionsTablePhase.HasValue && flag == flag2)
			{
				if ((object)answersRow != null)
				{
					SetAnswersEnabled(answersRow, enabled);
				}
				footerPhase = phase;
				return;
			}
			suggestionsTablePhase = footerPhase;
			bool flag3 = suggestionsTablePhase.HasValue;
			footerPhase = phase;
			FrameworkElement leaving = footerContent;
			Point? point = null;
			double width = 0.0;
			if ((object)leaving != null && flag3 && !motion.IsNone && !Anim.Instant && leaving.ActualWidth > 0.0)
			{
				try
				{
					point = leaving.TransformToVisual(footerLeaving).TransformPoint(new Point(0f, 0f));
					width = leaving.ActualWidth;
				}
				catch (Exception)
				{
					point = null;
				}
			}
			if (!flag)
			{
				adjustBox = null;
				talkHint = null;
			}
			answersRow = (flag ? null : Answers(enabled));
			FrameworkElement frameworkElement = (footerContent = answersRow ?? AdjustingNote());
			footerHost.Children.Clear();
			footerHost.Children.Add(frameworkElement);
			if ((object)leaving != null && point.HasValue)
			{
				Point valueOrDefault = point.GetValueOrDefault();
				leaving.Width = width;
				Canvas.SetLeft(leaving, valueOrDefault.X);
				Canvas.SetTop(leaving, valueOrDefault.Y);
				footerLeaving.Children.Add(leaving);
				frameworkElement.Opacity = 0.0;
				new FacadeMotion(frameworkElement).Opacity(1f, motion);
				new FacadeMotion(leaving).Opacity(0f, motion);
				table.Later(motion.Duration, delegate
				{
					footerLeaving.Children.Remove(leaving);
				});
			}
		}

		private static void SetAnswersEnabled(StackPanel row, bool enabled)
		{
			foreach (Pressable item in row.Children.OfType<Pressable>())
			{
				if (item is GelButton gelButton)
				{
					gelButton.IsEnabledGel = enabled;
				}
				else
				{
					item.Enabled = enabled;
				}
			}
		}

		private StackPanel Answers(bool enabled)
		{
			GelButton gelButton = new GelButton(Strings.Suggestions.DoIt, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact)
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			gelButton.Click += delegate
			{
				table.DoIt(card.Id);
			};
			GelButton gelButton2 = new GelButton(Strings.Home.Adjust, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact)
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			gelButton2.Click += delegate
			{
				table.Adjust(card.Id);
			};
			Pressable pressable = new Pressable
			{
				Height = 28.0,
				Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center,
				Background = Ui.Brush(Colors.Transparent)
			};
			TextBlock nahText = Ui.Text(Strings.Suggestions.Nah, 13.0, FontWeights.Medium, DS.Black(0.45), TextAlignment.Left, 1);
			nahText.VerticalAlignment = VerticalAlignment.Center;
			pressable.Children.Add(nahText);
			pressable.HoverChanged += delegate(bool h)
			{
				isNahHovered = h;
				nahText.Foreground = Ui.Brush(DS.Black(isNahHovered ? 0.75 : 0.45));
			};
			pressable.Click += delegate
			{
				table.Nah(card.Id);
			};
			AutomationProperties.SetName(pressable, Strings.Suggestions.Nah);
			StackPanel obj = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 8.0,
				Height = 30.0,
				Children = 
				{
					(UIElement)gelButton,
					(UIElement)gelButton2,
					(UIElement)pressable
				}
			};
			SetAnswersEnabled(obj, enabled);
			return obj;
		}

		private StackPanel AdjustingNote()
		{
			TextBlock textBlock = Ui.Text(Strings.Suggestions.WhatWouldYouLikeDifferent, 13.0, FontWeights.SemiBold, DS.Hex(1908258u), TextAlignment.Left, 0, wrap: true);
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			Pressable pressable = new Pressable
			{
				Width = 22.0,
				Height = 22.0,
				CornerRadius = new CornerRadius(11.0),
				Background = Ui.Brush(DS.Hex(15856372u)),
				BorderBrush = Ui.Brush(DS.Black(0.08)),
				BorderThickness = new Thickness(1.0),
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Center
			};
			TextBlock textBlock2 = Icons.Glyph("\ue711", 9.5, DS.Hex(5922148u));
			textBlock2.FontWeight = FontWeights.Bold;
			textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			pressable.Children.Add(textBlock2);
			pressable.Click += delegate
			{
				table.CancelAdjust(card.Id);
			};
			ToolTipService.SetToolTip(pressable, Strings.Common.NeverMind);
			AutomationProperties.SetName(pressable, Strings.Common.NeverMind);
			Grid grid = new Grid
			{
				ColumnSpacing = 16.0
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.Children.Add(textBlock);
			Grid.SetColumn(pressable, 1);
			grid.Children.Add(pressable);
			TextBox box = (adjustBox = AdjustTextBox());
			GelButton send = new GelButton(Strings.Common.Send, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact)
			{
				VerticalAlignment = VerticalAlignment.Center,
				Visibility = Visibility.Collapsed,
				Opacity = 0.0,
				Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
			};
			FacadeMotion sendMotion = new FacadeMotion(send);
			send.SizeChanged += delegate
			{
				send.CenterPoint = new Vector3((float)send.ActualWidth / 2f, (float)send.ActualHeight / 2f, 0f);
			};
			send.Click += Send;
			box.KeyDown += delegate(object _, KeyRoutedEventArgs e)
			{
				if (e.Key == VirtualKey.Enter)
				{
					e.Handled = true;
					Send();
				}
			};
			bool hadDraft = false;
			box.TextChanged += delegate
			{
				bool flag = box.Text.Trim().Length > 0;
				if (flag)
				{
					table.adjustDraftCardIds.Add(card.Id);
				}
				else
				{
					table.adjustDraftCardIds.Remove(card.Id);
				}
				if (flag != hadDraft)
				{
					hadDraft = flag;
					TableMotion motion = TableMotion.SpringOf(0.25, 0.8);
					if (flag)
					{
						send.Visibility = Visibility.Visible;
						FacadeMotion facadeMotion = sendMotion;
						Vector3? scaleTo = new Vector3(0.8f, 0.8f, 1f);
						float? opacityTo = 0f;
						facadeMotion.SetNow(null, null, scaleTo, opacityTo);
					}
					sendMotion.Scale(flag ? 1f : 0.8f, motion);
					sendMotion.Opacity(flag ? 1 : 0, motion);
					if (!flag)
					{
						table.Later(0.25, delegate
						{
							if (box.Text.Trim().Length == 0)
							{
								send.Visibility = Visibility.Collapsed;
							}
						});
					}
				}
			};
			box.Unloaded += delegate
			{
				table.adjustDraftCardIds.Remove(card.Id);
			};
			Grid grid2 = new Grid();
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.Children.Add(box);
			Grid.SetColumn(send, 1);
			grid2.Children.Add(send);
			FrameworkElement frameworkElement = Ui.Shrink(talkHint = Ui.Text("", 11.5, FontWeights.Medium, DS.Hex(8027782u), TextAlignment.Left, 1), HorizontalAlignment.Left, 0.8);
			frameworkElement.Margin = new Thickness(2.0, 0.0, 0.0, 0.0);
			SyncListening();
			StackPanel result = new StackPanel
			{
				Spacing = 7.0,
				Padding = new Thickness(0.0, 3.0, 0.0, 0.0),
				Children = 
				{
					(UIElement)grid,
					(UIElement)grid2,
					(UIElement)frameworkElement
				}
			};
			box.Loaded += delegate
			{
				if ((object)adjustBox == box)
				{
					FocusBox();
				}
			};
			box.AddHandler(UIElement.PointerPressedEvent, (PointerEventHandler)delegate
			{
				if ((object)adjustBox == box)
				{
					FocusBox();
				}
			}, handledEventsToo: true);
			return result;
			void Send()
			{
				table.SendTypedAdjustment(card.Id, box.Text);
				box.Text = "";
			}
		}

		private void FocusBox()
		{
			table.BeginTypingAdjustment();
			table.Later(0.05, delegate
			{
				adjustBox?.Focus(FocusState.Programmatic);
			});
		}

		private static TextBox AdjustTextBox()
		{
			TextBox box = new TextBox
			{
				PlaceholderText = Strings.Notch.TypeItHere,
				FontSize = 13.0,
				Height = 34.0,
				MinHeight = 34.0,
				Padding = new Thickness(11.0, 7.0, 11.0, 0.0),
				AcceptsReturn = false,
				CornerRadius = new CornerRadius(10.0),
				BorderThickness = new Thickness(1.0),
				IsSpellCheckEnabled = false,
				Background = Ui.Brush(Colors.White),
				BorderBrush = Ui.Brush(DS.Black(0.12)),
				Foreground = Ui.Brush(DS.Hex(1908258u)),
				PlaceholderForeground = Ui.Brush(DS.Hex(10133158u)),
				VerticalContentAlignment = VerticalAlignment.Center,
				IsTextScaleFactorEnabled = false
			};
			SolidColorBrush value = Ui.Brush(Colors.White);
			string[] array = new string[3] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused" };
			foreach (string key in array)
			{
				box.Resources[key] = value;
			}
			box.Resources["TextControlBorderBrush"] = Ui.Brush(DS.Black(0.12));
			box.Resources["TextControlBorderBrushPointerOver"] = Ui.Brush(DS.Black(0.12));
			box.Resources["TextControlBorderBrushFocused"] = Ui.Brush(DS.Hex(8370431u));
			box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(1.5);
			box.Resources["TextControlForeground"] = Ui.Brush(DS.Hex(1908258u));
			box.Resources["TextControlForegroundPointerOver"] = Ui.Brush(DS.Hex(1908258u));
			box.Resources["TextControlForegroundFocused"] = Ui.Brush(DS.Hex(1908258u));
			box.Resources["TextControlPlaceholderForeground"] = Ui.Brush(DS.Hex(10133158u));
			box.Resources["TextControlPlaceholderForegroundPointerOver"] = Ui.Brush(DS.Hex(10133158u));
			box.Resources["TextControlPlaceholderForegroundFocused"] = Ui.Brush(DS.Hex(10133158u));
			box.Resources["TextControlButtonForeground"] = Ui.Brush(DS.Hex(10133158u));
			box.Loaded += delegate
			{
				if (FindNamed(box, "DeleteButton") is FrameworkElement frameworkElement)
				{
					frameworkElement.Width = 0.0;
					frameworkElement.Opacity = 0.0;
					frameworkElement.IsHitTestVisible = false;
				}
			};
			return box;
		}

		private static DependencyObject? FindNamed(DependencyObject root, string name)
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(root, i);
				if (child is FrameworkElement frameworkElement && frameworkElement.Name == name)
				{
					return child;
				}
				DependencyObject dependencyObject = FindNamed(child, name);
				if ((object)dependencyObject != null)
				{
					return dependencyObject;
				}
			}
			return null;
		}

		public void SyncListening()
		{
			if ((object)talkHint != null)
			{
				bool isVoiceListening = host.IsVoiceListening;
				talkHint.Text = (isVoiceListening ? Strings.Agents.ListeningLetGoTo : Strings.Suggestions.OrHoldKeysAndTellMe(host.TalkKeys));
				talkHint.Foreground = Ui.Brush(isVoiceListening ? DS.Hex(3108822u) : DS.Hex(8027782u));
			}
		}

		private double PadOut(double side)
		{
			return side * (cardWidth / 2.0 + layout.SlipWidth / 2.0 - 22.0);
		}

		public void Apply(Targets t, TableMotion motion)
		{
			Targets previous = targets;
			bool flag = !hasTargets;
			targets = t;
			hasTargets = true;
			Canvas.SetLeft(this, t.SlotCenter.X - cardWidth / 2.0);
			Canvas.SetZIndex(this, t.ZIndex);
			restingHeightValue.Set(t.RestingHeight, flag ? TableMotion.None : motion);
			subtitleValue.Set(t.SubtitleHeight, flag ? TableMotion.None : motion);
			upwardValue.Set(t.Upward, flag ? TableMotion.None : motion);
			Relayout();
			if (!isFlying)
			{
				slotMotion.Translation(t.Translation, flag ? TableMotion.None : motion);
				slotMotion.Rotation((float)t.Rotation, flag ? TableMotion.None : motion);
				slotMotion.Scale((float)t.Scale, flag ? TableMotion.None : motion);
				slotMotion.Opacity(t.Opacity, flag ? TableMotion.None : motion);
			}
			crumpleInner.IsHitTestVisible = t.TakesPointer;
			shadow.Set((t.Phase == SuggestionsTablePhase.Adjusting) ? 0.5 : (t.IsDragged ? 0.5 : (t.IsLifted ? 0.45 : 0.38)), (t.Phase == SuggestionsTablePhase.Adjusting) ? 28 : (t.IsDragged ? 30 : (t.IsLifted ? 24 : 18)), flag ? TableMotion.None : motion);
			SetFooter(t.Phase, flag ? TableMotion.None : motion);
			bool flag2 = t.SubtitleHeight > 0.0;
			if (flag2)
			{
				SuggestionsTablePhase phase = t.Phase;
				bool flag3 = (uint)(phase - 1) <= 1u;
				flag2 = flag3;
			}
			SetSubtitle(flag2, flag ? TableMotion.None : motion);
			SetStamp(t.Phase, motion);
			SetPad(t, motion);
			SetCrumple(previous, t, flag);
		}

		private void Relayout()
		{
			double current = restingHeightValue.Current;
			double num = Math.Max(0.0, subtitleValue.Current);
			double num2 = Math.Max(0.0, upwardValue.Current);
			base.Height = current;
			bounceHost.Height = current;
			if (hasTargets)
			{
				Canvas.SetTop(this, targets.SlotCenter.Y - current / 2.0);
			}
			base.CenterPoint = new Vector3((float)cardWidth / 2f, (float)current / 2f, 0f);
			bounceHost.CenterPoint = new Vector3((float)cardWidth / 2f, (float)current, 0f);
			faceHost.Height = current + num;
			Canvas.SetTop(faceHost, 0.0 - num2);
			subtitleHost.Height = num;
			crumpleOuter.CenterPoint = new Vector3((float)cardWidth / 2f, (float)(current + num) / 2f, 0f);
			PlacePad();
			PlaceOverlays();
		}

		private void SetSubtitle(bool shown, TableMotion motion)
		{
			subtitleRuleMotion.Opacity(shown ? 1 : 0, motion);
			if (shown == subtitleShown)
			{
				return;
			}
			subtitleShown = shown;
			subtitleRun?.Stop();
			if (!shown || Anim.ReduceMotion || Anim.Instant)
			{
				leadBrush.Color = DS.Hex(3356221u, shown ? 1 : 0);
				restBrush.Color = DS.Hex(8027783u, shown ? 1 : 0);
				return;
			}
			leadBrush.Color = DS.Hex(3356221u, 0.0);
			restBrush.Color = DS.Hex(8027783u, 0.0);
			subtitleRun = FrameRun.Start(0.66, delegate(double t)
			{
				double num = t * 0.66;
				double alpha = SuggestionsTableTiming.EaseOut(Math.Clamp((num - 0.1) / 0.3, 0.0, 1.0));
				double alpha2 = SuggestionsTableTiming.EaseOut(Math.Clamp((num - 0.32) / 0.34, 0.0, 1.0));
				if (subtitleShown)
				{
					leadBrush.Color = DS.Hex(3356221u, alpha);
					restBrush.Color = DS.Hex(8027783u, alpha2);
				}
			});
		}

		private void SetStamp(SuggestionsTablePhase phase, TableMotion motion)
		{
			bool flag = (uint)(phase - 3) <= 1u;
			bool flag2 = flag;
			string text;
			switch (phase)
			{
			case SuggestionsTablePhase.StampedOnIt:
			case SuggestionsTablePhase.FlyingIn:
				text = Strings.Suggestions.OnItStamp;
				break;
			case SuggestionsTablePhase.StampedNah:
			case SuggestionsTablePhase.Tossed:
			case SuggestionsTablePhase.Crumpling:
			case SuggestionsTablePhase.Binned:
				text = Strings.Suggestions.NahStamp;
				break;
			default:
				text = null;
				break;
			}
			string text2 = text;
			if (!(text2 == stampWord))
			{
				stampWord = text2;
				if (text2 == null)
				{
					FacadeMotion facadeMotion = stampMotion;
					float? opacityTo = 0f;
					facadeMotion.SetNow(null, null, null, opacityTo);
					return;
				}
				ClickyPaperTextures.StampImage stampImage = ClickyPaperTextures.Stamp(text2, flag2 ? DS.Hex(3043542u) : DS.Hex(7566195u), 22.0);
				stamp.Source = stampImage.Bitmap;
				stamp.Width = stampImage.Size.Width;
				stamp.Height = stampImage.Size.Height;
				stamp.CenterPoint = new Vector3((float)stampImage.Size.Width / 2f, (float)stampImage.Size.Height / 2f, 0f);
				TableMotion motion2 = (motion.IsNone ? TableMotion.SpringOf(0.22, 0.5) : motion);
				stampMotion.SetNow(new Vector3(-10.8f, 24f, 0f), scaleTo: new Vector3(2.2f, 2.2f, 1f), opacityTo: 0f, rotationTo: -10f);
				stampMotion.Translation(Vector3.Zero, motion2);
				stampMotion.Scale(1f, motion2);
				stampMotion.Opacity(0.9f, motion2);
			}
		}

		private void SetPad(Targets t, TableMotion motion)
		{
			if (!t.ShowsSlip && !t.SlipLeaving)
			{
				if ((object)pad != null)
				{
					padLayer.Children.Remove(pad);
					pad = null;
					padMotion = null;
				}
				return;
			}
			bool coveredEdgeIsLeading = t.SlipSide > 0.0;
			bool flag = false;
			if ((object)pad == null || padBuiltSide != t.SlipSide)
			{
				if ((object)pad != null)
				{
					padLayer.Children.Remove(pad);
				}
				pad = new PlanSlipView(card, layout.SlipWidth, coveredEdgeIsLeading, host.CursorColor)
				{
					Opacity = 0.0
				};
				pad.SizeChanged += delegate
				{
					PlacePad();
				};
				padLayer.Children.Add(pad);
				padMotion = new FacadeMotion(pad);
				padBuiltSide = t.SlipSide;
				flag = true;
				PlacePad();
			}
			pad.MinHeight = Math.Max(0.0, t.RestingHeight + t.SubtitleHeight - 24.0);
			Vector3 to = new Vector3(t.ShowsSlip ? ((float)PadOut(t.SlipSide)) : 0f, 0f, 0f);
			float num = (t.ShowsSlip ? ((float)(t.SlipSide * 4.0)) : 0f);
			if (flag && t.ShowsSlip)
			{
				FacadeMotion? facadeMotion = padMotion;
				float? rotationTo = num;
				facadeMotion.SetNow(null, rotationTo);
				padMotion.Translation(to, motion);
				padMotion.Opacity(1f, motion);
			}
			else
			{
				TableMotion motion2 = (t.ShowsSlip ? TableMotion.SpringOf(0.45, 0.66) : TableMotion.SpringOf(0.3, 0.9));
				padMotion.Translation(to, motion2);
				padMotion.Rotation(num, motion2);
				padMotion.Opacity(t.ShowsSlip ? 1 : 0, motion2);
			}
			pad.SetOut(t.ShowsSlip);
		}

		private void PlacePad()
		{
			if ((object)pad != null)
			{
				Canvas.SetLeft(pad, (cardWidth - layout.SlipWidth) / 2.0);
				Canvas.SetTop(pad, (faceHost.Height - pad.ActualHeight) / 2.0);
				pad.CenterPoint = new Vector3((float)layout.SlipWidth / 2f, (float)pad.ActualHeight / 2f, 0f);
			}
		}

		public void SetCircle(bool shown, Color color)
		{
			if ((object)circle != null)
			{
				overlays.Children.Remove(circle);
				circle = null;
			}
			if (shown)
			{
				circle = new HandCircle(cardWidth + 46.0, layout.CardHeight + 40.0, color, 3.5, 0.65, 6.0, -3.0, 0.38, 0.0, 1.8);
				overlays.Children.Add(circle);
				PlaceOverlays();
			}
		}

		public void SetSparkles(bool shown)
		{
			if (!shown)
			{
				return;
			}
			if ((object)sparkles != null)
			{
				overlays.Children.Remove(sparkles);
			}
			SparkleBurst burst = new SparkleBurst();
			sparkles = burst;
			overlays.Children.Add(burst);
			PlaceOverlays();
			burst.Play();
			table.Later(0.8, delegate
			{
				overlays.Children.Remove(burst);
				if (sparkles == burst)
				{
					sparkles = null;
				}
			});
		}

		private void PlaceOverlays()
		{
			double height = faceHost.Height;
			if (circle is HandCircle handCircle)
			{
				Canvas.SetLeft(handCircle, (cardWidth - handCircle.Width) / 2.0);
				Canvas.SetTop(handCircle, (height - handCircle.Height) / 2.0);
			}
			if (sparkles is FrameworkElement element)
			{
				Canvas.SetLeft(element, cardWidth - 40.5);
				Canvas.SetTop(element, 40.5);
			}
		}

		public void PlayBounce()
		{
			double total;
			if (!Anim.Instant && !Anim.ReduceMotion)
			{
				Compositor compositor = Ui.Compositor;
				Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
				Vector3KeyFrameAnimation vector3KeyFrameAnimation2 = compositor.CreateVector3KeyFrameAnimation();
				CubicBezierEasingFunction easingFunction = Easing.EaseOut(compositor);
				total = 0.53;
				vector3KeyFrameAnimation.InsertKeyFrame(At(0.09), new Vector3(1.05f, 0.93f, 1f), easingFunction);
				vector3KeyFrameAnimation.InsertKeyFrame(At(0.23), new Vector3(0.97f, 1.05f, 1f), easingFunction);
				vector3KeyFrameAnimation.InsertKeyFrame(At(0.36), new Vector3(1.008f, 0.992f, 1f), easingFunction);
				vector3KeyFrameAnimation.InsertKeyFrame(1f, Vector3.One, easingFunction);
				vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(total);
				vector3KeyFrameAnimation.Target = "Scale";
				vector3KeyFrameAnimation2.InsertKeyFrame(At(0.09), Vector3.Zero, compositor.CreateLinearEasingFunction());
				vector3KeyFrameAnimation2.InsertKeyFrame(At(0.23), new Vector3(0f, -12f, 0f), easingFunction);
				vector3KeyFrameAnimation2.InsertKeyFrame(At(0.38), new Vector3(0f, 1.2f, 0f), easingFunction);
				vector3KeyFrameAnimation2.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
				vector3KeyFrameAnimation2.Duration = TimeSpan.FromSeconds(total);
				vector3KeyFrameAnimation2.Target = "Translation";
				bounceHost.StartAnimation(vector3KeyFrameAnimation);
				bounceHost.StartAnimation(vector3KeyFrameAnimation2);
			}
			float At(double seconds)
			{
				return (float)(seconds / total);
			}
		}

		private void SetCrumple(Targets previous, Targets t, bool first)
		{
			crumple.SetActive(t.HeadingForTrash && !Anim.ReduceMotion, crumpleInner, cardWidth, faceHost.Height);
			if (t.Phase == SuggestionsTablePhase.Crumpling && (first || previous.Phase != SuggestionsTablePhase.Crumpling) && crumpleRun == null)
			{
				double width = cardWidth;
				double height = t.RestingHeight;
				crumpleRun = FrameRun.Start(0.62, delegate(double progress)
				{
					double num = SuggestionsTableTiming.Crumple(progress);
					crumple.Apply(num, width, height);
					(double SquashX, double SquashY, double Degrees, double Shrink) tuple2 = SuggestionsTablePaperBall.Transform(num, seed);
					double item4 = tuple2.SquashX;
					double item5 = tuple2.SquashY;
					double item6 = tuple2.Degrees;
					FacadeMotion facadeMotion2 = crumpleMotion;
					Vector3? scaleTo2 = new Vector3((float)item4, (float)item5, 1f);
					float? rotationTo2 = (float)item6;
					facadeMotion2.SetNow(null, rotationTo2, scaleTo2);
				});
			}
			if (t.Phase == SuggestionsTablePhase.Binned && !isFlying)
			{
				if (crumpleRun == null)
				{
					crumple.Apply(1.0, cardWidth, t.RestingHeight);
					(double SquashX, double SquashY, double Degrees, double Shrink) tuple = SuggestionsTablePaperBall.Transform(1.0, seed);
					double item = tuple.SquashX;
					double item2 = tuple.SquashY;
					double item3 = tuple.Degrees;
					FacadeMotion facadeMotion = crumpleMotion;
					Vector3? scaleTo = new Vector3((float)item, (float)item2, 1f);
					float? rotationTo = (float)item3;
					facadeMotion.SetNow(null, rotationTo, scaleTo);
				}
				isFlying = true;
				Vector3 baseTranslation = t.Translation;
				float baseRotation = (float)t.Rotation;
				float baseScale = (float)t.Scale;
				double across = t.TrashAcross;
				double down = t.TrashDown;
				double centerY = t.CenterY;
				slotMotion.SetNow(baseTranslation, baseRotation, new Vector3(baseScale, baseScale, 1f), 1f);
				flightRun = FrameRun.Start(0.62, delegate(double progress)
				{
					SuggestionsTableBallFlight suggestionsTableBallFlight = SuggestionsTableBallFlight.At(progress, across, down, centerY);
					float num = baseScale * (float)suggestionsTableBallFlight.Scale;
					slotMotion.SetNow(baseTranslation + new Vector3((float)suggestionsTableBallFlight.X, (float)suggestionsTableBallFlight.Y, 0f), baseRotation + (float)suggestionsTableBallFlight.Spin, new Vector3(num, num, 1f));
				});
			}
		}

		private void Hover(bool hovering)
		{
			table.HoverChanged(card.Id, hovering, targets.HoldRect, CurrentPush);
		}

		private void OnPressed(object sender, PointerRoutedEventArgs e)
		{
			PointerPoint currentPoint = e.GetCurrentPoint(null);
			if (currentPoint.Properties.IsLeftButtonPressed && targets.TakesPointer)
			{
				pressedAt = currentPoint.Position;
				pointerId = e.Pointer.PointerId;
				dragging = false;
				samples.Clear();
				samples.Add((SpringCurve.Now, currentPoint.Position));
				crumpleInner.CapturePointer(e.Pointer);
				e.Handled = true;
			}
		}

		private void OnMoved(object sender, PointerRoutedEventArgs e)
		{
			Point? point = pressedAt;
			if (!point.HasValue)
			{
				return;
			}
			Point valueOrDefault = point.GetValueOrDefault();
			if (e.Pointer.PointerId == pointerId)
			{
				Point position = e.GetCurrentPoint(null).Position;
				samples.Add((SpringCurve.Now, position));
				while (samples.Count > 2 && SpringCurve.Now - samples[0].Time > 0.1)
				{
					samples.RemoveAt(0);
				}
				double num = position.X - valueOrDefault.X;
				double num2 = position.Y - valueOrDefault.Y;
				if (dragging || !(Math.Sqrt(num * num + num2 * num2) < 5.0))
				{
					dragging = true;
					table.DragChanged(card.Id, new Vector2((float)num, (float)num2));
				}
			}
		}

		private void OnReleased(object sender, PointerRoutedEventArgs e)
		{
			if (e.Pointer.PointerId == pointerId)
			{
				EndPress(e.GetCurrentPoint(null).Position);
				crumpleInner.ReleasePointerCapture(e.Pointer);
				e.Handled = true;
			}
		}

		private void EndPress(Point? releasedAt)
		{
			Point? point = pressedAt;
			if (!point.HasValue)
			{
				return;
			}
			Point valueOrDefault = point.GetValueOrDefault();
			pressedAt = null;
			if (!dragging)
			{
				if (releasedAt.HasValue)
				{
					table.Bounce(card.Id);
				}
				return;
			}
			dragging = false;
			Point point2 = releasedAt ?? samples.LastOrDefault().At;
			Vector2 translation = new Vector2((float)(point2.X - valueOrDefault.X), (float)(point2.Y - valueOrDefault.Y));
			Vector2 vector = Vector2.Zero;
			if (samples.Count >= 2)
			{
				(double Time, Point At) tuple = samples[0];
				double item = tuple.Time;
				Point item2 = tuple.At;
				List<(double Time, Point At)> list = samples;
				(double Time, Point At) tuple2 = list[list.Count - 1];
				double item3 = tuple2.Time;
				Point item4 = tuple2.At;
				double num = Math.Max(0.008, item3 - item);
				vector = new Vector2((float)((item4.X - item2.X) / num), (float)((item4.Y - item2.Y) / num));
			}
			(double, double) tuple3 = SuggestionsTableRules.PredictedEnd((X: translation.X, Y: translation.Y), (X: vector.X, Y: vector.Y));
			table.DragEnded(card.Id, translation, new Vector2((float)tuple3.Item1, (float)tuple3.Item2), point2.Y);
		}

		public void ShowCrumpleAt(double crush)
		{
			crumple.SetActive(active: true, crumpleInner, cardWidth, faceHost.Height);
			crumple.Apply(crush, cardWidth, targets.RestingHeight);
			(double SquashX, double SquashY, double Degrees, double Shrink) tuple = SuggestionsTablePaperBall.Transform(crush, seed);
			double item = tuple.SquashX;
			double item2 = tuple.SquashY;
			double item3 = tuple.Degrees;
			FacadeMotion facadeMotion = crumpleMotion;
			Vector3? scaleTo = new Vector3((float)item, (float)item2, 1f);
			float? rotationTo = (float)item3;
			facadeMotion.SetNow(null, rotationTo, scaleTo);
		}

		public void ShowFlightAt(double t)
		{
			ShowCrumpleAt(1.0);
			isFlying = true;
			SuggestionsTableBallFlight suggestionsTableBallFlight = SuggestionsTableBallFlight.At(t, targets.TrashAcross, targets.TrashDown, targets.CenterY);
			float num = (float)(targets.Scale * suggestionsTableBallFlight.Scale);
			slotMotion.SetNow(targets.Translation + new Vector3((float)suggestionsTableBallFlight.X, (float)suggestionsTableBallFlight.Y, 0f), (float)(targets.Rotation + suggestionsTableBallFlight.Spin), new Vector3(num, num, 1f), 1f);
			Canvas.SetZIndex(this, 50);
		}

		public void Teardown()
		{
			restingHeightValue.Stop();
			subtitleValue.Stop();
			upwardValue.Stop();
			crumpleRun?.Stop();
			flightRun?.Stop();
			subtitleRun?.Stop();
		}
	}

	private static class WorkBrowserIcon
	{
		private static string? iconFor;

		private static ImageSource? loaded;

		private static DateTime lookedUpAt = DateTime.MinValue;

		private static readonly List<WeakReference<Image>> waiting = new List<WeakReference<Image>>();

		public static void Refresh()
		{
			if ((DateTime.UtcNow - lookedUpAt).TotalSeconds < 60.0 && iconFor != null)
			{
				return;
			}
			lookedUpAt = DateTime.UtcNow;
			try
			{
				(string, string)? tuple = ChromiumBrowsers.Preferred();
				if (tuple.HasValue)
				{
					(string, string) valueOrDefault = tuple.GetValueOrDefault();
					if (!(valueOrDefault.Item2 == iconFor))
					{
						iconFor = valueOrDefault.Item2;
						loaded = null;
						LoadAsync(valueOrDefault.Item2);
					}
				}
				else
				{
					iconFor = null;
					loaded = null;
				}
			}
			catch (Exception ex)
			{
				Log.Warn("SuggestionsTable", "browser icon: " + ex.Message);
			}
		}

		public static FrameworkElement? Image()
		{
			if (iconFor == null)
			{
				Refresh();
			}
			if (iconFor == null)
			{
				return null;
			}
			Image image = new Image
			{
				Width = 15.0,
				Height = 15.0,
				Stretch = Stretch.Uniform,
				VerticalAlignment = VerticalAlignment.Center
			};
			if ((object)loaded != null)
			{
				image.Source = loaded;
			}
			else
			{
				waiting.Add(new WeakReference<Image>(image));
			}
			return image;
		}

		private static async Task LoadAsync(string executable)
		{
			_ = 2;
			try
			{
				using StorageItemThumbnail thumb = await (await StorageFile.GetFileFromPathAsync(executable)).GetThumbnailAsync(ThumbnailMode.SingleItem, 32u, ThumbnailOptions.UseCurrentScale);
				BitmapImage bitmap = new BitmapImage();
				await bitmap.SetSourceAsync(thumb);
				if (executable != iconFor)
				{
					return;
				}
				loaded = bitmap;
				foreach (WeakReference<Image> item in waiting)
				{
					if (item.TryGetTarget(out var target))
					{
						target.Source = bitmap;
					}
				}
				waiting.Clear();
			}
			catch (Exception ex)
			{
				Log.Warn("SuggestionsTable", "browser icon: " + ex.Message);
			}
		}
	}

	internal sealed class Entry(ProactiveSuggestionCard card, int slot, SuggestionsTablePhase phase)
	{
		public ProactiveSuggestionCard Card { get; } = card;

		public int Slot { get; set; } = slot;

		public SuggestionsTablePhase Phase { get; set; } = phase;

		public Guid Id => Card.Id;
	}

	private sealed record PreparedIntro(HashSet<Guid> CardIds, IReadOnlyList<SuggestionsTableTourBeat> Beats);

	internal sealed class PlanSlipView : Grid
	{
		private const double RuleSpacing = 21.0;

		private static readonly Color Gold = DS.Hex(11566352u);

		private readonly bool coveredEdgeIsLeading;

		private readonly Color circleColor;

		private readonly TextBlock result;

		private readonly Canvas circleLayer = new Canvas
		{
			IsHitTestVisible = false
		};

		private HandCircle? circle;

		private bool isOut;

		public PlanSlipView(ProactiveSuggestionCard card, double width, bool coveredEdgeIsLeading, Color circleColor)
		{
			this.coveredEdgeIsLeading = coveredEdgeIsLeading;
			this.circleColor = circleColor;
			base.Width = width;
			base.IsHitTestVisible = false;
			this.StaysLeftToRight();
			base.Children.Add(new ShadowLayer(12.0, DS.Black(0.35), 12.0, 10.0));
			Grid grid = new Grid
			{
				Background = Ui.Brush(DS.Hex(16775388u)),
				CornerRadius = new CornerRadius(12.0)
			};
			Canvas canvas = new Canvas
			{
				IsHitTestVisible = false
			};
			for (double num = 21.0; num < 1000.0; num += 22.0)
			{
				Rectangle rectangle = new Rectangle
				{
					Width = 640.0,
					Height = 1.0,
					Fill = Ui.Brush(DS.Hex(15786672u))
				};
				Canvas.SetTop(rectangle, num);
				canvas.Children.Add(rectangle);
			}
			grid.Children.Add(canvas);
			StackPanel stackPanel = new StackPanel
			{
				Padding = new Thickness(coveredEdgeIsLeading ? 36.0 : 18.0, 16.0, coveredEdgeIsLeading ? 18.0 : 36.0, 16.0)
			};
			TextBlock textBlock = Icons.Glyph("\uf4a5", 10.0, Gold);
			textBlock.FontWeight = FontWeights.Bold;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 5.0,
				Children = 
				{
					(UIElement)textBlock,
					(UIElement)Label(Strings.Suggestions.ThePlan)
				}
			});
			IReadOnlyList<string> readOnlyList = SuggestionsTableRules.PlanSteps(card);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				TextBlock textBlock2 = Ui.Text($"{i + 1}", 10.0, FontWeights.ExtraBold, DS.Hex(9069584u), TextAlignment.Center, 1);
				textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
				textBlock2.VerticalAlignment = VerticalAlignment.Center;
				Grid item = new Grid
				{
					Width = 17.0,
					Height = 17.0,
					VerticalAlignment = VerticalAlignment.Top,
					Children = 
					{
						(UIElement)new Ellipse
						{
							Fill = Ui.Brush(DS.Hex(16773314u))
						},
						(UIElement)textBlock2
					}
				};
				TextBlock textBlock3 = Ui.Text(readOnlyList[i], 12.5, FontWeights.Medium, DS.Hex(4865820u), TextAlignment.Left, 0, wrap: true);
				Grid grid2 = new Grid
				{
					ColumnSpacing = 8.0,
					Margin = new Thickness(0.0, 7.0, 0.0, 0.0)
				};
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = GridLength.Auto
				});
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				grid2.Children.Add(item);
				Grid.SetColumn(textBlock3, 1);
				grid2.Children.Add(textBlock3);
				stackPanel.Children.Add(grid2);
			}
			result = Ui.Text(SuggestionsTableRules.PlanResult(card), 13.0, FontWeights.Bold, DS.Hex(3813656u), TextAlignment.Left, 0, wrap: true);
			result.HorizontalAlignment = HorizontalAlignment.Left;
			result.Margin = new Thickness(coveredEdgeIsLeading ? 16 : 0, 11.0, 0.0, 11.0);
			stackPanel.Children.Add(new StackPanel
			{
				Spacing = 2.0,
				Margin = new Thickness(0.0, 13.0, 0.0, 0.0),
				Children = 
				{
					(UIElement)Label(Strings.Suggestions.YoullGet),
					(UIElement)result,
					(UIElement)Ui.Text(SuggestionsTableRules.PlanResultWhere(card), 11.0, FontWeights.Normal, DS.Hex(8022594u), TextAlignment.Left, 0, wrap: true)
				}
			});
			ProactiveRoutine routine = card.Routine;
			if ((object)routine != null)
			{
				TextBlock textBlock4 = Icons.Glyph("\ue8ee", 9.0, Gold);
				textBlock4.FontWeight = FontWeights.ExtraBold;
				textBlock4.VerticalAlignment = VerticalAlignment.Center;
				stackPanel.Children.Add(new StackPanel
				{
					Spacing = 2.0,
					Margin = new Thickness(0.0, 11.0, 0.0, 0.0),
					Children = 
					{
						(UIElement)new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Spacing = 4.0,
							Children = 
							{
								(UIElement)textBlock4,
								(UIElement)Label(Strings.Suggestions.Then)
							}
						},
						(UIElement)Ui.Text(SuggestionsTableRules.PlanRoutineLine(routine), 12.5, FontWeights.SemiBold, DS.Hex(3813656u), TextAlignment.Left, 0, wrap: true),
						(UIElement)Ui.Text(Strings.Suggestions.StartsNowStopItAnyTime, 11.0, FontWeights.Normal, DS.Hex(8022594u), TextAlignment.Left, 0, wrap: true)
					}
				});
			}
			grid.Children.Add(stackPanel);
			base.Children.Add(grid);
			base.Children.Add(circleLayer);
			AutomationProperties.SetName(this, SuggestionsTableRules.PlanAccessibilityLabel(card));
			base.SizeChanged += delegate
			{
				PlaceCircle();
			};
		}

		private static TextBlock Label(string text)
		{
			TextBlock textBlock = Ui.Text(text, 9.5, FontWeights.ExtraBold, Gold, TextAlignment.Left, 1);
			textBlock.CharacterSpacing = (int)Math.Round(105.26315789473684);
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			return textBlock;
		}

		public void SetOut(bool shown)
		{
			if (shown != isOut)
			{
				isOut = shown;
				if (shown)
				{
					EnsureCircle();
					circle?.Draw();
				}
				else
				{
					circle?.FadeOut(0.15);
				}
			}
		}

		private void EnsureCircle()
		{
			if ((object)circle == null && !(base.ActualWidth <= 0.0))
			{
				circle = new HandCircle(10.0, 10.0, circleColor, 2.6, 0.45, 4.0, -2.0, 0.42, 0.4, null);
				circleLayer.Children.Add(circle);
				PlaceCircle();
			}
		}

		private void PlaceCircle()
		{
			if (!(base.ActualWidth <= 0.0) && !(result.ActualWidth <= 0.0))
			{
				if ((object)circle == null && isOut)
				{
					EnsureCircle();
					circle?.Draw();
				}
				if ((object)circle != null)
				{
					Point point = result.TransformToVisual(this).TransformPoint(new Point(0f, 0f));
					Rect rect = new Rect(point.X, point.Y, result.ActualWidth, result.ActualHeight);
					double num = rect.Height / 2.0 + 8.0;
					double num2 = Math.Min(rect.Height / 2.0 / num, 0.9);
					double num3 = rect.Width / 2.0 / Math.Sqrt(1.0 - num2 * num2) + 4.0;
					double num4 = rect.X + rect.Width / 2.0 + (double)(coveredEdgeIsLeading ? 6 : (-6));
					double num5 = Math.Max(num4 - num3, 5.0 + (coveredEdgeIsLeading ? 22.0 : 0.0));
					double num6 = Math.Min(num4 + num3, base.ActualWidth - 5.0 - (coveredEdgeIsLeading ? 0.0 : 22.0));
					double num7 = Math.Max(num6 - num5, rect.Width * 0.8);
					circle.Resize(num7, num * 2.0);
					Canvas.SetLeft(circle, (num5 + num6) / 2.0 - num7 / 2.0);
					Canvas.SetTop(circle, rect.Y + rect.Height / 2.0 - num);
				}
			}
		}
	}

	internal sealed class HandCircle : Grid
	{
		private readonly PenStroke pen;

		private readonly double drawSeconds;

		private readonly double drawDelay;

		private readonly double? fadeAfter;

		public HandCircle(double width, double height, Color color, double lineWidth, double glowAlpha, double glowRadius, double degrees, double drawSeconds, double drawDelay, double? fadeAfter)
		{
			this.drawSeconds = drawSeconds;
			this.drawDelay = drawDelay;
			this.fadeAfter = fadeAfter;
			base.IsHitTestVisible = false;
			pen = new PenStroke(this, color, lineWidth, glowAlpha, glowRadius);
			Resize(width, height);
			base.Rotation = (float)degrees;
			if (fadeAfter.HasValue)
			{
				Draw();
			}
		}

		public void Resize(double width, double height)
		{
			base.Width = width;
			base.Height = height;
			base.CenterPoint = new Vector3((float)width / 2f, (float)height / 2f, 0f);
			pen.SetPath(delegate(CanvasPathBuilder builder)
			{
				for (int i = 0; i <= 120; i++)
				{
					double num = (double)i / 120.0;
					double num2 = -2.3 + 6.7230082786821574 * num;
					double num3 = 0.97 + 0.05 * num;
					Vector2 vector = new Vector2((float)(width / 2.0 + width / 2.0 * num3 * Math.Cos(num2)), (float)(height / 2.0 + height / 2.0 * num3 * Math.Sin(num2)));
					if (i == 0)
					{
						builder.BeginFigure(vector);
					}
					else
					{
						builder.AddLine(vector);
					}
				}
				builder.EndFigure(CanvasFigureLoop.Open);
			}, (float)width, (float)height);
		}

		public void Draw()
		{
			base.Opacity = 1.0;
			Anim.Stop(this, "Opacity");
			pen.Trace(Anim.ReduceMotion ? 0.0 : drawSeconds, Anim.ReduceMotion ? 0.0 : drawDelay);
			double? num = fadeAfter;
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				Anim.Opacity(this, 0f, 0.4, Easing.EaseIn(Ui.Compositor), valueOrDefault);
			}
		}

		public void FadeOut(double seconds)
		{
			Anim.Opacity(this, 0f, seconds);
		}
	}

	internal sealed class PenStroke
	{
		private readonly Compositor c;

		private readonly ContainerVisual root;

		private readonly ShapeVisual maskShapes;

		private readonly ShapeVisual shapes;

		private readonly SpriteVisual glowSprite;

		private readonly CompositionVisualSurface maskSurface;

		private readonly CompositionPathGeometry geometry;

		private readonly CompositionPathGeometry maskGeometry;

		public PenStroke(UIElement host, Color color, double lineWidth, double glowAlpha, double glowRadius)
		{
			c = Ui.Compositor;
			root = c.CreateContainerVisual();
			maskShapes = c.CreateShapeVisual();
			maskGeometry = c.CreatePathGeometry();
			maskShapes.Shapes.Add(Sprite(maskGeometry, Colors.Black, lineWidth));
			maskSurface = c.CreateVisualSurface();
			maskSurface.SourceVisual = maskShapes;
			CompositionSurfaceBrush compositionSurfaceBrush = c.CreateSurfaceBrush(maskSurface);
			compositionSurfaceBrush.Stretch = CompositionStretch.None;
			DropShadow dropShadow = c.CreateDropShadow();
			dropShadow.Color = color;
			dropShadow.Opacity = (float)glowAlpha;
			dropShadow.BlurRadius = (float)(glowRadius * 2.0);
			dropShadow.Offset = Vector3.Zero;
			dropShadow.Mask = compositionSurfaceBrush;
			glowSprite = c.CreateSpriteVisual();
			glowSprite.Shadow = dropShadow;
			root.Children.InsertAtTop(glowSprite);
			shapes = c.CreateShapeVisual();
			geometry = c.CreatePathGeometry();
			shapes.Shapes.Add(Sprite(geometry, color, lineWidth));
			root.Children.InsertAtTop(shapes);
			ElementCompositionPreview.SetElementChildVisual(host, root);
			geometry.TrimEnd = (maskGeometry.TrimEnd = 0f);
		}

		private CompositionSpriteShape Sprite(CompositionGeometry g, Color color, double lineWidth)
		{
			CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(g);
			compositionSpriteShape.StrokeBrush = c.CreateColorBrush(color);
			compositionSpriteShape.StrokeThickness = (float)lineWidth;
			CompositionStrokeCap strokeStartCap = (compositionSpriteShape.StrokeEndCap = CompositionStrokeCap.Round);
			compositionSpriteShape.StrokeStartCap = strokeStartCap;
			compositionSpriteShape.StrokeLineJoin = CompositionStrokeLineJoin.Round;
			return compositionSpriteShape;
		}

		public void SetPath(Action<CanvasPathBuilder> build, float width, float height)
		{
			CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
			build(canvasPathBuilder);
			CompositionPath path = new CompositionPath(CanvasGeometry.CreatePath(canvasPathBuilder));
			geometry.Path = path;
			maskGeometry.Path = path;
			Vector2 vector = new Vector2(width + 80f, height + 80f);
			Visual[] array = new Visual[3] { maskShapes, shapes, glowSprite };
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Size = vector;
			}
			ShapeVisual shapeVisual = shapes;
			Vector3 offset = (glowSprite.Offset = new Vector3(-40f, -40f, 0f));
			shapeVisual.Offset = offset;
			maskSurface.SourceSize = vector;
			foreach (CompositionSpriteShape item in maskShapes.Shapes.Concat(shapes.Shapes).OfType<CompositionSpriteShape>())
			{
				item.Offset = new Vector2(40f, 40f);
			}
		}

		public void Trace(double seconds, double delay)
		{
			float trimEnd;
			if (Anim.Instant || seconds <= 0.0)
			{
				CompositionPathGeometry compositionPathGeometry = geometry;
				trimEnd = (maskGeometry.TrimEnd = 1f);
				compositionPathGeometry.TrimEnd = trimEnd;
				return;
			}
			CompositionPathGeometry compositionPathGeometry2 = geometry;
			trimEnd = (maskGeometry.TrimEnd = 0f);
			compositionPathGeometry2.TrimEnd = trimEnd;
			CompositionPathGeometry[] array = new CompositionPathGeometry[2] { geometry, maskGeometry };
			foreach (CompositionPathGeometry obj in array)
			{
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
				scalarKeyFrameAnimation.InsertKeyFrame(0f, 0f);
				scalarKeyFrameAnimation.InsertKeyFrame(1f, 1f, Easing.EaseOut(c));
				scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
				if (delay > 0.0)
				{
					scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(delay);
					scalarKeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
				}
				obj.StartAnimation("TrimEnd", scalarKeyFrameAnimation);
			}
		}
	}

	internal sealed class CardShadow : Grid
	{
		private readonly DropShadow dropShadow;

		private readonly Compositor c;

		private double opacity = -1.0;

		private double radius = -1.0;

		public CardShadow(double cornerRadius)
		{
			CardShadow cardShadow = this;
			base.IsHitTestVisible = false;
			this.StaysLeftToRight();
			c = Ui.Compositor;
			CompositionRoundedRectangleGeometry geometry = c.CreateRoundedRectangleGeometry();
			geometry.CornerRadius = new Vector2((float)cornerRadius);
			CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(geometry);
			compositionSpriteShape.FillBrush = c.CreateColorBrush(Colors.Black);
			ShapeVisual shapeVisual = c.CreateShapeVisual();
			shapeVisual.Shapes.Add(compositionSpriteShape);
			CompositionVisualSurface surface = c.CreateVisualSurface();
			surface.SourceVisual = shapeVisual;
			CompositionSurfaceBrush compositionSurfaceBrush = c.CreateSurfaceBrush(surface);
			compositionSurfaceBrush.Stretch = CompositionStretch.None;
			dropShadow = c.CreateDropShadow();
			dropShadow.Color = Colors.Black;
			dropShadow.Mask = compositionSurfaceBrush;
			SpriteVisual sprite = c.CreateSpriteVisual();
			sprite.Shadow = dropShadow;
			ElementCompositionPreview.SetElementChildVisual(this, sprite);
			base.SizeChanged += delegate
			{
				Vector2 vector = new Vector2((float)cardShadow.ActualWidth, (float)cardShadow.ActualHeight);
				geometry.Size = vector;
				shapeVisual.Size = vector;
				surface.SourceSize = vector;
				sprite.Size = vector;
			};
		}

		public void Set(double shadowOpacity, double swiftRadius, TableMotion motion)
		{
			if (shadowOpacity != opacity || swiftRadius != radius)
			{
				opacity = shadowOpacity;
				radius = swiftRadius;
				float num = (float)(swiftRadius * 2.0);
				Vector3 vector = new Vector3(0f, (float)(swiftRadius * 0.6), 0f);
				if (Anim.Instant || motion.IsNone || Anim.ReduceMotion)
				{
					dropShadow.Opacity = (float)shadowOpacity;
					dropShadow.BlurRadius = num;
					dropShadow.Offset = vector;
				}
				else
				{
					dropShadow.StartAnimation("Opacity", Scalar((float)shadowOpacity, motion));
					dropShadow.StartAnimation("BlurRadius", Scalar(num, motion));
					dropShadow.StartAnimation("Offset", Vector(vector, motion));
				}
			}
		}

		private CompositionAnimation Scalar(float to, TableMotion motion)
		{
			SwiftSpring? spring = motion.Spring;
			if (spring.HasValue)
			{
				SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = spring.GetValueOrDefault().Scalar(c, to);
				if (motion.Delay > 0.0)
				{
					springScalarNaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				}
				return springScalarNaturalMotionAnimation;
			}
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(1f, to, motion.Curve.Easing(c));
			scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
			if (motion.Delay > 0.0)
			{
				scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				scalarKeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			}
			return scalarKeyFrameAnimation;
		}

		private CompositionAnimation Vector(Vector3 to, TableMotion motion)
		{
			SwiftSpring? spring = motion.Spring;
			if (spring.HasValue)
			{
				SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = spring.GetValueOrDefault().Vector3(c, to);
				if (motion.Delay > 0.0)
				{
					springVector3NaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				}
				return springVector3NaturalMotionAnimation;
			}
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = c.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(1f, to, motion.Curve.Easing(c));
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
			if (motion.Delay > 0.0)
			{
				vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				vector3KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			}
			return vector3KeyFrameAnimation;
		}
	}

	internal sealed class SparkleBurst : Canvas
	{
		private static readonly Color[] Colours = new Color[6]
		{
			DS.Hex(4957183u),
			DS.Hex(16766571u),
			DS.Hex(16748472u),
			DS.Hex(8315041u),
			DS.Hex(4957183u),
			DS.Hex(16766571u)
		};

		private readonly List<(FrameworkElement Piece, double Angle, double Distance)> pieces = new List<(FrameworkElement, double, double)>();

		public SparkleBurst()
		{
			base.Width = (base.Height = 1.0);
			base.IsHitTestVisible = false;
			for (int i = 0; i < 10; i++)
			{
				double item = (double)i / 10.0 * 2.0 * Math.PI + 0.3;
				double item2 = ((i % 2 == 0) ? 78 : 56);
				Color color = Colours[i % Colours.Length];
				FrameworkElement frameworkElement;
				if (i % 3 == 0)
				{
					TextBlock textBlock = Icons.Glyph("\uf4a5", 13.0, color);
					textBlock.FontWeight = FontWeights.Bold;
					frameworkElement = new Grid
					{
						Width = 16.0,
						Height = 16.0,
						Children = { (UIElement)textBlock }
					};
					textBlock.HorizontalAlignment = HorizontalAlignment.Center;
					textBlock.VerticalAlignment = VerticalAlignment.Center;
				}
				else
				{
					frameworkElement = new Ellipse
					{
						Width = 7.0,
						Height = 7.0,
						Fill = Ui.Brush(color)
					};
				}
				Canvas.SetLeft(frameworkElement, (0.0 - frameworkElement.Width) / 2.0);
				Canvas.SetTop(frameworkElement, (0.0 - frameworkElement.Height) / 2.0);
				frameworkElement.CenterPoint = new Vector3((float)frameworkElement.Width / 2f, (float)frameworkElement.Height / 2f, 0f);
				frameworkElement.Scale = new Vector3(1.2f, 1.2f, 1f);
				base.Children.Add(frameworkElement);
				pieces.Add((frameworkElement, item, item2));
			}
		}

		public void Play()
		{
			if (Anim.ReduceMotion)
			{
				return;
			}
			foreach (var piece in pieces)
			{
				FrameworkElement item = piece.Piece;
				double item2 = piece.Angle;
				double item3 = piece.Distance;
				FacadeMotion facadeMotion = new FacadeMotion(item);
				TableMotion motion = TableMotion.EaseOut(0.7);
				facadeMotion.Translation(new Vector3((float)(Math.Cos(item2) * item3), (float)(Math.Sin(item2) * item3), 0f), motion);
				facadeMotion.Scale(0.4f, motion);
				facadeMotion.Opacity(0f, motion);
			}
		}
	}

	internal sealed class HandDrawnBox : Grid
	{
		private readonly PenStroke pen;

		public HandDrawnBox(Rect box, Color color, ulong seed)
		{
			base.IsHitTestVisible = false;
			base.Width = box.Width;
			base.Height = box.Height;
			Canvas.SetLeft(this, box.X);
			Canvas.SetTop(this, box.Y);
			pen = new PenStroke(this, color, 3.5, 0.65, 12.0);
			SketchRandom generator = new SketchRandom(seed);
			Vector2[] corners = new Vector2[4]
			{
				Jitter(0.0, 0.0),
				Jitter(box.Width, 0.0),
				Jitter(box.Width, box.Height),
				Jitter(0.0, box.Height)
			};
			pen.SetPath(delegate(CanvasPathBuilder builder)
			{
				builder.BeginFigure(corners[0]);
				for (int i = 0; i < corners.Length; i++)
				{
					Edge(builder, corners[i], corners[(i + 1) % corners.Length], generator);
				}
				builder.EndFigure(CanvasFigureLoop.Open);
			}, (float)box.Width, (float)box.Height);
			Vector2 Jitter(double x, double y)
			{
				return new Vector2((float)(x + generator.Symmetric(2.0)), (float)(y + generator.Symmetric(2.0)));
			}
		}

		private static void Edge(CanvasPathBuilder builder, Vector2 from, Vector2 to, SketchRandom generator)
		{
			Vector2 vector = to - from;
			float num = vector.Length();
			if (num < 0.001f)
			{
				builder.AddLine(to);
				return;
			}
			Vector2 vector2 = new Vector2((0f - vector.Y) / num, vector.X / num);
			double num2 = Math.Min(Math.Max((double)num * 0.03, 2.0), 7.0);
			double num3 = ((!(generator.Unit() < 0.5)) ? 1 : (-1));
			double num4 = num2 * (0.6 + 0.4 * generator.Unit());
			float num5 = (float)(num3 * num4);
			float num6 = (float)(num3 * num4 * (0.85 + 0.3 * generator.Unit()));
			builder.AddCubicBezier(from + vector * 0.33f + vector2 * num5, from + vector * 0.66f + vector2 * num6, to);
		}

		public void Trace()
		{
			pen.Trace(Anim.ReduceMotion ? 0.0 : 0.48, 0.0);
		}
	}

	private sealed class SketchRandom
	{
		private ulong state = ((seed == 0L) ? 11400714819323198485uL : seed);

		public SketchRandom(ulong seed)
		{
		}

		private ulong Next()
		{
			state += 11400714819323198485uL;
			ulong num = state;
			long num2 = (long)(num ^ (num >> 30)) * -4658895280553007687L;
			long num3 = (num2 ^ (num2 >>> 27)) * -7723592293110705685L;
			return (ulong)(num3 ^ (num3 >>> 31));
		}

		public double Unit()
		{
			return (double)(Next() >> 11) * 1.1102230246251565E-16;
		}

		public double Symmetric(double magnitude)
		{
			return (Unit() * 2.0 - 1.0) * magnitude;
		}
	}

	internal sealed class CrumpleLayer
	{
		private readonly ulong seed;

		private readonly Compositor c;

		private readonly CompositionPathGeometry clipGeometry;

		private readonly CompositionPathGeometry casterGeometry;

		private readonly CompositionPathGeometry paperGeometry;

		private readonly CompositionPathGeometry shadeGeometry;

		private readonly CompositionPathGeometry creaseGeometry;

		private readonly CompositionPathGeometry outlineGeometry;

		private readonly ShapeVisual paperVisual;

		private readonly ShapeVisual shadeVisual;

		private readonly ShapeVisual creaseVisual;

		private readonly ShapeVisual outlineVisual;

		private readonly ShapeVisual casterVisual;

		private readonly CompositionSpriteShape creaseShape;

		private readonly CompositionSpriteShape outlineShape;

		private readonly CompositionRadialGradientBrush shadeBrush;

		private readonly DropShadow ballShadow;

		private readonly ContainerVisual overlayRoot;

		private readonly SpriteVisual casterLayer;

		private readonly CompositionVisualSurface casterSurface;

		private const float Margin = 60f;

		private UIElement? clippedElement;

		private bool isActive;

		private double progress;

		public Grid ShadowCaster { get; } = new Grid
		{
			IsHitTestVisible = false
		};

		public Grid Overlay { get; } = new Grid
		{
			IsHitTestVisible = false
		};

		public CrumpleLayer(ulong seed)
		{
			this.seed = seed;
			c = Ui.Compositor;
			clipGeometry = c.CreatePathGeometry();
			casterGeometry = c.CreatePathGeometry();
			paperGeometry = c.CreatePathGeometry();
			shadeGeometry = c.CreatePathGeometry();
			creaseGeometry = c.CreatePathGeometry();
			outlineGeometry = c.CreatePathGeometry();
			casterVisual = c.CreateShapeVisual();
			CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(casterGeometry);
			compositionSpriteShape.FillBrush = c.CreateColorBrush(Colors.Black);
			casterVisual.Shapes.Add(compositionSpriteShape);
			casterSurface = c.CreateVisualSurface();
			casterSurface.SourceVisual = casterVisual;
			CompositionSurfaceBrush compositionSurfaceBrush = c.CreateSurfaceBrush(casterSurface);
			compositionSurfaceBrush.Stretch = CompositionStretch.None;
			ballShadow = c.CreateDropShadow();
			ballShadow.Color = Colors.Black;
			ballShadow.BlurRadius = 10f;
			ballShadow.Offset = new Vector3(0f, 4f, 0f);
			ballShadow.Opacity = 0f;
			ballShadow.Mask = compositionSurfaceBrush;
			casterLayer = c.CreateSpriteVisual();
			casterLayer.Shadow = ballShadow;
			casterLayer.Opacity = 0f;
			ElementCompositionPreview.SetElementChildVisual(ShadowCaster, casterLayer);
			overlayRoot = c.CreateContainerVisual();
			paperVisual = c.CreateShapeVisual();
			CompositionSpriteShape compositionSpriteShape2 = c.CreateSpriteShape(paperGeometry);
			compositionSpriteShape2.FillBrush = c.CreateColorBrush(DS.Hex(16119285u));
			paperVisual.Shapes.Add(compositionSpriteShape2);
			shadeVisual = c.CreateShapeVisual();
			shadeBrush = c.CreateRadialGradientBrush();
			shadeBrush.MappingMode = CompositionMappingMode.Absolute;
			shadeBrush.ColorStops.Add(c.CreateColorGradientStop(0f, Colors.White));
			shadeBrush.ColorStops.Add(c.CreateColorGradientStop(0.5f, DS.Hex(15198443u)));
			shadeBrush.ColorStops.Add(c.CreateColorGradientStop(1f, DS.Hex(12172740u)));
			CompositionSpriteShape compositionSpriteShape3 = c.CreateSpriteShape(shadeGeometry);
			compositionSpriteShape3.FillBrush = shadeBrush;
			shadeVisual.Shapes.Add(compositionSpriteShape3);
			creaseVisual = c.CreateShapeVisual();
			creaseShape = c.CreateSpriteShape(creaseGeometry);
			creaseShape.StrokeBrush = c.CreateColorBrush(Colors.Black);
			creaseShape.StrokeStartCap = (creaseShape.StrokeEndCap = CompositionStrokeCap.Round);
			creaseShape.StrokeLineJoin = CompositionStrokeLineJoin.Round;
			creaseVisual.Shapes.Add(creaseShape);
			outlineVisual = c.CreateShapeVisual();
			outlineShape = c.CreateSpriteShape(outlineGeometry);
			outlineShape.StrokeBrush = c.CreateColorBrush(Colors.Black);
			outlineVisual.Shapes.Add(outlineShape);
			Visual[] array = new Visual[4] { paperVisual, shadeVisual, creaseVisual, outlineVisual };
			foreach (Visual newChild in array)
			{
				overlayRoot.Children.InsertAtTop(newChild);
			}
			overlayRoot.Opacity = 0f;
			ElementCompositionPreview.SetElementChildVisual(Overlay, overlayRoot);
		}

		public void SetActive(bool active, UIElement clipped, double width, double height)
		{
			if (active != isActive)
			{
				isActive = active;
				clippedElement = clipped;
				Visual elementVisual = ElementCompositionPreview.GetElementVisual(clipped);
				if (!active)
				{
					elementVisual.Clip = null;
					overlayRoot.Opacity = 0f;
					casterLayer.Opacity = 0f;
				}
				else
				{
					elementVisual.Clip = c.CreateGeometricClip(clipGeometry);
					overlayRoot.Opacity = 1f;
					casterLayer.Opacity = 1f;
					Apply(progress, width, height);
				}
			}
		}

		public void Apply(double crush, double width, double height)
		{
			progress = crush;
			if (!isActive)
			{
				return;
			}
			CompositionPath path = Outline(SuggestionsTablePaperBall.OutlinePoints(width, height, crush, seed));
			clipGeometry.Path = path;
			casterGeometry.Path = path;
			paperGeometry.Path = path;
			shadeGeometry.Path = path;
			outlineGeometry.Path = path;
			Vector2 vector = new Vector2((float)width + 120f, (float)height + 120f);
			Visual[] array = new Visual[6] { paperVisual, shadeVisual, creaseVisual, outlineVisual, casterVisual, casterLayer };
			foreach (Visual obj in array)
			{
				obj.Size = vector;
				obj.Offset = new Vector3(-60f, -60f, 0f);
				if (!(obj is ShapeVisual shapeVisual))
				{
					continue;
				}
				foreach (CompositionSpriteShape item in shapeVisual.Shapes.OfType<CompositionSpriteShape>())
				{
					item.Offset = new Vector2(60f, 60f);
				}
			}
			casterSurface.SourceSize = vector;
			var (val, val2, num, val3) = SuggestionsTablePaperBall.Transform(crush, seed);
			paperVisual.Opacity = (float)SuggestionsTablePaperBall.Ramp(crush, 0.25, 0.8);
			IReadOnlyList<(double X, double Y)> source = SuggestionsTablePaperBall.OutlinePoints(width, height, crush, seed);
			double num2 = source.Min(((double X, double Y) p) => p.X);
			double num3 = source.Max(((double X, double Y) p) => p.X);
			double num4 = source.Min(((double X, double Y) p) => p.Y);
			double num5 = source.Max(((double X, double Y) p) => p.Y);
			double num6 = num3 - num2;
			double num7 = num5 - num4;
			shadeBrush.EllipseCenter = new Vector2((float)(num2 + num6 * 0.36), (float)(num4 + num7 * 0.3));
			shadeBrush.EllipseRadius = new Vector2((float)Math.Max(1.0, num6 * 0.9), (float)Math.Max(1.0, num7 * 0.9));
			shadeVisual.Opacity = (float)SuggestionsTablePaperBall.Ramp(crush, 0.4, 1.0);
			IReadOnlyList<IReadOnlyList<(double, double)>> lines = SuggestionsTablePaperBall.Creases(width, height, crush, seed);
			creaseGeometry.Path = Polylines(lines);
			creaseShape.StrokeThickness = (float)(0.9 / Math.Max(val3, 0.2));
			((CompositionColorBrush)creaseShape.StrokeBrush).Color = DS.Black(0.28 * SuggestionsTablePaperBall.Ramp(crush, 0.05, 0.45));
			outlineShape.StrokeThickness = (float)(1.0 / Math.Max(val3, 0.2));
			((CompositionColorBrush)outlineShape.StrokeBrush).Color = DS.Black(0.1 + 0.12 * crush);
			ballShadow.Opacity = (float)(0.32 * SuggestionsTablePaperBall.Ramp(crush, 0.4, 1.0));
			double num8 = num * Math.PI / 180.0;
			ballShadow.BlurRadius = (float)(10.0 / Math.Max(val3, 0.2));
			ballShadow.Offset = new Vector3((float)(4.0 * Math.Sin(num8) / Math.Max(val, 0.2)), (float)(4.0 * Math.Cos(num8) / Math.Max(val2, 0.2)), 0f);
		}

		private static CompositionPath Outline(IReadOnlyList<(double X, double Y)> points)
		{
			CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
			canvasPathBuilder.BeginFigure(Mid(P(points.Count - 1), P(0)));
			for (int i = 0; i < points.Count; i++)
			{
				canvasPathBuilder.AddQuadraticBezier(P(i), Mid(P(i), P((i + 1) % points.Count)));
			}
			canvasPathBuilder.EndFigure(CanvasFigureLoop.Closed);
			return new CompositionPath(CanvasGeometry.CreatePath(canvasPathBuilder));
			static Vector2 Mid(Vector2 a, Vector2 b)
			{
				return (a + b) / 2f;
			}
			Vector2 P(int index)
			{
				return new Vector2((float)points[index].X, (float)points[index].Y);
			}
		}

		private static CompositionPath Polylines(IReadOnlyList<IReadOnlyList<(double X, double Y)>> lines)
		{
			CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
			foreach (IReadOnlyList<(double, double)> line in lines)
			{
				if (line.Count >= 2)
				{
					canvasPathBuilder.BeginFigure((float)line[0].Item1, (float)line[0].Item2);
					for (int i = 1; i < line.Count; i++)
					{
						canvasPathBuilder.AddLine((float)line[i].Item1, (float)line[i].Item2);
					}
					canvasPathBuilder.EndFigure(CanvasFigureLoop.Open);
				}
			}
			return new CompositionPath(CanvasGeometry.CreatePath(canvasPathBuilder));
		}
	}

	internal sealed class TrashBinView : Grid
	{
		public enum Part
		{
			Back,
			Front
		}

		private const double W = 104.0;

		private const double H = 118.0;

		private const double Rim = 24.0;

		private readonly Grid drawing = new Grid
		{
			Width = 104.0,
			Height = 118.0
		};

		private readonly FacadeMotion upMotion;

		private bool isUp;

		public TrashBinView(Part part)
		{
			base.Width = 104.0;
			base.Height = 118.0;
			base.IsHitTestVisible = false;
			this.StaysLeftToRight();
			AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
			upMotion = new FacadeMotion(this);
			base.Translation = new Vector3(0f, 172f, 0f);
			base.Opacity = 0.0;
			drawing.CenterPoint = new Vector3(52f, 118f, 0f);
			base.Children.Add(drawing);
			if (part == Part.Back)
			{
				DrawBack();
			}
			else
			{
				DrawFront();
			}
		}

		private void DrawBack()
		{
			Canvas canvas = new Canvas
			{
				Width = 104.0,
				Height = 118.0
			};
			canvas.Children.Add(BlurredEllipse(89.44, 14.0, 0.4, 6.0, 7.280000000000001, 110.0));
			Ellipse ellipse = new Ellipse
			{
				Width = 100.0,
				Height = 20.0,
				Fill = new LinearGradientBrush
				{
					StartPoint = new Point(0.5, 0.0),
					EndPoint = new Point(0.5, 1.0),
					GradientStops = 
					{
						new GradientStop
						{
							Color = DS.Hex(3817287u),
							Offset = 0.0
						},
						new GradientStop
						{
							Color = DS.Hex(6186094u),
							Offset = 1.0
						}
					}
				}
			};
			Canvas.SetLeft(ellipse, 2.0);
			Canvas.SetTop(ellipse, 2.0);
			canvas.Children.Add(ellipse);
			canvas.Children.Add(new Path
			{
				Data = RimHalf(isNear: false),
				Stroke = Ui.Brush(DS.Hex(14277857u)),
				StrokeThickness = 3.0
			});
			drawing.Children.Add(canvas);
		}

		private static Grid BlurredEllipse(double width, double height, double opacity, double swiftRadius, double left, double top)
		{
			Grid obj = new Grid
			{
				Width = width,
				Height = height,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(obj, left);
			Canvas.SetTop(obj, top);
			Compositor compositor = Ui.Compositor;
			Vector2 vector = new Vector2((float)width, (float)height);
			CompositionEllipseGeometry compositionEllipseGeometry = compositor.CreateEllipseGeometry();
			compositionEllipseGeometry.Center = vector / 2f;
			compositionEllipseGeometry.Radius = vector / 2f;
			CompositionSpriteShape compositionSpriteShape = compositor.CreateSpriteShape(compositionEllipseGeometry);
			compositionSpriteShape.FillBrush = compositor.CreateColorBrush(Colors.Black);
			ShapeVisual shapeVisual = compositor.CreateShapeVisual();
			shapeVisual.Size = vector;
			shapeVisual.Shapes.Add(compositionSpriteShape);
			CompositionVisualSurface compositionVisualSurface = compositor.CreateVisualSurface();
			compositionVisualSurface.SourceVisual = shapeVisual;
			compositionVisualSurface.SourceSize = vector;
			CompositionSurfaceBrush compositionSurfaceBrush = compositor.CreateSurfaceBrush(compositionVisualSurface);
			compositionSurfaceBrush.Stretch = CompositionStretch.None;
			DropShadow dropShadow = compositor.CreateDropShadow();
			dropShadow.Color = Colors.Black;
			dropShadow.Opacity = (float)opacity;
			dropShadow.BlurRadius = (float)(swiftRadius * 2.0);
			dropShadow.Offset = Vector3.Zero;
			dropShadow.Mask = compositionSurfaceBrush;
			SpriteVisual spriteVisual = compositor.CreateSpriteVisual();
			spriteVisual.Size = vector;
			spriteVisual.Shadow = dropShadow;
			ElementCompositionPreview.SetElementChildVisual(obj, spriteVisual);
			return obj;
		}

		private void DrawFront()
		{
			Canvas canvas = new Canvas
			{
				Width = 104.0,
				Height = 118.0
			};
			PathGeometry data = Walls();
			canvas.Children.Add(new Path
			{
				Data = data,
				Fill = new LinearGradientBrush
				{
					StartPoint = new Point(0.0, 0.5),
					EndPoint = new Point(1.0, 0.5),
					GradientStops = 
					{
						new GradientStop
						{
							Color = DS.Hex(11449275u),
							Offset = 0.0
						},
						new GradientStop
						{
							Color = DS.Hex(15527665u),
							Offset = 1.0 / 3.0
						},
						new GradientStop
						{
							Color = DS.Hex(13159635u),
							Offset = 2.0 / 3.0
						},
						new GradientStop
						{
							Color = DS.Hex(10396845u),
							Offset = 1.0
						}
					}
				}
			});
			Canvas canvas2 = new Canvas
			{
				Width = 104.0,
				Height = 118.0,
				Clip = null
			};
			canvas2.Children.Add(new Path
			{
				Data = Slats(),
				Stroke = Ui.Brush(DS.Hex(8357520u, 0.55)),
				StrokeThickness = 1.0
			});
			Grid slatHost = new Grid
			{
				Width = 104.0,
				Height = 118.0,
				Children = { (UIElement)canvas2 }
			};
			slatHost.Loaded += delegate
			{
				Visual elementVisual = ElementCompositionPreview.GetElementVisual(slatHost);
				Compositor compositor = elementVisual.Compositor;
				elementVisual.Clip = compositor.CreateGeometricClip(compositor.CreatePathGeometry(new CompositionPath(WallsGeometry())));
			};
			canvas.Children.Add(slatHost);
			canvas.Children.Add(new Path
			{
				Data = Walls(),
				Stroke = Ui.Brush(DS.Black(0.22)),
				StrokeThickness = 1.0
			});
			canvas.Children.Add(new Path
			{
				Data = RimHalf(isNear: true, 1.0),
				Stroke = Ui.Brush(DS.Black(0.18)),
				StrokeThickness = 3.5,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			});
			canvas.Children.Add(new Path
			{
				Data = RimHalf(isNear: true),
				Stroke = Ui.Brush(DS.Hex(16053751u)),
				StrokeThickness = 3.5,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			});
			drawing.Children.Add(canvas);
		}

		private static PathGeometry RimHalf(bool isNear, double dy = 0.0)
		{
			double num = 102.0;
			double num2 = 22.0;
			double num3 = 1.0 + num / 2.0;
			double num4 = 1.0 + num2 / 2.0 + dy;
			PathFigure pathFigure = new PathFigure
			{
				IsClosed = false,
				IsFilled = false
			};
			PolyLineSegment polyLineSegment = new PolyLineSegment();
			for (int i = 0; i <= 40; i++)
			{
				double num5 = (isNear ? 0.0 : Math.PI) + (double)i / 40.0 * Math.PI;
				Point point = new Point(num3 + Math.Cos(num5) * num / 2.0, num4 + Math.Sin(num5) * num2 / 2.0);
				if (i == 0)
				{
					pathFigure.StartPoint = point;
				}
				else
				{
					polyLineSegment.Points.Add(point);
				}
			}
			pathFigure.Segments.Add(polyLineSegment);
			return new PathGeometry
			{
				Figures = { pathFigure }
			};
		}

		private static IEnumerable<(bool Move, Point To, Point? Control)> WallsOutline()
		{
			double inset = 12.48;
			double rimMid = 12.0;
			yield return (Move: true, To: new Point(1.0, rimMid), Control: null);
			for (int step = 0; step <= 30; step++)
			{
				double num = Math.PI - (double)step / 30.0 * Math.PI;
				yield return (Move: false, To: new Point(52.0 + Math.Cos(num) * 51.0, rimMid + Math.Sin(num) * 11.0), Control: null);
			}
			yield return (Move: false, To: new Point(104.0 - inset, 112.0), Control: null);
			yield return (Move: false, To: new Point(inset, 112.0), Control: new Point(52.0, 122.0));
		}

		private static PathGeometry Walls()
		{
			PathFigure pathFigure = new PathFigure
			{
				IsClosed = true,
				IsFilled = true
			};
			foreach (var (flag, point, point2) in WallsOutline())
			{
				if (flag)
				{
					pathFigure.StartPoint = point;
				}
				else if (point2.HasValue)
				{
					Point valueOrDefault = point2.GetValueOrDefault();
					pathFigure.Segments.Add(new QuadraticBezierSegment
					{
						Point1 = valueOrDefault,
						Point2 = point
					});
				}
				else
				{
					pathFigure.Segments.Add(new LineSegment
					{
						Point = point
					});
				}
			}
			return new PathGeometry
			{
				Figures = { pathFigure }
			};
		}

		private static CanvasGeometry WallsGeometry()
		{
			CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
			foreach (var item4 in WallsOutline())
			{
				bool item = item4.Move;
				Point item2 = item4.To;
				Point? item3 = item4.Control;
				Vector2 vector = new Vector2((float)item2.X, (float)item2.Y);
				if (item)
				{
					canvasPathBuilder.BeginFigure(vector);
				}
				else if (item3.HasValue)
				{
					Point valueOrDefault = item3.GetValueOrDefault();
					canvasPathBuilder.AddQuadraticBezier(new Vector2((float)valueOrDefault.X, (float)valueOrDefault.Y), vector);
				}
				else
				{
					canvasPathBuilder.AddLine(vector);
				}
			}
			canvasPathBuilder.EndFigure(CanvasFigureLoop.Closed);
			return CanvasGeometry.CreatePath(canvasPathBuilder);
		}

		private static GeometryGroup Slats()
		{
			double num = 12.48;
			GeometryGroup geometryGroup = new GeometryGroup();
			for (int i = 1; i < 9; i++)
			{
				double num2 = (double)i / 9.0;
				double num3 = Math.PI - num2 * Math.PI;
				Point startPoint = new Point(52.0 + Math.Cos(num3) * 51.0, 12.0 + Math.Sin(num3) * 11.0);
				double x = num + (104.0 - 2.0 * num) * ((Math.Cos(num3) + 1.0) / 2.0);
				geometryGroup.Children.Add(new LineGeometry
				{
					StartPoint = startPoint,
					EndPoint = new Point(x, 122.0)
				});
			}
			double num4 = 59.72;
			double num5 = num * (num4 / 118.0);
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(num5 + 2.0, num4),
				IsClosed = false,
				IsFilled = false
			};
			pathFigure.Segments.Add(new QuadraticBezierSegment
			{
				Point1 = new Point(52.0, num4 + 8.0),
				Point2 = new Point(104.0 - num5 - 2.0, num4)
			});
			geometryGroup.Children.Add(new PathGeometry
			{
				Figures = { pathFigure }
			});
			return geometryGroup;
		}

		public void SetUp(bool up, TableMotion motion)
		{
			isUp = up;
			upMotion.Translation(new Vector3(0f, up ? 0f : 172f, 0f), motion);
			upMotion.Opacity(up ? 1 : 0, motion);
		}

		public void Rock()
		{
			if (isUp && !Anim.Instant && !Anim.ReduceMotion)
			{
				Compositor compositor = Ui.Compositor;
				CubicBezierEasingFunction easingFunction = Easing.EaseOut(compositor);
				Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
				vector3KeyFrameAnimation.InsertKeyFrame(1f / 6f, new Vector3(1.05f, 0.93f, 1f), easingFunction);
				vector3KeyFrameAnimation.InsertKeyFrame(11f / 24f, new Vector3(0.99f, 1.01f, 1f), easingFunction);
				vector3KeyFrameAnimation.InsertKeyFrame(1f, Vector3.One, easingFunction);
				vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.48);
				vector3KeyFrameAnimation.Target = "Scale";
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
				scalarKeyFrameAnimation.InsertKeyFrame(0.16666666f, -4f, easingFunction);
				scalarKeyFrameAnimation.InsertKeyFrame(0.4333333f, 3f, easingFunction);
				scalarKeyFrameAnimation.InsertKeyFrame(0.6999999f, -0.6f, easingFunction);
				scalarKeyFrameAnimation.InsertKeyFrame(1f, 0f, easingFunction);
				scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.6);
				scalarKeyFrameAnimation.Target = "Rotation";
				drawing.StartAnimation(vector3KeyFrameAnimation);
				drawing.StartAnimation(scalarKeyFrameAnimation);
			}
		}
	}

	internal sealed class TableView : Grid
	{
		private readonly SuggestionsTable table;

		private readonly ISuggestionsTableHost host;

		private const double HardwareNotchHeight = 0.0;

		private readonly Border dim = new Border
		{
			Background = Ui.Brush(Colors.Black),
			Opacity = 0.0
		};

		private readonly FacadeMotion dimMotion;

		private readonly Canvas desk = new Canvas();

		private readonly Canvas boxes = new Canvas
		{
			IsHitTestVisible = false
		};

		private readonly Dictionary<Guid, CardView> cards = new Dictionary<Guid, CardView>();

		private readonly TableHeader header;

		private readonly TrashBinView binBack;

		private readonly TrashBinView binFront;

		private Border? finishPlate;

		private SuggestionsTableLayout layout;

		private (double X, double Y) notchPoint;

		private readonly List<UIElement> drawnBoxes = new List<UIElement>();

		public double TableWidth { get; }

		public double TableHeight { get; }

		public TableView(SuggestionsTable table, ISuggestionsTableHost host, double width, double height)
		{
			this.table = table;
			this.host = host;
			TableWidth = width;
			TableHeight = height;
			base.Width = width;
			base.Height = height;
			base.RequestedTheme = ElementTheme.Light;
			this.StaysLeftToRight();
			dimMotion = new FacadeMotion(dim);
			dim.Tapped += delegate(object _, TappedRoutedEventArgs e)
			{
				e.Handled = true;
				table.PutAway();
			};
			base.Children.Add(dim);
			base.Children.Add(desk);
			header = new TableHeader(table, SuggestionsTableRules.OpenHeaderHeight(0.0));
			base.Children.Add(header);
			base.Children.Add(boxes);
			binBack = new TrashBinView(TrashBinView.Part.Back);
			binFront = new TrashBinView(TrashBinView.Part.Front);
		}

		public void Build()
		{
			(double, double, double, double) region = SuggestionsTableRules.CardsRegion(TableWidth, TableHeight, 0.0);
			layout = new SuggestionsTableLayout(region, Math.Max(table.slotCount, 1), table.entries.Select((Entry e) => e.Card).ToList(), TableTextMeasure.Shared);
			notchPoint = SuggestionsTableRules.NotchPoint(TableWidth, 4.0, SuggestionsTableRules.OpenHeaderHeight(0.0));
			(double, double, double, double) tuple = SuggestionsTableTrashBin.Frame(TableWidth, TableHeight);
			TrashBinView[] array = new TrashBinView[2] { binBack, binFront };
			foreach (TrashBinView trashBinView in array)
			{
				Canvas.SetLeft(trashBinView, tuple.Item1);
				Canvas.SetTop(trashBinView, tuple.Item2);
				desk.Children.Add(trashBinView);
			}
			Canvas.SetZIndex(binBack, 40);
			Canvas.SetZIndex(binFront, 60);
			foreach (Entry entry in table.entries)
			{
				CardView cardView = new CardView(table, host, entry.Card, layout);
				cards[entry.Id] = cardView;
				desk.Children.Add(cardView);
			}
			header.Prepare(table.headerClosedSize, table.headerClosedGap, table.headerClosedRadius);
			ApplyAll(TableMotion.None);
			SyncDesk(TableMotion.None);
			SyncTrashBin(TableMotion.None);
		}

		public void Teardown()
		{
			foreach (CardView value in cards.Values)
			{
				value.Teardown();
			}
			header.Teardown();
		}

		public void SyncDesk(TableMotion motion)
		{
			bool flag = table.entries.Count == 0 && table.finishLine != null;
			dimMotion.Opacity((!table.isDeskDimmed) ? 0f : (flag ? 0.32f : 0.62f), motion);
		}

		public void SyncHeader(TableMotion motion)
		{
			header.Sync(motion);
		}

		public void SyncHeaderWords(TableMotion motion)
		{
			header.SyncWords();
		}

		public void SyncHandOff(TableMotion motion)
		{
			header.HandOff(motion);
		}

		public void SyncTrashBin(TableMotion motion)
		{
			binBack.SetUp(table.isTrashBinUp, motion);
			binFront.SetUp(table.isTrashBinUp, motion);
		}

		public void RockTrashBin()
		{
			binBack.Rock();
			binFront.Rock();
		}

		public void SyncFinishLine(TableMotion motion)
		{
			string finishLine = table.finishLine;
			if (finishLine != null)
			{
				TextBlock textBlock = Ui.Text(finishLine, 22.0, FontWeights.SemiBold, Colors.White, TextAlignment.Left, 1);
				textBlock.FontFamily = DS.Fonts.Display;
				finishPlate = new Border
				{
					Background = Ui.Brush(DS.Black(0.85)),
					Padding = new Thickness(24.0, 14.0, 24.0, 14.0),
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false,
					Child = textBlock,
					Opacity = 0.0
				}.Capsule();
				base.Children.Insert(base.Children.IndexOf(header), finishPlate);
				finishPlate.SizeChanged += delegate
				{
					finishPlate.CenterPoint = new Vector3((float)finishPlate.ActualWidth / 2f, (float)finishPlate.ActualHeight / 2f, 0f);
				};
				FacadeMotion facadeMotion = new FacadeMotion(finishPlate);
				Vector3? scaleTo = new Vector3(0.6f, 0.6f, 1f);
				facadeMotion.SetNow(null, null, scaleTo);
				facadeMotion.Scale(1f, motion);
				facadeMotion.Opacity(1f, motion);
				SyncDesk(TableMotion.EaseOut(0.4));
				header.SyncWords();
			}
		}

		public void SyncCircle(Guid id)
		{
			if (cards.TryGetValue(id, out CardView value))
			{
				value.SetCircle(table.circledId == id, host.CursorColor);
			}
		}

		public void SyncSparkles(Guid id)
		{
			if (cards.TryGetValue(id, out CardView value))
			{
				value.SetSparkles(table.sparklingIds.Contains(id));
			}
		}

		public void SyncListening()
		{
			foreach (CardView value in cards.Values)
			{
				value.SyncListening();
			}
		}

		public void PlayBounce(Guid id)
		{
			if (cards.TryGetValue(id, out CardView value))
			{
				value.PlayBounce();
			}
		}

		public void RemoveCard(Guid id)
		{
			if (cards.Remove(id, out CardView card))
			{
				card.Teardown();
				card.IsHitTestVisible = false;
				TableMotion motion = TableMotion.SpringOf(0.4, 0.85);
				new FacadeMotion(card).Opacity(0f, motion);
				table.Later(motion.Duration, delegate
				{
					desk.Children.Remove(card);
				});
			}
		}

		public CardView? CardFor(Guid id)
		{
			if (!cards.TryGetValue(id, out CardView value))
			{
				return null;
			}
			return value;
		}

		public Rect? CardFrame(Guid id)
		{
			if (!cards.TryGetValue(id, out CardView value))
			{
				return null;
			}
			return value.Frame;
		}

		public Rect? SlipFrame(Guid id)
		{
			if (!cards.TryGetValue(id, out CardView value))
			{
				return null;
			}
			return value.SlipFrame;
		}

		public void ApplyAll(TableMotion motion, Guid? only = null)
		{
			Dictionary<Guid, (double, double)> centers = table.entries.ToDictionary((Entry e) => e.Id, delegate(Entry e)
			{
				(double, double) tuple = layout.Center(e.Slot, SuggestionsTableRules.JitterFor(e.Slot));
				Vector2 vector = table.RestOffset(e.Id);
				return (X: tuple.Item1 + (double)vector.X + ActivePin(e), Y: tuple.Item2 + (double)vector.Y);
			});
			SuggestionsTablePlanSlipPlacement slip = PlanSlip(centers);
			foreach (Entry entry in table.entries)
			{
				if (only.HasValue)
				{
					Guid valueOrDefault = only.GetValueOrDefault();
					if (entry.Id != valueOrDefault)
					{
						continue;
					}
				}
				if (cards.TryGetValue(entry.Id, out CardView value))
				{
					ApplyCard(value, entry, motion, slip);
				}
			}
			header.SyncWords();
		}

		private void ApplyCard(CardView card, Entry entry, TableMotion motion, SuggestionsTablePlanSlipPlacement? slip)
		{
			bool reduceMotion = Anim.ReduceMotion;
			bool flag = table.liveDrag?.Id == entry.Id;
			bool flag2 = table.HoveredId == entry.Id && entry.Phase == SuggestionsTablePhase.Resting;
			Vector2 rest = table.RestOffset(entry.Id);
			Vector2 vector = (flag ? table.liveDrag.Value.Translation : Vector2.Zero);
			double value;
			double num = (flag ? 0.0 : ((((object)slip != null && slip.Pushes.TryGetValue(entry.Id, out value)) ? value : 0.0) + ActivePin(entry)));
			bool flag3 = slip?.Id == entry.Id && !flag;
			double num2 = slip?.Side ?? 1.0;
			(double, double) slotCenter = layout.Center(entry.Slot, SuggestionsTableRules.JitterFor(entry.Slot));
			(double, double) center = (slotCenter.Item1 + (double)rest.X + (double)vector.X + num, slotCenter.Item2 + (double)rest.Y + (double)vector.Y);
			bool flag4 = entry.Phase == SuggestionsTablePhase.Adjusting;
			double restingHeight = layout.CardHeight + (flag4 ? 66.0 : 0.0);
			double num3 = (((flag2 || flag4) && !flag) ? layout.SubtitleHeight(entry.Card) : 0.0);
			double num4 = center.Item2 - layout.CardHeight / 2.0;
			double num5 = 4.0 + SuggestionsTableRules.OpenHeaderHeight(0.0);
			double upward = Math.Min(num3, Math.Max(0.0, num4 - (num5 + 10.0)));
			SuggestionsTablePhase phase = entry.Phase;
			bool flag5 = (uint)(phase - 7) <= 1u;
			bool flag6 = flag5;
			bool flag7 = entry.Phase == SuggestionsTablePhase.StampedNah || flag6;
			Vector2 value2;
			(double, double) tuple = SuggestionsTableRules.PhaseOffset(entry.Phase, center, notchPoint, table.tossDirections.TryGetValue(entry.Id, out value2) ? new(double, double)?((value2.X, value2.Y)) : (((double, double)?)null), table.HoveredId == entry.Id, reduceMotion);
			bool flag8 = SuggestionsTableRules.IsHidden(entry.Phase, table.isHeaderOpen, table.isPuttingAway, reduceMotion);
			(double, double) tuple2 = SuggestionsTableTrashBin.Mouth(TableWidth, TableHeight);
			card.Apply(new CardView.Targets(slotCenter, new Vector3((float)(center.Item1 - slotCenter.Item1 + tuple.Item1), (float)(center.Item2 - slotCenter.Item2 + tuple.Item2), 0f), SuggestionsTableRules.Rotation(entry.Phase, entry.Slot, flag2, flag ? new(double, double)?((vector.X, vector.Y)) : (((double, double)?)null), flag3 ? new double?(num2) : ((double?)null), reduceMotion), SuggestionsTableRules.Scale(entry.Phase, flag2, flag, table.focusedId == entry.Id, reduceMotion) * layout.RenderScale, (!flag8) ? 1 : 0, (int)(SuggestionsTableRules.ZIndex(entry.Phase, flag, flag2, table.focusedId == entry.Id) * 10.0), restingHeight, num3, upward, !table.isSettling && !flag7, entry.Phase, flag2 || flag || flag4, flag, flag3, table.slipLeavingId == entry.Id && !flag3, flag3 ? num2 : table.slipLeavingSide, flag7, tuple2.Item1 - center.Item1, tuple2.Item2 - center.Item2, center.Item2, HoldRect(slotCenter, rest, num)), motion);
			if (flag3)
			{
				table.lastSlipSide = num2;
			}
		}

		private Rect HoldRect((double X, double Y) slotCenter, Vector2 rest, double push)
		{
			double num = slotCenter.X + (double)rest.X + push - layout.CardWidth / 2.0;
			double num2 = slotCenter.Y + (double)rest.Y - layout.CardHeight / 2.0;
			return new Rect(num - 6.0, num2 - 6.0, layout.CardWidth + 12.0, layout.CardHeight + 12.0);
		}

		private double ActivePin(Entry entry)
		{
			if (!table.pinnedPushes.TryGetValue(entry.Id, out var value))
			{
				return 0.0;
			}
			if (!(table.HoveredId == entry.Id) && entry.Phase != SuggestionsTablePhase.Adjusting)
			{
				return 0.0;
			}
			return value;
		}

		private SuggestionsTablePlanSlipPlacement? PlanSlip(Dictionary<Guid, (double X, double Y)> centers)
		{
			Guid? guid = table.entries.FirstOrDefault((Entry e) => e.Phase == SuggestionsTablePhase.Adjusting)?.Id ?? ((table.HoveredId == table.planOutId) ? table.planOutId : ((Guid?)null));
			Guid hovered = default(Guid);
			Entry entry = default(Entry);
			int num;
			if (guid.HasValue)
			{
				hovered = guid.GetValueOrDefault();
				entry = table.EntryOf(hovered);
				num = ((entry == null) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			bool flag = (byte)num != 0;
			if (!flag)
			{
				SuggestionsTablePhase phase = entry.Phase;
				bool flag2 = (uint)(phase - 1) <= 1u;
				flag = !flag2;
			}
			if (flag || SuggestionsTableRules.PlanSteps(entry.Card).Count == 0 || !centers.TryGetValue(hovered, out (double, double) value))
			{
				return null;
			}
			List<(Guid, double, double)> others = (from e in table.entries.Where(delegate(Entry e)
				{
					bool flag3 = e.Id != hovered;
					if (flag3)
					{
						SuggestionsTablePhase phase2 = e.Phase;
						bool flag4 = (uint)(phase2 - 1) <= 1u;
						flag3 = flag4;
					}
					return flag3;
				})
				select (Id: e.Id, X: centers[e.Id].X, Y: centers[e.Id].Y)).ToList();
			return SuggestionsTableRules.PlaceSlip(hovered, value, others, layout.CardWidth, layout.CardHeight, layout.SlipWidth, TableWidth);
		}

		public void DrawBox(Guid id, Color color)
		{
			Rect? rect = CardFrame(id);
			if (rect.HasValue)
			{
				Rect valueOrDefault = rect.GetValueOrDefault();
				HandDrawnBox handDrawnBox = new HandDrawnBox(new Rect(valueOrDefault.X - 12.0, valueOrDefault.Y - 12.0, valueOrDefault.Width + 24.0, valueOrDefault.Height + 24.0), color, SuggestionsTablePaperBall.SeedFor(id));
				boxes.Children.Add(handDrawnBox);
				drawnBoxes.Add(handDrawnBox);
				handDrawnBox.Trace();
			}
		}

		public void FadeOutWalkthroughBoxes()
		{
			foreach (UIElement box in drawnBoxes.ToList())
			{
				Anim.Opacity(box, 0f, 0.45);
				drawnBoxes.Remove(box);
				table.Later(0.5, delegate
				{
					boxes.Children.Remove(box);
				});
			}
		}
	}

	internal sealed class TableHeader : Grid
	{
		private readonly SuggestionsTable table;

		private readonly double openHeight;

		private readonly CompositionPropertySet knobs;

		private readonly Compositor c;

		private readonly Grid plate;

		private readonly UIElement dots;

		private readonly StackPanel words;

		private readonly RollingText titleLead;

		private readonly RollingText titleRest;

		private readonly RollingText hint;

		private readonly Pressable closeButton;

		private readonly FacadeMotion wordsMotion;

		private readonly FacadeMotion dotsMotion;

		private readonly FacadeMotion closeMotion;

		private readonly FacadeMotion handOff;

		private bool wordsShown;

		private const double MaxGap = 12.0;

		public TableHeader(SuggestionsTable table, double openHeight)
		{
			TableHeader tableHeader = this;
			this.table = table;
			this.openHeight = openHeight;
			base.HorizontalAlignment = HorizontalAlignment.Center;
			base.VerticalAlignment = VerticalAlignment.Top;
			base.Width = 560.0;
			base.Height = openHeight + 12.0;
			base.Background = Ui.Brush(Colors.Transparent);
			base.IsHitTestVisible = false;
			this.StaysLeftToRight();
			handOff = new FacadeMotion(this);
			plate = new Grid
			{
				Background = Ui.Brush(Colors.Black),
				IsHitTestVisible = false
			};
			c = ElementCompositionPreview.GetElementVisual(plate).Compositor;
			knobs = c.CreatePropertySet();
			knobs.InsertScalar("W", 60f);
			knobs.InsertScalar("H", 8f);
			knobs.InsertScalar("R", 4f);
			knobs.InsertScalar("G", 4f);
			knobs.InsertScalar("EnvW", 560f);
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = c.CreateRoundedRectangleGeometry();
			Bind(compositionRoundedRectangleGeometry, "Offset", "Vector2((p.EnvW - p.W) / 2, p.G)");
			Bind(compositionRoundedRectangleGeometry, "Size", "Vector2(p.W, p.H)");
			Bind(compositionRoundedRectangleGeometry, "CornerRadius", "Vector2(Min(p.R, Min(p.W, p.H) / 2), Min(p.R, Min(p.W, p.H) / 2))");
			ElementCompositionPreview.GetElementVisual(plate).Clip = c.CreateGeometricClip(compositionRoundedRectangleGeometry);
			base.Children.Add(plate);
			dots = new ClickyPaperBoardDots(DS.White(0.12), followsResizing: true)
			{
				Margin = new Thickness(0.0, 4.0, 0.0, 8.0),
				Opacity = 0.0
			};
			plate.Children.Add(dots);
			dotsMotion = new FacadeMotion(dots);
			titleLead = new RollingText(15.0, FontWeights.SemiBold, Colors.White, 8.0, centred: false);
			titleRest = new RollingText(15.0, FontWeights.SemiBold, Colors.White, 8.0, centred: false);
			hint = new RollingText(12.5, FontWeights.Normal, DS.White(0.65), 0.0, centred: true);
			StackPanel item = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				HorizontalAlignment = HorizontalAlignment.Center,
				Children = 
				{
					(UIElement)titleLead,
					(UIElement)titleRest
				}
			};
			words = new StackPanel
			{
				Spacing = 4.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 16.0, 0.0, 0.0),
				Opacity = 0.0,
				IsHitTestVisible = false,
				Children = 
				{
					(UIElement)item,
					(UIElement)hint
				}
			};
			words.SizeChanged += delegate
			{
				tableHeader.words.CenterPoint = new Vector3((float)tableHeader.words.ActualWidth / 2f, 0f, 0f);
			};
			base.Children.Add(words);
			wordsMotion = new FacadeMotion(words);
			closeButton = new Pressable
			{
				Width = 28.0,
				Height = 28.0,
				CornerRadius = new CornerRadius(14.0),
				Background = Ui.Brush(DS.White(0.1)),
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 4.0 + openHeight - 14.0 - 28.0, 26.0, 0.0),
				Opacity = 0.0,
				IsHitTestVisible = false
			};
			TextBlock x = Icons.Glyph("\ue711", 11.0, DS.White(0.75));
			x.FontWeight = FontWeights.Bold;
			x.HorizontalAlignment = HorizontalAlignment.Center;
			x.VerticalAlignment = VerticalAlignment.Center;
			closeButton.Children.Add(x);
			closeButton.HoverChanged += delegate(bool hovered)
			{
				tableHeader.closeButton.Background = Ui.Brush(DS.White(hovered ? 0.2 : 0.1));
				x.Foreground = Ui.Brush(DS.White(hovered ? 1.0 : 0.75));
			};
			closeButton.Click += delegate
			{
				table.PutAway();
			};
			AutomationProperties.SetName(closeButton, Strings.Suggestions.CloseTodaysIdeasStayQueued);
			base.Children.Add(closeButton);
			closeMotion = new FacadeMotion(closeButton);
		}

		private void Bind(CompositionObject target, string property, string expression)
		{
			ExpressionAnimation expressionAnimation = c.CreateExpressionAnimation(expression);
			expressionAnimation.SetReferenceParameter("p", knobs);
			target.StartAnimation(property, expressionAnimation);
		}

		public void Prepare((double Width, double Height) closed, double gap, double radius)
		{
			knobs.InsertScalar("W", (float)closed.Width);
			knobs.InsertScalar("H", (float)closed.Height);
			knobs.InsertScalar("R", (float)radius);
			knobs.InsertScalar("G", (float)Math.Min(gap, 12.0));
			FacadeMotion facadeMotion = handOff;
			float? opacityTo = 1f;
			facadeMotion.SetNow(null, null, null, opacityTo);
			SyncWords();
		}

		public void Sync(TableMotion motion)
		{
			bool isHeaderOpen = table.isHeaderOpen;
			double value = (isHeaderOpen ? 560.0 : table.headerClosedSize.Width);
			double value2 = (isHeaderOpen ? openHeight : table.headerClosedSize.Height);
			double value3 = (isHeaderOpen ? 22.0 : table.headerClosedRadius);
			double value4 = (isHeaderOpen ? 4.0 : Math.Min(table.headerClosedGap, 12.0));
			Knob("W", value, motion);
			Knob("H", value2, motion);
			Knob("R", value3, motion);
			Knob("G", value4, motion);
			SyncWords();
		}

		private void Knob(string name, double value, TableMotion motion)
		{
			if (Anim.Instant || motion.IsNone || Anim.ReduceMotion)
			{
				knobs.InsertScalar(name, (float)value);
				return;
			}
			SwiftSpring? spring = motion.Spring;
			CompositionAnimation animation;
			if (spring.HasValue)
			{
				animation = spring.GetValueOrDefault().Scalar(c, (float)value);
			}
			else
			{
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
				scalarKeyFrameAnimation.InsertKeyFrame(1f, (float)value, motion.Curve.Easing(c));
				scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
				animation = scalarKeyFrameAnimation;
			}
			knobs.StartAnimation(name, animation);
		}

		public void SyncWords()
		{
			string text = SuggestionsTableRules.HeaderTitle(table.entries.Count((Entry e) => SuggestionsTableRules.CountsAsWaiting(e.Phase)));
			int num = text.IndexOf(' ');
			TableMotion motion = (table.isHeaderOpen ? TableMotion.SpringOf(0.35, 0.7) : TableMotion.None);
			titleLead.Set((num < 0) ? text : text.Substring(0, num), motion);
			RollingText rollingText = titleRest;
			object text3;
			if (num >= 0)
			{
				string text2 = text;
				int num2 = num;
				text3 = text2.Substring(num2, text2.Length - num2);
			}
			else
			{
				text3 = "";
			}
			rollingText.Set((string)text3, motion);
			hint.Set(SuggestionsTableRules.HeaderHint(table.entries.Count == 0, table.KeptCount), table.isHeaderOpen ? TableMotion.SpringOf(0.4, 0.85) : TableMotion.None);
			bool flag = table.isHeaderOpen && !table.isPuttingAway;
			if (flag != wordsShown)
			{
				wordsShown = flag;
				TableMotion motion2 = (flag ? TableMotion.EaseOut(0.22).After(0.12) : TableMotion.EaseIn(0.12));
				wordsMotion.Opacity(flag ? 1 : 0, motion2);
				wordsMotion.Scale(flag ? 1f : 0.8f, motion2);
				dotsMotion.Opacity(flag ? 1 : 0, motion2);
				closeMotion.Opacity(flag ? 1 : 0, motion2);
				closeButton.IsHitTestVisible = flag;
				base.IsHitTestVisible = flag;
			}
		}

		public void HandOff(TableMotion motion)
		{
			handOff.Opacity((!table.isHeaderHandedOff) ? 1 : 0, motion);
		}

		public void Teardown()
		{
		}
	}

	internal sealed class RollingText : Grid
	{
		public const double TitleTravel = 8.0;

		private readonly TextBlock current;

		private readonly TextBlock leaving;

		private readonly FacadeMotion currentMotion;

		private readonly FacadeMotion leavingMotion;

		private readonly double travel;

		public RollingText(double size, FontWeight weight, Color color, double travel, bool centred)
		{
			this.travel = travel;
			base.IsHitTestVisible = false;
			current = Make(size, weight, color, centred);
			leaving = Make(size, weight, color, centred);
			leaving.Opacity = 0.0;
			base.Children.Add(current);
			if (centred)
			{
				base.Children.Add(leaving);
			}
			else
			{
				base.Children.Add(new Canvas
				{
					IsHitTestVisible = false,
					Children = { (UIElement)leaving }
				});
			}
			currentMotion = new FacadeMotion(current);
			leavingMotion = new FacadeMotion(leaving);
		}

		private static TextBlock Make(double size, FontWeight weight, Color color, bool centred)
		{
			TextBlock textBlock = Ui.Text("", size, weight, color, (!centred) ? TextAlignment.Left : TextAlignment.Center, 1);
			if (!centred)
			{
				textBlock.OpticalMarginAlignment = OpticalMarginAlignment.None;
			}
			return textBlock;
		}

		public void Set(string text, TableMotion motion)
		{
			if (!(text == current.Text))
			{
				string text2 = current.Text;
				current.Text = text;
				if (motion.IsNone || text2.Length == 0)
				{
					FacadeMotion facadeMotion = currentMotion;
					Vector3? translationTo = Vector3.Zero;
					float? opacityTo = 1f;
					facadeMotion.SetNow(translationTo, null, null, opacityTo);
					FacadeMotion facadeMotion2 = leavingMotion;
					opacityTo = 0f;
					facadeMotion2.SetNow(null, null, null, opacityTo);
				}
				else
				{
					leaving.Text = text2;
					FacadeMotion facadeMotion3 = leavingMotion;
					Vector3? translationTo2 = Vector3.Zero;
					float? opacityTo = 1f;
					facadeMotion3.SetNow(translationTo2, null, null, opacityTo);
					leavingMotion.Translation(new Vector3(0f, 0f - (float)travel, 0f), motion);
					leavingMotion.Opacity(0f, motion);
					FacadeMotion facadeMotion4 = currentMotion;
					Vector3? translationTo3 = new Vector3(0f, (float)travel, 0f);
					opacityTo = 0f;
					facadeMotion4.SetNow(translationTo3, null, null, opacityTo);
					currentMotion.Translation(Vector3.Zero, motion);
					currentMotion.Opacity(1f, motion);
				}
			}
		}
	}

	internal sealed class TableTextMeasure : ISuggestionsTableTextMeasure
	{
		public static readonly TableTextMeasure Shared = new TableTextMeasure();

		private readonly Dictionary<string, double> cache = new Dictionary<string, double>();

		private double? subtitleLineHeight;

		public double SubtitleLineHeight
		{
			get
			{
				double? num = subtitleLineHeight;
				if (num.HasValue)
				{
					return num.GetValueOrDefault();
				}
				TextBlock textBlock = new TextBlock
				{
					Text = "Ag",
					FontSize = 12.5,
					FontFamily = DS.Fonts.For(12.5),
					FontWeight = FontWeights.Medium,
					IsTextScaleFactorEnabled = false
				};
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				subtitleLineHeight = Math.Round(textBlock.DesiredSize.Height + 2.5, 1);
				return subtitleLineHeight.Value;
			}
		}

		public double TitleHeight(string text, double width)
		{
			return Measure("t", text, width, () => CardView.TitleText(text));
		}

		public double SubtitleTextHeight(string text, double width)
		{
			return Measure("s", text, width, delegate
			{
				TextBlock textBlock = CardView.SubtitleBlock(SubtitleLineHeight);
				textBlock.Inlines.Add(new Run
				{
					Text = text,
					FontWeight = FontWeights.Medium
				});
				return textBlock;
			});
		}

		private double Measure(string kind, string text, double width, Func<TextBlock> make)
		{
			string key = $"{kind}|{width:0.##}|{text}";
			if (cache.TryGetValue(key, out var value))
			{
				return value;
			}
			TextBlock textBlock = make();
			textBlock.Measure(new Size(Math.Max(1.0, width), double.PositiveInfinity));
			value = Math.Ceiling(textBlock.DesiredSize.Height) + 4.0;
			if (cache.Count > 400)
			{
				cache.Clear();
			}
			cache[key] = value;
			return value;
		}
	}

	public const int MaximumCards = 7;

	public static readonly TimeSpan PlanDelay = SuggestionsTableRules.PlanDelay;

	private const string Area = "SuggestionsTable";

	public static volatile bool ClaimsEscape;

	internal readonly List<Entry> entries = new List<Entry>();

	internal int slotCount;

	internal readonly Dictionary<Guid, Vector2> restOffsets = new Dictionary<Guid, Vector2>();

	internal (Guid Id, Vector2 Translation)? liveDrag;

	internal bool isSettling;

	internal Guid? circledId;

	internal bool isDeskDimmed;

	internal bool isHeaderOpen;

	internal (double Width, double Height) headerClosedSize = (Width: 60.0, Height: 8.0);

	internal double headerClosedGap = 4.0;

	internal double headerClosedRadius = 4.0;

	internal bool isPuttingAway;

	internal bool isHeaderHandedOff;

	private Guid? hoveredId;

	internal Guid? planOutId;

	internal Guid? slipLeavingId;

	internal double slipLeavingSide = 1.0;

	internal double lastSlipSide = 1.0;

	internal readonly Dictionary<Guid, double> pinnedPushes = new Dictionary<Guid, double>();

	internal readonly HashSet<Guid> adjustDraftCardIds = new HashSet<Guid>();

	internal Guid? focusedId;

	internal readonly HashSet<Guid> sparklingIds = new HashSet<Guid>();

	internal readonly Dictionary<Guid, Vector2> tossDirections = new Dictionary<Guid, Vector2>();

	internal bool isTrashBinUp;

	private int cardsHeadingForTrash;

	internal string? finishLine;

	private int keptCount;

	private bool isClosing;

	private bool asksForFeedbackOnClose;

	private int showGeneration;

	private ISuggestionsTableHost? host;

	private OverlayWindow? window;

	private TableView? view;

	private Displays.Monitor monitor;

	private Microsoft.UI.Dispatching.DispatcherQueue? dq;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? planOutTimer;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? hoverReleaseTimer;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? openCardReleaseTimer;

	private readonly HashSet<Guid> noPlanLogged = new HashSet<Guid>();

	private CancellationTokenSource? introCts;

	private double tableScale = 1.0;

	private string? lastHoverPaperSound;

	private DateTimeOffset lastHoverPaperSoundAt = DateTimeOffset.MinValue;

	private Guid? lastAdjustingCardId;

	private PreparedIntro? preparedIntro;

	private HashSet<Guid>? preparingIntroForCardIds;

	private Task<PreparedIntro?>? introPreparation;

	public static SuggestionsTable Shared { get; } = new SuggestionsTable();

	internal Guid? HoveredId => hoveredId;

	internal int KeptCount => keptCount;

	internal ISuggestionsTableHost? Host => host;

	public bool IsShowing => (object)view != null;

	public bool IsUp { get; private set; }

	internal bool IsTypingAdjustment { get; private set; }

	public event Action<string>? AsksForSuggestionsFeedback;

	private SuggestionsTable()
	{
	}

	public void Show(ProactiveCoordinator p, Guid? focusing = null, (double Width, double Height)? growingFrom = null)
	{
		Show(new CoordinatorTableHost(p), focusing, growingFrom);
	}

	internal void Show(ISuggestionsTableHost tableHost, Guid? focusCardId = null, (double Width, double Height)? notchSize = null)
	{
		if ((object)dq == null)
		{
			dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
		}
		DateTimeOffset now = DateTimeOffset.Now;
		List<ProactiveSuggestionCard> list = tableHost.Cards.Where((ProactiveSuggestionCard c) => !c.IsExpired(now)).Take(7).ToList();
		if (list.Count == 0)
		{
			Log.Info("SuggestionsTable", "nothing to throw on the table");
			return;
		}
		asksForFeedbackOnClose = false;
		if (IsShowing)
		{
			PutAway(animated: false);
		}
		showGeneration++;
		WorkBrowserIcon.Refresh();
		if (host != null && host != tableHost)
		{
			host.Changed -= OnQueueChanged;
		}
		host = tableHost;
		List<ProactiveSuggestionCard> list2 = list.ToList();
		Guid? cardId = null;
		if (focusCardId.HasValue)
		{
			Guid focus = focusCardId.GetValueOrDefault();
			int num = list2.FindIndex((ProactiveSuggestionCard c) => c.Id == focus);
			if (num >= 0)
			{
				ProactiveSuggestionCard item = list2[num];
				list2.RemoveAt(num);
				list2.Insert(0, item);
				cardId = focus;
			}
		}
		entries.Clear();
		entries.AddRange(list2.Select((ProactiveSuggestionCard c, int i) => new Entry(c, i, SuggestionsTablePhase.InNotch)));
		tableHost.MarkGlanced(list2.Select((ProactiveSuggestionCard c) => c.Id).ToList());
		slotCount = entries.Count;
		finishLine = null;
		restOffsets.Clear();
		liveDrag = null;
		hoveredId = null;
		planOutId = null;
		slipLeavingId = null;
		pinnedPushes.Clear();
		focusedId = cardId;
		sparklingIds.Clear();
		tossDirections.Clear();
		isTrashBinUp = false;
		cardsHeadingForTrash = 0;
		keptCount = 0;
		isDeskDimmed = false;
		isHeaderOpen = false;
		isPuttingAway = false;
		isHeaderHandedOff = false;
		isClosing = false;
		circledId = null;
		monitor = Displays.UnderCursor();
		(double, double, double) tuple = HeaderRestingShape();
		headerClosedSize = notchSize ?? NotchSizeNow() ?? (tuple.Item1, tuple.Item2);
		headerClosedGap = ((!notchSize.HasValue) ? tuple.Item3 : 4.0);
		headerClosedRadius = tableHost.NotchCornerRadius(headerClosedSize.Width, headerClosedSize.Height);
		OpenWindow(tableHost);
		IsUp = true;
		ClaimsEscape = true;
		tableHost.HoldNotchAtRest(held: true);
		asksForFeedbackOnClose = true;
		bool reduceMotion = Anim.ReduceMotion;
		TableMotion headerOpens = (reduceMotion ? TableMotion.None : TableMotion.SpringOf(0.42, 0.82));
		Later(0.0, delegate
		{
			isHeaderOpen = true;
			view?.SyncHeader(headerOpens);
			ApplyAll(headerOpens);
		});
		isSettling = true;
		Later(0.0, delegate
		{
			isDeskDimmed = true;
			view?.SyncDesk(reduceMotion ? TableMotion.EaseOut(0.2) : TableMotion.EaseInOut(0.75));
		});
		PourCardsOut();
		GreetOnceTheCardsLand(cardId, reduceMotion ? 0.3 : (0.6 + (double)Math.Max(entries.Count - 1, 0) * 0.14 + 0.75));
		tableHost.Changed += OnQueueChanged;
		lastAdjustingCardId = tableHost.AdjustingCardId;
		SayIntro(list);
		Log.Info("SuggestionsTable", $"{list.Count} card(s) on the table");
	}

	public static (double Width, double Height)? NotchSizeUnderPointerNow()
	{
		Displays.Monitor m = Displays.UnderCursor();
		RectInt32? frame = NotchVisibleSurfaces.Frame;
		if (frame.HasValue)
		{
			RectInt32 valueOrDefault = frame.GetValueOrDefault();
			if (OnMonitor(valueOrDefault, m))
			{
				return IslandSize(valueOrDefault, m, ProactiveCoordinator.Current?.Host.NotchUi.ContentScale ?? 1.0);
			}
		}
		return null;
	}

	private (double Width, double Height)? NotchSizeNow()
	{
		(RectInt32, double)? tuple = host?.NotchSurface();
		if (tuple.HasValue)
		{
			(RectInt32, double) valueOrDefault = tuple.GetValueOrDefault();
			if (OnMonitor(valueOrDefault.Item1, monitor))
			{
				return IslandSize(valueOrDefault.Item1, monitor, valueOrDefault.Item2);
			}
		}
		return null;
	}

	private (double Width, double Height, double Gap) HeaderRestingShape()
	{
		double num = host?.NotchSurface()?.ContentScale ?? 1.0;
		double item = 4.0 * num;
		(RectInt32, double)? tuple = host?.NotchSurface();
		if (tuple.HasValue)
		{
			(RectInt32, double) valueOrDefault = tuple.GetValueOrDefault();
			if (OnMonitor(valueOrDefault.Item1, monitor))
			{
				(double, double) tuple2 = IslandSize(valueOrDefault.Item1, monitor, valueOrDefault.Item2);
				return (Width: tuple2.Item1, Height: tuple2.Item2, Gap: item);
			}
		}
		return (Width: 60.0 * num, Height: 8.0 * num, Gap: item);
	}

	private static bool OnMonitor(RectInt32 frame, Displays.Monitor m)
	{
		if (frame.X + frame.Width / 2 >= m.Bounds.Left && frame.X + frame.Width / 2 <= m.Bounds.Right && frame.Y >= m.Bounds.Top - 2)
		{
			return frame.Y <= m.Bounds.Bottom;
		}
		return false;
	}

	private static (double Width, double Height) IslandSize(RectInt32 frame, Displays.Monitor m, double contentScale)
	{
		return (Width: (double)frame.Width / m.Scale, Height: Math.Max(1.0, (double)frame.Height / m.Scale - 4.0 * contentScale));
	}

	private void OpenWindow(ISuggestionsTableHost tableHost)
	{
		if ((object)window == null)
		{
			window = new OverlayWindow("HeyClicky suggestions", tableHost.ExcludeFromCapture);
		}
		window.CanActivate = false;
		window.Root.Children.Clear();
		window.PlacePx(monitor.Bounds.Left, monitor.Bounds.Top, monitor.Bounds.Width, monitor.Bounds.Height);
		window.ShowNoActivate();
		ZOrder.RaiseToTop(window.Hwnd);
		window.Root.IsHitTestVisible = true;
		tableScale = ((window.Scale > 0.0) ? window.Scale : monitor.Scale);
		view = new TableView(this, tableHost, (double)monitor.Bounds.Width / tableScale, (double)monitor.Bounds.Height / tableScale);
		window.Root.Children.Add(view);
		view.Build();
	}

	public void Prewarm(ProactiveCoordinator p)
	{
		if (!IsShowing)
		{
			if ((object)dq == null)
			{
				dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
			}
			if ((object)window == null)
			{
				window = new OverlayWindow("HeyClicky suggestions", p.Host.ExcludeFromCapture);
			}
		}
	}

	private void PourCardsOut()
	{
		bool reduceMotion = Anim.ReduceMotion;
		Later(reduceMotion ? 0.0 : 0.55, delegate
		{
			PlaySound("whoosh", 0.26f);
		});
		int generation = showGeneration;
		for (int num = 0; num < entries.Count; num++)
		{
			int index = num;
			double seconds = (reduceMotion ? 0.0 : (0.6 + (double)index * 0.14));
			Later(seconds, delegate
			{
				if (generation == showGeneration && index < entries.Count && entries[index].Phase == SuggestionsTablePhase.InNotch)
				{
					entries[index].Phase = SuggestionsTablePhase.Resting;
					ApplyCard(entries[index], reduceMotion ? TableMotion.EaseOut(0.2) : TableMotion.SpringOf(0.8, 0.78));
					if (index == 0 || index % 3 == 2 || index == entries.Count - 1)
					{
						Later(0.42, delegate
						{
							PlaySound("paper-place", (index == 0) ? 0.16f : 0.11f);
						});
					}
				}
			});
		}
	}

	private void GreetOnceTheCardsLand(Guid? cardId, double landedAfter)
	{
		int generation = showGeneration;
		Later(landedAfter, delegate
		{
			if (generation == showGeneration)
			{
				isSettling = false;
				ApplyAll(TableMotion.None);
				if (IsShowing && !isClosing && host != null)
				{
					if (cardId.HasValue)
					{
						Guid id = cardId.GetValueOrDefault();
						if (PhaseOf(id) == SuggestionsTablePhase.Resting)
						{
							circledId = id;
							view?.SyncCircle(id);
							PlaySound("pen-flick", 0.2f);
							Later(2.3, delegate
							{
								if (circledId == id)
								{
									circledId = null;
									view?.SyncCircle(id);
								}
							});
						}
					}
					if (!host.TalksThroughCards)
					{
						IReadOnlyList<string> readOnlyList = ((!cardId.HasValue) ? SuggestionsTableRules.HelloLines(DateTime.Now.Hour) : SuggestionsTableRules.GoodPickLines);
						host.SayAtCursor(readOnlyList[Random.Shared.Next(readOnlyList.Count)], 2.6);
					}
				}
			}
		});
	}

	public void PutAway(bool animated = true)
	{
		if (!animated || (object)view == null || Anim.ReduceMotion || Anim.Instant)
		{
			FinishPuttingAway();
		}
		else
		{
			if (isClosing)
			{
				return;
			}
			isClosing = true;
			introCts?.Cancel();
			introCts = null;
			view.FadeOutWalkthroughBoxes();
			SetHovered(null, TableMotion.None);
			IsUp = false;
			host?.HoldNotchAtRest(held: false);
			int generation = showGeneration;
			List<Entry> flying = (from e in entries.Where(delegate(Entry e)
				{
					SuggestionsTablePhase phase = e.Phase;
					return (uint)(phase - 1) <= 1u;
				})
				orderby e.Slot descending
				select e).ToList();
			if (flying.Count > 0)
			{
				PlaySound("page-clear", 0.26f);
			}
			for (int num = 0; num < flying.Count; num++)
			{
				Entry entry = flying[num];
				Later((double)num * 0.05, delegate
				{
					SetPhase(entry.Id, SuggestionsTablePhase.InNotch, TableMotion.SpringOf(0.42, 0.86));
				});
			}
			double num2 = (double)Math.Max(flying.Count - 1, 0) * 0.05 + 0.4;
			double num3 = Math.Min(0.35, num2 * 0.6);
			double num4 = num3 + 0.4;
			isPuttingAway = true;
			view.SyncHeaderWords(TableMotion.EaseInOut(0.4).After(num3));
			ApplyAll(TableMotion.EaseInOut(0.4).After(num3));
			Later(num3, delegate
			{
				if (isClosing && generation == showGeneration)
				{
					(double, double, double) tuple = HeaderRestingShape();
					headerClosedSize = (Width: tuple.Item1, Height: tuple.Item2);
					headerClosedGap = tuple.Item3;
					if (host != null)
					{
						headerClosedRadius = host.NotchCornerRadius(tuple.Item1, tuple.Item2);
					}
					isHeaderOpen = false;
					view?.SyncHeader(TableMotion.EaseInOut(0.4));
				}
			});
			Later(num4 - 0.06, delegate
			{
				if (isClosing && generation == showGeneration)
				{
					isHeaderHandedOff = true;
					view?.SyncHandOff(TableMotion.EaseOut(0.1));
				}
			});
			isDeskDimmed = false;
			view.SyncDesk(TableMotion.EaseInOut(0.5).After(num2 * 0.4));
			Later(num2 + 0.15, delegate
			{
				if (flying.Count > 0)
				{
					PlaySound("paper-place", 0.18f);
				}
			});
			Later(Math.Max(Math.Max(num2, num4), 0.5) + 0.08, delegate
			{
				if (isClosing && generation == showGeneration)
				{
					FinishPuttingAway();
				}
			});
		}
	}

	public void Close()
	{
		PutAway();
	}

	private void FinishPuttingAway()
	{
		isClosing = false;
		IsUp = false;
		ClaimsEscape = false;
		isPuttingAway = false;
		isSettling = false;
		introCts?.Cancel();
		introCts = null;
		Release(planOutTimer);
		Release(hoverReleaseTimer);
		Release(openCardReleaseTimer);
		ISuggestionsTableHost suggestionsTableHost = host;
		if (suggestionsTableHost != null)
		{
			suggestionsTableHost.HoldNotchAtRest(held: false);
			suggestionsTableHost.Changed -= OnQueueChanged;
			if (suggestionsTableHost.AdjustingCardId.HasValue)
			{
				suggestionsTableHost.FinishAdjusting();
			}
		}
		if ((object)window != null)
		{
			window.CanActivate = false;
			window.HideWindow();
		}
		TableView oldView = view;
		view = null;
		oldView?.Teardown();
		int generation = showGeneration;
		Later(0.35, delegate
		{
			if (generation == showGeneration && !IsShowing)
			{
				if ((object)window != null && window.Root.Children.Contains(oldView))
				{
					window.Root.Children.Remove(oldView);
				}
				entries.Clear();
				finishLine = null;
			}
		});
		if (asksForFeedbackOnClose)
		{
			asksForFeedbackOnClose = false;
			if (host is CoordinatorTableHost coordinatorTableHost)
			{
				coordinatorTableHost.Coordinator.AskForSuggestionsFeedbackIfDue("table");
			}
			else
			{
				this.AsksForSuggestionsFeedback?.Invoke("table");
			}
		}
	}

	public bool HandleEscape()
	{
		if (!IsShowing)
		{
			return false;
		}
		PutAway();
		return true;
	}

	internal void HoverChanged(Guid cardId, bool hovering, Rect holdRect, double currentPush)
	{
		if (isSettling || isClosing)
		{
			return;
		}
		if (hovering)
		{
			Release(openCardReleaseTimer);
		}
		if (!hovering && PhaseOf(cardId) == SuggestionsTablePhase.Adjusting)
		{
			Release(openCardReleaseTimer);
			openCardReleaseTimer = Every(0.12, delegate
			{
				if (PhaseOf(cardId) != SuggestionsTablePhase.Adjusting)
				{
					return false;
				}
				if (PointerIsOver(holdRect, cardId))
				{
					return true;
				}
				if (!adjustDraftCardIds.Contains(cardId))
				{
					ISuggestionsTableHost? suggestionsTableHost = host;
					if (suggestionsTableHost == null || !suggestionsTableHost.IsVoiceListening)
					{
						CancelAdjust(cardId);
					}
				}
				return false;
			});
			return;
		}
		bool flag;
		bool flag2;
		if (hovering)
		{
			Release(hoverReleaseTimer);
			if (hoveredId == cardId)
			{
				return;
			}
			flag = Math.Abs(currentPush) > 0.5;
			if (flag)
			{
				SuggestionsTablePhase? suggestionsTablePhase = PhaseOf(cardId);
				if (suggestionsTablePhase.HasValue)
				{
					SuggestionsTablePhase valueOrDefault = suggestionsTablePhase.GetValueOrDefault();
					if ((uint)(valueOrDefault - 1) <= 1u)
					{
						flag2 = true;
						goto IL_0102;
					}
				}
				flag2 = false;
				goto IL_0102;
			}
			goto IL_0106;
		}
		if (hoveredId != cardId)
		{
			return;
		}
		Release(hoverReleaseTimer);
		DateTimeOffset? outsideSince = null;
		hoverReleaseTimer = Every(0.06, delegate
		{
			if (hoveredId != cardId)
			{
				return false;
			}
			if (PointerIsOver(holdRect, cardId))
			{
				outsideSince = null;
				return true;
			}
			if (outsideSince.HasValue)
			{
				DateTimeOffset valueOrDefault2 = outsideSince.GetValueOrDefault();
				if ((DateTimeOffset.Now - valueOrDefault2).TotalSeconds >= 0.18)
				{
					SetHovered(null, TableMotion.SpringOf(0.3, 0.7));
					return false;
				}
			}
			else
			{
				outsideSince = DateTimeOffset.Now;
			}
			return true;
		});
		return;
		IL_0102:
		flag = flag2;
		goto IL_0106;
		IL_0106:
		if (flag)
		{
			pinnedPushes[cardId] = currentPush;
		}
		SetHovered(cardId, TableMotion.SpringOf(0.3, 0.7));
		(Guid, Vector2)? tuple = liveDrag;
		if (!tuple.HasValue)
		{
			PlaySound("copy-tick", 0.16f);
		}
	}

	private void SetHovered(Guid? id, TableMotion motion)
	{
		if (hoveredId == id)
		{
			return;
		}
		hoveredId = id;
		Guid? guid;
		foreach (Guid item in pinnedPushes.Keys.ToList())
		{
			Guid value = item;
			guid = id;
			if (value != guid && PhaseOf(item) != SuggestionsTablePhase.Adjusting)
			{
				pinnedPushes.Remove(item);
			}
		}
		Release(planOutTimer);
		planOutTimer = null;
		guid = planOutId;
		if (guid.HasValue && planOutId != id)
		{
			SetPlanOut(null);
		}
		ApplyAll(motion);
		if (!id.HasValue)
		{
			return;
		}
		Guid hovered = id.GetValueOrDefault();
		planOutTimer = Once(PlanDelay.TotalSeconds, delegate
		{
			Guid? guid2 = hoveredId;
			Guid guid3 = hovered;
			if (guid2.HasValue && !(guid2.GetValueOrDefault() != guid3) && PhaseOf(hovered) == SuggestionsTablePhase.Resting)
			{
				Entry entry = entries.FirstOrDefault((Entry entry2) => entry2.Id == hovered);
				if (entry != null && SuggestionsTableRules.PlanSteps(entry.Card).Count == 0 && noPlanLogged.Add(hovered))
				{
					Log.Info("SuggestionsTable", "\"" + entry.Card.Title + "\" has no plan (no plan steps, outcome in under two parts): no plan pad");
				}
				SetPlanOut(hovered);
				ApplyAll(TableMotion.SpringOf(0.45, 0.72));
				PlayHoverPaperSound();
				host?.MarkViewed(hovered);
			}
		});
	}

	private void SetPlanOut(Guid? id)
	{
		Guid? guid = planOutId;
		if (guid == id)
		{
			return;
		}
		planOutId = id;
		if (!guid.HasValue)
		{
			return;
		}
		Guid leaving = guid.GetValueOrDefault();
		slipLeavingId = leaving;
		slipLeavingSide = lastSlipSide;
		Later(0.4, delegate
		{
			Guid? guid2 = slipLeavingId;
			Guid guid3 = leaving;
			if (guid2.HasValue && guid2.GetValueOrDefault() == guid3 && planOutId != leaving)
			{
				slipLeavingId = null;
				ApplyAll(TableMotion.None);
			}
		});
	}

	private void PlayHoverPaperSound()
	{
		(Guid, Vector2)? tuple = liveDrag;
		if (!tuple.HasValue && !((DateTimeOffset.Now - lastHoverPaperSoundAt).TotalSeconds <= 0.12))
		{
			List<string> list = SuggestionsTableRules.HoverPaperSounds.Where((string s) => s != lastHoverPaperSound).ToList();
			string text = (lastHoverPaperSound = ((list.Count == 0) ? "paper-place" : list[Random.Shared.Next(list.Count)]));
			lastHoverPaperSoundAt = DateTimeOffset.Now;
			PlaySound(text, SuggestionsTableRules.HoverPaperGain(text));
		}
	}

	private bool PointerIsOver(Rect holdRect, Guid cardId)
	{
		if ((object)view == null || !Native.GetCursorPos(out var p))
		{
			return false;
		}
		Point point = new Point((double)(p.X - monitor.Bounds.Left) / tableScale, (double)(p.Y - monitor.Bounds.Top) / tableScale);
		if (holdRect.Contains(point))
		{
			return true;
		}
		Rect? rect;
		if (planOutId == cardId || PhaseOf(cardId) == SuggestionsTablePhase.Adjusting)
		{
			rect = view.SlipFrame(cardId);
			if (rect.HasValue)
			{
				Rect valueOrDefault = rect.GetValueOrDefault();
				if (Inset(valueOrDefault, -4.0).Contains(point))
				{
					return true;
				}
			}
		}
		rect = view.CardFrame(cardId);
		if (rect.HasValue)
		{
			Rect valueOrDefault2 = rect.GetValueOrDefault();
			return Inset(valueOrDefault2, -4.0).Contains(point);
		}
		return false;
	}

	private static Rect Inset(Rect r, double by)
	{
		return new Rect(r.X + by, r.Y + by, Math.Max(0.0, r.Width - by * 2.0), Math.Max(0.0, r.Height - by * 2.0));
	}

	private void OnQueueChanged()
	{
		Microsoft.UI.Dispatching.DispatcherQueue dispatcherQueue = dq;
		if ((object)dispatcherQueue != null && !dispatcherQueue.HasThreadAccess)
		{
			dq.TryEnqueue(OnQueueChanged);
		}
		else
		{
			if (host == null || !IsShowing)
			{
				return;
			}
			HashSet<Guid> queued = host.Cards.Select((ProactiveSuggestionCard c) => c.Id).ToHashSet();
			foreach (Entry item in entries.ToList())
			{
				bool flag = queued.Contains(item.Id);
				if (!flag)
				{
					SuggestionsTablePhase phase = item.Phase;
					bool flag2 = (uint)phase <= 2u;
					flag = !flag2;
				}
				if (!flag)
				{
					switch (host.RecentDecision(item.Card))
					{
					case ProactiveResolution.Approved:
						StampAndFly(item.Id, approve: false);
						break;
					case ProactiveResolution.Denied:
						Toss(item.Id, null, deniesIt: false);
						break;
					default:
						LetGo(item.Id);
						break;
					}
				}
			}
			Guid? listening = host.AdjustingCardId;
			if (listening != lastAdjustingCardId)
			{
				lastAdjustingCardId = listening;
				foreach (Entry item2 in entries.Where(delegate(Entry e)
				{
					if (e.Phase == SuggestionsTablePhase.Adjusting)
					{
						Guid id = e.Id;
						Guid? guid = listening;
						if (id != guid)
						{
							return queued.Contains(e.Id);
						}
					}
					return false;
				}).ToList())
				{
					SetPhase(item2.Id, SuggestionsTablePhase.Resting, TableMotion.SpringOf(0.35, 0.8));
				}
			}
			view?.SyncListening();
		}
	}

	internal void Bounce(Guid cardId)
	{
		if (PhaseOf(cardId) == SuggestionsTablePhase.Resting)
		{
			if (!Anim.ReduceMotion)
			{
				view?.PlayBounce(cardId);
			}
			host?.PlayEarcon("skillUp", 0.2f);
		}
	}

	internal void DoIt(Guid cardId)
	{
		if (PhaseOf(cardId) == SuggestionsTablePhase.Resting)
		{
			StampAndFly(cardId, approve: true);
		}
	}

	internal void Nah(Guid cardId, Vector2? direction = null)
	{
		if (PhaseOf(cardId) == SuggestionsTablePhase.Resting)
		{
			Toss(cardId, direction);
		}
	}

	private void LetGo(Guid cardId)
	{
		if (hoveredId == cardId)
		{
			SetHovered(null, TableMotion.None);
		}
		Remove(cardId);
	}

	private void Toss(Guid cardId, Vector2? direction, bool deniesIt = true)
	{
		if (!direction.HasValue && !Anim.ReduceMotion)
		{
			CrumpleIntoTrash(cardId, deniesIt);
			return;
		}
		(double, double) tuple = SuggestionsTableRules.DefaultTossDirection(EntryOf(cardId)?.Slot ?? 0);
		tossDirections[cardId] = direction ?? new Vector2((float)tuple.Item1, (float)tuple.Item2);
		SetPhase(cardId, SuggestionsTablePhase.StampedNah, TableMotion.SpringOf(0.22, 0.55));
		PlaySound("stamp", 0.35f);
		Later(0.34, delegate
		{
			SetPhase(cardId, SuggestionsTablePhase.Tossed, TableMotion.EaseIn(0.42));
			PlaySound("whoosh", 0.32f);
			if (deniesIt)
			{
				host?.Deny(cardId);
			}
			Later(0.45, delegate
			{
				Remove(cardId);
			});
		});
	}

	private void CrumpleIntoTrash(Guid cardId, bool deniesIt)
	{
		if (hoveredId == cardId)
		{
			SetHovered(null, TableMotion.None);
		}
		SetPhase(cardId, SuggestionsTablePhase.StampedNah, TableMotion.SpringOf(0.22, 0.55));
		PlaySound("stamp", 0.35f);
		cardsHeadingForTrash++;
		if (!isTrashBinUp)
		{
			PlaySound("slide", 0.1f);
		}
		isTrashBinUp = true;
		view?.SyncTrashBin(TableMotion.SpringOf(0.48, 0.74));
		Later(0.34, delegate
		{
			if (PhaseOf(cardId) != SuggestionsTablePhase.StampedNah)
			{
				CardLeftBeforeTrash();
			}
			else
			{
				SetPhase(cardId, SuggestionsTablePhase.Crumpling, new TableMotion(null, 0.62, TableCurve.Crumple));
				PlaySound("paper-crumple", 0.26f);
				if (deniesIt)
				{
					host?.Deny(cardId);
				}
				Later(0.62, delegate
				{
					if (PhaseOf(cardId) != SuggestionsTablePhase.Crumpling)
					{
						CardLeftBeforeTrash();
					}
					else
					{
						SetPhase(cardId, SuggestionsTablePhase.Binned, TableMotion.None);
						PlaySound("whoosh", 0.13f);
						Later(0.62, delegate
						{
							view?.RockTrashBin();
							PlaySound("bin-drop", 0.24f);
							PlaySound("build-3d", 0.08f);
							Remove(cardId);
							CardLeftBeforeTrash(0.5);
						});
					}
				});
			}
		});
	}

	private void CardLeftBeforeTrash(double delay = 0.0)
	{
		Later(delay, delegate
		{
			cardsHeadingForTrash = Math.Max(0, cardsHeadingForTrash - 1);
			if (cardsHeadingForTrash == 0)
			{
				if (isTrashBinUp)
				{
					PlaySound("slide", 0.07f);
				}
				isTrashBinUp = false;
				view?.SyncTrashBin(TableMotion.EaseIn(0.32));
			}
		});
	}

	internal void Adjust(Guid cardId)
	{
		if (PhaseOf(cardId) != SuggestionsTablePhase.Resting || host == null)
		{
			return;
		}
		foreach (Entry item in entries.Where((Entry e) => e.Phase == SuggestionsTablePhase.Adjusting).ToList())
		{
			SetPhase(item.Id, SuggestionsTablePhase.Resting, TableMotion.None);
		}
		SetPhase(cardId, SuggestionsTablePhase.Adjusting, TableMotion.SpringOf(0.35, 0.8));
		PlaySound("gel-pop", 0.25f);
		host.BeginAdjusting(cardId);
		lastAdjustingCardId = host.AdjustingCardId;
		if (host.AdjustingCardId != cardId)
		{
			SetPhase(cardId, SuggestionsTablePhase.Resting, TableMotion.SpringOf(0.35, 0.8));
		}
	}

	internal void CancelAdjust(Guid cardId)
	{
		if (PhaseOf(cardId) == SuggestionsTablePhase.Adjusting)
		{
			host?.FinishAdjusting();
			lastAdjustingCardId = host?.AdjustingCardId;
			SetPhase(cardId, SuggestionsTablePhase.Resting, TableMotion.SpringOf(0.35, 0.8));
		}
	}

	internal void BeginTypingAdjustment()
	{
		IsTypingAdjustment = true;
		if ((object)window != null)
		{
			window.CanActivate = true;
			Native.ForceForeground(window.Hwnd);
		}
	}

	internal void SendTypedAdjustment(Guid cardId, string text)
	{
		string text2 = text.Trim();
		if (PhaseOf(cardId) == SuggestionsTablePhase.Adjusting && text2.Length != 0)
		{
			StampAndFly(cardId, approve: true, text2);
		}
	}

	internal void DragChanged(Guid cardId, Vector2 translation)
	{
		if (PhaseOf(cardId) != SuggestionsTablePhase.Resting)
		{
			return;
		}
		ref(Guid Id, Vector2 Translation)? reference = ref liveDrag;
		if (!reference.HasValue || reference.GetValueOrDefault().Id != cardId)
		{
			PlaySound("slide", 0.16f);
			if (pinnedPushes.Remove(cardId, out var value))
			{
				restOffsets[cardId] = RestOffset(cardId) + new Vector2((float)value, 0f);
			}
		}
		liveDrag = (cardId, translation);
		ApplyAll(TableMotion.None);
	}

	internal void DragEnded(Guid cardId, Vector2 translation, Vector2 predicted, double droppedAtY)
	{
		ref(Guid Id, Vector2 Translation)? reference = ref liveDrag;
		if (reference.HasValue && !(reference.GetValueOrDefault().Id != cardId))
		{
			var (suggestionsTableDragOutcome, tuple2) = SuggestionsTableRules.DragEnded((X: translation.X, Y: translation.Y), (X: predicted.X, Y: predicted.Y), droppedAtY);
			restOffsets[cardId] = RestOffset(cardId) + translation;
			liveDrag = null;
			ApplyAll(TableMotion.SpringOf(0.3, 0.75));
			switch (suggestionsTableDragOutcome)
			{
			case SuggestionsTableDragOutcome.DoIt:
				DoIt(cardId);
				break;
			case SuggestionsTableDragOutcome.Nah:
				Nah(cardId, new Vector2((float)tuple2.Value.Item1, (float)tuple2.Value.Item2));
				break;
			default:
				PlaySound("paper-place", 0.24f);
				KeepOnScreen(cardId);
				break;
			}
		}
	}

	private void KeepOnScreen(Guid cardId)
	{
		Rect? rect = view?.CardFrame(cardId);
		if (rect.HasValue)
		{
			Rect valueOrDefault = rect.GetValueOrDefault();
			var (num, num2) = SuggestionsTableRules.KeepOnScreen((X: valueOrDefault.X, Y: valueOrDefault.Y, Width: valueOrDefault.Width, Height: valueOrDefault.Height), view.TableWidth, view.TableHeight);
			if (num != 0.0 || num2 != 0.0)
			{
				restOffsets[cardId] = RestOffset(cardId) + new Vector2((float)num, (float)num2);
				ApplyAll(TableMotion.SpringOf(0.4, 0.8));
			}
		}
	}

	internal Vector2 RestOffset(Guid cardId)
	{
		if (!restOffsets.TryGetValue(cardId, out var value))
		{
			return Vector2.Zero;
		}
		return value;
	}

	private void StampAndFly(Guid cardId, bool approve, string? adjustment = null)
	{
		SetPhase(cardId, SuggestionsTablePhase.StampedOnIt, TableMotion.SpringOf(0.22, 0.5));
		PlaySound("stamp", 0.55f);
		sparklingIds.Add(cardId);
		view?.SyncSparkles(cardId);
		Later(0.12, delegate
		{
			PlaySound("sparkle", 0.3f);
		});
		keptCount++;
		ISuggestionsTableHost tableHost = host;
		Later(0.75, delegate
		{
			if (!entries.Any((Entry e) => e.Id == cardId))
			{
				StartsJob();
			}
			else
			{
				SetPhase(cardId, SuggestionsTablePhase.FlyingIn, TableMotion.SpringOf(0.42, 0.86));
				PlaySound("whoosh", 0.25f);
				sparklingIds.Remove(cardId);
				view?.SyncSparkles(cardId);
				Later(0.42, delegate
				{
					Remove(cardId);
				});
				StartsJob();
				Later(0.75, delegate
				{
					tableHost?.PlayEarcon("textReceive", 0.3f);
				});
			}
		});
		void StartsJob()
		{
			if (approve)
			{
				tableHost?.Approve(cardId, adjustment);
			}
		}
	}

	private void Remove(Guid cardId)
	{
		int num = entries.FindIndex((Entry e) => e.Id == cardId);
		if (num < 0)
		{
			return;
		}
		entries.RemoveAt(num);
		view?.RemoveCard(cardId);
		ApplyAll(TableMotion.SpringOf(0.4, 0.85));
		if (entries.Count > 0)
		{
			return;
		}
		if (keptCount == 0)
		{
			PutAway();
			return;
		}
		finishLine = SuggestionsTableRules.FinishLine(keptCount);
		view?.SyncFinishLine(TableMotion.SpringOf(0.45, 0.62));
		PlaySound("tada", 0.3f);
		Later(1.6, delegate
		{
			if (entries.Count == 0)
			{
				PutAway();
			}
		});
	}

	internal SuggestionsTablePhase? PhaseOf(Guid cardId)
	{
		return EntryOf(cardId)?.Phase;
	}

	internal Entry? EntryOf(Guid cardId)
	{
		return entries.FirstOrDefault((Entry e) => e.Id == cardId);
	}

	private void SetPhase(Guid cardId, SuggestionsTablePhase phase, TableMotion motion)
	{
		Entry entry = EntryOf(cardId);
		if (entry == null)
		{
			return;
		}
		entry.Phase = phase;
		ApplyAll(motion);
		if (phase != SuggestionsTablePhase.Adjusting && !entries.Any((Entry e) => e.Phase == SuggestionsTablePhase.Adjusting) && IsTypingAdjustment)
		{
			IsTypingAdjustment = false;
			if ((object)window != null)
			{
				window.CanActivate = false;
			}
		}
	}

	private void ApplyAll(TableMotion motion)
	{
		view?.ApplyAll(motion);
	}

	private void ApplyCard(Entry entry, TableMotion motion)
	{
		view?.ApplyAll(motion, entry.Id);
	}

	private void PlaySound(string soundId, float gain)
	{
		ISuggestionsTableHost? suggestionsTableHost = host;
		if (suggestionsTableHost == null || !suggestionsTableHost.PlaysSounds)
		{
			return;
		}
		try
		{
			ScreenDrawingSounds.Play(soundId, gain, 0.0, this);
		}
		catch (Exception ex)
		{
			Log.Warn("SuggestionsTable", "sound " + soundId + ": " + ex.Message);
		}
	}

	internal void Later(double seconds, Action action)
	{
		if ((object)dq == null)
		{
			action();
		}
		else if (seconds <= 0.0)
		{
			dq.TryEnqueue(delegate
			{
				action();
			});
		}
		else
		{
			Once(seconds, action);
		}
	}

	private Microsoft.UI.Dispatching.DispatcherQueueTimer Once(double seconds, Action action)
	{
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(Math.Max(0.001, seconds));
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate(Microsoft.UI.Dispatching.DispatcherQueueTimer t, object _)
		{
			t.Stop();
			action();
		};
		dispatcherQueueTimer.Start();
		return dispatcherQueueTimer;
	}

	private Microsoft.UI.Dispatching.DispatcherQueueTimer Every(double seconds, Func<bool> tick)
	{
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(seconds);
		dispatcherQueueTimer.IsRepeating = true;
		dispatcherQueueTimer.Tick += delegate(Microsoft.UI.Dispatching.DispatcherQueueTimer t, object _)
		{
			if (!tick())
			{
				TimerRoots.Release(t);
			}
		};
		dispatcherQueueTimer.Start();
		return dispatcherQueueTimer;
	}

	private static void Release(Microsoft.UI.Dispatching.DispatcherQueueTimer? timer)
	{
		if ((object)timer != null)
		{
			TimerRoots.Release(timer);
		}
	}

	public void PrepareIntro(ProactiveCoordinator p)
	{
		PrepareIntro(new CoordinatorTableHost(p));
	}

	internal void PrepareIntro(ISuggestionsTableHost tableHost)
	{
		if (!tableHost.TalksThroughCards)
		{
			return;
		}
		DateTimeOffset now = DateTimeOffset.Now;
		List<ProactiveSuggestionCard> list = tableHost.Cards.Where((ProactiveSuggestionCard card) => !card.IsExpired(now)).Take(7).ToList();
		HashSet<Guid> hashSet = list.Select((ProactiveSuggestionCard card) => card.Id).ToHashSet();
		if (list.Count == 0)
		{
			return;
		}
		PreparedIntro? obj = preparedIntro;
		if ((object)obj == null || !obj.CardIds.SetEquals(hashSet))
		{
			HashSet<Guid>? hashSet2 = preparingIntroForCardIds;
			if (hashSet2 == null || !hashSet2.SetEquals(hashSet))
			{
				preparingIntroForCardIds = hashSet;
				introPreparation = WriteIntroAsync(list, hashSet, tableHost);
			}
		}
	}

	private async Task<PreparedIntro?> WriteIntroAsync(IReadOnlyList<ProactiveSuggestionCard> cards, HashSet<Guid> ids, ISuggestionsTableHost tableHost)
	{
		PreparedIntro result = new PreparedIntro(ids, await WriteBeatsAsync(cards, tableHost, CancellationToken.None));
		if (preparingIntroForCardIds?.SetEquals(ids) ?? false)
		{
			preparedIntro = result;
			preparingIntroForCardIds = null;
		}
		return result;
	}

	private void SayIntro(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		ISuggestionsTableHost tableHost = host;
		HashSet<Guid> ids;
		CancellationTokenSource cts;
		if (tableHost != null && tableHost.TalksThroughCards)
		{
			ids = cards.Select((ProactiveSuggestionCard c) => c.Id).ToHashSet();
			introCts?.Cancel();
			cts = (introCts = new CancellationTokenSource());
			RunIntroAsync();
		}
		async Task RunIntroAsync()
		{
			_ = 3;
			try
			{
				IReadOnlyList<SuggestionsTableTourBeat> beats = null;
				PreparedIntro preparedIntro = this.preparedIntro;
				if ((object)preparedIntro != null && preparedIntro.CardIds.SetEquals(ids))
				{
					beats = preparedIntro.Beats;
				}
				else if (preparingIntroForCardIds?.SetEquals(ids) ?? false)
				{
					Task<PreparedIntro> task = introPreparation;
					if (task != null)
					{
						beats = (await task)?.Beats;
					}
				}
				if (beats == null || beats.Count == 0)
				{
					beats = await WriteBeatsAsync(cards, tableHost, cts.Token);
				}
				await Task.Delay(1200, cts.Token);
				if (!cts.IsCancellationRequested && IsShowing)
				{
					this.preparedIntro = null;
					await TalkThroughAsync(beats, cards, tableHost, cts.Token);
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				Log.Warn("SuggestionsTable", "walkthrough: " + ex2.Message);
			}
		}
	}

	private async Task TalkThroughAsync(IReadOnlyList<SuggestionsTableTourBeat> beats, IReadOnlyList<ProactiveSuggestionCard> cards, ISuggestionsTableHost tableHost, CancellationToken ct)
	{
		foreach (SuggestionsTableTourBeat beat in beats)
		{
			if (ct.IsCancellationRequested || !IsShowing)
			{
				break;
			}
			tableHost.SpeakLineAsync(beat.Line, ct);
			await WaitForVoiceAsync(tableHost, speaking: true, 4.0, ct);
			int? cardIndex = beat.CardIndex;
			if (cardIndex.HasValue)
			{
				int valueOrDefault = cardIndex.GetValueOrDefault();
				if (valueOrDefault < cards.Count && PhaseOf(cards[valueOrDefault].Id) == SuggestionsTablePhase.Resting)
				{
					view?.DrawBox(cards[valueOrDefault].Id, tableHost.CursorColor);
				}
			}
			await WaitForVoiceAsync(tableHost, speaking: false, 20.0, ct);
		}
		await Task.Delay(600, ct);
		view?.FadeOutWalkthroughBoxes();
	}

	private static async Task WaitForVoiceAsync(ISuggestionsTableHost tableHost, bool speaking, double maximumSeconds, CancellationToken ct)
	{
		DateTimeOffset deadline = DateTimeOffset.Now.AddSeconds(maximumSeconds);
		DateTimeOffset? quietSince = null;
		while (DateTimeOffset.Now < deadline && !ct.IsCancellationRequested)
		{
			bool isVoiceSpeaking = tableHost.IsVoiceSpeaking;
			if (speaking)
			{
				if (isVoiceSpeaking)
				{
					break;
				}
			}
			else if (isVoiceSpeaking)
			{
				quietSince = null;
			}
			else if (quietSince.HasValue)
			{
				DateTimeOffset valueOrDefault = quietSince.GetValueOrDefault();
				if ((DateTimeOffset.Now - valueOrDefault).TotalSeconds >= 0.3)
				{
					break;
				}
			}
			else
			{
				quietSince = DateTimeOffset.Now;
			}
			await Task.Delay(50, ct);
		}
	}

	private static async Task<IReadOnlyList<SuggestionsTableTourBeat>> WriteBeatsAsync(IReadOnlyList<ProactiveSuggestionCard> cards, ISuggestionsTableHost tableHost, CancellationToken ct)
	{
		IReadOnlyDictionary<int, string> written = null;
		try
		{
			written = await tableHost.WriteSpokenLinesAsync(SuggestionsTableRules.WalkthroughFact(cards), ct);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			Log.Warn("SuggestionsTable", "walkthrough not written: " + ex2.Message);
		}
		return SuggestionsTableRules.Beats(written, cards);
	}
}
