# C1 F5 18 - MarketSearchRequest (by client)

## Is sent when

The player opens the market or changes the search in its window.

## Causes the following actions on the server side

The server answers with a page of the found listings, see MarketListingsExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |      | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x18  | Packet header - sub packet type identifier |
| 4 | 1 | MarketCategory |  | Category |
| 5 | 1 | MarketOrder |  | Order |
| 6 | 1 | Byte |  | RequiredOptions; The options which the items must have, as flags: 1 = luck, 2 = skill, 4 = excellent, 8 = ancient, 16 = sockets. |
| 7 | 1 | Byte |  | MinimumLevel; The lowest item level. |
| 8 | 2 | ShortLittleEndian |  | Page; The number of the page, beginning with 0. |
| 10 | 1 | Byte |  | Token; Any number. The answer repeats it, so that the client can ignore the answer of an outdated search. |
| 11 |  | String |  | SearchText; A part of the name of the item or of the seller. Empty, if it does not matter. |

### MarketCategory Enum

The kind of the searched items.

| Value | Name | Description |
|-------|------|-------------|
| 0 | All | All items. |
| 1 | Weapons | Weapons. |
| 2 | Armor | Armor parts and shields. |
| 3 | Wings | Wings and capes. |
| 4 | Jewels | Jewels. |
| 5 | Others | All other items. |

### MarketOrder Enum

The order of the found listings.

| Value | Name | Description |
|-------|------|-------------|
| 0 | Newest | The most recent ones first. |
| 1 | PriceAscending | The cheapest ones first. |
| 2 | PriceDescending | The most expensive ones first. |