---
title: Market
sidebar_label: Market
sidebar_position: 8
description: Players sell their items to each other for coins of the cash shop, even while they are offline.
---

On the market, players sell the items they obtained by playing for WCoinC, the
coin of the [cash shop](./cash-shop.md). An offered item leaves the inventory of
its seller and waits in the database, so the seller doesn't have to be online.
The original game doesn't have it, so it's off by default.

The market needs a client which has its windows, such as the open source client.
Other clients ignore its messages.

## Activation

Activate the plugin **Market** in the admin panel (*Plugins*). It can be
deactivated at any time, e.g. for maintenance: nobody can offer, buy or take
back items then, but the items and the coins stay stored.

### Settings

| Setting | Default | Meaning |
|---|---|---|
| Commission percentage | 0 | The percentage of the price which the seller doesn't get, rounded down |
| Maximum listings per account | 20 | The most items an account offers at the same time, including the expired ones |
| Listing duration | 14 days | The time after which a listing expires |
| Minimum price, maximum price | 1 to 1,000,000 | The prices a seller can ask for |
| Maximum stalls | 40 | The most stalls which are shown in Loren Market; 0 shows none |

A changed commission applies to all following purchases, also of items which are
already offered, and the number of stalls changes within a few seconds. The other
settings apply to new listings.

## Rules

* All actions require that the player talks to the NPC *Market Union Member
  Julia* (number 547), except buying at a [stall](#stalls).
* An item can be offered if it can be sold in a personal store. It must be in the
  inventory, not worn and not in the personal store. Items with a time limit are
  refused.
* The coins of a sale are credited to the seller at the next login, or within
  a few seconds if the seller is online.
* An expired item can't be bought anymore. It waits for its seller without a time
  limit, who takes it back like any other unsold item.
* The time while the market is closed, or the server is down, doesn't count for
  the expiration, if it's longer than five minutes.
* A character with items on the market can't be deleted.

## Stalls

Each character with items on the market has one stall in Loren Market (map 79),
also while the seller is offline: an image of the character with its equipment
and the number of its items. It appears at a free place near the arrival point
within a few seconds after the first item was offered, and disappears when nothing is for sale
anymore or the market is closed. If there are more sellers than the maximum, the
ones who offered an item most recently have a stall.

A player can look at the items of a stall and buy them without talking to Julia,
as long as the stall is in view. Offering and taking back items still require
her. During the purchase the player is as busy as at an NPC, so that no trade
can start in the meantime.

A stall is not a player. It has no inventory, and it can't be attacked, traded
with or invited. Its equipment is loaded again when the seller offers another
item.

## Protection against duplicated items

An item is always moved, never copied: its row in the database belongs either to
the inventory of a player or to the deposit of a listing. The item, the coins,
the state of the listing and the record of the transaction are saved together in
one database transaction.

* When several players buy the same item, or the seller takes it back at the same
  moment, the database accepts just the first of them. The others keep their
  coins.
* When the connection to the database is lost during an action and it's unknown
  whether it was saved, the player is disconnected. The next login loads what the
  database has.

## Records

Every sale, withdrawal and return of an expired item is logged with a message
that begins with `Market:`, and stored in the table `data."MarketTransaction"`
with the seller, the buyer, the item, the price and the commission. These records
are kept when the listing or an account is deleted.

The [market page](../admin-panel/market.md) of the admin panel shows all items on
the market and all of these records. The [economy page](../admin-panel/economy.md)
counts the items on the market for the account of their seller.

## Protocol

The messages have the code F5. Requests of the client have an even sub code,
messages of the server an odd one:

| Request | Answer |
|---|---|
| `F5 16` state | `F5 13`: whether the market is open, the limits, the own coins and the income of the last 24 hours |
| `F5 18` search, `F5 1A` listings of a character, `F5 1C` own listings | `F5 15`: the listings with their items; a search gives pages of 8 |
| `F5 26` visit a stall | `F5 13`, and `F5 15` with its listings, or without any if the stall is gone |
| `F5 1E` history | `F5 17`: the last transactions of the account |
| `F5 20` offer an item, `F5 22` buy, `F5 24` take back | `F5 19`: the result, followed by a new `F5 13` |

Stalls are sent as characters of the map, followed by `F5 1B` with their object
ids and numbers of items.

While the market is closed, the server just answers the state request, so that
the client can show that it's closed. Searches read a copy of the listings in
memory which is at most three seconds old; a purchase always checks the
database.
