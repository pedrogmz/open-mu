# Equipment jewels and rarities

Seven jewels change a piece of equipment which lies in the inventory: drag the jewel on it. Weapons, armor, shields,
wings, rings, pendants and pets can be changed, but no ammunition and no time-limited items.

| Item | Jewel | Effect |
|---|---|---|
| 14/170 | Luck | Adds luck, if the item can have it and doesn't yet. |
| 14/171 | Excellent | Adds a random excellent option (or wing option) which the item doesn't have yet. |
| 14/172 | Socket | Adds an empty socket, up to 5. |
| 14/173 | Level | Raises the level by 1, from +9 up to +15. When it fails, the item loses a level, but never falls below +9. |
| 14/174 | Mystery | Adds a random rarity, up to 2. It can't be used on an item which has 2. |
| 14/175 | Rebirth | Rolls the value of the worst rarity again. |
| 14/176 | Cleansing | Removes the worst rarity. |

Each jewel has its own item consume plugin, whose configuration has the success rate (100 %; Level: 75 %, +25 % with
luck) and, for Excellent and Socket, the maximum number. When the use fails, the jewel is used up. No jewel is dropped
by default: they need an own drop item group, a merchant or the cash shop.

## Rarities

`ItemRarityCatalog` holds the 141 rarities: their number, the range of their value and the equipment they can appear on.
On an item, a rarity is an `ItemOptionLink` to an option of the type `ItemOptionTypes.Rarity`; its `Level` is the roll
from 1 to 100, from which the value is calculated. The grade depends on the roll as well: Common, Rare (from 40), Epic
(65), Legendary (85) and Mythic (97). Rarities without a value are Unique, and can't be rolled again.

`ItemRarityPowerUps` adds the ones which are a plain attribute; the others are handled by the `ItemRarityFeaturePlugIn`
when a hit is calculated, a target is hit or killed. Its configuration has the cooldowns against monsters and players.
Rarities of worn items without durability have no effect.

## Protocol

The extended item format has the bit `0x20` in the level byte when an item has rarities. After everything else then
follow the number of rarities, and for each one its number and its roll (one byte each). An item takes up to 20 bytes.
A client which doesn't know the bit can't read such an item, so that server and client need to be updated together.
