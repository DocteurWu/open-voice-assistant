using System.Collections.Generic;

namespace HeyClicky.Contracts;

public static class Strings
{
	public static class Account
	{
		public static string AnythingMoreYouWant => Loc.Text("account.anythingMoreYouWant", "Anything more you want us to know? (optional)");

		public static string CouldntReachTheServer => Loc.Text("account.couldntReachTheServer", "couldn't reach the server to refresh your session. check your connection and try again in a moment.");

		public static string DeleteYourAccountForever => Loc.Text("account.deleteYourAccountForever", "Delete your account forever?");

		public static string DoneTakeCare => Loc.Text("account.doneTakeCare", "Done. Take care.");

		public static string FoundSomethingBetter => Loc.Text("account.foundSomethingBetter", "Found something better");

		public static string GoogleSignInWas => Loc.Text("account.googleSignInWas", "Google sign-in was canceled. Try again when you're ready.");

		public static string NotUsefulForMe => Loc.Text("account.notUsefulForMe", "Not useful for me");

		public static string OneLastStep => Loc.Text("account.oneLastStep", "One last step.");

		public static string PrivacyConcerns => Loc.Text("account.privacyConcerns", "Privacy concerns");

		public static string SignInDidntFinish => Loc.Text("account.signInDidntFinish", "Sign-in didn't finish. Try again.");

		public static string ThisWipesYourChats => Loc.Text("account.thisWipesYourChats", "This wipes your chats, agents, and everything HeyClicky remembers about you, and cancels any subscription. It can't be undone.\n\nBefore you go: what made you leave?\nYour answer helps us fix it for the next person.");

		public static string TooBuggy => Loc.Text("account.tooBuggy", "Too buggy");

		public static string TooExpensive => Loc.Text("account.tooExpensive", "Too expensive");

		public static string TypeDeleteInAll => Loc.Text("account.typeDeleteInAll", "Type DELETE in all caps to confirm. Your account is erased the moment you hit the button, and there's no way back.\n\nYour agents' files on this Mac go to the Trash. A few leftover records clear out within 30 days.");

		public static string YourAccountAndEverything => Loc.Text("account.yourAccountAndEverything", "Your account and everything HeyClicky knew about you are gone. Thanks for giving it a try.");

		public static string HeyclickyNeedsTheSigned(object? purpose)
		{
			return Loc.Text("account.heyclickyNeedsTheSigned", "HeyClicky needs the signed-in app account before it can {purpose}.", ("purpose", purpose));
		}

		public static string SignInDidntFinishTryAgain(object? descriptionWithoutTrailingPeriod)
		{
			return Loc.Text("account.signInDidntFinishTryAgain", "Sign-in didn't finish: {descriptionWithoutTrailingPeriod}. Try again.", ("descriptionWithoutTrailingPeriod", descriptionWithoutTrailingPeriod));
		}
	}

	public static class Agents
	{
		public static string AgentCancelledThisWont => Loc.Text("agents.agentCancelledThisWont", "Agent cancelled. This won't count toward your quota.");

		public static string AgentStoppedResponding => Loc.Text("agents.agentStoppedResponding", "This agent stopped responding for 20 minutes, so I stopped it. Retry picks up where it left off.");

		public static string AgentThreadFailed => Loc.Text("agents.agentThreadFailed", "Agent thread failed.");

		public static string AgentThreadWasCancelled => Loc.Text("agents.agentThreadWasCancelled", "Agent thread was cancelled.");

		public static string AgentThreadWasInterrupted => Loc.Text("agents.agentThreadWasInterrupted", "Agent thread was interrupted.");

		public static string AgentsStoppedWorkingContact => Loc.Text("agents.agentsStoppedWorkingContact", "Agents stopped working. Contact HeyClicky support plz");

		public static string BringToTheFront => Loc.Text("agents.bringToTheFront", "Bring to the front");

		public static string Changed => Loc.Text("agents.changed", "Changed");

		public static string Checked => Loc.Text("agents.checked", "Checked");

		public static string CheckingAvailableUsage => Loc.Text("agents.checkingAvailableUsage", "Checking available usage…");

		public static string CheckingTaskAccess => Loc.Text("agents.checkingTaskAccess", "Checking task access…");

		public static string ChooseTheFolderThat => Loc.Text("agents.chooseTheFolderThat", "Choose the folder that contains your Obsidian markdown notes.");

		public static string CodexChildWorkerCompleted => Loc.Text("agents.codexChildWorkerCompleted", "Codex child worker completed successfully.");

		public static string CodexDisconnectedWhileBackground => Loc.Text("agents.codexDisconnectedWhileBackground", "Codex disconnected while background agent tasks were still running.");

		public static string ComposioIsNotConfigured => Loc.Text("agents.composioIsNotConfigured", "Composio is not configured on this HeyClicky backend yet.");

		public static string ConnectingAgentAndTools => Loc.Text("agents.connectingAgentAndTools", "Connecting agent and tools…");

		public static string ConnectionWasntCompletedPlease => Loc.Text("agents.connectionWasntCompletedPlease", "Connection wasn't completed. Please try connecting again.");

		public static string ControlChromeWindowsAnd => Loc.Text("agents.controlChromeWindowsAnd", "Control Chrome windows and tabs");

		public static string ControlFinderWindowsAnd => Loc.Text("agents.controlFinderWindowsAnd", "Control Finder windows and files");

		public static string ControlSafariWindowsAnd => Loc.Text("agents.controlSafariWindowsAnd", "Control Safari windows and tabs");

		public static string CopyAgain => Loc.Text("agents.copyAgain", "Copy again");

		public static string CouldntOpenThisJobs => Loc.Text("agents.couldntOpenThisJobs", "Couldn't open this job's folder. Try again once the folder is available.");

		public static string CouldntSaveThatLabel => Loc.Text("agents.couldntSaveThatLabel", "Couldn't save that label. Try again in a moment.");

		public static string CreateALocalMarkdown => Loc.Text("agents.createALocalMarkdown", "Create a local Markdown brief");

		public static string CreateAndReadNotes => Loc.Text("agents.createAndReadNotes", "Create and read notes");

		public static string CreateDocuments => Loc.Text("agents.createDocuments", "Create documents");

		public static string CreateSlideDecks => Loc.Text("agents.createSlideDecks", "Create slide decks");

		public static string CreateSpreadsheets => Loc.Text("agents.createSpreadsheets", "Create spreadsheets");

		public static string Created => Loc.Text("agents.created", "Created");

		public static string Default => Loc.Text("agents.default", "Default");

		public static string Deleted => Loc.Text("agents.deleted", "Deleted");

		public static string Disabled => Loc.Text("agents.disabled", "Disabled");

		public static string Done => Loc.Text("agents.done", "Done.");

		public static string Editing => Loc.Text("agents.editing", "Editing: ");

		public static string EndsWhatItsDoing => Loc.Text("agents.endsWhatItsDoing", "Ends what it's doing now. The window stays so you can retry.");

		public static string EveryWeekday => Loc.Text("agents.everyWeekday", "Every weekday");

		public static string EveryWeekend => Loc.Text("agents.everyWeekend", "Every weekend");

		public static string Finalizing => Loc.Text("agents.finalizing", "Finalizing");

		public static string Finalizing2 => Loc.Text("agents.finalizing2", "Finalizing…");

		public static string FindBacklinksForA => Loc.Text("agents.findBacklinksForA", "Find backlinks for a topic");

		public static string Finding => Loc.Text("agents.finding", "Finding: ");

		public static string HeyclickyAgentTask => Loc.Text("agents.heyclickyAgentTask", "HeyClicky Agent Task");

		public static string HeyclickyAgentWillLose => Loc.Text("agents.heyclickyAgentWillLose", "HeyClicky Agent will lose access to this connected account. Existing agent threads will keep their local conversation history.");

		public static string HeyclickyCanDoThis => Loc.Text("agents.heyclickyCanDoThis", "HeyClicky can do this step on your screen while you watch.");

		public static string HeyclickyCouldNotFind => Loc.Text("agents.heyclickyCouldNotFind", "HeyClicky could not find the `codex` CLI executable on this Mac.");

		public static string HeyclickyCouldNotResolve => Loc.Text("agents.heyclickyCouldNotResolve", "HeyClicky could not resolve its Application Support directory for Codex.");

		public static string HeyclickyCouldNotResume => Loc.Text("agents.heyclickyCouldNotResume", "HeyClicky could not resume this task. Please start a new agent task.");

		public static string HeyclickyDroveYourMac => Loc.Text("agents.heyclickyDroveYourMac", "HeyClicky drove your PC for it");

		public static string HeyclickyReceivedAnInvalid => Loc.Text("agents.heyclickyReceivedAnInvalid", "HeyClicky received an invalid integration connect URL.");

		public static string HeyclickysBundledCodexRuntime => Loc.Text("agents.heyclickysBundledCodexRuntime", "HeyClicky's bundled Codex runtime is missing from this build.");

		public static string ICouldntGetOnline => Loc.Text("agents.iCouldntGetOnline", "I couldn't get online, so this run didn't start. I'll try again as soon as the internet is back.");

		public static string ICouldntReachHeyclickys => Loc.Text("agents.iCouldntReachHeyclickys", "I couldn't reach HeyClicky's servers, so this run didn't start. I'll try again in a few minutes.");

		public static string INeedAYes => Loc.Text("agents.iNeedAYes", "I need a yes to use your PC");

		public static string INeedYourOk => Loc.Text("agents.iNeedYourOk", "I need your OK to keep going");

		public static string InTheCloud => Loc.Text("agents.inTheCloud", "In the cloud");

		public static string ItFinishedOpenIt => Loc.Text("agents.itFinishedOpenIt", "It finished. Open it to see what it did.");

		public static string ItWasCutOff => Loc.Text("agents.itWasCutOff", "It was cut off before it finished.");

		public static string JustNow => Loc.Text("agents.justNow", "just now");

		public static string KeepingTheAgentGoing => Loc.Text("agents.keepingTheAgentGoing", "Keeping the agent going...");

		public static string Latest => Loc.Text("agents.latest", "Latest");

		public static string Launching => Loc.Text("agents.launching", "Launching");

		public static string LaunchingAgentMode => Loc.Text("agents.launchingAgentMode", "Launching Agent Mode...");

		public static string LetHeyclickyDrive => Loc.Text("agents.letHeyclickyDrive", "Let HeyClicky drive");

		public static string ListeningLetGoTo => Loc.Text("agents.listeningLetGoTo", "Listening… let go to send");

		public static string LoadingYourPreferences => Loc.Text("agents.loadingYourPreferences", "Loading your preferences…");

		public static string Local => Loc.Text("agents.local", "Local");

		public static string ManageDesktopDocumentsDownloads => Loc.Text("agents.manageDesktopDocumentsDownloads", "Manage Desktop, Documents, Downloads, and full-disk access");

		public static string Messages => Loc.Text("agents.messages", "Messages");

		public static string Music => Loc.Text("agents.music", "Music");

		public static string N010050 => Loc.Text("agents.n010050", "$0.10 / $0.50 per million tokens.");

		public static string N010050PerMillion => Loc.Text("agents.n010050PerMillion", "$0.10 / $0.50 per million tokens, five times that past 100k tokens.");

		public static string N1050PerMillion => Loc.Text("agents.n1050PerMillion", "$10 / $50 per million tokens.");

		public static string N15PerMillion => Loc.Text("agents.n15PerMillion", "$1 / $5 per million tokens.");

		public static string N210PerMillion => Loc.Text("agents.n210PerMillion", "$2 / $10 per million tokens.");

		public static string N420PerMillion => Loc.Text("agents.n420PerMillion", "$4 / $20 per million tokens.");

		public static string NeedsAYes => Loc.Text("agents.needsAYes", "Needs a yes");

		public static string NeedsMoreAgentMessages => Loc.Text("agents.needsMoreAgentMessages", "Needs more agent messages");

		public static string NeedsMoreAgentMessagesToKeep => Loc.Text("agents.needsMoreAgentMessagesToKeep", "Needs more agent messages to keep going.");

		public static string NeedsYourOkTo => Loc.Text("agents.needsYourOkTo", "Needs your OK to keep going");

		public static string NoNewAccountShowed => Loc.Text("agents.noNewAccountShowed", "No new account showed up. If the sign-in used the account you already connected, choose your other account on the sign-in page (or sign in to it in your browser first) and try again.");

		public static string NoNextRun => Loc.Text("agents.noNextRun", "No next run");

		public static string NoWorkYet => Loc.Text("agents.noWorkYet", "No work yet");

		public static string NothingRunningHoldThe => Loc.Text("agents.nothingRunningHoldThe", "Nothing running. Hold the voice keys and give it something to do.");

		public static string OnThisMac => Loc.Text("agents.onThisMac", "On this PC");

		public static string OneStepOnYour => Loc.Text("agents.oneStepOnYour", "One step on your PC");

		public static string OopsYoureOutOf => Loc.Text("agents.oopsYoureOutOf", "Oops, you're out of tokens! Beef up HeyClicky to continue.");

		public static string OpenDoc => Loc.Text("agents.openDoc", "Open doc");

		public static string OpenFolder => Loc.Text("agents.openFolder", "Open folder");

		public static string OpenImage => Loc.Text("agents.openImage", "Open image");

		public static string OpenItToSee => Loc.Text("agents.openItToSee", "Open it to see what it made.");

		public static string OpenItToSeeEverythingIt => Loc.Text("agents.openItToSeeEverythingIt", "Open it to see everything it made.");

		public static string OpenPage => Loc.Text("agents.openPage", "Open page");

		public static string OpenPdf => Loc.Text("agents.openPdf", "Open PDF");

		public static string OpenPr => Loc.Text("agents.openPr", "Open PR");

		public static string OpenSheet => Loc.Text("agents.openSheet", "Open sheet");

		public static string OpenSlides => Loc.Text("agents.openSlides", "Open slides");

		public static string OpeningConversationAndTools => Loc.Text("agents.openingConversationAndTools", "Opening conversation and tools…");

		public static string OpeningThisConversationAnd => Loc.Text("agents.openingThisConversationAnd", "Opening this conversation and its tools took too long. Your message wasn’t sent. Please try again.");

		public static string PhotosLibrary => Loc.Text("agents.photosLibrary", "Photos Library");

		public static string Pinning => Loc.Text("agents.pinning", "Pinning…");

		public static string PlayAndQueueMusic => Loc.Text("agents.playAndQueueMusic", "Play and queue music");

		public static string PlayAudio => Loc.Text("agents.playAudio", "Play audio");

		public static string PlayVideo => Loc.Text("agents.playVideo", "Play video");

		public static string PleaseUpdateHeyclickyTo => Loc.Text("agents.pleaseUpdateHeyclickyTo", "Please update HeyClicky to keep using Agent Mode.");

		public static string PreparingMessageAttachments => Loc.Text("agents.preparingMessageAttachments", "Preparing message attachments…");

		public static string Preview => Loc.Text("agents.preview", "Preview");

		public static string ReadAndCreateReminders => Loc.Text("agents.readAndCreateReminders", "Read and create reminders");

		public static string ReadAndEditCalendar => Loc.Text("agents.readAndEditCalendar", "Read and edit calendar events");

		public static string ReadAndSendEmail => Loc.Text("agents.readAndSendEmail", "Read and send email");

		public static string ReadPhotosAndVideos => Loc.Text("agents.readPhotosAndVideos", "Read photos and videos");

		public static string ReadTheContactsDatabase => Loc.Text("agents.readTheContactsDatabase", "Read the Contacts database");

		public static string Reading => Loc.Text("agents.reading", "Reading: ");

		public static string ReadyToView => Loc.Text("agents.readyToView", "Ready to view");

		public static string ReasoningThroughTheTask => Loc.Text("agents.reasoningThroughTheTask", "Reasoning through the task plan.");

		public static string ReconnectingToTheModel => Loc.Text("agents.reconnectingToTheModel", "Reconnecting to the model…");

		public static string Reminders => Loc.Text("agents.reminders", "Reminders");

		public static string RemoteTasksAreNot => Loc.Text("agents.remoteTasksAreNot", "Remote Tasks are not enabled for this account.");

		public static string RemoveFromTheDock => Loc.Text("agents.removeFromTheDock", "Remove from the dock");

		public static string RetryScheduled => Loc.Text("agents.retryScheduled", "Retry scheduled");

		public static string RetryingAfterAHiccup => Loc.Text("agents.retryingAfterAHiccup", "Retrying after a hiccup…");

		public static string Routine => Loc.Text("agents.routine", "Routine: ");

		public static string RunCommandsInTerminal => Loc.Text("agents.runCommandsInTerminal", "Run commands in Terminal");

		public static string RunItNow => Loc.Text("agents.runItNow", "Run it now");

		public static string RunUiScriptingAnd => Loc.Text("agents.runUiScriptingAnd", "Run UI scripting and key events");

		public static string RunningCommand => Loc.Text("agents.runningCommand", "running command");

		public static string Search => Loc.Text("agents.search", "Search: ");

		public static string SearchNotesAboutThis => Loc.Text("agents.searchNotesAboutThis", "Search notes about this project");

		public static string SearchingTheWebFor => Loc.Text("agents.searchingTheWebFor", "Searching the web for supporting context.");

		public static string SelectObsidianVault => Loc.Text("agents.selectObsidianVault", "Select Obsidian Vault");

		public static string SendAndReadImessages => Loc.Text("agents.sendAndReadImessages", "Send and read iMessages");

		public static string Sending => Loc.Text("agents.sending", "Sending");

		public static string SendingYourMessage => Loc.Text("agents.sendingYourMessage", "Sending your message…");

		public static string SharingAnUpdate => Loc.Text("agents.sharingAnUpdate", "Sharing an update…");

		public static string ShowInChat => Loc.Text("agents.showInChat", "Show in chat");

		public static string ShowInFileExplorer => Loc.Text("agents.showInFileExplorer", "Show in File Explorer");

		public static string ShowTheWindowsOn => Loc.Text("agents.showTheWindowsOn", "Show the windows on the left");

		public static string ShowTheWindowsOnTheRight => Loc.Text("agents.showTheWindowsOnTheRight", "Show the windows on the right");

		public static string SignInToGet => Loc.Text("agents.signInToGet", "Sign in to get suggestions.");

		public static string SignInToHeyclicky => Loc.Text("agents.signInToHeyclicky", "Sign in to HeyClicky to use agents.");

		public static string SignedOut => Loc.Text("agents.signedOut", "Signed out.");

		public static string SomethingWentWrong => Loc.Text("agents.somethingWentWrong", "Something went wrong");

		public static string SomethingWentWrong2 => Loc.Text("agents.somethingWentWrong2", "Something went wrong.");

		public static string SomethingWentWrongPartway => Loc.Text("agents.somethingWentWrongPartway", "Something went wrong partway through.");

		public static string StartItFromYour => Loc.Text("agents.startItFromYour", "Start it from your notch after the tour");

		public static string StartNow => Loc.Text("agents.startNow", "Start now");

		public static string SteeringTheAgent => Loc.Text("agents.steeringTheAgent", "Steering the agent…");

		public static string SteeringTheSelectedAgent => Loc.Text("agents.steeringTheSelectedAgent", "Steering the selected agent thread.");

		public static string SteeringTheSelectedAgentThread => Loc.Text("agents.steeringTheSelectedAgentThread", "Steering the selected agent thread...");

		public static string StillCheckingTaskAccess => Loc.Text("agents.stillCheckingTaskAccess", "Still checking task access — no action needed");

		public static string StillCheckingUsageNo => Loc.Text("agents.stillCheckingUsageNo", "Still checking usage — no action needed");

		public static string StillConnectingToolsNo => Loc.Text("agents.stillConnectingToolsNo", "Still connecting tools — no action needed");

		public static string StillNeedsApproval => Loc.Text("agents.stillNeedsApproval", "Still needs approval.");

		public static string StillOpeningConversationNo => Loc.Text("agents.stillOpeningConversationNo", "Still opening conversation — no action needed");

		public static string StopAndRemoveFrom => Loc.Text("agents.stopAndRemoveFrom", "Stop and remove from the dock");

		public static string StopTheAgentBefore => Loc.Text("agents.stopTheAgentBefore", "Stop the agent before archiving it.");

		public static string StopTheAgentBeforeArchivingIts => Loc.Text("agents.stopTheAgentBeforeArchivingIts", "Stop the agent before archiving its conversation.");

		public static string StoppedBeforeIFinished => Loc.Text("agents.stoppedBeforeIFinished", "Stopped before I finished");

		public static string StoppedBeforeItFinished => Loc.Text("agents.stoppedBeforeItFinished", "Stopped before it finished.");

		public static string StoppedByYou => Loc.Text("agents.stoppedByYou", "Stopped by you.");

		public static string SummarizeTodaysNotes => Loc.Text("agents.summarizeTodaysNotes", "Summarize today's notes");

		public static string TheAgentHarnessIsnt => Loc.Text("agents.theAgentHarnessIsnt", "The agent harness isn't set up in this build.");

		public static string TheAgentTookToo => Loc.Text("agents.theAgentTookToo", "The agent took too long to connect. Your message wasn’t sent. Please try again.");

		public static string TheConnectionIsStill => Loc.Text("agents.theConnectionIsStill", "The connection is still syncing. Reopen Integrations to refresh its status.");

		public static string TheHeyclickyAgentTask => Loc.Text("agents.theHeyclickyAgentTask", "The HeyClicky agent task was cancelled.");

		public static string TheNewVersionUpdates => Loc.Text("agents.theNewVersionUpdates", "The new version updates itself, so this is the last time you'll do this. Takes a few seconds.");

		public static string ThePreviousRunEnded => Loc.Text("agents.thePreviousRunEnded", "The previous run ended before its result was saved.");

		public static string TheServersModelWhat => Loc.Text("agents.theServersModelWhat", "The server's model, what everyone else runs on.");

		public static string TheSuggestionServiceReturned => Loc.Text("agents.theSuggestionServiceReturned", "The suggestion service returned an invalid response.");

		public static string ThisAgentCantTake => Loc.Text("agents.thisAgentCantTake", "This agent can't take a message right now. Send it again once it finishes.");

		public static string ThisAgentRunIs => Loc.Text("agents.thisAgentRunIs", "This agent run is no longer active.");

		public static string ThisJobIsStill => Loc.Text("agents.thisJobIsStill", "This job is still working on its current task.");

		public static string ThisOnesBigLet => Loc.Text("agents.thisOnesBigLet", "This one's big. Let it keep going?");

		public static string ThisTaskNeedsMore => Loc.Text("agents.thisTaskNeedsMore", "This task needs more effort than one agent message covers.");

		public static string ThisTaskRequiresExtra => Loc.Text("agents.thisTaskRequiresExtra", "This task requires extra effort");

		public static string TimedOut => Loc.Text("agents.timedOut", "Timed out");

		public static string TypeAnAnswer => Loc.Text("agents.typeAnAnswer", "Type an answer");

		public static string UntitledAgentThread => Loc.Text("agents.untitledAgentThread", "Untitled agent thread");

		public static string UseALocalMarkdown => Loc.Text("agents.useALocalMarkdown", "Use a local Markdown vault through HeyClicky's Obsidian skill. No Composio account required.");

		public static string Using => Loc.Text("agents.using", "Using: ");

		public static string ViewImagesAndPdfs => Loc.Text("agents.viewImagesAndPdfs", "View images and PDFs");

		public static string WaitingForAnotherAgent => Loc.Text("agents.waitingForAnotherAgent", "Waiting for another agent to finish…");

		public static string WaitingForTheAgents => Loc.Text("agents.waitingForTheAgents", "Waiting for the agent’s response…");

		public static string WaitingForYourAnswer => Loc.Text("agents.waitingForYourAnswer", "Waiting for your answer");

		public static string Work => Loc.Text("agents.work", "Work");

		public static string WorkingOnIt => Loc.Text("agents.workingOnIt", "Working on it…");

		public static string WriteTextFiles => Loc.Text("agents.writeTextFiles", "Write text files");

		public static string Writing => Loc.Text("agents.writing", "Writing…");

		public static string YouAllowedItTo => Loc.Text("agents.youAllowedItTo", "You allowed it to use your PC");

		public static string YouSaidNotNow => Loc.Text("agents.youSaidNotNow", "You said not now");

		public static string YouStoppedItBefore => Loc.Text("agents.youStoppedItBefore", "You stopped it before it finished.");

		public static string YourAppIsReady => Loc.Text("agents.yourAppIsReady", "Your app is ready to open.");

		public static string YourAudioIsReady => Loc.Text("agents.yourAudioIsReady", "Your audio is ready to open.");

		public static string YourDocIsReady => Loc.Text("agents.yourDocIsReady", "Your doc is ready to open.");

		public static string YourFile => Loc.Text("agents.yourFile", "Your file");

		public static string YourFileIsReady => Loc.Text("agents.yourFileIsReady", "Your file is ready to open.");

		public static string YourFolderIsReady => Loc.Text("agents.yourFolderIsReady", "Your folder is ready to open.");

		public static string YourHeyclickyAccountIs => Loc.Text("agents.yourHeyclickyAccountIs", "Your HeyClicky account is no longer connected.");

		public static string YourImageIsReady => Loc.Text("agents.yourImageIsReady", "Your image is ready to open.");

		public static string YourLinkIsReady => Loc.Text("agents.yourLinkIsReady", "Your link is ready");

		public static string YourPageIsReady => Loc.Text("agents.yourPageIsReady", "Your page is ready to open.");

		public static string YourPdfIsReady => Loc.Text("agents.yourPdfIsReady", "Your PDF is ready to open.");

		public static string YourSheetIsReady => Loc.Text("agents.yourSheetIsReady", "Your sheet is ready to open.");

		public static string YourSlidesAreReady => Loc.Text("agents.yourSlidesAreReady", "Your slides are ready to open.");

		public static string YourVideoIsReady => Loc.Text("agents.yourVideoIsReady", "Your video is ready to open.");

		public static string YoureOutOfAgent => Loc.Text("agents.youreOutOfAgent", "You're out of agent messages.");

		public static string Account(object? positionWithinApp)
		{
			return Loc.Text("agents.account", "Account {positionWithinApp}", ("positionWithinApp", positionWithinApp));
		}

		public static string At(object? time)
		{
			return Loc.Text("agents.at", "at {time}", ("time", time));
		}

		public static string Attempt(object? attempt)
		{
			return Loc.Text("agents.attempt", "Attempt {attempt}", ("attempt", attempt));
		}

		public static string Bytes(long b)
		{
			return Loc.Text("agents.bytes", "{b, plural, one {# byte} other {# bytes}}", ("b", b));
		}

		public static string CheckedFinishedAt(object? finishedAt)
		{
			return Loc.Text("agents.checkedFinishedAt", "Checked {finishedAt}", ("finishedAt", finishedAt));
		}

		public static string ClickToCancel(object? secondsRemaining)
		{
			return Loc.Text("agents.clickToCancel", "Click ✕ to cancel · {secondsRemaining}", ("secondsRemaining", secondsRemaining));
		}

		public static string DaysAgo(long d)
		{
			return Loc.Text("agents.daysAgo", "{d, plural, one {# day ago} other {# days ago}}", ("d", d));
		}

		public static string DaysAtTime(object? days, object? time)
		{
			return Loc.Text("agents.daysAtTime", "{days} at {time}", ("days", days), ("time", time));
		}

		public static string EditingPaths(object? paths)
		{
			return Loc.Text("agents.editingPaths", "Editing: {paths}", ("paths", paths));
		}

		public static string Every(object? scheduleExpr)
		{
			return Loc.Text("agents.every", "Every {scheduleExpr}", ("scheduleExpr", scheduleExpr));
		}

		public static string EveryAt(object? name, object? time)
		{
			return Loc.Text("agents.everyAt", "Every {name} at {time}", ("name", name), ("time", time));
		}

		public static string EveryDayAt(object? time)
		{
			return Loc.Text("agents.everyDayAt", "Every day at {time}", ("time", time));
		}

		public static string EveryWeekdayAt(object? time)
		{
			return Loc.Text("agents.everyWeekdayAt", "Every weekday at {time}", ("time", time));
		}

		public static string EveryWeekendAt(object? time)
		{
			return Loc.Text("agents.everyWeekendAt", "Every weekend at {time}", ("time", time));
		}

		public static string FilesAreReady(long count)
		{
			return Loc.Text("agents.filesAreReady", "{count, plural, one {# file is ready} other {# files are ready}}", ("count", count));
		}

		public static string FindingPattern(object? pattern)
		{
			return Loc.Text("agents.findingPattern", "Finding: {pattern}", ("pattern", pattern));
		}

		public static string HeyclickysAgentRunnerCouldnt(object? message)
		{
			return Loc.Text("agents.heyclickysAgentRunnerCouldnt", "HeyClicky's agent runner couldn't start, so this job didn't run. {message}", ("message", message));
		}

		public static string HoldAndTellMe(object? holdDescription)
		{
			return Loc.Text("agents.holdAndTellMe", "Hold {holdDescription} and tell me what to take off your plate.", ("holdDescription", holdDescription));
		}

		public static string HoursAgo(long h)
		{
			return Loc.Text("agents.hoursAgo", "{h, plural, one {# hour ago} other {# hours ago}}", ("h", h));
		}

		public static string ICouldntGetOnlineWhenWas(object? title)
		{
			return Loc.Text("agents.iCouldntGetOnlineWhenWas", "I couldn't get online when \"{title}\" was due, so I haven't started it yet. I'll run it as soon as the internet is back.", ("title", title));
		}

		public static string IsntAvailableInThis(object? displayName, object? displayName2)
		{
			return Loc.Text("agents.isntAvailableInThis", "{displayName} {displayName2} isn't available in this build.", ("displayName", displayName), ("displayName2", displayName2));
		}

		public static string JobsWorking(long workingCount)
		{
			return Loc.Text("agents.jobsWorking", "{workingCount, plural, one {# job working} other {# jobs working}}", ("workingCount", workingCount));
		}

		public static string Kb(object? b)
		{
			return Loc.Text("agents.kb", "{b} KB", ("b", b));
		}

		public static string LocalMarkdownVaultHeyclicky(object? value)
		{
			return Loc.Text("agents.localMarkdownVaultHeyclicky", "Local Markdown vault \"{value}\". HeyClicky adds the Obsidian skill to spawned agents.", ("value", value));
		}

		public static string MinutesAgo(long m)
		{
			return Loc.Text("agents.minutesAgo", "{m, plural, one {# minute ago} other {# minutes ago}}", ("m", m));
		}

		public static string NeedYou(long needsYouCount)
		{
			return Loc.Text("agents.needYou", "{needsYouCount, plural, one {# needs you} other {# need you}}", ("needsYouCount", needsYouCount));
		}

		public static string NeedsTheExtension(object? browserName)
		{
			return Loc.Text("agents.needsTheExtension", "Needs the {browserName} extension", ("browserName", browserName));
		}

		public static string Next(object? nextRunAt)
		{
			return Loc.Text("agents.next", "Next: {nextRunAt}", ("nextRunAt", nextRunAt));
		}

		public static string NextCheck(object? next)
		{
			return Loc.Text("agents.nextCheck", "next check {next}", ("next", next));
		}

		public static string OfSteps(object? doneCount, long count)
		{
			return Loc.Text("agents.ofSteps", "{count, plural, one {{doneCount} of # step} other {{doneCount} of # steps}}", ("doneCount", doneCount), ("count", count));
		}

		public static string OneStepOnYourMac(object? request)
		{
			return Loc.Text("agents.oneStepOnYourMac", "One step on your PC: {request}", ("request", request));
		}

		public static string ReadingUrl(object? url)
		{
			return Loc.Text("agents.readingUrl", "Reading: {url}", ("url", url));
		}

		public static string Reconnecting(object? attempt, object? maximum)
		{
			return Loc.Text("agents.reconnecting", "Reconnecting {attempt}/{maximum}...", ("attempt", attempt), ("maximum", maximum));
		}

		public static string RunningCommandDisplayCommand(object? displayCommand)
		{
			return Loc.Text("agents.runningCommandDisplayCommand", "Running command: {displayCommand}", ("displayCommand", displayCommand));
		}

		public static string RunningYourRoutine(object? title)
		{
			return Loc.Text("agents.runningYourRoutine", "Running your routine: {title}", ("title", title));
		}

		public static string RunningYourRoutineTitle(object? title, object? jobTitle)
		{
			return Loc.Text("agents.runningYourRoutineTitle", "Running your routine: {title} ({jobTitle})", ("title", title), ("jobTitle", jobTitle));
		}

		public static string SearchQuery(object? query)
		{
			return Loc.Text("agents.searchQuery", "Search: {query}", ("query", query));
		}

		public static string Started(object? startedAt)
		{
			return Loc.Text("agents.started", "Started {startedAt}", ("startedAt", startedAt));
		}

		public static string Starting(object? displayName)
		{
			return Loc.Text("agents.starting", "Starting {displayName}…", ("displayName", displayName));
		}

		public static string StartingSRoutine(object? clickyName, object? title)
		{
			return Loc.Text("agents.startingSRoutine", "Starting {clickyName}'s routine: {title}", ("clickyName", clickyName), ("title", title));
		}

		public static string TheSuggestionRequestFailed(object? statusCode)
		{
			return Loc.Text("agents.theSuggestionRequestFailed", "The suggestion request failed (HTTP {statusCode}).", ("statusCode", statusCode));
		}

		public static string ThisRunsInYour(object? browserName)
		{
			return Loc.Text("agents.thisRunsInYour", "This runs in your {browserName}. HeyClicky's extension goes in once, a couple of clicks.", ("browserName", browserName));
		}

		public static string To(object? to)
		{
			return Loc.Text("agents.to", "To {to}", ("to", to));
		}

		public static string UpgradeTheExtension(object? browserName)
		{
			return Loc.Text("agents.upgradeTheExtension", "Upgrade the {browserName} extension", ("browserName", browserName));
		}

		public static string UsingTool(object? tool)
		{
			return Loc.Text("agents.usingTool", "Using: {tool}", ("tool", tool));
		}

		public static string Yesterday(object? time)
		{
			return Loc.Text("agents.yesterday", "yesterday {time}", ("time", time));
		}

		public static string YourIsReady(object? value)
		{
			return Loc.Text("agents.yourIsReady", "Your {value} is ready", ("value", value));
		}

		public static string YourSiteLinkIs(object? site)
		{
			return Loc.Text("agents.yourSiteLinkIs", "Your {site} link is ready", ("site", site));
		}
	}

	public static class App
	{
		public static string ASkillFileHas => Loc.Text("app.aSkillFileHas", "A skill file has to be a Markdown (.md) file.");

		public static string ATinyAiBuddy => Loc.Text("app.aTinyAiBuddy", "A tiny AI buddy that lives on your PC.");

		public static string AddItToYour => Loc.Text("app.addItToYour", "Add it to your Dock");

		public static string Agent => Loc.Text("app.agent", "Agent");

		public static string AllGoodKeepMenubar => Loc.Text("app.allGoodKeepMenubar", "All good, keep menubar");

		public static string AllowAccessToThis => Loc.Text("app.allowAccessToThis", "Allow access to this file's folder");

		public static string ApproveThisTime => Loc.Text("app.approveThisTime", "Approve this time");

		public static string ApprovedGettingStarted => Loc.Text("app.approvedGettingStarted", "Approved — getting started");

		public static string ApprovedSavedForLater => Loc.Text("app.approvedSavedForLater", "Approved — saved for later");

		public static string ApprovedStartingShortly => Loc.Text("app.approvedStartingShortly", "Approved — starting shortly");

		public static string BouncyAndQuickOn => Loc.Text("app.bouncyAndQuickOn", "Bouncy and quick on its feet; great for momentum.");

		public static string CantConnectToThe => Loc.Text("app.cantConnectToThe", "can't connect to the server. is your internet working?");

		public static string CatMode => Loc.Text("app.catMode", "Cat Mode");

		public static string ChecksAfter6Am => Loc.Text("app.checksAfter6Am", "Checks after 6 am, noon and 6 pm while you're active.");

		public static string ChecksAfter6Am9Am => Loc.Text("app.checksAfter6Am9Am", "Checks after 6 am, 9 am, noon, 3 pm and 6 pm while you're active.");

		public static string ChecksOnceADay => Loc.Text("app.checksOnceADay", "Checks once a day after 6 am while you're active, even with suggestions waiting.");

		public static string CheerfulAndKindQuick => Loc.Text("app.cheerfulAndKindQuick", "Cheerful and kind; quick to encourage.");

		public static string ChooseYourLanguage => Loc.Text("app.chooseYourLanguage", "Choose your language");

		public static string CleanEdgesFastReads => Loc.Text("app.cleanEdgesFastReads", "Clean edges, fast reads, and no extra softness.");

		public static string ClickOneToBring => Loc.Text("app.clickOneToBring", "Click one to bring me to life. Choose wisely.");

		public static string Control => Loc.Text("app.control", "Control");

		public static string CoolIdeaBeenScreenshotting => Loc.Text("app.coolIdeaBeenScreenshotting", "Cool idea, been screenshotting and throwing images into Claude, this is the 10x version haha");

		public static string CouldNotLoadSuggestions => Loc.Text("app.couldNotLoadSuggestions", "Could not load suggestions. We’ll try again in a little while.");

		public static string CouldntCreateTheSkill => Loc.Text("app.couldntCreateTheSkill", "Couldn't create the skill.");

		public static string CouldntDeleteTheSkill => Loc.Text("app.couldntDeleteTheSkill", "Couldn't delete the skill.");

		public static string CouldntShareWithYour => Loc.Text("app.couldntShareWithYour", "Couldn't share with your team.");

		public static string CouldntStartSkillCreation => Loc.Text("app.couldntStartSkillCreation", "Couldn't start skill creation.");

		public static string CouldntSubmitForReview => Loc.Text("app.couldntSubmitForReview", "Couldn't submit for review.");

		public static string CouldntUnpublish => Loc.Text("app.couldntUnpublish", "Couldn't unpublish.");

		public static string CouldntUnshareFromYour => Loc.Text("app.couldntUnshareFromYour", "Couldn't unshare from your team.");

		public static string CouldntUpdateTheSkill => Loc.Text("app.couldntUpdateTheSkill", "Couldn't update the skill.");

		public static string DearLordBabyJesus => Loc.Text("app.dearLordBabyJesus", "dear lord baby jesus please hide this from all the ai grifters so they don't ruin it.");

		public static string Desktop => Loc.Text("app.desktop", "Desktop");

		public static string DontSendYet => Loc.Text("app.dontSendYet", "Don't send yet");

		public static string Downloads => Loc.Text("app.downloads", "Downloads");

		public static string DragToCaptureScreenshot => Loc.Text("app.dragToCaptureScreenshot", "Drag to capture screenshot  •  Esc or right-click to cancel");

		public static string DragToDiscoverVoices => Loc.Text("app.dragToDiscoverVoices", "Drag to discover voices, or use arrow keys to move between voices.");

		public static string EachStepIsA => Loc.Text("app.eachStepIsA", "Each step is a different HeyClicky voice.");

		public static string EarlierAgent => Loc.Text("app.earlierAgent", "Earlier Agent");

		public static string Escape => Loc.Text("app.escape", "Escape");

		public static string EvenKeeledAndComposed => Loc.Text("app.evenKeeledAndComposed", "Even-keeled and composed; nothing fazes it.");

		public static string FetchingLiveStockPrice => Loc.Text("app.fetchingLiveStockPrice", "fetching live stock price");

		public static string FindingImages => Loc.Text("app.findingImages", "finding images");

		public static string ForwardDelete => Loc.Text("app.forwardDelete", "Forward Delete");

		public static string FullOfFeelingLeans => Loc.Text("app.fullOfFeelingLeans", "Full of feeling; leans into every story.");

		public static string GiveMeAHome => Loc.Text("app.giveMeAHome", "Give me a home");

		public static string GoodMorning => Loc.Text("app.goodMorning", "good morning");

		public static string GoodMorningBeautifulTodays => Loc.Text("app.goodMorningBeautifulTodays", "good morning beautiful. today's gonna be a good one.");

		public static string GoodMorningHopeYou => Loc.Text("app.goodMorningHopeYou", "good morning. hope you slept like a rock.");

		public static string GoodMorningImAround => Loc.Text("app.goodMorningImAround", "good morning. i'm around if you need me.");

		public static string GoodMorningItsA => Loc.Text("app.goodMorningItsA", "good morning. it's a nice day to make something cool.");

		public static string GoodMorningTodaysTo => Loc.Text("app.goodMorningTodaysTo", "good morning! today's to-do list doesn't stand a chance.");

		public static string GptRealtime2Unlocks => Loc.Text("app.gptRealtime2Unlocks", "GPT Realtime 2 unlocks some real magic");

		public static string HeyThereYouAre => Loc.Text("app.heyThereYouAre", "hey, there you are. missed you.");

		public static string HeyclickyCantReadThis => Loc.Text("app.heyclickyCantReadThis", "HeyClicky can't read this document");

		public static string HeyclickyCompanionGuide => Loc.Text("app.heyclickyCompanionGuide", "HeyClicky companion guide");

		public static string HeyclickyCompanionPointer => Loc.Text("app.heyclickyCompanionPointer", "HeyClicky companion pointer");

		public static string HeyclickyCompanionStatus => Loc.Text("app.heyclickyCompanionStatus", "HeyClicky companion status");

		public static string HeyclickyStoppedBeforeThe => Loc.Text("app.heyclickyStoppedBeforeThe", "HeyClicky stopped before the agent task finished.");

		public static string HeyclickyWasResetBefore => Loc.Text("app.heyclickyWasResetBefore", "HeyClicky was reset before the request finished.");

		public static string HowdYouFindThis => Loc.Text("app.howdYouFindThis", "How’d you find this?");

		public static string ICouldntCheckFor => Loc.Text("app.iCouldntCheckFor", "i couldn't check for updates just now. try again in a bit.");

		public static string ILiveInYour => Loc.Text("app.iLiveInYour", "I live in your notch now.");

		public static string IWillTellMy => Loc.Text("app.iWillTellMy", "i will tell my kids that farza built this in a cave with a box of scraps");

		public static string IfYouHaveToo => Loc.Text("app.ifYouHaveToo", "If you have too many things in the menubar, you won't see HeyClicky. You can add it to your Dock if your menubar is too crowded.");

		public static string InstallUpdateRelaunch => Loc.Text("app.installUpdateRelaunch", "Install Update & Relaunch");

		public static string KeysTappedTwice => Loc.Text("app.keysTappedTwice", "×2");

		public static string LightAndSparklyLifts => Loc.Text("app.lightAndSparklyLifts", "Light and sparkly; lifts the room.");

		public static string LiterallyLearningDavinciResolve => Loc.Text("app.literallyLearningDavinciResolve", "literally learning davinci resolve right now \ud83d\udc40, this looks awesome");

		public static string MeasuredAndClearSounds => Loc.Text("app.measuredAndClearSounds", "Measured and clear; sounds like it knows the answer.");

		public static string MorningBreakfastFirstGreatness => Loc.Text("app.morningBreakfastFirstGreatness", "morning! breakfast first, greatness second.");

		public static string MorningDrinkAGlass => Loc.Text("app.morningDrinkAGlass", "morning! drink a glass of water before anything else.");

		public static string MorningFreshDayClean => Loc.Text("app.morningFreshDayClean", "morning. fresh day, clean slate.");

		public static string MorningGoGrabSome => Loc.Text("app.morningGoGrabSome", "morning! go grab some coffee, i'll be here.");

		public static string MorningNoRushToday => Loc.Text("app.morningNoRushToday", "morning! no rush today, we ease into it.");

		public static string MorningOneThingAt => Loc.Text("app.morningOneThingAt", "morning. one thing at a time today. we got this.");

		public static string MorningSmallWinsToday => Loc.Text("app.morningSmallWinsToday", "morning! small wins today. they add up.");

		public static string MorningTheSunsUp => Loc.Text("app.morningTheSunsUp", "morning! the sun's up and so are we.");

		public static string MorningWhateverTodayBrings => Loc.Text("app.morningWhateverTodayBrings", "morning! whatever today brings, we got it.");

		public static string MyNewFavoriteOnboarding => Loc.Text("app.myNewFavoriteOnboarding", "My new favorite onboarding experience. So unique and engaging.");

		public static string N3TimesADay => Loc.Text("app.n3TimesADay", "3 times a day");

		public static string N5TimesADay => Loc.Text("app.n5TimesADay", "5 times a day");

		public static string NewSkill => Loc.Text("app.newSkill", "New skill");

		public static string NextPhoto => Loc.Text("app.nextPhoto", "next photo");

		public static string NextUpSignUp => Loc.Text("app.nextUpSignUp", "Next up, sign up to make sure we don't lose your setup.");

		public static string NoVoiceSelected => Loc.Text("app.noVoiceSelected", "No voice selected");

		public static string OkayIllLeaveThat => Loc.Text("app.okayIllLeaveThat", "Okay, I'll leave that step to you. The job finishes without it.");

		public static string OkaySeeYou3 => Loc.Text("app.okaySeeYou3", "okay see you <3");

		public static string OnceADay => Loc.Text("app.onceADay", "Once a day");

		public static string Option => Loc.Text("app.option", "Option");

		public static string PickAColor => Loc.Text("app.pickAColor", "Pick a color");

		public static string PickAnActionBelow => Loc.Text("app.pickAnActionBelow", "Pick an action below  •  Esc or right-click to cancel");

		public static string PowerMeUp => Loc.Text("app.powerMeUp", "Power me up");

		public static string PreviousPhoto => Loc.Text("app.previousPhoto", "previous photo");

		public static string PullingUpPlaces => Loc.Text("app.pullingUpPlaces", "pulling up places");

		public static string ReadyToResume => Loc.Text("app.readyToResume", "Ready to resume");

		public static string ReportABug => Loc.Text("app.reportABug", "Report a Bug…");

		public static string RequestAFeature => Loc.Text("app.requestAFeature", "Request a Feature…");

		public static string ResumeTheEarlierApproved => Loc.Text("app.resumeTheEarlierApproved", "Resume the earlier approved task first");

		public static string Return => Loc.Text("app.return", "Return");

		public static string ScrollLeft => Loc.Text("app.scrollLeft", "scroll left");

		public static string ScrollRight => Loc.Text("app.scrollRight", "scroll right");

		public static string SearchingTheWeb => Loc.Text("app.searchingTheWeb", "searching the web");

		public static string SelectAndPreviewThis => Loc.Text("app.selectAndPreviewThis", "Select and preview this voice");

		public static string SendWithText => Loc.Text("app.sendWithText", "Send with text");

		public static string SendWithVoice => Loc.Text("app.sendWithVoice", "Send with voice");

		public static string ShortcutsUseOnlyAnd => Loc.Text("app.shortcutsUseOnlyAnd", "Shortcuts use only ⌃ ⌥ ⌘ ⇧ and fn, not letters. Hold the keys you want, then let go.");

		public static string SignInToCreate => Loc.Text("app.signInToCreate", "Sign in to create a skill.");

		public static string SignInToDelete => Loc.Text("app.signInToDelete", "Sign in to delete this skill.");

		public static string SignInToEdit => Loc.Text("app.signInToEdit", "Sign in to edit this skill.");

		public static string SignInToPublish => Loc.Text("app.signInToPublish", "Sign in to publish.");

		public static string SignInToShare => Loc.Text("app.signInToShare", "Sign in to share with your team.");

		public static string SignInToUnpublish => Loc.Text("app.signInToUnpublish", "Sign in to unpublish.");

		public static string SignInToUnshare => Loc.Text("app.signInToUnshare", "Sign in to unshare from your team.");

		public static string SoftSpokenAndKind => Loc.Text("app.softSpokenAndKind", "Soft-spoken and kind; calming on a busy day.");

		public static string SometimesHeyclickyGetsLost => Loc.Text("app.sometimesHeyclickyGetsLost", "Sometimes HeyClicky gets lost");

		public static string Space => Loc.Text("app.space", "Space");

		public static string StartClickying => Loc.Text("app.startClickying", "Start Clickying");

		public static string StartsAfterTheEarlier => Loc.Text("app.startsAfterTheEarlier", "Starts after the earlier approved task");

		public static string StoppedThisDidntCount => Loc.Text("app.stoppedThisDidntCount", "Stopped. This didn't count toward your agent messages because you stopped it before it really got to work.");

		public static string SunnyAndNaturalA => Loc.Text("app.sunnyAndNaturalA", "Sunny and natural; a great all-rounder.");

		public static string Tab => Loc.Text("app.tab", "Tab");

		public static string ThanksForSharingIll => Loc.Text("app.thanksForSharingIll", "Thanks for sharing. I'll get things ready while you finish the tour.");

		public static string ThatRegionIsOutside => Loc.Text("app.thatRegionIsOutside", "That region is outside the screen");

		public static string ThatSkillFileCouldnt => Loc.Text("app.thatSkillFileCouldnt", "That skill file couldn't be read.");

		public static string ThatSkillFileHas => Loc.Text("app.thatSkillFileHas", "That skill file has no content.");

		public static string TheFamiliarMiddleWarm => Loc.Text("app.theFamiliarMiddleWarm", "The familiar middle: warm, clear, and easy.");

		public static string Trending => Loc.Text("app.trending", "Trending");

		public static string TryItOutHover => Loc.Text("app.tryItOutHover", "Try it out! Hover your Mac's notch up top and you'll see me in my new home.");

		public static string VoiceDiscoveryMap => Loc.Text("app.voiceDiscoveryMap", "Voice discovery map");

		public static string VoiceSlider => Loc.Text("app.voiceSlider", "Voice slider");

		public static string WelcomeToHeyclicky => Loc.Text("app.welcomeToHeyclicky", "Welcome to HeyClicky.");

		public static string WereATinyTeam => Loc.Text("app.wereATinyTeam", "We're a tiny team, and knowing where you heard about us helps a ton.");

		public static string WevePreSelectedGood => Loc.Text("app.wevePreSelectedGood", "We've pre-selected good first choices. Add more if you need custom HeyClicky skills.");

		public static string WhatShouldHeyclickyBe => Loc.Text("app.whatShouldHeyclickyBe", "What should HeyClicky be good at?");

		public static string WheredYouHearAbout => Loc.Text("app.wheredYouHearAbout", "Where'd you hear about us? (optional)");

		public static string WildNewHeyclickyDemo => Loc.Text("app.wildNewHeyclickyDemo", "Wild new @heyclicky demo just dropped \ud83d\udc40");

		public static string YoGoodMorningGlad => Loc.Text("app.yoGoodMorningGlad", "yo good morning. glad you're here.");

		public static string YoMorningHappyTo => Loc.Text("app.yoMorningHappyTo", "yo, morning. happy to see you.");

		public static string YoYouMadeIt => Loc.Text("app.yoYouMadeIt", "yo, you made it. the day officially started.");

		public static string YouCanChangeThis => Loc.Text("app.youCanChangeThis", "You can change this later in Settings.");

		public static string YourHeyclickyAccountWas => Loc.Text("app.yourHeyclickyAccountWas", "Your HeyClicky account was disconnected before the request finished.");

		public static string YoureAllSet => Loc.Text("app.youreAllSet", "You're all set!");

		public static string YoureUpToDate => Loc.Text("app.youreUpToDate", "you're up to date.");

		public static string AddFilesFromYour(object? place)
		{
			return Loc.Text("app.addFilesFromYour", "Add files from your PC to {place}?", ("place", place));
		}

		public static string AllowAccessToYour(object? value)
		{
			return Loc.Text("app.allowAccessToYour", "Allow access to your {value} folder", ("value", value));
		}

		public static string DoubleTapToType(object? modifierLabel)
		{
			return Loc.Text("app.doubleTapToType", "double-tap {modifierLabel} to type instead", ("modifierLabel", modifierLabel));
		}

		public static string ErrorPlzRestartMe(object? email)
		{
			return Loc.Text("app.errorPlzRestartMe", "error, plz restart me. if still broken, send email to {email} very srry!", ("email", email));
		}

		public static string HeyIm(object? name)
		{
			return Loc.Text("app.heyIm", "Hey! I'm {name}.", ("name", name));
		}

		public static string HeyImYour(object? name, object? role)
		{
			return Loc.Text("app.heyImYour", "Hey! I'm {name}, your {role}.", ("name", name), ("role", role));
		}

		public static string HiThereImIm(object? clickyName)
		{
			return Loc.Text("app.hiThereImIm", "Hi there, I'm {clickyName}. I'm very happy you summoned me into your world <3", ("clickyName", clickyName));
		}

		public static string HmmICouldntFinish(object? displayName)
		{
			return Loc.Text("app.hmmICouldntFinish", "hmm, i couldn't finish researching {displayName}. open the skills panel to take a look.", ("displayName", displayName));
		}

		public static string HoldAndJustStart(object? shortcutDescription, object? textModeHint)
		{
			return Loc.Text("app.holdAndJustStart", "hold {shortcutDescription} and just start talking to me! or {textModeHint}.", ("shortcutDescription", shortcutDescription), ("textModeHint", textModeHint));
		}

		public static string IOrganizedYourPast(long count, object? namesText)
		{
			return Loc.Text("app.iOrganizedYourPast", "{count, plural, =1 {i turned your past agent work into a clicky: {namesText}. it's on your home now.} other {i organized your past agent work into # clickys: {namesText}. they're on your home now.}}", ("count", count), ("namesText", namesText));
		}

		public static string IntroJobWhatDo(object? intro, object? job)
		{
			return Loc.Text("app.introJobWhatDo", "{intro} {job}. What do you want to do?", ("intro", intro), ("job", job));
		}

		public static string IsAskingToAdd(object? who)
		{
			return Loc.Text("app.isAskingToAdd", "{who} is asking to add files from your PC. A yes covers this turn.", ("who", who));
		}

		public static string Key(object? keyCode)
		{
			return Loc.Text("app.key", "Key #{keyCode}", ("keyCode", keyCode));
		}

		public static string PressToTypeInstead(object? displayDescription)
		{
			return Loc.Text("app.pressToTypeInstead", "press {displayDescription} to type instead", ("displayDescription", displayDescription));
		}

		public static string PressedTwice(object? displayDescription)
		{
			return Loc.Text("app.pressedTwice", "{displayDescription}, pressed twice", ("displayDescription", displayDescription));
		}

		public static string Reviews(long ratingCount)
		{
			return Loc.Text("app.reviews", "({ratingCount, plural, one {# review} other {# reviews}})", ("ratingCount", ratingCount));
		}

		public static string Sent(object? targetAppDisplayName)
		{
			return Loc.Text("app.sent", "sent → {targetAppDisplayName}", ("targetAppDisplayName", targetAppDisplayName));
		}

		public static string StartsAfterSCurrent(object? clickyName)
		{
			return Loc.Text("app.startsAfterSCurrent", "Starts after {clickyName}’s current task", ("clickyName", clickyName));
		}

		public static string SumAverageCount(object? sum, object? average, object? filledCount)
		{
			return Loc.Text("app.sumAverageCount", "Sum: {sum}   Average: {average}   Count: {filledCount}", ("sum", sum), ("average", average), ("filledCount", filledCount));
		}

		public static string VoicePicker(object? displayName)
		{
			return Loc.Text("app.voicePicker", "{displayName} voice picker", ("displayName", displayName));
		}

		public static string VoiceTraits(object? traits)
		{
			return Loc.Text("app.voiceTraits", "Voice traits: {traits}", ("traits", traits));
		}

		public static string WhatDoYouWant(object? intro)
		{
			return Loc.Text("app.whatDoYouWant", "{intro} What do you want to do?", ("intro", intro));
		}

		public static string WtfImOutOf(object? email)
		{
			return Loc.Text("app.wtfImOutOf", "wtf im out of credits. plz update me there's an update available or send email to {email} to bring me back to life", ("email", email));
		}

		public static string YourSkillIsReady(object? displayName)
		{
			return Loc.Text("app.yourSkillIsReady", "your {displayName} skill is ready! open the skills panel to check it out.", ("displayName", displayName));
		}

		public static string YoureUpToDateVersionIs(object? value)
		{
			return Loc.Text("app.youreUpToDateVersionIs", "you're up to date, version {value} is the newest.", ("value", value));
		}
	}

	public static class Billing
	{
		public static string AFewTimesA => Loc.Text("billing.aFewTimesA", "A few times a day");

		public static string AFewTimesADay => Loc.Text("billing.aFewTimesADay", "a few times a day");

		public static string AFewTimesAMonth => Loc.Text("billing.aFewTimesAMonth", "A few times a month");

		public static string AFewTimesAMonth2 => Loc.Text("billing.aFewTimesAMonth2", "a few times a month");

		public static string ANetworkProblemReaching => Loc.Text("billing.aNetworkProblemReaching", "a network problem reaching our servers");

		public static string ASetNumberEach => Loc.Text("billing.aSetNumberEach", "A set number each month");

		public static string Active => Loc.Text("billing.active", "Active");

		public static string AddYourNameAnd => Loc.Text("billing.addYourNameAnd", "Add your name and address for your invoices.");

		public static string Address => Loc.Text("billing.address", "Address");

		public static string AgentsForQuickResearch => Loc.Text("billing.agentsForQuickResearch", "Agents for quick research and writing");

		public static string AgentsThatResearchWrite => Loc.Text("billing.agentsThatResearchWrite", "Agents that research, write and build");

		public static string AllTheWayTo => Loc.Text("billing.allTheWayTo", "All the way to done");

		public static string AlwaysFree => Loc.Text("billing.alwaysFree", "Always free");

		public static string AnswersAboutYourScreen => Loc.Text("billing.answersAboutYourScreen", "Answers about your screen");

		public static string AnythingYouDontUseDoesnt => Loc.Text("billing.anythingYouDontUseDoesnt", "Anything you don't use doesn't carry over. Your plan and price stay the same.");

		public static string AnythingYouWriteGoes => Loc.Text("billing.anythingYouWriteGoes", "Anything you write goes straight to the team.");

		public static string ApartmentSuiteOptional => Loc.Text("billing.apartmentSuiteOptional", "Apartment, suite (optional)");

		public static string BackAtMidnight => Loc.Text("billing.backAtMidnight", "Back at midnight");

		public static string BackNextMonth => Loc.Text("billing.backNextMonth", "Back next month");

		public static string BackTo0Right => Loc.Text("billing.backTo0Right", "Back to 0% right away");

		public static string BackTo0RightAwayOnly => Loc.Text("billing.backTo0RightAwayOnly", "Back to 0% right away. Only for this month, and your plan and price stay the same.");

		public static string BackToBilling => Loc.Text("billing.backToBilling", "Back to Billing");

		public static string BackToHeyclicky => Loc.Text("billing.backToHeyclicky", "Back to HeyClicky");

		public static string BackToPlans => Loc.Text("billing.backToPlans", "Back to plans");

		public static string BeforeYouSwitchTry => Loc.Text("billing.beforeYouSwitchTry", "Before you switch, try Pro?");

		public static string BigProjectsDayAfter => Loc.Text("billing.bigProjectsDayAfter", "Big projects, day after day");

		public static string BilledAnnually192 => Loc.Text("billing.billedAnnually192", "billed annually ($192)");

		public static string BilledAnnually960 => Loc.Text("billing.billedAnnually960", "billed annually ($960)");

		public static string BilledEveryMonth => Loc.Text("billing.billedEveryMonth", "Billed every month.");

		public static string BilledMonthly2 => Loc.Text("billing.billedMonthly2", "Billed monthly.");

		public static string BilledOnceAYear => Loc.Text("billing.billedOnceAYear", "Billed once a year.");

		public static string BilledYearly => Loc.Text("billing.billedYearly", "Billed yearly");

		public static string BillingDidntLoad => Loc.Text("billing.billingDidntLoad", "Hmm, your billing didn't load");

		public static string BillingInformationSaved => Loc.Text("billing.billingInformationSaved", "Billing information saved.");

		public static string BillingOpensInYour => Loc.Text("billing.billingOpensInYour", "Billing opens in your browser for now.");

		public static string CancelAnytime => Loc.Text("billing.cancelAnytime", "Cancel anytime.");

		public static string CancelPlan => Loc.Text("billing.cancelPlan", "Cancel plan");

		public static string Cancellation => Loc.Text("billing.cancellation", "Cancellation");

		public static string Cancelling => Loc.Text("billing.cancelling", "Cancelling…");

		public static string ChangePlan => Loc.Text("billing.changePlan", "Change plan");

		public static string ChangeYourPlan => Loc.Text("billing.changeYourPlan", "Change your plan.");

		public static string ChangesTakeEffectRight => Loc.Text("billing.changesTakeEffectRight", "Changes take effect right away. Moving up charges the difference for the rest of this period; moving down turns what's left into credit for your next bills.");

		public static string CheckYourConnectionThen => Loc.Text("billing.checkYourConnectionThen", "Check your internet connection, then try again. Your plan is fine either way.");

		public static string ChooseYourFighter => Loc.Text("billing.chooseYourFighter", "Choose your fighter.");

		public static string City => Loc.Text("billing.city", "City");

		public static string ComparePlans => Loc.Text("billing.comparePlans", "Compare plans");

		public static string ComparePlansHidden => Loc.Text("billing.comparePlansHidden", "Compare plans, hidden");

		public static string ComparePlansShown => Loc.Text("billing.comparePlansShown", "Compare plans, shown");

		public static string ConfirmThePaymentIn => Loc.Text("billing.confirmThePaymentIn", "Confirm the payment in your browser. Your plan changes once it's paid.");

		public static string CopyInviteLink => Loc.Text("billing.copyInviteLink", "Copy invite link");

		public static string CouldntLoadYourBilling => Loc.Text("billing.couldntLoadYourBilling", "Couldn't load your billing. Try again.");

		public static string CouldntOpenTheCancel => Loc.Text("billing.couldntOpenTheCancel", "Couldn't open the cancel step. Try again.");

		public static string Country2LettersLike => Loc.Text("billing.country2LettersLike", "Country (2 letters, like US)");

		public static string CreditForYourNext => Loc.Text("billing.creditForYourNext", "Credit for your next bills");

		public static string CustomConnectorsMcp => Loc.Text("billing.customConnectorsMcp", "Custom connectors (MCP)");

		public static string DictationInAnyApp => Loc.Text("billing.dictationInAnyApp", "Dictation in any app");

		public static string DoesItForYou => Loc.Text("billing.doesItForYou", "Does it for you");

		public static string DownloadPdf => Loc.Text("billing.downloadPdf", "Download PDF");

		public static string DrawingsWhenYouNeedOne => Loc.Text("billing.drawingsWhenYouNeedOne", "Drawings when you need one");

		public static string DrawingsWheneverYouAsk => Loc.Text("billing.drawingsWheneverYouAsk", "Drawings whenever you ask");

		public static string DrawnExplanationsOnYour => Loc.Text("billing.drawnExplanationsOnYour", "Drawn explanations on your screen");

		public static string DrivesYourComputerForQuickJobs => Loc.Text("billing.drivesYourComputerForQuickJobs", "Drives your PC for quick jobs");

		public static string Due2 => Loc.Text("billing.due2", "Due");

		public static string DueToday => Loc.Text("billing.dueToday", "Due today");

		public static string EGItKept => Loc.Text("billing.eGItKept", "e.g. \"It kept losing my Gmail connection\"");

		public static string EmailOpened => Loc.Text("billing.emailOpened", "Email opened.");

		public static string EmailTheTeam => Loc.Text("billing.emailTheTeam", "Email the team");

		public static string EmailUsForMore => Loc.Text("billing.emailUsForMore", "Email us for more");

		public static string EveryDrawingKeptIn => Loc.Text("billing.everyDrawingKeptIn", "Every drawing kept in your chat to replay");

		public static string EverydayTasks => Loc.Text("billing.everydayTasks", "Everyday tasks");

		public static string EverythingInFreePlus => Loc.Text("billing.everythingInFreePlus", "Everything in Free, plus:");

		public static string EverythingInMiniPlus => Loc.Text("billing.everythingInMiniPlus", "Everything in Mini, plus:");

		public static string EverythingInProPlus => Loc.Text("billing.everythingInProPlus", "Everything in Pro, plus:");

		public static string FarzaAndTeamRead => Loc.Text("billing.farzaAndTeamRead", "Farza and team read every one of these.");

		public static string FarzaAndTeamWill => Loc.Text("billing.farzaAndTeamWill", "Farza and team will reply by email within a day. Your plan stays as it is.");

		public static string FinishTheResetIn => Loc.Text("billing.finishTheResetIn", "Finish the reset in your browser.");

		public static string ForEachFriendWho => Loc.Text("billing.forEachFriendWho", "For each friend who starts using HeyClicky.");

		public static string ForEverydayWork => Loc.Text("billing.forEverydayWork", "For everyday work");

		public static string ForGettingStarted => Loc.Text("billing.forGettingStarted", "For getting started");

		public static string ForPeopleWith47 => Loc.Text("billing.forPeopleWith47", "For people with 47 tabs open");

		public static string FreeCreditsThisMonth => Loc.Text("billing.freeCreditsThisMonth", "FREE CREDITS THIS MONTH");

		public static string FreeForEveryone => Loc.Text("billing.freeForEveryone", "Free for everyone");

		public static string FreeFromYourInvite => Loc.Text("billing.freeFromYourInvite", "Free, from your invite");

		public static string FreePlan => Loc.Text("billing.freePlan", "Free plan");

		public static string FreeProTag => Loc.Text("billing.freeProTag", "FREE PRO");

		public static string FreeResetsDailyPaid => Loc.Text("billing.freeResetsDailyPaid", "Free resets daily, paid plans monthly.");

		public static string FromOneMonthlyAllowance => Loc.Text("billing.fromOneMonthlyAllowance", "From one monthly allowance");

		public static string FromTheSameAllowance => Loc.Text("billing.fromTheSameAllowance", "From the same allowance, no fixed count");

		public static string Get25xThe => Loc.Text("billing.get25xThe", "Get 2.5x the usage with HeyClicky Pro, or wait until it resets.");

		public static string GetAMonthOf => Loc.Text("billing.getAMonthOf", "Get a month of Pro free");

		public static string GetHeyclickyMax => Loc.Text("billing.getHeyclickyMax", "Get HeyClicky Max");

		public static string GetHeyclickyMini => Loc.Text("billing.getHeyclickyMini", "Get HeyClicky Mini");

		public static string GetHeyclickyPro => Loc.Text("billing.getHeyclickyPro", "Get HeyClicky Pro");

		public static string GetMoreVoiceAgents => Loc.Text("billing.getMoreVoiceAgents", "Get more voice, agents and dictation every month with HeyClicky Pro.");

		public static string GettingYourLink => Loc.Text("billing.gettingYourLink", "Getting your link…");

		public static string GladYoureStaying => Loc.Text("billing.gladYoureStaying", "Glad you're staying.");

		public static string GmailDocsCalendarAnd => Loc.Text("billing.gmailDocsCalendarAnd", "Gmail, Docs, Calendar and more");

		public static string Half => Loc.Text("billing.half", "Half");

		public static string HalfPriceItIs => Loc.Text("billing.halfPriceItIs", "Half price it is.");

		public static string HelpWithTheEveryday => Loc.Text("billing.helpWithTheEveryday", "Help with the everyday stuff");

		public static string HeyclickyDrivesYourMac => Loc.Text("billing.heyclickyDrivesYourMac", "HeyClicky drives your PC");

		public static string HeyclickyMax => Loc.Text("billing.heyclickyMax", "HeyClicky Max");

		public static string HeyclickyPro => Loc.Text("billing.heyclickyPro", "HeyClicky Pro");

		public static string HiImHere => Loc.Text("billing.hiImHere", "(・ω・)ノ hi, i'm here!");

		public static string Hidden => Loc.Text("billing.hidden", "Hidden");

		public static string HowMuchYouCan => Loc.Text("billing.howMuchYouCan", "How much you can use");

		public static string IAmOutOf => Loc.Text("billing.iAmOutOf", "I am out of juice.");

		public static string IAmOutOfPower => Loc.Text("billing.iAmOutOfPower", "I am out of power.");

		public static string IfYouEverRun => Loc.Text("billing.ifYouEverRun", "If you ever run out, email us and we'll sort it out.");

		public static string IfYouRunOut => Loc.Text("billing.ifYouRunOut", "If you run out, you can buy a reset or move to Max.");

		public static string ImOutOfJuiceForToday => Loc.Text("billing.imOutOfJuiceForToday", "I'm out of juice for today.");

		public static string ImOutOfUsageForThisMonth => Loc.Text("billing.imOutOfUsageForThisMonth", "I'm out of usage for this month.");

		public static string Invoices => Loc.Text("billing.invoices", "Invoices");

		public static string ItCountsOnceYour => Loc.Text("billing.itCountsOnceYour", "It counts once your friend sends their first message, from their own computer.");

		public static string ItSeemsLikeYou => Loc.Text("billing.itSeemsLikeYou", "it seems like you got logged out. can you log in again for me and try again?");

		public static string Joined => Loc.Text("billing.joined", "Joined ");

		public static string KeepEverythingYouveSet => Loc.Text("billing.keepEverythingYouveSet", "Keep everything you've set up and pay a fifth of the price.");

		public static string KeepHeyclickyForLess => Loc.Text("billing.keepHeyclickyForLess", "Keep HeyClicky for less. Your chats, agents, apps and routines stay, with less usage each month than Pro.");

		public static string KeepMyPlan => Loc.Text("billing.keepMyPlan", "Keep my plan");

		public static string KeepMyPlanAfter => Loc.Text("billing.keepMyPlanAfter", "Keep my plan after all");

		public static string KeepYourAgentsAnd => Loc.Text("billing.keepYourAgentsAnd", "Keep your agents and routines running for a fifth of the price.");

		public static string Legacy => Loc.Text("billing.legacy", "Legacy");

		public static string LetsGetYouMore => Loc.Text("billing.letsGetYouMore", "Let's get you more.");

		public static string LetsGoMiniIll => Loc.Text("billing.letsGoMiniIll", "(\uff3e▽\uff3e) let's go mini! i'll be right here when you're done.");

		public static string LetsGoProIll => Loc.Text("billing.letsGoProIll", "(\uff3e▽\uff3e) let's go pro! i'll be right here when you're done.");

		public static string LikeAFriendWho => Loc.Text("billing.likeAFriendWho", "Like a friend who can help with anything");

		public static string Limited => Loc.Text("billing.limited", "Limited");

		public static string LimitedEachMonth => Loc.Text("billing.limitedEachMonth", "Limited each month");

		public static string LimitedEveryDay => Loc.Text("billing.limitedEveryDay", "Limited, every day");

		public static string LimitedEveryMonth => Loc.Text("billing.limitedEveryMonth", "Limited, every month");

		public static string LimitedUsageEveryDay => Loc.Text("billing.limitedUsageEveryDay", "Limited usage every day");

		public static string LimitedUsageEveryMonth => Loc.Text("billing.limitedUsageEveryMonth", "Limited usage every month");

		public static string LoadingYourBilling => Loc.Text("billing.loadingYourBilling", "Loading your billing…");

		public static string ManageYourPlanOn => Loc.Text("billing.manageYourPlanOn", "Manage your plan on Stripe");

		public static string Max => Loc.Text("billing.max", "Max");

		public static string MaxIsOurBiggest => Loc.Text("billing.maxIsOurBiggest", "Max is our biggest plan, so tell us how much you need and we'll sort it out.");

		public static string MaybeLater => Loc.Text("billing.maybeLater", "Maybe later");

		public static string Mini => Loc.Text("billing.mini", "Mini");

		public static string Monthly => Loc.Text("billing.monthly", "Monthly");

		public static string MonthlyOrYearly => Loc.Text("billing.monthlyOrYearly", "Monthly or yearly");

		public static string MonthlyUsage => Loc.Text("billing.monthlyUsage", "Monthly usage");

		public static string MoreOfEverythingInPro => Loc.Text("billing.moreOfEverythingInPro", "More of everything in Pro");

		public static string MoreUsageThanFree => Loc.Text("billing.moreUsageThanFree", "More usage than Free");

		public static string MoreVoiceAgentsAnd => Loc.Text("billing.moreVoiceAgentsAnd", "More voice, agents and dictation every month.");

		public static string MostPopular => Loc.Text("billing.mostPopular", "MOST POPULAR");

		public static string MoveToMaxOr => Loc.Text("billing.moveToMaxOr", "Move to Max, or a reset");

		public static string MoveToMini => Loc.Text("billing.moveToMini", "Move to Mini");

		public static string MoveToMiniInstead => Loc.Text("billing.moveToMiniInstead", "Move to Mini instead?");

		public static string MoveToPro => Loc.Text("billing.moveToPro", "Move to Pro");

		public static string MoveToProInstead => Loc.Text("billing.moveToProInstead", "Move to Pro instead?");

		public static string MoveToTheNew => Loc.Text("billing.moveToTheNew", "Move to the new plan now instead of on your next billing date");

		public static string N100Mo => Loc.Text("billing.n100Mo", "$100/mo");

		public static string N16Mo => Loc.Text("billing.n16Mo", "$16/mo");

		public static string N1MonthOfPro => Loc.Text("billing.n1MonthOfPro", "1 month of Pro");

		public static string N20Mo => Loc.Text("billing.n20Mo", "$20/mo");

		public static string N25xTheUsage => Loc.Text("billing.n25xTheUsage", "2.5x the usage of Mini, every month.");

		public static string N5xMoreUsageThan => Loc.Text("billing.n5xMoreUsageThan", "5x more usage than Pro");

		public static string N5xTheUsageOf => Loc.Text("billing.n5xTheUsageOf", "5x the usage of Pro, every month.");

		public static string N80Mo => Loc.Text("billing.n80Mo", "$80/mo");

		public static string N8Mo => Loc.Text("billing.n8Mo", "$8/mo");

		public static string NeedMoreEmailUs => Loc.Text("billing.needMoreEmailUs", "Need more? Email us");

		public static string NewPlan => Loc.Text("billing.newPlan", "New plan");

		public static string NextMonth => Loc.Text("billing.nextMonth", "next month");

		public static string NoBillingDetailsYet => Loc.Text("billing.noBillingDetailsYet", "No billing details yet");

		public static string NoChargeWhileIts => Loc.Text("billing.noChargeWhileIts", "No charge while it's paused. You're on Free until it starts again, with everything saved.");

		public static string NoChargeWhileItsPausedYour => Loc.Text("billing.noChargeWhileItsPausedYour", "No charge while it's paused. Your chats, agents and routines stay right where they are, and you keep Free's daily credits.");

		public static string NoPaymentMethodOn => Loc.Text("billing.noPaymentMethodOn", "No payment method on file");

		public static string NoWorriesNothingWasChargedIm => Loc.Text("billing.noWorriesNothingWasChargedIm", "( \u02d8▽\u02d8) no worries, nothing was charged. i'm here whenever you're ready.");

		public static string NotANewPlan => Loc.Text("billing.notANewPlan", "Not a new plan. You stay on Pro, and your monthly price doesn't change.");

		public static string NotReadyToPay => Loc.Text("billing.notReadyToPay", "Not ready to pay? Invite a friend. When they start using HeyClicky, you get a month of Pro.");

		public static string NothingIsDueToday => Loc.Text("billing.nothingIsDueToday", "Nothing is due today.");

		public static string OLetsGoMax => Loc.Text("billing.oLetsGoMax", "＼(^o^)／ let's go max! i'll be right here when you're done.");

		public static string OWelcomeToMax => Loc.Text("billing.oWelcomeToMax", "＼(^o^)／ welcome to max! thank you for making me extra powerful.");

		public static string OnYourScreen => Loc.Text("billing.onYourScreen", "On your screen");

		public static string Once => Loc.Text("billing.once", "once");

		public static string OnceItsPaidThis => Loc.Text("billing.onceItsPaidThis", "Once it's paid, this month starts over at 0%. Your plan stays as it is.");

		public static string OneMoment => Loc.Text("billing.oneMoment", "One moment…");

		public static string OnePaymentNotANewPlan => Loc.Text("billing.onePaymentNotANewPlan", "One payment, not a new plan");

		public static string OnlyForThisMonth => Loc.Text("billing.onlyForThisMonth", "Only for this month");

		public static string Opening => Loc.Text("billing.opening", "Opening…");

		public static string OpensASecureStripe => Loc.Text("billing.opensASecureStripe", "Opens a secure Stripe page in your browser. HeyClicky never sees your card.");

		public static string OpensAnEmailTo => Loc.Text("billing.opensAnEmailTo", "Opens an email to the team.");

		public static string Paid2 => Loc.Text("billing.paid2", "Paid");

		public static string PartlyRefunded => Loc.Text("billing.partlyRefunded", "Partly refunded");

		public static string PauseFor1Month => Loc.Text("billing.pauseFor1Month", "Pause for 1 month");

		public static string PauseForAMonth => Loc.Text("billing.pauseForAMonth", "Pause for a month instead?");

		public static string PauseInsteadForUp => Loc.Text("billing.pauseInsteadForUp", "Pause instead, for up to 3 months.");

		public static string PauseMyPlan => Loc.Text("billing.pauseMyPlan", "Pause my plan");

		public static string PauseUntilYouNeed => Loc.Text("billing.pauseUntilYouNeed", "Pause until you need it");

		public static string Paused => Loc.Text("billing.paused", "Paused.");

		public static string PausedYoureOnFree => Loc.Text("billing.pausedYoureOnFree", "Paused. You're on Free while it's paused.");

		public static string Pausing => Loc.Text("billing.pausing", "Pausing…");

		public static string PayItNowOr => Loc.Text("billing.payItNowOr", "Pay it now, or add a new card and we'll try it right away.");

		public static string PayNow => Loc.Text("billing.payNow", "Pay now");

		public static string Payment => Loc.Text("billing.payment", "Payment");

		public static string PaymentFailed2 => Loc.Text("billing.paymentFailed2", "Payment failed");

		public static string PerMonth => Loc.Text("billing.perMonth", "Per month");

		public static string PerMonthBilledMonthly => Loc.Text("billing.perMonthBilledMonthly", "Per month, billed monthly");

		public static string PickTheClosestOne => Loc.Text("billing.pickTheClosestOne", "Pick the closest one. It decides what happens next.");

		public static string PickThePlanThat => Loc.Text("billing.pickThePlanThat", "Pick the plan that fits your day");

		public static string Plans => Loc.Text("billing.plans", "Plans");

		public static string PleaseSignInTo => Loc.Text("billing.pleaseSignInTo", "please sign in to use HeyClicky.");

		public static string PointsToExactlyWhere => Loc.Text("billing.pointsToExactlyWhere", "Points to exactly where to click");

		public static string PostalCode => Loc.Text("billing.postalCode", "Postal code");

		public static string Price => Loc.Text("billing.price", "Price");

		public static string Pro => Loc.Text("billing.pro", "Pro");

		public static string QuickJobs => Loc.Text("billing.quickJobs", "Quick jobs");

		public static string QuickOnes => Loc.Text("billing.quickOnes", "Quick ones");

		public static string RealPhotosAnd3d => Loc.Text("billing.realPhotosAnd3d", "Real photos and 3D models in answers");

		public static string Refunded => Loc.Text("billing.refunded", "Refunded");

		public static string ReplyInADay => Loc.Text("billing.replyInADay", "Reply in a day");

		public static string ResetForFree => Loc.Text("billing.resetForFree", "Reset for free");

		public static string ResetThisMonth => Loc.Text("billing.resetThisMonth", "Reset this month.");

		public static string ResetThisMonthCard => Loc.Text("billing.resetThisMonthCard", "Reset this month");

		public static string ResetThisMonthsUsage => Loc.Text("billing.resetThisMonthsUsage", "Reset this month's usage");

		public static string ResetYourUsage => Loc.Text("billing.resetYourUsage", "Reset your usage");

		public static string ResetsAtMidnight => Loc.Text("billing.resetsAtMidnight", "Resets at midnight");

		public static string ResetsMonthly => Loc.Text("billing.resetsMonthly", "Resets monthly.");

		public static string ResumeNow => Loc.Text("billing.resumeNow", "Resume now");

		public static string Resuming => Loc.Text("billing.resuming", "Resuming…");

		public static string RoutinesOnASchedule => Loc.Text("billing.routinesOnASchedule", "Routines on a schedule");

		public static string SamePlanSameCredits => Loc.Text("billing.samePlanSameCredits", "Same plan, same credits. Starts with your next bill.");

		public static string SamePlanSamePrice => Loc.Text("billing.samePlanSamePrice", "Same plan, same price");

		public static string SamePriceSameBilling => Loc.Text("billing.samePriceSameBilling", "Same price, same billing date");

		public static string Save20 => Loc.Text("billing.save20", "Save 20%");

		public static string SeeEveryFeatureSide => Loc.Text("billing.seeEveryFeatureSide", "See every feature, side by side");

		public static string SeeWhatHeyclickyCan => Loc.Text("billing.seeWhatHeyclickyCan", "See what HeyClicky can do");

		public static string SeeWhatsNew => Loc.Text("billing.seeWhatsNew", "See what's new");

		public static string SeeYourInvites => Loc.Text("billing.seeYourInvites", "See your invites");

		public static string SendAndCancel => Loc.Text("billing.sendAndCancel", "Send, and cancel");

		public static string SendAndKeepMy => Loc.Text("billing.sendAndKeepMy", "Send, and keep my plan");

		public static string ShowFewer => Loc.Text("billing.showFewer", "Show fewer");

		public static string Shown => Loc.Text("billing.shown", "Shown");

		public static string ShowsYouWhereTo => Loc.Text("billing.showsYouWhereTo", "Shows you where to click");

		public static string SignInToSee => Loc.Text("billing.signInToSee", "Sign in to see your plan and invoices.");

		public static string SkipJustCancel => Loc.Text("billing.skipJustCancel", "Skip, just cancel");

		public static string SomethingWentWrongPlease => Loc.Text("billing.somethingWentWrongPlease", "Something went wrong. Please try again.");

		public static string StartsTodayCancelAnytime => Loc.Text("billing.startsTodayCancelAnytime", "Starts today. Cancel anytime.");

		public static string StateOrRegion => Loc.Text("billing.stateOrRegion", "State or region");

		public static string StayForHalfPrice => Loc.Text("billing.stayForHalfPrice", "Stay for half price.");

		public static string StayOnProStartOverNow => Loc.Text("billing.stayOnProStartOverNow", "Stay on Pro, start over now");

		public static string StepByStepWalkthroughs => Loc.Text("billing.stepByStepWalkthroughs", "Step by step walkthroughs in any app");

		public static string SwitchToMonthly => Loc.Text("billing.switchToMonthly", "Switch to monthly");

		public static string SwitchToTheNew => Loc.Text("billing.switchToTheNew", "Switch to the new plan");

		public static string SwitchToYearly => Loc.Text("billing.switchToYearly", "Switch to yearly");

		public static string TakesEffectRightAway => Loc.Text("billing.takesEffectRightAway", "Takes effect right away. Move back to Max any time.");

		public static string TakesEffectRightAwayMoveBack => Loc.Text("billing.takesEffectRightAwayMoveBack", "Takes effect right away. Move back to Pro any time.");

		public static string Talk => Loc.Text("billing.talk", "Talk");

		public static string TalkAndDrawWithout => Loc.Text("billing.talkAndDrawWithout", "Talk and draw without counting");

		public static string TaxId2 => Loc.Text("billing.taxId2", "Tax ID ");

		public static string TellUsALittle => Loc.Text("billing.tellUsALittle", "Tell us a little more?");

		public static string ThanksForSharingHeyclicky => Loc.Text("billing.thanksForSharingHeyclicky", "Thanks for sharing HeyClicky.");

		public static string ThanksWeGotIt => Loc.Text("billing.thanksWeGotIt", "Thanks, we got it.");

		public static string TheNewPlan => Loc.Text("billing.theNewPlan", "THE NEW PLAN");

		public static string Then => Loc.Text("billing.then", "Then");

		public static string TheyComeBackAt => Loc.Text("billing.theyComeBackAt", "They come back at midnight. Want to keep going now? HeyClicky Pro has no daily limit.");

		public static string ThisMonthsUsage => Loc.Text("billing.thisMonthsUsage", "This month's usage");

		public static string TodaysAmountIsThe => Loc.Text("billing.todaysAmountIsThe", "Today's amount is the new plan's price for the rest of this billing period, less what's left of your current one. It's charged to your payment method on file.");

		public static string Trial => Loc.Text("billing.trial", "Trial");

		public static string Unchanged => Loc.Text("billing.unchanged", "Unchanged");

		public static string UnlimitedDictation => Loc.Text("billing.unlimitedDictation", "Unlimited dictation");

		public static string Unpaid => Loc.Text("billing.unpaid", "Unpaid");

		public static string Update => Loc.Text("billing.update", "Update");

		public static string UpdateCard => Loc.Text("billing.updateCard", "Update card");

		public static string UpdateYourPaymentMethod => Loc.Text("billing.updateYourPaymentMethod", "Update your payment method to keep HeyClicky running.");

		public static string UpgradeFromHeyclickyWhenever => Loc.Text("billing.upgradeFromHeyclickyWhenever", "Upgrade from HeyClicky whenever you're ready.");

		public static string UpgradeHeyclickyToKeep => Loc.Text("billing.upgradeHeyclickyToKeep", "Upgrade HeyClicky to keep going.");

		public static string UpgradeToMax => Loc.Text("billing.upgradeToMax", "Upgrade to Max");

		public static string UpgradeToPro => Loc.Text("billing.upgradeToPro", "Upgrade to Pro");

		public static string UpgradeYourPlan => Loc.Text("billing.upgradeYourPlan", "Upgrade your plan");

		public static string UsageAndBilling => Loc.Text("billing.usageAndBilling", "Usage and billing");

		public static string UsageLimitsApplyMovingToFree => Loc.Text("billing.usageLimitsApplyMovingToFree", "Usage limits apply and reset monthly. Moving to Free is under Cancel plan.");

		public static string UsageToday => Loc.Text("billing.usageToday", "Usage today");

		public static string UseHeyclickyForFree => Loc.Text("billing.useHeyclickyForFree", "Use HeyClicky for free");

		public static string UseItFromSettings => Loc.Text("billing.useItFromSettings", "Use it from Settings whenever your usage runs low.");

		public static string UseTheAllowanceHowever => Loc.Text("billing.useTheAllowanceHowever", "Use the allowance however you like: more agents one month, more talk the next. You'll see how much you've used as a percentage.");

		public static string VDoneVoiceAnd => Loc.Text("billing.vDoneVoiceAnd", "(^_^)v done! voice and agents now share one monthly allowance, dictation stays unlimited.");

		public static string VPaymentsThroughYourPlanWill => Loc.Text("billing.vPaymentsThroughYourPlanWill", "(^_^)v payment's through! your plan will switch on in a moment.");

		public static string VYoureOnThe => Loc.Text("billing.vYoureOnThe", "(^_^)v you're on the new plan! one bar now for everything.");

		public static string ViewInvoice => Loc.Text("billing.viewInvoice", "View invoice");

		public static string VoiceAndAgentsOne => Loc.Text("billing.voiceAndAgentsOne", "Voice and agents, one monthly allowance");

		public static string VoiceAnswersAboutYour => Loc.Text("billing.voiceAnswersAboutYour", "Voice answers about your screen");

		public static string WalkthroughsAllTheWay => Loc.Text("billing.walkthroughsAllTheWay", "Walkthroughs all the way to done");

		public static string WeCouldntReadThe => Loc.Text("billing.weCouldntReadThe", "we couldn't read the server's response");

		public static string WedRatherFixIt => Loc.Text("billing.wedRatherFixIt", "We'd rather fix it than lose you. Tell us what you were trying to do.");

		public static string WelcomeBack => Loc.Text("billing.welcomeBack", "(^-^)ノ welcome back!");

		public static string WelcomeToMiniThank => Loc.Text("billing.welcomeToMiniThank", "(\uff3e▽\uff3e) welcome to mini! thank you for making me more powerful.");

		public static string WelcomeToProThank => Loc.Text("billing.welcomeToProThank", "(\uff3e▽\uff3e) welcome to pro! thank you for making me more powerful.");

		public static string WhatMadeYouDecide => Loc.Text("billing.whatMadeYouDecide", "What made you decide to cancel? (optional)");

		public static string WhatYouGet => Loc.Text("billing.whatYouGet", "What you get");

		public static string WhatsGettingInThe => Loc.Text("billing.whatsGettingInThe", "What's getting in the way?");

		public static string WhatsIncluded => Loc.Text("billing.whatsIncluded", "What's included");

		public static string WhatsLeftOfYour => Loc.Text("billing.whatsLeftOfYour", "What's left of your current plan becomes credit that pays for your next bills.");

		public static string WhenYouNeedOne => Loc.Text("billing.whenYouNeedOne", "When you need one");

		public static string WhenYouRunOut => Loc.Text("billing.whenYouRunOut", "When you run out");

		public static string WheneverYouAsk => Loc.Text("billing.wheneverYouAsk", "Whenever you ask");

		public static string WhichToolAreYou => Loc.Text("billing.whichToolAreYou", "Which tool are you switching to? (optional)");

		public static string WhyAreYouCancelling => Loc.Text("billing.whyAreYouCancelling", "Why are you cancelling?");

		public static string WithinYourDailyUsage => Loc.Text("billing.withinYourDailyUsage", "Within your daily usage");

		public static string WithinYourMonthlyUsage => Loc.Text("billing.withinYourMonthlyUsage", "Within your monthly usage");

		public static string WowYouRanOutOfMax => Loc.Text("billing.wowYouRanOutOfMax", "Wow, you ran out of Max usage.");

		public static string Yearly => Loc.Text("billing.yearly", "Yearly");

		public static string YearlySave20 => Loc.Text("billing.yearlySave20", "Yearly · save 20%");

		public static string YouAppearToBe => Loc.Text("billing.youAppearToBe", "you appear to be signed out, try signing in again");

		public static string YouGetProsFull => Loc.Text("billing.youGetProsFull", "You get Pro's full monthly usage again, for the rest of this month.");

		public static string YouGotALotDoneNextMonth => Loc.Text("billing.youGotALotDoneNextMonth", "You got a lot done. Email us and we'll help you out, or your usage resets next month.");

		public static string YouMoveToMaxRightAway => Loc.Text("billing.youMoveToMaxRightAway", "You move to Max right away and only pay the difference.");

		public static string YouMoveToProMaxRightAway => Loc.Text("billing.youMoveToProMaxRightAway", "You move to Pro/Max right away and only pay the difference.");

		public static string YourAgentMessagesRefresh => Loc.Text("billing.yourAgentMessagesRefresh", "Your agent messages refresh each month");

		public static string YourApps => Loc.Text("billing.yourApps", "Your apps");

		public static string YourBankNeedsTo => Loc.Text("billing.yourBankNeedsTo", "Your bank needs to confirm this payment.");

		public static string YourCurrentPlan => Loc.Text("billing.yourCurrentPlan", "Your current plan");

		public static string YourFreeCreditsToday => Loc.Text("billing.yourFreeCreditsToday", "YOUR FREE CREDITS TODAY");

		public static string YourFriendGets => Loc.Text("billing.yourFriendGets", "Your friend gets");

		public static string YourLastPaymentDidnt => Loc.Text("billing.yourLastPaymentDidnt", "Your last payment didn't go through.");

		public static string YourNewPlanStartsRightAway => Loc.Text("billing.yourNewPlanStartsRightAway", "Your new plan starts right away.");

		public static string YourOwnConnectorsMcp => Loc.Text("billing.yourOwnConnectorsMcp", "Your own connectors (MCP)");

		public static string YourPaymentDidntGoThrough => Loc.Text("billing.yourPaymentDidntGoThrough", "Your payment didn't go through.");

		public static string YourPlan => Loc.Text("billing.yourPlan", "your plan");

		public static string YourPlanIsCancelled => Loc.Text("billing.yourPlanIsCancelled", "Your plan is cancelled.");

		public static string YourPlanKeepsRenewing => Loc.Text("billing.yourPlanKeepsRenewing", "Your plan keeps renewing like before. Nothing else changes.");

		public static string YourPlanNow => Loc.Text("billing.yourPlanNow", "YOUR PLAN NOW");

		public static string YourPlanStartsAgainOnIts => Loc.Text("billing.yourPlanStartsAgainOnIts", "Your plan starts again on its own. Change your mind any time before.");

		public static string YourPlanStaysAs => Loc.Text("billing.yourPlanStaysAs", "Your plan stays as it is.");

		public static string YourPlanStaysAsItIs => Loc.Text("billing.yourPlanStaysAsItIs", "Your plan stays as it is while we sort it out.");

		public static string YourPlanStaysAsItIsEnjoyThe => Loc.Text("billing.yourPlanStaysAsItIsEnjoyThe", "Your plan stays as it is. Enjoy the rest of the month.");

		public static string YourPlanTag => Loc.Text("billing.yourPlanTag", "YOUR PLAN");

		public static string YourPlansUsageStarts => Loc.Text("billing.yourPlansUsageStarts", "Your plan's usage starts over every month. Changes take effect right away.");

		public static string YourProUsageIsAt100 => Loc.Text("billing.yourProUsageIsAt100", "Your Pro usage is at 100% this month.");

		public static string YourSubscriptionIsPaused => Loc.Text("billing.yourSubscriptionIsPaused", "Your subscription is paused until payment succeeds");

		public static string YourTeam => Loc.Text("billing.yourTeam", "your team");

		public static string YourUsageGoesUpRightAway => Loc.Text("billing.yourUsageGoesUpRightAway", "Your usage goes up right away.");

		public static string YourUsageIsBack => Loc.Text("billing.yourUsageIsBack", "Your usage is back to 0%.");

		public static string YourUsageResetsAnywayOn => Loc.Text("billing.yourUsageResetsAnywayOn", "Your usage resets anyway on");

		public static string YourUsageResetsAtMidnightPro => Loc.Text("billing.yourUsageResetsAtMidnightPro", "Your usage resets at midnight, or keep going now with Pro.");

		public static string YourUsageResetsAtMidnightUpgrade => Loc.Text("billing.yourUsageResetsAtMidnightUpgrade", "Your usage resets at midnight, or upgrade to keep going.");

		public static string YourUsageResetsEach => Loc.Text("billing.yourUsageResetsEach", "Your usage resets each month");

		public static string YourUsageResetsNextMonthKeepGoing => Loc.Text("billing.yourUsageResetsNextMonthKeepGoing", "Your usage resets next month, or keep going now.");

		public static string YourUsualPrice => Loc.Text("billing.yourUsualPrice", "your usual price");

		public static string YoureOnOurBiggest => Loc.Text("billing.youreOnOurBiggest", "You're on our biggest plan, HeyClicky Max.");

		public static string YouveUsed100Of => Loc.Text("billing.youveUsed100Of", "You've used 100% of your plan.");

		public static string YouveUsedTodaysCredits => Loc.Text("billing.youveUsedTodaysCredits", "You've used today's credits.");

		public static string AFriendStartedUsingHeyclickyThrough(long freeResetsAvailable)
		{
			return Loc.Text("billing.aFriendStartedUsingHeyclickyThrough", "{freeResetsAvailable, plural, =1 {A friend started using HeyClicky through your link, so this one's on us.} other {A friend started using HeyClicky through your link, so this one's on us. You have # free resets.}}", ("freeResetsAvailable", freeResetsAvailable));
		}

		public static string AMonth(object? priceDisplay)
		{
			return Loc.Text("billing.aMonth", "{priceDisplay} a month", ("priceDisplay", priceDisplay));
		}

		public static string AOneTimePayment(object? priceDisplay)
		{
			return Loc.Text("billing.aOneTimePayment", "A one-time {priceDisplay} payment", ("priceDisplay", priceDisplay));
		}

		public static string AfterThatYoureOn(object? keeps)
		{
			return Loc.Text("billing.afterThatYoureOn", "{keeps} After that you're on Free, with free credits every day. Your chats, agents and routines stay.", ("keeps", keeps));
		}

		public static string AgentMessagesAMonth(object? cap)
		{
			return Loc.Text("billing.agentMessagesAMonth", "{cap} agent messages a month", ("cap", cap));
		}

		public static string AgentsOften(object? often)
		{
			return Loc.Text("billing.agentsOften", "Agents {often}", ("often", often));
		}

		public static string AndAgentMessagesA(object? cap)
		{
			return Loc.Text("billing.andAgentMessagesA", " and {cap} agent messages a month", ("cap", cap));
		}

		public static string BackInHM(object? hours, object? minutes)
		{
			return Loc.Text("billing.backInHM", "Back in {hours}h {minutes}m", ("hours", hours), ("minutes", minutes));
		}

		public static string BackInM(object? minutes)
		{
			return Loc.Text("billing.backInM", "Back in {minutes}m", ("minutes", minutes));
		}

		public static string BackTo0RightAwayNot(object? planName)
		{
			return Loc.Text("billing.backTo0RightAwayNot", "Back to 0% right away. Not a new plan: you stay on {planName}.", ("planName", planName));
		}

		public static string BillingStartsTodayCancel(object? billing)
		{
			return Loc.Text("billing.billingStartsTodayCancel", "{billing} Starts today. Cancel anytime.", ("billing", billing));
		}

		public static string BySwitchingToYearly(object? yearlySavingsLabel)
		{
			return Loc.Text("billing.bySwitchingToYearly", "{yearlySavingsLabel} by switching to yearly billing", ("yearlySavingsLabel", yearlySavingsLabel));
		}

		public static string Cancels(object? endDate)
		{
			return Loc.Text("billing.cancels", "Cancels {endDate}.", ("endDate", endDate));
		}

		public static string ComesWithYourTeam(object? team)
		{
			return Loc.Text("billing.comesWithYourTeam", "Comes with {team}. Your team admin manages billing.", ("team", team));
		}

		public static string ConnectUpToOf(long cap)
		{
			return Loc.Text("billing.connectUpToOf", "{cap, plural, one {Connect # of your apps} other {Connect up to # of your apps}}", ("cap", cap));
		}

		public static string CouldntStartCheckout(object? error)
		{
			return Loc.Text("billing.couldntStartCheckout", "Couldn't start checkout — {error}. ", ("error", error));
		}

		public static string CouldntStartCheckoutPlease(object? detail, object? email)
		{
			return Loc.Text("billing.couldntStartCheckoutPlease", "Couldn't start checkout — {detail}. Please email {email} and we'll sort it out fast.", ("detail", detail), ("email", email));
		}

		public static string DiscountFirstMonthsThen(long months, object? price)
		{
			return Loc.Text("billing.discountFirstMonthsThen", "{months, plural, =1 {First month, then {price}} other {First # months, then {price}}}", ("months", months), ("price", price));
		}

		public static string DiscountFirstYearThen(object? price)
		{
			return Loc.Text("billing.discountFirstYearThen", "First year, then {price}", ("price", price));
		}

		public static string DowngradeTo(object? shortDisplayName)
		{
			return Loc.Text("billing.downgradeTo", "Downgrade to {shortDisplayName}", ("shortDisplayName", shortDisplayName));
		}

		public static string DrawingsOften(object? often)
		{
			return Loc.Text("billing.drawingsOften", "Drawings {often}", ("often", often));
		}

		public static string Ends(object? endsAt)
		{
			return Loc.Text("billing.ends", "Ends {endsAt}", ("endsAt", endsAt));
		}

		public static string ForMonths(object? value, object? months)
		{
			return Loc.Text("billing.forMonths", "{value} for {months} months", ("value", value), ("months", months));
		}

		public static string ForYourNextMonths(object? priceDisplay, object? months, object? regularPriceDisplay)
		{
			return Loc.Text("billing.forYourNextMonths", "{priceDisplay} for your next {months} months, then {regularPriceDisplay}.", ("priceDisplay", priceDisplay), ("months", months), ("regularPriceDisplay", regularPriceDisplay));
		}

		public static string FriendJoinedYouveGot(object? friend)
		{
			return Loc.Text("billing.friendJoinedYouveGot", "{friend} joined. You've got a month of Pro.", ("friend", friend));
		}

		public static string From(object? next)
		{
			return Loc.Text("billing.from", "from {next}", ("next", next));
		}

		public static string Get(object? name)
		{
			return Loc.Text("billing.get", "Get {name}", ("name", name));
		}

		public static string GetHeyclickyProFor(object? priceDisplay)
		{
			return Loc.Text("billing.getHeyclickyProFor", "Get HeyClicky Pro for {priceDisplay}", ("priceDisplay", priceDisplay));
		}

		public static string GiveUsMoreMonths(long months)
		{
			return Loc.Text("billing.giveUsMoreMonths", "{months, plural, one {Give us # more month, at half price?} other {Give us # more months, at half price?}}", ("months", months));
		}

		public static string GmailDocsCalendarAndApps(object? connectableAppsLabel)
		{
			return Loc.Text("billing.gmailDocsCalendarAndApps", "Gmail, Docs, Calendar and {connectableAppsLabel} apps", ("connectableAppsLabel", connectableAppsLabel));
		}

		public static string HoldAnytimeToTalk(object? voiceHoldShortcutCursorDescription)
		{
			return Loc.Text("billing.holdAnytimeToTalk", "hold {voiceHoldShortcutCursorDescription} anytime to talk to me.", ("voiceHoldShortcutCursorDescription", voiceHoldShortcutCursorDescription));
		}

		public static string Http(object? serverMessage, object? status)
		{
			return Loc.Text("billing.http", "{serverMessage} (HTTP {status})", ("serverMessage", serverMessage), ("status", status));
		}

		public static string IfBilledMonthly(object? summary, object? amount)
		{
			return Loc.Text("billing.ifBilledMonthly", "{summary}. {amount} if billed monthly.", ("summary", summary), ("amount", amount));
		}

		public static string InDH(object? days, object? hours)
		{
			return Loc.Text("billing.inDH", "in {days}d {hours}h", ("days", days), ("hours", hours));
		}

		public static string InH(object? hours)
		{
			return Loc.Text("billing.inH", "in {hours}h", ("hours", hours));
		}

		public static string InM(object? seconds)
		{
			return Loc.Text("billing.inM", "in {seconds}m", ("seconds", seconds));
		}

		public static string InviteAFriendWhen(object? phrase, object? friendDiscountPercent)
		{
			return Loc.Text("billing.inviteAFriendWhen", "Invite a friend. When they start using HeyClicky, you get {phrase}. They get {friendDiscountPercent} off.", ("phrase", phrase), ("friendDiscountPercent", friendDiscountPercent));
		}

		public static string JoinedYouveGotA(object? friend)
		{
			return Loc.Text("billing.joinedYouveGotA", "{friend} joined. You've got a free reset.", ("friend", friend));
		}

		public static string Mo(object? amount)
		{
			return Loc.Text("billing.mo", "{amount}/mo", ("amount", amount));
		}

		public static string MoYearly(object? amount)
		{
			return Loc.Text("billing.moYearly", "{amount}/mo yearly", ("amount", amount));
		}

		public static string MoveToMaxOrAReset(object? value)
		{
			return Loc.Text("billing.moveToMaxOrAReset", "Move to Max, or a {value} reset", ("value", value));
		}

		public static string NextBillOn(object? nextBill, object? renewsAt)
		{
			return Loc.Text("billing.nextBillOn", "Next bill {nextBill} on {renewsAt}", ("nextBill", nextBill), ("renewsAt", renewsAt));
		}

		public static string NoChargeUntilYour(object? until)
		{
			return Loc.Text("billing.noChargeUntilYour", "No charge until {until}. Your plan starts again on its own, and you're on Free until then.", ("until", until));
		}

		public static string NotForYouEmail(object? email)
		{
			return Loc.Text("billing.notForYouEmail", "Not for you? Email us at {email} and we'll put you back on your original plan.", ("email", email));
		}

		public static string OfProsUsageEvery(object? miniShareOfPro)
		{
			return Loc.Text("billing.ofProsUsageEvery", "{miniShareOfPro} of Pro's usage", ("miniShareOfPro", miniShareOfPro));
		}

		public static string OffForMonths(object? percent, long months)
		{
			return Loc.Text("billing.offForMonths", "{months, plural, one {{percent}% off for # month} other {{percent}% off for # months}}", ("percent", percent), ("months", months));
		}

		public static string OffYourNextMonths(object? percent, long months, object? regular)
		{
			return Loc.Text("billing.offYourNextMonths", "{months, plural, one {{percent}% off your next # month, then back to {regular}. Once per account.} other {{percent}% off your next # months, then back to {regular}. Once per account.}}", ("percent", percent), ("months", months), ("regular", regular));
		}

		public static string OrResetThisMonth(object? priceDisplay)
		{
			return Loc.Text("billing.orResetThisMonth", "Or reset this month for {priceDisplay}", ("priceDisplay", priceDisplay));
		}

		public static string PauseForMonths(long pauseMonths)
		{
			return Loc.Text("billing.pauseForMonths", "{pauseMonths, plural, one {Pause for # month} other {Pause for # months}}", ("pauseMonths", pauseMonths));
		}

		public static string PausedUntilYoureOn(object? until)
		{
			return Loc.Text("billing.pausedUntilYoureOn", "Paused until {until}. You're on Free until then.", ("until", until));
		}

		public static string PausesUntilYoureOn(object? pausedFrom, object? until)
		{
			return Loc.Text("billing.pausesUntilYoureOn", "Pauses {pausedFrom} until {until}. You're on Free while it's paused.", ("pausedFrom", pausedFrom), ("until", until));
		}

		public static string PayAndSwitch(object? dueTodayDisplay)
		{
			return Loc.Text("billing.payAndSwitch", "Pay {dueTodayDisplay} and switch", ("dueTodayDisplay", dueTodayDisplay));
		}

		public static string PerMonthSummary(object? summary)
		{
			return Loc.Text("billing.perMonthSummary", "Per month, {summary}", ("summary", summary));
		}

		public static string PerMonthWithAnnualDiscountIf(object? yearlyBilledSummary, object? monthlyAmount)
		{
			return Loc.Text("billing.perMonthWithAnnualDiscountIf", "Per month with annual discount, {yearlyBilledSummary}. {monthlyAmount} if billed monthly.", ("yearlyBilledSummary", yearlyBilledSummary), ("monthlyAmount", monthlyAmount));
		}

		public static string Plan(object? name)
		{
			return Loc.Text("billing.plan", "{name} plan", ("name", name));
		}

		public static string PleaseEmailHiHeyclicky(object? email)
		{
			return Loc.Text("billing.pleaseEmailHiHeyclicky", "Please email {email} and we'll sort it out fast.", ("email", email));
		}

		public static string PriceOnce(object? price)
		{
			return Loc.Text("billing.priceOnce", "{price}, once", ("price", price));
		}

		public static string ProUntilThanksFor(object? value)
		{
			return Loc.Text("billing.proUntilThanksFor", "Pro until {value}. Thanks for sharing HeyClicky.", ("value", value));
		}

		public static string RefundedRefunded(object? refunded)
		{
			return Loc.Text("billing.refundedRefunded", "{refunded} refunded", ("refunded", refunded));
		}

		public static string Resets(object? usedPercent, object? at)
		{
			return Loc.Text("billing.resets", "{usedPercent} · resets {at}", ("usedPercent", usedPercent), ("at", at));
		}

		public static string ResetsPhrase(object? phrase)
		{
			return Loc.Text("billing.resetsPhrase", "Resets {phrase}", ("phrase", phrase));
		}

		public static string ResetsResetsAt(object? resetsAt)
		{
			return Loc.Text("billing.resetsResetsAt", "Resets {resetsAt}", ("resetsAt", resetsAt));
		}

		public static string RunningOutIsWhat(object? next)
		{
			return Loc.Text("billing.runningOutIsWhat", "Running out is what {next} is for. It covers the days you'd otherwise stop.", ("next", next));
		}

		public static string SamePlanSameCreditsStartsWith(object? nextBill)
		{
			return Loc.Text("billing.samePlanSameCreditsStartsWith", "Same plan, same credits. Starts with your next bill on {nextBill}.", ("nextBill", nextBill));
		}

		public static string SaveBySwitchingTo(object? savings)
		{
			return Loc.Text("billing.saveBySwitchingTo", "Save {savings} by switching to yearly billing", ("savings", savings));
		}

		public static string SaveYearlySavingsDisplay(object? yearlySavingsDisplay)
		{
			return Loc.Text("billing.saveYearlySavingsDisplay", "Save {yearlySavingsDisplay} by switching to yearly billing", ("yearlySavingsDisplay", yearlySavingsDisplay));
		}

		public static string ShareYourLinkYour(object? friendDiscountPercent, object? discountMonths, object? discountAppliesToYearly)
		{
			return Loc.Text("billing.shareYourLinkYour", "Share your link. Your friend gets {friendDiscountPercent} off their {discountMonths} of {discountAppliesToYearly}.", ("friendDiscountPercent", friendDiscountPercent), ("discountMonths", discountMonths), ("discountAppliesToYearly", discountAppliesToYearly));
		}

		public static string StartsAgain(object? pausedUntil)
		{
			return Loc.Text("billing.startsAgain", "Starts again {pausedUntil}", ("pausedUntil", pausedUntil));
		}

		public static string StaysOnUntilThen(object? endsAt)
		{
			return Loc.Text("billing.staysOnUntilThen", "Stays on until {endsAt}, then you're on Free.", ("endsAt", endsAt));
		}

		public static string StepOf2(object? filledCount)
		{
			return Loc.Text("billing.stepOf2", "Step {filledCount} of 2", ("filledCount", filledCount));
		}

		public static string SummaryMonthlyPriceDisplay(object? summary, object? monthlyPriceDisplay)
		{
			return Loc.Text("billing.summaryMonthlyPriceDisplay", "{summary}. {monthlyPriceDisplay} if billed monthly.", ("summary", summary), ("monthlyPriceDisplay", monthlyPriceDisplay));
		}

		public static string SwitchTo(object? shortDisplayName)
		{
			return Loc.Text("billing.switchTo", "Switch to {shortDisplayName}", ("shortDisplayName", shortDisplayName));
		}

		public static string SwitchToName(object? name)
		{
			return Loc.Text("billing.switchToName", "Switch to {name}", ("name", name));
		}

		public static string TakeOff(object? percent)
		{
			return Loc.Text("billing.takeOff", "Take {percent}% off", ("percent", percent));
		}

		public static string TalkAndAgentsNow(object? email)
		{
			return Loc.Text("billing.talkAndAgentsNow", "Talk and agents now share one monthly allowance, and dictation stays unlimited. You'll see how much you've used in Settings → Account. If it's not for you, email {email} and we'll put you back on your original plan.", ("email", email));
		}

		public static string TheNewPlanName(object? planName)
		{
			return Loc.Text("billing.theNewPlanName", "The new {planName} plan", ("planName", planName));
		}

		public static string TheServerReturnedHttp(object? status)
		{
			return Loc.Text("billing.theServerReturnedHttp", "the server returned HTTP {status}", ("status", status));
		}

		public static string TheTeam(object? value)
		{
			return Loc.Text("billing.theTeam", "the {value} team", ("value", value));
		}

		public static string TheirOf(object? customerDiscountMonths)
		{
			return Loc.Text("billing.theirOf", "Their {customerDiscountMonths} of ", ("customerDiscountMonths", customerDiscountMonths));
		}

		public static string ThisMonth(object? percent)
		{
			return Loc.Text("billing.thisMonth", "{percent} this month.", ("percent", percent));
		}

		public static string TimesMoreUsageThanFree(object? multiple)
		{
			return Loc.Text("billing.timesMoreUsageThanFree", "{multiple} more usage than Free", ("multiple", multiple));
		}

		public static string TimesMoreUsageThanMini(object? multiple)
		{
			return Loc.Text("billing.timesMoreUsageThanMini", "{multiple} more usage than Mini", ("multiple", multiple));
		}

		public static string TimesMoreUsageThanPro(object? multiple)
		{
			return Loc.Text("billing.timesMoreUsageThanPro", "{multiple} more usage than Pro", ("multiple", multiple));
		}

		public static string Today(object? clampedPercent)
		{
			return Loc.Text("billing.today", "{clampedPercent} today", ("clampedPercent", clampedPercent));
		}

		public static string TodayResetsAtMidnight(object? percent)
		{
			return Loc.Text("billing.todayResetsAtMidnight", "{percent} today. Resets at midnight.", ("percent", percent));
		}

		public static string UnlimitedTalkYoursTo(object? agents)
		{
			return Loc.Text("billing.unlimitedTalkYoursTo", "Unlimited talk{agents}, yours to keep. A new plan is here if you'd like it.", ("agents", agents));
		}

		public static string Until(object? label, object? billingDates)
		{
			return Loc.Text("billing.until", "{label} until {billingDates}", ("label", label), ("billingDates", billingDates));
		}

		public static string UpToApps(long value)
		{
			return Loc.Text("billing.upToApps", "{value, plural, one {Up to # app} other {Up to # apps}}", ("value", value));
		}

		public static string UpToFriendsIt(long limit, object? progress)
		{
			return Loc.Text("billing.upToFriendsIt", "{limit, plural, one {Up to # friend. It counts once they send their first message, from their own computer.{progress}} other {Up to # friends. It counts once they send their first message, from their own computer.{progress}}}", ("limit", limit), ("progress", progress));
		}

		public static string UpdateYourCardToKeepPlan(object? plan)
		{
			return Loc.Text("billing.updateYourCardToKeepPlan", "Update your card to keep {plan}. Nothing changes until you do.", ("plan", plan));
		}

		public static string UpgradeTo(object? shortDisplayName)
		{
			return Loc.Text("billing.upgradeTo", "Upgrade to {shortDisplayName}", ("shortDisplayName", shortDisplayName));
		}

		public static string UpgradeToKey(object? key)
		{
			return Loc.Text("billing.upgradeToKey", "Upgrade to {key}", ("key", key));
		}

		public static string UpgradeToPlansAbove(object? plansAbove)
		{
			return Loc.Text("billing.upgradeToPlansAbove", "Upgrade to {plansAbove}", ("plansAbove", plansAbove));
		}

		public static string UsageLimitsApply(object? resets)
		{
			return Loc.Text("billing.usageLimitsApply", "Usage limits apply. {resets}", ("resets", resets));
		}

		public static string UsageLimitsApplyAgents(object? resets)
		{
			return Loc.Text("billing.usageLimitsApplyAgents", "*Usage limits apply. Agents and long jobs use more than quick questions. {resets}", ("resets", resets));
		}

		public static string Used(object? percent)
		{
			return Loc.Text("billing.used", "{percent} used", ("percent", percent));
		}

		public static string UsedByPeople(object? userCountDisplay)
		{
			return Loc.Text("billing.usedByPeople", "Used by {userCountDisplay} people", ("userCountDisplay", userCountDisplay));
		}

		public static string UsedPercentUsedIs(object? usedPercent, object? isDaily)
		{
			return Loc.Text("billing.usedPercentUsedIs", "{usedPercent} used{isDaily}", ("usedPercent", usedPercent), ("isDaily", isDaily));
		}

		public static string UsedUnlimited(long used)
		{
			return Loc.Text("billing.usedUnlimited", "{used, plural, other {# used · Unlimited}}", ("used", used));
		}

		public static string VYoureAllSet(object? holdToTalkHint)
		{
			return Loc.Text("billing.vYoureAllSet", "(^_^)v you're all set! thanks for making me more powerful. {holdToTalkHint}", ("holdToTalkHint", holdToTalkHint));
		}

		public static string VYoureResetBack(object? holdToTalkHint)
		{
			return Loc.Text("billing.vYoureResetBack", "(^_^)v you're reset! back to 0% for this month. {holdToTalkHint}", ("holdToTalkHint", holdToTalkHint));
		}

		public static string ValueRefunded(object? value)
		{
			return Loc.Text("billing.valueRefunded", "{value} refunded", ("value", value));
		}

		public static string WasPrice(object? price)
		{
			return Loc.Text("billing.wasPrice", "was {price}", ("price", price));
		}

		public static string WelcomeBackHoldTo(object? holdToTalkHint)
		{
			return Loc.Text("billing.welcomeBackHoldTo", "(^-^)ノ welcome back! {holdToTalkHint}", ("holdToTalkHint", holdToTalkHint));
		}

		public static string YearlySaving(object? saving)
		{
			return Loc.Text("billing.yearlySaving", "Yearly · {saving}", ("saving", saving));
		}

		public static string YouGetOffYour(object? percentOff, long months)
		{
			return Loc.Text("billing.youGetOffYour", "{months, plural, one {You get {percentOff}% off your next # month.} other {You get {percentOff}% off your next # months.}}", ("percentOff", percentOff), ("months", months));
		}

		public static string YouGotALotDoneDate(object? date)
		{
			return Loc.Text("billing.youGotALotDoneDate", "You got a lot done. Email us and we'll help you out, or your usage resets on {date}.", ("date", date));
		}

		public static string YouKeepUntil(object? planName, object? ends)
		{
			return Loc.Text("billing.youKeepUntil", "You keep {planName} until {ends}.", ("planName", planName), ("ends", ends));
		}

		public static string YouKeepUntilThe(object? planName)
		{
			return Loc.Text("billing.youKeepUntilThe", "You keep {planName} until the end of this billing period.", ("planName", planName));
		}

		public static string YourCurrentUsageResets(object? phrase)
		{
			return Loc.Text("billing.yourCurrentUsageResets", "Your current usage resets {phrase}.", ("phrase", phrase));
		}

		public static string YourPlanIsChanging(object? startsOn)
		{
			return Loc.Text("billing.yourPlanIsChanging", "Your plan is changing on {startsOn}", ("startsOn", startsOn));
		}

		public static string YourPlanIsChangingStartingVoice(object? start)
		{
			return Loc.Text("billing.yourPlanIsChangingStartingVoice", "Your plan is changing. Starting {start}, voice and agents share one monthly allowance, and dictation stays unlimited.", ("start", start));
		}

		public static string YourPlanStartsAgain(object? value)
		{
			return Loc.Text("billing.yourPlanStartsAgain", "Your plan starts again on {value}. Change your mind any time before.", ("value", value));
		}

		public static string YourPlanWillKeep(object? name)
		{
			return Loc.Text("billing.yourPlanWillKeep", "Your {name} plan will keep renewing.", ("name", name));
		}

		public static string YourUsageResetsOnDateKeepGoing(object? date)
		{
			return Loc.Text("billing.yourUsageResetsOnDateKeepGoing", "Your usage resets on {date}, or keep going now.", ("date", date));
		}

		public static string YourUsageStartsOver(object? renewsText)
		{
			return Loc.Text("billing.yourUsageStartsOver", "Your usage starts over on {renewsText} like always. Anything you don't use doesn't carry over.", ("renewsText", renewsText));
		}

		public static string YoureOnTheNew(object? planName)
		{
			return Loc.Text("billing.youreOnTheNew", "You're on the new {planName} plan.", ("planName", planName));
		}

		public static string YoureOnTheOriginal(object? name)
		{
			return Loc.Text("billing.youreOnTheOriginal", "You're on the original {name} plan", ("name", name));
		}

		public static string YoureOnTheOriginalPlanAnd(object? planName)
		{
			return Loc.Text("billing.youreOnTheOriginalPlanAnd", "You're on the original {planName} plan, and you can keep it as long as you like. Here's what changes if you switch.", ("planName", planName));
		}

		public static string YoureStayingOn(object? planName)
		{
			return Loc.Text("billing.youreStayingOn", "You're staying on {planName}.", ("planName", planName));
		}

		public static string YouveEarnedOf(object? earned, long limit)
		{
			return Loc.Text("billing.youveEarnedOf", "{limit, plural, other { You've earned {earned} of #.}}", ("earned", earned), ("limit", limit));
		}
	}

	public static class Chrome
	{
		public static string Browser => Loc.Text("chrome.browser", "Browser");

		public static string ChromeConnected => Loc.Text("chrome.chromeConnected", "Chrome connected");

		public static string HeyclickyCanWorkIn => Loc.Text("chrome.heyclickyCanWorkIn", "HeyClicky can work in the sites you're signed into. Stop it anytime from the toolbar.");

		public static string HeyclickyStopsUsingIt => Loc.Text("chrome.heyclickyStopsUsingIt", "HeyClicky stops using it. You can connect again anytime.");

		public static string LetHeyclickyWorkIn => Loc.Text("chrome.letHeyclickyWorkIn", "Let HeyClicky work in the sites you're already signed into. You can stop it anytime.");

		public static string NotSetUp => Loc.Text("chrome.notSetUp", "Not set up");

		public static string SetupFailed => Loc.Text("chrome.setupFailed", "Setup failed");

		public static string TheProfileHeyclickyWorks => Loc.Text("chrome.theProfileHeyclickyWorks", "The profile HeyClicky works in.");

		public static string TheresANewVersion => Loc.Text("chrome.theresANewVersion", "There's a new version of the extension that updates itself. Swap it in once and you're set.");

		public static string Waiting => Loc.Text("chrome.waiting", "Waiting");

		public static string WaitingForChrome => Loc.Text("chrome.waitingForChrome", "Waiting for Chrome");

		public static string WorksWithChromeEdge => Loc.Text("chrome.worksWithChromeEdge", "Works with Chrome, Edge, Brave, Arc and other Chrome-based browsers. HeyClicky's extension is in the Chrome Web Store.");

		public static string AJobIsUsing(object? browserName)
		{
			return Loc.Text("chrome.aJobIsUsing", "A job is using {browserName} right now, in a tab group next to yours.", ("browserName", browserName));
		}

		public static string BrowserNameProfile(object? browserName)
		{
			return Loc.Text("chrome.browserNameProfile", "{browserName} profile", ("browserName", browserName));
		}

		public static string ConnectionFailed(object? localizedDescription)
		{
			return Loc.Text("chrome.connectionFailed", "Connection failed: {localizedDescription}", ("localizedDescription", localizedDescription));
		}

		public static string FinishInAddHeyclicky(object? browserName)
		{
			return Loc.Text("chrome.finishInAddHeyclicky", "Finish in {browserName}: add HeyClicky from the Chrome Web Store. It connects by itself.", ("browserName", browserName));
		}

		public static string HeyclickyCouldntSetUp(object? localizedDescription)
		{
			return Loc.Text("chrome.heyclickyCouldntSetUp", "HeyClicky couldn't set up the browser connection: {localizedDescription}", ("localizedDescription", localizedDescription));
		}

		public static string HeyclickyCouldntWriteTo(object? browserName, object? folderPath)
		{
			return Loc.Text("chrome.heyclickyCouldntWriteTo", "HeyClicky couldn't write to {browserName}'s folder {folderPath}. Check that you own it, then try again.", ("browserName", browserName), ("folderPath", folderPath));
		}

		public static string HeyclickyCouldntWriteToSRegistry(object? browserName, object? keyPath)
		{
			return Loc.Text("chrome.heyclickyCouldntWriteToSRegistry", "HeyClicky couldn't write to {browserName}'s registry key {keyPath}. Check that your account can change it, then try again.", ("browserName", browserName), ("keyPath", keyPath));
		}

		public static string Profile(object? index)
		{
			return Loc.Text("chrome.profile", "Profile {index}", ("index", index));
		}

		public static string SConnectedAgain(object? browserName)
		{
			return Loc.Text("chrome.sConnectedAgain", "{browserName}'s connected again", ("browserName", browserName));
		}

		public static string SConnectedICan(object? browserName)
		{
			return Loc.Text("chrome.sConnectedICan", "{browserName}'s connected! i can use the sites you're signed into now ^_^", ("browserName", browserName));
		}

		public static string SettingItUpIt(object? browserName)
		{
			return Loc.Text("chrome.settingItUpIt", "Setting it up. It connects by itself once it's added to {browserName}.", ("browserName", browserName));
		}

		public static string SetupFailedMessage(object? message)
		{
			return Loc.Text("chrome.setupFailedMessage", "Setup failed: {message}", ("message", message));
		}
	}

	public static class Common
	{
		public static string AFile => Loc.Text("common.aFile", "a file");

		public static string AFriend => Loc.Text("common.aFriend", "A friend");

		public static string APage => Loc.Text("common.aPage", "a page");

		public static string AWebsite => Loc.Text("common.aWebsite", "a website");

		public static string Account => Loc.Text("common.account", "Account");

		public static string ActivateSkill => Loc.Text("common.activateSkill", "Activate Skill");

		public static string Add => Loc.Text("common.add", "Add");

		public static string AddLabel => Loc.Text("common.addLabel", "Add label");

		public static string Afternoon => Loc.Text("common.afternoon", "Afternoon.");

		public static string AgentMessages => Loc.Text("common.agentMessages", "AGENT MESSAGES");

		public static string AgentMessages2 => Loc.Text("common.agentMessages2", "Agent messages");

		public static string Agents => Loc.Text("common.agents", "Agents");

		public static string AllSet => Loc.Text("common.allSet", "All set.");

		public static string AlwaysApprove => Loc.Text("common.alwaysApprove", "Always approve");

		public static string App => Loc.Text("common.app", "App");

		public static string AppUpdates => Loc.Text("common.appUpdates", "App updates");

		public static string Applying => Loc.Text("common.applying", "Applying…");

		public static string ApproveOnce => Loc.Text("common.approveOnce", "Approve once");

		public static string ArcadeAllStars => Loc.Text("common.arcadeAllStars", "Arcade All-Stars");

		public static string Archive => Loc.Text("common.archive", "Archive");

		public static string Audio => Loc.Text("common.audio", "Audio");

		public static string AutomateBusywork => Loc.Text("common.automateBusywork", "Automate busywork");

		public static string AvailableIntegrations => Loc.Text("common.availableIntegrations", "Available integrations");

		public static string Back => Loc.Text("common.back", "Back");

		public static string Balanced => Loc.Text("common.balanced", "Balanced");

		public static string Billing => Loc.Text("common.billing", "Billing");

		public static string BlackMagic => Loc.Text("common.blackMagic", "black magic");

		public static string BrightNatural => Loc.Text("common.brightNatural", "Bright & natural");

		public static string Calendar => Loc.Text("common.calendar", "Calendar");

		public static string CalmEven => Loc.Text("common.calmEven", "Calm & even");

		public static string Cancel => Loc.Text("common.cancel", "Cancel");

		public static string Canceled => Loc.Text("common.canceled", "Canceled");

		public static string Change => Loc.Text("common.change", "Change");

		public static string CheckForUpdates => Loc.Text("common.checkForUpdates", "Check for Updates…");

		public static string Checking => Loc.Text("common.checking", "Checking…");

		public static string Choose => Loc.Text("common.choose", "Choose");

		public static string Clear => Loc.Text("common.clear", "Clear");

		public static string Close => Loc.Text("common.close", "Close");

		public static string CloseEsc => Loc.Text("common.closeEsc", "Close (esc)");

		public static string CloudClub => Loc.Text("common.cloudClub", "Cloud Club");

		public static string Code => Loc.Text("common.code", "Code");

		public static string Command => Loc.Text("common.command", "Command");

		public static string Configure => Loc.Text("common.configure", "Configure");

		public static string Configured => Loc.Text("common.configured", "Configured");

		public static string Connect => Loc.Text("common.connect", "Connect");

		public static string Connected => Loc.Text("common.connected", "Connected");

		public static string Connecting => Loc.Text("common.connecting", "Connecting…");

		public static string Contacts => Loc.Text("common.contacts", "Contacts");

		public static string Continue => Loc.Text("common.continue", "Continue");

		public static string Copied => Loc.Text("common.copied", "Copied");

		public static string Copy => Loc.Text("common.copy", "Copy");

		public static string CopyMarkdown => Loc.Text("common.copyMarkdown", "Copy markdown");

		public static string Crisp => Loc.Text("common.crisp", "Crisp");

		public static string Data => Loc.Text("common.data", "Data");

		public static string Delete => Loc.Text("common.delete", "Delete");

		public static string DeleteForever => Loc.Text("common.deleteForever", "Delete forever");

		public static string Deleting => Loc.Text("common.deleting", "Deleting…");

		public static string Dictate => Loc.Text("common.dictate", "Dictate");

		public static string Dictation => Loc.Text("common.dictation", "Dictation");

		public static string Dictionary => Loc.Text("common.dictionary", "Dictionary");

		public static string DidntFinish => Loc.Text("common.didntFinish", "Didn't finish");

		public static string Disconnect => Loc.Text("common.disconnect", "Disconnect");

		public static string Disconnected => Loc.Text("common.disconnected", "Disconnected");

		public static string Disconnecting => Loc.Text("common.disconnecting", "Disconnecting…");

		public static string Dismiss => Loc.Text("common.dismiss", "Dismiss");

		public static string Document => Loc.Text("common.document", "Document");

		public static string Documents => Loc.Text("common.documents", "Documents");

		public static string Done => Loc.Text("common.done", "Done");

		public static string DreamyCloud => Loc.Text("common.dreamyCloud", "Dreamy Cloud");

		public static string Edit => Loc.Text("common.edit", "Edit");

		public static string EmailUs => Loc.Text("common.emailUs", "Email us");

		public static string Error => Loc.Text("common.error", "Error");

		public static string Evening => Loc.Text("common.evening", "Evening.");

		public static string EveryWeek => Loc.Text("common.everyWeek", "Every week");

		public static string Expressive => Loc.Text("common.expressive", "Expressive");

		public static string Failed => Loc.Text("common.failed", "Failed");

		public static string FilesFolders => Loc.Text("common.filesFolders", "Files & Folders");

		public static string FixPayment => Loc.Text("common.fixPayment", "Fix payment");

		public static string Folder => Loc.Text("common.folder", "Folder");

		public static string Free => Loc.Text("common.free", "Free");

		public static string Friendly => Loc.Text("common.friendly", "Friendly");

		public static string FullReport => Loc.Text("common.fullReport", "Full report");

		public static string GetDirections => Loc.Text("common.getDirections", "Get directions");

		public static string GetNewExtension => Loc.Text("common.getNewExtension", "Get new extension");

		public static string GettingStarted => Loc.Text("common.gettingStarted", "Getting started");

		public static string GettingStarted2 => Loc.Text("common.gettingStarted2", "Getting started…");

		public static string GoAhead => Loc.Text("common.goAhead", "Go ahead");

		public static string GoBack => Loc.Text("common.goBack", "Go back");

		public static string GotIt => Loc.Text("common.gotIt", "Got it");

		public static string GotIt2 => Loc.Text("common.gotIt2", "Got it!");

		public static string GrantMicrophone => Loc.Text("common.grantMicrophone", "Grant Microphone");

		public static string Granted => Loc.Text("common.granted", "Granted");

		public static string Granting => Loc.Text("common.granting", "Granting…");

		public static string HeyclickyIsThinking => Loc.Text("common.heyclickyIsThinking", "HeyClicky is thinking");

		public static string HiFriend => Loc.Text("common.hiFriend", "Hi, friend.");

		public static string Hold => Loc.Text("common.hold", "Hold");

		public static string Idle => Loc.Text("common.idle", "Idle");

		public static string IllDoIt => Loc.Text("common.illDoIt", "I'll do it");

		public static string ImDone => Loc.Text("common.imDone", "I'm done");

		public static string ImHeyclicky => Loc.Text("common.imHeyclicky", "I'm HeyClicky.");

		public static string Image => Loc.Text("common.image", "Image");

		public static string InstagramAd => Loc.Text("common.instagramAd", "Instagram Ad");

		public static string InstallRelaunch => Loc.Text("common.installRelaunch", "Install & Relaunch");

		public static string Integrations => Loc.Text("common.integrations", "Integrations");

		public static string Interrupted => Loc.Text("common.interrupted", "Interrupted");

		public static string InviteFriends => Loc.Text("common.inviteFriends", "Invite friends");

		public static string InviteYourFriendsAnd => Loc.Text("common.inviteYourFriendsAnd", "Invite your friends and earn.");

		public static string Join => Loc.Text("common.join", "Join");

		public static string Keep => Loc.Text("common.keep", "Keep");

		public static string KeepPro => Loc.Text("common.keepPro", "Keep Pro");

		public static string KeepingIt => Loc.Text("common.keepingIt", "Keeping it…");

		public static string KiCrew => Loc.Text("common.kiCrew", "Ki Crew");

		public static string LabelAs => Loc.Text("common.labelAs", "Label as");

		public static string Language => Loc.Text("common.language", "Language");

		public static string LightAiry => Loc.Text("common.lightAiry", "Light & airy");

		public static string Link => Loc.Text("common.link", "Link");

		public static string ListeningReleaseToSend => Loc.Text("common.listeningReleaseToSend", "Listening… release to send");

		public static string Lively => Loc.Text("common.lively", "Lively");

		public static string LoadingDocument => Loc.Text("common.loadingDocument", "Loading document…");

		public static string LoadingImage => Loc.Text("common.loadingImage", "Loading image…");

		public static string LoadingIntegrations => Loc.Text("common.loadingIntegrations", "Loading integrations");

		public static string LogOut => Loc.Text("common.logOut", "Log Out");

		public static string ManageSubscription => Loc.Text("common.manageSubscription", "Manage subscription");

		public static string Markdown => Loc.Text("common.markdown", "Markdown");

		public static string MarkdownTable => Loc.Text("common.markdownTable", "Markdown table");

		public static string Measured => Loc.Text("common.measured", "Measured");

		public static string MicSettings => Loc.Text("common.micSettings", "Mic settings");

		public static string Microphone => Loc.Text("common.microphone", "Microphone");

		public static string More => Loc.Text("common.more", "More");

		public static string Morning => Loc.Text("common.morning", "Morning.");

		public static string N1App => Loc.Text("common.n1App", "1 app");

		public static string Name => Loc.Text("common.name", "Name");

		public static string NeedsYou => Loc.Text("common.needsYou", "Needs you");

		public static string NeverMind => Loc.Text("common.neverMind", "Never mind");

		public static string New => Loc.Text("common.new", "New");

		public static string No => Loc.Text("common.no", "No");

		public static string NotConnected => Loc.Text("common.notConnected", "Not connected");

		public static string NotNow => Loc.Text("common.notNow", "Not now");

		public static string Off => Loc.Text("common.off", "Off");

		public static string On => Loc.Text("common.on", "On");

		public static string OnIt => Loc.Text("common.onIt", "On it.");

		public static string Open => Loc.Text("common.open", "Open");

		public static string OpenLink => Loc.Text("common.openLink", "Open link");

		public static string OpenSettings => Loc.Text("common.openSettings", "Open Settings");

		public static string Organization => Loc.Text("common.organization", "Organization");

		public static string Other => Loc.Text("common.other", "Other");

		public static string Partial => Loc.Text("common.partial", "Partial");

		public static string Pause => Loc.Text("common.pause", "Pause");

		public static string PauseHeyclicky => Loc.Text("common.pauseHeyclicky", "Pause HeyClicky");

		public static string Paused => Loc.Text("common.paused", "Paused");

		public static string Pdf => Loc.Text("common.pdf", "PDF");

		public static string Pinning => Loc.Text("common.pinning", "Pinning");

		public static string Plan => Loc.Text("common.plan", "Plan");

		public static string Popular => Loc.Text("common.popular", "Popular");

		public static string PuffPals => Loc.Text("common.puffPals", "Puff Pals");

		public static string Queued => Loc.Text("common.queued", "Queued");

		public static string QuitHeyclicky => Loc.Text("common.quitHeyclicky", "Quit HeyClicky");

		public static string ReadyToStart => Loc.Text("common.readyToStart", "Ready to start");

		public static string ReceivingAudio => Loc.Text("common.receivingAudio", "Receiving audio");

		public static string Reconnect => Loc.Text("common.reconnect", "Reconnect");

		public static string ReconnectRequired => Loc.Text("common.reconnectRequired", "Reconnect required");

		public static string Reconnecting => Loc.Text("common.reconnecting", "Reconnecting…");

		public static string Refresh => Loc.Text("common.refresh", "Refresh");

		public static string Remove => Loc.Text("common.remove", "Remove");

		public static string Researcher => Loc.Text("common.researcher", "Researcher");

		public static string Retry => Loc.Text("common.retry", "Retry");

		public static string Routine => Loc.Text("common.routine", "Routine");

		public static string RunNow => Loc.Text("common.runNow", "Run now");

		public static string Running => Loc.Text("common.running", "Running");

		public static string Save => Loc.Text("common.save", "Save");

		public static string SaveChanges => Loc.Text("common.saveChanges", "Save changes");

		public static string Saving => Loc.Text("common.saving", "Saving…");

		public static string SearchIntegrations => Loc.Text("common.searchIntegrations", "Search integrations");

		public static string SearchResults => Loc.Text("common.searchResults", "Search results");

		public static string Send => Loc.Text("common.send", "Send");

		public static string Sent => Loc.Text("common.sent", "Sent");

		public static string SetVolumeTo50 => Loc.Text("common.setVolumeTo50", "Set volume to 50%");

		public static string Shift => Loc.Text("common.shift", "Shift");

		public static string ShowInExplorer => Loc.Text("common.showInExplorer", "Show in Explorer");

		public static string ShowInFinder => Loc.Text("common.showInFinder", "Show in Finder");

		public static string ShowLess => Loc.Text("common.showLess", "Show less");

		public static string ShowMe => Loc.Text("common.showMe", "Show me");

		public static string ShowMeHow => Loc.Text("common.showMeHow", "Show me how");

		public static string SignInToConnect => Loc.Text("common.signInToConnect", "Sign in to connect integrations.");

		public static string SignInWithGoogle => Loc.Text("common.signInWithGoogle", "Sign in with Google");

		public static string Skip => Loc.Text("common.skip", "Skip");

		public static string Slides => Loc.Text("common.slides", "Slides");

		public static string Spreadsheet => Loc.Text("common.spreadsheet", "Spreadsheet");

		public static string Starting => Loc.Text("common.starting", "Starting");

		public static string StartingNow => Loc.Text("common.startingNow", "Starting now");

		public static string Stop => Loc.Text("common.stop", "Stop");

		public static string Stopped => Loc.Text("common.stopped", "Stopped.");

		public static string StorybookSpirits => Loc.Text("common.storybookSpirits", "Storybook Spirits");

		public static string SwitchNow => Loc.Text("common.switchNow", "Switch now");

		public static string Switching => Loc.Text("common.switching", "Switching…");

		public static string SystemDefault => Loc.Text("common.systemDefault", "System Default");

		public static string TalkToHeyclicky => Loc.Text("common.talkToHeyclicky", "Talk to HeyClicky");

		public static string Team => Loc.Text("common.team", "Team");

		public static string Text => Loc.Text("common.text", "Text");

		public static string TextMode => Loc.Text("common.textMode", "Text mode");

		public static string TheWeb => Loc.Text("common.theWeb", "the web");

		public static string Thinking => Loc.Text("common.thinking", "Thinking…");

		public static string ThisDocumentCouldntBe => Loc.Text("common.thisDocumentCouldntBe", "This document couldn’t be loaded.");

		public static string ThisMonth => Loc.Text("common.thisMonth", "THIS MONTH");

		public static string ThisMonth2 => Loc.Text("common.thisMonth2", "This month");

		public static string Today => Loc.Text("common.today", "Today");

		public static string TryAgain => Loc.Text("common.tryAgain", "Try again");

		public static string Unavailable => Loc.Text("common.unavailable", "Unavailable");

		public static string UnavailableMicrophone => Loc.Text("common.unavailableMicrophone", "Unavailable Microphone");

		public static string Unlimited => Loc.Text("common.unlimited", "Unlimited");

		public static string Unmute => Loc.Text("common.unmute", "Unmute");

		public static string Unpin => Loc.Text("common.unpin", "Unpin");

		public static string UpNext => Loc.Text("common.upNext", "Up next");

		public static string UpdateApp => Loc.Text("common.updateApp", "Update app");

		public static string UpdateAvailable => Loc.Text("common.updateAvailable", "Update available");

		public static string Upgrade => Loc.Text("common.upgrade", "Upgrade");

		public static string UpgradeHeyclicky => Loc.Text("common.upgradeHeyclicky", "Upgrade HeyClicky");

		public static string Video => Loc.Text("common.video", "Video");

		public static string VoiceMessages => Loc.Text("common.voiceMessages", "VOICE MESSAGES");

		public static string Waiting => Loc.Text("common.waiting", "Waiting…");

		public static string WarmDefault => Loc.Text("common.warmDefault", "Warm default");

		public static string Warmer => Loc.Text("common.warmer", "Warmer");

		public static string WebBuilder => Loc.Text("common.webBuilder", "Web builder");

		public static string WebPage => Loc.Text("common.webPage", "Web page");

		public static string Working => Loc.Text("common.working", "Working");

		public static string XAd => Loc.Text("common.xAd", "X Ad");

		public static string Yes => Loc.Text("common.yes", "Yes");

		public static string Yesterday => Loc.Text("common.yesterday", "Yesterday");

		public static string YouGet => Loc.Text("common.youGet", "You get");

		public static string YourApps => Loc.Text("common.yourApps", "your apps");

		public static string YourCalendar => Loc.Text("common.yourCalendar", "your calendar");

		public static string YourEmail => Loc.Text("common.yourEmail", "your email");

		public static string YourJob => Loc.Text("common.yourJob", "Your job");

		public static string YourTurn => Loc.Text("common.yourTurn", "Your turn");

		public static string YourVolumeIsAt => Loc.Text("common.yourVolumeIsAt", "Your volume is at zero");

		public static string YoutubeAd => Loc.Text("common.youtubeAd", "YouTube Ad");

		public static string AddFilesToPlace(object? files, object? place)
		{
			return Loc.Text("common.addFilesToPlace", "Add {files} to {place}?", ("files", files), ("place", place));
		}

		public static string AddTo(object? browserName)
		{
			return Loc.Text("common.addTo", "Add to {browserName}", ("browserName", browserName));
		}

		public static string AfternoonFirstName(object? firstName)
		{
			return Loc.Text("common.afternoonFirstName", "Afternoon, {firstName}.", ("firstName", firstName));
		}

		public static string And(object? shown, object? count)
		{
			return Loc.Text("common.and", "{shown} and {count}", ("shown", shown), ("count", count));
		}

		public static string AndMore(object? shown, object? others)
		{
			return Loc.Text("common.andMore", "{shown} and {others} more", ("shown", shown), ("others", others));
		}

		public static string Apps(object? limit)
		{
			return Loc.Text("common.apps", "{limit} apps", ("limit", limit));
		}

		public static string CapThisMonth(object? cap)
		{
			return Loc.Text("common.capThisMonth", "/ {cap} this month", ("cap", cap));
		}

		public static string Checked(object? @object)
		{
			return Loc.Text("common.checked", "checked {object}", ("object", @object));
		}

		public static string CheckingObject(object? @object)
		{
			return Loc.Text("common.checkingObject", "checking {object}", ("object", @object));
		}

		public static string ClickyNameIsDone(object? clickyName)
		{
			return Loc.Text("common.clickyNameIsDone", "{clickyName} is done.", ("clickyName", clickyName));
		}

		public static string Count(object? filledCount)
		{
			return Loc.Text("common.count", "Count: {filledCount}", ("filledCount", filledCount));
		}

		public static string CountMore(long count)
		{
			return Loc.Text("common.countMore", "{count, plural, one {# more} other {# more}}", ("count", count));
		}

		public static string CreatedIn(object? name)
		{
			return Loc.Text("common.createdIn", "created in {name}", ("name", name));
		}

		public static string CreatedNInName(long n, object? name)
		{
			return Loc.Text("common.createdNInName", "{n, plural, one {created # in {name}} other {created # in {name}}}", ("n", n), ("name", name));
		}

		public static string CreatingIn(object? name)
		{
			return Loc.Text("common.creatingIn", "creating in {name}", ("name", name));
		}

		public static string CreatingNInName(long n, object? name)
		{
			return Loc.Text("common.creatingNInName", "{n, plural, one {creating # in {name}} other {creating # in {name}}}", ("n", n), ("name", name));
		}

		public static string CustomerDiscountPercentOff(object? customerDiscountPercent)
		{
			return Loc.Text("common.customerDiscountPercentOff", "{customerDiscountPercent} off", ("customerDiscountPercent", customerDiscountPercent));
		}

		public static string DeletedIn(object? name)
		{
			return Loc.Text("common.deletedIn", "deleted in {name}", ("name", name));
		}

		public static string DeletedNInName(long n, object? name)
		{
			return Loc.Text("common.deletedNInName", "{n, plural, one {deleted # in {name}} other {deleted # in {name}}}", ("n", n), ("name", name));
		}

		public static string DeletingIn(object? name)
		{
			return Loc.Text("common.deletingIn", "deleting in {name}", ("name", name));
		}

		public static string DeletingNInName(long n, object? name)
		{
			return Loc.Text("common.deletingNInName", "{n, plural, one {deleting # in {name}} other {deleting # in {name}}}", ("n", n), ("name", name));
		}

		public static string DisconnectDisplayName(object? displayName)
		{
			return Loc.Text("common.disconnectDisplayName", "Disconnect {displayName}?", ("displayName", displayName));
		}

		public static string DisplayNameAccount(object? displayName)
		{
			return Loc.Text("common.displayNameAccount", "{displayName} account", ("displayName", displayName));
		}

		public static string DisplayNameAccountPosition(object? displayName, object? positionWithinApp)
		{
			return Loc.Text("common.displayNameAccountPosition", "{displayName} account {positionWithinApp}", ("displayName", displayName), ("positionWithinApp", positionWithinApp));
		}

		public static string Drew(object? title)
		{
			return Loc.Text("common.drew", "Drew {title}", ("title", title));
		}

		public static string EveningFirstName(object? firstName)
		{
			return Loc.Text("common.eveningFirstName", "Evening, {firstName}.", ("firstName", firstName));
		}

		public static string EveryDays(long d)
		{
			return Loc.Text("common.everyDays", "{d, plural, =1 {Every day} other {Every # days}}", ("d", d));
		}

		public static string EveryHours(long h)
		{
			return Loc.Text("common.everyHours", "{h, plural, =1 {Every hour} other {Every # hours}}", ("h", h));
		}

		public static string EveryMin(object? minutes)
		{
			return Loc.Text("common.everyMin", "Every {minutes} min", ("minutes", minutes));
		}

		public static string Finished(object? name)
		{
			return Loc.Text("common.finished", "Finished {name}", ("name", name));
		}

		public static string FirstMonths(long count)
		{
			return Loc.Text("common.firstMonths", "{count, plural, =1 {first month} other {first # months}}", ("count", count));
		}

		public static string From(object? was)
		{
			return Loc.Text("common.from", "from {was}", ("was", was));
		}

		public static string Hi(object? firstName)
		{
			return Loc.Text("common.hi", "Hi, {firstName}.", ("firstName", firstName));
		}

		public static string IsDone(object? who)
		{
			return Loc.Text("common.isDone", "{who} is done", ("who", who));
		}

		public static string IsReady(object? name)
		{
			return Loc.Text("common.isReady", "{name} is ready", ("name", name));
		}

		public static string LastChecked(object? shortened)
		{
			return Loc.Text("common.lastChecked", " Last checked {shortened}.", ("shortened", shortened));
		}

		public static string MonthsPlural(long months)
		{
			return Loc.Text("common.monthsPlural", "{months, plural, one {# month} other {# months}}", ("months", months));
		}

		public static string MorningFirstName(object? firstName)
		{
			return Loc.Text("common.morningFirstName", "Morning, {firstName}.", ("firstName", firstName));
		}

		public static string NamesNames2AndNames3(object? names, object? names2, object? names3)
		{
			return Loc.Text("common.namesNames2AndNames3", "{names}, {names2} and {names3}", ("names", names), ("names2", names2), ("names3", names3));
		}

		public static string NeedsOneStepOn(object? clickyName, object? lowered)
		{
			return Loc.Text("common.needsOneStepOn", "{clickyName} needs one step on your PC: {lowered} Want me to do it?", ("clickyName", clickyName), ("lowered", lowered));
		}

		public static string NothingMatches(object? searchText)
		{
			return Loc.Text("common.nothingMatches", "Nothing matches \"{searchText}\".", ("searchText", searchText));
		}

		public static string Of(object? goal)
		{
			return Loc.Text("common.of", "of {goal}", ("goal", goal));
		}

		public static string OfSites(object? sitesDone, long siteCount)
		{
			return Loc.Text("common.ofSites", "{siteCount, plural, one {{sitesDone} of # site} other {{sitesDone} of # sites}}", ("sitesDone", sitesDone), ("siteCount", siteCount));
		}

		public static string OpenLastPathComponent(object? lastPathComponent)
		{
			return Loc.Text("common.openLastPathComponent", "Open {lastPathComponent}", ("lastPathComponent", lastPathComponent));
		}

		public static string OpenNameKindLabel(object? name, object? kindLabel)
		{
			return Loc.Text("common.openNameKindLabel", "Open {name}, {kindLabel}", ("name", name), ("kindLabel", kindLabel));
		}

		public static string PauseTitle(object? title)
		{
			return Loc.Text("common.pauseTitle", "Pause {title}", ("title", title));
		}

		public static string People(long count)
		{
			return Loc.Text("common.people", "{count, plural, one {# person} other {# people}}", ("count", count));
		}

		public static string Read(object? @object)
		{
			return Loc.Text("common.read", "read {object}", ("object", @object));
		}

		public static string Reading(object? @object)
		{
			return Loc.Text("common.reading", "reading {object}", ("object", @object));
		}

		public static string Referrals(long count, object? planName)
		{
			return Loc.Text("common.referrals", "{count, plural, one {# {planName} referral} other {# {planName} referrals}}", ("count", count), ("planName", planName));
		}

		public static string ResetFor(object? priceDisplay)
		{
			return Loc.Text("common.resetFor", "Reset for {priceDisplay}", ("priceDisplay", priceDisplay));
		}

		public static string Resets(object? clickyCreditsFormatting)
		{
			return Loc.Text("common.resets", "Resets {clickyCreditsFormatting}", ("clickyCreditsFormatting", clickyCreditsFormatting));
		}

		public static string Run(object? title, object? runNumber)
		{
			return Loc.Text("common.run", "{title} · run {runNumber}", ("title", title), ("runNumber", runNumber));
		}

		public static string Searched(object? @object)
		{
			return Loc.Text("common.searched", "searched {object}", ("object", @object));
		}

		public static string Searches(long searchCount)
		{
			return Loc.Text("common.searches", "{searchCount, plural, one {# search} other {# searches}}", ("searchCount", searchCount));
		}

		public static string Searching(object? @object)
		{
			return Loc.Text("common.searching", "searching {object}", ("object", @object));
		}

		public static string SendingIn(object? name)
		{
			return Loc.Text("common.sendingIn", "sending in {name}", ("name", name));
		}

		public static string SendingNInName(long n, object? name)
		{
			return Loc.Text("common.sendingNInName", "{n, plural, one {sending # in {name}} other {sending # in {name}}}", ("n", n), ("name", name));
		}

		public static string SentIn(object? name)
		{
			return Loc.Text("common.sentIn", "sent in {name}", ("name", name));
		}

		public static string SentNInName(long n, object? name)
		{
			return Loc.Text("common.sentNInName", "{n, plural, one {sent # in {name}} other {sent # in {name}}}", ("n", n), ("name", name));
		}

		public static string ShowAll(long count)
		{
			return Loc.Text("common.showAll", "{count, plural, other {Show all #}}", ("count", count));
		}

		public static string Sites(long siteCount)
		{
			return Loc.Text("common.sites", "{siteCount, plural, one {# site} other {# sites}}", ("siteCount", siteCount));
		}

		public static string SitesPlural(long siteCount)
		{
			return Loc.Text("common.sitesPlural", "{siteCount, plural, one {# site} other {# sites}}", ("siteCount", siteCount));
		}

		public static string StepOfTotal(object? step, object? total)
		{
			return Loc.Text("common.stepOfTotal", "{step} of {total}", ("step", step), ("total", total));
		}

		public static string TheirOf(object? customerDiscountMonths, object? terms)
		{
			return Loc.Text("common.theirOf", "Their {customerDiscountMonths} of {terms}.", ("customerDiscountMonths", customerDiscountMonths), ("terms", terms));
		}

		public static string TitleIsReady(object? title)
		{
			return Loc.Text("common.titleIsReady", "{title} is ready.", ("title", title));
		}

		public static string TodayTime(object? time)
		{
			return Loc.Text("common.todayTime", "today {time}", ("time", time));
		}

		public static string Tomorrow(object? time)
		{
			return Loc.Text("common.tomorrow", "tomorrow {time}", ("time", time));
		}

		public static string UpdatedIn(object? name)
		{
			return Loc.Text("common.updatedIn", "updated in {name}", ("name", name));
		}

		public static string UpdatedNInName(long n, object? name)
		{
			return Loc.Text("common.updatedNInName", "{n, plural, one {updated # in {name}} other {updated # in {name}}}", ("n", n), ("name", name));
		}

		public static string UpdatingIn(object? name)
		{
			return Loc.Text("common.updatingIn", "updating in {name}", ("name", name));
		}

		public static string UpdatingNInName(long n, object? name)
		{
			return Loc.Text("common.updatingNInName", "{n, plural, one {updating # in {name}} other {updating # in {name}}}", ("n", n), ("name", name));
		}

		public static string WorkedIn(object? name)
		{
			return Loc.Text("common.workedIn", "worked in {name}", ("name", name));
		}

		public static string WorkedNInName(long n, object? name)
		{
			return Loc.Text("common.workedNInName", "{n, plural, one {worked # in {name}} other {worked # in {name}}}", ("n", n), ("name", name));
		}

		public static string WorkedOn(object? @object)
		{
			return Loc.Text("common.workedOn", "worked on {object}", ("object", @object));
		}

		public static string WorkingIn(object? name)
		{
			return Loc.Text("common.workingIn", "working in {name}", ("name", name));
		}

		public static string WorkingNInName(long n, object? name)
		{
			return Loc.Text("common.workingNInName", "{n, plural, one {working # in {name}} other {working # in {name}}}", ("n", n), ("name", name));
		}

		public static string WorkingOn(object? @object)
		{
			return Loc.Text("common.workingOn", "working on {object}", ("object", @object));
		}

		public static string YoureOn(object? planDisplayName)
		{
			return Loc.Text("common.youreOn", "You're on {planDisplayName}.", ("planDisplayName", planDisplayName));
		}
	}

	public static class Dictation
	{
		public static string Afrikaans => Loc.Text("dictation.afrikaans", "Afrikaans");

		public static string Albanian => Loc.Text("dictation.albanian", "Albanian");

		public static string Amharic => Loc.Text("dictation.amharic", "Amharic");

		public static string Arabic => Loc.Text("dictation.arabic", "Arabic");

		public static string Armenian => Loc.Text("dictation.armenian", "Armenian");

		public static string Aromanian => Loc.Text("dictation.aromanian", "Aromanian");

		public static string Assamese => Loc.Text("dictation.assamese", "Assamese");

		public static string AutoDetect => Loc.Text("dictation.autoDetect", "Auto-detect");

		public static string Awadhi => Loc.Text("dictation.awadhi", "Awadhi");

		public static string Azerbaijani => Loc.Text("dictation.azerbaijani", "Azerbaijani");

		public static string Balinese => Loc.Text("dictation.balinese", "Balinese");

		public static string Banjar => Loc.Text("dictation.banjar", "Banjar");

		public static string Bashkir => Loc.Text("dictation.bashkir", "Bashkir");

		public static string Basque => Loc.Text("dictation.basque", "Basque");

		public static string Belarusian => Loc.Text("dictation.belarusian", "Belarusian");

		public static string Bemba => Loc.Text("dictation.bemba", "Bemba");

		public static string Bengali => Loc.Text("dictation.bengali", "Bengali");

		public static string Bhojpuri => Loc.Text("dictation.bhojpuri", "Bhojpuri");

		public static string Bosnian => Loc.Text("dictation.bosnian", "Bosnian");

		public static string Buginese => Loc.Text("dictation.buginese", "Buginese");

		public static string Bulgarian => Loc.Text("dictation.bulgarian", "Bulgarian");

		public static string Burmese => Loc.Text("dictation.burmese", "Burmese");

		public static string Cantonese => Loc.Text("dictation.cantonese", "Cantonese");

		public static string CapeVerdeanCreole => Loc.Text("dictation.capeVerdeanCreole", "Cape Verdean Creole");

		public static string Catalan => Loc.Text("dictation.catalan", "Catalan");

		public static string Cebuano => Loc.Text("dictation.cebuano", "Cebuano");

		public static string CentralKurdish => Loc.Text("dictation.centralKurdish", "Central Kurdish");

		public static string Chhattisgarhi => Loc.Text("dictation.chhattisgarhi", "Chhattisgarhi");

		public static string Chinese => Loc.Text("dictation.chinese", "Chinese");

		public static string ChineseTraditional => Loc.Text("dictation.chineseTraditional", "Chinese (Traditional)");

		public static string CopiedToYourClipboard => Loc.Text("dictation.copiedToYourClipboard", "Copied to your clipboard");

		public static string CouldNotAttachThe => Loc.Text("dictation.couldNotAttachThe", "Could not attach the microphone to the capture session.");

		public static string CouldNotAttachTheAudioData => Loc.Text("dictation.couldNotAttachTheAudioData", "Could not attach the audio data output to the capture session.");

		public static string CouldntReachHeyclickysServers => Loc.Text("dictation.couldntReachHeyclickysServers", "Couldn't reach HeyClicky's servers.");

		public static string CouldntStartTheMicrophone => Loc.Text("dictation.couldntStartTheMicrophone", "Couldn't start the microphone.");

		public static string CouldntStartVoiceInput => Loc.Text("dictation.couldntStartVoiceInput", "couldn't start voice input. try again.");

		public static string CouldntTranscribeThatTry => Loc.Text("dictation.couldntTranscribeThatTry", "couldn't transcribe that. try again.");

		public static string CrimeanTatar => Loc.Text("dictation.crimeanTatar", "Crimean Tatar");

		public static string Croatian => Loc.Text("dictation.croatian", "Croatian");

		public static string CtrlOption => Loc.Text("dictation.ctrlOption", "ctrl + option");

		public static string CtrlOptionSpace => Loc.Text("dictation.ctrlOptionSpace", "ctrl + option + space");

		public static string Czech => Loc.Text("dictation.czech", "Czech");

		public static string Danish => Loc.Text("dictation.danish", "Danish");

		public static string Dari => Loc.Text("dictation.dari", "Dari");

		public static string Dictating => Loc.Text("dictation.dictating", "Dictating");

		public static string DictatingHandsFree => Loc.Text("dictation.dictatingHandsFree", "Dictating (hands-free)");

		public static string DictationFailedTryAgain => Loc.Text("dictation.dictationFailedTryAgain", "Dictation failed. Try again");

		public static string Dutch => Loc.Text("dictation.dutch", "Dutch");

		public static string EnableAccessibilityForHeyclicky => Loc.Text("dictation.enableAccessibilityForHeyclicky", "Enable Accessibility for HeyClicky to insert dictation.");

		public static string English => Loc.Text("dictation.english", "English");

		public static string Estonian => Loc.Text("dictation.estonian", "Estonian");

		public static string Finnish => Loc.Text("dictation.finnish", "Finnish");

		public static string French => Loc.Text("dictation.french", "French");

		public static string Galician => Loc.Text("dictation.galician", "Galician");

		public static string Ganda => Loc.Text("dictation.ganda", "Ganda");

		public static string Georgian => Loc.Text("dictation.georgian", "Georgian");

		public static string German => Loc.Text("dictation.german", "German");

		public static string Greek => Loc.Text("dictation.greek", "Greek");

		public static string Guarani => Loc.Text("dictation.guarani", "Guarani");

		public static string Gujarati => Loc.Text("dictation.gujarati", "Gujarati");

		public static string HaitianCreole => Loc.Text("dictation.haitianCreole", "Haitian Creole");

		public static string Hausa => Loc.Text("dictation.hausa", "Hausa");

		public static string Hebrew => Loc.Text("dictation.hebrew", "Hebrew");

		public static string Hindi => Loc.Text("dictation.hindi", "Hindi");

		public static string HoldYourShortcutSpeak => Loc.Text("dictation.holdYourShortcutSpeak", "Hold your shortcut, speak, then release. HeyClicky cleans up what you said and types it into any text field for you.");

		public static string Hungarian => Loc.Text("dictation.hungarian", "Hungarian");

		public static string ICantHearYour => Loc.Text("dictation.iCantHearYour", "I can't hear your microphone. Is it muted or unplugged?");

		public static string Icelandic => Loc.Text("dictation.icelandic", "Icelandic");

		public static string Igbo => Loc.Text("dictation.igbo", "Igbo");

		public static string Ilocano => Loc.Text("dictation.ilocano", "Ilocano");

		public static string Indonesian => Loc.Text("dictation.indonesian", "Indonesian");

		public static string IntroducingDictationInHeyclicky => Loc.Text("dictation.introducingDictationInHeyclicky", "Introducing dictation in HeyClicky");

		public static string InvalidDictationResponse => Loc.Text("dictation.invalidDictationResponse", "Invalid dictation response.");

		public static string Italian => Loc.Text("dictation.italian", "Italian");

		public static string Japanese => Loc.Text("dictation.japanese", "Japanese");

		public static string Javanese => Loc.Text("dictation.javanese", "Javanese");

		public static string Kannada => Loc.Text("dictation.kannada", "Kannada");

		public static string Kazakh => Loc.Text("dictation.kazakh", "Kazakh");

		public static string Khmer => Loc.Text("dictation.khmer", "Khmer");

		public static string Kinyarwanda => Loc.Text("dictation.kinyarwanda", "Kinyarwanda");

		public static string Kongo => Loc.Text("dictation.kongo", "Kongo");

		public static string Korean => Loc.Text("dictation.korean", "Korean");

		public static string Kyrgyz => Loc.Text("dictation.kyrgyz", "Kyrgyz");

		public static string Lao => Loc.Text("dictation.lao", "Lao");

		public static string Latgalian => Loc.Text("dictation.latgalian", "Latgalian");

		public static string Latvian => Loc.Text("dictation.latvian", "Latvian");

		public static string Lingala => Loc.Text("dictation.lingala", "Lingala");

		public static string Lithuanian => Loc.Text("dictation.lithuanian", "Lithuanian");

		public static string Luxembourgish => Loc.Text("dictation.luxembourgish", "Luxembourgish");

		public static string Macedonian => Loc.Text("dictation.macedonian", "Macedonian");

		public static string Magahi => Loc.Text("dictation.magahi", "Magahi");

		public static string Maithili => Loc.Text("dictation.maithili", "Maithili");

		public static string Malay => Loc.Text("dictation.malay", "Malay");

		public static string Malayalam => Loc.Text("dictation.malayalam", "Malayalam");

		public static string Maltese => Loc.Text("dictation.maltese", "Maltese");

		public static string Marathi => Loc.Text("dictation.marathi", "Marathi");

		public static string MicrophonePermissionIsRequired => Loc.Text("dictation.microphonePermissionIsRequired", "microphone permission is required for push to talk.");

		public static string Minangkabau => Loc.Text("dictation.minangkabau", "Minangkabau");

		public static string Mizo => Loc.Text("dictation.mizo", "Mizo");

		public static string Mongolian => Loc.Text("dictation.mongolian", "Mongolian");

		public static string Nepali => Loc.Text("dictation.nepali", "Nepali");

		public static string NoMicrophoneAvailableTo => Loc.Text("dictation.noMicrophoneAvailableTo", "No microphone available to capture from.");

		public static string Norwegian => Loc.Text("dictation.norwegian", "Norwegian Bokmål");

		public static string NorwegianNynorsk => Loc.Text("dictation.norwegianNynorsk", "Norwegian Nynorsk");

		public static string NotSet => Loc.Text("dictation.notSet", "Not set");

		public static string Nyanja => Loc.Text("dictation.nyanja", "Nyanja");

		public static string Odia => Loc.Text("dictation.odia", "Odia");

		public static string Pangasinan => Loc.Text("dictation.pangasinan", "Pangasinan");

		public static string Pashto => Loc.Text("dictation.pashto", "Pashto");

		public static string Persian => Loc.Text("dictation.persian", "Persian");

		public static string PleaseSignInTo => Loc.Text("dictation.pleaseSignInTo", "Please sign in to use dictation.");

		public static string Polish => Loc.Text("dictation.polish", "Polish");

		public static string Portuguese => Loc.Text("dictation.portuguese", "Portuguese");

		public static string PressTheModifiersYou => Loc.Text("dictation.pressTheModifiersYou", "Press the modifiers you want…");

		public static string PressVToPaste => Loc.Text("dictation.pressVToPaste", "Press ⌘V to paste");

		public static string Punjabi => Loc.Text("dictation.punjabi", "Punjabi");

		public static string Romanian => Loc.Text("dictation.romanian", "Romanian");

		public static string Russian => Loc.Text("dictation.russian", "Russian");

		public static string Serbian => Loc.Text("dictation.serbian", "Serbian");

		public static string ShiftControl => Loc.Text("dictation.shiftControl", "shift + control");

		public static string ShiftControlSpace => Loc.Text("dictation.shiftControlSpace", "shift + control + space");

		public static string ShiftFn => Loc.Text("dictation.shiftFn", "shift + fn");

		public static string Shortcut => Loc.Text("dictation.shortcut", "Shortcut");

		public static string Sindhi => Loc.Text("dictation.sindhi", "Sindhi");

		public static string Sinhala => Loc.Text("dictation.sinhala", "Sinhala");

		public static string Slovak => Loc.Text("dictation.slovak", "Slovak");

		public static string Slovenian => Loc.Text("dictation.slovenian", "Slovenian");

		public static string Somali => Loc.Text("dictation.somali", "Somali");

		public static string Spanish => Loc.Text("dictation.spanish", "Spanish");

		public static string SpeechRecognitionPermissionIs => Loc.Text("dictation.speechRecognitionPermissionIs", "speech recognition permission is required for push to talk.");

		public static string Swahili => Loc.Text("dictation.swahili", "Swahili");

		public static string Swati => Loc.Text("dictation.swati", "Swati");

		public static string Swedish => Loc.Text("dictation.swedish", "Swedish");

		public static string Tajik => Loc.Text("dictation.tajik", "Tajik");

		public static string Tamil => Loc.Text("dictation.tamil", "Tamil");

		public static string Telugu => Loc.Text("dictation.telugu", "Telugu");

		public static string Thai => Loc.Text("dictation.thai", "Thai");

		public static string ThatMatchesOneOf => Loc.Text("dictation.thatMatchesOneOf", "That matches one of your HeyClicky shortcuts. Pick a different combo.");

		public static string Tigrinya => Loc.Text("dictation.tigrinya", "Tigrinya");

		public static string Transcribing => Loc.Text("dictation.transcribing", "Transcribing");

		public static string Turkish => Loc.Text("dictation.turkish", "Turkish");

		public static string Ukrainian => Loc.Text("dictation.ukrainian", "Ukrainian");

		public static string Urdu => Loc.Text("dictation.urdu", "Urdu");

		public static string Uyghur => Loc.Text("dictation.uyghur", "Uyghur");

		public static string Uzbek => Loc.Text("dictation.uzbek", "Uzbek");

		public static string Vietnamese => Loc.Text("dictation.vietnamese", "Vietnamese");

		public static string Yoruba => Loc.Text("dictation.yoruba", "Yoruba");

		public static string DictationFailedHttp(object? statusCode, object? body)
		{
			return Loc.Text("dictation.dictationFailedHttp", "Dictation failed (HTTP {statusCode}): {body}", ("statusCode", statusCode), ("body", body));
		}

		public static string PushToTalk(object? pushToTalkDisplayText)
		{
			return Loc.Text("dictation.pushToTalk", "push to talk ({pushToTalkDisplayText})", ("pushToTalkDisplayText", pushToTalkDisplayText));
		}
	}

	public static class Drawing
	{
		public static string Asked => Loc.Text("drawing.asked", "Asked");

		public static string BeingTestedGpt6 => Loc.Text("drawing.beingTestedGpt6", "Being tested: GPT-6.1 Terra at medium effort on OpenAI's fast processing. Terra is half Sol's price ($1 / $5), so fast costs what standard Sol does. Slower to its first word on drawings.");

		public static string Download => Loc.Text("drawing.download", "Download");

		public static string ExperimentalDeepseekV41 => Loc.Text("drawing.experimentalDeepseekV41", "Experimental: DeepSeek V4.1 Flash 1017 through OpenRouter at high effort: more thinking before it speaks. No connected-app reads or drive. Not tuned for one brain.");

		public static string ExperimentalDeepseeksNewestModel => Loc.Text("drawing.experimentalDeepseeksNewestModel", "Experimental: DeepSeek's newest model (V4.1 Flash, the Oct 17 snapshot) through OpenRouter, at medium effort ($0.15 / $0.60 per million tokens). No connected-app reads or drive. Not tuned for one brain.");

		public static string ExperimentalTheSameTurn => Loc.Text("drawing.experimentalTheSameTurn", "Experimental: the same turn on Claude Sonnet 5.5 (low effort). Not tuned for one brain.");

		public static string ExperimentalTheSameTurnOnClaude => Loc.Text("drawing.experimentalTheSameTurnOnClaude", "Experimental: the same turn on Claude Opus 5.5 (low effort, $4 / $20). Not tuned for one brain.");

		public static string ExperimentalTheSameTurnOnClaudeHaiku5 => Loc.Text("drawing.experimentalTheSameTurnOnClaudeHaiku5", "Experimental: the same turn on Claude Haiku 5.5 (low effort, adaptive thinking). Not tuned for one brain; it can take ~10 s before it speaks in a drawing turn.");

		public static string FullScreen => Loc.Text("drawing.fullScreen", "Full screen");

		public static string Gpt61Sol => Loc.Text("drawing.gpt61Sol", "GPT-6.1 Sol at low effort on OpenAI's fast processing: quicker, at twice the price.");

		public static string Gpt61SolAtHigh => Loc.Text("drawing.gpt61SolAtHigh", "GPT-6.1 Sol at high effort on Ultrafast: the most thinking before it speaks, six times the price. Reasoning isn't carried between turns at high.");

		public static string Gpt61SolAtLow => Loc.Text("drawing.gpt61SolAtLow", "GPT-6.1 Sol at low effort ($2 / $10 per million tokens): the default until Oct 20. Simpler pictures on hard questions.");

		public static string Gpt61SolAtLowEffortOn => Loc.Text("drawing.gpt61SolAtLowEffortOn", "GPT-6.1 Sol at low effort on OpenAI's Ultrafast tier: up to ~300 tokens a second, at six times the price ($12 / $60 per million tokens).");

		public static string Gpt61SolAtMedium => Loc.Text("drawing.gpt61SolAtMedium", "GPT-6.1 Sol at medium effort on Ultrafast. More thinking, still fast to write, six times the price.");

		public static string Gpt61SolAtMediumEffortClearer => Loc.Text("drawing.gpt61SolAtMediumEffortClearer", "GPT-6.1 Sol at medium effort. Clearer pictures on hard questions, as quick to speak as low, about 13% more per turn.");

		public static string InDownloads => Loc.Text("drawing.inDownloads", "In Downloads");

		public static string OnIt => Loc.Text("drawing.onIt", "On it");

		public static string PauseSpace => Loc.Text("drawing.pauseSpace", "Pause (space)");

		public static string PinToTheSide => Loc.Text("drawing.pinToTheSide", "Pin to the side of the screen");

		public static string PinnedCard => Loc.Text("drawing.pinnedCard", "Pinned card");

		public static string PlayAgain => Loc.Text("drawing.playAgain", "Play again");

		public static string PlayItFullScreen => Loc.Text("drawing.playItFullScreen", "Play it full screen over your screen");

		public static string PlayItInA => Loc.Text("drawing.playItInA", "Play it in a window");

		public static string PlayOnAWhite => Loc.Text("drawing.playOnAWhite", "Play on a white board");

		public static string PlaySpace => Loc.Text("drawing.playSpace", "Play (space)");

		public static string Recording0000 => Loc.Text("drawing.recording0000", "Recording 0:00 / 0:00");

		public static string RecordingItAsIt => Loc.Text("drawing.recordingItAsIt", "Recording it as it plays…");

		public static string RemoveFromChat => Loc.Text("drawing.removeFromChat", "Remove from chat");

		public static string RemoveFromTheChat => Loc.Text("drawing.removeFromTheChat", "Remove from the chat (it stays in Drawings)");

		public static string SaveDrawing => Loc.Text("drawing.saveDrawing", "Save drawing");

		public static string SaveThisDrawingAs => Loc.Text("drawing.saveThisDrawingAs", "Save this drawing as a video in your Downloads folder (it plays through once while it records)");

		public static string SavingTheVideo => Loc.Text("drawing.savingTheVideo", "Saving the video…");

		public static string ShowBig => Loc.Text("drawing.showBig", "Show Big");

		public static string ShowTheVideoIn => Loc.Text("drawing.showTheVideoIn", "Show the video in Finder");

		public static string ShowTheVideoInExplorer => Loc.Text("drawing.showTheVideoInExplorer", "Show the video in Explorer");

		public static string TakeTheDrawingOff => Loc.Text("drawing.takeTheDrawingOff", "Take the drawing off the screen (or press Escape)");

		public static string DrawingText(object? title)
		{
			return Loc.Text("drawing.drawing", "Drawing: {title}", ("title", title));
		}

		public static string KeepInHomeDrawings(object? saveTitle)
		{
			return Loc.Text("drawing.keepInHomeDrawings", "Keep “{saveTitle}” in Home → Drawings", ("saveTitle", saveTitle));
		}

		public static string PinnedCardTitle(object? title)
		{
			return Loc.Text("drawing.pinnedCardTitle", "Pinned card: {title}", ("title", title));
		}

		public static string PlayAgainInA(object? title)
		{
			return Loc.Text("drawing.playAgainInA", "Play “{title}” again in a window", ("title", title));
		}

		public static string Recording(object? position, object? duration)
		{
			return Loc.Text("drawing.recording", "Recording {position} / {duration}", ("position", position), ("duration", duration));
		}
	}

	public static class Drive
	{
		public static string ATouchBrighter => Loc.Text("drive.aTouchBrighter", "A touch brighter");

		public static string AutoLevels => Loc.Text("drive.autoLevels", "Auto levels");

		public static string BetterColorsSaved => Loc.Text("drive.betterColorsSaved", "Better colors. Saved.");

		public static string CuttingYourClipTo => Loc.Text("drive.cuttingYourClipTo", "Cutting your clip to 5 seconds");

		public static string Done5Seconds720p => Loc.Text("drive.done5Seconds720p", "Done: 5 seconds, 720p");

		public static string DoneBetterColorsSaved => Loc.Text("drive.doneBetterColorsSaved", "Done: better colors, saved");

		public static string DoneFiveSecondsExported => Loc.Text("drive.doneFiveSecondsExported", "Done. Five seconds, exported in 720p.");

		public static string DraggingTheEndTo => Loc.Text("drive.draggingTheEndTo", "Dragging the end to 5 seconds");

		public static string ExportingIn720p => Loc.Text("drive.exportingIn720p", "Exporting in 720p");

		public static string HandsOffTheMouse => Loc.Text("drive.handsOffTheMouse", "Hands off the mouse while I drive. Esc stops me.");

		public static string HeyclickyIsDriving => Loc.Text("drive.heyclickyIsDriving", "HeyClicky is driving");

		public static string ICantSeeThe => Loc.Text("drive.iCantSeeThe", "I can't see the screen right now.");

		public static string ILostTheConnection => Loc.Text("drive.iLostTheConnection", "I lost the connection partway, so I stopped there.");

		public static string ImOutOfAgent => Loc.Text("drive.imOutOfAgent", "I'm out of agent messages, so I stopped. Your mouse is yours again.");

		public static string ImOutOfAgentMessagesSo => Loc.Text("drive.imOutOfAgentMessagesSo", "I'm out of agent messages, so I stopped. Done: 1 step. Your mouse is yours again.");

		public static string ImOutOfCredits => Loc.Text("drive.imOutOfCredits", "I'm out of credits, so I stopped. Your mouse is yours again.");

		public static string ImOutOfCreditsSoI => Loc.Text("drive.imOutOfCreditsSoI", "I'm out of credits, so I stopped. Done: 1 step. Your mouse is yours again.");

		public static string MakingYourPhotoPop => Loc.Text("drive.makingYourPhotoPop", "Making your photo pop");

		public static string MoreContrast => Loc.Text("drive.moreContrast", "More contrast");

		public static string OkayItsAllYours => Loc.Text("drive.okayItsAllYours", "Okay, it's all yours.");

		public static string OpeningAdjustColor => Loc.Text("drive.openingAdjustColor", "Opening Adjust Color");

		public static string OpeningTrim => Loc.Text("drive.openingTrim", "Opening Trim");

		public static string RicherColors => Loc.Text("drive.richerColors", "Richer colors");

		public static string SavingThe720pFile => Loc.Text("drive.savingThe720pFile", "Saving the 720p file");

		public static string Sharper => Loc.Text("drive.sharper", "Sharper");

		public static string ThisOnesABit => Loc.Text("drive.thisOnesABit", "This one's a bit flat. Let me fix the colors.");

		public static string ToStop => Loc.Text("drive.toStop", "to stop");

		public static string ToTakeOver => Loc.Text("drive.toTakeOver", "to take over");

		public static string WantMeToDo => Loc.Text("drive.wantMeToDo", "Want me to do it?");

		public static string WantMeToJust => Loc.Text("drive.wantMeToJust", "Want me to just do it? I'll drive, you watch.");

		public static string WatchIllCutThis => Loc.Text("drive.watchIllCutThis", "Watch. I'll cut this to five seconds and export it.");

		public static string You => Loc.Text("drive.you", "YOU");

		public static string YouMovedTheMouse => Loc.Text("drive.youMovedTheMouse", "You moved the mouse. I'm still driving.");

		public static string IStoppedThereIts(object? message)
		{
			return Loc.Text("drive.iStoppedThereIts", "I stopped there: {message}. It's yours.", ("message", message));
		}

		public static string ImOutOfAgentMessagesSoIStopped(long done)
		{
			return Loc.Text("drive.imOutOfAgentMessagesSoIStopped", "I'm out of agent messages, so I stopped. Done: {done, plural, one {# step} other {# steps}}. Your mouse is yours again.", ("done", done));
		}

		public static string ImOutOfCreditsSoIStoppedDone(long done)
		{
			return Loc.Text("drive.imOutOfCreditsSoIStoppedDone", "I'm out of credits, so I stopped. Done: {done, plural, one {# step} other {# steps}}. Your mouse is yours again.", ("done", done));
		}
	}

	public static class Home
	{
		public static string ADaydreamWithA => Loc.Text("home.aDaydreamWithA", "A daydream with a plan.");

		public static string AFamiliarLittleFace => Loc.Text("home.aFamiliarLittleFace", "A familiar little face. A sky full of ideas.");

		public static string AFreshLittleThought => Loc.Text("home.aFreshLittleThought", "A fresh little thought, floating your way.");

		public static string ALittleBashfulA => Loc.Text("home.aLittleBashfulA", "A little bashful. A lot of bright ideas.");

		public static string ALittleColorFor => Loc.Text("home.aLittleColorFor", "A little color for the everyday.");

		public static string ALittleCuriousVery => Loc.Text("home.aLittleCuriousVery", "A little curious. Very happy you're here.");

		public static string ALittleFightingSpirit => Loc.Text("home.aLittleFightingSpirit", "A little fighting spirit");

		public static string ALittleHelpStarts => Loc.Text("home.aLittleHelpStarts", "A little help starts here");

		public static string ALittleSunshineFor => Loc.Text("home.aLittleSunshineFor", "A little sunshine for your day.");

		public static string ALittleWonderIn => Loc.Text("home.aLittleWonderIn", "A little wonder in the everyday");

		public static string ANewClicky => Loc.Text("home.aNewClicky", "A new Clicky");

		public static string ANewClickyFor => Loc.Text("home.aNewClickyFor", "A new Clicky for this idea");

		public static string APocketOfSunshine => Loc.Text("home.aPocketOfSunshine", "A pocket of sunshine on a cloudy day.");

		public static string APocketSizedCaptain => Loc.Text("home.aPocketSizedCaptain", "A pocket-sized captain of possibility.");

		public static string AQuietMomentAnd => Loc.Text("home.aQuietMomentAnd", "A quiet moment and a fresh start.");

		public static string ASmallDeliveryA => Loc.Text("home.aSmallDeliveryA", "A small delivery. A whole new adventure.");

		public static string ASoftSmileAnd => Loc.Text("home.aSoftSmileAnd", "A soft smile and a sharp game plan.");

		public static string ASparkOfMischief => Loc.Text("home.aSparkOfMischief", "A spark of mischief in every curl.");

		public static string ATinyExplorerWith => Loc.Text("home.aTinyExplorerWith", "A tiny explorer with cosmic ambition.");

		public static string ATinyGlowOf => Loc.Text("home.aTinyGlowOf", "A tiny glow of encouragement.");

		public static string ATinySwirlOf => Loc.Text("home.aTinySwirlOf", "A tiny swirl of optimism.");

		public static string AWarmLittleLight => Loc.Text("home.aWarmLittleLight", "A warm little light when the work runs late.");

		public static string AWarmWelcomeEvery => Loc.Text("home.aWarmWelcomeEvery", "A warm welcome, every time.");

		public static string Adjust => Loc.Text("home.adjust", "Adjust");

		public static string AlwaysChasingTheNext => Loc.Text("home.alwaysChasingTheNext", "Always chasing the next horizon.");

		public static string AlwaysUpForIt => Loc.Text("home.alwaysUpForIt", "Always up for it. Ponytail included.");

		public static string Apricot => Loc.Text("home.apricot", "Apricot");

		public static string Auburn => Loc.Text("home.auburn", "Auburn");

		public static string BattleArmor => Loc.Text("home.battleArmor", "Battle armor");

		public static string BeepBoopBeautifullyDone => Loc.Text("home.beepBoopBeautifullyDone", "Beep. Boop. Beautifully done.");

		public static string BigHugsSurprisinglyNimble => Loc.Text("home.bigHugsSurprisinglyNimble", "Big hugs. Surprisingly nimble.");

		public static string BigIdeasOneVery => Loc.Text("home.bigIdeasOneVery", "Big ideas. One very small bun.");

		public static string BigPocketsForVery => Loc.Text("home.bigPocketsForVery", "Big pockets for very small discoveries.");

		public static string Blush => Loc.Text("home.blush", "Blush");

		public static string BuildMeASimple => Loc.Text("home.buildMeASimple", "Build me a simple landing page for my idea");

		public static string BuildsAndShipsWebsites => Loc.Text("home.buildsAndShipsWebsites", "Builds and ships websites and small web projects right on your PC.");

		public static string Butter => Loc.Text("home.butter", "Butter");

		public static string CancelAdjustmentEsc => Loc.Text("home.cancelAdjustmentEsc", "Cancel adjustment (Esc)");

		public static string CarriesAnExtraScarf => Loc.Text("home.carriesAnExtraScarf", "Carries an extra scarf, just in case.");

		public static string Chestnut => Loc.Text("home.chestnut", "Chestnut");

		public static string ChromeIsConnected => Loc.Text("home.chromeIsConnected", "Chrome is connected");

		public static string CloudSoftHairAn => Loc.Text("home.cloudSoftHairAn", "Cloud-soft hair. An excellent listener.");

		public static string ComeBackTomorrowFor => Loc.Text("home.comeBackTomorrowFor", "Come back tomorrow for fresh ideas.");

		public static string ConnectChrome => Loc.Text("home.connectChrome", "Connect Chrome");

		public static string CoolHeadAPerfectly => Loc.Text("home.coolHeadAPerfectly", "Cool head. A perfectly timed comeback.");

		public static string Coral => Loc.Text("home.coral", "Coral");

		public static string CourierDress => Loc.Text("home.courierDress", "Courier dress");

		public static string DeepBreathThenOne => Loc.Text("home.deepBreathThenOne", "Deep breath. Then one good move.");

		public static string DigsIntoCompaniesMarkets => Loc.Text("home.digsIntoCompaniesMarkets", "Digs into companies, markets, and competitors and hands you a tidy report.");

		public static string DreamyHairSurprisinglyGood => Loc.Text("home.dreamyHairSurprisinglyGood", "Dreamy hair. Surprisingly good focus.");

		public static string EveryLongJourneyStarts => Loc.Text("home.everyLongJourneyStarts", "Every long journey starts with a tiny seed.");

		public static string EverySmallStepIs => Loc.Text("home.everySmallStepIs", "Every small step is a giant leap.");

		public static string EverybodyHasASpecial => Loc.Text("home.everybodyHasASpecial", "Everybody has a special move");

		public static string ExcellentCompanyForA => Loc.Text("home.excellentCompanyForA", "Excellent company for a rainy afternoon.");

		public static string FindOutWhoIs => Loc.Text("home.findOutWhoIs", "Find out who is winning in my space and why");

		public static string FindingAFewGood => Loc.Text("home.findingAFewGood", "Finding a few good ideas");

		public static string FindingSuggestions => Loc.Text("home.findingSuggestions", "Finding suggestions…");

		public static string FirstToPracticeLast => Loc.Text("home.firstToPracticeLast", "First to practice. Last to give up.");

		public static string FlightSuit => Loc.Text("home.flightSuit", "Flight suit");

		public static string ForestPoncho => Loc.Text("home.forestPoncho", "Forest poncho");

		public static string GardenApron => Loc.Text("home.gardenApron", "Garden apron");

		public static string GentleCompanyThoughtfulHelp => Loc.Text("home.gentleCompanyThoughtfulHelp", "Gentle company. Thoughtful help.");

		public static string GiveMeSomethingTo => Loc.Text("home.giveMeSomethingTo", "Give me something to go do and I'll get on it.");

		public static string Golden => Loc.Text("home.golden", "Golden");

		public static string GoodIdeasComeIn => Loc.Text("home.goodIdeasComeIn", "Good ideas come in soft colors.");

		public static string HasATrickOr => Loc.Text("home.hasATrickOr", "Has a trick or three up each sleeve.");

		public static string HasAnIdeaFor => Loc.Text("home.hasAnIdeaFor", "Has an idea for you");

		public static string HeadInTheClouds => Loc.Text("home.headInTheClouds", "Head in the clouds. Heart in the work.");

		public static string HeyImResearchBuddy => Loc.Text("home.heyImResearchBuddy", "Hey! I'm Research Buddy. Point me at a company, a market, or a competitor and I'll come back with a tidy report.");

		public static string HeyImShippyTell => Loc.Text("home.heyImShippyTell", "Hey! I'm Shippy. Tell me what you want on the web and I'll build it and ship it, right here on your Mac.");

		public static string HeyclickyCanWorkIn => Loc.Text("home.heyclickyCanWorkIn", "HeyClicky can work in the sites you're signed into now.");

		public static string Jade => Loc.Text("home.jade", "Jade");

		public static string JumpToTheNewest => Loc.Text("home.jumpToTheNewest", "Jump to the newest message");

		public static string KeepGoing => Loc.Text("home.keepGoing", "Keep going");

		public static string KeepingYouCompanyDay => Loc.Text("home.keepingYouCompanyDay", "Keeping you company, day or night.");

		public static string KeepsAMapOf => Loc.Text("home.keepsAMapOf", "Keeps a map of places worth getting lost in.");

		public static string KeepsThingsMovingAt => Loc.Text("home.keepsThingsMovingAt", "Keeps things moving at a kinder pace.");

		public static string KeepsYourLooseEnds => Loc.Text("home.keepsYourLooseEnds", "Keeps your loose ends neatly braided.");

		public static string KnightArmor => Loc.Text("home.knightArmor", "Knight armor");

		public static string KnowsAQuietShortcut => Loc.Text("home.knowsAQuietShortcut", "Knows a quiet shortcut through the woods.");

		public static string LanternRobe => Loc.Text("home.lanternRobe", "Lantern robe");

		public static string Lavender => Loc.Text("home.lavender", "Lavender");

		public static string LetsTryThatAgain => Loc.Text("home.letsTryThatAgain", "Let's try that again");

		public static string LightOnTheBreeze => Loc.Text("home.lightOnTheBreeze", "Light on the breeze. Quick on the uptake.");

		public static string Lilac => Loc.Text("home.lilac", "Lilac");

		public static string ListensToTheRain => Loc.Text("home.listensToTheRain", "Listens to the rain and your unfinished thoughts.");

		public static string LookingForFreshIdeas => Loc.Text("home.lookingForFreshIdeas", "Looking for fresh ideas. This can take 5–10 minutes.");

		public static string LookingThroughYourConnected => Loc.Text("home.lookingThroughYourConnected", "Looking through your connected apps.");

		public static string MakeAOnePage => Loc.Text("home.makeAOnePage", "Make a one page site with a waitlist form");

		public static string MakesTheHardStuff => Loc.Text("home.makesTheHardStuff", "Makes the hard stuff look effortless.");

		public static string MartialArtsGi => Loc.Text("home.martialArtsGi", "Martial arts gi");

		public static string MascotSuit => Loc.Text("home.mascotSuit", "Mascot suit");

		public static string Midnight => Loc.Text("home.midnight", "Midnight");

		public static string MonkRobe => Loc.Text("home.monkRobe", "Monk robe");

		public static string MoveThePointerTo => Loc.Text("home.moveThePointerTo", "Move the pointer to look around. Click to say hello.");

		public static string NeedsAttention => Loc.Text("home.needsAttention", "Needs attention");

		public static string NeedsYourChromeConnected => Loc.Text("home.needsYourChromeConnected", "Needs your Chrome connected");

		public static string NewScheduledMessage => Loc.Text("home.newScheduledMessage", "New scheduled message");

		public static string NextSuggestion => Loc.Text("home.nextSuggestion", "Next suggestion");

		public static string NoNewSuggestionsRight => Loc.Text("home.noNewSuggestionsRight", "No new suggestions right now.");

		public static string NoThanks => Loc.Text("home.noThanks", "No thanks.");

		public static string NotNowBecause => Loc.Text("home.notNowBecause", "Not now because…");

		public static string Ocean => Loc.Text("home.ocean", "Ocean");

		public static string OneIdeaReadyWhen => Loc.Text("home.oneIdeaReadyWhen", "One idea, ready when you are.");

		public static string OpenSetupAgain => Loc.Text("home.openSetupAgain", "Open setup again");

		public static string Peach => Loc.Text("home.peach", "Peach");

		public static string Periwinkle => Loc.Text("home.periwinkle", "Periwinkle");

		public static string PlantsLittleIdeasAnd => Loc.Text("home.plantsLittleIdeasAnd", "Plants little ideas and remembers to water them.");

		public static string PocketSizedSunshineTwo => Loc.Text("home.pocketSizedSunshineTwo", "Pocket-sized sunshine. Two buns of optimism.");

		public static string PreviousSuggestion => Loc.Text("home.previousSuggestion", "Previous suggestion");

		public static string ProbablyHasAPlan => Loc.Text("home.probablyHasAPlan", "Probably has a plan. Definitely has a cowlick.");

		public static string PutTogetherAOne => Loc.Text("home.putTogetherAOne", "Put together a one page brief on this company");

		public static string QuickPawsCleverIdeas => Loc.Text("home.quickPawsCleverIdeas", "Quick paws. Clever ideas.");

		public static string QuietConfidenceASlightly => Loc.Text("home.quietConfidenceASlightly", "Quiet confidence. A slightly rebellious fringe.");

		public static string QuietUntilItsTime => Loc.Text("home.quietUntilItsTime", "Quiet until it's time to power up.");

		public static string ReadySetLetsMake => Loc.Text("home.readySetLetsMake", "Ready, set, let's make something.");

		public static string ReleaseToSendEsc => Loc.Text("home.releaseToSendEsc", "Release to send · Esc to cancel");

		public static string ResearchMyTopThree => Loc.Text("home.researchMyTopThree", "Research my top three competitors and what they charge");

		public static string Rose => Loc.Text("home.rose", "Rose");

		public static string RoyalDress => Loc.Text("home.royalDress", "Royal dress");

		public static string RoyalMannersMischievousPlans => Loc.Text("home.royalMannersMischievousPlans", "Royal manners. Mischievous plans.");

		public static string Sage => Loc.Text("home.sage", "Sage");

		public static string Seafoam => Loc.Text("home.seafoam", "Seafoam");

		public static string SettingUpYourSpace => Loc.Text("home.settingUpYourSpace", "Setting up your space");

		public static string ShipALittleWeb => Loc.Text("home.shipALittleWeb", "Ship a little web app that does one thing well");

		public static string Silver => Loc.Text("home.silver", "Silver");

		public static string Sky => Loc.Text("home.sky", "Sky");

		public static string SmallCloudWarmWelcome => Loc.Text("home.smallCloudWarmWelcome", "Small cloud. Warm welcome.");

		public static string SmallStanceUnreasonablyBig => Loc.Text("home.smallStanceUnreasonablyBig", "Small stance. Unreasonably big spirit.");

		public static string SoftLandingVeryGood => Loc.Text("home.softLandingVeryGood", "Soft landing. Very good listener.");

		public static string SoftShapesBigPersonalities => Loc.Text("home.softShapesBigPersonalities", "Soft shapes, big personalities");

		public static string SpaceSuit => Loc.Text("home.spaceSuit", "Space suit");

		public static string TakesTheScenicRoute => Loc.Text("home.takesTheScenicRoute", "Takes the scenic route to good ideas.");

		public static string TextMeBelowWhenever => Loc.Text("home.textMeBelowWhenever", "Text me below whenever you're ready, or hold control and option to just talk to me.");

		public static string TheOriginalDaydreamerAlways => Loc.Text("home.theOriginalDaydreamerAlways", "The original daydreamer. Always here to help.");

		public static string TheOriginalLittleDaydreamers => Loc.Text("home.theOriginalLittleDaydreamers", "The original little daydreamers");

		public static string ThisCanTake5 => Loc.Text("home.thisCanTake5", "This can take 5–10 minutes. You can keep using HeyClicky while we look.");

		public static string ThisTaskIsOn => Loc.Text("home.thisTaskIsOn", "This task is on a website you're signed into. Connect Chrome once and HeyClicky can work there, in tabs beside yours.");

		public static string TinyHeroesBigFeelings => Loc.Text("home.tinyHeroesBigFeelings", "Tiny heroes, big feelings");

		public static string TrainingSuit => Loc.Text("home.trainingSuit", "Training suit");

		public static string TravelCoat => Loc.Text("home.travelCoat", "Travel coat");

		public static string TwiceTheEnergyTwice => Loc.Text("home.twiceTheEnergyTwice", "Twice the energy. Twice the hair ties.");

		public static string UnreadResult => Loc.Text("home.unreadResult", "Unread result");

		public static string Violet => Loc.Text("home.violet", "Violet");

		public static string WantToBringMe => Loc.Text("home.wantToBringMe", "Want to bring me on for this?");

		public static string WarmTan => Loc.Text("home.warmTan", "Warm tan");

		public static string Web => Loc.Text("home.web", "Web");

		public static string YesDoIt => Loc.Text("home.yesDoIt", "Yes, do it");

		public static string YesKeepItGoing => Loc.Text("home.yesKeepItGoing", "Yes, keep it going");

		public static string YesMakeItAnd => Loc.Text("home.yesMakeItAnd", "Yes, make it and go");

		public static string YourBraveLittleFirst => Loc.Text("home.yourBraveLittleFirst", "Your brave little first line of defense.");

		public static string YoureAllCaughtUp => Loc.Text("home.youreAllCaughtUp", "You're all caught up");

		public static string Clicky(object? hairColorName, object? rawValue)
		{
			return Loc.Text("home.clicky", "{hairColorName} Clicky, {rawValue}", ("hairColorName", hairColorName), ("rawValue", rawValue));
		}

		public static string FinishInAddHeyclicky(object? setupBrowserName)
		{
			return Loc.Text("home.finishInAddHeyclicky", "Finish in {setupBrowserName}: add HeyClicky from the Chrome Web Store, then it connects by itself.", ("setupBrowserName", setupBrowserName));
		}

		public static string HeyIm(object? name)
		{
			return Loc.Text("home.heyIm", "Hey, I'm {name}.", ("name", name));
		}

		public static string HeyImYour(object? name, object? roleLine)
		{
			return Loc.Text("home.heyImYour", "Hey, I'm {name}, your {roleLine}.", ("name", name), ("roleLine", roleLine));
		}

		public static string HoldToAnswerEsc(object? displayDescription)
		{
			return Loc.Text("home.holdToAnswerEsc", "Hold {displayDescription} to answer · Esc to cancel", ("displayDescription", displayDescription));
		}

		public static string IdeasReadyWhenYou(long cardCount)
		{
			return Loc.Text("home.ideasReadyWhenYou", "{cardCount, plural, one {# idea, ready when you are.} other {# ideas, ready when you are.}}", ("cardCount", cardCount));
		}

		public static string ReleaseToSendPress(object? answerInstruction)
		{
			return Loc.Text("home.releaseToSendPress", "{answerInstruction}. Release to send. Press Escape to cancel the adjustment.", ("answerInstruction", answerInstruction));
		}

		public static string SuggestionOf(object? selectedIndex, object? count)
		{
			return Loc.Text("home.suggestionOf", "Suggestion {selectedIndex} of {count}", ("selectedIndex", selectedIndex), ("count", count));
		}

		public static string TellWhyItMakes(object? nameText)
		{
			return Loc.Text("home.tellWhyItMakes", "Tell {nameText} why. It makes the next suggestions better.", ("nameText", nameText));
		}

		public static string ThatsWhatImHere(object? jobLine)
		{
			return Loc.Text("home.thatsWhatImHere", "{jobLine}. That's what I'm here for.", ("jobLine", jobLine));
		}

		public static string ViewSuggestion(object? title)
		{
			return Loc.Text("home.viewSuggestion", "View suggestion: {title}", ("title", title));
		}

		public static string WantMeToKeep(object? cadenceSpokenLabel)
		{
			return Loc.Text("home.wantMeToKeep", "Want me to keep doing this {cadenceSpokenLabel}?", ("cadenceSpokenLabel", cadenceSpokenLabel));
		}

		public static string WantToBringMeOnAs(object? role)
		{
			return Loc.Text("home.wantToBringMeOnAs", "Want to bring me on as your {role}?", ("role", role));
		}

		public static string WhileThisMacIs(object? clampedIntervalMinutes)
		{
			return Loc.Text("home.whileThisMacIs", "{clampedIntervalMinutes}, while this Mac is awake", ("clampedIntervalMinutes", clampedIntervalMinutes));
		}
	}

	public static class Integrations
	{
		public static string AddAnyMcpServer => Loc.Text("integrations.addAnyMcpServer", "Add any MCP server, like Stripe or your company's own tools, when you upgrade.");

		public static string AddConnector => Loc.Text("integrations.addConnector", "Add connector");

		public static string AddCustomConnector => Loc.Text("integrations.addCustomConnector", "Add custom connector");

		public static string AddToken => Loc.Text("integrations.addToken", "Add token");

		public static string AddYourOwnConnectorsWithPro => Loc.Text("integrations.addYourOwnConnectorsWithPro", "Add your own connectors with Pro.");

		public static string Advanced => Loc.Text("integrations.advanced", "Advanced");

		public static string ApiKey => Loc.Text("integrations.apiKey", "API key");

		public static string AppsYouAlreadyConnected => Loc.Text("integrations.appsYouAlreadyConnected", "Apps you already connected keep working on Free.");

		public static string Arguments => Loc.Text("integrations.arguments", "Arguments");

		public static string Authentication => Loc.Text("integrations.authentication", "Authentication");

		public static string BringAnyMcpServer => Loc.Text("integrations.bringAnyMcpServer", "Bring any MCP server. Free uses the built-in apps.");

		public static string BringYourOwnConnectors => Loc.Text("integrations.bringYourOwnConnectors", "Bring your own connectors with Pro");

		public static string ChangingTheServerOr => Loc.Text("integrations.changingTheServerOr", "Changing the server or client ID clears its saved credentials. Save, then sign in again or add the new key.");

		public static string CheckFailed => Loc.Text("integrations.checkFailed", "Check failed");

		public static string Checking => Loc.Text("integrations.checking", "Checking");

		public static string CheckingSignIn => Loc.Text("integrations.checkingSignIn", "Checking sign-in…");

		public static string CommandOnThisMac => Loc.Text("integrations.commandOnThisMac", "Command on this PC");

		public static string ConnectMoreAppsWithPro => Loc.Text("integrations.connectMoreAppsWithPro", "Connect more apps with Pro.");

		public static string ConnectionWasntCompletedTry => Loc.Text("integrations.connectionWasntCompletedTry", "Connection wasn't completed. Try connecting again.");

		public static string CouldntSaveThatLabel => Loc.Text("integrations.couldntSaveThatLabel", "Couldn't save that label. Try again.");

		public static string CouldntStartTheSign => Loc.Text("integrations.couldntStartTheSign", "Couldn't start the sign-in.");

		public static string Custom => Loc.Text("integrations.custom", "Custom");

		public static string CustomConnectorsAreAny => Loc.Text("integrations.customConnectorsAreAny", "Custom connectors are any MCP server: a hosted URL or a command on this PC. Tokens stay encrypted for your Windows account and are handed only to HeyClicky's agents.");

		public static string CustomConnectorsComeWith => Loc.Text("integrations.customConnectorsComeWith", "Custom connectors come with Pro and Max.");

		public static string EGApiToken => Loc.Text("integrations.eGApiToken", "e.g. API_TOKEN=…");

		public static string EGHttpsMcp => Loc.Text("integrations.eGHttpsMcp", "e.g. https://mcp.example.com/mcp");

		public static string EGHttpsMcpFacebookCom => Loc.Text("integrations.eGHttpsMcpFacebookCom", "e.g. https://mcp.facebook.com/ads");

		public static string EGMetaAds => Loc.Text("integrations.eGMetaAds", "e.g. Meta Ads");

		public static string EGNpx => Loc.Text("integrations.eGNpx", "e.g. npx");

		public static string EGXApi => Loc.Text("integrations.eGXApi", "e.g. X-Api-Key: …");

		public static string EGYSome => Loc.Text("integrations.eGYSome", "e.g. -y some-mcp-server --flag value");

		public static string EditToken => Loc.Text("integrations.editToken", "Edit token");

		public static string EnterTheCommandThat => Loc.Text("integrations.enterTheCommandThat", "Enter the command that starts the server.");

		public static string EnterTheServersFull => Loc.Text("integrations.enterTheServersFull", "Enter the server's full URL, starting with https://.");

		public static string EnvironmentVariables => Loc.Text("integrations.environmentVariables", "Environment variables");

		public static string EverythingAfterTheCommand => Loc.Text("integrations.everythingAfterTheCommand", "Everything after the command, quoted like a shell.");

		public static string ExtraHeaders => Loc.Text("integrations.extraHeaders", "Extra headers");

		public static string FinishConnectingInYour => Loc.Text("integrations.finishConnectingInYour", "Finish connecting in your browser.");

		public static string FinishInYourBrowser => Loc.Text("integrations.finishInYourBrowser", "Finish in your browser…");

		public static string FinishingYourConnection => Loc.Text("integrations.finishingYourConnection", "Finishing your connection…");

		public static string ForMetaAdsAdd => Loc.Text("integrations.forMetaAdsAdd", " For Meta Ads, add the \"Create & manage ads with ads MCP server\" use case to your Meta app (it grants ads_mcp_management), then sign in again.");

		public static string GiveTheConnectorA => Loc.Text("integrations.giveTheConnectorA", "Give the connector a name.");

		public static string H2SignInDidnt => Loc.Text("integrations.h2SignInDidnt", "<h2>Sign-in didn't complete.</h2><p>You can close this window and try again in HeyClicky.</p>");

		public static string H2SignedInH2 => Loc.Text("integrations.h2SignedInH2", "<h2>Signed in.</h2><p>You can close this window and go back to HeyClicky.</p>");

		public static string HeyclickyCouldntLoadYour => Loc.Text("integrations.heyclickyCouldntLoadYour", "HeyClicky couldn't load your integrations. Check your connection and try again.");

		public static string ICanPlaySongs => Loc.Text("integrations.iCanPlaySongs", "I can play songs on Spotify");

		public static string IntegrationsArentSetUp => Loc.Text("integrations.integrationsArentSetUp", "Integrations aren't set up on this server.");

		public static string Meeting => Loc.Text("integrations.meeting", "Meeting");

		public static string MetaOnlySignsIn => Loc.Text("integrations.metaOnlySignsIn", "Meta only signs in apps it has approved, so HeyClicky can't log in through the browser. Under Edit, paste your Meta app's App ID as the OAuth client ID (the app needs the \"Create & manage ads with ads MCP server\" use case and the redirect URL shown there), then Sign in.");

		public static string NeedsAToken => Loc.Text("integrations.needsAToken", "Needs a token");

		public static string NeedsSignIn => Loc.Text("integrations.needsSignIn", "Needs sign-in");

		public static string NeverAskAgainFor => Loc.Text("integrations.neverAskAgainFor", "Never ask again for this integration");

		public static string NewConnector => Loc.Text("integrations.newConnector", "New connector");

		public static string None => Loc.Text("integrations.none", "None");

		public static string OauthClientId => Loc.Text("integrations.oauthClientId", "OAuth client ID");

		public static string OnePerLineLike => Loc.Text("integrations.onePerLineLike", "One per line, like X-Api-Key: value.");

		public static string OnePerLineLikeApiToken => Loc.Text("integrations.onePerLineLikeApiToken", "One per line, like API_TOKEN=value. Kept in your Keychain.");

		public static string OnePerLineLikeApiTokenValueKept => Loc.Text("integrations.onePerLineLikeApiTokenValueKept", "One per line, like API_TOKEN=value. Kept encrypted for your Windows account.");

		public static string Other => Loc.Text("integrations.other", "Other…");

		public static string PasteTheApiKey => Loc.Text("integrations.pasteTheApiKey", "Paste the API key, or pick a different authentication.");

		public static string PasteYourKey => Loc.Text("integrations.pasteYourKey", "Paste your key");

		public static string PressEnterToSave => Loc.Text("integrations.pressEnterToSave", "Press Enter to save");

		public static string RemoteUrl => Loc.Text("integrations.remoteUrl", "Remote URL");

		public static string RemoveCredentialsFromThe => Loc.Text("integrations.removeCredentialsFromThe", "Remove credentials from the URL and use the authentication fields.");

		public static string ServerUrl => Loc.Text("integrations.serverUrl", "Server URL");

		public static string SignIn => Loc.Text("integrations.signIn", "Sign in");

		public static string SignInAgain => Loc.Text("integrations.signInAgain", "Sign in again");

		public static string SignInFailed => Loc.Text("integrations.signInFailed", "Sign-in failed");

		public static string SignInWithBrowser => Loc.Text("integrations.signInWithBrowser", "Sign in with browser");

		public static string SigningIn => Loc.Text("integrations.signingIn", "Signing in");

		public static string SomethingWentWrongTry => Loc.Text("integrations.somethingWentWrongTry", "Something went wrong. Try again in a moment.");

		public static string StartingInD02d => Loc.Text("integrations.startingInD02d", "Starting in %d:%02d");

		public static string StillSyncing => Loc.Text("integrations.stillSyncing", "Still syncing");

		public static string TakingALittleLonger => Loc.Text("integrations.takingALittleLonger", "Taking a little longer. Refresh to check again.");

		public static string TheServerRefusedThe => Loc.Text("integrations.theServerRefusedThe", "The server refused the connection: ");

		public static string TheSignInCallback => Loc.Text("integrations.theSignInCallback", "The sign-in callback didn't match this request.");

		public static string TheSignInReturned => Loc.Text("integrations.theSignInReturned", "The sign-in returned no code.");

		public static string TheSignInWas => Loc.Text("integrations.theSignInWas", "The sign-in was cancelled.");

		public static string TheSignInWasnt => Loc.Text("integrations.theSignInWasnt", "The sign-in wasn't completed in time.");

		public static string ThisServerDidntAsk => Loc.Text("integrations.thisServerDidntAsk", "This server didn't ask for a sign-in.");

		public static string ThisServerDoesntLet => Loc.Text("integrations.thisServerDoesntLet", "This server doesn't let apps sign in on their own. Add a token or an OAuth client ID instead.");

		public static string ThisServerOnlySigns => Loc.Text("integrations.thisServerOnlySigns", "This server only signs in clients it has approved. Add its client ID or an access token under Edit.");

		public static string ThisServerOnlySignsInClients => Loc.Text("integrations.thisServerOnlySignsInClients", "This server only signs in clients it has approved, so HeyClicky can't log in through the browser. Add its client ID or an access token under Edit.");

		public static string ThisServerUsesPlain => Loc.Text("integrations.thisServerUsesPlain", "This server uses plain http, so its traffic is not encrypted.");

		public static string TokenRejected => Loc.Text("integrations.tokenRejected", "Token rejected");

		public static string TrySayingPlayGood => Loc.Text("integrations.trySayingPlayGood", "Try saying \"Play Good Morning by Kanye West on Spotify\"");

		public static string Type => Loc.Text("integrations.type", "Type");

		public static string UhOhYouveHit => Loc.Text("integrations.uhOhYouveHit", "Uh oh, you've hit the app limit");

		public static string UpgradeToProTo => Loc.Text("integrations.upgradeToProTo", "Upgrade to Pro to connect more apps.");

		public static string UseHeyclickyTo => Loc.Text("integrations.useHeyclickyTo", "Use HeyClicky to:");

		public static string YouAlreadyHaveA => Loc.Text("integrations.youAlreadyHaveA", "You already have a connector with that name.");

		public static string YoullSignInThrough => Loc.Text("integrations.youllSignInThrough", "You'll sign in through your browser after adding it.");

		public static string YourConnectedApps => Loc.Text("integrations.yourConnectedApps", "your connected apps");

		public static string YourMacsKeychainDidnt => Loc.Text("integrations.yourMacsKeychainDidnt", "Your Mac's keychain didn't save this connector's sign-in. Unlock your login keychain and try again.");

		public static string YourSignInExpired => Loc.Text("integrations.yourSignInExpired", "Your sign-in expired. Sign in again.");

		public static string YoureAllSetHeyclicky => Loc.Text("integrations.youreAllSetHeyclicky", "You're all set. HeyClicky can use it now.");

		public static string AlreadyUsesUseDifferent(object? name, object? name2)
		{
			return Loc.Text("integrations.alreadyUsesUseDifferent", "{name} already uses {name2}. Use different environment variable names or remove that connector first.", ("name", name), ("name2", name2));
		}

		public static string AnsweredHttpCheckThe(object? displayName, object? statusCode)
		{
			return Loc.Text("integrations.answeredHttpCheckThe", "{displayName} answered HTTP {statusCode}. Check the server URL, then try again.", ("displayName", displayName), ("statusCode", statusCode));
		}

		public static string AppsKeepWorkingOnFree(long count, object? apps)
		{
			return Loc.Text("integrations.appsKeepWorkingOnFree", "{count, plural, one {{apps} keeps working on Free.} other {{apps} keep working on Free.}}", ("count", count), ("apps", apps));
		}

		public static string ConnectAppWithPro(object? app)
		{
			return Loc.Text("integrations.connectAppWithPro", "Connect {app} with Pro.", ("app", app));
		}

		public static string ConnectDisplayNameTo(object? displayName)
		{
			return Loc.Text("integrations.connectDisplayNameTo", "Connect {displayName} to HeyClicky?", ("displayName", displayName));
		}

		public static string ConnectThroughComposio(object? displayName)
		{
			return Loc.Text("integrations.connectThroughComposio", "Connect {displayName} through Composio.", ("displayName", displayName));
		}

		public static string ConnectToHeyclicky(object? displayName)
		{
			return Loc.Text("integrations.connectToHeyclicky", "Connect {displayName} to HeyClicky", ("displayName", displayName));
		}

		public static string CouldntReachCheckThe(object? displayName)
		{
			return Loc.Text("integrations.couldntReachCheckThe", "Couldn't reach {displayName}. Check the server URL and your connection, then try again.", ("displayName", displayName));
		}

		public static string CouldntReachTheServer(object? message)
		{
			return Loc.Text("integrations.couldntReachTheServer", "Couldn't reach the server: {message}", ("message", message));
		}

		public static string CouldntReadTheServers(object? detail)
		{
			return Loc.Text("integrations.couldntReadTheServers", "Couldn't read the server's sign-in settings: {detail}", ("detail", detail));
		}

		public static string CouldntReadTheServersSignIn(object? issuer)
		{
			return Loc.Text("integrations.couldntReadTheServersSignIn", "Couldn't read the server's sign-in settings: no authorization server metadata at {issuer}", ("issuer", issuer));
		}

		public static string Edit(object? name)
		{
			return Loc.Text("integrations.edit", "Edit {name}", ("name", name));
		}

		public static string FinishSigningInTo(object? displayName)
		{
			return Loc.Text("integrations.finishSigningInTo", "Finish signing in to {displayName} in your browser, then come back.", ("displayName", displayName));
		}

		public static string FreeConnectsAppsPro(long count)
		{
			return Loc.Text("integrations.freeConnectsAppsPro", "{count, plural, one {Free connects # app. Pro connects all of them.} other {Free connects # apps. Pro connects all of them.}}", ("count", count));
		}

		public static string FreeConnectsAppsUpgrade(long limit, object? more)
		{
			return Loc.Text("integrations.freeConnectsAppsUpgrade", "{limit, plural, one {Free connects # app. Upgrade to connect {more} more.} other {Free connects # apps. Upgrade to connect {more} more.}}", ("limit", limit), ("more", more));
		}

		public static string FreeConnectsAppsUpgradeApp(long limit, object? app, object? more)
		{
			return Loc.Text("integrations.freeConnectsAppsUpgradeApp", "{limit, plural, one {Free connects # app. Upgrade to connect {app} and {more} more.} other {Free connects # apps. Upgrade to connect {app} and {more} more.}}", ("limit", limit), ("app", app), ("more", more));
		}

		public static string FreeConnectsAppsYouveGot(long count, object? apps)
		{
			return Loc.Text("integrations.freeConnectsAppsYouveGot", "{count, plural, one {Free connects # app, and you've got {apps}. Pro connects all of them.} other {Free connects # apps, and you've got {apps}. Pro connects all of them.}}", ("count", count), ("apps", apps));
		}

		public static string FreeFitsAndYoursAreFull(long count, object? apps)
		{
			return Loc.Text("integrations.freeFitsAndYoursAreFull", "{count, plural, one {Free fits # app, and yours is full. Pro connects all {apps}.} other {Free fits # apps, and yours are full. Pro connects all {apps}.}}", ("count", count), ("apps", apps));
		}

		public static string ICanHelpYou(object? displayName)
		{
			return Loc.Text("integrations.iCanHelpYou", "I can help you with {displayName}", ("displayName", displayName));
		}

		public static string ICanHelpYouWithI(object? displayName, object? displayName2)
		{
			return Loc.Text("integrations.iCanHelpYouWithI", "I can help you with {displayName}. I have a special skill file for {displayName2} so my AI can better answer questions.", ("displayName", displayName), ("displayName2", displayName2));
		}

		public static string ICouldntReachJust(object? connectedAppNames)
		{
			return Loc.Text("integrations.iCouldntReachJust", "I couldn't reach {connectedAppNames} just now, so this run didn't start. I'll try again in a few minutes.", ("connectedAppNames", connectedAppNames));
		}

		public static string IHaveASpecial(object? displayName)
		{
			return Loc.Text("integrations.iHaveASpecial", "I have a special skill file for {displayName} so my AI can better answer questions.", ("displayName", displayName));
		}

		public static string IsNotAValid(object? key)
		{
			return Loc.Text("integrations.isNotAValid", "\"{key}\" is not a valid header name.", ("key", key));
		}

		public static string KeyIsNotA(object? key)
		{
			return Loc.Text("integrations.keyIsNotA", "\"{key}\" is not a valid environment variable name.", ("key", key));
		}

		public static string MeetingStartingSoon(object? title)
		{
			return Loc.Text("integrations.meetingStartingSoon", "Meeting starting soon: {title}", ("title", title));
		}

		public static string OnlyForServersThat(object? redirectURI)
		{
			return Loc.Text("integrations.onlyForServersThat", "Only for servers that make you register an app with them. For Meta Ads, paste your Meta App ID and add this redirect URL to the app's Facebook Login settings: {redirectURI}", ("redirectURI", redirectURI));
		}

		public static string PortIsInUse(object? callbackPort)
		{
			return Loc.Text("integrations.portIsInUse", "Port {callbackPort} is in use, so the sign-in can't receive its callback.", ("callbackPort", callbackPort));
		}

		public static string RejectedTheTokenHttp(object? displayName, object? statusCode)
		{
			return Loc.Text("integrations.rejectedTheTokenHttp", "{displayName} rejected the token (HTTP {statusCode}). Paste a fresh one under Edit.", ("displayName", displayName), ("statusCode", statusCode));
		}

		public static string StartedHMAgo(object? minutesSinceStart, object? minutesSinceStart2)
		{
			return Loc.Text("integrations.startedHMAgo", "Started {minutesSinceStart}h {minutesSinceStart2}m ago", ("minutesSinceStart", minutesSinceStart), ("minutesSinceStart2", minutesSinceStart2));
		}

		public static string StartedMAgo(object? minutesSinceStart)
		{
			return Loc.Text("integrations.startedMAgo", "Started {minutesSinceStart}m ago", ("minutesSinceStart", minutesSinceStart));
		}

		public static string TheServerDidntAccept(object? detail)
		{
			return Loc.Text("integrations.theServerDidntAccept", "The server didn't accept HeyClicky's sign-in: {detail}", ("detail", detail));
		}

		public static string TheServerRefusedTheConnection(object? compactRefusal)
		{
			return Loc.Text("integrations.theServerRefusedTheConnection", "The server refused the connection: {compactRefusal}", ("compactRefusal", compactRefusal));
		}

		public static string TheServerRefusedTheTokenHttp(object? statusCode)
		{
			return Loc.Text("integrations.theServerRefusedTheTokenHttp", "The server refused the token (HTTP {statusCode}).", ("statusCode", statusCode));
		}

		public static string TheServerRefusedTo(object? detail)
		{
			return Loc.Text("integrations.theServerRefusedTo", "The server refused to issue a token: {detail}", ("detail", detail));
		}

		public static string TheServerRefusedToRegisterHeyclicky(object? response)
		{
			return Loc.Text("integrations.theServerRefusedToRegisterHeyclicky", "The server refused to register HeyClicky: {response}", ("response", response));
		}

		public static string WasntFoundOnThis(object? trimmedCommand)
		{
			return Loc.Text("integrations.wasntFoundOnThis", "\"{trimmedCommand}\" wasn't found on this PC. Use the full path, or install it first.", ("trimmedCommand", trimmedCommand));
		}

		public static string YouTriedToConnectMoreApps(long count)
		{
			return Loc.Text("integrations.youTriedToConnectMoreApps", "{count, plural, one {You tried to connect # more app.} other {You tried to connect # more apps.}}", ("count", count));
		}
	}

	public static class Notch
	{
		public static string AJobDidntFinish => Loc.Text("notch.aJobDidntFinish", "A job didn't finish");

		public static string AJobIsDone => Loc.Text("notch.aJobIsDone", "A job is done");

		public static string AJobNeedsYou => Loc.Text("notch.aJobNeedsYou", "A job needs you");

		public static string ARoutineRun => Loc.Text("notch.aRoutineRun", "A routine run");

		public static string ASkillIsA => Loc.Text("notch.aSkillIsA", "A skill is a new superpower for HeyClicky. Tell it what to learn and it studies up like a real expert.");

		public static string AccountAndSettings => Loc.Text("notch.accountAndSettings", "Account and Settings");

		public static string ActiveSkillsBecomePart => Loc.Text("notch.activeSkillsBecomePart", "Active skills become part of HeyClicky, shaping its answers and guiding every agent it runs for you.");

		public static string AddASquareSkill => Loc.Text("notch.addASquareSkill", "Add a square skill logo");

		public static string AddedItToYour => Loc.Text("notch.addedItToYour", "Added it to your calendar");

		public static string AddedToYourDictionary => Loc.Text("notch.addedToYourDictionary", "Added to your dictionary");

		public static string AgentWorking => Loc.Text("notch.agentWorking", "Agent working");

		public static string All => Loc.Text("notch.all", "All");

		public static string AllowYourAccountTo => Loc.Text("notch.allowYourAccountTo", "Allow your account to open this file");

		public static string AlwaysOn => Loc.Text("notch.alwaysOn", "Always on");

		public static string AnswerQuestionsWithYour => Loc.Text("notch.answerQuestionsWithYour", "Answer questions with your data");

		public static string AnsweredABackgroundJob => Loc.Text("notch.answeredABackgroundJob", "Answered a background job");

		public static string Answering => Loc.Text("notch.answering", "Answering…");

		public static string Apps => Loc.Text("notch.apps", "Apps");

		public static string Ask => Loc.Text("notch.ask", "Ask: ");

		public static string AskAFollowUp => Loc.Text("notch.askAFollowUp", "ask a follow-up…");

		public static string AskHeyclicky => Loc.Text("notch.askHeyclicky", "Ask HeyClicky");

		public static string AskHeyclicky2 => Loc.Text("notch.askHeyclicky2", "Ask HeyClicky…");

		public static string AskHeyclicky3 => Loc.Text("notch.askHeyclicky3", "ask HeyClicky…");

		public static string AskHeyclickyToTake => Loc.Text("notch.askHeyclickyToTake", "Ask HeyClicky to take something off your plate. Its work shows up here.");

		public static string Attach => Loc.Text("notch.attach", "Attach");

		public static string AttachFiles => Loc.Text("notch.attachFiles", "Attach files");

		public static string AutoDismissCountdown => Loc.Text("notch.autoDismissCountdown", "Auto-dismiss countdown");

		public static string BackToChats => Loc.Text("notch.backToChats", "Back to chats");

		public static string BackToTheChat => Loc.Text("notch.backToTheChat", "Back to the chat (esc)");

		public static string BeTheFirstTo => Loc.Text("notch.beTheFirstTo", "Be the first to use this");

		public static string BringsThisCardToTheFront => Loc.Text("notch.bringsThisCardToTheFront", "Brings this card to the front.");

		public static string BuiltFor => Loc.Text("notch.builtFor", "BUILT FOR");

		public static string ChangeTheSkillLogo => Loc.Text("notch.changeTheSkillLogo", "Change the skill logo");

		public static string ChangesToAPublished => Loc.Text("notch.changesToAPublished", "Changes to a published skill's content go back through review.");

		public static string Chat => Loc.Text("notch.chat", "Chat");

		public static string CheckedOnABackground => Loc.Text("notch.checkedOnABackground", "Checked on a background job");

		public static string CheckedYourCalendar => Loc.Text("notch.checkedYourCalendar", "Checked your calendar");

		public static string CleanUpNewsletters => Loc.Text("notch.cleanUpNewsletters", "Clean up newsletters");

		public static string ClickAgainToStop => Loc.Text("notch.clickAgainToStop", "click again to stop recording");

		public static string ClickThis => Loc.Text("notch.clickThis", "click this!");

		public static string ClickToHaveHeyclicky => Loc.Text("notch.clickToHaveHeyclicky", "Click to have HeyClicky speak its answers out loud as it writes them.");

		public static string ClickToStop => Loc.Text("notch.clickToStop", "click to stop");

		public static string ClosesThisCardTodays => Loc.Text("notch.closesThisCardTodays", "Closes this card. Today's ideas stay in Suggestions.");

		public static string ClosesThisCardTodaysIdeasStay => Loc.Text("notch.closesThisCardTodaysIdeasStay", "Closes this card. Today's ideas stay in Suggestions.");

		public static string ConnectApps => Loc.Text("notch.connectApps", "Connect apps");

		public static string ConnectedApps => Loc.Text("notch.connectedApps", "Connected apps");

		public static string CopiedToYourClipboard => Loc.Text("notch.copiedToYourClipboard", "Copied to your clipboard. Press Ctrl+V to paste");

		public static string CopyResponse => Loc.Text("notch.copyResponse", "Copy response");

		public static string CopyTheText => Loc.Text("notch.copyTheText", "Copy the text");

		public static string CopyThisSkillsShare => Loc.Text("notch.copyThisSkillsShare", "Copy this skill's share link");

		public static string CouldntLoadYourConversation => Loc.Text("notch.couldntLoadYourConversation", "Couldn't load your conversation");

		public static string CreateASkill => Loc.Text("notch.createASkill", "Create a skill");

		public static string CreateMySkill => Loc.Text("notch.createMySkill", "Create my skill");

		public static string CreatedBy => Loc.Text("notch.createdBy", "Created by");

		public static string Creating => Loc.Text("notch.creating", "Creating…");

		public static string CreationFailedOpenTo => Loc.Text("notch.creationFailedOpenTo", "Creation failed · open to remove");

		public static string DeactivateAllAttachedSkills => Loc.Text("notch.deactivateAllAttachedSkills", "Deactivate all attached skills");

		public static string Delivered => Loc.Text("notch.delivered", "Delivered");

		public static string DismissConfirmation => Loc.Text("notch.dismissConfirmation", "Dismiss confirmation");

		public static string DismissForNow => Loc.Text("notch.dismissForNow", "Dismiss for now");

		public static string DismissNow => Loc.Text("notch.dismissNow", "Dismiss now");

		public static string DoInBackground => Loc.Text("notch.doInBackground", "Do in background");

		public static string DontShowAgain => Loc.Text("notch.dontShowAgain", "Don't show again");

		public static string DownloadAndInstallThe => Loc.Text("notch.downloadAndInstallThe", "Download and install the new version of HeyClicky");

		public static string Downloading => Loc.Text("notch.downloading", "Downloading…");

		public static string DraftAndSummarize => Loc.Text("notch.draftAndSummarize", "Draft and summarize");

		public static string DraftRepliesFromYour => Loc.Text("notch.draftRepliesFromYour", "Draft replies from your inbox");

		public static string DragToResize => Loc.Text("notch.dragToResize", "Drag to resize");

		public static string DrawsThisMorningsPaper => Loc.Text("notch.drawsThisMorningsPaper", "Draws this morning's paper on your screen.");

		public static string DropFilesHereTo => Loc.Text("notch.dropFilesHereTo", "Drop files here to attach");

		public static string DropToAttach => Loc.Text("notch.dropToAttach", "Drop to attach");

		public static string EGMeetingNotes => Loc.Text("notch.eGMeetingNotes", "e.g. Meeting Notes Ninja");

		public static string Earlier => Loc.Text("notch.earlier", "Earlier");

		public static string EarlierMessages => Loc.Text("notch.earlierMessages", "Earlier messages");

		public static string EditSkill => Loc.Text("notch.editSkill", "Edit skill");

		public static string EndsWhatItsDoing => Loc.Text("notch.endsWhatItsDoing", "Ends what it's doing now. The chat stays so you can retry.");

		public static string EnterFullScreen => Loc.Text("notch.enterFullScreen", "Enter full screen");

		public static string EverythingYouAskBy => Loc.Text("notch.everythingYouAskBy", "Everything you ask, by voice or by typing, lives here.");

		public static string ExitFullScreen => Loc.Text("notch.exitFullScreen", "Exit full screen");

		public static string FindAFreeSlot => Loc.Text("notch.findAFreeSlot", "Find a free slot");

		public static string FindThatOneEmail => Loc.Text("notch.findThatOneEmail", "Find that one email");

		public static string FollowUp => Loc.Text("notch.followUp", "Follow up…");

		public static string FollowUpByVoice => Loc.Text("notch.followUpByVoice", "Follow up by voice");

		public static string FollowUpWithAgent => Loc.Text("notch.followUpWithAgent", "follow up with agent…");

		public static string ForgotIt => Loc.Text("notch.forgotIt", "Forgot it");

		public static string FoundIt => Loc.Text("notch.foundIt", "found it!");

		public static string FreeCreditsThisMonth => Loc.Text("notch.freeCreditsThisMonth", "FREE CREDITS THIS MONTH");

		public static string GettingYourLink => Loc.Text("notch.gettingYourLink", "Getting your link…");

		public static string GivePermission => Loc.Text("notch.givePermission", "Give permission");

		public static string GoodFor => Loc.Text("notch.goodFor", "GOOD FOR");

		public static string HearMeInYourLanguage => Loc.Text("notch.hearMeInYourLanguage", "Hear me in your language");

		public static string HereItIs => Loc.Text("notch.hereItIs", "here it is!");

		public static string HeresWhatHappensNext => Loc.Text("notch.heresWhatHappensNext", "Here's what happens next:");

		public static string HeyclickyAnswer => Loc.Text("notch.heyclickyAnswer", "HeyClicky answer");

		public static string HeyclickyIsDocked => Loc.Text("notch.heyclickyIsDocked", "HeyClicky is docked");

		public static string HeyclickyIsResearchingThe => Loc.Text("notch.heyclickyIsResearchingThe", "HeyClicky is researching the topic, writing the skill, and designing its logo. Usually 10 to 15 minutes: it'll appear here as a draft when done.");

		public static string HeyclickyIsSearchingThe => Loc.Text("notch.heyclickyIsSearchingThe", "HeyClicky is searching the web, reading the strongest sources, writing your skill like a practitioner, and designing its logo. This usually takes 10 to 15 minutes.");

		public static string HeyclickyRestartedBeforeThis => Loc.Text("notch.heyclickyRestartedBeforeThis", "HeyClicky restarted before this finished.");

		public static string HeyclickySetup => Loc.Text("notch.heyclickySetup", "HeyClicky setup");

		public static string HeyclickySpeaksItsAnswers => Loc.Text("notch.heyclickySpeaksItsAnswers", "HeyClicky speaks its answers out loud as it writes them. Click to turn off.");

		public static string HeyclickyUpdated => Loc.Text("notch.heyclickyUpdated", "HeyClicky updated");

		public static string HeyclickyWillResearchYour => Loc.Text("notch.heyclickyWillResearchYour", "HeyClicky will research your topic on the web: reading articles, exploring Reddit threads, watching YouTube videos, and studying what the best practitioners say. Then it distills all of that into a comprehensive skill, complete with a name and logo. This usually takes 10 to 15 minutes. You can close the window while it works: the skill lands in your library as a draft, ready to review and publish.");

		public static string HeyclickyWorking => Loc.Text("notch.heyclickyWorking", "HeyClicky, working");

		public static string HiImHeyclicky => Loc.Text("notch.hiImHeyclicky", "hi, im heyclicky");

		public static string HideEarlierChats => Loc.Text("notch.hideEarlierChats", "Hide earlier chats");

		public static string HideSidebar => Loc.Text("notch.hideSidebar", "Hide sidebar");

		public static string Home => Loc.Text("notch.home", "Home");

		public static string HowWereYourSuggestions => Loc.Text("notch.howWereYourSuggestions", "How were your suggestions today?");

		public static string ILikedThem => Loc.Text("notch.iLikedThem", "I liked them!");

		public static string InsideThisSkill => Loc.Text("notch.insideThisSkill", "INSIDE THIS SKILL");

		public static string InstallTheDownloadedUpdate => Loc.Text("notch.installTheDownloadedUpdate", "Install the downloaded update and relaunch HeyClicky");

		public static string Integration => Loc.Text("notch.integration", "Integration");

		public static string Job => Loc.Text("notch.job", "Job");

		public static string KeepTheCurrentLogo => Loc.Text("notch.keepTheCurrentLogo", "Keep the current logo instead");

		public static string KeepThingsInSync => Loc.Text("notch.keepThingsInSync", "Keep things in sync");

		public static string LinkCopied => Loc.Text("notch.linkCopied", "Link copied!");

		public static string Listening => Loc.Text("notch.listening", "Listening");

		public static string Listening2 => Loc.Text("notch.listening2", "Listening…");

		public static string Logo => Loc.Text("notch.logo", "Logo");

		public static string LogoMustBeUnder => Loc.Text("notch.logoMustBeUnder", "Logo must be under 2MB.");

		public static string LookedAtABackground => Loc.Text("notch.lookedAtABackground", "Looked at a background job's files");

		public static string LookedAtAnImage => Loc.Text("notch.lookedAtAnImage", "Looked at an image");

		public static string LookedAtYourScreen => Loc.Text("notch.lookedAtYourScreen", "Looked at your screen");

		public static string LookedBackThroughEarlier => Loc.Text("notch.lookedBackThroughEarlier", "Looked back through earlier chats");

		public static string LookedThroughYourFiles => Loc.Text("notch.lookedThroughYourFiles", "Looked through your files");

		public static string Max => Loc.Text("notch.max", "Max");

		public static string MessageHeyclicky => Loc.Text("notch.messageHeyclicky", "Message HeyClicky");

		public static string MessageIt => Loc.Text("notch.messageIt", "Message it…");

		public static string Minimize => Loc.Text("notch.minimize", "Minimize");

		public static string MoveAMeeting => Loc.Text("notch.moveAMeeting", "Move a meeting");

		public static string MoveToEarlier => Loc.Text("notch.moveToEarlier", "Move to Earlier");

		public static string MoveToTheMonthly => Loc.Text("notch.moveToTheMonthly", "Move to the monthly allowance today");

		public static string MySkills => Loc.Text("notch.mySkills", "My Skills");

		public static string N1PersonUsedTheir => Loc.Text("notch.n1PersonUsedTheir", "1 person used their skills");

		public static string N1PersonUsedThis => Loc.Text("notch.n1PersonUsedThis", "1 person used this");

		public static string NameAndLogoChanges => Loc.Text("notch.nameAndLogoChanges", "Name and logo changes apply right away.");

		public static string NeedsYourChromeConnected => Loc.Text("notch.needsYourChromeConnected", "Needs your Chrome connected to carry on.");

		public static string NeverShowThisReminder => Loc.Text("notch.neverShowThisReminder", "Never show this reminder again");

		public static string NoAgentsYet => Loc.Text("notch.noAgentsYet", "No agents yet");

		public static string NoSkillsAvailableYet => Loc.Text("notch.noSkillsAvailableYet", "No skills available yet.");

		public static string NotYet => Loc.Text("notch.notYet", "Not yet");

		public static string NothingHereYetSend => Loc.Text("notch.nothingHereYetSend", "Nothing here yet. Send it a message below.");

		public static string OnTheWeb => Loc.Text("notch.onTheWeb", "On the web");

		public static string OnceApprovedItsPublished => Loc.Text("notch.onceApprovedItsPublished", "Once approved, it's published to the library for every HeyClicky user to activate.");

		public static string OpenInAWindow => Loc.Text("notch.openInAWindow", "Open in a window");

		public static string OpenInItsApp => Loc.Text("notch.openInItsApp", "Open in its app");

		public static string OpenSystemSettingsTo => Loc.Text("notch.openSystemSettingsTo", "Open System Settings to allow folder access");

		public static string OpenTheHeyclickyChangelog => Loc.Text("notch.openTheHeyclickyChangelog", "Open the HeyClicky changelog");

		public static string OpenThisFilesSecurity => Loc.Text("notch.openThisFilesSecurity", "Open this file's Security settings");

		public static string OpenedAFile => Loc.Text("notch.openedAFile", "Opened a file");

		public static string OpenedAPage => Loc.Text("notch.openedAPage", "Opened a page");

		public static string OpenedHome => Loc.Text("notch.openedHome", "Opened Home");

		public static string OpensSuggestionsYouCan => Loc.Text("notch.opensSuggestionsYouCan", "Opens Suggestions. You can choose which tasks to start.");

		public static string OpensTodaysIdeasWithThisOne => Loc.Text("notch.opensTodaysIdeasWithThisOne", "Opens today's ideas with this one first.");

		public static string OverHere => Loc.Text("notch.overHere", "over here!");

		public static string PauseAutoDismiss => Loc.Text("notch.pauseAutoDismiss", "Pause auto-dismiss");

		public static string PickTextOrVoice => Loc.Text("notch.pickTextOrVoice", "Pick text or voice to send.");

		public static string PickWhatYoudLike => Loc.Text("notch.pickWhatYoudLike", "Pick what you'd like me to take on.");

		public static string PlanYourWeek => Loc.Text("notch.planYourWeek", "Plan your week");

		public static string PlayedItOnSpotify => Loc.Text("notch.playedItOnSpotify", "Played it on Spotify");

		public static string PrepForYourNext => Loc.Text("notch.prepForYourNext", "Prep for your next meeting");

		public static string PressCtrlVTo => Loc.Text("notch.pressCtrlVTo", "Press Ctrl+V to paste");

		public static string Pro => Loc.Text("notch.pro", "Pro");

		public static string Publish => Loc.Text("notch.publish", "Publish");

		public static string QueuedUp => Loc.Text("notch.queuedUp", "Queued up.");

		public static string RanAQuickCommand => Loc.Text("notch.ranAQuickCommand", "Ran a quick command");

		public static string Read => Loc.Text("notch.read", "Read");

		public static string ReadAFile => Loc.Text("notch.readAFile", "Read a file");

		public static string ReadAloud => Loc.Text("notch.readAloud", "Read aloud");

		public static string ReadAnswersAloud => Loc.Text("notch.readAnswersAloud", "Read answers aloud");

		public static string ReadIt => Loc.Text("notch.readIt", "Read it");

		public static string ReadYourApps => Loc.Text("notch.readYourApps", "Read your apps");

		public static string ReadyToCreateYour => Loc.Text("notch.readyToCreateYour", "Ready to create your skill?");

		public static string Recents => Loc.Text("notch.recents", "Recents");

		public static string RemoveAll => Loc.Text("notch.removeAll", "Remove all");

		public static string RemoveAttachment => Loc.Text("notch.removeAttachment", "Remove attachment");

		public static string RemoveTheLogo => Loc.Text("notch.removeTheLogo", "Remove the logo");

		public static string RemoveThisSkill => Loc.Text("notch.removeThisSkill", "Remove this skill");

		public static string RemoveThisWordFrom => Loc.Text("notch.removeThisWordFrom", "Remove this word from your dictionary");

		public static string ReplaceTheSkillLogo => Loc.Text("notch.replaceTheSkillLogo", "Replace the skill logo");

		public static string ResearchingAndWritingYour => Loc.Text("notch.researchingAndWritingYour", "Researching and writing your skill…");

		public static string ResumeHeyclicky => Loc.Text("notch.resumeHeyclicky", "Resume HeyClicky");

		public static string ReviewOpenPullRequests => Loc.Text("notch.reviewOpenPullRequests", "Review open pull requests");

		public static string RightHere => Loc.Text("notch.rightHere", "right here!");

		public static string SavedForLater => Loc.Text("notch.savedForLater", "Saved for later.");

		public static string SavedTheDrawing => Loc.Text("notch.savedTheDrawing", "Saved the drawing");

		public static string SavedToMemory => Loc.Text("notch.savedToMemory", "Saved to memory");

		public static string SayHiToHeyclicky => Loc.Text("notch.sayHiToHeyclicky", "Say hi to HeyClicky");

		public static string SearchSkillsCreatorsTags => Loc.Text("notch.searchSkillsCreatorsTags", "Search skills, creators, tags");

		public static string SearchedTheWeb => Loc.Text("notch.searchedTheWeb", "Searched the web");

		public static string SeeAllVoices => Loc.Text("notch.seeAllVoices", "See all voices");

		public static string SeeHeyclickyProAnd => Loc.Text("notch.seeHeyclickyProAnd", "See HeyClicky Pro and Max");

		public static string SeeWhatsNew => Loc.Text("notch.seeWhatsNew", "See what's new");

		public static string SelectAll => Loc.Text("notch.selectAll", "Select All");

		public static string Selected => Loc.Text("notch.selected", "Selected");

		public static string SentItToA => Loc.Text("notch.sentItToA", "Sent it to a background job");

		public static string Settings => Loc.Text("notch.settings", "Settings");

		public static string ShareWithTeam => Loc.Text("notch.shareWithTeam", "Share with team");

		public static string SharedWithYourTeam => Loc.Text("notch.sharedWithYourTeam", "Shared with your team");

		public static string ShowEarlierChats => Loc.Text("notch.showEarlierChats", "Show earlier chats");

		public static string ShowSidebar => Loc.Text("notch.showSidebar", "Show sidebar");

		public static string ShowedAFileIn => Loc.Text("notch.showedAFileIn", "Showed a file in Finder");

		public static string ShowedAFileInExplorer => Loc.Text("notch.showedAFileInExplorer", "Showed a file in Explorer");

		public static string SignInAgainTo => Loc.Text("notch.signInAgainTo", "Sign in again to delete your account.");

		public static string SignInToUse => Loc.Text("notch.signInToUse", "Sign in to use HeyClicky");

		public static string SignedOut => Loc.Text("notch.signedOut", "Signed out");

		public static string SkillActive => Loc.Text("notch.skillActive", "Skill Active");

		public static string SkillCreationIsTaking => Loc.Text("notch.skillCreationIsTaking", "Skill creation is taking too long. It may still finish — check your library later, or try again.");

		public static string SkillLogo => Loc.Text("notch.skillLogo", "Skill logo");

		public static string SkillsLibrary => Loc.Text("notch.skillsLibrary", "Skills Library");

		public static string SkippedTheInterview => Loc.Text("notch.skippedTheInterview", "Skipped the interview");

		public static string SomethingWentWrongWhile => Loc.Text("notch.somethingWentWrongWhile", "Something went wrong while researching and writing this skill. Remove it and try again. Your notes aren't saved here, so keep a copy if they were long.");

		public static string Sources => Loc.Text("notch.sources", "Sources: ");

		public static string Speaking => Loc.Text("notch.speaking", "Speaking");

		public static string Speaking2 => Loc.Text("notch.speaking2", "Speaking…");

		public static string SpreadsTodaysIdeasOutSoYou => Loc.Text("notch.spreadsTodaysIdeasOutSoYou", "Spreads today's ideas out so you can pick what I take on.");

		public static string StartCreating => Loc.Text("notch.startCreating", "Start creating");

		public static string StartWithOneLine => Loc.Text("notch.startWithOneLine", "Start with one line, like: make me an expert at editing YouTube videos.\n\nGot more? Dump it all in: notes, tips, half thoughts, and links worth learning from, like articles, YouTube videos, even GitHub links to skills you want it to absorb. HeyClicky reads your notes, watches your links, researches the topic on its own, then writes your skill like a true practitioner.");

		public static string StartedABackgroundJob => Loc.Text("notch.startedABackgroundJob", "Started a background job");

		public static string Starting => Loc.Text("notch.starting", "Starting…");

		public static string StopThisTask => Loc.Text("notch.stopThisTask", "Stop this task");

		public static string StopThisTaskThe => Loc.Text("notch.stopThisTaskThe", "Stop this task. The chat stays so you can retry.");

		public static string StoppedABackgroundJob => Loc.Text("notch.stoppedABackgroundJob", "Stopped a background job");

		public static string SubmitForReview => Loc.Text("notch.submitForReview", "Submit for Review");

		public static string SubmitThisSkillTo => Loc.Text("notch.submitThisSkillTo", "Submit this skill to the HeyClicky team for review");

		public static string Submitting => Loc.Text("notch.submitting", "Submitting…");

		public static string SummarizeARepo => Loc.Text("notch.summarizeARepo", "Summarize a repo");

		public static string SummarizeUnreadThreads => Loc.Text("notch.summarizeUnreadThreads", "Summarize unread threads");

		public static string TellMeAndIll => Loc.Text("notch.tellMeAndIll", "Tell me, and I'll make tomorrow's suggestions better with it.");

		public static string Terrible => Loc.Text("notch.terrible", "Terrible.");

		public static string ThankYouIllUse => Loc.Text("notch.thankYouIllUse", "Thank you! I'll use it for tomorrow's suggestions.");

		public static string ThankYouMoreLike => Loc.Text("notch.thankYouMoreLike", "Thank you! More like these tomorrow.");

		public static string TheAnswerIsOn => Loc.Text("notch.theAnswerIsOn", "The answer is on your clipboard. Press Ctrl+V to paste");

		public static string TheHeyclickyTeamReviews => Loc.Text("notch.theHeyclickyTeamReviews", "The HeyClicky team reviews your skill.");

		public static string TheseVoicesSpeakYourLanguage => Loc.Text("notch.theseVoicesSpeakYourLanguage", "These voices speak your language like a native. Tap one to hear it and make it mine.");

		public static string TheyWereOkay => Loc.Text("notch.theyWereOkay", "They were okay.");

		public static string Thinking => Loc.Text("notch.thinking", "Thinking");

		public static string ThisAgent => Loc.Text("notch.thisAgent", "this agent");

		public static string ThisChatIsGone => Loc.Text("notch.thisChatIsGone", "This chat is gone.");

		public static string ThisCopyOfHeyclicky => Loc.Text("notch.thisCopyOfHeyclicky", "this copy of heyclicky can't update itself. the installed app checks every hour.");

		public static string ThisDocumentHasNo => Loc.Text("notch.thisDocumentHasNo", "This document has no text to show.");

		public static string ThisOne => Loc.Text("notch.thisOne", "this one!");

		public static string ThisPermanentlyRemovesThe => Loc.Text("notch.thisPermanentlyRemovesThe", "This permanently removes the skill from the library. This can't be undone.");

		public static string ThisTurnDidntFinish => Loc.Text("notch.thisTurnDidntFinish", "This turn didn't finish.");

		public static string ThoughtItThrough => Loc.Text("notch.thoughtItThrough", "Thought it through");

		public static string TriageNewIssues => Loc.Text("notch.triageNewIssues", "Triage new issues");

		public static string TryOneOfThese => Loc.Text("notch.tryOneOfThese", "Try one of these next");

		public static string TypeItHere => Loc.Text("notch.typeItHere", "Type it here");

		public static string TypeToHeyclicky => Loc.Text("notch.typeToHeyclicky", "Type to HeyClicky");

		public static string TypedItIn => Loc.Text("notch.typedItIn", "Typed it in");

		public static string UnderReviewYouCan => Loc.Text("notch.underReviewYouCan", "Under review · you can use it meanwhile");

		public static string UnlimitedVoice => Loc.Text("notch.unlimitedVoice", "unlimited voice");

		public static string UnlimitedVoiceMessages => Loc.Text("notch.unlimitedVoiceMessages", "Unlimited voice messages.");

		public static string Unpublish => Loc.Text("notch.unpublish", "Unpublish");

		public static string UnshareFromTeam => Loc.Text("notch.unshareFromTeam", "Unshare from team");

		public static string UpdatedYourRoutines => Loc.Text("notch.updatedYourRoutines", "Updated your routines");

		public static string VoiceAndAgentsWill => Loc.Text("notch.voiceAndAgentsWill", "Voice and agents will share one allowance");

		public static string WaitedOnABackground => Loc.Text("notch.waitedOnABackground", "Waited on a background job");

		public static string WhatCouldHaveBeen => Loc.Text("notch.whatCouldHaveBeen", "What could have been better?");

		public static string WhatDoYouWant => Loc.Text("notch.whatDoYouWant", "What do you want HeyClicky to be a master at?");

		public static string WhatsNew => Loc.Text("notch.whatsNew", "What's New");

		public static string WhenOnHeyclickySpeaks => Loc.Text("notch.whenOnHeyclickySpeaks", "When on, HeyClicky speaks its answers as well as writing them.");

		public static string WorkingOnIt => Loc.Text("notch.workingOnIt", "Working on it");

		public static string WriteReleaseNotes => Loc.Text("notch.writeReleaseNotes", "Write release notes");

		public static string YouCanKeepUsing => Loc.Text("notch.youCanKeepUsing", "You can keep using it yourself the whole time it's in review.");

		public static string YourAccount => Loc.Text("notch.yourAccount", "Your account");

		public static string YourChat => Loc.Text("notch.yourChat", "Your chat");

		public static string YourClicky => Loc.Text("notch.yourClicky", "Your Clicky");

		public static string YourFreeCreditsToday => Loc.Text("notch.yourFreeCreditsToday", "YOUR FREE CREDITS TODAY");

		public static string YourMorningPaperIs => Loc.Text("notch.yourMorningPaperIs", "Your morning paper is ready");

		public static string YourSoundIsOff => Loc.Text("notch.yourSoundIsOff", "Your sound is off. The reply was copied to your clipboard");

		public static string AddedLearnedWordTo(object? learnedWord)
		{
			return Loc.Text("notch.addedLearnedWordTo", "Added {learnedWord} to your dictionary", ("learnedWord", learnedWord));
		}

		public static string Agent(object? agents, long cap)
		{
			return Loc.Text("notch.agent", "{cap, plural, one {{agents}/# agent} other {{agents}/# agents}}", ("agents", agents), ("cap", cap));
		}

		public static string All3SkillSlots(object? displayName)
		{
			return Loc.Text("notch.all3SkillSlots", "All 3 skill slots are full. Tap one to swap it out for \"{displayName}\":", ("displayName", displayName));
		}

		public static string AllowYourAccountToOpenThis(object? folder)
		{
			return Loc.Text("notch.allowYourAccountToOpenThis", "Allow your account to open this file in {folder}", ("folder", folder));
		}

		public static string AskText(object? text)
		{
			return Loc.Text("notch.askText", "Ask: {text}", ("text", text));
		}

		public static string ClickysWorking(long count)
		{
			return Loc.Text("notch.clickysWorking", "{count, plural, one {# Clicky working} other {# Clickys working}}", ("count", count));
		}

		public static string Connected(object? displayName)
		{
			return Loc.Text("notch.connected", "{displayName} connected", ("displayName", displayName));
		}

		public static string CreatingDate(object? date)
		{
			return Loc.Text("notch.creatingDate", "Creating · {date}", ("date", date));
		}

		public static string CreatingDisplayName(object? displayName)
		{
			return Loc.Text("notch.creatingDisplayName", "Creating \"{displayName}\"…", ("displayName", displayName));
		}

		public static string CreatingFailed(object? displayName)
		{
			return Loc.Text("notch.creatingFailed", "Creating \"{displayName}\" failed", ("displayName", displayName));
		}

		public static string CustomMcpConnector(object? locationSummary)
		{
			return Loc.Text("notch.customMcpConnector", "Custom MCP connector · {locationSummary}", ("locationSummary", locationSummary));
		}

		public static string Delete(object? displayName)
		{
			return Loc.Text("notch.delete", "Delete \"{displayName}\"?", ("displayName", displayName));
		}

		public static string DidntFinish(object? title)
		{
			return Loc.Text("notch.didntFinish", "Didn't finish {title}", ("title", title));
		}

		public static string FollowingUpWith(object? title)
		{
			return Loc.Text("notch.followingUpWith", "Following up with {title}", ("title", title));
		}

		public static string Handoff(object? targetAppDisplayName)
		{
			return Loc.Text("notch.handoff", "Handoff → {targetAppDisplayName}", ("targetAppDisplayName", targetAppDisplayName));
		}

		public static string HasSomethingReady(object? who)
		{
			return Loc.Text("notch.hasSomethingReady", "{who} has something ready", ("who", who));
		}

		public static string Heyclicky(object? answer)
		{
			return Loc.Text("notch.heyclicky", "HeyClicky: {answer}", ("answer", answer));
		}

		public static string HeyclickyCouldntStartWeve(object? name, object? message, object? email)
		{
			return Loc.Text("notch.heyclickyCouldntStartWeve", "HeyClicky couldn't start.\n\n{name}: {message}\n\nWe've been sent the details. If it keeps happening, email {email} with a screenshot of this message.", ("name", name), ("message", message), ("email", email));
		}

		public static string HeyclickyUpdatedToVersion(object? version)
		{
			return Loc.Text("notch.heyclickyUpdatedToVersion", "HeyClicky updated to version {version}", ("version", version));
		}

		public static string HeyclickyUpdatedYoureOn(object? version)
		{
			return Loc.Text("notch.heyclickyUpdatedYoureOn", "HeyClicky updated. You're on version {version}", ("version", version));
		}

		public static string HoldToFollowUp(object? voiceHoldDescription)
		{
			return Loc.Text("notch.holdToFollowUp", "Hold {voiceHoldDescription} to follow up", ("voiceHoldDescription", voiceHoldDescription));
		}

		public static string HoldToTalk(object? voiceHoldDescription)
		{
			return Loc.Text("notch.holdToTalk", "Hold {voiceHoldDescription} to talk", ("voiceHoldDescription", voiceHoldDescription));
		}

		public static string HoldToTalkRelease(object? voiceHoldDescription)
		{
			return Loc.Text("notch.holdToTalkRelease", "Hold {voiceHoldDescription} to talk. Release to send.", ("voiceHoldDescription", voiceHoldDescription));
		}

		public static string HoldToTalkTo(object? voiceHoldDescription)
		{
			return Loc.Text("notch.holdToTalkTo", "Hold {voiceHoldDescription} to talk to HeyClicky", ("voiceHoldDescription", voiceHoldDescription));
		}

		public static string HoldWithThePointer(object? voiceHoldDescription)
		{
			return Loc.Text("notch.holdWithThePointer", "Hold {voiceHoldDescription} with the pointer on this window to talk", ("voiceHoldDescription", voiceHoldDescription));
		}

		public static string ICanDoThings(long suggestionCount)
		{
			return Loc.Text("notch.iCanDoThings", "{suggestionCount, plural, one {I can do # thing for you today} other {I can do # things for you today}}", ("suggestionCount", suggestionCount));
		}

		public static string IsABigOne(object? task)
		{
			return Loc.Text("notch.isABigOne", "{task} is a big one. Let it keep going?", ("task", task));
		}

		public static string IsWorking(object? workingClickyNames)
		{
			return Loc.Text("notch.isWorking", "{workingClickyNames} is working", ("workingClickyNames", workingClickyNames));
		}

		public static string Message(object? agent)
		{
			return Loc.Text("notch.message", "Message {agent}…", ("agent", agent));
		}

		public static string MorePagesOpenTo(long count)
		{
			return Loc.Text("notch.morePagesOpenTo", "{count, plural, one {# more page · Open to read the rest} other {# more pages · Open to read the rest}}", ("count", count));
		}

		public static string NoPreviewForThis(object? path)
		{
			return Loc.Text("notch.noPreviewForThis", "No preview for this {path} yet.", ("path", path));
		}

		public static string NoSkillsMatch(object? whitespacesAndNewlines)
		{
			return Loc.Text("notch.noSkillsMatch", "No skills match \"{whitespacesAndNewlines}\"", ("whitespacesAndNewlines", whitespacesAndNewlines));
		}

		public static string OfAgentMessages(object? agentUsage, long cap)
		{
			return Loc.Text("notch.ofAgentMessages", "{cap, plural, one {{agentUsage} of # agent message. } other {{agentUsage} of # agent messages. }}", ("agentUsage", agentUsage), ("cap", cap));
		}

		public static string OfVoiceMessages(object? voiceUsage, long cap)
		{
			return Loc.Text("notch.ofVoiceMessages", "{cap, plural, one {{voiceUsage} of # voice message.} other {{voiceUsage} of # voice messages.}}", ("voiceUsage", voiceUsage), ("cap", cap));
		}

		public static string OpenSChat(object? displayName)
		{
			return Loc.Text("notch.openSChat", "Open {displayName}'s chat", ("displayName", displayName));
		}

		public static string OrHoldKeysAnd(object? keys)
		{
			return Loc.Text("notch.orHoldKeysAnd", "or hold {keys} and tell me", ("keys", keys));
		}

		public static string PastedInto(object? targetDisplayName)
		{
			return Loc.Text("notch.pastedInto", "Pasted into {targetDisplayName}.", ("targetDisplayName", targetDisplayName));
		}

		public static string PeopleUsedTheirSkills(object? formatted)
		{
			return Loc.Text("notch.peopleUsedTheirSkills", "{formatted} people used their skills", ("formatted", formatted));
		}

		public static string PeopleUsedThis(object? formatted)
		{
			return Loc.Text("notch.peopleUsedThis", "{formatted} people used this", ("formatted", formatted));
		}

		public static string PercentRemaining(object? progress)
		{
			return Loc.Text("notch.percentRemaining", "{progress} percent remaining", ("progress", progress));
		}

		public static string ReadSites(long count, object? hosts)
		{
			return Loc.Text("notch.readSites", "{count, plural, =1 {Read {hosts}} other {Read # sites}}", ("count", count), ("hosts", hosts));
		}

		public static string RegionsQueued(long count)
		{
			return Loc.Text("notch.regionsQueued", "{count, plural, =1 {Region queued} other {# regions queued}}", ("count", count));
		}

		public static string Resets(object? resets)
		{
			return Loc.Text("notch.resets", "resets {resets}", ("resets", resets));
		}

		public static string Routine(object? title)
		{
			return Loc.Text("notch.routine", "Routine: {title}", ("title", title));
		}

		public static string SeeAllIdeas(long count)
		{
			return Loc.Text("notch.seeAllIdeas", "{count, plural, one {See it} other {See all #}}", ("count", count));
		}

		public static string Send(object? text)
		{
			return Loc.Text("notch.send", "Send \"{text}\"", ("text", text));
		}

		public static string SentTo(object? agentName)
		{
			return Loc.Text("notch.sentTo", "Sent to {agentName}", ("agentName", agentName));
		}

		public static string SharedWith(object? teamName)
		{
			return Loc.Text("notch.sharedWith", "Shared with {teamName}", ("teamName", teamName));
		}

		public static string Skill(object? i)
		{
			return Loc.Text("notch.skill", "Skill {i}", ("i", i));
		}

		public static string Skills(long count)
		{
			return Loc.Text("notch.skills", "{count, plural, one {# skill} other {# skills}}", ("count", count));
		}

		public static string SkillsBy(object? name)
		{
			return Loc.Text("notch.skillsBy", "Skills by {name}", ("name", name));
		}

		public static string SourcesSources(object? sources)
		{
			return Loc.Text("notch.sourcesSources", " (sources: {sources})", ("sources", sources));
		}

		public static string StartingIn(object? s, object? s2)
		{
			return Loc.Text("notch.startingIn", "Starting in {s}:{s2}", ("s", s), ("s2", s2));
		}

		public static string SubmitDisplayNameFor(object? displayName)
		{
			return Loc.Text("notch.submitDisplayNameFor", "Submit \"{displayName}\" for review?", ("displayName", displayName));
		}

		public static string SwapOut(object? displayName)
		{
			return Loc.Text("notch.swapOut", "Swap out {displayName}", ("displayName", displayName));
		}

		public static string ThingsICanTakeOffYourPlate(long count)
		{
			return Loc.Text("notch.thingsICanTakeOffYourPlate", "{count, plural, one {One thing I can take off your plate} other {# things I can take off your plate}}", ("count", count));
		}

		public static string ThisMorning(object? formatter)
		{
			return Loc.Text("notch.thisMorning", "This {formatter} morning", ("formatter", formatter));
		}

		public static string ToFinishHeyclickysExtension(object? task, object? browserName)
		{
			return Loc.Text("notch.toFinishHeyclickysExtension", "To finish “{task}”, HeyClicky's extension goes in your {browserName} once, a couple of clicks.", ("task", task), ("browserName", browserName));
		}

		public static string ToFinishSwapIn(object? task)
		{
			return Loc.Text("notch.toFinishSwapIn", "To finish “{task}”, swap in the new extension. It updates itself, so this is the last time you'll do this.", ("task", task));
		}

		public static string TypedInto(object? app)
		{
			return Loc.Text("notch.typedInto", "Typed into {app}", ("app", app));
		}

		public static string UpToFiles(long maxAttachmentCount)
		{
			return Loc.Text("notch.upToFiles", "{maxAttachmentCount, plural, one {Up to # file} other {Up to # files}}", ("maxAttachmentCount", maxAttachmentCount));
		}

		public static string Used(object? words)
		{
			return Loc.Text("notch.used", "Used {words}", ("words", words));
		}

		public static string UsedThis(long usersCount)
		{
			return Loc.Text("notch.usedThis", "{usersCount, plural, one {# used this} other {# used this}}", ("usersCount", usersCount));
		}

		public static string Using(object? displayName)
		{
			return Loc.Text("notch.using", "Using {displayName}", ("displayName", displayName));
		}

		public static string VersionIsDownloading(object? availableVersion, object? downloadPercent)
		{
			return Loc.Text("notch.versionIsDownloading", "Version {availableVersion} is downloading ({downloadPercent}%).", ("availableVersion", availableVersion), ("downloadPercent", downloadPercent));
		}

		public static string Voice(object? voice, long cap)
		{
			return Loc.Text("notch.voice", "{cap, plural, other {{voice}/# voice}}", ("voice", voice), ("cap", cap));
		}

		public static string Working(long workingCount)
		{
			return Loc.Text("notch.working", "{workingCount, plural, one {# working} other {# working}}", ("workingCount", workingCount));
		}

		public static string WorkingPlural(long workingCount)
		{
			return Loc.Text("notch.workingPlural", "{workingCount, plural, =1 {Working} other {# working}}", ("workingCount", workingCount));
		}

		public static string YouCanAttachUp(long maxAttachmentCount)
		{
			return Loc.Text("notch.youCanAttachUp", "{maxAttachmentCount, plural, one {You can attach up to # file} other {You can attach up to # files}}", ("maxAttachmentCount", maxAttachmentCount));
		}

		public static string YouCanNow(object? useCases)
		{
			return Loc.Text("notch.youCanNow", "You can now {useCases}", ("useCases", useCases));
		}

		public static string YourPlanChangesOn(object? startsOn)
		{
			return Loc.Text("notch.yourPlanChangesOn", "Your plan changes on {startsOn}", ("startsOn", startsOn));
		}

		public static string YourPlanIsChanging(object? startsOn)
		{
			return Loc.Text("notch.yourPlanIsChanging", "Your plan is changing. Starting {startsOn}, voice and agents share one monthly allowance", ("startsOn", startsOn));
		}

		public static string YoureOnV(object? version)
		{
			return Loc.Text("notch.youreOnV", "You're on v{version}", ("version", version));
		}

		public static string YoureOnVersionThis(object? currentVersion)
		{
			return Loc.Text("notch.youreOnVersionThis", "You're on version {currentVersion}. This copy wasn't installed with the HeyClicky installer, so it can't update itself.", ("currentVersion", currentVersion));
		}

		public static string YoureUpToDate(object? currentVersion)
		{
			return Loc.Text("notch.youreUpToDate", "You're up to date. You're on version {currentVersion}.", ("currentVersion", currentVersion));
		}
	}

	public static class Notes
	{
		public static string AccessGranted => Loc.Text("notes.accessGranted", "access granted");

		public static string AccessNeeded => Loc.Text("notes.accessNeeded", "access needed");

		public static string AddToCalendar => Loc.Text("notes.addToCalendar", "Add to Calendar");

		public static string AllDone => Loc.Text("notes.allDone", "all done");

		public static string AllGood => Loc.Text("notes.allGood", "ALL GOOD");

		public static string AllQuiet => Loc.Text("notes.allQuiet", "ALL QUIET");

		public static string AlsoInTheNote => Loc.Text("notes.alsoInTheNote", "also in the note: ");

		public static string AlsoInside => Loc.Text("notes.alsoInside", "also inside: ");

		public static string ByClicky => Loc.Text("notes.byClicky", "BY CLICKY");

		public static string ByTheNumbers => Loc.Text("notes.byTheNumbers", "BY THE NUMBERS");

		public static string CalendarEvent => Loc.Text("notes.calendarEvent", "Calendar event");

		public static string CalendarEvent2 => Loc.Text("notes.calendarEvent2", "calendar event");

		public static string CanvaDesign => Loc.Text("notes.canvaDesign", "Canva design");

		public static string CarryOn => Loc.Text("notes.carryOn", "Carry on");

		public static string CheckingTheConnection => Loc.Text("notes.checkingTheConnection", "Checking the connection…");

		public static string ChooseAFile => Loc.Text("notes.chooseAFile", "Choose a file");

		public static string ChooseAFolder => Loc.Text("notes.chooseAFolder", "Choose a folder");

		public static string ChooseFile => Loc.Text("notes.chooseFile", "Choose file…");

		public static string Couldnt => Loc.Text("notes.couldnt", "couldn't");

		public static string CouldntOpenTheSign => Loc.Text("notes.couldntOpenTheSign", "Couldn't open the sign-in page. Try again.");

		public static string Day => Loc.Text("notes.day", "DAY");

		public static string DayAgo => Loc.Text("notes.dayAgo", "day ago");

		public static string DayInARow => Loc.Text("notes.dayInARow", "day in a row");

		public static string DaysAgo => Loc.Text("notes.daysAgo", "days ago");

		public static string DaysInARow => Loc.Text("notes.daysInARow", "days in a row");

		public static string DidTheMath => Loc.Text("notes.didTheMath", "did the math");

		public static string Doc => Loc.Text("notes.doc", "Doc");

		public static string DoingTheMath => Loc.Text("notes.doingTheMath", "doing the math");

		public static string Done => Loc.Text("notes.done", "DONE");

		public static string DoneEditingTheRoutine => Loc.Text("notes.doneEditingTheRoutine", "Done editing the routine");

		public static string DoneTheJobIs => Loc.Text("notes.doneTheJobIs", "Done. The job is carrying on with it.");

		public static string Down => Loc.Text("notes.down", "DOWN");

		public static string DriveFile => Loc.Text("notes.driveFile", "Drive file");

		public static string EditTheRoutine => Loc.Text("notes.editTheRoutine", "Edit the routine");

		public static string Event => Loc.Text("notes.event", "Event");

		public static string Feed => Loc.Text("notes.feed", "FEED");

		public static string FigmaFile => Loc.Text("notes.figmaFile", "Figma file");

		public static string Gate => Loc.Text("notes.gate", "GATE");

		public static string GithubIssue => Loc.Text("notes.githubIssue", "GitHub issue");

		public static string GithubRelease => Loc.Text("notes.githubRelease", "GitHub release");

		public static string GithubRepo => Loc.Text("notes.githubRepo", "GitHub repo");

		public static string GmailDraft => Loc.Text("notes.gmailDraft", "Gmail draft");

		public static string GoodPick => Loc.Text("notes.goodPick", "Good pick.");

		public static string GoogleDoc => Loc.Text("notes.googleDoc", "Google Doc");

		public static string GoogleForm => Loc.Text("notes.googleForm", "Google Form");

		public static string GoogleSheet => Loc.Text("notes.googleSheet", "Google Sheet");

		public static string GoogleSlides => Loc.Text("notes.googleSlides", "Google Slides");

		public static string GotIt => Loc.Text("notes.gotIt", "got it");

		public static string GotIt2 => Loc.Text("notes.gotIt2", "Got it.");

		public static string HeyclickyCantConnectThis => Loc.Text("notes.heyclickyCantConnectThis", "HeyClicky can't connect this app yet.");

		public static string HourAgo => Loc.Text("notes.hourAgo", "hour ago");

		public static string HoursAgo => Loc.Text("notes.hoursAgo", "hours ago");

		public static string HowOften => Loc.Text("notes.howOften", "HOW OFTEN");

		public static string InARow => Loc.Text("notes.inARow", "in a row");

		public static string InShort => Loc.Text("notes.inShort", "In short");

		public static string ItsStillSyncingTry => Loc.Text("notes.itsStillSyncingTry", "It's still syncing. Try again in a moment.");

		public static string Kept => Loc.Text("notes.kept", "KEPT");

		public static string KeptByClicky => Loc.Text("notes.keptByClicky", "KEPT BY CLICKY");

		public static string LastNews => Loc.Text("notes.lastNews", "last news");

		public static string LinearIssue => Loc.Text("notes.linearIssue", "Linear issue");

		public static string Live => Loc.Text("notes.live", "LIVE");

		public static string Live2 => Loc.Text("notes.live2", "Live");

		public static string LivePage => Loc.Text("notes.livePage", "Live page");

		public static string LookedThroughThePage => Loc.Text("notes.lookedThroughThePage", "looked through the page");

		public static string LookingThroughThePage => Loc.Text("notes.lookingThroughThePage", "looking through the page");

		public static string MadeByClicky => Loc.Text("notes.madeByClicky", "MADE BY CLICKY");

		public static string MinAgo => Loc.Text("notes.minAgo", "min ago");

		public static string MissedIt => Loc.Text("notes.missedIt", "Missed it");

		public static string MoreFormal => Loc.Text("notes.moreFormal", "More formal");

		public static string MyDraft => Loc.Text("notes.myDraft", "my draft");

		public static string NeedsYou => Loc.Text("notes.needsYou", "NEEDS YOU");

		public static string NeedsYou2 => Loc.Text("notes.needsYou2", "needs\nyou");

		public static string NeedsYou3 => Loc.Text("notes.needsYou3", "needs you");

		public static string NiceWork => Loc.Text("notes.niceWork", "Nice work.");

		public static string NotDone => Loc.Text("notes.notDone", "not done");

		public static string NotNow => Loc.Text("notes.notNow", "not now");

		public static string NotTicked => Loc.Text("notes.notTicked", "not ticked");

		public static string Note => Loc.Text("notes.note", "Note");

		public static string NotionPage => Loc.Text("notes.notionPage", "Notion page");

		public static string Ok => Loc.Text("notes.ok", "OK");

		public static string OkToSend => Loc.Text("notes.okToSend", "OK TO SEND");

		public static string OkayIllSendIt => Loc.Text("notes.okayIllSendIt", "Okay, I'll send it.");

		public static string OkayNoneOfThem => Loc.Text("notes.okayNoneOfThem", "Okay, none of them.");

		public static string OnIt => Loc.Text("notes.onIt", "on it");

		public static string OnItsWay => Loc.Text("notes.onItsWay", "on its way");

		public static string OpenInTheHeyclicky => Loc.Text("notes.openInTheHeyclicky", "Open in the HeyClicky window");

		public static string OpenTheSignIn => Loc.Text("notes.openTheSignIn", "Open the sign-in page again");

		public static string OpenedInCalendar => Loc.Text("notes.openedInCalendar", "Opened in Calendar");

		public static string OpeningTheSignIn => Loc.Text("notes.openingTheSignIn", "Opening the sign-in page…");

		public static string Page => Loc.Text("notes.page", "Page");

		public static string PastDue => Loc.Text("notes.pastDue", "past due");

		public static string PausedAfter3Failed => Loc.Text("notes.pausedAfter3Failed", "paused after 3 failed runs");

		public static string PickOne => Loc.Text("notes.pickOne", "pick one");

		public static string PickThis => Loc.Text("notes.pickThis", "Pick this");

		public static string Play => Loc.Text("notes.play", "Play");

		public static string PullRequest => Loc.Text("notes.pullRequest", "pull request");

		public static string PutBack => Loc.Text("notes.putBack", "Put back");

		public static string Ready => Loc.Text("notes.ready", "Ready");

		public static string Receipt => Loc.Text("notes.receipt", "Receipt");

		public static string RewritingIt => Loc.Text("notes.rewritingIt", "Rewriting it.");

		public static string RuledOut => Loc.Text("notes.ruledOut", "ruled out");

		public static string RunningNow => Loc.Text("notes.runningNow", "running now");

		public static string SaveTheDate => Loc.Text("notes.saveTheDate", "save the date");

		public static string Seat => Loc.Text("notes.seat", "SEAT");

		public static string SendMyScore => Loc.Text("notes.sendMyScore", "Send my score");

		public static string Sending => Loc.Text("notes.sending", "Sending…");

		public static string Sheet => Loc.Text("notes.sheet", "Sheet");

		public static string Shorter => Loc.Text("notes.shorter", "Shorter");

		public static string ShowsTheAnswer => Loc.Text("notes.showsTheAnswer", "Shows the answer");

		public static string ShowsTheQuestion => Loc.Text("notes.showsTheQuestion", "Shows the question");

		public static string ShuffleBack => Loc.Text("notes.shuffleBack", "Shuffle back");

		public static string SinceYouLooked => Loc.Text("notes.sinceYouLooked", "since you looked");

		public static string Sketch => Loc.Text("notes.sketch", "Sketch");

		public static string SomethingElse => Loc.Text("notes.somethingElse", "Something else…");

		public static string Speed => Loc.Text("notes.speed", "Speed");

		public static string Subject => Loc.Text("notes.subject", "Subject");

		public static string TapToTurnIt => Loc.Text("notes.tapToTurnIt", "tap to turn it over");

		public static string ThanksCarryingOn => Loc.Text("notes.thanksCarryingOn", "Thanks, carrying on.");

		public static string TheNote => Loc.Text("notes.theNote", "The Note");

		public static string ThePick => Loc.Text("notes.thePick", "the pick");

		public static string TheSignInWasnt => Loc.Text("notes.theSignInWasnt", "The sign-in wasn't finished. Try again.");

		public static string ThisRun => Loc.Text("notes.thisRun", "This run");

		public static string TickTheOnesTo => Loc.Text("notes.tickTheOnesTo", "tick the ones to do");

		public static string To => Loc.Text("notes.to", "To");

		public static string TryingAgain => Loc.Text("notes.tryingAgain", "Trying again.");

		public static string TypeYourAnswer => Loc.Text("notes.typeYourAnswer", "Type your answer");

		public static string Updated => Loc.Text("notes.updated", "Updated.");

		public static string UseYourBestGuess => Loc.Text("notes.useYourBestGuess", "Use your best guess");

		public static string UsedYourMac => Loc.Text("notes.usedYourMac", "used your PC");

		public static string UsingYourMac => Loc.Text("notes.usingYourMac", "using your PC");

		public static string WaitingOnYou => Loc.Text("notes.waitingOnYou", "waiting on you");

		public static string WhatILookFor => Loc.Text("notes.whatILookFor", "What I look for");

		public static string When => Loc.Text("notes.when", "WHEN");

		public static string WorkingOnIt => Loc.Text("notes.workingOnIt", "working on it");

		public static string Writing => Loc.Text("notes.writing", "Writing");

		public static string Writing2 => Loc.Text("notes.writing2", "writing…");

		public static string WritingItDown => Loc.Text("notes.writingItDown", "writing it down");

		public static string WritingTheNote => Loc.Text("notes.writingTheNote", "writing the note");

		public static string WroteTheNote => Loc.Text("notes.wroteTheNote", "wrote the note");

		public static string YouPicked => Loc.Text("notes.youPicked", "you picked: ");

		public static string YouSaid => Loc.Text("notes.youSaid", "you said: ");

		public static string YouSaidSendIt => Loc.Text("notes.youSaidSendIt", "you said: send it");

		public static string YouSaidUseYour => Loc.Text("notes.youSaidUseYour", "you said: use your best guess");

		public static string YourMove => Loc.Text("notes.yourMove", "Your move");

		public static string YourMove2 => Loc.Text("notes.yourMove2", "your move");

		public static string YourOk => Loc.Text("notes.yourOk", "Your OK");

		public static string YoutubePlaylist => Loc.Text("notes.youtubePlaylist", "YouTube playlist");

		public static string YoutubeVideo => Loc.Text("notes.youtubeVideo", "YouTube video");

		public static string AlsoMadeFiles(long count)
		{
			return Loc.Text("notes.alsoMadeFiles", "{count, plural, =1 {also made} other {also made · # files}}", ("count", count));
		}

		public static string Booking(object? site)
		{
			return Loc.Text("notes.booking", "{site} booking", ("site", site));
		}

		public static string Cart(object? site)
		{
			return Loc.Text("notes.cart", "{site} cart", ("site", site));
		}

		public static string Changed(long updated)
		{
			return Loc.Text("notes.changed", "{updated, plural, other {# changed}}", ("updated", updated));
		}

		public static string CheckedAt(object? what, object? at)
		{
			return Loc.Text("notes.checkedAt", "checked {what} at {at}", ("what", what), ("at", at));
		}

		public static string Checkout(object? site)
		{
			return Loc.Text("notes.checkout", "{site} checkout", ("site", site));
		}

		public static string Choose(object? hint)
		{
			return Loc.Text("notes.choose", "Choose {hint}…", ("hint", hint));
		}

		public static string Connect(object? appName)
		{
			return Loc.Text("notes.connect", "Connect {appName}", ("appName", appName));
		}

		public static string Continued(object? current)
		{
			return Loc.Text("notes.continued", "{current}, continued", ("current", current));
		}

		public static string Criteria(long count)
		{
			return Loc.Text("notes.criteria", "{count, plural, one {# criterion} other {# criteria}}", ("count", count));
		}

		public static string Edition(object? edition)
		{
			return Loc.Text("notes.edition", "EDITION {edition}", ("edition", edition));
		}

		public static string Flights(object? site)
		{
			return Loc.Text("notes.flights", "{site} flights", ("site", site));
		}

		public static string GoAheadWith(long count)
		{
			return Loc.Text("notes.goAheadWith", "{count, plural, other {Go ahead with #}}", ("count", count));
		}

		public static string Gone(long gone)
		{
			return Loc.Text("notes.gone", "{gone, plural, other {# gone}}", ("gone", gone));
		}

		public static string IsConnected(object? appName)
		{
			return Loc.Text("notes.isConnected", "{appName} is connected", ("appName", appName));
		}

		public static string LastNewsCurrent(object? current)
		{
			return Loc.Text("notes.lastNewsCurrent", "last news {current}", ("current", current));
		}

		public static string Listing(object? site)
		{
			return Loc.Text("notes.listing", "{site} listing", ("site", site));
		}

		public static string New(long changes)
		{
			return Loc.Text("notes.new", "{changes, plural, other {# new}}", ("changes", changes));
		}

		public static string Next(object? next)
		{
			return Loc.Text("notes.next", "next {next}", ("next", next));
		}

		public static string NextNext(object? next)
		{
			return Loc.Text("notes.nextNext", "next: {next}", ("next", next));
		}

		public static string NextRun(object? value)
		{
			return Loc.Text("notes.nextRun", "NEXT RUN {value}", ("value", value));
		}

		public static string NextRunNext(object? next)
		{
			return Loc.Text("notes.nextRunNext", "next run {next}", ("next", next));
		}

		public static string NothingNewSince(object? since)
		{
			return Loc.Text("notes.nothingNewSince", "nothing new since {since}", ("since", since));
		}

		public static string OfTicked(long count, object? openCount)
		{
			return Loc.Text("notes.ofTicked", "{count, plural, other {# of {openCount} ticked}}", ("count", count), ("openCount", openCount));
		}

		public static string OkayThose(long count)
		{
			return Loc.Text("notes.okayThose", "{count, plural, =1 {Okay, that one.} other {Okay, those #.}}", ("count", count));
		}

		public static string Open(object? kindLabel)
		{
			return Loc.Text("notes.open", "{kindLabel} · Open", ("kindLabel", kindLabel));
		}

		public static string Order(object? site)
		{
			return Loc.Text("notes.order", "{site} order", ("site", site));
		}

		public static string PageCount(object? count)
		{
			return Loc.Text("notes.pageCount", "Page {count}", ("count", count));
		}

		public static string Percent(object? fraction)
		{
			return Loc.Text("notes.percent", "{fraction} percent", ("fraction", fraction));
		}

		public static string Product(object? site)
		{
			return Loc.Text("notes.product", "{site} product", ("site", site));
		}

		public static string QuietRunsInA(long runs)
		{
			return Loc.Text("notes.quietRunsInA", "{runs, plural, one {# quiet run in a row} other {# quiet runs in a row}}", ("runs", runs));
		}

		public static string Ran(long runCount)
		{
			return Loc.Text("notes.ran", "{runCount, plural, one {ran # time} other {ran # times}}", ("runCount", runCount));
		}

		public static string Reconnect(object? appName)
		{
			return Loc.Text("notes.reconnect", "Reconnect {appName}", ("appName", appName));
		}

		public static string Right(long right, object? count)
		{
			return Loc.Text("notes.right", "{right, plural, other {#/{count} right}}", ("right", right), ("count", count));
		}

		public static string Run(object? number)
		{
			return Loc.Text("notes.run", "RUN {number}", ("number", number));
		}

		public static string Search(object? site)
		{
			return Loc.Text("notes.search", "{site} search", ("site", site));
		}

		public static string SignInToIn(object? appName)
		{
			return Loc.Text("notes.signInToIn", "Sign in to {appName} in your browser, then come back here.", ("appName", appName));
		}

		public static string Sources(object? @checked)
		{
			return Loc.Text("notes.sources", "{checked} sources", ("checked", @checked));
		}

		public static string ToDecide(long count)
		{
			return Loc.Text("notes.toDecide", "{count, plural, one {# to decide} other {# to decide}}", ("count", count));
		}

		public static string TurnBackOn(object? title)
		{
			return Loc.Text("notes.turnBackOn", "Turn {title} back on", ("title", title));
		}

		public static string UpdatedUpdated(long updated)
		{
			return Loc.Text("notes.updatedUpdated", "{updated, plural, other {# updated}}", ("updated", updated));
		}

		public static string WaitingSince(object? since)
		{
			return Loc.Text("notes.waitingSince", "waiting since {since}", ("since", since));
		}

		public static string Wishlist(object? site)
		{
			return Loc.Text("notes.wishlist", "{site} wishlist", ("site", site));
		}

		public static string WroteDraft(object? from, object? text, object? draft)
		{
			return Loc.Text("notes.wroteDraft", "{from} wrote: {text}. Draft: {draft}", ("from", from), ("text", text), ("draft", draft));
		}

		public static string YouAsked(object? label)
		{
			return Loc.Text("notes.youAsked", "you asked: {label}", ("label", label));
		}

		public static string YouAskedOf(object? count, object? total)
		{
			return Loc.Text("notes.youAskedOf", "you asked: {count} of {total}", ("count", count), ("total", total));
		}

		public static string YouChanged(object? name)
		{
			return Loc.Text("notes.youChanged", "you changed {name}", ("name", name));
		}

		public static string YouSaidIsConnected(object? app)
		{
			return Loc.Text("notes.youSaidIsConnected", "you said: {app} is connected", ("app", app));
		}

		public static string YouSentAnswers(long count)
		{
			return Loc.Text("notes.youSentAnswers", "{count, plural, one {you sent # answer} other {you sent # answers}}", ("count", count));
		}

		public static string YouSentYourScore(object? right, object? total)
		{
			return Loc.Text("notes.youSentYourScore", "you sent your score: {right}/{total}", ("right", right), ("total", total));
		}

		public static string YourOkCount(object? count)
		{
			return Loc.Text("notes.yourOkCount", "Your OK · {count}", ("count", count));
		}
	}

	public static class Onboarding
	{
		public static string AllOfThisLives => Loc.Text("onboarding.allOfThisLives", "All of this lives up here in your PC's notch, so hover it any time. Wherever you are on your PC, just hold Control and Alt and talk to me. Good luck!");

		public static string AllOfThisLivesUpHere => Loc.Text("onboarding.allOfThisLivesUpHere", "All of this lives up here in your Mac's notch, so hover it any time. Wherever you are on your Mac, just hold Control and Option and talk to me. Good luck!");

		public static string Allow => Loc.Text("onboarding.allow", "Allow");

		public static string AlrightImTakingOver => Loc.Text("onboarding.alrightImTakingOver", "Alright, I'm taking over your mouse now. Just watch me.");

		public static string Alt => Loc.Text("onboarding.alt", "Alt");

		public static string AndICanDo => Loc.Text("onboarding.andICanDo", "and i can do that in any app. just ask me to do it for you (•\u0300ᴗ•\u0301)و");

		public static string AndSay => Loc.Text("onboarding.andSay", "and say");

		public static string AndTheLastOne => Loc.Text("onboarding.andTheLastOne", "And the last one, the clicking.");

		public static string AnsweringInTheNotch => Loc.Text("onboarding.answeringInTheNotch", "answering in the notch…");

		public static string AnyLanguageYouSpeak => Loc.Text("onboarding.anyLanguageYouSpeak", "Any language you speak");

		public static string AskClickyWhenYoure => Loc.Text("onboarding.askClickyWhenYoure", "Ask Clicky when you're stuck");

		public static string AskMeToDo => Loc.Text("onboarding.askMeToDo", "Ask me to do it and I'll take the mouse while you watch. Move it anytime and it's yours again.");

		public static string BillionDollarAppClaude => Loc.Text("onboarding.billionDollarAppClaude", "~/billion-dollar-app — claude");

		public static string Blue => Loc.Text("onboarding.blue", "Blue");

		public static string BroYouOweMe => Loc.Text("onboarding.broYouOweMe", "Bro you owe me $20.");

		public static string ChooseTheLanguageYou => Loc.Text("onboarding.chooseTheLanguageYou", "Choose the language you speak in");

		public static string CircleAnythingAskAbout => Loc.Text("onboarding.circleAnythingAskAbout", "Circle anything, ask about it");

		public static string ClickAllowInThe => Loc.Text("onboarding.clickAllowInThe", "Click Allow in the Windows prompt.");

		public static string ClickAllowWhenWindows => Loc.Text("onboarding.clickAllowWhenWindows", "Click Allow when Windows asks.");

		public static string ClickShowMeFirst => Loc.Text("onboarding.clickShowMeFirst", "click show me first, you can talk to me after <3");

		public static string ClickysAreAiAgents => Loc.Text("onboarding.clickysAreAiAgents", "Clickys are AI agents that do work for you on your PC, each with its own memory.");

		public static string Ctrl => Loc.Text("onboarding.ctrl", "Ctrl");

		public static string DemoOfCirclingSomething => Loc.Text("onboarding.demoOfCirclingSomething", "Demo of circling something on screen while holding the shortcut");

		public static string DictateAnywhere => Loc.Text("onboarding.dictateAnywhere", "Dictate anywhere");

		public static string DoubleTapCtrlAnd => Loc.Text("onboarding.doubleTapCtrlAnd", "Double-tap Ctrl and you can just talk to me ChatGPT style. But, just a note I use Claude in the background!");

		public static string DraftedFromYourScreen => Loc.Text("onboarding.draftedFromYourScreen", "drafted from your screen (◠\u203f◠)");

		public static string DrivingPressEscTo => Loc.Text("onboarding.drivingPressEscTo", "driving… press esc to take it back");

		public static string ExactlyMarkedAndUnderstood => Loc.Text("onboarding.exactlyMarkedAndUnderstood", "exactly. marked and understood (¬\u203f¬)");

		public static string ExplainWhatsOnMyScreen => Loc.Text("onboarding.explainWhatsOnMyScreen", "Explain what's on my screen");

		public static string FineIllKeepGoing => Loc.Text("onboarding.fineIllKeepGoing", "fine, i'll keep going");

		public static string FirstCanIHear => Loc.Text("onboarding.firstCanIHear", "First, can I hear you?");

		public static string FirstIllWriteYou => Loc.Text("onboarding.firstIllWriteYou", "First, I'll write you a little list.");

		public static string FoundItThatBox => Loc.Text("onboarding.foundItThatBox", "found it. that box is always a double-tap away ( \u02d8▽\u02d8)");

		public static string FourQuickQuestionsAbout => Loc.Text("onboarding.fourQuickQuestionsAbout", "Four quick questions about you, so I can make this whole thing actually useful for you.");

		public static string GotIt => Loc.Text("onboarding.gotIt", "Got it…");

		public static string GrantScreenCapture => Loc.Text("onboarding.grantScreenCapture", "Grant Screen Capture");

		public static string Green => Loc.Text("onboarding.green", "Green");

		public static string HelpMeThinkSomethingThrough => Loc.Text("onboarding.helpMeThinkSomethingThrough", "Help me think something through");

		public static string HeresHowIdHelp => Loc.Text("onboarding.heresHowIdHelp", "Here's how I'd help you");

		public static string HeyClaudeMakeMe => Loc.Text("onboarding.heyClaudeMakeMe", "Hey Claude, make me a billion-dollar app, make no mistakes");

		public static string HeyclickyIsGettingReady => Loc.Text("onboarding.heyclickyIsGettingReady", "HeyClicky is getting ready…");

		public static string HeyclickyIsSpeaking => Loc.Text("onboarding.heyclickyIsSpeaking", "HeyClicky is speaking…");

		public static string HighlightAnythingThenAsk => Loc.Text("onboarding.highlightAnythingThenAsk", "highlight anything, then ask");

		public static string HoldCtrlAltAnd => Loc.Text("onboarding.holdCtrlAltAnd", "Hold Ctrl+Alt and talk: I need your microphone for that.");

		public static string HoldTheKeysCircle => Loc.Text("onboarding.holdTheKeysCircle", "Hold the keys, circle something on your screen with the cursor, and ask about it. Like this:");

		public static string HoldTheKeysDown => Loc.Text("onboarding.holdTheKeysDown", "Hold the keys down, say hi or tell me your name, then let go. I'm listening the whole time you hold them.");

		public static string ICanDriveYour => Loc.Text("onboarding.iCanDriveYour", "I can drive your computer too");

		public static string ICantHearYou => Loc.Text("onboarding.iCantHearYou", "I can't hear you yet.");

		public static string ILookAtYour => Loc.Text("onboarding.iLookAtYour", "I look at your screen when you ask, so I can point at things and draw on it.");

		public static string IReadWhatsOn => Loc.Text("onboarding.iReadWhatsOn", "I read what's on your screen and write the text for you, right at your cursor. Works anywhere.");

		public static string ISeeWhatYou => Loc.Text("onboarding.iSeeWhatYou", "I see what you see. Hold the keys, ask, and watch your screen.");

		public static string ITypeExactlyWhat => Loc.Text("onboarding.iTypeExactlyWhat", "I type exactly what you say, clean it up, and instantly put it into any box. Works in any program.");

		public static string IllTypeTheReply => Loc.Text("onboarding.illTypeTheReply", "i'll type the reply in here myself…");

		public static string ImCuriousAboutYou => Loc.Text("onboarding.imCuriousAboutYou", "I'm curious about you.");

		public static string ImTotallyJustCurious => Loc.Text("onboarding.imTotallyJustCurious", "I'm totally just curious, I have four quick questions. What are you working on these days? What's your story?");

		public static string LetClickyDoThe => Loc.Text("onboarding.letClickyDoThe", "Let Clicky do the clicking");

		public static string LetMeHearYou => Loc.Text("onboarding.letMeHearYou", "Let me hear you");

		public static string LetMeSeeYour => Loc.Text("onboarding.letMeSeeYour", "Let me see your screen");

		public static string LetsStart => Loc.Text("onboarding.letsStart", "Let's start");

		public static string Listening => Loc.Text("onboarding.listening", "listening…");

		public static string LoudAndClear => Loc.Text("onboarding.loudAndClear", "loud and clear ٩(◕\u203f◕)۶");

		public static string MeetHeyclicky => Loc.Text("onboarding.meetHeyclicky", "Meet HeyClicky");

		public static string MeetYourClickys => Loc.Text("onboarding.meetYourClickys", "Meet your Clickys.");

		public static string MeetYourFirstClicky => Loc.Text("onboarding.meetYourFirstClicky", "Meet your first Clicky.");

		public static string MicrophoneLevelMeter => Loc.Text("onboarding.microphoneLevelMeter", "Microphone level meter");

		public static string MoreLanguages => Loc.Text("onboarding.moreLanguages", "More languages");

		public static string MuchBetterNowYoull => Loc.Text("onboarding.muchBetterNowYoull", "much better. now you'll actually hear me ヽ(^o^)ノ");

		public static string MyLordAreYouSure => Loc.Text("onboarding.myLordAreYouSure", "my lord, are you sure?");

		public static string NahImGood => Loc.Text("onboarding.nahImGood", "nah, i'm good");

		public static string NeedPermissionsToGet => Loc.Text("onboarding.needPermissionsToGet", "Need permissions to get started.");

		public static string NewItem => Loc.Text("onboarding.newItem", "New item");

		public static string NextDrawOnYour => Loc.Text("onboarding.nextDrawOnYour", "Next: draw on your screen");

		public static string NextRowWhenTo => Loc.Text("onboarding.nextRowWhenTo", "Next row: when to ask me.");

		public static string NextScreenDictation => Loc.Text("onboarding.nextScreenDictation", "Next, screen dictation.");

		public static string NiceToMeetYou => Loc.Text("onboarding.niceToMeetYou", "nice to meet you (◠\u203f◠)");

		public static string NotInTheMood => Loc.Text("onboarding.notInTheMood", "Not in the mood to talk? Type");

		public static string NowIllTickOff => Loc.Text("onboarding.nowIllTickOff", "Now I'll tick off the first two.");

		public static string OkayCheckThisOut => Loc.Text("onboarding.okayCheckThisOut", "Okay, check this out. So, I live in your Mac's notch. It looks like this.");

		public static string OkayLetMeRead => Loc.Text("onboarding.okayLetMeRead", "Okay, let me read that. Oof, tricky one. Here, I'm writing you a reply so you can stand your ground.");

		public static string OneMoment => Loc.Text("onboarding.oneMoment", "One moment...");

		public static string OneMomentSettingUp => Loc.Text("onboarding.oneMomentSettingUp", "One moment, setting up your Clickys");

		public static string OpenTheBitcoinPaperAndDraw => Loc.Text("onboarding.openTheBitcoinPaperAndDraw", "Open the Bitcoin paper and draw on it");

		public static string OrTypeHere => Loc.Text("onboarding.orTypeHere", "Or type here");

		public static string PickADisplayIn => Loc.Text("onboarding.pickADisplayIn", "Pick a display in the picker.");

		public static string PleaseDriveMyComputer => Loc.Text("onboarding.pleaseDriveMyComputer", "Please drive my computer and make a list");

		public static string PleaseWriteAReply => Loc.Text("onboarding.pleaseWriteAReply", "Please write a reply to this email");

		public static string PressTheCombo => Loc.Text("onboarding.pressTheCombo", "press the combo");

		public static string Pressed => Loc.Text("onboarding.pressed", ", pressed");

		public static string QuizMeOnThePeriodicTable => Loc.Text("onboarding.quizMeOnThePeriodicTable", "Quiz me on the periodic table");

		public static string Red => Loc.Text("onboarding.red", "Red");

		public static string SayAnythingOutLoud => Loc.Text("onboarding.sayAnythingOutLoud", "Say anything out loud. If the bars dance, your mic works. I hear best on built-in or wired mics: Bluetooth ones get flaky.");

		public static string ScreenCapture => Loc.Text("onboarding.screenCapture", "Screen capture");

		public static string ScreenCaptureIsReady => Loc.Text("onboarding.screenCaptureIsReady", "Screen capture is ready.");

		public static string SeesYourScreenTalks => Loc.Text("onboarding.seesYourScreenTalks", "Sees your screen, talks back, runs your apps.");

		public static string SettingUpYourSpace => Loc.Text("onboarding.settingUpYourSpace", "Setting up your space…");

		public static string ShowClickyWhatYoure => Loc.Text("onboarding.showClickyWhatYoure", "Show Clicky what you're working on");

		public static string ShowMeAHeartIn3d => Loc.Text("onboarding.showMeAHeartIn3d", "Show me a heart in 3D");

		public static string ShowMeHowYoud => Loc.Text("onboarding.showMeHowYoud", "Show me how you'd help me");

		public static string SignInToGet => Loc.Text("onboarding.signInToGet", "Sign in to get started");

		public static string SkipDemo => Loc.Text("onboarding.skipDemo", "Skip demo");

		public static string SkippedVeryBraveGodSpeedMy => Loc.Text("onboarding.skippedVeryBraveGodSpeedMy", "skipped? very brave. god speed my friend. here if you need me, just press ctrl + alt");

		public static string SoImHeyclickyIm => Loc.Text("onboarding.soImHeyclickyIm", "So, I'm HeyClicky! I'm here to help you make things, learn things, start a business, whatever you're going for.");

		public static string SorryIllLetYou => Loc.Text("onboarding.sorryIllLetYou", "sorry, i'll let you use the shortcut right after i'm done!");

		public static string SorryLetMeFinish => Loc.Text("onboarding.sorryLetMeFinish", "sorry, let me finish the tour first. you can send this right after!");

		public static string Speaking => Loc.Text("onboarding.speaking", "speaking…");

		public static string StartingInTheBackground => Loc.Text("onboarding.startingInTheBackground", "Starting in the background");

		public static string SuggestedForYou => Loc.Text("onboarding.suggestedForYou", "Suggested for you");

		public static string SwitchToVoice => Loc.Text("onboarding.switchToVoice", "Switch to voice");

		public static string SwitchToVoiceMode => Loc.Text("onboarding.switchToVoiceMode", "Switch to voice mode, then hold the keyboard shortcut to answer. Release to send.");

		public static string TakingOverYourMouse => Loc.Text("onboarding.takingOverYourMouse", "Taking over your mouse");

		public static string TapItTwiceQuickly => Loc.Text("onboarding.tapItTwiceQuickly", "tap it twice, quickly");

		public static string TestMeOnWhatsOnMyScreen => Loc.Text("onboarding.testMeOnWhatsOnMyScreen", "Test me on what's on my screen");

		public static string TestingTesting12 => Loc.Text("onboarding.testingTesting12", "Testing, testing, 1, 2, 3");

		public static string ThanksForTheChat => Loc.Text("onboarding.thanksForTheChat", "thanks for the chat (◕\u203f◕)");

		public static string ThatWasMeOn => Loc.Text("onboarding.thatWasMeOn", "That was me on your mouse. Ask me to do it for you, in any app, and I will.");

		public static string ThatWorksInEvery => Loc.Text("onboarding.thatWorksInEvery", "that works in every text field on your PC ᕕ( ᐛ )ᕗ");

		public static string ThatsItImAllYoursNow => Loc.Text("onboarding.thatsItImAllYoursNow", "that's it! i'm all yours now. hold ctrl + alt and im here. learn something new, get feedback on a design, spawn a research agent, whatever!");

		public static string TheresOneMoreThing => Loc.Text("onboarding.theresOneMoreThing", "There's one more thing...");

		public static string TheyLiveInYour => Loc.Text("onboarding.theyLiveInYour", "They live in your Home, up in the notch, with a few first things you could hand them. I'll show you around at the end of the tour.");

		public static string Thinking => Loc.Text("onboarding.thinking", "thinking…");

		public static string ThisIsHowYou => Loc.Text("onboarding.thisIsHowYou", "This is how you talk to me");

		public static string ThisIsTheLanguage => Loc.Text("onboarding.thisIsTheLanguage", "This is the language you speak in day-to-day.");

		public static string ToMe => Loc.Text("onboarding.toMe", "to me");

		public static string TryItOutHover => Loc.Text("onboarding.tryItOutHover", "Try it out! Hover the notch at the top of your screen and you'll see me in my new home.");

		public static string TryThisAfterThe => Loc.Text("onboarding.tryThisAfterThe", "try this after the demo!");

		public static string TurnOnLetApps => Loc.Text("onboarding.turnOnLetApps", "Turn on “Let apps access your microphone” in Settings, then come back here.");

		public static string TurnOnLetDesktop => Loc.Text("onboarding.turnOnLetDesktop", "Turn on “Let desktop apps access your microphone” in Settings, then come back here.");

		public static string TurnOnMicrophoneAccess => Loc.Text("onboarding.turnOnMicrophoneAccess", "Turn on microphone access for HeyClicky, then come back.");

		public static string TurnOnMicrophoneAccessForHeyclicky => Loc.Text("onboarding.turnOnMicrophoneAccessForHeyclicky", "Turn on microphone access for HeyClicky in Settings, then come back here.");

		public static string TurnOnMicrophoneAccessInSettings => Loc.Text("onboarding.turnOnMicrophoneAccessInSettings", "Turn on “Microphone access” in Settings, then come back here.");

		public static string TurnOnScreenCapture => Loc.Text("onboarding.turnOnScreenCapture", "Turn on screen capture for HeyClicky, then come back.");

		public static string TurnTourMusicOff => Loc.Text("onboarding.turnTourMusicOff", "Turn tour music off");

		public static string TurnTourMusicOn => Loc.Text("onboarding.turnTourMusicOn", "Turn tour music on");

		public static string TurnYourSoundOn => Loc.Text("onboarding.turnYourSoundOn", "Turn your sound on and tap the button below.");

		public static string TypeToMe => Loc.Text("onboarding.typeToMe", "Type to me");

		public static string VoiceDrawingTextMode => Loc.Text("onboarding.voiceDrawingTextMode", "Voice, drawing, text mode, agents: you've seen it all. But, hey, can I show you one more thing?");

		public static string WaitingForYou => Loc.Text("onboarding.waitingForYou", "waiting for you…");

		public static string WelcomeToClaudeCode => Loc.Text("onboarding.welcomeToClaudeCode", "Welcome to Claude Code!");

		public static string WhatsHappeningInTheWorldToday => Loc.Text("onboarding.whatsHappeningInTheWorldToday", "What's happening in the world today?");

		public static string WindowsKey => Loc.Text("onboarding.windowsKey", "Windows key");

		public static string Yellow => Loc.Text("onboarding.yellow", "Yellow");

		public static string YouCanAlsoDictate => Loc.Text("onboarding.youCanAlsoDictate", "You can also dictate word-for-word");

		public static string YouCanStartThese => Loc.Text("onboarding.youCanStartThese", "you can start these from your notch once we're done here!");

		public static string YouWereDestinedForThis => Loc.Text("onboarding.youWereDestinedForThis", "you were destined for this onboarding. born for it. it won't disappoint you.");

		public static string YoudSeeMeTalking => Loc.Text("onboarding.youdSeeMeTalking", "You'd see me talking and hear nothing. One click fixes it before we start.");

		public static string YourList => Loc.Text("onboarding.yourList", "Your list");

		public static string YourMicrophoneIsTurned => Loc.Text("onboarding.yourMicrophoneIsTurned", "Your microphone is turned off.");

		public static string YourName => Loc.Text("onboarding.yourName", "[your name]");

		public static string YourOrganizationTurnedIt => Loc.Text("onboarding.yourOrganizationTurnedIt", "Your organization turned it off for apps. Ask your IT team to allow it, then come back.");

		public static string YourWordsLandHere => Loc.Text("onboarding.yourWordsLandHere", "your words land here…");

		public static string YoureAllSet => Loc.Text("onboarding.youreAllSet", "You're all set");

		public static string AlrightValueImTaking(object? value)
		{
			return Loc.Text("onboarding.alrightValueImTaking", "Alright {value}, I'm taking over your mouse now. Just watch me.", ("value", value));
		}

		public static string AndIMadeMore(long count)
		{
			return Loc.Text("onboarding.andIMadeMore", " {count, plural, other {And I made # more just for you.}}", ("count", count));
		}

		public static string DoubleTapAndYou(object? displayLabel)
		{
			return Loc.Text("onboarding.doubleTapAndYou", "Double-tap {displayLabel} and you can just talk to me ChatGPT style. But, just a note I use Claude in the background!", ("displayLabel", displayLabel));
		}

		public static string FarzaMadeWhichEveryone(object? castNames)
		{
			return Loc.Text("onboarding.farzaMadeWhichEveryone", "Farza made {castNames}, which everyone starts with. Each Clicky is an AI agent with its own memory that does work for you on your PC.", ("castNames", castNames));
		}

		public static string GoToStep(object? stepIndex)
		{
			return Loc.Text("onboarding.goToStep", "Go to step {stepIndex}", ("stepIndex", stepIndex));
		}

		public static string HoldAndAskMe(object? shortcutDescription)
		{
			return Loc.Text("onboarding.holdAndAskMe", "(^_^) hold {shortcutDescription} and ask me something.", ("shortcutDescription", shortcutDescription));
		}

		public static string HoldToAnswer(object? displayDescription)
		{
			return Loc.Text("onboarding.holdToAnswer", "Hold {displayDescription} to answer", ("displayDescription", displayDescription));
		}

		public static string Key(object? name, object? isPressed)
		{
			return Loc.Text("onboarding.key", "{name} key{isPressed}", ("name", name), ("isPressed", isPressed));
		}

		public static string MyNameIs(object? firstName)
		{
			return Loc.Text("onboarding.myNameIs", "My name is {firstName}", ("firstName", firstName));
		}

		public static string PressAndYouCan(object? displayDescription)
		{
			return Loc.Text("onboarding.pressAndYouCan", "Press {displayDescription} and you can just talk to me ChatGPT style. But, just a note I use Claude in the background!", ("displayDescription", displayDescription));
		}

		public static string PressToIntroduceYourself(object? voiceHoldShortcutCursorDescription)
		{
			return Loc.Text("onboarding.pressToIntroduceYourself", "press {voiceHoldShortcutCursorDescription} to introduce yourself in your language", ("voiceHoldShortcutCursorDescription", voiceHoldShortcutCursorDescription));
		}

		public static string Say(object? spokenText)
		{
			return Loc.Text("onboarding.say", "Say: {spokenText}", ("spokenText", spokenText));
		}

		public static string SkippedVeryBraveGod(object? voiceHoldShortcutCursorDescription)
		{
			return Loc.Text("onboarding.skippedVeryBraveGod", "skipped? very brave. god speed my friend. here if you need me, just press {voiceHoldShortcutCursorDescription}", ("voiceHoldShortcutCursorDescription", voiceHoldShortcutCursorDescription));
		}

		public static string StepNotReachedYet(object? stepIndex)
		{
			return Loc.Text("onboarding.stepNotReachedYet", "Step {stepIndex}, not reached yet", ("stepIndex", stepIndex));
		}

		public static string StepOf(object? currentVisibleIndex, object? count)
		{
			return Loc.Text("onboarding.stepOf", "Step {currentVisibleIndex} of {count}", ("currentVisibleIndex", currentVisibleIndex), ("count", count));
		}

		public static string ThatsItImAll(object? voiceHoldShortcutCursorDescription)
		{
			return Loc.Text("onboarding.thatsItImAll", "that's it! i'm all yours now. hold {voiceHoldShortcutCursorDescription} and im here. learn something new, get feedback on a design, spawn a research agent, whatever!", ("voiceHoldShortcutCursorDescription", voiceHoldShortcutCursorDescription));
		}
	}

	public static class Permissions
	{
		public static string Access => Loc.Text("permissions.access", "Access");

		public static string Accessibility => Loc.Text("permissions.accessibility", "Accessibility");

		public static string AccessibilityIsReady => Loc.Text("permissions.accessibilityIsReady", "Accessibility is ready.");

		public static string AccessibilityShouldNotNeed => Loc.Text("permissions.accessibilityShouldNotNeed", "Accessibility should not need a relaunch. If it still looks stuck, reopen the pane and make sure HeyClicky is fully allowed.");

		public static string AddAndEnableHeyclicky => Loc.Text("permissions.addAndEnableHeyclicky", "Add and enable HeyClicky in Screen & System Audio Recording, not System Audio Recording Only. If you used the audio-only list, add it to the screen-recording list too.");

		public static string AllowMicrophone => Loc.Text("permissions.allowMicrophone", "Allow Microphone");

		public static string AlreadyEnabledInSettings => Loc.Text("permissions.alreadyEnabledInSettings", "Already enabled in Settings? Reopen to apply it.");

		public static string ApproveHeyclickyInThe => Loc.Text("permissions.approveHeyclickyInThe", "Approve HeyClicky in the native Mac dialog. If you close or deny it, this row will change to Open so you can finish the step from System Settings.");

		public static string Capture => Loc.Text("permissions.capture", "Capture");

		public static string CheckingThatHeyclickyCan => Loc.Text("permissions.checkingThatHeyclickyCan", "Checking that HeyClicky can see your screen…");

		public static string ClickAllowInThe => Loc.Text("permissions.clickAllowInThe", "Click Allow in the Mac prompt.");

		public static string ClickGrantAccessTo => Loc.Text("permissions.clickGrantAccessTo", "Click Grant Access to verify screen capture. Mac may ask you to allow it.");

		public static string ClickOpenSystemSettings => Loc.Text("permissions.clickOpenSystemSettings", "Click Open System Settings when Mac asks.");

		public static string ClickQuitReopenTo => Loc.Text("permissions.clickQuitReopenTo", "Click Quit & Reopen to finish Screen Recording.");

		public static string CompleteScreenAccess => Loc.Text("permissions.completeScreenAccess", "Complete screen access");

		public static string DragHeyclickyIntoThe => Loc.Text("permissions.dragHeyclickyIntoThe", "Drag HeyClicky into the Accessibility list.");

		public static string DragIntoScreenSystem => Loc.Text("permissions.dragIntoScreenSystem", "Drag into “Screen & System Audio Recording”, not the audio-only list.");

		public static string DragMeIntoScreen => Loc.Text("permissions.dragMeIntoScreen", "Drag me into Screen Recording.");

		public static string DragMeIntoThe => Loc.Text("permissions.dragMeIntoThe", "Drag me into the Accessibility list.");

		public static string DragMeIntoTheScreenRecording => Loc.Text("permissions.dragMeIntoTheScreenRecording", "Drag me into the Screen Recording list.");

		public static string EnableHeyclickyThenChoose => Loc.Text("permissions.enableHeyclickyThenChoose", "Enable HeyClicky, then choose Quit & Reopen if asked.");

		public static string FinishAccessibilityInSystem => Loc.Text("permissions.finishAccessibilityInSystem", "Finish Accessibility in System Settings.");

		public static string FinishAllowingMeIn => Loc.Text("permissions.finishAllowingMeIn", "Finish allowing me in Settings.");

		public static string FinishThePermissionStep => Loc.Text("permissions.finishThePermissionStep", "Finish the permission step above");

		public static string FinishTheStepAbove => Loc.Text("permissions.finishTheStepAbove", "Finish the step above to continue.");

		public static string FlipMyToggleOn => Loc.Text("permissions.flipMyToggleOn", "Flip my toggle on.");

		public static string GrantAccess => Loc.Text("permissions.grantAccess", "Grant Access");

		public static string GrantAccessibility => Loc.Text("permissions.grantAccessibility", "Grant Accessibility");

		public static string GrantScreenRecording => Loc.Text("permissions.grantScreenRecording", "Grant Screen Recording");

		public static string HeyclickyCanInspectThe => Loc.Text("permissions.heyclickyCanInspectThe", "HeyClicky can inspect the displays you approved whenever a help request needs screen context.");

		public static string HeyclickyCanNowFollow => Loc.Text("permissions.heyclickyCanNowFollow", "HeyClicky can now follow focus changes and stay attached to the app you’re actually using.");

		public static string HeyclickyCanNowSee => Loc.Text("permissions.heyclickyCanNowSee", "HeyClicky can now see your displays during explicit help requests and image follow-ups.");

		public static string HeyclickyOnlyCapturesPixels => Loc.Text("permissions.heyclickyOnlyCapturesPixels", "HeyClicky only captures pixels during an explicit help request.");

		public static string HeyclickyOnlyListensWhile => Loc.Text("permissions.heyclickyOnlyListensWhile", "HeyClicky only listens while you hold the shortcut.");

		public static string HeyclickyTakesScreenshotsOnly => Loc.Text("permissions.heyclickyTakesScreenshotsOnly", "HeyClicky takes screenshots only during a help request. Open Settings and add HeyClicky to the Screen & System Audio Recording list.");

		public static string HeyclickyUsesAccessibilityTo => Loc.Text("permissions.heyclickyUsesAccessibilityTo", "HeyClicky uses Accessibility to follow the focused app, attach to text inputs, and keep the companion feeling physically connected to your workflow.");

		public static string ICouldntTakeA => Loc.Text("permissions.iCouldntTakeA", "I couldn't take a test screenshot.");

		public static string ICouldntTakeATestScreenshot => Loc.Text("permissions.iCouldntTakeATestScreenshot", "I couldn't take a test screenshot. Try again.");

		public static string INeedAccessibilityPermissions => Loc.Text("permissions.iNeedAccessibilityPermissions", "I need accessibility permissions.");

		public static string INeedScreenShare => Loc.Text("permissions.iNeedScreenShare", "I need screen share.");

		public static string IOnlySeeYour => Loc.Text("permissions.iOnlySeeYour", "I only see your screen when you press the hotkey.");

		public static string IfHeyclickyIsEnabled => Loc.Text("permissions.ifHeyclickyIsEnabled", "If HeyClicky is enabled in Settings, reopen it to apply the change. Otherwise enable it there first.");

		public static string IfMacosAsksYou => Loc.Text("permissions.ifMacosAsksYou", "If macOS asks you to Quit & Reopen after enabling access, follow that prompt.");

		public static string IfTheSystemAlert => Loc.Text("permissions.ifTheSystemAlert", "If the system alert is still on screen, choose Open System Settings there. As soon as Settings opens, HeyClicky will attach the guide automatically.");

		public static string IfTheSystemDialog => Loc.Text("permissions.ifTheSystemDialog", "If the system dialog closed, you can use the button below to relaunch HeyClicky manually.");

		public static string IfYouCloseThe => Loc.Text("permissions.ifYouCloseThe", "If you close the alert instead, this row will quietly switch to Open so you can retry the handoff yourself.");

		public static string IfYouCloseTheAlertInstead => Loc.Text("permissions.ifYouCloseTheAlertInstead", "If you close the alert instead, this row will settle into Open so you can launch Settings manually afterward.");

		public static string IfYourMacAsks => Loc.Text("permissions.ifYourMacAsks", "If your Mac asks, allow HeyClicky. This moves on by itself once the test screenshot works.");

		public static string ImHeyclickyDragMe => Loc.Text("permissions.imHeyclickyDragMe", "I’m HeyClicky — drag me into the list above.");

		public static string ImHeyclickyTurnMy => Loc.Text("permissions.imHeyclickyTurnMy", "I’m HeyClicky — turn my toggle on above.");

		public static string LetHeyclickyReachThe => Loc.Text("permissions.letHeyclickyReachThe", "Let HeyClicky reach the controls you’re already touching.");

		public static string LetHeyclickySeePixels => Loc.Text("permissions.letHeyclickySeePixels", "Let HeyClicky see pixels only when you explicitly ask.");

		public static string LetHeyclickyTakeOne => Loc.Text("permissions.letHeyclickyTakeOne", "Let HeyClicky take one test screenshot.");

		public static string LookForHeyclickyAbove => Loc.Text("permissions.lookForHeyclickyAbove", "Look for HeyClicky above, then flip the toggle on.");

		public static string MacCanRequireA => Loc.Text("permissions.macCanRequireA", "Mac can require a relaunch after you toggle Screen Recording on.");

		public static string Mic => Loc.Text("permissions.mic", "Mic");

		public static string MicrophoneIsReady => Loc.Text("permissions.microphoneIsReady", "Microphone is ready.");

		public static string NeededForFocusTracking => Loc.Text("permissions.neededForFocusTracking", "Needed for focus tracking and handoff, not background watching.");

		public static string OnlyWhileYoureHolding => Loc.Text("permissions.onlyWhileYoureHolding", "Only while you’re holding the shortcut.");

		public static string OpenAccessibilitySettings => Loc.Text("permissions.openAccessibilitySettings", "Open Accessibility Settings");

		public static string OpenMicrophoneSettings => Loc.Text("permissions.openMicrophoneSettings", "Open Microphone Settings");

		public static string OpenScreenRecordingSettings => Loc.Text("permissions.openScreenRecordingSettings", "Open Screen Recording Settings");

		public static string PickADisplayTo => Loc.Text("permissions.pickADisplayTo", "Pick a display to finish.");

		public static string PushToTalkAnd => Loc.Text("permissions.pushToTalkAnd", "Push-to-talk and voice follow-ups can now start immediately whenever you need them.");

		public static string QuitReopenHeyclicky => Loc.Text("permissions.quitReopenHeyclicky", "Quit & Reopen HeyClicky");

		public static string ReopenToCheckMicrophone => Loc.Text("permissions.reopenToCheckMicrophone", "Reopen to check microphone access.");

		public static string SamePatternAsAccessibility => Loc.Text("permissions.samePatternAsAccessibility", "Same pattern as Accessibility: if the system alert is still open, choose Open System Settings there. HeyClicky will attach the helper as soon as the Screen Recording pane comes forward.");

		public static string Screen => Loc.Text("permissions.screen", "Screen");

		public static string ScreenContent => Loc.Text("permissions.screenContent", "Screen Content");

		public static string ScreenContentIsReady => Loc.Text("permissions.screenContentIsReady", "Screen content is ready.");

		public static string ScreenRecording => Loc.Text("permissions.screenRecording", "Screen Recording");

		public static string ScreenRecordingIsReady => Loc.Text("permissions.screenRecordingIsReady", "Screen Recording is ready.");

		public static string ShowAccessibilityPrompt => Loc.Text("permissions.showAccessibilityPrompt", "Show Accessibility Prompt");

		public static string SpeechRecognitionStaysOn => Loc.Text("permissions.speechRecognitionStaysOn", "Speech Recognition stays on the current fallback path for this first version.");

		public static string TheGuideWillStay => Loc.Text("permissions.theGuideWillStay", "The guide will stay attached to System Settings while you drag HeyClicky into the list above. If the app does not show up automatically, reveal it in Finder and drag from there.");

		public static string TheMicrophonePowersPush => Loc.Text("permissions.theMicrophonePowersPush", "The microphone powers push-to-talk, HUD follow-up voice, and handoff capture. Nothing stays hot in the background unless you explicitly start it.");

		public static string ThisChecksThatHeyclicky => Loc.Text("permissions.thisChecksThatHeyclicky", "This checks that HeyClicky can see your screen. Your Mac may ask you to allow it once.");

		public static string ThisIsTheNormal => Loc.Text("permissions.thisIsTheNormal", "This is the normal Mac handoff after the Screen Recording toggle flips on. HeyClicky will reopen automatically and continue the flow.");

		public static string ThisLetsMeHear => Loc.Text("permissions.thisLetsMeHear", "This lets me hear your voice.");

		public static string ThisLetsMeWork => Loc.Text("permissions.thisLetsMeWork", "This lets me work in any app.");

		public static string TryAgain => Loc.Text("permissions.tryAgain", "Try Again");

		public static string TryAgainIfIt => Loc.Text("permissions.tryAgainIfIt", "Try again. If it keeps failing, Quit & Reopen HeyClicky and check that Screen & System Audio Recording is on for HeyClicky in System Settings.");

		public static string TurnHeyclickyOnIn => Loc.Text("permissions.turnHeyclickyOnIn", "Turn HeyClicky on in Screen Recording.");

		public static string TurnHeyclickyOnInSystemSettings => Loc.Text("permissions.turnHeyclickyOnInSystemSettings", "Turn HeyClicky on in System Settings. If macOS asks, choose Quit & Reopen to apply the change.");

		public static string TurnHeyclickyOnInTheMicrophone => Loc.Text("permissions.turnHeyclickyOnInTheMicrophone", "Turn HeyClicky on in the Microphone list.");

		public static string WaitingForMac => Loc.Text("permissions.waitingForMac", "Waiting for Mac…");

		public static string WaitingForTheMac => Loc.Text("permissions.waitingForTheMac", "Waiting for the Mac handoff.");

		public static string WaitingForTheMicrophone => Loc.Text("permissions.waitingForTheMicrophone", "Waiting for the microphone alert.");

		public static string WellOpenTheExact => Loc.Text("permissions.wellOpenTheExact", "We’ll open the exact Accessibility pane if Mac has already shown its one-time alert.");

		public static string YouStayInControl => Loc.Text("permissions.youStayInControl", "You stay in control of which display gets shared.");

		public static string Of(object? userFacingProgressIndex, object? userFacingTotalSteps, object? title)
		{
			return Loc.Text("permissions.of", "{userFacingProgressIndex} of {userFacingTotalSteps} · {title}", ("userFacingProgressIndex", userFacingProgressIndex), ("userFacingTotalSteps", userFacingTotalSteps), ("title", title));
		}
	}

	public static class Referral
	{
		public static string AFreeUsageReset => Loc.Text("referral.aFreeUsageReset", "a free usage reset");

		public static string AMonthOfPro => Loc.Text("referral.aMonthOfPro", "a month of Pro");

		public static string AllPaidOut => Loc.Text("referral.allPaidOut", "All paid out");

		public static string Apply => Loc.Text("referral.apply", "Apply");

		public static string ApplyCode => Loc.Text("referral.applyCode", "Apply code");

		public static string CashOutYourEarnings => Loc.Text("referral.cashOutYourEarnings", "Cash out your earnings");

		public static string CodeCopied => Loc.Text("referral.codeCopied", "Code copied");

		public static string CopyCode => Loc.Text("referral.copyCode", "Copy code");

		public static string CopyLink => Loc.Text("referral.copyLink", "Copy link");

		public static string CouldntAddThatCode => Loc.Text("referral.couldntAddThatCode", "Couldn't add that code. Check your connection and try again.");

		public static string CouldntCheckThatCode => Loc.Text("referral.couldntCheckThatCode", "Couldn't check that code. Try again in a moment.");

		public static string CouldntLoadYourReferral => Loc.Text("referral.couldntLoadYourReferral", "Couldn't load your referral code. Check your connection and try again.");

		public static string CouldntSaveThatCheck => Loc.Text("referral.couldntSaveThatCheck", "Couldn't save that. Check your connection and try again.");

		public static string CouldntSaveThatTry => Loc.Text("referral.couldntSaveThatTry", "Couldn't save that. Try again in a moment.");

		public static string DoneYourDiscountIs => Loc.Text("referral.doneYourDiscountIs", "Done! Your discount is waiting at checkout.");

		public static string Earned => Loc.Text("referral.earned", "Earned");

		public static string EarnedYouAFree => Loc.Text("referral.earnedYouAFree", "Earned you a free reset");

		public static string EarnedYouAMonth => Loc.Text("referral.earnedYouAMonth", "Earned you a month of Pro");

		public static string EnterTheirCodeTo => Loc.Text("referral.enterTheirCodeTo", "Enter their code to get your discount on Pro or Max.");

		public static string EverythingYouEarnedHas => Loc.Text("referral.everythingYouEarnedHas", "Everything you earned has been sent to you.");

		public static string FinishItAndIm => Loc.Text("referral.finishItAndIm", "Finish it and I'm all yours");

		public static string ForEveryFriend => Loc.Text("referral.forEveryFriend", "For every friend");

		public static string Friend => Loc.Text("referral.friend", "/ friend");

		public static string FriendsCode => Loc.Text("referral.friendsCode", "Friend's code");

		public static string FriendsJoined => Loc.Text("referral.friendsJoined", "Friends joined");

		public static string GetPaid => Loc.Text("referral.getPaid", "Get paid");

		public static string GettingPaid => Loc.Text("referral.gettingPaid", "Getting paid");

		public static string HeyclickyCouldntLoadYour => Loc.Text("referral.heyclickyCouldntLoadYour", "HeyClicky couldn't load your referral page.");

		public static string HowLongTheyStick => Loc.Text("referral.howLongTheyStick", "How long they stick around");

		public static string HowLongTheyStickAround => Loc.Text("referral.howLongTheyStickAround", "how long they stick around");

		public static string ImSorryMyCeo => Loc.Text("referral.imSorryMyCeo", "I'm sorry my CEO yaps so much.");

		public static string InYourFirstYear => Loc.Text("referral.inYourFirstYear", "IN YOUR FIRST YEAR");

		public static string InviteFriendsGetFree => Loc.Text("referral.inviteFriendsGetFree", "Invite friends, get free resets.");

		public static string InviteFriendsGetPro => Loc.Text("referral.inviteFriendsGetPro", "Invite friends, get Pro free.");

		public static string JoinedThroughYourLink => Loc.Text("referral.joinedThroughYourLink", "Joined through your link");

		public static string Last30Days => Loc.Text("referral.last30Days", "Last 30 days");

		public static string LeftToCashOut => Loc.Text("referral.leftToCashOut", "Left to cash out");

		public static string LettersNumbersAndHyphens => Loc.Text("referral.lettersNumbersAndHyphens", "Letters, numbers and hyphens. Links you've already shared keep working.");

		public static string LinkCopied => Loc.Text("referral.linkCopied", "Link copied");

		public static string LoadingInviteFriends => Loc.Text("referral.loadingInviteFriends", "Loading Invite friends");

		public static string Mini => Loc.Text("referral.mini", "Mini");

		public static string Month => Loc.Text("referral.month", "/ month");

		public static string MoveASliderTo => Loc.Text("referral.moveASliderTo", "Move a slider to see what your referrals could earn.");

		public static string N1FreeReset => Loc.Text("referral.n1FreeReset", "1 free reset");

		public static string NobodyHasJoinedYet => Loc.Text("referral.nobodyHasJoinedYet", "Nobody has joined yet. Here's how your list will look once friends do.");

		public static string OkayLetMeShow => Loc.Text("referral.okayLetMeShow", "Okay, let me show you around");

		public static string OnItsWay => Loc.Text("referral.onItsWay", "On its way");

		public static string OpensAccountWhereYou => Loc.Text("referral.opensAccountWhereYou", "Opens Account, where you can use the reset");

		public static string PaidOut => Loc.Text("referral.paidOut", "Paid out");

		public static string PastTheRewardLimit => Loc.Text("referral.pastTheRewardLimit", "Past the reward limit");

		public static string PayingYou => Loc.Text("referral.payingYou", "Paying you");

		public static string PeopleYouveInvited => Loc.Text("referral.peopleYouveInvited", "People you've invited");

		public static string PickYourLink => Loc.Text("referral.pickYourLink", "Pick your link");

		public static string PickYourOwnLink => Loc.Text("referral.pickYourOwnLink", "Pick your own link");

		public static string Plus => Loc.Text("referral.plus", "Plus");

		public static string Pro => Loc.Text("referral.pro", "Pro");

		public static string ProOrMax => Loc.Text("referral.proOrMax", "Pro or Max");

		public static string ProOrMaxOn => Loc.Text("referral.proOrMaxOn", "Pro or Max on a monthly plan");

		public static string QuickTourInProgress => Loc.Text("referral.quickTourInProgress", "Quick tour in progress");

		public static string ReadyToPayOut => Loc.Text("referral.readyToPayOut", "Ready to pay out");

		public static string ReadyToPayOut2 => Loc.Text("referral.readyToPayOut2", "ready to pay out");

		public static string ReferralTerms => Loc.Text("referral.referralTerms", "Referral terms");

		public static string ReferralsArePaused => Loc.Text("referral.referralsArePaused", "Referrals are paused");

		public static string RequestPayout => Loc.Text("referral.requestPayout", "Request payout");

		public static string SameComputerAsYours => Loc.Text("referral.sameComputerAsYours", "Same computer as yours, no reward");

		public static string SameComputerNoReward => Loc.Text("referral.sameComputerNoReward", "Same computer, no reward");

		public static string SeePlans => Loc.Text("referral.seePlans", "See plans");

		public static string ShareThisToEarn => Loc.Text("referral.shareThisToEarn", "Share this to earn");

		public static string SignInToGet => Loc.Text("referral.signInToGet", "Sign in to get your referral code.");

		public static string SignInToGetYourReferral => Loc.Text("referral.signInToGetYourReferral", "Sign in to get your referral link.");

		public static string StartTheQuickTour => Loc.Text("referral.startTheQuickTour", "Start the quick tour");

		public static string SubscribedFor2Months => Loc.Text("referral.subscribedFor2Months", "Subscribed for 2 months");

		public static string SubscribedFor3Months => Loc.Text("referral.subscribedFor3Months", "Subscribed for 3 months");

		public static string ThatCodeDidntWork => Loc.Text("referral.thatCodeDidntWork", "That code didn't work.");

		public static string ThatNameIsntAvailable => Loc.Text("referral.thatNameIsntAvailable", "That name isn't available. Try another.");

		public static string TheFinePrint => Loc.Text("referral.theFinePrint", "The fine print");

		public static string TheirLinkOrName => Loc.Text("referral.theirLinkOrName", "Their link or name, like @sam");

		public static string ToCoverFirst => Loc.Text("referral.toCoverFirst", "To cover first");

		public static string ToCoverFirst2 => Loc.Text("referral.toCoverFirst2", "to cover first");

		public static string TotalEarned => Loc.Text("referral.totalEarned", "TOTAL EARNED");

		public static string TotalEarned2 => Loc.Text("referral.totalEarned2", "Total earned");

		public static string TotalPaidOut => Loc.Text("referral.totalPaidOut", "Total paid out");

		public static string UseItFromSettings => Loc.Text("referral.useItFromSettings", "Use it from Settings, in Account");

		public static string WaitingForFirstMessage => Loc.Text("referral.waitingForFirstMessage", "Waiting for first message");

		public static string WaitingForTheirFirst => Loc.Text("referral.waitingForTheirFirst", "Waiting for their first message");

		public static string WereNotTakingNew => Loc.Text("referral.wereNotTakingNew", "We're not taking new referrals right now. Check back soon.");

		public static string WereYouInvitedBy => Loc.Text("referral.wereYouInvitedBy", "Were you invited by a friend?");

		public static string WeveStoppedCashRewards => Loc.Text("referral.weveStoppedCashRewards", "We've stopped cash rewards for new invites. Friends now earn you a month of Pro or a free reset instead. What you earned before is still yours.");

		public static string WhatCountsAndWhat => Loc.Text("referral.whatCountsAndWhat", "What counts and what doesn't.");

		public static string WhatCountsWhatDoesnt => Loc.Text("referral.whatCountsWhatDoesnt", "What counts, what doesn't, and how payouts work.");

		public static string WhatYouCouldMake => Loc.Text("referral.whatYouCouldMake", "What you could make");

		public static string WhyYourBalanceIs => Loc.Text("referral.whyYourBalanceIs", "Why your balance is below zero");

		public static string WorksUntilYourFirst => Loc.Text("referral.worksUntilYourFirst", "Works until your first subscription, one code per account. If you signed up through a friend's link, it's already added.");

		public static string YouEarned => Loc.Text("referral.youEarned", "You earned");

		public static string YouJoinedWithA => Loc.Text("referral.youJoinedWithA", "You joined with a friend's code");

		public static string YouWereInvited => Loc.Text("referral.youWereInvited", "You were invited");

		public static string YoudReachedTheReward => Loc.Text("referral.youdReachedTheReward", "You'd reached the reward limit");

		public static string YourEarnings => Loc.Text("referral.yourEarnings", "Your earnings");

		public static string YourEarningsSoFar => Loc.Text("referral.yourEarningsSoFar", "Your earnings so far");

		public static string YourFriendsReferralCode => Loc.Text("referral.yourFriendsReferralCode", "Your friend's referral code");

		public static string YourInviteLink => Loc.Text("referral.yourInviteLink", "Your invite link");

		public static string YourLinkIsPaused => Loc.Text("referral.yourLinkIsPaused", "Your link is paused");

		public static string YourLinkName => Loc.Text("referral.yourLinkName", "Your link name");

		public static string AFriendInvitedYou(object? code)
		{
			return Loc.Text("referral.aFriendInvitedYou", "A friend invited you with the code {code}. There's nothing to enter: the discount comes off by itself when you upgrade.", ("code", code));
		}

		public static string AFriendInvitedYouWithThe(object? code)
		{
			return Loc.Text("referral.aFriendInvitedYouWithThe", "A friend invited you with the code {code}. There's nothing to enter: the discount comes off by itself when you upgrade on a monthly plan.", ("code", code));
		}

		public static string AMonthPlanEarns(object? priceText, object? earningsText, object? monthsText)
		{
			return Loc.Text("referral.aMonthPlanEarns", "A {priceText}/month plan earns you {earningsText} a month, {monthsText}.", ("priceText", priceText), ("earningsText", earningsText), ("monthsText", monthsText));
		}

		public static string AndAMonthBy(object? last)
		{
			return Loc.Text("referral.andAMonthBy", "and {last} a month by month twelve, still growing", ("last", last));
		}

		public static string DoneWaitingAndAll(object? minimumPayoutUsdCents)
		{
			return Loc.Text("referral.doneWaitingAndAll", "Done waiting and all yours. Once it hits {minimumPayoutUsdCents}, you can cash it out (\uff3e▽\uff3e)", ("minimumPayoutUsdCents", minimumPayoutUsdCents));
		}

		public static string Earn(object? commissionPercent)
		{
			return Loc.Text("referral.earn", "Earn {commissionPercent}", ("commissionPercent", commissionPercent));
		}

		public static string EarnPerFriendOn(object? rangeText, object? phrase)
		{
			return Loc.Text("referral.earnPerFriendOn", "Earn {rangeText} per friend on Pro or Max, plus {phrase} ", ("rangeText", rangeText), ("phrase", phrase));
		}

		public static string EarnPerFriendOnProOr(object? range, object? discount)
		{
			return Loc.Text("referral.earnPerFriendOnProOr", "Earn {range} per friend on Pro or Max. They get {discount}.", ("range", range), ("discount", discount));
		}

		public static string EarnRangePerFriendOnPro(object? range, object? rewardPhrase, object? discount)
		{
			return Loc.Text("referral.earnRangePerFriendOnPro", "Earn {range} per friend on Pro or Max, plus {rewardPhrase} when they start using HeyClicky. They get {discount}.", ("range", range), ("rewardPhrase", rewardPhrase), ("discount", discount));
		}

		public static string EarnRangeTextPer(object? rangeText, object? discountText)
		{
			return Loc.Text("referral.earnRangeTextPer", "Earn {rangeText} per friend on Pro or Max. They get {discountText}.", ("rangeText", rangeText), ("discountText", discountText));
		}

		public static string EmailAndWellSend(object? payoutContactEmail, object? leftToCashOutUsdCents)
		{
			return Loc.Text("referral.emailAndWellSend", "Email {payoutContactEmail} and we'll send you {leftToCashOutUsdCents}.", ("payoutContactEmail", payoutContactEmail), ("leftToCashOutUsdCents", leftToCashOutUsdCents));
		}

		public static string EnterTheirLinkOr(object? customerDiscountPercent, object? customerDiscountMonths, object? terms)
		{
			return Loc.Text("referral.enterTheirLinkOr", "Enter their link or name to get {customerDiscountPercent} off your {customerDiscountMonths} of {terms}. It also gives them credit for inviting you.", ("customerDiscountPercent", customerDiscountPercent), ("customerDiscountMonths", customerDiscountMonths), ("terms", terms));
		}

		public static string Example(object? name)
		{
			return Loc.Text("referral.example", "Example: {name}", ("name", name));
		}

		public static string ExampleNameLabel(object? name, object? label)
		{
			return Loc.Text("referral.exampleNameLabel", "Example: {name}, {label}", ("name", name), ("label", label));
		}

		public static string ForUpTo(object? commissionMonths)
		{
			return Loc.Text("referral.forUpTo", "for up to {commissionMonths}", ("commissionMonths", commissionMonths));
		}

		public static string GiveYourFriendsOff(object? customerDiscountPercent)
		{
			return Loc.Text("referral.giveYourFriendsOff", "Give your friends {customerDiscountPercent} off.", ("customerDiscountPercent", customerDiscountPercent));
		}

		public static string InYourFirstYearText(object? text)
		{
			return Loc.Text("referral.inYourFirstYearText", "In your first year: {text}", ("text", text));
		}

		public static string IsReadyEmailUs(object? availableUsdCents)
		{
			return Loc.Text("referral.isReadyEmailUs", "{availableUsdCents} is ready. Email us and we'll send it.", ("availableUsdCents", availableUsdCents));
		}

		public static string Joined(object? joinedDateFormatter)
		{
			return Loc.Text("referral.joined", "Joined {joinedDateFormatter}", ("joinedDateFormatter", joinedDateFormatter));
		}

		public static string LowToHighFloor(object? low, object? highFloor)
		{
			return Loc.Text("referral.lowToHighFloor", "{low} to {highFloor}", ("low", low), ("highFloor", highFloor));
		}

		public static string MoPlan(object? monthlyPriceUsdCents)
		{
			return Loc.Text("referral.moPlan", "{monthlyPriceUsdCents}/mo plan", ("monthlyPriceUsdCents", monthlyPriceUsdCents));
		}

		public static string MonthValue(object? value)
		{
			return Loc.Text("referral.monthValue", "Month {value}", ("value", value));
		}

		public static string NewPeopleCantJoin(object? payoutContactEmail)
		{
			return Loc.Text("referral.newPeopleCantJoin", "New people can't join through your link right now. Everything you have already earned is unchanged. Questions? Write to {payoutContactEmail}.", ("payoutContactEmail", payoutContactEmail));
		}

		public static string NewReferralsPerMonth(object? name)
		{
			return Loc.Text("referral.newReferralsPerMonth", "New {name} referrals per month", ("name", name));
		}

		public static string Of(object? customerDiscountMonths)
		{
			return Loc.Text("referral.of", "{customerDiscountMonths} of ", ("customerDiscountMonths", customerDiscountMonths));
		}

		public static string OfTheirSubscription(object? monthsText)
		{
			return Loc.Text("referral.ofTheirSubscription", "Of their subscription, {monthsText}.", ("monthsText", monthsText));
		}

		public static string OfYourFriendsPayments(long reversedPaymentCount)
		{
			return Loc.Text("referral.ofYourFriendsPayments", "{reversedPaymentCount, plural, =1 {One of your friends' payments got} other {# of your friends' payments got}}", ("reversedPaymentCount", reversedPaymentCount));
		}

		public static string Off(object? terms)
		{
			return Loc.Text("referral.off", "{terms} off", ("terms", terms));
		}

		public static string OffYour(object? discountPercent, object? discountMonths)
		{
			return Loc.Text("referral.offYour", "{discountPercent} off your {discountMonths}", ("discountPercent", discountPercent), ("discountMonths", discountMonths));
		}

		public static string On(object? planReferralCount, object? name)
		{
			return Loc.Text("referral.on", "{planReferralCount} on {name}", ("planReferralCount", planReferralCount), ("name", name));
		}

		public static string OnceTheyStartUsing(long limit)
		{
			return Loc.Text("referral.onceTheyStartUsing", "{limit, plural, one {Once they start using HeyClicky. Up to # friend.} other {Once they start using HeyClicky. Up to # friends.}}", ("limit", limit));
		}

		public static string OnceTheyStartUsingHeyclickyOf(long earned, object? limit)
		{
			return Loc.Text("referral.onceTheyStartUsingHeyclickyOf", "{earned, plural, other {Once they start using HeyClicky. # of {limit} earned.}}", ("earned", earned), ("limit", limit));
		}

		public static string PeopleYouveInvitedTotal(object? totalReferredCount)
		{
			return Loc.Text("referral.peopleYouveInvitedTotal", "People you've invited · {totalReferredCount}", ("totalReferredCount", totalReferredCount));
		}

		public static string RealMoneyNotCredits(object? minimumPayoutText)
		{
			return Loc.Text("referral.realMoneyNotCredits", "Real money, not credits. We pay out monthly once you've earned {minimumPayoutText}; smaller balances roll over.", ("minimumPayoutText", minimumPayoutText));
		}

		public static string ReferAMonthWho(object? mixPhrases, object? retainedMonthCount, object? firstYearExplanation)
		{
			return Loc.Text("referral.referAMonthWho", "Refer {mixPhrases} a month who each stay {retainedMonthCount}. {firstYearExplanation}", ("mixPhrases", mixPhrases), ("retainedMonthCount", retainedMonthCount), ("firstYearExplanation", firstYearExplanation));
		}

		public static string RefundedOrPulledBack(object? paymentsText, object? reversedUsdCents, object? whatHappens)
		{
			return Loc.Text("referral.refundedOrPulledBack", "{paymentsText} refunded or pulled back by their bank, so {reversedUsdCents} of what you earned came back out, and some of it had already been paid to you. {whatHappens}", ("paymentsText", paymentsText), ("reversedUsdCents", reversedUsdCents), ("whatHappens", whatHappens));
		}

		public static string ShareYourLinkYour(object? discountTextForFriend)
		{
			return Loc.Text("referral.shareYourLinkYour", "Share your link. Your friend gets {discountTextForFriend} their ", ("discountTextForFriend", discountTextForFriend));
		}

		public static string ShowMore(long hiddenFriendCount)
		{
			return Loc.Text("referral.showMore", "{hiddenFriendCount, plural, other {Show # more}}", ("hiddenFriendCount", hiddenFriendCount));
		}

		public static string ShowingYourLatestOf(long count, object? totalReferredCount)
		{
			return Loc.Text("referral.showingYourLatestOf", "{count, plural, other {Showing your latest # of {totalReferredCount}.}}", ("count", count), ("totalReferredCount", totalReferredCount));
		}

		public static string SubscribedFor(object? lengthText)
		{
			return Loc.Text("referral.subscribedFor", "Subscribed for {lengthText}", ("lengthText", lengthText));
		}

		public static string SubscribedForMonths(long months)
		{
			return Loc.Text("referral.subscribedForMonths", "{months, plural, one {Subscribed for # month} other {Subscribed for # months}}", ("months", months));
		}

		public static string ThatsAboutFirstYear(object? firstYearText)
		{
			return Loc.Text("referral.thatsAboutFirstYear", "That's about {firstYearText} in your first year, and the people who join late keep paying into the next.", ("firstYearText", firstYearText));
		}

		public static string ThatsAboutInYour(object? firstYearText)
		{
			return Loc.Text("referral.thatsAboutInYour", "That's about {firstYearText} in your first year.", ("firstYearText", firstYearText));
		}

		public static string ThenEveryMonthYou(object? monthlyUsdCents)
		{
			return Loc.Text("referral.thenEveryMonthYou", "then {monthlyUsdCents} every month you keep it up", ("monthlyUsdCents", monthlyUsdCents));
		}

		public static string TheyGet(object? discountTextForFriend)
		{
			return Loc.Text("referral.theyGet", "They get {discountTextForFriend}.", ("discountTextForFriend", discountTextForFriend));
		}

		public static string To(object? low, object? highText)
		{
			return Loc.Text("referral.to", "{low} to {highText}", ("low", low), ("highText", highText));
		}

		public static string UpTo(object? low)
		{
			return Loc.Text("referral.upTo", "up to {low}", ("low", low));
		}

		public static string WasSubscribedFor(object? lengthText)
		{
			return Loc.Text("referral.wasSubscribedFor", "Was subscribed for {lengthText}", ("lengthText", lengthText));
		}

		public static string WhenAFriendStartsUsing(object? phrase)
		{
			return Loc.Text("referral.whenAFriendStartsUsing", "When a friend starts using HeyClicky, you get {phrase}. ", ("phrase", phrase));
		}

		public static string WhenTheyStartUsing(object? discountText)
		{
			return Loc.Text("referral.whenTheyStartUsing", "when they start using HeyClicky. They get {discountText}.", ("discountText", discountText));
		}

		public static string YouDontOweAnything(object? owedText)
		{
			return Loc.Text("referral.youDontOweAnything", "You don't owe anything. Your next earnings just cover the {owedText} first, then payouts carry on like normal (・ω・)", ("owedText", owedText));
		}

		public static string YouGotPaidA(object? whatHappens)
		{
			return Loc.Text("referral.youGotPaidA", "You got paid a bit more than has cleared so far. {whatHappens}", ("whatHappens", whatHappens));
		}

		public static string YouHaveOfPro(object? discountText)
		{
			return Loc.Text("referral.youHaveOfPro", "You have {discountText} of Pro or Max", ("discountText", discountText));
		}

		public static string YouUsedTheCode(object? code)
		{
			return Loc.Text("referral.youUsedTheCode", "You used the code {code}, and your discount was applied to your first payment. Your friend earns a little from your plan, at no cost to you.", ("code", code));
		}

		public static string YoullKeepEarningOn(long friendsStillEarning, object? commissionMonths)
		{
			return Loc.Text("referral.youllKeepEarningOn", "{friendsStillEarning, plural, one {You'll keep earning on the friend who already subscribed, until their {commissionMonths} months are up.} other {You'll keep earning on the # friends who already subscribed, until each one's {commissionMonths} months are up.}}", ("friendsStillEarning", friendsStillEarning), ("commissionMonths", commissionMonths));
		}

		public static string YourFriendsPaidSo(long commissionHoldDays)
		{
			return Loc.Text("referral.yourFriendsPaidSo", "{commissionHoldDays, plural, one {Your friends paid, so this is yours. Each payment just sits for # day in case it gets refunded, then it moves over to ready to pay out ( \u02d8▽\u02d8)} other {Your friends paid, so this is yours. Each payment just sits for # days in case it gets refunded, then it moves over to ready to pay out ( \u02d8▽\u02d8)}}", ("commissionHoldDays", commissionHoldDays));
		}

		public static string YourNextEarningsCover(object? availableUsdCents, object? minimumPayoutText)
		{
			return Loc.Text("referral.yourNextEarningsCover", "Your next earnings cover the {availableUsdCents} first, then we pay out monthly once you've earned {minimumPayoutText}.", ("availableUsdCents", availableUsdCents), ("minimumPayoutText", minimumPayoutText));
		}

		public static string YourReferralLink(object? shareDisplayText)
		{
			return Loc.Text("referral.yourReferralLink", "Your referral link, {shareDisplayText}", ("shareDisplayText", shareDisplayText));
		}

		public static string YourReferralLinkDisplay(object? display)
		{
			return Loc.Text("referral.yourReferralLinkDisplay", "Your referral link, {display}", ("display", display));
		}

		public static string YourShareOfEach(long commissionHoldDays)
		{
			return Loc.Text("referral.yourShareOfEach", "{commissionHoldDays, plural, one {Your share of each payment is ready to cash out # day after your friend pays. We wait because a payment can still be refunded during that time. Until then, it shows as on its way.} other {Your share of each payment is ready to cash out # days after your friend pays. We wait because a payment can still be refunded during that time. Until then, it shows as on its way.}}", ("commissionHoldDays", commissionHoldDays));
		}

		public static string YoureGettingOffYour(object? percentText, object? name)
		{
			return Loc.Text("referral.youreGettingOffYour", "You're getting **{percentText} off** your first month from **{name}**'s invite", ("percentText", percentText), ("name", name));
		}

		public static string YoureGettingOffYourFirstMonths(object? percentText, object? months, object? name)
		{
			return Loc.Text("referral.youreGettingOffYourFirstMonths", "You're getting **{percentText} off** your first {months} months from **{name}**'s invite", ("percentText", percentText), ("months", months), ("name", name));
		}

		public static string YoureGettingOffYourFirstYear(object? percentText, object? name)
		{
			return Loc.Text("referral.youreGettingOffYourFirstYear", "Your first year is **{percentText} off** the monthly price, thanks to **{name}**'s invite", ("percentText", percentText), ("name", name));
		}

		public static string YoureGettingOffYourFirstYearFriend(object? percentText)
		{
			return Loc.Text("referral.youreGettingOffYourFirstYearFriend", "Your first year is **{percentText} off** the monthly price, thanks to a friend's invite", ("percentText", percentText));
		}

		public static string YoureGettingPercentText(object? percentText)
		{
			return Loc.Text("referral.youreGettingPercentText", "You're getting **{percentText} off** your first month from a friend's invite", ("percentText", percentText));
		}

		public static string YoureGettingPercentTextOffYour(object? percentText, object? months)
		{
			return Loc.Text("referral.youreGettingPercentTextOffYour", "You're getting **{percentText} off** your first {months} months from a friend's invite", ("percentText", percentText), ("months", months));
		}
	}

	public static class Server
	{
		public static string AgentLimitReached => Loc.Text("server.agentLimitReached", "Agent limit reached.");

		public static string PaymentNeedsAttention => Loc.Text("server.paymentNeedsAttention", "Payment needs attention.");

		public static string UpdateYourPaymentMethod => Loc.Text("server.updateYourPaymentMethod", "Update your payment method to keep using HeyClicky Pro.");

		public static string YoureMaxedOut => Loc.Text("server.youreMaxedOut", "You're maxed out.");
	}

	public static class Settings
	{
		public static string AJobsReplyStreams => Loc.Text("settings.aJobsReplyStreams", "A job's reply streams in a bubble next to your cursor when it finishes.");

		public static string ASmallDailyAllowance => Loc.Text("settings.aSmallDailyAllowance", "A small daily allowance for voice, agents and dictation. Upgrade for more.");

		public static string ASmallMonthlyAllowance => Loc.Text("settings.aSmallMonthlyAllowance", "A small monthly allowance for voice, agents and dictation. Upgrade for more.");

		public static string AddAWord => Loc.Text("settings.addAWord", "Add a word");

		public static string AddCustomConnector => Loc.Text("settings.addCustomConnector", "Add custom connector");

		public static string AfterAnAnswerShowAFew => Loc.Text("settings.afterAnAnswerShowAFew", "After an answer, show a few things you might ask or do next under the Clear button. You can also tell HeyClicky to stop or bring them back.");

		public static string AgentFolder => Loc.Text("settings.agentFolder", "Agent folder");

		public static string AgentsWillAskWhen => Loc.Text("settings.agentsWillAskWhen", "Agents will ask when a task needs access to your data.");

		public static string AlwaysApproveFileUploads => Loc.Text("settings.alwaysApproveFileUploads", "Always approve file uploads");

		public static string AndTellHeyclickyTo => Loc.Text("settings.andTellHeyclickyTo", "and tell HeyClicky to add, change, pause or delete a routine.");

		public static string AndTellHeyclickyWhat => Loc.Text("settings.andTellHeyclickyWhat", "and tell HeyClicky what to do, and when.");

		public static string Announcements => Loc.Text("settings.announcements", "Announcements");

		public static string AppsYourAgentsCan => Loc.Text("settings.appsYourAgentsCan", "Apps your agents can reach into.");

		public static string AutoApproveExtraUsage => Loc.Text("settings.autoApproveExtraUsage", "Auto-approve extra usage");

		public static string AutoDetect => Loc.Text("settings.autoDetect", "Auto-detect");

		public static string Autonomy => Loc.Text("settings.autonomy", "Autonomy");

		public static string Behavior => Loc.Text("settings.behavior", "Behavior");

		public static string Camera => Loc.Text("settings.camera", "Camera");

		public static string Captions => Loc.Text("settings.captions", "Captions");

		public static string CaptionsWhileHeyclickyTalks => Loc.Text("settings.captionsWhileHeyclickyTalks", "Captions while HeyClicky talks");

		public static string CheckForUpdates => Loc.Text("settings.checkForUpdates", "Check for updates");

		public static string CheckingForUpdates => Loc.Text("settings.checkingForUpdates", "Checking for updates…");

		public static string CheckingPermissions => Loc.Text("settings.checkingPermissions", "Checking permissions…");

		public static string CheckingYourPlan => Loc.Text("settings.checkingYourPlan", "Checking your plan…");

		public static string ChooseAgentFolder => Loc.Text("settings.chooseAgentFolder", "Choose Agent Folder");

		public static string Color => Loc.Text("settings.color", "Color");

		public static string Community => Loc.Text("settings.community", "Community");

		public static string CouldntCheckForUpdates => Loc.Text("settings.couldntCheckForUpdates", "Couldn't check for updates just now. Try again in a bit.");

		public static string CouldntLoadYourPlan => Loc.Text("settings.couldntLoadYourPlan", "Couldn't load your plan.");

		public static string Cursor => Loc.Text("settings.cursor", "Cursor");

		public static string CustomConnectorsAreAny => Loc.Text("settings.customConnectorsAreAny", "Custom connectors are any MCP server: a hosted URL or a command on this Mac. Tokens stay in your Keychain and are handed only to HeyClicky's agents.");

		public static string DeleteAccount => Loc.Text("settings.deleteAccount", "Delete account");

		public static string DeleteItItsPast => Loc.Text("settings.deleteItItsPast", "Delete it? Its past runs stay in the chat.");

		public static string DeleteThisRoutine => Loc.Text("settings.deleteThisRoutine", "Delete this routine");

		public static string DictateWithoutHoldingA => Loc.Text("settings.dictateWithoutHoldingA", "Dictate without holding a key down. Press to start, press again to stop.");

		public static string DictationLanguage => Loc.Text("settings.dictationLanguage", "Dictation language");

		public static string Dismissing => Loc.Text("settings.dismissing", "Dismissing…");

		public static string EveryMorningAt9 => Loc.Text("settings.everyMorningAt9", "“Every morning at 9, check my inbox for anything from investors and sum it up.”");

		public static string ExpressiveWithANative => Loc.Text("settings.expressiveWithANative", "Expressive, with a native accent in most languages");

		public static string FoldersAnAgentOpens => Loc.Text("settings.foldersAnAgentOpens", "Folders an agent opens or writes to.");

		public static string FreeFromYourInvites => Loc.Text("settings.freeFromYourInvites", "Free from your invites.");

		public static string FreshTaskSuggestionsEvery => Loc.Text("settings.freshTaskSuggestionsEvery", "Fresh task suggestions every 24 hours, announced through the morning notch.");

		public static string General => Loc.Text("settings.general", "General");

		public static string GoodAtEnglish => Loc.Text("settings.goodAtEnglish", "Good at English");

		public static string HandsFreeDictation => Loc.Text("settings.handsFreeDictation", "Hands-free dictation");

		public static string HeyclickyCouldntReachThe => Loc.Text("settings.heyclickyCouldntReachThe", "HeyClicky couldn't reach the server. Your plan and usage will show once it's back.");

		public static string HeyclickyDefault => Loc.Text("settings.heyclickyDefault", "HeyClicky default");

		public static string HeyclickyNoLongerHas => Loc.Text("settings.heyclickyNoLongerHas", "HeyClicky no longer has access.");

		public static string HeyclickyStaysQuietWhile => Loc.Text("settings.heyclickyStaysQuietWhile", "HeyClicky stays quiet while you're on a call or sharing your screen, and in Do Not Disturb your scheduled routines finish quietly. Finished work waits in the chat and the notch shows how many jobs have something new.");

		public static string HeyclickysVoiceAndSounds => Loc.Text("settings.heyclickysVoiceAndSounds", "HeyClicky's voice and sounds play here. System Default follows Windows.");

		public static string HeyclickysVoiceTellsYou => Loc.Text("settings.heyclickysVoiceTellsYou", "HeyClicky's voice tells you what a job got done.");

		public static string HideFloatingCursor => Loc.Text("settings.hideFloatingCursor", "Hide floating cursor");

		public static string HidesTheCursorAnd => Loc.Text("settings.hidesTheCursorAnd", "Hides the cursor and stops it from following you.");

		public static string HoldAndSpeakRelease => Loc.Text("settings.holdAndSpeakRelease", "Hold and speak. Release to insert what you said at your cursor.");

		public static string HoldToTalkTo => Loc.Text("settings.holdToTalkTo", "Hold to talk to HeyClicky. Release to send.");

		public static string HowHeyclickyBehavesOn => Loc.Text("settings.howHeyclickyBehavesOn", "How HeyClicky behaves on your PC.");

		public static string HowHeyclickySpeaksChanges => Loc.Text("settings.howHeyclickySpeaksChanges", "How HeyClicky speaks. Changes apply from the next spoken reply.");

		public static string IncludedWithYourTeam => Loc.Text("settings.includedWithYourTeam", "Included with your team plan.");

		public static string InputDevice => Loc.Text("settings.inputDevice", "Input device");

		public static string LabelLikeWork => Loc.Text("settings.labelLikeWork", "Label, like Work");

		public static string LabelYourAccountsSo => Loc.Text("settings.labelYourAccountsSo", "Label your accounts so HeyClicky knows which one to use.");

		public static string LanguageForTheApp => Loc.Text("settings.languageForTheApp", "Language for the app UI");

		public static string Languages => Loc.Text("settings.languages", "Languages");

		public static string LanguagesAndTheWords => Loc.Text("settings.languagesAndTheWords", "Languages and the words HeyClicky should spell right.");

		public static string LastRunFailed => Loc.Text("settings.lastRunFailed", "Last run failed");

		public static string LetJobsAddFiles => Loc.Text("settings.letJobsAddFiles", "Let jobs add files from your PC to websites without asking each turn. Keys, keychains and browser profiles stay off limits.");

		public static string LetLongTasksKeep => Loc.Text("settings.letLongTasksKeep", "Let long tasks keep running without asking each time. Uses more of your plan's agent messages.");

		public static string LetScreenSharingAnd => Loc.Text("settings.letScreenSharingAnd", "Let screen sharing and recording tools capture HeyClicky.");

		public static string Location => Loc.Text("settings.location", "Location");

		public static string LogOut => Loc.Text("settings.logOut", "Log out");

		public static string MacosPermissionsHeyclickysAgents => Loc.Text("settings.macosPermissionsHeyclickysAgents", "macOS permissions HeyClicky's agents inherit. Tap one to review it in System Settings.");

		public static string MoreVoices => Loc.Text("settings.moreVoices", "More voices");

		public static string NoIntegrationsAvailableYet => Loc.Text("settings.noIntegrationsAvailableYet", "No integrations available yet.");

		public static string NoMoreIntegrationsTo => Loc.Text("settings.noMoreIntegrationsTo", "No more integrations to connect.");

		public static string NotGranted => Loc.Text("settings.notGranted", "NOT GRANTED");

		public static string NothingGrantedYet => Loc.Text("settings.nothingGrantedYet", "Nothing granted yet");

		public static string OutputDevice => Loc.Text("settings.outputDevice", "Output device");

		public static string PauseThisRoutine => Loc.Text("settings.pauseThisRoutine", "Pause this routine");

		public static string PermanentlyEraseYourAccount => Loc.Text("settings.permanentlyEraseYourAccount", "Permanently erase your account and all its data.");

		public static string PickAFolderWhere => Loc.Text("settings.pickAFolderWhere", "Pick a folder where HeyClicky should spawn agent threads.");

		public static string Pictures => Loc.Text("settings.pictures", "Pictures");

		public static string PlayATestSound => Loc.Text("settings.playATestSound", "Play a test sound");

		public static string PlaysAChimeThrough => Loc.Text("settings.playsAChimeThrough", "Plays a chime through the picked output.");

		public static string PressReturnToSave => Loc.Text("settings.pressReturnToSave", "Press Return to save");

		public static string PressToTypeTo => Loc.Text("settings.pressToTypeTo", "Press to type to HeyClicky instead of talking.");

		public static string PressYourKeys => Loc.Text("settings.pressYourKeys", "Press your keys…");

		public static string PushToTalk => Loc.Text("settings.pushToTalk", "Push to talk");

		public static string Reddit => Loc.Text("settings.reddit", "Reddit");

		public static string RemoveThisExpiredAccount => Loc.Text("settings.removeThisExpiredAccount", "Remove this expired account");

		public static string RemoveThisExpiredConnection => Loc.Text("settings.removeThisExpiredConnection", "Remove this expired connection");

		public static string RenameThisLabel => Loc.Text("settings.renameThisLabel", "Rename this label");

		public static string ReplayTheWelcomeTour => Loc.Text("settings.replayTheWelcomeTour", "Replay the welcome tour");

		public static string ReportABug => Loc.Text("settings.reportABug", "Report a bug");

		public static string ResetToDefaultFolder => Loc.Text("settings.resetToDefaultFolder", "Reset to default folder");

		public static string ResetToDefaults => Loc.Text("settings.resetToDefaults", "Reset to defaults");

		public static string Routines => Loc.Text("settings.routines", "Routines");

		public static string RoutinesRunOnThis => Loc.Text("settings.routinesRunOnThis", "Routines run on this PC while it's awake and HeyClicky is open.");

		public static string Running => Loc.Text("settings.running", "Running…");

		public static string RunningNow => Loc.Text("settings.runningNow", "Running now");

		public static string SetsTheCursorAnd => Loc.Text("settings.setsTheCursorAnd", "Sets the cursor and app accent color");

		public static string Shortcuts => Loc.Text("settings.shortcuts", "Shortcuts");

		public static string ShowInDock => Loc.Text("settings.showInDock", "Show in Dock");

		public static string ShowInScreenRecordings => Loc.Text("settings.showInScreenRecordings", "Show in screen recordings");

		public static string ShowInTaskbar => Loc.Text("settings.showInTaskbar", "Show in taskbar");

		public static string ShowMore => Loc.Text("settings.showMore", "Show more");

		public static string ShowUpdatesBesideThe => Loc.Text("settings.showUpdatesBesideThe", "Show updates beside the cursor");

		public static string ShowWhatHeyclickySays => Loc.Text("settings.showWhatHeyclickySays", "Show what HeyClicky says at the bottom of your screen, word by word.");

		public static string SignInExpired => Loc.Text("settings.signInExpired", "Sign-in expired");

		public static string SignInToSync => Loc.Text("settings.signInToSync", "Sign in to sync your plan, connect integrations, and let agents work for you.");

		public static string SpeakNormallyTheBars => Loc.Text("settings.speakNormallyTheBars", "Speak normally — the bars should move as HeyClicky hears you.");

		public static string SpeakWhenAJob => Loc.Text("settings.speakWhenAJob", "Speak when a job starts or finishes");

		public static string SpeechSpeed => Loc.Text("settings.speechSpeed", "Speech speed");

		public static string SuggestAgentTasks => Loc.Text("settings.suggestAgentTasks", "Suggest agent tasks");

		public static string SuggestNextSteps => Loc.Text("settings.suggestNextSteps", "Suggest next steps");

		public static string Support => Loc.Text("settings.support", "Support");

		public static string Test => Loc.Text("settings.test", "Test");

		public static string TestMicrophone => Loc.Text("settings.testMicrophone", "Test microphone");

		public static string TheDefaultIsIn => Loc.Text("settings.theDefaultIsIn", "The default is in your local app data, so OneDrive doesn't sync agents' scratch files.");

		public static string TheHeyclickyCursorThat => Loc.Text("settings.theHeyclickyCursorThat", "The HeyClicky cursor that lives on your screen.");

		public static string TheKeysThatSummon => Loc.Text("settings.theKeysThatSummon", "The keys that summon HeyClicky.");

		public static string TheLanguageHeyclickyShowsAnd => Loc.Text("settings.theLanguageHeyclickyShowsAnd", "The language HeyClicky shows and the language you speak in.");

		public static string ThingsHeyclickyDoesOn => Loc.Text("settings.thingsHeyclickyDoesOn", "Things HeyClicky does on repeat, on this PC.");

		public static string ThisPageCouldntLoad => Loc.Text("settings.thisPageCouldntLoad", "This page couldn't load.");

		public static string TurnOffToKeep => Loc.Text("settings.turnOffToKeep", "Turn off to keep HeyClicky notch only.");

		public static string TurnThisRoutineBack => Loc.Text("settings.turnThisRoutineBack", "Turn this routine back on");

		public static string TypeALabel => Loc.Text("settings.typeALabel", "Type a label");

		public static string TypeDeleteInAll => Loc.Text("settings.typeDeleteInAll", "Type DELETE in all caps to confirm. Your account is erased the moment you hit the button, and there's no way back.\n\nYour agents' files on this PC go to the Recycle Bin. A few leftover records clear out within 30 days.");

		public static string UnavailableOutput => Loc.Text("settings.unavailableOutput", "Unavailable output");

		public static string UpTo50Words => Loc.Text("settings.upTo50Words", "Up to 50 words. HeyClicky leans toward these spellings — names, jargon, product words.");

		public static string UpdateReadyToInstall => Loc.Text("settings.updateReadyToInstall", "Update ready to install");

		public static string UpdateYourPaymentMethod => Loc.Text("settings.updateYourPaymentMethod", "Update your payment method to keep using HeyClicky. Processing is paused until billing is fixed.");

		public static string Updates => Loc.Text("settings.updates", "Updates");

		public static string UseFolder => Loc.Text("settings.useFolder", "Use Folder");

		public static string ViewYourTeam => Loc.Text("settings.viewYourTeam", "View your team");

		public static string Visibility => Loc.Text("settings.visibility", "Visibility");

		public static string Voice => Loc.Text("settings.voice", "Voice");

		public static string VoiceAndAgentsShare => Loc.Text("settings.voiceAndAgentsShare", "Voice and agents share one monthly allowance. Dictation is unlimited.");

		public static string VoiceLanguageYouSpeakIn => Loc.Text("settings.voiceLanguageYouSpeakIn", "Voice language you speak in");

		public static string Voices => Loc.Text("settings.voices", "Voices");

		public static string WelcomeTour => Loc.Text("settings.welcomeTour", "Welcome tour");

		public static string WhatAgentsCanReach => Loc.Text("settings.whatAgentsCanReach", "What agents can reach");

		public static string WhatsNew => Loc.Text("settings.whatsNew", "What's new");

		public static string WhatsappCommunity => Loc.Text("settings.whatsappCommunity", "WhatsApp community");

		public static string WhereAgentsSpawnAnd => Loc.Text("settings.whereAgentsSpawnAnd", "Where agents spawn and put the things they make.");

		public static string WhereAgentsWorkAnd => Loc.Text("settings.whereAgentsWorkAnd", "Where agents work and how much rope they get.");

		public static string WhichMicrophoneHeyclickyListens => Loc.Text("settings.whichMicrophoneHeyclickyListens", "Which microphone HeyClicky listens through.");

		public static string WindowsPrivacySettingsHeyclickys => Loc.Text("settings.windowsPrivacySettingsHeyclickys", "Windows privacy settings HeyClicky's agents inherit. Tap one to review it in Windows Settings.");

		public static string Work => Loc.Text("settings.work", "WORK");

		public static string Workspace => Loc.Text("settings.workspace", "Workspace");

		public static string YourInviteLinkAnd => Loc.Text("settings.yourInviteLinkAnd", "Your invite link, and the friends who joined.");

		public static string YourPlanPaymentMethod => Loc.Text("settings.yourPlanPaymentMethod", "Your plan, payment method, and invoices.");

		public static string YourPlanShowsHere => Loc.Text("settings.yourPlanShowsHere", "Your plan shows here when HeyClicky is connected to its servers.");

		public static string YourPlanUsageAnd => Loc.Text("settings.yourPlanUsageAnd", "Your plan, usage, and account.");

		public static string YourSignInExpired => Loc.Text("settings.yourSignInExpired", "Your sign-in expired. Sign in again, then delete your account.");

		public static string YoureNotSignedIn => Loc.Text("settings.youreNotSignedIn", "You're not signed in");

		public static string YoureOnTheFree => Loc.Text("settings.youreOnTheFree", "You're on the Free plan.");

		public static string YouveUsedAllOf => Loc.Text("settings.youveUsedAllOf", "You've used all of this month's usage.");

		public static string YouveUsedThisMonths => Loc.Text("settings.youveUsedThisMonths", "You've used this month's free allowance. Upgrade for more, or wait for it to reset.");

		public static string YouveUsedTodaysFree => Loc.Text("settings.youveUsedTodaysFree", "You've used today's free credits. They come back at midnight, or upgrade for more.");

		public static string AccountsIsTheMost(long maximumActiveAccountsPerApp)
		{
			return Loc.Text("settings.accountsIsTheMost", "{maximumActiveAccountsPerApp, plural, one {# account is the most one app can have. Disconnect one to add another.} other {# accounts is the most one app can have. Disconnect one to add another.}}", ("maximumActiveAccountsPerApp", maximumActiveAccountsPerApp));
		}

		public static string AddAnotherAccount(object? integrationDisplayName)
		{
			return Loc.Text("settings.addAnotherAccount", "Add another {integrationDisplayName} account", ("integrationDisplayName", integrationDisplayName));
		}

		public static string AlreadyUsedByPick(object? settingsTitle)
		{
			return Loc.Text("settings.alreadyUsedByPick", "Already used by {settingsTitle}. Pick a different combo.", ("settingsTitle", settingsTitle));
		}

		public static string CapitalizedCursor(object? capitalized)
		{
			return Loc.Text("settings.capitalizedCursor", "{capitalized} cursor", ("capitalized", capitalized));
		}

		public static string ChatWithHeyclickyAs(long cap)
		{
			return Loc.Text("settings.chatWithHeyclickyAs", "{cap, plural, one {Chat with HeyClicky as much as you want and send # agent message a month.} other {Chat with HeyClicky as much as you want and send # agent messages a month.}}", ("cap", cap));
		}

		public static string CheckingForYourNew(object? displayName)
		{
			return Loc.Text("settings.checkingForYourNew", "Checking for your new {displayName} account…", ("displayName", displayName));
		}

		public static string ConnectAnotherAccountLike(object? integrationDisplayName)
		{
			return Loc.Text("settings.connectAnotherAccountLike", "Connect another {integrationDisplayName} account, like a work and a personal one", ("integrationDisplayName", integrationDisplayName));
		}

		public static string CursorSetsTheCursor(object? name)
		{
			return Loc.Text("settings.cursorSetsTheCursor", "{name} cursor. Sets the cursor and app accent color", ("name", name));
		}

		public static string Delete(object? title)
		{
			return Loc.Text("settings.delete", "Delete {title}", ("title", title));
		}

		public static string DismissReconnectFor(object? displayName)
		{
			return Loc.Text("settings.dismissReconnectFor", "Dismiss reconnect for {displayName}", ("displayName", displayName));
		}

		public static string FreeFromYourInvitesUntil(object? wide)
		{
			return Loc.Text("settings.freeFromYourInvitesUntil", "Free from your invites until {wide}.", ("wide", wide));
		}

		public static string IncludedWithYourTeamPlan(object? teamName)
		{
			return Loc.Text("settings.includedWithYourTeamPlan", "Included with your {teamName} team plan.", ("teamName", teamName));
		}

		public static string IsAlreadyUsedBy(object? keyNames, object? otherTitle, object? displayText, object? otherTitle2)
		{
			return Loc.Text("settings.isAlreadyUsedBy", "{keyNames} is already used by {otherTitle} ({displayText}). Press a different combo, or change {otherTitle2} first.", ("keyNames", keyNames), ("otherTitle", otherTitle), ("displayText", displayText), ("otherTitle2", otherTitle2));
		}

		public static string LabelAs(object? title)
		{
			return Loc.Text("settings.labelAs", "Label as {title}", ("title", title));
		}

		public static string LabelFor(object? primaryTitle)
		{
			return Loc.Text("settings.labelFor", "Label for {primaryTitle}", ("primaryTitle", primaryTitle));
		}

		public static string LabelRename(object? label)
		{
			return Loc.Text("settings.labelRename", "Label {label}, rename", ("label", label));
		}

		public static string Language(object? translated)
		{
			return Loc.Text("settings.language", "{translated} · Language", ("translated", translated));
		}

		public static string Next(object? nextRunAt)
		{
			return Loc.Text("settings.next", "Next {nextRunAt}", ("nextRunAt", nextRunAt));
		}

		public static string NoLanguagesMatch(object? languageListSearchText)
		{
			return Loc.Text("settings.noLanguagesMatch", "No languages match \"{languageListSearchText}\".", ("languageListSearchText", languageListSearchText));
		}

		public static string NothingWasDeletedPlease(object? email)
		{
			return Loc.Text("settings.nothingWasDeletedPlease", "Nothing was deleted. Please try again, or email {email}.", ("email", email));
		}

		public static string OnlyCameThroughHold(object? name)
		{
			return Loc.Text("settings.onlyCameThroughHold", "Only {name} came through. Hold two of Ctrl, Alt, Shift and Win together, then let go. If you did, another app may be using that combo.", ("name", name));
		}

		public static string OopsSomethingsWrongEmail(object? email)
		{
			return Loc.Text("settings.oopsSomethingsWrongEmail", "Oops, something's wrong. Email us at {email} please.", ("email", email));
		}

		public static string OpeningSignInIn(object? displayName)
		{
			return Loc.Text("settings.openingSignInIn", "Opening {displayName} sign-in in your browser…", ("displayName", displayName));
		}

		public static string PausedAfterFailedRuns(long consecutiveFailedRunCount)
		{
			return Loc.Text("settings.pausedAfterFailedRuns", "{consecutiveFailedRunCount, plural, one {Paused after # failed run} other {Paused after # failed runs}}", ("consecutiveFailedRunCount", consecutiveFailedRunCount));
		}

		public static string PickUpToLanguages(long maximumSelectedCount)
		{
			return Loc.Text("settings.pickUpToLanguages", "{maximumSelectedCount, plural, one {Pick the language you speak. You can choose up to # language.} other {Pick the languages you speak. You can choose up to #, or leave it on Auto-detect.}}", ("maximumSelectedCount", maximumSelectedCount));
		}

		public static string Ran(object? runCount)
		{
			return Loc.Text("settings.ran", "Ran {runCount}×", ("runCount", runCount));
		}

		public static string Remove(object? primaryTitle)
		{
			return Loc.Text("settings.remove", "Remove {primaryTitle}", ("primaryTitle", primaryTitle));
		}

		public static string ResetForFreeLeft(long freeResetsAvailable)
		{
			return Loc.Text("settings.resetForFreeLeft", "{freeResetsAvailable, plural, one {Reset for free (# left)} other {Reset for free (# left)}}", ("freeResetsAvailable", freeResetsAvailable));
		}

		public static string Retrying(object? nextRunAt)
		{
			return Loc.Text("settings.retrying", "Retrying {nextRunAt}", ("nextRunAt", nextRunAt));
		}

		public static string SearchLanguages(long count)
		{
			return Loc.Text("settings.searchLanguages", "{count, plural, one {Search # language} other {Search # languages}}", ("count", count));
		}

		public static string SignInToThis(object? displayName)
		{
			return Loc.Text("settings.signInToThis", "Sign in to this {displayName} account again", ("displayName", displayName));
		}

		public static string TalkToHeyclickyTimes(long cap, long cap2)
		{
			return Loc.Text("settings.talkToHeyclickyTimes", "{cap, plural, one {Talk to HeyClicky # time a month and send {cap2, plural, one {# agent message} other {# agent messages}}.} other {Talk to HeyClicky # times a month and send {cap2, plural, one {# agent message} other {# agent messages}}.}}", ("cap", cap), ("cap2", cap2));
		}

		public static string TheConnectionDroppedBefore(object? email)
		{
			return Loc.Text("settings.theConnectionDroppedBefore", "The connection dropped before we could confirm the deletion finished. Please try again. If this keeps happening, email {email}.", ("email", email));
		}

		public static string TheresAProblemWith(object? planDisplayName)
		{
			return Loc.Text("settings.theresAProblemWith", "There's a problem with your {planDisplayName} payment.", ("planDisplayName", planDisplayName));
		}

		public static string UpToLanguagesTake(long maximumSelectedCount)
		{
			return Loc.Text("settings.upToLanguagesTake", "{maximumSelectedCount, plural, one {Up to # language. Take one off to add another.} other {Up to # languages. Take one off to add another.}}", ("maximumSelectedCount", maximumSelectedCount));
		}

		public static string VersionIsAvailableTo(object? availableVersion)
		{
			return Loc.Text("settings.versionIsAvailableTo", "Version {availableVersion} is available to download.", ("availableVersion", availableVersion));
		}

		public static string VersionIsReadyInstalling(object? availableVersion)
		{
			return Loc.Text("settings.versionIsReadyInstalling", "Version {availableVersion} is ready. Installing relaunches HeyClicky.", ("availableVersion", availableVersion));
		}

		public static string YourPlanIsChanging(object? startsOn)
		{
			return Loc.Text("settings.yourPlanIsChanging", "Your plan is changing on {startsOn}. Voice and agents will share one monthly allowance, shown as a percentage, and dictation stays unlimited. You can switch now if you'd rather not wait.", ("startsOn", startsOn));
		}

		public static string YoureOnVersion(object? replacingOccurrences)
		{
			return Loc.Text("settings.youreOnVersion", "You're on version {replacingOccurrences}.", ("replacingOccurrences", replacingOccurrences));
		}

		public static string YoureUpToDate(object? versionLine)
		{
			return Loc.Text("settings.youreUpToDate", "You're up to date. {versionLine}", ("versionLine", versionLine));
		}
	}

	public static class Suggestions
	{
		public static string AnyOfTheseAndItsOff => Loc.Text("suggestions.anyOfTheseAndItsOff", "any of these and it's off your plate");

		public static string BackTomorrowWithMore => Loc.Text("suggestions.backTomorrowWithMore", "Back tomorrow with more.");

		public static string CardTimeOneHour => Loc.Text("suggestions.cardTimeOneHour", "1 hr");

		public static string CloseTodaysIdeasStayQueued => Loc.Text("suggestions.closeTodaysIdeasStayQueued", "Close. Today's ideas stay queued.");

		public static string CoffeeFirstThenPickOne => Loc.Text("suggestions.coffeeFirstThenPickOne", "coffee first, then pick one");

		public static string DoIt => Loc.Text("suggestions.doIt", "Do it");

		public static string DoneForYou => Loc.Text("suggestions.doneForYou", "Done for you");

		public static string FreshThisMorningJustFor => Loc.Text("suggestions.freshThisMorningJustFor", "fresh this morning, just for you");

		public static string GoOnPickAFavourite => Loc.Text("suggestions.goOnPickAFavourite", "go on, pick a favourite");

		public static string GreatChoice => Loc.Text("suggestions.greatChoice", "great choice");

		public static string HoverOneForThePlan => Loc.Text("suggestions.hoverOneForThePlan", "Hover one for the plan. Do it, adjust it, or toss it.");

		public static string IMadeTheseWhileYou => Loc.Text("suggestions.iMadeTheseWhileYou", "i made these while you slept");

		public static string InYourChatEachRun => Loc.Text("suggestions.inYourChatEachRun", "In your chat, each run");

		public static string InYourChatWhenItsDone => Loc.Text("suggestions.inYourChatWhenItsDone", "In your chat when it's done");

		public static string Nah => Loc.Text("suggestions.nah", "Nah");

		public static string NahStamp => Loc.Text("suggestions.nahStamp", "NAH");

		public static string NiceILikeThatOne => Loc.Text("suggestions.niceILikeThatOne", "nice, i like that one");

		public static string OnItStamp => Loc.Text("suggestions.onItStamp", "ON IT");

		public static string OohGoodPick => Loc.Text("suggestions.oohGoodPick", "ooh, good pick");

		public static string PickOneIllDoTheRest => Loc.Text("suggestions.pickOneIllDoTheRest", "pick one, i'll do the rest");

		public static string PickWhatITakeOn => Loc.Text("suggestions.pickWhatITakeOn", "Pick what I take on today.");

		public static string PoursTodaysSuggestionCards => Loc.Text("suggestions.poursTodaysSuggestionCards", "Pours today's suggestion cards onto the table.");

		public static string PutTodaysIdeasAway => Loc.Text("suggestions.putTodaysIdeasAway", "Put today's ideas away");

		public static string SketchBack => Loc.Text("suggestions.sketchBack", "back");

		public static string SketchNew => Loc.Text("suggestions.sketchNew", "NEW");

		public static string SketchUp => Loc.Text("suggestions.sketchUp", "up");

		public static string StartsNowStopItAnyTime => Loc.Text("suggestions.startsNowStopItAnyTime", "Starts now. Stop it any time.");

		public static string ThatOnesMyFavouriteToo => Loc.Text("suggestions.thatOnesMyFavouriteToo", "that one's my favourite too");

		public static string ThatsEverything => Loc.Text("suggestions.thatsEverything", "That's everything");

		public static string ThePlan => Loc.Text("suggestions.thePlan", "THE PLAN");

		public static string Then => Loc.Text("suggestions.then", "THEN");

		public static string TheseOnesGotMeExcited => Loc.Text("suggestions.theseOnesGotMeExcited", "these ones got me excited");

		public static string TodaysIdeas => Loc.Text("suggestions.todaysIdeas", "Today's ideas");

		public static string WatchTheNotchImStarting => Loc.Text("suggestions.watchTheNotchImStarting", "Watch the notch, I'm starting now.");

		public static string WhatWouldYouLikeDifferent => Loc.Text("suggestions.whatWouldYouLikeDifferent", "What would you like different?");

		public static string YoullGet => Loc.Text("suggestions.youllGet", "YOU'LL GET");

		public static string YourDay => Loc.Text("suggestions.yourDay", "Your day");

		public static string YourMorningALittleLighter => Loc.Text("suggestions.yourMorningALittleLighter", "your morning, a little lighter");

		public static string AgainEveryDaysOnItsOwn(long days)
		{
			return Loc.Text("suggestions.againEveryDaysOnItsOwn", "{days, plural, one {Again every day, on its own} other {Again every # days, on its own}}", ("days", days));
		}

		public static string AgainEveryHoursOnItsOwn(long hours)
		{
			return Loc.Text("suggestions.againEveryHoursOnItsOwn", "{hours, plural, one {Again every hour, on its own} other {Again every # hours, on its own}}", ("hours", hours));
		}

		public static string AgainEveryMinutesOnItsOwn(long minutes)
		{
			return Loc.Text("suggestions.againEveryMinutesOnItsOwn", "{minutes, plural, one {Again every minute, on its own} other {Again every # minutes, on its own}}", ("minutes", minutes));
		}

		public static string AllSetImOn(long count)
		{
			return Loc.Text("suggestions.allSetImOn", "{count, plural, =1 {All set. I'm on it.} =2 {All set. I'm on both.} other {All set. I'm on all #.}}", ("count", count));
		}

		public static string CardTimeEveryDays(long days)
		{
			return Loc.Text("suggestions.cardTimeEveryDays", "{days, plural, one {every day} other {every # days}}", ("days", days));
		}

		public static string CardTimeEveryHours(long hours)
		{
			return Loc.Text("suggestions.cardTimeEveryHours", "{hours, plural, one {every hour} other {every # hours}}", ("hours", hours));
		}

		public static string CardTimeEveryMinutes(long minutes)
		{
			return Loc.Text("suggestions.cardTimeEveryMinutes", "{minutes, plural, one {every minute} other {every # min}}", ("minutes", minutes));
		}

		public static string CardTimeMinutes(long minutes)
		{
			return Loc.Text("suggestions.cardTimeMinutes", "{minutes, plural, one {# min} other {# min}}", ("minutes", minutes));
		}

		public static string NWaiting(long count)
		{
			return Loc.Text("suggestions.nWaiting", "{count, plural, one {# waiting} other {# waiting}}", ("count", count));
		}

		public static string OrHoldKeysAndTellMe(object? keys)
		{
			return Loc.Text("suggestions.orHoldKeysAndTellMe", "or hold {keys} and tell me", ("keys", keys));
		}

		public static string PeopleRanAnAgentLike(long count)
		{
			return Loc.Text("suggestions.peopleRanAnAgentLike", "{count, plural, one {# person ran an agent like this in the last week} other {# people ran an agent like this in the last week}}", ("count", count));
		}

		public static string RanAnAgentLikeThis(long count)
		{
			return Loc.Text("suggestions.ranAnAgentLikeThis", "{count, plural, one {# ran an agent like this} other {# ran an agent like this}}", ("count", count));
		}

		public static string ThePlanStepsYoullGet(object? steps, object? result, object? resultWhere)
		{
			return Loc.Text("suggestions.thePlanStepsYoullGet", "The plan: {steps}. You'll get {result}, {resultWhere}", ("steps", steps), ("result", result), ("resultWhere", resultWhere));
		}

		public static string TodaysIdeasNWaiting(long count)
		{
			return Loc.Text("suggestions.todaysIdeasNWaiting", "{count, plural, one {Today's ideas, # waiting} other {Today's ideas, # waiting}}", ("count", count));
		}

		public static string YoullGetText(object? text)
		{
			return Loc.Text("suggestions.youllGetText", "You'll get {text}", ("text", text));
		}
	}

	public static class Voice
	{
		public static string AlmostThere => Loc.Text("voice.almostThere", "Almost there.");

		public static string AlwaysOnCouldntConnect => Loc.Text("voice.alwaysOnCouldntConnect", "always-on couldn't connect. check your internet connection, then triple-tap control to try again.");

		public static string AlwaysOnEndedIt => Loc.Text("voice.alwaysOnEndedIt", "always-on ended. it needs headphones and your audio just switched to speakers. reconnect headphones and triple-tap control to start it again.");

		public static string AlwaysOnNeedsHeadphones => Loc.Text("voice.alwaysOnNeedsHeadphones", "always-on needs headphones. plug them in and triple-tap control again. heads up: it's experimental, so expect some bugs.");

		public static string AlwaysOnVoiceDisconnected => Loc.Text("voice.alwaysOnVoiceDisconnected", "always-on voice disconnected — triple-tap control to restart it.");

		public static string AnsweringRequest => Loc.Text("voice.answeringRequest", "Answering request…");

		public static string Breathy => Loc.Text("voice.breathy", "Breathy");

		public static string Breezy => Loc.Text("voice.breezy", "Breezy");

		public static string Bright => Loc.Text("voice.bright", "Bright");

		public static string Casual => Loc.Text("voice.casual", "Casual");

		public static string CheckingAgent => Loc.Text("voice.checkingAgent", "Checking agent…");

		public static string CheckingAgents => Loc.Text("voice.checkingAgents", "Checking agents…");

		public static string CheckingItsFiles => Loc.Text("voice.checkingItsFiles", "Checking its files…");

		public static string CheckingMemory => Loc.Text("voice.checkingMemory", "Checking memory…");

		public static string CheckingStatus => Loc.Text("voice.checkingStatus", "Checking status…");

		public static string ConnectionDroppedMidResponse => Loc.Text("voice.connectionDroppedMidResponse", "connection dropped mid-response — try again.");

		public static string ConnectionDroppedMidResponsePushTo => Loc.Text("voice.connectionDroppedMidResponsePushTo", "connection dropped mid-response — push to talk to try again.");

		public static string CopyingToClipboard => Loc.Text("voice.copyingToClipboard", "Copying to clipboard…");

		public static string CouldNotStartMicrophone => Loc.Text("voice.couldNotStartMicrophone", "Could not start microphone test");

		public static string CouldntOpenTheMicrophone => Loc.Text("voice.couldntOpenTheMicrophone", "Couldn't open the microphone");

		public static string DictationIsNotAvailable => Loc.Text("voice.dictationIsNotAvailable", "dictation is not available on this mac.");

		public static string DrawingOnYourScreen => Loc.Text("voice.drawingOnYourScreen", "Drawing on your screen…");

		public static string EasyGoing => Loc.Text("voice.easyGoing", "Easy-going");

		public static string Even => Loc.Text("voice.even", "Even");

		public static string Excitable => Loc.Text("voice.excitable", "Excitable");

		public static string Firm => Loc.Text("voice.firm", "Firm");

		public static string Forward => Loc.Text("voice.forward", "Forward");

		public static string Gentle => Loc.Text("voice.gentle", "Gentle");

		public static string Gravelly => Loc.Text("voice.gravelly", "Gravelly");

		public static string HeadsUpICouldnt => Loc.Text("voice.headsUpICouldnt", " Heads up, I couldn't drop that straight in, so it's on your clipboard — press Command-V to paste it.");

		public static string HeadsUpIDidnt => Loc.Text("voice.headsUpIDidnt", " Heads up, I didn't fill that in — the field didn't look safe to auto-fill, so nothing was inserted.");

		public static string HeadsUpTheClipboard => Loc.Text("voice.headsUpTheClipboard", " Heads up, the clipboard copy didn't go through, so ask me again if you need that text.");

		public static string HeyclickyCantHearYou => Loc.Text("voice.heyclickyCantHearYou", "HeyClicky can't hear you. Try different microphone.");

		public static string HeyclickyCantHearYour => Loc.Text("voice.heyclickyCantHearYour", "HeyClicky can't hear your microphone");

		public static string HiThisIsAlways => Loc.Text("voice.hiThisIsAlways", "hi! this is always-on mode. it's experimental, so expect some bugs. talk to heyclicky naturally without pressing a hotkey, and feel free to interrupt while it's speaking. press escape to leave it.");

		public static string ICouldntDropThat => Loc.Text("voice.iCouldntDropThat", "I couldn't drop that straight into the field, so it's on your clipboard. Press Command V to paste it.");

		public static string ICouldntDropThatStraightInto => Loc.Text("voice.iCouldntDropThatStraightInto", "I couldn't drop that straight into the field, so it's on your clipboard. Press Control V to paste it.");

		public static string ICouldntHearThat => Loc.Text("voice.iCouldntHearThat", "I couldn't hear that, my speech connection dropped. Try again in a moment, or type it instead.");

		public static string ICouldntOpenThat => Loc.Text("voice.iCouldntOpenThat", "I couldn't open that page, so ask me again and I'll try another link.");

		public static string ICouldntSeeYour => Loc.Text("voice.iCouldntSeeYour", "I couldn't see your screen just now, so I couldn't answer. Try again in a moment.");

		public static string ICouldntStartA => Loc.Text("voice.iCouldntStartA", "I couldn't start a job for that, so nothing was started yet. Ask me again in a moment.");

		public static string ICouldntStartAJobFor => Loc.Text("voice.iCouldntStartAJobFor", "I couldn't start a job for that, so nothing was started. Ask me again and I'll start one.");

		public static string IDidntCatchThat => Loc.Text("voice.iDidntCatchThat", "I didn't catch that. Hold the keys while you talk, then let go.");

		public static string IDidntDoThat => Loc.Text("voice.iDidntDoThat", "I didn't do that part, since I'd just read your apps. Ask me again and I'll do it.");

		public static string IDidntFillThat => Loc.Text("voice.iDidntFillThat", "I didn't fill that in, that field didn't look safe to type into.");

		public static string IDidntFillThatInIts => Loc.Text("voice.iDidntFillThatInIts", "I didn't fill that in, it's a password field, so type that one yourself.");

		public static string IPastedItBut => Loc.Text("voice.iPastedItBut", "I pasted it, but I couldn't see it show up in the field, so check it's there.");

		public static string Informative => Loc.Text("voice.informative", "Informative");

		public static string InvalidSpeechRequest => Loc.Text("voice.invalidSpeechRequest", "Invalid speech request.");

		public static string InvalidSpeechResponse => Loc.Text("voice.invalidSpeechResponse", "Invalid speech response.");

		public static string InvalidSpeechSessionUrl => Loc.Text("voice.invalidSpeechSessionUrl", "Invalid speech session URL.");

		public static string ItHasAnotherTask => Loc.Text("voice.itHasAnotherTask", " It has another task to do next.");

		public static string ItsOpenOnYour => Loc.Text("voice.itsOpenOnYour", " It's open on your screen.");

		public static string Knowledgeable => Loc.Text("voice.knowledgeable", "Knowledgeable");

		public static string LetMeCheckOnline => Loc.Text("voice.letMeCheckOnline", "Let me check online.");

		public static string LetMeLookThat => Loc.Text("voice.letMeLookThat", "Let me look that up.");

		public static string LetMeSearchFor => Loc.Text("voice.letMeSearchFor", "Let me search for that.");

		public static string ListeningClickToStop => Loc.Text("voice.listeningClickToStop", "Listening… click to stop");

		public static string ListingFiles => Loc.Text("voice.listingFiles", "Listing files…");

		public static string LookingAtYourScreen => Loc.Text("voice.lookingAtYourScreen", "Looking at your screen…");

		public static string LookingThroughEarlierWork => Loc.Text("voice.lookingThroughEarlierWork", "Looking through earlier work…");

		public static string Mature => Loc.Text("voice.mature", "Mature");

		public static string MicrophoneAccessIsOff => Loc.Text("voice.microphoneAccessIsOff", "Microphone access is off");

		public static string MicrophoneCaptureFailed => Loc.Text("voice.microphoneCaptureFailed", "Microphone capture failed");

		public static string MicrophoneDisconnected => Loc.Text("voice.microphoneDisconnected", "Microphone disconnected");

		public static string MicrophonePermissionIsOff => Loc.Text("voice.microphonePermissionIsOff", "Microphone permission is off");

		public static string MmLetMeSee => Loc.Text("voice.mmLetMeSee", "Mm, let me see.");

		public static string MyAiProvidersSafety => Loc.Text("voice.myAiProvidersSafety", "My AI provider's safety filter blocked this because it looks like hands-on security work. I can still explain the concepts.");

		public static string MyVoiceConnectionDidnt => Loc.Text("voice.myVoiceConnectionDidnt", "My voice connection didn't open, so I wrote the answer instead.");

		public static string NextSuggestion => Loc.Text("voice.nextSuggestion", "Next suggestion…");

		public static string NoMicrophoneFound => Loc.Text("voice.noMicrophoneFound", "No microphone found");

		public static string Okay => Loc.Text("voice.okay", "Okay.");

		public static string OneSec => Loc.Text("voice.oneSec", "One sec.");

		public static string OpenMicrophoneSettingsTo => Loc.Text("voice.openMicrophoneSettingsTo", "Open microphone settings to pick a working mic");

		public static string OpeningArtifact => Loc.Text("voice.openingArtifact", "Opening artifact…");

		public static string OpeningHome => Loc.Text("voice.openingHome", "Opening Home…");

		public static string OpeningLink => Loc.Text("voice.openingLink", "Opening link…");

		public static string PlayingOnSpotify => Loc.Text("voice.playingOnSpotify", "Playing on Spotify…");

		public static string PleaseSignInTo => Loc.Text("voice.pleaseSignInTo", "Please sign in to talk to HeyClicky.");

		public static string ReadingFile => Loc.Text("voice.readingFile", "Reading file…");

		public static string ReadingYourApps => Loc.Text("voice.readingYourApps", "Reading your apps…");

		public static string ReadingYourDocument => Loc.Text("voice.readingYourDocument", "Reading your document…");

		public static string RunningCommand => Loc.Text("voice.runningCommand", "Running command…");

		public static string SavingTheDrawing => Loc.Text("voice.savingTheDrawing", "Saving the drawing…");

		public static string SavingToMemory => Loc.Text("voice.savingToMemory", "Saving to memory…");

		public static string SearchingTheWeb => Loc.Text("voice.searchingTheWeb", "Searching the web…");

		public static string SendingToAgent => Loc.Text("voice.sendingToAgent", "Sending to agent…");

		public static string SignInToTalk => Loc.Text("voice.signInToTalk", "Sign in to talk to HeyClicky.");

		public static string SkippingTheInterview => Loc.Text("voice.skippingTheInterview", "Skipping the interview…");

		public static string Smooth => Loc.Text("voice.smooth", "Smooth");

		public static string Soft => Loc.Text("voice.soft", "Soft");

		public static string SorryICouldntDraw => Loc.Text("voice.sorryICouldntDraw", "Sorry, I couldn't draw that one. Try asking me again.");

		public static string SorryICouldntGet => Loc.Text("voice.sorryICouldntGet", "Sorry, I couldn't get an answer just now. Try asking me again.");

		public static string SorryMyDrawingDidnt => Loc.Text("voice.sorryMyDrawingDidnt", "Sorry, my drawing didn't come through. Try asking me again.");

		public static string SpeechAudioCouldNot => Loc.Text("voice.speechAudioCouldNot", "Speech audio could not be resampled.");

		public static string SpeechAudioExceededThe => Loc.Text("voice.speechAudioExceededThe", "Speech audio exceeded the supported format or duration.");

		public static string SpeechAudioUploadStalled => Loc.Text("voice.speechAudioUploadStalled", "Speech audio upload stalled.");

		public static string SpeechFinalTranscriptTimed => Loc.Text("voice.speechFinalTranscriptTimed", "Speech final transcript timed out.");

		public static string SpeechSessionWasNot => Loc.Text("voice.speechSessionWasNot", "Speech session was not ready.");

		public static string StartingAgent => Loc.Text("voice.startingAgent", "Starting agent…");

		public static string StoppingAgent => Loc.Text("voice.stoppingAgent", "Stopping agent…");

		public static string SureOneSec => Loc.Text("voice.sureOneSec", "Sure, one sec.");

		public static string SwitchedToYourMacs => Loc.Text("voice.switchedToYourMacs", "Switched to your PC's microphone");

		public static string TapToTestSelected => Loc.Text("voice.tapToTestSelected", "Tap to test selected input");

		public static string ThatReplyWasntHeard => Loc.Text("voice.thatReplyWasntHeard", "That reply wasn't heard");

		public static string TheAnswerIsOn => Loc.Text("voice.theAnswerIsOn", "The answer is on your clipboard. Press ⌘V to paste");

		public static string TheClipboardCopyDidnt => Loc.Text("voice.theClipboardCopyDidnt", "The clipboard copy didn't go through, so ask me again if you need that text.");

		public static string TheScreenChangedBefore => Loc.Text("voice.theScreenChangedBefore", "The screen changed before I could draw that. Ask me again if you still want it.");

		public static string TheScreenChangedBeforeICould => Loc.Text("voice.theScreenChangedBeforeICould", "The screen changed before I could type that in, so ask me again and I'll put it there.");

		public static string TheSpeechConnectionWas => Loc.Text("voice.theSpeechConnectionWas", "The speech connection was interrupted.");

		public static string ThinkingDeeper => Loc.Text("voice.thinkingDeeper", "Thinking deeper");

		public static string TurnYourSoundBack => Loc.Text("voice.turnYourSoundBack", "Turn your sound back on");

		public static string TypingItIn => Loc.Text("voice.typingItIn", "Typing it in…");

		public static string UnsupportedSpeechMessage => Loc.Text("voice.unsupportedSpeechMessage", "Unsupported speech message.");

		public static string Upbeat => Loc.Text("voice.upbeat", "Upbeat");

		public static string UpdatingYourRoutines => Loc.Text("voice.updatingYourRoutines", "Updating your routines…");

		public static string WaitingForMicrophonePermission => Loc.Text("voice.waitingForMicrophonePermission", "Waiting for microphone permission");

		public static string Warm => Loc.Text("voice.warm", "Warm");

		public static string Working => Loc.Text("voice.working", "Working…");

		public static string WritingFile => Loc.Text("voice.writingFile", "Writing file…");

		public static string YouScrolledWhileIWas => Loc.Text("voice.youScrolledWhileIWas", "You scrolled while I was working, so I hid my marks. Scroll back to where you were and they will come back.");

		public static string YourMacIsMuted => Loc.Text("voice.yourMacIsMuted", "Your PC is muted");

		public static string YourMicrophone => Loc.Text("voice.yourMicrophone", "Your microphone");

		public static string YourRegion => Loc.Text("voice.yourRegion", "your region");

		public static string YoureAskingMeA => Loc.Text("voice.youreAskingMeA", "You're asking me a lot right now. Give me a minute, then try again.");

		public static string Youthful => Loc.Text("voice.youthful", "Youthful");

		public static string YouveReachedYourMessage => Loc.Text("voice.youveReachedYourMessage", "You've reached your message limit.");

		public static string CouldNotCreateThe(object? status)
		{
			return Loc.Text("voice.couldNotCreateThe", "Could not create the speech session (HTTP {status}).", ("status", status));
		}

		public static string GeminiClosedTheSpeech(object? rawValue, object? reason)
		{
			return Loc.Text("voice.geminiClosedTheSpeech", "Gemini closed the speech connection ({rawValue}): {reason}", ("rawValue", rawValue), ("reason", reason));
		}

		public static string GeminiRefusedTheSpeech(object? refusal)
		{
			return Loc.Text("voice.geminiRefusedTheSpeech", "Gemini refused the speech session: {refusal}", ("refusal", refusal));
		}

		public static string HeyclickysVoiceRunsOn(object? providerName, object? providerName2, object? placeDescription)
		{
			return Loc.Text("voice.heyclickysVoiceRunsOn", "HeyClicky's voice runs on {providerName}, and {providerName2} isn't available in {placeDescription}. That's why I can't answer here.", ("providerName", providerName), ("providerName2", providerName2), ("placeDescription", placeDescription));
		}

		public static string ICantReachFrom(object? providerName)
		{
			return Loc.Text("voice.iCantReachFrom", "I can't reach {providerName} from this network. A firewall, proxy or DNS filter seems to be blocking it, so I can't answer until that changes.", ("providerName", providerName));
		}

		public static string IsPausedBecauseIts(object? clickyName)
		{
			return Loc.Text("voice.isPausedBecauseIts", "{clickyName} is paused because it's a big task that needs more agent messages from your plan to finish. A yes from you keeps it going until it's done.", ("clickyName", clickyName));
		}

		public static string IsntSendingAudio(object? deviceName)
		{
			return Loc.Text("voice.isntSendingAudio", "{deviceName} isn't sending audio", ("deviceName", deviceName));
		}

		public static string JobNameNeedsMy(object? jobName, object? browserName)
		{
			return Loc.Text("voice.jobNameNeedsMy", "{jobName} needs my {browserName} extension. It got an upgrade and now updates itself, so want me to show you how to swap it in?", ("jobName", jobName), ("browserName", browserName));
		}

		public static string NeedsHeyclickysExtensionWant(object? jobName, object? browserName)
		{
			return Loc.Text("voice.needsHeyclickysExtensionWant", "{jobName} needs HeyClicky's {browserName} extension. Want to add it? It takes a couple of clicks.", ("jobName", jobName), ("browserName", browserName));
		}

		public static string NeedsMyExtensionIt(object? jobName, object? browserName)
		{
			return Loc.Text("voice.needsMyExtensionIt", "{jobName} needs my {browserName} extension. It got an upgrade and now updates itself, so want me to swap it in?", ("jobName", jobName), ("browserName", browserName));
		}

		public static string StoppedSendingAudio(object? deadDeviceName)
		{
			return Loc.Text("voice.stoppedSendingAudio", "{deadDeviceName} stopped sending audio", ("deadDeviceName", deadDeviceName));
		}
	}

	public static readonly IReadOnlyDictionary<string, string> ServerTextIds = new Dictionary<string, string>
	{
		["Get HeyClicky Max"] = "billing.getHeyclickyMax",
		["Get HeyClicky Pro"] = "billing.getHeyclickyPro",
		["Upgrade to Max"] = "billing.upgradeToMax",
		["Fix payment"] = "common.fixPayment",
		["Manage subscription"] = "common.manageSubscription",
		["Agent limit reached."] = "server.agentLimitReached",
		["Payment needs attention."] = "server.paymentNeedsAttention",
		["Update your payment method to keep using HeyClicky Pro."] = "server.updateYourPaymentMethod",
		["You're maxed out."] = "server.youreMaxedOut",
		["View your team"] = "settings.viewYourTeam"
	};
}
