# C2 F5 15 - MarketListingsExtended (by server)

## Is sent when

The open source client requested listings of the market.

## Causes the following actions on the client side

The client shows them in the window which requested them.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC2  | [Packet type](PacketTypes.md) |
| 1 | 2 |    Short   |      | Packet header - length of the packet |
| 3 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 4 | 1 |    Byte   | 0x15  | Packet header - sub packet type identifier |
| 5 | 1 | MarketListingsKind |  | Kind |
| 6 | 1 | Byte |  | Token; The token of the MarketSearchRequest; otherwise 0. |
| 7 | 1 | Byte |  | Count |
| 8 | 2 | ShortLittleEndian |  | Page; The number of the page, beginning with 0. |
| 10 | 2 | ShortLittleEndian |  | PageCount |
| 12 | 4 | IntegerLittleEndian |  | TotalCount; The number of found listings on all pages. |
| 16 | 10 | String |  | SellerName; The name of the requested seller; otherwise empty. |
| 26 | MarketListingEntry.Length * Count | Array of MarketListingEntry |  | Listings |

### MarketListingEntry Structure

An item on the market. Its size depends on the item data.

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 16 | Binary |  | ListingId |
| 16 | 4 | IntegerLittleEndian |  | Price; The price in WCoin (C). |
| 20 | 4 | IntegerLittleEndian |  | SecondsLeft; The time until the listing expires; 0, if it is expired. |
| 24 | 10 | String |  | SellerName |
| 34 | 1 | Boolean |  | IsOwn; If true, it belongs to the own account. |
| 35 | 1 | Byte |  | ItemLength; The size of the item data. |
| 36 |  | Binary |  | ItemData |

### MarketListingsKind Enum

The request which is answered.

| Value | Name | Description |
|-------|------|-------------|
| 0 | Search | The listings of a search. |
| 1 | Seller | The listings of one seller. |
| 2 | Own | The listings of the own account, including the expired ones. |