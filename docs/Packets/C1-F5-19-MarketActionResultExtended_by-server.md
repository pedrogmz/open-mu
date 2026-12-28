# C1 F5 19 - MarketActionResultExtended (by server)

## Is sent when

The player listed, bought or took back an item.

## Causes the following actions on the client side

The client shows the result and refreshes the windows of the market.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   22   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x19  | Packet header - sub packet type identifier |
| 4 | 1 | MarketActionKind |  | Action |
| 5 | 1 | MarketActionResultCode |  | Result |
| 6 | 16 | Binary |  | ListingId; The identifier of the listing. It is empty when an item was listed. |

### MarketActionKind Enum

The action of the player.

| Value | Name | Description |
|-------|------|-------------|
| 0 | ListItem | An item was offered. |
| 1 | Buy | An item was bought. |
| 2 | TakeBack | An own item was taken back. |

### MarketActionResultCode Enum

The result of the action.

| Value | Name | Description |
|-------|------|-------------|
| 0 | Success | The action was carried out. |
| 1 | NotAvailable | The market is closed, or the player does not talk to its NPC. |
| 2 | ItemNotFound | There is no such item in the inventory. |
| 3 | ItemNotSellable | The item can not be sold to other players. |
| 4 | PriceNotAllowed | The price is too low or too high. |
| 5 | TooManyListings | The account has too many items on the market. |
| 6 | ListingNotFound | The listing does not exist anymore, e.g. because the item was sold. |
| 7 | OwnListing | It is an item of the own account. |
| 8 | NotEnoughCoins | The account does not have enough coins. |
| 9 | InventoryFull | The item does not fit into the inventory. |
| 10 | Failed | The action could not be saved, so nothing was changed. |