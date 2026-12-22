# Changelog

All meaningful user-facing and developer-facing changes to the trainer are
documented in this file.

Newest entries first. Dates use `YYYY-MM-DD`. Versions use the semantic version
from `Helpers.Version`. Releases up to 5.6.1 target *Software Inc.* Beta 1;
later releases target Beta 1 and Beta 2.

## [Unreleased]

## [5.8.0] - 2026-12-22

- No Forgetful Skill Loss, Auto Instant Patent, Auto Instant Research, Auto Max
  Followers and Hire Employees are now regular features. They no longer need
  Enable Experimental Features, and turning that option off no longer switches
  these toggles off.

## [5.7.1] - 2026-12-11

- Completed the 5.7.0 changelog entry, which was missing most changes since
  5.6.1.

## [5.7.0] - 2026-12-11

- Added support for *Software Inc.* Beta 2 alongside Beta 1. The Workshop item
  works on both; releases ship `Trainer_v<version>_Beta1.zip` and
  `Trainer_v<version>_Beta2.zip`.
- Added buttons above the Products window for the selected product: Set Price,
  Set Stock, Set Active Users, Fix Product Bugs and Max Awareness.
- Added buttons above the Companies window for the selected AI company: Adjust
  AI Funds, Force Bankrupt, Take Over, Make Subsidiary and Set Reputation.
- Added the Set Business Reputation, Instant Patent, Clean Office Now and Make
  All Employees Happy Now actions, and a Make Happy button above the
  Employees window.
- Added the experimental Auto Instant Patent, Auto Instant Research and Auto
  Max Followers toggles, and the Amazing Compatibility, Hire Employees, Fire
  Quietly, Skip 1 Hour, Skip 1 Day and Skip To Hour actions.
- Fixed More Hosting Deals paying the noon reward again after a reload.
- Fixed Auto Patent End leaving finished work whose tech can no longer be
  patented; the game now ends it at no cost.
- Fixed Unlock and Claim Rewards comparing only the number of rewards instead
  of the exact rewards.
- Fixed F1 and F2 not following the Trainer Settings window's actual state.
- The trainer no longer changes multiplayer games. Its buttons, the Trainer
  window and F1 show "Not available in multiplayer", and toggles act as off.
- Confirmed actions now re-check their targets before applying and report the
  result in Messages. AI Bankrupt All and Bankrupt now name the companies
  going bankrupt.
- Optimize Team Assignments now previews every change in its confirmation.
- Set Skills and Set Base Skills now apply to every employee selected in the
  Employees window; the All selected toggle is removed.
- Experimental controls now have their own sections in Trainer Settings, which
  rebuilds when Enable Experimental Features changes.
- On Beta 2, Instant Marketing is not available and No Missed Support Tickets
  is not shown.
- The game version check now compares major.minor only, so a game patch is no
  longer reported as a different version.
- More trainer messages are now localized.

## [5.6.1] - 2026-10-29

- Fixed Trainer success messages being added to the Issues panel, where they
  could not be dismissed; they now show in Messages.
- Fixed trainer settings carrying over into a game whose save has no trainer
  data; such a game now starts from its own or default settings.
- Fixed trainer features running while a game was still loading or in
  pre-simulation.
- Fixed the Trait, Demand, LeadSpec and Skill editors opening without a valid
  employee selected; they now ask you to select one or more employees.

## [5.6.0] - 2026-10-21

- Added a Max Followers (Old) button.
- Fixed Trainer popups not appearing in the HUD.
- Fixed the Trainer Settings window being larger than its content; it now
  matches the content size and can no longer be resized.
- Fixed hosting deals created by older trainer versions showing an empty
  company.
- Moved the employee editing buttons (Trait, Demand, Inspiration, LeadSpec,
  Founder, Skills) above the Employees window; they edit the employee selected
  there.
- Efficiency and Lead Efficiency are now shown side by side in the Settings tab.
- Optimize Team Assignments now reports how many assignments changed, were
  skipped or failed, and no longer reports success when nothing changed.
- The Settings window title now shows the running game version, and the log
  notes when it differs from the version the trainer targets.
- Added the experimental No Forgetful Skill Loss toggle. It appears in Trainer
  Settings only while Enable Experimental Features is on, and turning that
  option off switches it off. Postponed timers stay in saves.

## [5.5.0] - 2026-10-20

- Fixed No Sickness, Auto Accept Hosting Deals, Extend Deadline, Sell Product
  Stock, Subsidiary Company, Fix Bugs, Set Base Skills, Disable Burglars and
  Disable Fire Inspection not doing what they say.
- Fixed trainer settings, hotkeys and caches carrying over between loaded
  games, and features not retrying when the game was not ready.
- Fixed trainer windows being cut off on short screens and at high UI scales.
- Fixed wrong German, Spanish and Croatian translations; more texts now use
  localization with English as the fallback.
