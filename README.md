# Multiplayer Extended

Multiplayer Extended is a Slay the Spire 2 co-op mod that adds nine multiplayer-only colorless cards, nine shared-pool relics, and three Neow options.

## Cards

- **Hold the Line**: Cost 3(2). All allies gain 6 Plating. All enemies gain 1 Strength. Exhaust.
- **Incite**: Cost 2(1). Add Replay 3 to a random eligible card in another player's hand. Exhaust.
- **Inspire**: Cost 0. Another player draws 3 cards. Exhaust (removed when upgraded).
- **Lich's Favor**: Cost 1. Lose 9(7) HP. Another player gains 2 Intangible.
- **Savior**: Cost 9(7). Another player gains 7 Regen. Costs 2 less for every 17 HP you are missing. Exhaust.
- **Misdirection**: Cost 1. Move up to 2(3) cards from your draw pile into another player's hand.
- **Silk Threads**: Cost 1. Gain 7(9) Block. Increase this card's Block by 3 for this combat and give it to a random ally.
- **Splinters**: Cost 2. Exhaust another player's hand. Deal 7(9) damage to all enemies for each card Exhausted this way.
- **Witchcraft**: Cost 2(1). Apply a random Enchantment to each eligible card in another player's hand. Exhaust.

## Shared-pool relics

- **Copper Ladle** fills every player's empty potion slots with random potions on pickup.
- **Feeder** gives 3 Regen to the living ally with the lowest current HP at the start of combat.
- **Fine Parchment** lets you choose a card in your deck on pickup. Each other player adds a copy to their deck.
- **Gift Box** gives each ally a random relic on pickup.
- **PineCone** gives a random ally 2 Energy at the start of your turn and gives you 1 Tender at the start of combat.
- **Rusty Egg** enchants a chosen Attack in your deck with Reckless on pickup.
- **Shotgun Shell** plays every 24th Attack the team plays one extra time.
- **Slinky** enchants a chosen Attack or Skill in your deck with Bouncy on pickup.
- **Wild Berries** reduces every player's Max HP by 7 on pickup, to a minimum of 1, then heals everyone to full.

## Neow options

- **Gold Brick** gives every player 150 Gold on pickup. The next shop you visit offers five fewer randomly chosen items.
- **Neow's Bargain** costs you 23 Max HP on pickup, to a minimum of 1, and gives each player three random Wax Relics. Every three completed combats, the leftmost unmelted Wax Relic melts for each player without a Toy Box.
- **Neow's Vengeance** adds **Neow's Wrath** to your deck. This 3-Energy Attack deals 24 damage plus 1 for each time anyone lost HP that combat. Upgrading it adds Retain.

## Enchantments

- **Bouncy** puts the card into a random ally's draw pile after you play it.
- **Reckless** triples the card's damage and deals 3 damage to a random living ally when you play it.

## GitHub releases

Update the version in [MultiplayerExtedned.json](MultiplayerExtedned.json) and
commit the source for the release. From the repository root, build the manual
install ZIP using the local game and MegaDot paths in `Directory.Build.props`.

```powershell
.\scripts\New-GitHubRelease.ps1
```

Find the ZIP in `publish/github/<tag>/`. It contains the mod folder with its
DLL, PCK, and JSON manifest. Upload the ZIP from the GitHub Releases page, or
use GitHub CLI to create a draft and attach it in one command.

```powershell
# Example version. Match the tag to the manifest version.
git tag -a v0.0.2 -m "Multiplayer Extended v0.0.2"
git push origin v0.0.2
gh auth login
.\scripts\New-GitHubRelease.ps1 -GitHubRepository devqazi/STS2-MultiplayerExtended
```

The draft command checks that the GitHub tag points to the clean checkout being
built. Notes are generated from the commits since the most recently published
GitHub release, or from the full history for the first release. Run
`git fetch --tags` if the previous release tag is missing locally. Review the
draft on GitHub and publish it when ready. Tell players to
extract the `MultiplayerExtedned` folder into their game's `mods` directory.
