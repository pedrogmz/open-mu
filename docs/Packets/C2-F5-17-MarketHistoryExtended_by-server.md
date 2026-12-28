# C2 F5 17 - MarketHistoryExtended (by server)

## Is sent when

The open source client requested the history of the own transactions on the market.

## Causes the following actions on the client side

The client shows them, the most recent one first.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC2  | [Packet type](PacketTypes.md) |
| 1 | 2 |    Short   |      | Packet header - length of the packet |
| 3 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 4 | 1 |    Byte   | 0x17  | Packet header - sub packet type identifier |
| 5 | 1 | Byte |  | Count |
| 6 | MarketHistoryEntry.Length * Count | Array of MarketHistoryEntry |  | Entries |

### MarketHistoryEntry Structure

A transaction of the account.

Length: 84 Bytes

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 | MarketHistoryExtended.MarketHistoryKind |  | Kind |
| 1 | 10 | String |  | OtherName; The name of the buyer or the seller, if the item was sold or bought. |
| 12 | 4 | IntegerLittleEndian |  | Timestamp; The time in seconds since 1970-01-01 (UTC). |
| 16 | 4 | IntegerLittleEndian |  | Price; The price in WCoin (C). |
| 20 | 4 | IntegerLittleEndian |  | Commission; The part of the price which the seller did not get. |
| 24 | 60 | String |  | ItemName |

### MarketHistoryKind Enum

What happened with the item.

| Value | Name | Description |
|-------|------|-------------|
| 0 | Sold | The account sold it. |
| 1 | Bought | The account bought it. |
| 2 | TakenBack | The account took it back. |
| 3 | Expired | The account took it back after the listing expired. |