- Fixed duplicate or leftover Trainer buttons after a failed UI install.
- Trainer Settings window now has Actions, Toggles and Settings tabs.
- Moved the Skill Change editor into the employee detail window (new Skills
  button).
- Moved Enable Experimental Features to the mod Options. It is off by default
  and no experimental features are available yet.
- Added a Debug Logging option to the mod Options.
- AI Bankrupt All, Clear all loans, Unlock and Claim Rewards, Force Bankrupt,
  Max Reputation and Founder now ask for a Yes/No confirmation.
- Trainer popups now start with "Trainer: ", and refused actions show error
  dialogs.
- Restored the Disable Burglars toggle.
- Removed the Test Button, the Reduce Expansion Cost toggle (it never had an
  effect) and the Disable Skill Decay setting. Older saves still load.
- Nightly builds are identified by UTC time and run number and are always
  prereleases.
- Release and nightly workflows now run the format and test checks, and pull
  requests to `main` fail when their version tag already exists.
- Simplified the README, architecture and feature documentation.

## [5.4.0] - 2026-10-19

- Removed the Creativity editor from the employee detail window and the More
  Creativity setting. Saves that contain the setting still load.
- Added a Founder toggle to the employee detail window. It turns the flag on
  or off, which also frees employees that an older Creativity edit marked as
  founders.

## [5.3.5] - 2026-10-15

- Fixed the DLL version failing to load in the game.
- Fixed Creativity edits losing friendships and lead work, and refused them
  while the game still references the employee.
- Fixed demands skipping their effects and refunding their cost.
- Fixed Force Bankrupt and Bankrupt All affecting the player's own companies.
- Fixed Auto Accept Hosting Deals accepting invalid or already answered deals.
- Fixed Sell Product Stock paying out double.
- Fixed Max Followers adding a billion followers.
- Fixed Instant Research and Instant Marketing not finishing everything.
- Fixed No Maintenance, No Sickness, and toggle restore after leaving the game.
- Fixed trainer buttons in the employee detail window and the Lead Spec window
  being cut off.
- Fixed the Trainer Settings window opening and closing while its key is held.
- Fixed furniture buttons not refreshing after Unlock and Claim Rewards.
- Fixed lead role and finished patent detection in non-English languages.
- Added missing English localization keys.

## [5.3.4] - 2026-10-14

- Fixed the Workshop (source) version failing to load in the game with a
  FieldAccessException.

## [5.3.3] - 2026-10-14

- Fixed the Workshop (source) version failing to load in the game with a
  CS1014 compile error.

## [5.3.2] - 2026-10-14

- Internal cleanup with no intended behavior change: repeated toggle wiring in
  the settings window and trainer window setup are centralized, feature class
  members are consistently internal, and unreachable code and retired
  commented-out controls are removed.
- Added unit tests for the feature guard and made the source-scanning
  architecture tests ignore comments and cover all feature files.
- `dotnet format` baseline cleaned and enforced in CI; CI actions updated to
  Node 24 releases.

## [5.3.1] - 2026-10-14

- Internal refactor with no intended behavior change: `TrainerBehaviour` is
  split into orchestration plus domain feature classes, settings keys go
  through a typed registry, and overlapping UI helper APIs are consolidated.
- Added automated tests for game-independent trainer logic.

## [5.3.0] - 2026-10-13

- Fixed one failing feature stopping other trainer features.
- Fixed disabled toggles leaving changed values: Free Print, No Education
  Cost, Full Environment, Full Sun Light, Increase Walk Speed, Increase
  Courier Capacity, Reduce Internet Cost, Reduce Expansion Cost.
- Fixed Full Environment and Full Sun Light undoing each other when disabled.
- Fixed wrong Reduce Internet Cost value after loading another game.

## [5.2.11] - 2026-10-07

- Fixed Creativity editing making employees unfireable, unpaid, and ineligible
  as Subsidiary CEO.

## [5.2.10] - 2026-09-30

- Fixed employee window buttons sometimes missing.

## [5.2.9] - 2026-09-25

- Instant Research button: immediately completes all currently active,
  unfinished research.
- Add AI Funds button: adds money to a named AI (competitor) company.
- Set Product Price, Set Product Stock, and Add Active Users can now target
  any exact-name product across every company, not only the player's own.
- Force Lights, Show Room Ceilings, and Unlimited Subsidiaries toggles.
- No Missed Support Tickets, No Insurance Cost, and No Loan Interest toggles.
- Instant Porting button and Auto Porting toggle for porting work.
- Instant Marketing button (completes active press release campaigns) and
  Free Marketing toggle (refunds daily budget-based marketing spend).
- Auto Contract Progression toggle: automatically promotes contract work
  once its design/development is finished.
- No Offshore Heat and No Founder Dividends toggles, and a Transfer
  Offshore Funds button.
- Optimize Team Assignments button: reassigns single-team design, marketing,
  and porting work to whichever existing team best matches the role it needs.

## [5.2.8] - 2026-09-21

