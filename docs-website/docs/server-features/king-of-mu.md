---
title: King of MU
sidebar_label: King of MU
sidebar_position: 9
description: The guild event for the throne in Devias, how the winner is determined, and its configuration.
---

# King of MU

King of MU is a guild event. The guilds fight for the throne in the church of
Devias, and the guild which holds it the longest wins. It's not part of the
original game, so its plugin is **disabled by default**.

## How it works

1. The event is announced to all players of the server, by default at 21:55.
2. The battle starts 5 minutes later, and lasts for 10 minutes.
3. A guild master or assistant master goes to the throne (226, 237) and takes it
   for the guild with the chat command `/rey`.
4. The king loses the throne by dying, leaving it, leaving the guild or
   disconnecting. Then it's free, and the next guild can take it.
5. At the end, the guild with the longest **total** time on the throne wins. A
   capture in the last second doesn't decide the battle.

Around the throne, members of different guilds fight each other without a player
killer penalty, and their area skills hit each other, even if they are allies.
Fights with players without a guild, and elsewhere on the map, follow the usual
rules.

## Rewards

By default, the rewards are WCoinC of the [cash shop](cash-shop.md):

* 10 coins for each member of the winning guild which is online on the server
  and spent at least 2 minutes around the throne.
* 5 coins for each of the 3 kings with the longest time on the throne, even if
  their guild didn't win.

Offline players and bots don't count as guild members and get no reward.

## Configuration

Activate the plugin *King of MU* on the [plugins page](../admin-panel/plugins.md)
of the admin panel and adjust its configuration there. The most important
settings:

| Setting | Default | Meaning |
|---|---|---|
| Timetable | 21:55 | The times of the **announcement**, not of the battle. |
| Pre-start delay | 5 minutes | The time between the announcement and the battle. |
| Task duration | 10 minutes | The duration of the battle. |
| Active on servers | 0 | The game servers on which the event runs. |
| Minimum guild members | 3 | Members which have to be online on the server to take the throne. |
| Minimum participation | 2 minutes | The time around the throne which is needed for the guild reward. |

The position of the throne, the ranges, the coin type and the rewards are
configurable, too.
