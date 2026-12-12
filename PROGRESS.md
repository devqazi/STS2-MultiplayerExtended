# Progress


## Mod packaging

The in-game Mods screen uses the Workshop artwork bundled in the PCK as `MultiplayerExtedned/mod_image.png`.
## Cards

- **Hold the Line** gives all allies Plating and all enemies Strength.
- **Incite** adds Replay to a random eligible card in another player's hand.
- **Inspire** lets another player draw three cards.
- **Lich's Favor** costs the caster HP and gives another player Intangible.
- **Misdirection** moves selected cards from your draw pile into another player's hand.
- **Savior** gives another player Regen and costs less as you lose HP.
- **Silk Threads** grants Block, increases its own Block for the combat, and passes to a random ally.
- **Splinters** Exhausts another player's hand and damages all enemies for each card Exhausted.
- **Witchcraft** applies a random Enchantment to each eligible card in another player's hand.

## Relics

Refreshed the icons for Fine Parchment, Gold Brick, Neow's Bargain, and Neow's Vengeance. Redrew Gold Brick at higher resolution and reduced the icon padding. Reframed Neow's Vengeance to reduce padding at relic-bar size. Removed the unused Ember Box artwork.

- **Fine Parchment** copies a chosen card from your deck into each other player's deck on pickup. Updated its relic artwork and in-game description in v0.0.3.
- **PineCone** gives a random ally Energy at the start of your turn and gives you Tender at the start of combat. Its icon uses broad, cel-shaded scales.
- **Gift Box** gives each ally a random relic on pickup and uses a red gift box icon with a black outline.
- **Feeder** gives Regen to the living ally with the lowest current HP at the start of combat. Its updated icon has a 10-pixel outer outline.
- **Copper Ladle** fills every player's empty potion slots with random potions on pickup. Its updated icon has a 10-pixel outer outline.
- **Wild Berries** reduces every player's Max HP by 7 to a minimum of 1, then heals everyone to full on pickup. It uses a simplified purple berry icon.
- **Slinky** enchants a chosen Attack or Skill without Exhaust in your deck with Bouncy on pickup. Its redrawn steel-blue icon uses tightly stacked coils with smooth edges.
- **Shotgun Shell** replays every 24th Attack played by the team and uses a geometric red shell icon with a black outline.
- **Rusty Egg** enchants a chosen Attack in your deck with Reckless on pickup. It uses the updated rusted-metal icon.
- **Pliers** is a multiplayer Shop relic that gives its owner 2 Strength each time an ally takes 12 or more unblocked damage from a single hit.
- **Matchsticks** is a multiplayer Shop relic that grants 1 Strength per 3 cards exhausted by allies this combat while its owner has less than 25 HP. Ally exhausts count throughout combat, and healing to 25 HP removes the bonus.
- **Ash Mortar** is a multiplayer Shop relic that makes a random card in its owner's hand free for the turn each time an ally exhausts 3 cards in one turn. Allies track progress separately, each triggering counter resets at 3, and the display shows the highest count.

## Neow

- **Three Leaf Clover** is a positive option in multiplayer runs. Every third question-mark room the team enters is a Treasure Chest, even across acts. Extra copies have no additional effect.

- **Neow's Vengeance** is a positive option in multiplayer runs. It adds Neow's Wrath to your deck and tracks HP loss across both sides of each combat. Neow's Wrath costs 3 Energy, deals 24 damage plus 1 per HP loss instance this combat, previews its current damage, and gains Retain when upgraded.
- **Gold Brick** gives every player 150 gold on pickup. The next shop the holder visits offers five fewer randomly chosen items.
- **Neow's Bargain** is a positive option in multiplayer runs. Upon pickup, gain 25 Gold. Other players gain 2 random relics.

## Enchantments

- **Bouncy** sends the played card to a random ally's draw pile if it would not Exhaust.
- **Reckless** triples the card's damage and deals 3 damage to a random living ally when played.