- Fixed several toggle and automation timing bugs: Auto Design End no longer
  repeatedly re-promotes design documents still missing a lead designer,
  Auto Accept Hosting Deals no longer stalls other trainer updates when
  idle, and toggles including Full Satisfaction, No Sickness, and Clean
  Rooms now re-apply on the cadence that matches how often the game
  actually changes their state, instead of drifting or snapping back.
- Fixed generated UI control names showing `_T` instead of the actual
  control type.
- Removed Max Market Share due to a game compatibility issue.
- Fixed the Trainer Settings window crashing on open when its close button
  was missing or duplicated.
- Fixed returning to the main menu crashing when the trainer and Skill
  Change buttons had mismatched initialization state.
- Fixed Lock Age advancing employee ages more than once per in-game month
  after reloading a save.
- Fixed the LeadSpec window showing stale data from the previously edited
  employee.
- Fixed Product stock, Days per month, Product price, and Active users
  accepting invalid or out-of-range values.
- Fixed employee detail window trainer controls (Trait, Demand, Creativity,
  Inspiration, LeadSpec) not reappearing after a save reload.

## [5.2.7] - 2026-09-10

- Removed version-conditional compilation from lead-specialization setters.
- Fixed Digital Distribution Monopol and Auto Accept Hosting Deals missing from
  Release builds.

## [5.2.6] - 2026-05-25

- Max Market Share button: instantly sets all company products to 100% market share.
- Auto Max Market Share toggle: keeps all company products at 100% market share continuously.

## [5.2.5] - 2026-01-16

- Updated libraries.

## [5.2.4] - 2025-10-08

- Updated libraries.
- Removed Reduce Box Price, due to incompatibility.

## [5.2.3] - 2025-08-24

- Updated libraries.

## [5.2.2] - 2024-12-23

- Fixed Creativity modification in DetailWindowTrainer (muddxyii).

## [5.2.1] - 2024-11-27

- Updated libraries.
- Fixed broken features.

## [5.2.0] - 2024-11-08

- Updated libraries.
- Fixed broken features (muddxyii).

## [5.1.9] - 2024-10-13

- Updated libraries.
- Fixed Disable Stress toggle (savisitor15).

## [5.1.8] - 2024-05-25

- Confirmation for the Max Reputation feature.
- Experimental toggle.
- Updated libraries.
- UI logic refactor.

## [5.1.7] - 2023-10-23

- Experimental features column.
- New loans.
- Disable Employee smell (NoNeeds upgraded).
- Possible fix for NoSickness.
- Possible fix for FreeEmployees where an employee tried to negotiate salary even when it was zero.
- Removed deprecated features (non-fixable).

## [5.1.6] - 2023-10-22

- Auto Accept Hosting Deals feature.
- Display game version in the Trainer Settings window.
- Remove the distribution platform if the simulated company is bankrupt.
- Fixed Trainer Settings save on version increase.
- Fixed duplicated Hosting Deals when More Hosting Deals is activated.
- Fixed missing Hosting category when using the Max Reputation feature.

## [5.1.5] - 2023-10-21

- Fixed not saving new toggles.

## [5.1.4] - 2023-10-16

- 8000% efficiency option.
- Backward compatibility for Beta 1.6.
- Trainer window: toggles rearranged.
- Updated Discord invite link.
- Fixed Disable Fire Inspection feature.

## [5.1.3] - 2023-10-15

- Disable Fire Inspection feature.
- Disable Force Pause feature.
- Disable Force Freeze feature.
- Auto Research Start feature.
- Digital Distribution Monopol feature.
- Dynamic loading of software types for More Hosting Deals.

## [5.1.2] - 2023-10-14

- Unlock and Claim all Rewards feature.
- Updated libraries.

## [5.1.1] - 2023-09-11

- Added/updated localizations.
- Fixed Max Skill of employees feature.

## [5.1.0] - 2023-09-10

- Updated libraries.

## [5.0.9] - 2023-05-20

- Updated libraries.
- Fixed compiler issues.

## [5.0.8] - 2023-05-18

- Updated libraries.

## [5.0.7] - 2023-04-15

- Updated libraries.

## [5.0.6] - 2022-12-14

- Employee Demand change, Employee Lead Spec change, Employee Trait change, Console (credits: jiandy666).
- Inspiration Use (credits: progesor).
- Updated libraries.

## [5.0.5] - 2022-10-15

- Updated libraries.

## [5.0.4] - 2022-09-17

- Updated libraries.
- Typo fix.

## [5.0.3] - 2022-07-28

- Updated libraries.
- Removed Auto Distribution Deals option, due to incompatibility.

## [5.0.2] - 2022-06-11

- Updated libraries.
- Various fixes.

## [5.0.1] - 2022-04-02

- "Default" option for the efficiency dropdown(s).
- New localizations: Croatian (Trawis), German (chaikobar), Korean (dragontalk), Spanish (jesustb).
- Fixed Lock Age option.

## [5.0] - 2022-03-14

- Initial version.
